using System.Buffers.Binary;
using System.Numerics;

namespace Emulotl.RetroAchievements;

public enum ValueType : byte
{
	None,
	Unsigned,
	Signed,
	Float,
}

public struct TypedValue
{
	private const float Epsilon = 1.1920929e-7f;

	public uint Bits;
	public ValueType Type;

	public TypedValue( uint bits, ValueType type )
	{
		Bits = bits;
		Type = type;
	}

	public TypedValue( float value ) : this( BitConverter.SingleToUInt32Bits( value ), ValueType.Float ) { }

	public readonly int Signed => (int)Bits;
	public readonly float Float => BitConverter.UInt32BitsToSingle( Bits );

	private readonly bool IsZero => Type == ValueType.Float ? Float == 0 : Bits == 0;

	public readonly TypedValue As( ValueType type )
	{
		if ( type == Type )
			return this;

		if ( type == ValueType.Float )
		{
			return new TypedValue( Type switch
			{
				ValueType.Unsigned => (float)Bits,
				ValueType.Signed => (float)Signed,
				_ => 0f,
			} );
		}

		uint bits = Type switch
		{
			ValueType.Float when type == ValueType.Unsigned => ToUnsigned( Float ),
			ValueType.Float => ToSigned( Float ),
			ValueType.None => 0,
			_ => Bits,
		};
		return new TypedValue( bits, type );
	}

	public static uint ToUnsigned( double value ) => value is >= long.MinValue and < long.MaxValue ? (uint)(long)value : 0;

	private static uint ToSigned( float value ) => (uint)(value is >= int.MinValue and < 2147483648f ? (int)value : int.MinValue);

	public readonly TypedValue Negated() => Type switch
	{
		ValueType.Float => new TypedValue( -Float ),
		ValueType.None => this,
		_ => new TypedValue( (uint)-Signed, ValueType.Signed ),
	};

	public readonly TypedValue Plus( TypedValue amount )
	{
		if ( Type == ValueType.None )
			return amount;

		if ( Type == ValueType.Float || amount.Type == ValueType.Float )
			return new TypedValue( As( ValueType.Float ).Float + amount.As( ValueType.Float ).Float );

		return new TypedValue( Bits + amount.As( Type ).Bits, Type );
	}

	public readonly TypedValue Combine( ConditionOperator with, TypedValue amount )
	{
		switch ( with )
		{
			case ConditionOperator.Add:
				return Plus( amount );
			case ConditionOperator.Subtract:
				return Plus( amount.Negated() );
			case ConditionOperator.And:
				return new TypedValue( As( ValueType.Unsigned ).Bits & amount.As( ValueType.Unsigned ).Bits, ValueType.Unsigned );
			case ConditionOperator.Xor:
				return new TypedValue( As( ValueType.Unsigned ).Bits ^ amount.As( ValueType.Unsigned ).Bits, ValueType.Unsigned );
			case ConditionOperator.Multiply:
				return Multiply( amount );
			case ConditionOperator.Divide:
			case ConditionOperator.Modulo:
				return Divide( amount, with == ConditionOperator.Modulo );
			default:
				return this;
		}
	}

	private readonly TypedValue Multiply( TypedValue amount )
	{
		if ( Type == ValueType.None || amount.Type == ValueType.None )
			return default;

		if ( Type == ValueType.Float || amount.Type == ValueType.Float )
			return new TypedValue( As( ValueType.Float ).Float * amount.As( ValueType.Float ).Float );

		return new TypedValue( Bits * amount.Bits, Type );
	}

	private readonly TypedValue Divide( TypedValue amount, bool wantsRemainder )
	{
		if ( amount.Type == ValueType.None || amount.IsZero )
			return default;

		if ( amount.Type == ValueType.Unsigned )
		{
			if ( Type == ValueType.None )
				return default;
			if ( Type == ValueType.Unsigned )
				return new TypedValue( wantsRemainder ? Bits % amount.Bits : Bits / amount.Bits, Type );
		}

		float value = As( ValueType.Float ).Float;
		float divisor = amount.As( ValueType.Float ).Float;
		return new TypedValue( wantsRemainder ? value % divisor : value / divisor );
	}

