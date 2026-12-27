namespace Emulotl.RetroAchievements;

public sealed class Variable : Memref
{
	private readonly ConditionSet[] _clauses;

	public string Name { get; }
	public ConditionSet FirstClause => _clauses[0];

	public Variable( string name, ConditionSet[] clauses )
	{
		Name = name;
		Size = MemorySize.Variable;
		_clauses = clauses;
		Type = clauses[0].Conditions.First( x => x.Type == ConditionType.Measured ).First.IsFloat
			? ValueType.Float
			: ValueType.Unsigned;
	}

	public void Update()
	{
		TypedValue highest = default;
		foreach ( ConditionSet clause in _clauses )
		{
			ConditionState state = default;
			clause.Evaluate( ref state );
			if ( state.IsPaused )
				continue;

			if ( state.WasReset )
				clause.ResetHits();

			TypedValue value = state.MeasuredValue;
			if ( value.Type == ValueType.None )
				continue;

			if ( highest.Type == ValueType.None || value.Compare( ConditionOperator.Greater, highest ) )
				highest = value;
		}

		if ( highest.Type == ValueType.None )
			return;

		Update( highest.Bits );
		Type = highest.Type;
	}

	public void Reset()
	{
		foreach ( ConditionSet clause in _clauses )
			clause.ResetHits();
		Restore( 0, 0, false );
	}
}
