namespace Emulotl.RetroAchievements;

public sealed class DefinitionParser
{
	private const int LongestTerm = 61;

	private readonly DefinitionReader _reader;
	private readonly MemrefPool _pool;

	private Operand _source;
	private ConditionOperator _sourceOperator;
	private Operand _pointer;
	private Operand _remembered;
	private uint _measuredTarget;
	private bool _isMeasuredAsPercent;
	private bool _isValue;

	private DefinitionParser( DefinitionReader reader, MemrefPool pool )
	{
		_reader = reader;
		_pool = pool;
	}

	public static Trigger ParseTrigger( string definition, MemrefPool pool )
	{
		(int, int) mark = pool.Mark();
		try
		{
			return ParseTrigger( new DefinitionReader( definition ), pool );
		}
		catch ( FormatException )
		{
			pool.ReturnTo( mark );
			throw;
		}
	}

	public static Trigger ParseTrigger( DefinitionReader reader, MemrefPool pool ) =>
		new DefinitionParser( reader, pool ).ParseTrigger();

	public static ConditionSet[] ParseValue( DefinitionReader reader, MemrefPool pool ) =>
		new DefinitionParser( reader, pool ) { _isValue = true }.ParseValue();

	private Trigger ParseTrigger()
	{
		ConditionSet core = _reader.IsAtAlternative ? null : ParseConditionSet();
		List<ConditionSet> alternatives = [];
		while ( _reader.IsAtAlternative )
		{
			_reader.Position++;
			alternatives.Add( ParseConditionSet() );
		}
		return new Trigger( core, [.. alternatives], _measuredTarget, _isMeasuredAsPercent );
	}

	private ConditionSet[] ParseValue()
	{
		bool isSum = _reader.Peek( 1 ) != ':';
		List<ConditionSet> clauses = [];
		do
		{
			_measuredTarget = 0;
			clauses.Add( isSum ? ParseSum() : ParseConditionSet() );
			if ( !isSum && (_reader.IsAtAlternative || _measuredTarget == 0) )
				throw new FormatException( "A value needs exactly one measured condition per clause" );
		} while ( _reader.TryRead( '$' ) );
		return [.. clauses];
	}

	private ConditionSet ParseConditionSet()
	{
		_source = default;
		_sourceOperator = ConditionOperator.None;
		_pointer = default;
		_remembered = default;

		if ( _reader.IsAtAlternative || _reader.Current == '\0' )
			return new ConditionSet( [] );

		uint target = 0;
		List<Condition> conditions = [];
		do
		{
			Condition condition = ParseCondition( _reader );
			if ( condition.Type == ConditionType.Measured )
				target = Measure( condition, target );
			else if ( _isValue && condition.Type is ConditionType.Standard or ConditionType.Trigger )
				throw new FormatException( $"{condition.Type} conditions don't belong in a value" );

			Link( condition );
			conditions.Add( condition );
		} while ( _reader.TryRead( '_' ) );
		return new ConditionSet( [.. conditions] );
	}

	private uint Measure( Condition condition, uint earlierTarget )
	{
		if ( earlierTarget != 0 )
			throw new FormatException( "Only one condition of a group can be measured" );

		if ( !_isValue && condition.Operator == ConditionOperator.None )
			throw new FormatException( "A measured condition needs a comparison" );

		uint target = condition.Second.Constant;
		if ( _isValue )
		{
			target = uint.MaxValue;
			if ( condition.IsComparison )
				condition.RequiredHits = target;
		}
		else if ( condition.RequiredHits != 0 )
		{
			target = condition.RequiredHits;
		}
		else if ( condition.Second.Type == OperandType.Float )
		{
			target = TypedValue.ToUnsigned( condition.Second.Float );
		}
		else if ( condition.Second.Type != OperandType.Constant )
		{
			throw new FormatException( "A measured condition needs a fixed target" );
		}

		if ( _measuredTarget != 0 && _measuredTarget != target )
			throw new FormatException( "Every measured condition needs the same target" );

		_measuredTarget = target;
		return target;
	}

	private ConditionSet ParseSum()
	{
		List<Condition> terms = [];
		do
			terms.Add( ParseTerm() );
		while ( _reader.TryRead( '_' ) );

		if ( terms[^1].Type != ConditionType.Measured )
			terms.Add( ParseTerm( "M:0" ) );
		return ConditionSet.FromSum( [.. terms] );
	}

