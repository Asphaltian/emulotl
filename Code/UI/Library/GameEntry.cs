using System.Text.RegularExpressions;

namespace Emulotl;

public sealed class GameEntry( string path, string catalogTitle, string region,
	string gameCode, string noIntroName, BaseFileSystem fileSystem, string systemId, ProgramAssets assets )
{
	public string Path { get; } = path;
	public string CatalogTitle { get; } = catalogTitle;
	public string DisplayTitle { get; } = assets?.Title ?? ToDisplayTitle( catalogTitle );
	public string Region { get; } = region;
	public string GameCode { get; } = gameCode;
	public string NoIntroName { get; } = noIntroName;
	public BaseFileSystem FileSystem { get; } = fileSystem;
	public string SystemId { get; } = systemId;
	public ProgramAssets Assets { get; } = assets;

	private const string RomFolder = "roms";
	private const int HeaderSize = 512;

	private static readonly Dictionary<string, string> BundledGames = new( StringComparer.OrdinalIgnoreCase )
	{
		["Apotris"] = "Apotris",
		["BlindJump"] = "Blind Jump",
		["bloxorz"] = "Bloxorz",
		["butano-fighter"] = "Butano Fighter",
		["feline"] = "Feline",
		["gd_adv"] = "Geometry Dash Advance",
		["microjam23"] = "GBA Microjam '23",
		["minicraft"] = "Minicraft",
		["Skyland"] = "Skyland",
		["Solar_Guard_GBA_JAM_2021"] = "Solar Guard",
		["Space Evangelion_jam"] = "Space Evangelion",
		["suite"] = "Game Boy Advance Test Suite",
		["sym_merged"] = "Symbol★Merged",
		["varooom-3d"] = "Varooom 3D"
	};

	private readonly record struct RomFile( BaseFileSystem FileSystem, string Path, SystemProfile Profile );

	public static List<GameEntry> Discover()
	{
		List<GameEntry> entries = [.. FindRoms().Values.Where( rom => !IsLocked( rom ) ).Select( BuildEntry ).Where( entry => entry.Assets is not { IsGame: false } )];
		entries.Sort( ( a, b ) => string.Compare( a.CatalogTitle, b.CatalogTitle, StringComparison.OrdinalIgnoreCase ) );
		return entries;
	}

	public static HashSet<string> GetInstalledPaths() => new( FindRoms().Keys, StringComparer.OrdinalIgnoreCase );

	public static HashSet<string> GetLockedPaths() => new( FindRoms( PlayerData.Files ).Values.Where( IsLocked ).Select( rom => rom.Path ), StringComparer.OrdinalIgnoreCase );

	public static string GetUserFolder()
	{
		PlayerData.Files.CreateDirectory( RomFolder );
		return PlayerData.Files.GetFullPath( RomFolder );
	}

	public static IEnumerable<string> GetBundledPaths() => BundledGames.Keys.Select( name => $"{RomFolder}/{name}.gba" );

	private static Dictionary<string, RomFile> FindRoms() => FindRoms( PlayerData.Files, Sandbox.FileSystem.Mounted );

	private static Dictionary<string, RomFile> FindRoms( params BaseFileSystem[] fileSystems )
	{
		EmulatorSystems.EnsureRegistered();
		var roms = new Dictionary<string, RomFile>( StringComparer.OrdinalIgnoreCase );
		foreach ( BaseFileSystem fileSystem in fileSystems )
			CollectFrom( fileSystem, roms );
		return roms;
	}

	private static void CollectFrom( BaseFileSystem fileSystem, Dictionary<string, RomFile> roms )
	{
		if ( !fileSystem.DirectoryExists( RomFolder ) )
			return;

		foreach ( SystemProfile profile in SystemRegistry.All )
		{
			foreach ( string extension in profile.RomExtensions )
			{
				foreach ( string fileName in fileSystem.FindFile( RomFolder, $"*.{extension}" ) )
				{
					string path = $"{RomFolder}/{fileName}";
					roms.TryAdd( path, new RomFile( fileSystem, path, profile ) );
				}
			}
		}
	}

	private static bool IsLocked( RomFile rom )
	{
		try
		{
			using System.IO.Stream stream = rom.FileSystem.OpenRead( rom.Path );
			return false;
		}
		catch ( System.IO.IOException )
		{
			return true;
		}
	}

	private static GameEntry BuildEntry( RomFile rom )
	{
		string baseName = System.IO.Path.GetFileNameWithoutExtension( rom.Path );
		(string title, string region) = ParseNoIntroName( baseName );
		if ( BundledGames.TryGetValue( baseName, out string bundledTitle ) )
			title = bundledTitle;

		ProgramAssets assets = Read( rom, stream => rom.Profile.ReadAssets?.Invoke( stream ) );
		return new GameEntry( rom.Path, assets?.Title ?? title, region, ReadGameCode( rom ), baseName, rom.FileSystem, rom.Profile.Id, assets );
	}

	private static (string Title, string Region) ParseNoIntroName( string baseName )
	{
		int parenOpen = baseName.IndexOf( '(' );
		if ( parenOpen <= 0 )
			return (baseName, string.Empty);

		string title = baseName[..parenOpen].TrimEnd();
		int parenClose = baseName.IndexOf( ')', parenOpen );
		string region = parenClose > parenOpen ? baseName[(parenOpen + 1)..parenClose] : string.Empty;
		return (title, region);
	}

	private static string ToDisplayTitle( string catalogTitle )
	{
		string title = Regex.Replace( catalogTitle, "^(.+?), (The|A|An|Le|La|Les|Der|Die|Das)(?= - |$)", "$2 $1" );
		return title.Replace( "Pokemon - ", "Pokémon " ).Replace( "Pokemon", "Pokémon" ).Replace( " - ", ": " );
	}

	private static string ReadGameCode( RomFile rom ) => Read( rom, stream =>
	{
		byte[] header = new byte[Math.Min( stream.Length, HeaderSize )];
		stream.ReadExactly( header );
		return rom.Profile.ReadGameCode( header );
	} ) ?? string.Empty;

	private static T Read<T>( RomFile rom, Func<System.IO.Stream, T> read ) where T : class
	{
		try
		{
			using System.IO.Stream stream = rom.FileSystem.OpenRead( rom.Path );
			return read( stream );
		}
		catch ( Exception ex )
		{
			Log.Warning( $"[Emulotl] Failed to read {rom.Path}: {ex.Message}" );
			return null;
		}
	}
}
