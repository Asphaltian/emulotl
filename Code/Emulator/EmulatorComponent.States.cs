namespace Emulotl;

public sealed partial class EmulatorComponent
{
	private RewindPoint _pictureWanted;
	private string _stateBasePath;

	public string GetStatePath( int slot ) => $"{_stateBasePath}.ss{slot}";

	public void CreateSuspendPoint( int slot )
	{
		IEmulatorCore core = Core;
		if ( core == null )
			return;

		string path = GetStatePath( slot );
		try
		{
			byte[] data;
			byte[] progress;
			EnterCore( core );
			try
			{
				if ( Core != core )
					return;

				byte[] screenshot = core.Screens[0].CaptureScreenshot();
				data = core.SaveState( screenshot );
				progress = Achievements?.SaveProgress();
			}
			finally
			{
				_coreGate.Release();
			}

			PlayerData.Files.Save( path, data );
			WriteProgress( slot, progress );
			EmuLog.Write( LogCategory.State, LogLevel.Info, $"Suspend point created in slot {slot}" );
		}
		catch ( Exception ex )
		{
			EmuLog.Write( LogCategory.State, LogLevel.Error, $"Failed to create suspend point {slot}: {ex.Message}" );
		}
	}

	public void LoadSuspendPoint( int slot )
	{
		string path = GetStatePath( slot );
		RunOnCoreThread( core =>
		{
			if ( !PlayerData.Files.FileExists( path ) )
			{
				EmuLog.Write( LogCategory.State, LogLevel.Warn, $"No suspend point in slot {slot}" );
				return;
			}

			byte[] data = PlayerData.Files.ReadAllBytes( path ).ToArray();
			core.LoadState( data );
			Achievements?.LoadProgress( ReadProgress( slot ) );
			EmuLog.Write( LogCategory.State, LogLevel.Info, $"Suspend point loaded from slot {slot}" );
		} );
	}

	public void LoadSharedPoint( byte[] data ) => RunOnCoreThread( core =>
	{
		byte[] before = core.SaveState( null );
		try
		{
			core.LoadState( data );
			Achievements?.LoadProgress( null );
		}
		catch
		{
			core.LoadState( before );
			throw;
		}
	} );

	public void Rewind( int age )
	{
		RewindHistory history = RewindHistory;
		RunOnCoreThread( core =>
		{
			core.LoadState( history.TakeBack( age ) );
			Achievements?.LoadProgress( history[0].Progress );
		} );
	}

	public void ApplyCheats( IReadOnlyList<string> codes ) => RunOnCoreThread( core => core.Cheats?.Apply( codes ) );

	public void StopEnhancements()
	{
		ApplyCheats( [] );
		StopScripts();
		StopAchievements();
	}

	public void KeepPicture()
	{
		if ( LocalCore is { Screens.Count: > 0 } core )
			Thumbnails.KeepSnap( Rom, core.Screens[0] );
	}

	private void TakeRewindPicture( IEmulatorCore core )
	{
		RewindPoint point = _pictureWanted;
		_pictureWanted = null;
		if ( point != null )
			core.Screens[0].CaptureScreenshotAsync( pixels => point.Picture = pixels );
	}
}
