using System.Diagnostics;
using Sandbox.Rendering;

namespace Emulotl;

public sealed partial class EmulatorComponent
{
	private const int MaxPendingFrames = 6;

	private CameraComponent _camera;
	private double _frameTime;
	private Stopwatch _videoClock;
	private double _nextVideoFrameDue;
	private FramePacer _pacer;
	private bool _videoFramePending;

	public bool IsWaitingForPicture
	{
		get
		{
			if ( _coreThread?.Core.Screens is not { } screens )
				return false;

			for ( int i = 0; i < screens.Count; i++ )
			{
				if ( screens[i].IsWaiting )
					return true;
			}

			return false;
		}
	}

	private void InitScreens( IEmulatorCore core, int scale )
	{
		foreach ( IVideoOutput screen in core.Screens )
		{
			screen.InitGpu( scale );
			screen.ReproduceClassicFeel = GamePreferences.ReproduceClassicFeel;
			ShowScreen( screen );
		}
	}

	private void DisposeScreens( IEmulatorCore core )
	{
		foreach ( IVideoOutput screen in core.Screens )
			DisposeScreen( screen );
	}

	private void ShowScreen( IVideoOutput screen )
	{
		if ( _camera.IsValid() && screen.RenderCommandList != null )
			_camera.AddCommandList( screen.RenderCommandList, Stage.AfterOpaque, 0 );
	}

	private void HideScreen( IVideoOutput screen )
	{
		if ( _camera.IsValid() && screen.RenderCommandList != null )
			_camera.RemoveCommandList( screen.RenderCommandList );
	}

	private void DisposeScreen( IVideoOutput screen )
	{
		HideScreen( screen );
		screen.DisposeGpu();
	}

	private void ResetVideoClock()
	{
		_videoClock ??= new Stopwatch();
		_videoClock.Restart();
		_nextVideoFrameDue = 0;
		_pacer?.Reset();
	}

	private int ComputeAutoScale()
	{
		int screenWidth = Screen.Width > 0 ? (int)Screen.Width : 1920;
		int screenHeight = Screen.Height > 0 ? (int)Screen.Height : 1080;
		ScreenSpec native = Profile?.Screens is { Length: > 0 } screens ? screens[0] : new ScreenSpec( 240, 160 );
		return Math.Clamp( Math.Min( screenWidth / native.Width, screenHeight / native.Height ), 1, 8 );
	}

	private void RescaleGpuIfNeeded()
	{
		if ( _paused )
			return;

		IEmulatorCore core = LocalCore;
		if ( core == null || core.Screens.Count == 0 )
			return;

		int desiredScale = ComputeAutoScale();
		if ( core.Screens[0].GpuScale == desiredScale )
			return;

		EnterLocalCore( core );
		try
		{
			if ( LocalCore != core || core.Screens.Count == 0 )
				return;

			if ( core.Screens[0].GpuScale == desiredScale )
				return;

			foreach ( IVideoOutput screen in core.Screens )
				HideScreen( screen );
			InitScreens( core, desiredScale );
			ScreenTextures = [.. core.Screens.Select( s => s.OutputTexture )];

			_videoFramePending = true;
			_coreThread?.Sync.ForceFrame();
		}
		finally
		{
			ExitLocalCore();
		}
	}

	protected override void OnPreRender()
	{
		if ( IsLinkedHost )
		{
			PresentLinkedHost();
			return;
		}

		if ( _linkedClient || _spectating )
		{
			PresentClientVideo();
			return;
		}

		if ( Core is { Screens.Count: > 0 } core )
			CaptureSpectatorVideo( core.Screens );

		WaitForPostedCoreFrame();
		UploadPendingVideoFrame();
	}

	private void WaitForPostedCoreFrame()
	{
		EmulatorCoreThread coreThread = _coreThread;
		EmulatorCoreSync sync = coreThread?.Sync;
		MainThreadQueue mainThread = coreThread?.Core.MainThread;
		mainThread?.RunPending();

		if ( sync == null )
			return;

		if ( _videoClock == null )
			ResetVideoClock();

		bool isDue = _pacer.IsDue( _videoClock.Elapsed.TotalSeconds );
		if ( isDue && (sync.FramesAhead > 1 ? sync.TryTakeFrame() : sync.WaitFrameStart( mainThread )) )
		{
			double takenAt = _videoClock.Elapsed.TotalSeconds;
			int queued = _audioStream?.QueuedSampleCount ?? 0;
			bool hasSound = TakePostedFrame( coreThread );
			_pacer.Advance( takenAt, queued, GetLead( coreThread ) );
			sync.FramesAhead = _pacer.FramesAhead;
			if ( hasSound )
				_pacer.WatchReserve( queued );
		}

		while ( _pacer.IsRefilling && sync.TryTakeFrame() )
		{
			_pacer.CountRefill();
			TakePostedFrame( coreThread );
			_pacer.WatchReserve( _audioStream?.QueuedSampleCount ?? 0 );
		}
	}

	private static int GetLead( EmulatorCoreThread coreThread ) => Math.Min( coreThread.Sync.VideoFramePending, coreThread.Core.Screens[0].FinishedFrames );

	private bool TakePostedFrame( EmulatorCoreThread coreThread )
	{
		int channels = Profile?.AudioChannels ?? 2;
		int highWater = (Profile?.AudioSamplesPerFrame ?? 0) * AudioHighWaterFrames;

		if ( !coreThread.PostedFrames.TryDequeue( out FramePacket frame ) )
			return false;

		bool hasSound = _audioStream != null && frame.AudioSamples > 0;
		if ( hasSound && _audioStream.QueuedSampleCount <= highWater )
			_audioStream.WriteData( frame.Audio.AsSpan( 0, frame.AudioSamples * channels ) );

		SendSpectatorAudio( frame );
		coreThread.Sync.ConsumeAudio( frame.AudioSamples );

		if ( frame.SaveData != null )
			PlayerData.Files.Save( _savePath, frame.SaveData );

		RunScripts( coreThread.Core );
		_pictureWanted = frame.RewindPoint ?? _pictureWanted;
		foreach ( IVideoOutput screen in coreThread.Core.Screens )
			screen.TakeFrame();
		_videoFramePending = true;
		return hasSound;
	}

	private void UploadPendingVideoFrame()
	{
		IEmulatorCore core = Core;
		if ( core == null || !_videoFramePending )
			return;

		bool uploaded = false;
		foreach ( IVideoOutput screen in core.Screens )
		{
			if ( screen.UploadAndBuildCommandList() )
				uploaded = true;
		}

		if ( uploaded )
		{
			_videoFramePending = false;
			_spectatorCapturePending = true;
			TakeRewindPicture( core );
		}
	}
}
