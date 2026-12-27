using System.Text;

namespace Emulotl.RetroAchievements;

public static class ServerRequest
{
	private const string LogicVersion = "12.5";

	public static Dictionary<string, string> SignIn( string userName, string password ) => new()
	{
		["r"] = "login2",
		["u"] = userName,
		["p"] = password
	};

	public static Dictionary<string, string> SignIn( AchievementAccount account ) => Create( "login2", account );

	public static Dictionary<string, string> Game( AchievementAccount account, string hash )
	{
		Dictionary<string, string> fields = Create( "achievementsets", account );
		fields["m"] = hash;
		return fields;
	}

	public static Dictionary<string, string> Session( AchievementAccount account, uint gameId, string hash )
	{
		Dictionary<string, string> fields = Create( "startsession", account );
		fields["g"] = $"{gameId}";
		fields["h"] = "0";
		fields["m"] = hash;
		fields["l"] = LogicVersion;
		return fields;
	}

	public static Dictionary<string, string> Ping( AchievementAccount account, uint gameId, string hash, string activity )
	{
		Dictionary<string, string> fields = Create( "ping", account );
		fields["g"] = $"{gameId}";
		if ( !string.IsNullOrEmpty( activity ) )
			fields["m"] = activity;
		fields["h"] = "0";
		fields["x"] = hash;
		return fields;
	}

	public static Dictionary<string, string> Award( AchievementAccount account, uint achievementId, string hash, int secondsSinceUnlock )
	{
		Dictionary<string, string> fields = Create( "awardachievement", account );
		fields["a"] = $"{achievementId}";
		fields["h"] = "0";
		fields["m"] = hash;
		string signed = $"{achievementId}{account.UserName}0";
		if ( secondsSinceUnlock > 0 )
		{
			fields["o"] = $"{secondsSinceUnlock}";
			signed += $"{achievementId}{secondsSinceUnlock}";
		}
		fields["v"] = RomHash.Of( Encoding.UTF8.GetBytes( signed ) );
		return fields;
	}

	private static Dictionary<string, string> Create( string name, AchievementAccount account ) => new()
	{
		["r"] = name,
		["u"] = account.UserName,
		["t"] = account.Token
	};
}
