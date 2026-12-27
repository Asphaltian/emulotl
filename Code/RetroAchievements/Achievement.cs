namespace Emulotl.RetroAchievements;

public sealed class Achievement( AchievementReply info, Trigger trigger )
{
	private const uint FirstWarningId = 101000001;
	private const string MissableMark = "[m]";
	private const string BadgeAddress = "https://media.retroachievements.org/Badge/";

	public uint Id => info.Id;
	public string Title { get; } = TrimMark( info.Title );
	public string Description => info.Description;
	public int Points => info.Points;
	public Trigger Trigger => trigger;
	public long? UnlockTime { get; set; }
	public bool IsWaitingForServer { get; set; }

	public bool IsWarning => Id >= FirstWarningId;
	public bool IsSupported => trigger is { State: not TriggerState.Disabled };
	public bool IsChallenge => trigger is { State: TriggerState.Primed };
	public string UnlockedBadge => string.IsNullOrEmpty( info.BadgeUrl ) ? $"{BadgeAddress}{info.BadgeName}.png" : info.BadgeUrl;
	public string LockedBadge => string.IsNullOrEmpty( info.BadgeLockedUrl ) ? $"{BadgeAddress}{info.BadgeName}_lock.png" : info.BadgeLockedUrl;
	public string Badge => UnlockTime == null ? LockedBadge : UnlockedBadge;

	public float ProgressPercent
	{
		get
		{
			uint measured = MeasuredValue;
			return measured == 0 ? 0f : measured * 100f / trigger.MeasuredTarget;
		}
	}

	private uint MeasuredValue
	{
		get
		{
			if ( trigger is not { MeasuredTarget: > 0 } || trigger.MeasuredValue == Trigger.UnknownMeasurement )
				return 0;
			return Math.Min( trigger.MeasuredValue, trigger.MeasuredTarget );
		}
	}

	public string DescribeProgress()
	{
		uint measured = MeasuredValue;
		if ( measured == 0 || UnlockTime != null )
			return null;
		if ( !trigger.IsMeasuredAsPercent )
			return $"{Group( measured )}/{Group( trigger.MeasuredTarget )}";

		int percent = (int)ProgressPercent;
		return percent > 0 ? $"{percent}%" : null;
	}

	private static string Group( uint value ) => ValueFormat.Unsigned.Format( new TypedValue( value, ValueType.Unsigned ) );

	private static string TrimMark( string title )
	{
		if ( title.StartsWith( MissableMark ) )
			return title[MissableMark.Length..].TrimStart( ' ' );
		return title.EndsWith( MissableMark ) ? title[..^MissableMark.Length].TrimEnd( ' ' ) : title;
	}
}
