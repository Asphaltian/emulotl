namespace Emulotl;

public enum SoftwareSort
{
	RecentlyPlayed,
	PlayTimeLongest,
	PlayTimeShortest,
	Title
}

public sealed class SoftwareView
{
	private const string SortCookieKey = "emulotl.software_sort";

	public HashSet<string> Systems { get; } = [];
	public bool OnlyUngrouped { get; set; }
	public string Keyword { get; set; } = string.Empty;

	public SoftwareSort Sort
	{
		get => (SoftwareSort)Game.Cookies.Get( SortCookieKey, (int)SoftwareSort.Title );
		set => Game.Cookies.Set( SortCookieKey, (int)value );
	}

	public bool IsFiltered => OnlyUngrouped || Systems.Count > 0;

	public List<GameEntry> Arrange( IReadOnlyList<GameEntry> games )
	{
		IEnumerable<GameEntry> shown = games.Where( IsShown );
		return Sort switch
		{
			SoftwareSort.RecentlyPlayed => [.. shown.OrderByDescending( game => GamePlayHistory.LastPlayedAt( game.Path ) )],
			SoftwareSort.PlayTimeLongest => [.. shown.OrderByDescending( game => GamePlayHistory.PlaySeconds( game.Path ) )],
			SoftwareSort.PlayTimeShortest => [.. shown.OrderBy( game => GamePlayHistory.PlaySeconds( game.Path ) )],
			_ => [.. shown]
		};
	}

	private bool IsShown( GameEntry game ) => (Systems.Count == 0 || Systems.Contains( game.SystemId ))
		&& (!OnlyUngrouped || !SoftwareGroups.Contains( game.Path ))
		&& game.DisplayTitle.Contains( Keyword, StringComparison.CurrentCultureIgnoreCase );
}