	private Condition ParseTerm()
	{
		string term = "";
		bool isSubtracted = false;
		for ( char character = _reader.Current; character is not ('_' or '$' or '\0' or ':' or ')'); character = _reader.Current )
		{
			term += _reader.Read();
			if ( character != '*' )
				continue;

			isSubtracted |= _reader.TryRead( '-' );
			int digits = _reader.Current == '+' ? 1 : 0;
			while ( char.IsAsciiDigit( _reader.Peek( digits ) ) )
				digits++;
			if ( _reader.Peek( digits ) == '.' )
				term += 'f';
		}

		if ( term.Length > LongestTerm )
			throw new FormatException( "A term of the value is too long" );

		char type = isSubtracted ? 'B' : _reader.Current == '_' ? 'A' : 'M';
		return ParseTerm( $"{type}:{term}" );
	}

	private Condition ParseTerm( string text )
	{
		DefinitionReader reader = new( text );
		Condition term = ParseCondition( reader );
		if ( reader.Current != '\0' )
			throw new FormatException( $"'{text}' isn't a value" );

		if ( term.Type == ConditionType.Measured && term.IsComparison )
			term.Operator = ConditionOperator.None;
		Link( term );
		return term;
	}

	private Condition ParseCondition( DefinitionReader reader )
	{
		Condition condition = new() { Type = ParseType( reader ) };
		condition.First = ParseOperand( reader );
		condition.Operator = ParseOperator( reader );

		if ( condition.Operator == ConditionOperator.None )
		{
			if ( !condition.IsHandledByMemref && condition.Type != ConditionType.Measured )
				throw new FormatException( $"{condition.Type} conditions need a comparison" );

			condition.Second = Operand.FromConstant( 1 );
			return condition;
		}

		bool isIgnored = condition.IsHandledByMemref && condition.IsComparison;
		if ( isIgnored && condition.Type == ConditionType.Remember )
			throw new FormatException( "A comparison can't be remembered" );

		condition.Second = ParseOperand( reader );
		condition.HasHitTarget = !isIgnored && reader.Current is '(' or '.';
		condition.RequiredHits = ParseHitTarget( reader );
		if ( isIgnored )
		{
			condition.Operator = ConditionOperator.None;
			condition.Second = Operand.FromConstant( 0 );
			condition.RequiredHits = 0;
		}
		return condition;
	}

	private ConditionType ParseType( DefinitionReader reader )
	{
		if ( reader.Current == '\0' || reader.Peek( 1 ) != ':' )
			return ConditionType.Standard;

		char flag = char.ToUpperInvariant( reader.Read() );
		reader.Position++;
		_isMeasuredAsPercent |= flag == 'G';
		return flag switch
		{
			'P' => ConditionType.PauseIf,
			'R' => ConditionType.ResetIf,
			'A' => ConditionType.AddSource,
			'B' => ConditionType.SubSource,
			'C' => ConditionType.AddHits,
			'D' => ConditionType.SubHits,
			'N' => ConditionType.AndNext,
			'O' => ConditionType.OrNext,
			'M' or 'G' => ConditionType.Measured,
			'Q' => ConditionType.MeasuredIf,
			'I' => ConditionType.AddAddress,
			'T' => ConditionType.Trigger,
			'K' => ConditionType.Remember,
			'Z' => ConditionType.ResetNextIf,
			_ => throw new FormatException( $"Unknown condition type '{flag}'" ),
		};
	}

	private static ConditionOperator ParseOperator( DefinitionReader reader )
	{
		char symbol = reader.Current;
		if ( symbol is '\0' or '_' or 'S' or ')' or '$' )
			return ConditionOperator.None;

		reader.Position++;
		switch ( symbol )
		{
			case '=':
				reader.TryRead( '=' );
				return ConditionOperator.Equal;
			case '!':
				reader.Expect( '=' );
				return ConditionOperator.NotEqual;
			case '<':
				return reader.TryRead( '=' ) ? ConditionOperator.LessOrEqual : ConditionOperator.Less;
			case '>':
				return reader.TryRead( '=' ) ? ConditionOperator.GreaterOrEqual : ConditionOperator.Greater;
		}

		return symbol switch
		{
			'*' => ConditionOperator.Multiply,
			'/' => ConditionOperator.Divide,
			'&' => ConditionOperator.And,
			'^' => ConditionOperator.Xor,
			'%' => ConditionOperator.Modulo,
			'+' => ConditionOperator.Add,
			'-' => ConditionOperator.Subtract,
			_ => throw new FormatException( $"Unknown operator '{symbol}'" ),
		};
	}

	private static uint ParseHitTarget( DefinitionReader reader )
	{
		if ( reader.Current is not ('(' or '.') )
			return 0;

		char end = reader.Read() == '(' ? ')' : '.';
		uint hits = reader.ReadNumber( 10 );
		reader.Expect( end );
		return hits;
	}

