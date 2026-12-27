namespace Emulotl;

public sealed class SoftwareGroup
{
	public string Name { get; set; }
	public List<string> Paths { get; set; } = [];

	public List<GameEntry> Find( IReadOnlyList<GameEntry> games )
	{
		List<GameEntry> found = [];
		foreach ( string path in Paths )
		{
			if ( games.FirstOrDefault( game => string.Equals( game.Path, path, StringComparison.OrdinalIgnoreCase ) ) is { } game )
				found.Add( game );
		}

		return found;
	}
}

public static class SoftwareGroups
{
	public const int MaxGroups = 100;
	public const int MaxSoftware = 200;
	public const int MaxNameLength = 32;

	private const string FileName = "groups.json";

	[SkipHotload]
	private static List<SoftwareGroup> _all;

	public static List<SoftwareGroup> All => _all ??= PlayerData.Files.ReadJsonOrDefault<List<SoftwareGroup>>( FileName, [] );

	public static void Save() => PlayerData.Files.WriteJson( FileName, All );

	public static bool Contains( string path ) => All.Any( group => group.Paths.Contains( path, StringComparer.OrdinalIgnoreCase ) );
}
