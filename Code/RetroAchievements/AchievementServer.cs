using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Emulotl.RetroAchievements;

public static class AchievementServer
{
	private const string Address = "https://retroachievements.org/dorequest.php";
	private const int LongestError = 200;

	public static async Task<T> SendAsync<T>( Dictionary<string, string> fields, CancellationToken cancellation = default ) where T : ServerReply, new()
	{
		try
		{
			using FormUrlEncodedContent content = new( fields );
			using HttpResponseMessage response = await Http.RequestAsync( Address, "POST", content, cancellationToken: cancellation );
			string body = await response.Content.ReadAsStringAsync();
			return Read<T>( body, IsBusy( (int)response.StatusCode ) );
		}
		catch ( Exception ex ) when ( ex is HttpRequestException or OperationCanceledException or System.IO.IOException )
		{
			Log.Warning( $"[Emulotl] RetroAchievements did not answer {fields["r"]}: {ex.Message}" );
			return new T { Success = false };
		}
	}

	private static bool IsBusy( int status ) => status is 429 or 502 or 503 or 504 or >= 521 and <= 525;

	private static T Read<T>( string body, bool isBusy ) where T : ServerReply, new()
	{
		if ( !body.StartsWith( '{' ) )
			return new T { Success = false, Error = ReadPageError( body ), IsRejected = body.Length > 0 && !isBusy };

		try
		{
			T reply = Json.Deserialize<T>( body );
			return reply with { IsRejected = !reply.Success && reply.Error != null && !isBusy };
		}
		catch ( JsonException )
		{
			return new T { Success = false };
		}
	}

	private static string ReadPageError( string body )
	{
		Match title = Regex.Match( body, "<title>(.*?)</title>", RegexOptions.Singleline );
		if ( title.Success )
			return title.Groups[1].Value;

		string line = body.Split( '\n' )[0].TrimEnd( '\r' );
		return line.Length > LongestError ? line[..LongestError] : line;
	}
}
