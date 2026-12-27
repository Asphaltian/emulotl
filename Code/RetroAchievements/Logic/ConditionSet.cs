namespace Emulotl.RetroAchievements;

public sealed class ConditionSet
{
	private readonly Condition[] _conditions;
	private readonly Condition[] _pause;
	private readonly Condition[] _reset;
	private readonly Condition[] _hitTarget;
	private readonly Condition[] _measured;
	private readonly Condition[] _other;

	public IReadOnlyList<Condition> Conditions => _conditions;
	public bool HasPause => _pause.Length > 0;
	public bool IsPaused { get; set; }

	public bool IsSingleMeasurement => _measured.Length == 1 && _measured[0].RequiredHits == 0
		&& _pause.Length + _reset.Length + _hitTarget.Length + _other.Length == 0;

	private enum Group
	{
		Pause,
		Reset,
		HitTarget,
		Measured,
		Other,
		Chained,
		Memref,
	}

	private ConditionSet( Condition[] conditions, Condition[] measured )
	{
		_conditions = conditions;
		_measured = measured;
		_pause = _reset = _hitTarget = _other = [];
	}

	public ConditionSet( Condition[] conditions )
	{
		Group[] groups = new Group[conditions.Length];
		Group next = Group.Other;
		for ( int i = conditions.Length - 1; i >= 0; i-- )
		{
			groups[i] = GroupOf( conditions[i] );
			if ( groups[i] == Group.Chained )
				groups[i] = next;
			else if ( groups[i] != Group.Memref )
				next = groups[i];
		}

		Condition[] InGroup( Group group ) => conditions.Where( ( _, i ) => groups[i] == group ).ToArray();
		_conditions = conditions;
		_pause = InGroup( Group.Pause );
		_reset = InGroup( Group.Reset );
		_hitTarget = InGroup( Group.HitTarget );
		_measured = InGroup( Group.Measured );
		_other = InGroup( Group.Other );
		ShareRemembered();
	}

	public static ConditionSet FromSum( Condition[] terms ) => new( terms, terms );

	private static Group GroupOf( Condition condition ) => condition.Type switch
	{
		ConditionType.PauseIf => Group.Pause,
		ConditionType.ResetIf => Group.Reset,
		ConditionType.Measured or ConditionType.MeasuredIf => Group.Measured,
		ConditionType.AddAddress or ConditionType.AddSource or ConditionType.SubSource => Group.Memref,
		ConditionType.Standard or ConditionType.Trigger => condition.RequiredHits != 0 ? Group.HitTarget : Group.Other,
		_ => Group.Chained,
	};

	private void ShareRemembered()
	{
		if ( !HasPause || !_conditions.Any( x => x.Type == ConditionType.Remember ) )
			return;

		Condition remembered = null;
		foreach ( Condition condition in _pause )
		{
			if ( condition.Type == ConditionType.Remember )
			{
				remembered = condition;
			}
			else if ( remembered == null )
			{
				Forget( ref condition.First );
				Forget( ref condition.Second );
			}
		}

		if ( remembered == null )
			return;

		foreach ( Condition condition in _conditions )
		{
			if ( !_pause.Contains( condition ) )
			{
				FillRecall( ref condition.First, remembered.First );
				FillRecall( ref condition.Second, remembered.First );
			}

			if ( condition.Type == ConditionType.Remember )
				break;
		}
	}

	private static void Forget( ref Operand operand )
	{
		if ( operand.Type == OperandType.Recall && Operand.ReadsMemory( operand.AccessType ) )
			operand.Memref = null;
	}

	private static void FillRecall( ref Operand operand, in Operand remembered )
	{
		if ( operand.IsMissingRecall )
		{
			operand = remembered.AsRecall();
		}
		else if ( operand.IsMemref && operand.Memref is ModifiedMemref modified )
		{
			FillRecall( ref modified.Parent, remembered );
			FillRecall( ref modified.Modifier, remembered );
		}
	}

