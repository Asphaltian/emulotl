namespace Emulotl.RetroAchievements;

public sealed class DefinitionReader
{
	private readonly string _text;

	public int Position { get; set; }
	public char Current => Peek( 0 );
	public bool IsAtAlternative => Current is 'S' or 's';

	public DefinitionReader( string text, int position = 0 )
	{
		_text = text;
		Position = position;
	}

	public char Peek( int ahead ) => Position + ahead < _text.Length ? _text[Position + ahead] : '\0';

	public char Read()
	{
		char character = Current;
		Position++;
		return character;
	}

	public bool TryRead( char character )
	{
		if ( Current != character )
			return false;

		Position++;
		return true;
	}

	public void Expect( char character )
	{
		if ( !TryRead( character ) )
			throw new FormatException( $"Expected '{character}' at {Position}" );
	}

	public uint ReadNumber( int numberBase )
	{
		if ( !TryReadNumber( numberBase, out uint value ) )
			throw new FormatException( $"Expected a number at {Position}" );
		return value;
	}

	public bool TryReadNumber( int numberBase, out uint value )
	{
		int start = Position;
		while ( char.IsWhiteSpace( Current ) )
			Position++;

		bool isNegative = Current == '-';
		if ( Current is '-' or '+' )
			Position++;

		if ( numberBase == 16 && Current == '0' && Peek( 1 ) is 'x' or 'X' && char.IsAsciiHexDigit( Peek( 2 ) ) )
			Position += 2;

		ulong total = 0;
		int firstDigit = Position;
		for ( int digit = DigitAt( numberBase ); digit >= 0; digit = DigitAt( numberBase ) )
		{
			total = Math.Min( total * (uint)numberBase + (uint)digit, uint.MaxValue );
			Position++;
		}

		value = isNegative ? (uint)-(long)total : (uint)total;
		if ( Position > firstDigit )
			return true;

		Position = start;
		return false;
	}

	private int DigitAt( int numberBase )
	{
		char character = Current;
		bool isDigit = numberBase == 16 ? char.IsAsciiHexDigit( character ) : char.IsAsciiDigit( character );
		if ( !isDigit )
			return -1;

		return character <= '9' ? character - '0' : (character | 0x20) - 'a' + 10;
	}
}