	public readonly bool Compare( ConditionOperator with, TypedValue other )
	{
		ValueType type = other.Type == ValueType.Float ? ValueType.Float : Type;
		TypedValue left = As( type );
		TypedValue right = other.As( type );
		return type switch
		{
			ValueType.Unsigned => Holds( with, left.Bits.CompareTo( right.Bits ) ),
			ValueType.Signed => Holds( with, left.Signed.CompareTo( right.Signed ) ),
			ValueType.Float => with != ConditionOperator.None && Holds( with, CompareFloats( left.Float, right.Float ) ),
			_ => true,
		};
	}

	public static bool Holds( ConditionOperator with, int order ) => with switch
	{
		ConditionOperator.Equal => order == 0,
		ConditionOperator.NotEqual => order != 0,
		ConditionOperator.Less => order < 0,
		ConditionOperator.LessOrEqual => order <= 0,
		ConditionOperator.Greater => order > 0,
		ConditionOperator.GreaterOrEqual => order >= 0,
		_ => true,
	};

	private static int CompareFloats( float left, float right )
	{
		if ( left == right )
			return 0;

		float threshold = MathF.Min( MathF.Abs( left ), MathF.Abs( right ) ) * Epsilon;
		float difference = left - right;
		if ( MathF.Abs( difference ) <= threshold )
			return 0;

		return difference > threshold ? 1 : -1;
	}

	public readonly TypedValue Decode( MemorySize size )
	{
		uint bits = Bits;
		return size switch
		{
			MemorySize.Bits8 => new TypedValue( bits & 0xFF, Type ),
			MemorySize.Bits16 => new TypedValue( bits & 0xFFFF, Type ),
			MemorySize.Bits24 => new TypedValue( bits & 0xFFFFFF, Type ),
			MemorySize.Low4 => new TypedValue( bits & 0x0F, Type ),
			MemorySize.High4 => new TypedValue( (bits >> 4) & 0x0F, Type ),
			>= MemorySize.Bit0 and <= MemorySize.Bit7 => new TypedValue( (bits >> (size - MemorySize.Bit0)) & 1, Type ),
			MemorySize.BitCount => new TypedValue( (uint)BitOperations.PopCount( bits & 0xFF ), Type ),
			MemorySize.Bits16BigEndian => new TypedValue( BinaryPrimitives.ReverseEndianness( (ushort)bits ), Type ),
			MemorySize.Bits24BigEndian => new TypedValue( BinaryPrimitives.ReverseEndianness( bits << 8 ), Type ),
			MemorySize.Bits32BigEndian => new TypedValue( BinaryPrimitives.ReverseEndianness( bits ), Type ),
			MemorySize.Float => DecodeFloat( bits ),
			MemorySize.FloatBigEndian => DecodeFloat( BinaryPrimitives.ReverseEndianness( bits ) ),
			MemorySize.Double32 => DecodeDouble( bits ),
			MemorySize.Double32BigEndian => DecodeDouble( BinaryPrimitives.ReverseEndianness( bits ) ),
			MemorySize.Mbf32 => DecodeMicrosoft( BinaryPrimitives.ReverseEndianness( bits ) ),
			MemorySize.Mbf32LittleEndian => DecodeMicrosoft( bits ),
			_ => this,
		};
	}

	private static TypedValue DecodeFloat( uint bits ) =>
		BuildFloat( bits & 0x7FFFFF, (int)((bits >> 23) & 0xFF) - 127, (bits & 0x80000000) != 0 );

	private static TypedValue DecodeDouble( uint bits ) =>
		BuildFloat( (bits & 0xFFFFF) << 3, (int)((bits >> 20) & 0x7FF) - 1023, (bits & 0x80000000) != 0 );

	private static TypedValue DecodeMicrosoft( uint bits )
	{
		uint mantissa = bits & 0x7FFFFF;
		uint exponent = bits >> 24;
		bool isNegative = (bits & 0x800000) != 0;
		if ( mantissa == 0 && exponent == 0 )
			return new TypedValue( isNegative ? -0f : 0f );

		return BuildFloat( mantissa, (int)exponent - 129, isNegative );
	}

	private static TypedValue BuildFloat( uint mantissa, int exponent, bool isNegative )
	{
		double value = exponent switch
		{
			> 127 => mantissa == 0 ? double.PositiveInfinity : double.NaN,
			-127 => Math.ScaleB( mantissa, -149 ),
			_ => Math.ScaleB( mantissa | 0x800000, exponent - 23 ),
		};
		return new TypedValue( (float)(isNegative ? -value : value) );
	}
}
