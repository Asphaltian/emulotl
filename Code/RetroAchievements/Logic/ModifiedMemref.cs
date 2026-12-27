namespace Emulotl.RetroAchievements;

public sealed class ModifiedMemref : Memref
{
	public Operand Parent;
	public Operand Modifier;

	public ConditionOperator Operator { get; }

	public bool IsIndirect => Operator == ConditionOperator.IndirectRead;

	public ModifiedMemref( MemorySize size, Operand parent, ConditionOperator with, Operand modifier )
	{
		Size = size;
		Type = size.IsFloat() ? ValueType.Float : ValueType.Unsigned;
		Parent = parent;
		Operator = with;
		Modifier = modifier;
	}

	public bool Matches( MemorySize size, in Operand parent, ConditionOperator with, in Operand modifier ) =>
		Size == size && Operator == with && Parent.Matches( parent ) && Modifier.Matches( modifier );

	public uint Compute( IAchievementMemory memory )
	{
		TypedValue value = Parent.Evaluate();
		TypedValue modifier = Modifier.Evaluate();
		switch ( Operator )
		{
			case ConditionOperator.IndirectRead:
				TryRead( memory, value.Plus( modifier ).As( ValueType.Unsigned ).Bits, Size, out uint read );
				return read;
			case ConditionOperator.SubtractParent:
				value = value.Negated().Plus( modifier );
				break;
			case ConditionOperator.AddAccumulator:
				value = value.Plus( modifier.As( value.Type ) );
				break;
			case ConditionOperator.SubtractAccumulator:
				value = value.Plus( modifier.Negated().As( value.Type ) );
				break;
			default:
				value = value.Combine( Operator, modifier );
				break;
		}
		return value.As( Type ).Bits;
	}

	public void RestoreFromOperands()
	{
		if ( IsIndirect )
		{
			Restore( Value, Prior, false );
			return;
		}

		uint value = Recombine( Parent.Evaluate(), Modifier.Evaluate() );
		uint prior = Recombine( Parent.EvaluatePrior(), Modifier.EvaluatePrior() );
		Restore( value, prior, Parent.HasChanged || Modifier.HasChanged );
	}

	private uint Recombine( TypedValue parent, TypedValue modifier )
	{
		TypedValue value = Operator == ConditionOperator.SubtractParent
			? parent.Negated().Plus( modifier )
			: parent.Combine( Operator, modifier );
		return value.As( Type ).Bits;
	}
}
