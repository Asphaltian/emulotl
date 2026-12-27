namespace Emulotl;

public static class PlayerData
{
	private const string FormerFolder = "sgba";

	public static BaseFileSystem Files => FileSystem.OrganizationData.DirectoryExists( FormerFolder )
		? FileSystem.OrganizationData.CreateSubSystem( FormerFolder )
		: FileSystem.Data;
}