	public bool Evaluate( ref ConditionState state )
	{
		state.Begin();

		Run( _pause, ref state );
		IsPaused = state.IsPaused;
		if ( IsPaused )
			return false;

		Run( _reset, ref state );
		if ( !state.WasReset )
			Run( _hitTarget, ref state );

		Measure( ref state );

		if ( state.IsTrue || !state.WasReset )
			Run( _other, ref state );

		return state.IsTrue;
	}

	private void Measure( ref ConditionState state )
	{
		if ( state.WasReset )
			ResetHits( _measured );

		Run( _measured, ref state );

		bool isDiscarded = !state.CanMeasure || (state.IsMeasuredFromHits && state.WasReset);
		if ( isDiscarded && state.MeasuredValue.Type != ValueType.None )
			state.MeasuredValue = new TypedValue( 0, ValueType.Unsigned );
	}

	private static void Run( Condition[] conditions, ref ConditionState state )
	{
		foreach ( Condition condition in conditions )
		{
			if ( condition.IsHandledByMemref )
				continue;

			bool holds = condition.Tally( ref state );
			switch ( condition.Type )
			{
				case ConditionType.AndNext:
					state.AndNext = holds;
					break;
				case ConditionType.OrNext:
					state.OrNext = holds;
					break;
				case ConditionType.ResetNextIf:
					state.ResetNext = holds;
					break;
				case ConditionType.AddHits:
					state.AddedHits += (int)condition.Hits;
					state.ResetNext = false;
					break;
				case ConditionType.SubHits:
					state.AddedHits -= (int)condition.Hits;
					state.ResetNext = false;
					break;
				default:
					Finish( condition, holds, ref state );
					if ( state.IsPaused )
						return;
					break;
			}
		}
	}

	private static void Finish( Condition condition, bool holds, ref ConditionState state )
	{
		uint hits = condition.Hits;
		if ( condition.RequiredHits != 0 )
		{
			hits = (uint)Math.Max( (int)hits + state.AddedHits, 0 );
			holds = hits >= condition.RequiredHits;
			state.AddedHits = 0;
		}
		state.ResetNext = false;

		switch ( condition.Type )
		{
			case ConditionType.PauseIf:
				if ( holds )
				{
					state.IsPaused = true;
					state.IsTrue = state.IsPrimed = false;
				}
				else if ( condition.RequiredHits == 0 )
				{
					condition.Hits = 0;
				}
				break;

			case ConditionType.ResetIf:
				if ( holds )
				{
					condition.Result |= Condition.CausedResetFlag;
					state.WasReset = true;
					state.IsTrue = state.IsPrimed = false;
				}
				break;

			case ConditionType.Trigger:
				state.IsTrue &= holds;
				break;

			case ConditionType.MeasuredIf:
				state.CanMeasure &= holds;
				state.IsTrue &= holds;
				state.IsPrimed &= holds;
				break;

			case ConditionType.Measured:
				state.IsMeasuredFromHits = condition.RequiredHits != 0;
				state.MeasuredValue = state.IsMeasuredFromHits
					? new TypedValue( hits, ValueType.Unsigned )
					: condition.First.Evaluate();
				state.IsTrue &= holds;
				state.IsPrimed &= holds;
				break;

			default:
				state.IsTrue &= holds;
				state.IsPrimed &= holds;
				break;
		}
	}

	public bool MeasuresHits( uint value ) =>
		_conditions.Any( x => x.Type == ConditionType.Measured && x.RequiredHits != 0 && x.Hits == value );

	public bool Contains( Memref memref ) => _conditions.Any( x => x.Contains( memref ) );

	public void ResetHits() => ResetHits( _conditions );

	private static void ResetHits( Condition[] conditions )
	{
		foreach ( Condition condition in conditions )
			condition.Hits = 0;
	}
}
