namespace Emulotl.RetroAchievements;

public sealed class AchievementSet( string title, string icon, IReadOnlyList<Achievement> achievements )
{
	public string Title => title;
	public string Icon => icon;
	public IReadOnlyList<Achievement> Achievements => achievements;
	public bool IsCompleted { get; set; }

	public int Total => achievements.Count( x => !x.IsWarning );
	public int Unlocked => achievements.Count( x => !x.IsWarning && x.UnlockTime != null );
}
