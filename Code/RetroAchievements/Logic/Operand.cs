namespace Emulotl.RetroAchievements;

public enum OperandType : byte
{
	None,
	Address,
	Delta,
	Constant,
	Float,
	Function,
	Prior,
	Bcd,
	Inverted,
	Recall,
}

public struct Operand
{
	public OperandType Type;
	public OperandType AccessType;
	public MemorySize Size;
	public Memref Memref;
	public uint Constant;
	public double Float;

	public static Operand FromConstant( uint value ) => new()
	{
		Type = OperandType.Constant,
		Size = MemorySize.Bits32,
		Constant = value,
	};

	public static Operand FromFloat( double value ) => new()
	{
		Type = OperandType.Float,
		Size = MemorySize.Float,
		Float = value,
	};

	public static Operand FromMemref( Memref memref, MemorySize size ) => new()
	{
		Type = OperandType.Address,
		AccessType = OperandType.Address,
		Size = size,
		Memref = memref,
	};

	public readonly Operand AsRecall()
	{
		Operand recall = this;
		recall.Type = OperandType.Recall;
		if ( Type != OperandType.Recall )
			recall.AccessType = Type;
		return recall;
	}

	public readonly bool IsMemref => ReadsMemory( Type );
	public readonly bool IsIndirect => IsMemref && Memref is ModifiedMemref { IsIndirect: true };
	public readonly bool HasChanged => IsMemref && Memref.HasChanged;
	public readonly bool IsMissingRecall => Type == OperandType.Recall && ReadsMemory( AccessType ) && Memref == null;

	public readonly bool IsDirectInteger =>
		Type is OperandType.Address or OperandType.Delta && Memref is not ModifiedMemref && !IsFloat;

	public readonly bool IsFloat => Type switch
	{
		OperandType.Float => true,
		OperandType.Recall => Size.IsFloat(),
		_ when !IsMemref => false,
		_ => Memref is ModifiedMemref { IsIndirect: false } ? Memref.Size.IsFloat() : Size.IsFloat(),
	};

	public static bool ReadsMemory( OperandType type ) =>
		type is not (OperandType.Constant or OperandType.Float or OperandType.Function or OperandType.Recall);

	public readonly bool Matches( in Operand other )
	{
		if ( Type != other.Type )
			return false;

		OperandType type = Type;
		if ( type == OperandType.Recall )
		{
			if ( AccessType != other.AccessType || IsMissingRecall || other.IsMissingRecall )
				return false;
			type = AccessType;
		}

		if ( type == OperandType.Constant )
			return Constant == other.Constant;
		if ( type == OperandType.Float )
			return Float == other.Float;

		return Size == other.Size && Memref == other.Memref;
	}

	public readonly TypedValue Evaluate()
	{
		OperandType type = Type == OperandType.Recall ? AccessType : Type;
		switch ( type )
		{
			case OperandType.Constant:
				return new TypedValue( Constant, ValueType.Unsigned );
			case OperandType.Float:
				return new TypedValue( (float)Float );
			case OperandType.Function:
				return new TypedValue( 0, ValueType.Unsigned );
		}

		if ( Memref == null )
			return new TypedValue( 0, ValueType.Unsigned );

		return Decode( type switch
		{
			OperandType.Delta => Memref.Previous,
			OperandType.Prior => Memref.Prior,
			_ => Memref.Value,
		} );
	}

	public readonly TypedValue EvaluatePrior() => IsMemref ? Decode( Memref.Prior ) : Evaluate();

	public readonly uint ReadInteger() =>
		new TypedValue( Type == OperandType.Delta ? Memref.Previous : Memref.Value, ValueType.Unsigned ).Decode( Size ).Bits;

	private readonly TypedValue Decode( uint bits )
	{
		TypedValue value = new TypedValue( bits, Memref.Type ).Decode( Size );
		if ( value.Type != ValueType.Unsigned )
			return value;

		return Type switch
		{
			OperandType.Bcd => new TypedValue( FromBcd( value.Bits ), ValueType.Unsigned ),
			OperandType.Inverted => new TypedValue( value.Bits ^ InvertedBits( Size ), ValueType.Unsigned ),
			_ => value,
		};
	}

	private static uint FromBcd( uint value )
	{
		uint result = 0;
		for ( int shift = 28; shift >= 0; shift -= 4 )
			result = result * 10 + ((value >> shift) & 0x0F);
		return result;
	}

	private static uint InvertedBits( MemorySize size ) => size switch
	{
		MemorySize.Low4 or MemorySize.High4 => 0x0F,
		>= MemorySize.Bit0 and <= MemorySize.BitCount => 0x01,
		_ => size.Mask(),
	};
}
