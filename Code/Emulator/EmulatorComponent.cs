using System.Threading;
using System.Threading.Tasks;

namespace Emulotl;

public sealed partial class EmulatorComponent : Component
{
	private const int MinimumRomSize = 192;
	private const int SyncWaitMilliseconds = 50;
	private const int PlaceholderScreenSize = 1024;
	private const int MaxDeferredFrames = 5;
	private const float PlayTimeSaveSeconds = 60f;

	public static EmulatorComponent Current { get; private set; }
	public GameEntry Rom { get; private set; }
	public SystemProfile Profile { get; private set; }
	public IEmulatorCore Core => _coreThread?.Core;
	public RewindHistory RewindHistory => _coreThread?.Rewind;
	public IReadOnlyList<Texture> ScreenTextures { get; private set; } = [];
	public bool IsReady { get; private set; }
	public SystemPrompt Prompt => IsReady ? Core?.Prompt : null;
	public string ErrorMessage { get; private set; }

	private string _savePath;
	private readonly SemaphoreSlim _coreGate = new( 1, 1 );
	private EmulatorCoreThread _coreThread;
	private bool _isLeaving;
	private bool _paused;
	private bool _coreHalted;
	private bool _initCoreOnUpdate;
	private int _initDeferFrames;
	private int _starts;
	private System.IO.Stream _romStream;
	private RealTimeSince _sessionTime;
	private float _unsavedPlayTime;

	protected override void OnStart()
	{
		Current = this;
		EmulatorSystems.EnsureRegistered();
		EmuLog.SetBackend( LogBackend );
		_camera = Scene.Camera;

		if ( Networking.IsClient )
			return;

		if ( GameLaunch.Take() is not { } launch )
		{
			Game.ReturnToMenu();
			return;
		}

		SetRom( launch.Rom );
		_initCoreOnUpdate = true;
		if ( launch.Visibility is { } visibility )
			_ = NetworkManager.Current?.HostAsync( launch.Rom, visibility );
	}

	private void SetRom( GameEntry rom )
	{
		Rom = rom;
		Profile = SystemRegistry.ById( rom.SystemId );
		_frameTime = 1.0 / Profile.NativeFps;
		_pacer = new FramePacer( Profile );

		string baseName = System.IO.Path.GetFileNameWithoutExtension( rom.Path );
		_savePath = $"saves/{baseName}.sav";
		_stateBasePath = $"states/{baseName}";
	}

	public void Restart( GameEntry rom ) => Restart( rom, state: null );

	private void Restart( GameEntry rom, byte[] state )
	{
		EndLinkedMode();
		TearDownCore();
		ErrorMessage = null;
		SetRom( rom );
		_ = InitCoreAsync( state );
	}

	public void Fail( string message )
	{
		ErrorMessage = message;
		Mouse.Visibility = MouseVisibility.Visible;
	}

	private void CountPlayTime()
	{
		if ( IsReady && !_paused )
			_unsavedPlayTime += RealTime.Delta;
		if ( _unsavedPlayTime >= PlayTimeSaveSeconds )
			SavePlayTime();
	}

	private void SavePlayTime()
	{
		if ( Rom != null && _unsavedPlayTime > 0f )
			GamePlayHistory.AddPlaySeconds( Rom.Path, _unsavedPlayTime );
		_unsavedPlayTime = 0f;
	}

	private void TearDownCore()
	{
		SavePlayTime();
		_starts++;
		StopScripts();
		StopAchievements();
		EmulatorCoreThread coreThread = _coreThread;
		_coreThread = null;
		coreThread?.End();

		IEmulatorCore core = coreThread?.Core;
		EnterCore( core );
		try
		{
			if ( core?.SaveData is { Data.Length: > 0 } saveData )
				PlayerData.Files.Save( _savePath, saveData.Data );

			if ( core != null )
			{
				core.Stop();
				DisposeScreens( core );
			}

			ScreenTextures = [];
		}
		finally
		{
			_romStream?.Dispose();
			_romStream = null;
			_coreGate.Release();
		}

		StopAudioStream();
		_videoClock = null;
		_nextVideoFrameDue = 0;
		_videoFramePending = false;
		_inputCooldown = 0;
		_initCoreOnUpdate = false;
		_initDeferFrames = 0;
		_paused = false;
		_coreHalted = false;
		_isLeaving = false;
		ReleaseInput();
		IsReady = false;
	}

