namespace Emulotl.RetroAchievements;

public enum TriggerState : byte
{
	Inactive,
	Waiting,
	Active,
	Paused,
	Reset,
	Triggered,
	Primed,
	Disabled,
}

public sealed class Trigger
{
	public const uint UnknownMeasurement = uint.MaxValue;

	private readonly ConditionSet _core;
	private readonly ConditionSet[] _alternatives;
	private readonly ConditionSet[] _all;
	private bool _hasHits;

	public TriggerState State { get; set; } = TriggerState.Waiting;
	public uint MeasuredValue { get; set; }
	public uint MeasuredTarget { get; }
	public bool IsMeasuredAsPercent { get; }

	public IReadOnlyList<ConditionSet> ConditionSets => _all;
	public bool HasRequiredHits { get; }
	public bool IsActive => State is not (TriggerState.Disabled or TriggerState.Inactive or TriggerState.Triggered);

	public Trigger( ConditionSet core, ConditionSet[] alternatives, uint measuredTarget, bool isMeasuredAsPercent )
	{
		_core = core;
		_alternatives = alternatives;
		_all = core == null ? alternatives : [core, .. alternatives];
		MeasuredTarget = measuredTarget;
		IsMeasuredAsPercent = isMeasuredAsPercent;
		HasRequiredHits = _all.Any( set => set.Conditions.Any( x => x.HasHitTarget ) );
		Reset();
	}

	public bool Contains( Memref memref ) => _all.Any( set => set.Contains( memref ) );

	public void Reset()
	{
		ResetHits();
		State = TriggerState.Waiting;
		if ( MeasuredTarget != 0 )
			MeasuredValue = UnknownMeasurement;
		_hasHits = false;
	}

	private void ResetHits()
	{
		foreach ( ConditionSet set in _all )
			set.ResetHits();
	}

	public bool Test()
	{
		State = TriggerState.Active;
		Evaluate();
		return State == TriggerState.Triggered;
	}

	public void Evaluate()
	{
		if ( !IsActive )
			return;

		ConditionState state = default;
		bool isTrue = true;
		bool isPrimed = true;
		bool isPaused = false;
		TypedValue measured = default;
		bool isMeasuredFromHits = false;

		if ( _core != null )
		{
			isTrue = _core.Evaluate( ref state );
			isPrimed = state.IsPrimed;
			isPaused = state.IsPaused;
			measured = state.MeasuredValue;
			isMeasuredFromHits = state.IsMeasuredFromHits;
		}

		if ( _alternatives.Length > 0 )
		{
			bool isAnyTrue = false;
			bool isAnyPrimed = false;
			bool areAllPaused = true;
			foreach ( ConditionSet alternative in _alternatives )
			{
				isAnyTrue |= alternative.Evaluate( ref state );
				isAnyPrimed |= state.IsPrimed;
				areAllPaused &= state.IsPaused;

				if ( state.MeasuredValue.Type == ValueType.None )
					continue;

				if ( measured.Type == ValueType.None || state.MeasuredValue.Compare( ConditionOperator.Greater, measured ) )
				{
					measured = state.MeasuredValue;
					isMeasuredFromHits = state.IsMeasuredFromHits;
				}
			}

			isTrue &= isAnyTrue;
			isPrimed &= isAnyPrimed;
			isPaused |= areAllPaused;
		}

		if ( !isPaused && measured.Type != ValueType.None )
			MeasuredValue = measured.As( ValueType.Unsigned ).Bits;

		if ( state.WasReset )
		{
			if ( isMeasuredFromHits || (isPaused && _all.Any( x => x.IsPaused && x.MeasuresHits( MeasuredValue ) )) )
				MeasuredValue = 0;

			ResetHits();
			if ( _hasHits )
			{
				_hasHits = false;
				if ( State == TriggerState.Primed )
					State = TriggerState.Active;
				return;
			}

			state.HasHits = false;
			isPrimed = false;
		}
		else if ( isTrue )
		{
			if ( State == TriggerState.Waiting )
				Reset();
			else
				State = TriggerState.Triggered;
			return;
		}

		_hasHits = state.HasHits;
		State = isPaused ? TriggerState.Paused : isPrimed ? TriggerState.Primed : TriggerState.Active;
	}
}
