namespace Emulotl.RetroAchievements;

public enum AchievementGroupKind
{
	Challenges,
	Recent,
	Close,
	Waiting,
	Locked,
	Unsupported,
	Unlocked
}

public sealed record AchievementGroup( AchievementGroupKind Kind, AchievementSet Set, Achievement[] Achievements )
{
	private const int RecentSeconds = 10 * 60;
	private const float ClosePercent = 80f;

	private static readonly AchievementGroupKind[] SetKinds = [AchievementGroupKind.Locked, AchievementGroupKind.Unsupported, AchievementGroupKind.Unlocked];

	public static AchievementGroup[] List( AchievementGame game, long now )
	{
		Dictionary<Achievement, AchievementGroupKind> kinds = game.Achievements.ToDictionary( x => x, x => KindOf( x, now ) );
		AchievementGroup[] groups =
		[
			Create( AchievementGroupKind.Challenges, null, Find( game.Achievements, AchievementGroupKind.Challenges ) ),
			Create( AchievementGroupKind.Recent, null, Find( game.Achievements, AchievementGroupKind.Recent ).OrderByDescending( x => x.UnlockTime ) ),
			Create( AchievementGroupKind.Close, null, Find( game.Achievements, AchievementGroupKind.Close ).OrderByDescending( x => x.ProgressPercent ).ThenBy( x => x.Id ) ),
			Create( AchievementGroupKind.Waiting, null, Find( game.Achievements, AchievementGroupKind.Waiting ) ),
			.. game.Sets.SelectMany( set => SetKinds.Select( kind => Create( kind, set, Find( set.Achievements, kind ) ) ) )
		];
		return [.. groups.Where( group => group.Achievements.Length > 0 )];

		IEnumerable<Achievement> Find( IReadOnlyList<Achievement> achievements, AchievementGroupKind kind ) => achievements.Where( x => kinds[x] == kind );
	}

	private static AchievementGroup Create( AchievementGroupKind kind, AchievementSet set, IEnumerable<Achievement> achievements ) => new( kind, set, [.. achievements] );

	private static AchievementGroupKind KindOf( Achievement achievement, long now )
	{
		if ( !achievement.IsSupported )
			return AchievementGroupKind.Unsupported;
		if ( achievement.UnlockTime >= now - RecentSeconds )
			return AchievementGroupKind.Recent;
		if ( achievement.UnlockTime != null )
			return achievement.IsWaitingForServer ? AchievementGroupKind.Waiting : AchievementGroupKind.Unlocked;
		if ( achievement.IsChallenge )
			return AchievementGroupKind.Challenges;
		return achievement.ProgressPercent >= ClosePercent ? AchievementGroupKind.Close : AchievementGroupKind.Locked;
	}
}