	private Operand ParseOperand( DefinitionReader reader )
	{
		char next = reader.Peek( 1 );
		switch ( reader.Current )
		{
			case 'h' or 'H':
				if ( reader.Peek( 2 ) is 'x' or 'X' )
					throw new FormatException( "A constant can't start with a memory prefix" );
				reader.Position++;
				return Operand.FromConstant( reader.ReadNumber( 16 ) );

			case 'f' or 'F' when !char.IsAsciiLetter( next ):
				reader.Position++;
				return ParseSigned( reader, allowsFraction: true );

			case 'v' or 'V':
				reader.Position++;
				return ParseSigned( reader, allowsFraction: false );

			case '+' or '-':
				return ParseSigned( reader, allowsFraction: false );

			case '{':
				return ParseRecall( reader );

			case '@':
				return ParseFunction( reader );

			case >= '1' and <= '9':
			case '0' when next is not ('x' or 'X'):
				return Operand.FromConstant( reader.ReadNumber( 10 ) );

			default:
				return ParseMemory( reader );
		}
	}

	private static Operand ParseSigned( DefinitionReader reader, bool allowsFraction )
	{
		bool isNegative = reader.Current == '-';
		if ( reader.Current is '-' or '+' )
			reader.Position++;

		bool hasNumber = reader.TryReadNumber( 10, out uint whole );
		if ( allowsFraction && reader.TryRead( '.' ) )
		{
			double value = whole + ParseFraction( reader );
			return Operand.FromFloat( isNegative ? -value : value );
		}

		if ( !hasNumber )
			throw new FormatException( "Expected a number" );

		int magnitude = (int)Math.Min( whole, int.MaxValue );
		return Operand.FromConstant( (uint)(isNegative ? -magnitude : magnitude) );
	}

	private static double ParseFraction( DefinitionReader reader )
	{
		if ( !char.IsAsciiDigit( reader.Current ) )
			throw new FormatException( "Expected digits after the decimal point" );

		uint fraction = 0;
		uint scale = 1;
		while ( char.IsAsciiDigit( reader.Current ) )
		{
			int digit = reader.Read() - '0';
			if ( scale >= 1000000000 )
				continue;

			fraction = fraction * 10 + (uint)digit;
			scale *= 10;
		}
		return (double)fraction / scale;
	}

	private Operand ParseRecall( DefinitionReader reader )
	{
		foreach ( char character in "{recall}" )
			reader.Expect( character );

		if ( _remembered.Type != OperandType.None )
			return _remembered.AsRecall();

		return new Operand
		{
			Type = OperandType.Recall,
			AccessType = OperandType.Address,
			Size = MemorySize.Bits32,
		};
	}

	private static Operand ParseFunction( DefinitionReader reader )
	{
		reader.Expect( '@' );
		if ( !char.IsAsciiLetter( reader.Current ) )
			throw new FormatException( "A function needs a name" );

		while ( char.IsAsciiLetterOrDigit( reader.Current ) || reader.Current == '_' )
			reader.Position++;
		return new Operand { Type = OperandType.Function, Size = MemorySize.Bits32 };
	}

	private Operand ParseMemory( DefinitionReader reader )
	{
		OperandType type = reader.Current switch
		{
			'd' or 'D' => OperandType.Delta,
			'p' or 'P' => OperandType.Prior,
			'b' or 'B' => OperandType.Bcd,
			'~' => OperandType.Inverted,
			_ => OperandType.Address,
		};
		if ( type != OperandType.Address )
			reader.Position++;

		MemorySize size = ParseSize( reader );
		uint address = reader.ReadNumber( 16 );

		MemorySize sharedSize = size.Shared();
		if ( type == OperandType.Prior && sharedSize.Mask() != size.Mask() )
			sharedSize = size;

		Memref memref = _pointer.Type == OperandType.None
			? _pool.Get( address, sharedSize )
			: _pool.Modify( sharedSize, _pointer, ConditionOperator.IndirectRead, Operand.FromConstant( address ) );

		return Operand.FromMemref( memref, size ) with { Type = type, AccessType = type };
	}

	private static MemorySize ParseSize( DefinitionReader reader )
	{
		char prefix = reader.Read();
		if ( prefix is 'f' or 'F' )
		{
			return char.ToUpperInvariant( reader.Read() ) switch
			{
				'F' => MemorySize.Float,
				'B' => MemorySize.FloatBigEndian,
				'H' => MemorySize.Double32,
				'I' => MemorySize.Double32BigEndian,
				'M' => MemorySize.Mbf32,
				'L' => MemorySize.Mbf32LittleEndian,
				_ => throw new FormatException( "Unknown floating point size" ),
			};
		}

		if ( prefix != '0' || reader.Read() is not ('x' or 'X') )
			throw new FormatException( "Expected a memory address" );

		char symbol = char.ToUpperInvariant( reader.Current );
		bool isDoubledPrefix = symbol == '0' && reader.Peek( 1 ) == 'x';
		if ( char.IsAsciiHexDigit( symbol ) && !isDoubledPrefix )
			return MemorySize.Bits16;

		reader.Position++;
		return symbol switch
		{
			'H' => MemorySize.Bits8,
			' ' => MemorySize.Bits16,
			'W' => MemorySize.Bits24,
			'X' => MemorySize.Bits32,
			'L' => MemorySize.Low4,
			'U' => MemorySize.High4,
			>= 'M' and <= 'T' => (MemorySize)((int)MemorySize.Bit0 + symbol - 'M'),
			'K' => MemorySize.BitCount,
			'I' => MemorySize.Bits16BigEndian,
			'J' => MemorySize.Bits24BigEndian,
			'G' => MemorySize.Bits32BigEndian,
			_ => throw new FormatException( $"Unknown memory size '{symbol}'" ),
		};
	}

