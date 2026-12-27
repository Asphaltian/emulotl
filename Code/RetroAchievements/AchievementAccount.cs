using System.Threading;
using System.Threading.Tasks;

namespace Emulotl.RetroAchievements;

public enum SignInResult
{
	SignedIn,
	Incorrect,
	Denied,
	Unreachable
}

public sealed record AchievementAccount( string UserName, string Token )
{
	private const string FileName = "retroachievements.json";

	private static AchievementAccount _current;
	private static bool _hasRead;
	private static bool _isSignedIn;

	public static AchievementAccount Current
	{
		get
		{
			if ( !_hasRead )
				_current = PlayerData.Files.ReadJsonOrDefault<AchievementAccount>( FileName );
			_hasRead = true;
			return _current;
		}
	}

	public static Task<SignInResult> LinkAsync( string userName, string password, CancellationToken cancellation )
		=> SignInAsync( ServerRequest.SignIn( userName, password ), cancellation );

	public static async Task<SignInResult> SignInAsync()
	{
		if ( _isSignedIn )
			return SignInResult.SignedIn;

		SignInResult result = await SignInAsync( ServerRequest.SignIn( Current ) );
		if ( result == SignInResult.Incorrect )
			Unlink();
		return result;
	}

	public static void Unlink()
	{
		_current = null;
		_isSignedIn = false;
		if ( PlayerData.Files.FileExists( FileName ) )
			PlayerData.Files.DeleteFile( FileName );
	}

	private static async Task<SignInResult> SignInAsync( Dictionary<string, string> request, CancellationToken cancellation = default )
	{
		SignInReply reply = await AchievementServer.SendAsync<SignInReply>( request, cancellation );
		if ( reply.Code is "invalid_credentials" or "expired_token" )
			return SignInResult.Incorrect;
		if ( reply.Code == "access_denied" )
			return SignInResult.Denied;
		if ( !reply.Success || string.IsNullOrEmpty( reply.User ) || string.IsNullOrEmpty( reply.Token ) )
			return SignInResult.Unreachable;

		_current = new AchievementAccount( reply.User, reply.Token );
		_hasRead = true;
		_isSignedIn = true;
		PlayerData.Files.WriteJson( FileName, _current );
		return SignInResult.SignedIn;
	}
}
