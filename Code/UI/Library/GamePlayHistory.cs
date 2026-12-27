namespace Emulotl;

public static class GamePlayHistory
{
	private const string LastPlayedCookieKey = "sgba.game_play_history";
	private const string PlayCountsCookieKey = "sgba.game_play_counts";
	private const string PlaySecondsCookieKey = "emulotl.game_play_seconds";
	private const string FormerCookieFile = "cookies.json";

	private readonly record struct FormerCookie( string Value );

	[SkipHotload]
	private static Dictionary<string, long> _lastPlayed;
	[SkipHotload]
	private static Dictionary<string, int> _playCounts;
	[SkipHotload]
	private static Dictionary<string, float> _playTimes;

	private static Dictionary<string, long> LastPlayed => _lastPlayed ??= Load<long>( LastPlayedCookieKey );
	private static Dictionary<string, int> PlayCounts => _playCounts ??= Load<int>( PlayCountsCookieKey );
	private static Dictionary<string, float> PlayTimes => _playTimes ??= Load<float>( PlaySecondsCookieKey );

	public static long LastPlayedAt( string path ) => LastPlayed.GetValueOrDefault( path );

	public static bool HasPlayed( string path ) => LastPlayed.ContainsKey( path );

	public static int PlayCount( string path ) => PlayCounts.GetValueOrDefault( path );

	public static float PlaySeconds( string path ) => PlayTimes.GetValueOrDefault( path );

	public static void AddPlaySeconds( string path, float seconds )
	{
		PlayTimes[path] = PlaySeconds( path ) + seconds;
		Game.Cookies.Set( PlaySecondsCookieKey, PlayTimes );
	}

	public static void MarkPlayed( string path )
	{
		LastPlayed[path] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		PlayCounts[path] = PlayCount( path ) + 1;
		Game.Cookies.Set( LastPlayedCookieKey, LastPlayed );
		Game.Cookies.Set( PlayCountsCookieKey, PlayCounts );
	}

	private static Dictionary<string, T> Load<T>( string cookieKey )
	{
		var history = new Dictionary<string, T>( StringComparer.OrdinalIgnoreCase );
		foreach ( var (path, value) in Game.Cookies.TryGet( cookieKey, out Dictionary<string, T> stored ) ? stored : LoadFormer<T>( cookieKey ) )
			history[path] = value;
		return history;
	}

	private static Dictionary<string, T> LoadFormer<T>( string cookieKey )
		=> PlayerData.Files.ReadJsonOrDefault<Dictionary<string, FormerCookie>>( FormerCookieFile, [] ).TryGetValue( cookieKey, out FormerCookie cookie )
			? Json.Deserialize<Dictionary<string, T>>( cookie.Value )
			: [];
}