	private async Task InitCoreAsync( byte[] state = null )
	{
		int start = ++_starts;
		System.IO.Stream rom = null;
		try
		{
			rom = Rom.FileSystem.OpenRead( Rom.Path );
			if ( rom.Length < MinimumRomSize )
			{
				Fail( "#error.corrupt" );
				EmuLog.Write( LogCategory.Core, LogLevel.Error, $"{Rom.Path} is too small to be a {Profile.DisplayName} ROM" );
				return;
			}

			IEmulatorCore core = LoadCore( rom );
			await GameTask.RunInThreadAsync( core.Reset );
			if ( start != _starts )
			{
				core.Stop();
				return;
			}

			_romStream = rom;
			rom = null;
			StartCore( core, state );
		}
		catch ( Exception ex )
		{
			if ( start != _starts )
				return;

			Fail( (ex as RomException)?.Text ?? "#error.start_failed" );
			EmuLog.Write( LogCategory.Core, LogLevel.Fatal, $"Failed to start {Rom.Path}: {ex}" );
		}
		finally
		{
			rom?.Dispose();
		}
	}

	private IEmulatorCore LoadCore( System.IO.Stream rom )
	{
		IEmulatorCore core = Profile.CreateCore();
		core.SetPlayerName( Connection.Local?.DisplayName );
		core.SetLanguage( Game.Language.SelectedCode );
		core.SetHandheld( GamePreferences.PlayHandheld );
		core.SetFileName( System.IO.Path.GetFileName( Rom.Path ) );
		core.LoadRom( rom );

		if ( core.SaveData != null && PlayerData.Files.FileExists( _savePath ) )
		{
			byte[] saveData = PlayerData.Files.ReadAllBytes( _savePath ).ToArray();
			core.SaveData.Load( saveData );
		}

		if ( NetworkManager.Current?.IsActive != true )
			core.Cheats?.Apply( CheatList.ReadActive( Rom ) );

		return core;
	}

	private void StartCore( IEmulatorCore core, byte[] state )
	{
		InitScreens( core, ComputeAutoScale() );
		ScreenTextures = [.. core.Screens.Select( s => s.OutputTexture )];

		StartAudioStream();

		_coreThread = new EmulatorCoreThread( core, _coreGate, ReadInputKeysActive, ReadSticks, ReadTouchState, LogCoreThreadError, LogCoreThreadReset );
		_coreThread.Sync.LoadCoreOptions( audioSync: true, videoSync: true, framesAhead: Profile.FramesAhead );
		_coreThread.Sync.AudioHighWater = Profile.AudioSamplesPerFrame * AudioHighWaterFrames;
		ResetVideoClock();
		_coreThread.Start();
		if ( state != null )
			LoadStateBytes( state, renderFrame: _paused );
		if ( _coreHalted )
			_coreThread.SetPaused( true );

		_sessionTime = 0;
		AchievementManager.OnSessionStarted();
		IsReady = true;
		if ( NetworkManager.Current?.IsActive != true )
		{
			ScriptList.Resume( this );
			BeginAchievements( core );
		}
		ApplyGameplayCursor();
	}

	protected override void OnUpdate()
	{
		ReconcileLinkedMode();
		_voice.Update( OpenMicrophone );
		CountPlayTime();

		if ( _coreThread != null )
			AchievementManager.OnSessionTime( _sessionTime );

		if ( _linkedClient )
		{
			if ( _timeSinceClientPacket > ClientHostTimeoutSeconds )
			{
				ResumeSoloAfterHostLost();
				return;
			}

			PollInput();
			TickLinkedClient();
			RestoreAudioStreamIfNeeded();
			return;
		}

		if ( _spectating )
		{
			RestoreAudioStreamIfNeeded();
			return;
		}

		if ( IsLinkedHost )
		{
			RescaleGpuIfNeeded();
			PollInput();
			TickLinkedHost();
			RestoreAudioStreamIfNeeded();
			return;
		}

		if ( StartCoreWhenReady() )
			UpdateLocalCore();
	}

