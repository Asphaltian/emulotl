namespace Emulotl;

public static class PlayerData
{
	private const string Folder = "sgba";

	public static BaseFileSystem Files
	{
		get
		{
			FileSystem.OrganizationData.CreateDirectory( Folder );
			return FileSystem.OrganizationData.CreateSubSystem( Folder );
		}
	}
}
