using Emulotl.RetroAchievements;

namespace Emulotl;

public sealed partial class EmulatorComponent
{
	public AchievementSession Achievements { get; private set; }

	private string GetProgressPath( int slot ) => $"{GetStatePath( slot )}.progress";

	private void BeginAchievements( IEmulatorCore core )
	{
		if ( Profile.ReadAchievementHash == null || core.AchievementMemory is not { } memory )
			return;

		Achievements = new AchievementSession( Rom, Profile.ReadAchievementHash, memory );
		_coreThread.Achievements = Achievements;
		_ = Achievements.LoadAsync();
	}

	private void StopAchievements()
	{
		Achievements = null;
		if ( _coreThread != null )
			_coreThread.Achievements = null;
	}

	private void WriteProgress( int slot, byte[] progress )
	{
		string path = GetProgressPath( slot );
		if ( progress != null )
			PlayerData.Files.Save( path, progress );
		else if ( PlayerData.Files.FileExists( path ) )
			PlayerData.Files.DeleteFile( path );
	}

	private byte[] ReadProgress( int slot )
	{
		string path = GetProgressPath( slot );
		return PlayerData.Files.FileExists( path ) ? PlayerData.Files.ReadAllBytes( path ).ToArray() : null;
	}
}
