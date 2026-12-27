using System.Threading;
using System.Threading.Tasks;
using Emulotl.RetroAchievements;

namespace Emulotl;

public static class AccountLink
{
	private const string ServiceName = "RetroAchievements";
	private const int MostLetters = 128;

	public static void Open( QuestionDialog dialog, Action linked = null )
	{
		TextPrompt prompt = new() { Header = "#account.name", Subtitle = ServiceName, Submit = "#prompt.next", MinLength = 1, MaxLength = MostLetters };
		KeyboardScreen.Current.Ask( prompt, "", name => AskPassword( dialog, name, linked ) );
	}

	private static void AskPassword( QuestionDialog dialog, string name, Action linked )
	{
		TextPrompt prompt = new() { Header = "#account.password", Subtitle = ServiceName, MinLength = 1, MaxLength = MostLetters, IsHidden = true };
		KeyboardScreen.Current.Ask( prompt, "", password => _ = LinkAsync( dialog, name, password, linked ) );
	}

	private static async Task LinkAsync( QuestionDialog dialog, string name, string password, Action linked )
	{
		using CancellationTokenSource cancellation = new();
		dialog.Tell( "#account.linking", null, "#prompt.cancel", cancellation.Cancel );
		SignInResult result = await AchievementAccount.LinkAsync( name, password, cancellation.Token );
		if ( cancellation.IsCancellationRequested )
			return;

		if ( result == SignInResult.SignedIn )
			linked?.Invoke();
		dialog.Tell( MessageOf( result ), DetailOf( result ), "#prompt.ok" );
	}

	private static string MessageOf( SignInResult result ) => result switch
	{
		SignInResult.SignedIn => "#account.linked",
		SignInResult.Incorrect => "#account.incorrect",
		SignInResult.Denied => "#account.denied",
		_ => "#account.unreachable"
	};

	private static string DetailOf( SignInResult result ) => result switch
	{
		SignInResult.Denied => "#account.denied.detail",
		SignInResult.Unreachable => "#account.unreachable.detail",
		_ => null
	};

	public static void AskToUnlink( QuestionDialog dialog )
		=> dialog.Open( "#account.unlink.message", "#account.unlink.detail", "#prompt.cancel", "#account.unlink", AchievementAccount.Unlink );
}
