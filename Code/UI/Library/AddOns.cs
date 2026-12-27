using System.Threading.Tasks;

namespace Emulotl;

public static class AddOns
{
	private const string Type = "addon";

	private static string GameTag => $"target_ident:{Game.Ident.Split( '#' )[0]}";

	public static Task<List<Storage.QueryItem>> FindAsync() => FindAsync( installedOnly: false );

	public static Task<List<Storage.QueryItem>> FindInstalledAsync() => FindAsync( installedOnly: true );

	public static Task ShowAsync( Storage.QueryItem addOn )
	{
		Game.Overlay.ViewWorkshopItem( (long)addOn.Id, steamOverlay: true );
		return Task.CompletedTask;
	}

	private static async Task<List<Storage.QueryItem>> FindAsync( bool installedOnly )
	{
		Storage.QueryResult result = await new Storage.Query
		{
			TagsRequired = [Type, GameTag],
			SubscribedOnly = installedOnly,
		}.RunAll();
		return result.Failed ? null : result.Items;
	}
}