	private void UpdateLocalCore()
	{
		if ( _coreThread.HasCrashed )
		{
			Exception failure = _coreThread.Failure.GetBaseException();
			TearDownCore();
			Fail( (failure as RomException)?.Text ?? "#error.crashed" );
			return;
		}

		if ( _coreThread.Core.HasExited && !_isLeaving )
		{
			_isLeaving = true;
			SceneFade.Leave( () => _ = NetworkManager.Current.ReturnToMenuAsync() );
		}

		ReconcileCorePause();
		RescaleGpuIfNeeded();

		PollInput();
		_coreThread.SetMotion( _motionSource.Sample() );
		UpdateRumble( _coreThread.Core.Rumble );
		Achievements?.Update();
		RestoreAudioStreamIfNeeded();
	}

	private bool StartCoreWhenReady()
	{
		if ( _initCoreOnUpdate )
		{
			if ( ShouldDeferInitialCore() )
				return false;

			_initCoreOnUpdate = false;
			_initDeferFrames = 0;
			_ = InitCoreAsync();
		}

		return IsReady && _coreThread?.Core != null;
	}

	private bool ShouldDeferInitialCore()
	{
		bool isPlaceholderSize = (int)Screen.Width == PlaceholderScreenSize && (int)Screen.Height == PlaceholderScreenSize;
		return isPlaceholderSize && _initDeferFrames++ < MaxDeferredFrames;
	}

	private void EnterLocalCore( IEmulatorCore core )
	{
		if ( _linkSession?.Local is { } console )
			console.Enter();
		else
			EnterCore( core );
	}

	private void ExitLocalCore()
	{
		if ( _linkSession?.Local is { } console )
			console.Exit();
		else
			_coreGate.Release();
	}

	private void EnterCore( IEmulatorCore core )
	{
		if ( core?.MainThread is { } mainThread )
			mainThread.WaitFor( _coreGate );
		else
			_coreGate.Wait();
	}

	private void RunOnCoreThread( Action<IEmulatorCore> action )
	{
		_coreThread?.RunFunction( action );
	}

	public void SetPaused( bool paused )
	{
		_paused = paused;

		if ( paused )
			ReleaseInput();
		else
			_inputCooldown = 2;

		if ( _soundHandle is { IsValid: true } )
			_soundHandle.Volume = SoundVolume;

		ReconcileCorePause();
	}

	private void ReconcileCorePause()
	{
		bool networked = NetworkManager.Current?.IsActive == true;
		bool shouldHalt = _paused && !networked;
		if ( shouldHalt == _coreHalted )
			return;

		_coreHalted = shouldHalt;
		_coreThread?.SetPaused( shouldHalt );
		if ( !shouldHalt )
			ResetVideoClock();
	}

	public void ResetEmulator()
	{
		_coreThread?.Reset();
	}

	protected override void OnDestroy()
	{
		_voice.Stop();
		EndLinkedMode();
		TearDownCore();
		_camera = null;
		if ( Current == this )
			Current = null;
	}

	private void LogCoreThreadError( string message )
	{
		EmuLog.Write( LogCategory.Core, LogLevel.Fatal, message );
	}

	private void LogCoreThreadReset()
	{
		EmuLog.Write( LogCategory.Core, LogLevel.Info, "Emulator reset" );
	}

	private static void LogBackend( LogCategory category, LogLevel level, string message )
	{
		string formatted = $"{EmuLog.GetCategoryName( category )}: {message}";

		if ( (level & (LogLevel.Fatal | LogLevel.Error)) != 0 )
			Log.Error( formatted );
		else if ( (level & (LogLevel.Warn | LogLevel.GameError)) != 0 )
			Log.Warning( formatted );
		else
			Log.Info( formatted );
	}
}