	private void Link( Condition condition )
	{
		switch ( condition.Type )
		{
			case ConditionType.AddAddress:
				_pointer = Combine( condition );
				return;

			case ConditionType.AddSource:
				AddSource( Combine( condition ) );
				break;

			case ConditionType.SubSource:
				SubtractSource( Combine( condition ) );
				break;

			case ConditionType.Remember:
				Remember( condition );
				break;

			default:
				if ( _isValue && condition.Type == ConditionType.Measured && condition.IsArithmetic )
					condition.First = Combine( condition );
				if ( _sourceOperator == ConditionOperator.AddAccumulator )
					_sourceOperator = ConditionOperator.Add;
				TakeSource( condition );
				break;
		}

		_pointer = default;
	}

	private Operand Combine( Condition condition )
	{
		if ( condition.Operator == ConditionOperator.None )
			return condition.First;

		MemorySize size = condition.First.IsFloat || condition.Second.IsFloat ? MemorySize.Float : MemorySize.Bits32;
		return Operand.FromMemref( _pool.Modify( size, condition.First, condition.Operator, condition.Second ), size );
	}

	private void AddSource( Operand operand )
	{
		if ( _source.Type == OperandType.None )
			_source = operand;
		else
			_source = Accumulate( operand, SourceSize() );
		_sourceOperator = ConditionOperator.AddAccumulator;
	}

	private void SubtractSource( Operand operand )
	{
		if ( _source.Type == OperandType.None )
		{
			_source = operand;
			_sourceOperator = ConditionOperator.SubtractParent;
			return;
		}

		MemorySize size = SourceSize();
		if ( _sourceOperator == ConditionOperator.SubtractParent )
			_source = Negate( _source, size );
		else if ( !_source.IsMemref )
			_source = Operand.FromMemref( _pool.Modify( _source.Size, _source, ConditionOperator.AddAccumulator, Operand.FromConstant( 0 ) ), _source.Size );

		_sourceOperator = ConditionOperator.SubtractAccumulator;
		_source = Accumulate( operand, size );
		_sourceOperator = ConditionOperator.AddAccumulator;
	}

	private MemorySize SourceSize() => _source.IsFloat ? MemorySize.Float : MemorySize.Bits32;

	private Operand Negate( Operand operand, MemorySize size )
	{
		Operand zero = operand.IsFloat ? Operand.FromFloat( 0 ) : Operand.FromConstant( 0 );
		ModifiedMemref negated = _pool.Modify( size, operand, ConditionOperator.SubtractParent, zero );
		return operand.Type switch
		{
			OperandType.Constant => Operand.FromConstant( negated.Compute( null ) ),
			OperandType.Float => Operand.FromFloat( BitConverter.UInt32BitsToSingle( negated.Compute( null ) ) ),
			_ => Operand.FromMemref( negated, zero.Size ),
		};
	}

	private void Remember( Condition condition )
	{
		bool isUnchanged = condition.First.Type == OperandType.Recall && condition.Operator == ConditionOperator.None;
		if ( isUnchanged && _source.Type == OperandType.None && _pointer.Type == OperandType.None )
			return;

		condition.First = Combine( condition );
		TakeSource( condition );
		_remembered = condition.First;
	}

	private void TakeSource( Condition condition )
	{
		if ( _source.Type != OperandType.None )
			condition.First = Accumulate( condition.First, condition.First.Size );
		_source = default;
	}

	private Operand Accumulate( Operand operand, MemorySize size )
	{
		OperandType type = operand.Type;
		bool isBothEarlier = type is OperandType.Delta or OperandType.Prior && type == _source.Type;
		if ( isBothEarlier )
			operand.Type = _source.Type = OperandType.Address;
		else
			type = OperandType.Address;

		ModifiedMemref sum = _pool.Modify( size, _source, _sourceOperator, operand );
		return Operand.FromMemref( sum, MemorySize.Bits32 ) with { Type = type, AccessType = type };
	}
}
