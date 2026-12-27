namespace Emulotl.RetroAchievements;

public enum ConditionType : byte
{
	Standard,
	PauseIf,
	ResetIf,
	MeasuredIf,
	Trigger,
	Measured,
	AddSource,
	SubSource,
	AddAddress,
	Remember,
	AddHits,
	SubHits,
	ResetNextIf,
	AndNext,
	OrNext,
}

public enum ConditionOperator : byte
{
	None,
	Equal,
	NotEqual,
	Less,
	LessOrEqual,
	Greater,
	GreaterOrEqual,
	Multiply,
	Divide,
	And,
	Xor,
	Modulo,
	Add,
	Subtract,
	SubtractParent,
	AddAccumulator,
	SubtractAccumulator,
	IndirectRead,
}

public sealed class Condition
{
	public const byte IsTrueFlag = 1;
	public const byte CausedResetFlag = 2;

	public ConditionType Type;
	public ConditionOperator Operator;
	public Operand First;
	public Operand Second;
	public uint RequiredHits;
	public bool HasHitTarget;

	public uint Hits { get; set; }
	public byte Result { get; set; }

	public bool IsComparison => Operator is >= ConditionOperator.Equal and <= ConditionOperator.GreaterOrEqual;
	public bool IsArithmetic => Operator is >= ConditionOperator.Multiply and <= ConditionOperator.Subtract;

	public bool IsHandledByMemref =>
		Type is ConditionType.AddSource or ConditionType.SubSource or ConditionType.AddAddress or ConditionType.Remember;

	public bool Contains( Memref memref ) => Reads( First, memref ) || Reads( Second, memref );

	private static bool Reads( in Operand operand, Memref memref ) => operand.IsMemref && operand.Memref == memref;

	public bool Tally( ref ConditionState state )
	{
		bool holds = Test();
		Result = holds ? IsTrueFlag : (byte)0;

		if ( state.ResetNext )
		{
			state.WasHitReset |= Hits != 0;
			Hits = 0;
			holds = false;
		}
		else
		{
			holds = (holds && state.AndNext) || state.OrNext;
			if ( holds )
			{
				state.HasHits = true;
				if ( RequiredHits == 0 )
				{
					Hits++;
				}
				else if ( Hits < RequiredHits )
				{
					Hits++;
					holds = Hits == RequiredHits;
				}
			}
			else if ( Hits > 0 )
			{
				state.HasHits = true;
				holds = Hits == RequiredHits;
			}
		}

		state.AndNext = true;
		state.OrNext = false;
		return holds;
	}

	private bool Test()
	{
		if ( IsArithmetic )
			return true;

		if ( IsComparison && First.IsDirectInteger )
		{
			if ( Second.Type == OperandType.Constant )
				return TypedValue.Holds( Operator, First.ReadInteger().CompareTo( Second.Constant ) );

			if ( Second.IsDirectInteger )
			{
				bool isAcrossFrames = First.Type != Second.Type && First.Memref == Second.Memref;
				if ( isAcrossFrames && !First.Memref.HasChanged )
					return TypedValue.Holds( Operator, 0 );
				if ( isAcrossFrames || (First.Type == OperandType.Address && Second.Type == OperandType.Address) )
					return TypedValue.Holds( Operator, First.ReadInteger().CompareTo( Second.ReadInteger() ) );
			}
		}

		return First.Evaluate().Compare( Operator, Second.Evaluate() );
	}
}
