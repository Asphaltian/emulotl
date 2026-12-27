using System.Collections.Concurrent;
using System.Text;

namespace Emulotl.RetroAchievements;

public enum AchievementEventType
{
	Unlocked,
	ProgressShown,
	ProgressHidden
}

public readonly record struct AchievementEvent( AchievementEventType Type, Achievement Achievement = null );

public sealed class AchievementGame
{
	private const int CoreFlag = 3;
	private const string CoreType = "core";
	private const int LongestActivity = 255;

	private readonly object _lock = new();
	private readonly AchievementRuntime _runtime = new();
	private readonly Achievement[] _achievements;
	private readonly Action<Memref> _disable;
	private Achievement _closest;
	private float _closestProgress;

	public uint Id { get; }
	public string Title { get; }
	public IReadOnlyList<AchievementSet> Sets { get; }
	public IReadOnlyList<Achievement> Achievements => _achievements;
	public ConcurrentQueue<AchievementEvent> Events { get; } = new();
	public int Frames { get; private set; }

	public AchievementGame( GameReply game, SessionReply session )
	{
		Id = game.GameId;
		Title = game.Title;
		_disable = Disable;
		Sets = ReadSets( game.Sets );
		_achievements = [.. Sets.SelectMany( set => set.Achievements )];
		if ( !string.IsNullOrEmpty( game.RichPresencePatch ) )
			ReadRichPresence( game.RichPresencePatch );
		ApplyUnlocks( session.HardcoreUnlocks );
		ApplyUnlocks( session.Unlocks );
	}

	private List<AchievementSet> ReadSets( SetReply[] replies )
	{
		List<AchievementSet> sets = [];
		foreach ( SetReply reply in replies )
			sets.Insert( reply.Type == CoreType ? 0 : sets.Count, CreateSet( reply ) );

		return sets;
	}

	private AchievementSet CreateSet( SetReply set )
	{
		Achievement[] achievements = [.. set.Achievements.Where( info => info.Flags == CoreFlag ).Select( Create )];
		return new AchievementSet( string.IsNullOrEmpty( set.Title ) ? Title : set.Title, set.ImageIconUrl, achievements );
	}

	private Achievement Create( AchievementReply info )
	{
		try
		{
			return new Achievement( info, _runtime.Add( info.Id, info.MemAddr ) );
		}
		catch ( FormatException )
		{
			return new Achievement( info, null );
		}
	}

	private void ReadRichPresence( string script )
	{
		try
		{
			_runtime.SetRichPresence( script );
		}
		catch ( FormatException ex )
		{
			Log.Warning( $"[Emulotl] Unreadable rich presence for {Title}: {ex.Message}" );
		}
	}

	private void ApplyUnlocks( UnlockReply[] unlocks )
	{
		foreach ( UnlockReply unlock in unlocks )
		{
			if ( _achievements.FirstOrDefault( x => x.Id == unlock.Id ) is { } achievement )
				achievement.UnlockTime = unlock.When;
		}
	}

	public void Start( IAchievementMemory memory )
	{
		_runtime.Pool.CheckAddresses( memory, _disable );
		foreach ( Achievement achievement in _achievements )
		{
			if ( achievement.UnlockTime != null && achievement.IsSupported )
				achievement.Trigger.State = TriggerState.Triggered;
		}
	}

	private void Disable( Memref memref )
	{
		foreach ( Achievement achievement in _achievements )
		{
			if ( achievement.Trigger?.Contains( memref ) == true )
				achievement.Trigger.State = TriggerState.Disabled;
		}
	}

	public void Evaluate( IAchievementMemory memory )
	{
		lock ( _lock )
		{
			_closest = null;
			_closestProgress = 0f;
			_runtime.Pool.Update( memory, _disable );
			foreach ( Achievement achievement in _achievements )
			{
				if ( achievement.Trigger is { IsActive: true } trigger )
					Evaluate( achievement, trigger );
			}

			if ( _closest != null )
				Events.Enqueue( new AchievementEvent( AchievementEventType.ProgressShown, _closest ) );
			_runtime.RichPresence?.Update();
			Frames++;
		}
	}

	private void Evaluate( Achievement achievement, Trigger trigger )
	{
		uint before = trigger.MeasuredValue;
		trigger.Evaluate();
		if ( trigger.State == TriggerState.Triggered )
			Events.Enqueue( new AchievementEvent( AchievementEventType.Unlocked, achievement ) );
		if ( !HasProgressed( trigger, before ) )
			return;

		float progress = (float)trigger.MeasuredValue / trigger.MeasuredTarget;
		if ( progress <= _closestProgress )
			return;

		_closest = achievement;
		_closestProgress = progress;
	}

	private static bool HasProgressed( Trigger trigger, uint before )
	{
		if ( trigger.MeasuredValue == before || before == Trigger.UnknownMeasurement )
			return false;
		if ( trigger.MeasuredTarget == 0 || trigger.MeasuredValue > trigger.MeasuredTarget )
			return false;
		if ( !trigger.IsActive || trigger.State == TriggerState.Waiting )
			return false;
		return !trigger.IsMeasuredAsPercent || PercentOf( trigger, before ) != PercentOf( trigger, trigger.MeasuredValue );
	}

	private static uint PercentOf( Trigger trigger, uint value ) => (uint)(value * 100UL / trigger.MeasuredTarget);

	public void Reset()
	{
		lock ( _lock )
			_runtime.Reset();
		Events.Enqueue( new AchievementEvent( AchievementEventType.ProgressHidden ) );
	}

	public byte[] SaveProgress()
	{
		lock ( _lock )
			return AchievementProgress.Save( _runtime );
	}

	public void LoadProgress( byte[] progress )
	{
		lock ( _lock )
		{
			if ( progress == null )
				_runtime.Reset();
			else
				AchievementProgress.Load( _runtime, progress );
		}
		Events.Enqueue( new AchievementEvent( AchievementEventType.ProgressHidden ) );
	}

	public string DescribeActivity()
	{
		string activity;
		lock ( _lock )
			activity = _runtime.RichPresence?.Describe() ?? "";
		while ( Encoding.UTF8.GetByteCount( activity ) > LongestActivity )
			activity = activity[..^1];
		return activity;
	}
}
