using System.Text;

namespace Emulotl.RetroAchievements;

public sealed class RichPresenceParser
{
	private const string LookupHeader = "Lookup:";
	private const string FormatHeader = "Format:";
	private const string FormatTypeHeader = "FormatType=";
	private const string DisplayHeader = "Display:";
	private const string UnformattedMacro = "Unformatted";

	private static readonly Dictionary<string, RichPresencePart> _builtInMacros = new()
	{
		["Number"] = Value( ValueFormat.Value ),
		["Score"] = Value( ValueFormat.Score ),
		["Centiseconds"] = Value( ValueFormat.Centiseconds ),
		["Seconds"] = Value( ValueFormat.Seconds ),
		["Minutes"] = Value( ValueFormat.Minutes ),
		["SecondsAsMinutes"] = Value( ValueFormat.SecondsAsMinutes ),
		["Float1"] = Value( ValueFormat.Float1 ),
		["Float2"] = Value( ValueFormat.Float2 ),
		["Float3"] = Value( ValueFormat.Float3 ),
		["Float4"] = Value( ValueFormat.Float4 ),
		["Float5"] = Value( ValueFormat.Float5 ),
		["Float6"] = Value( ValueFormat.Float6 ),
		["Fixed1"] = Value( ValueFormat.Fixed1 ),
		["Fixed2"] = Value( ValueFormat.Fixed2 ),
		["Fixed3"] = Value( ValueFormat.Fixed3 ),
		["Unsigned"] = Value( ValueFormat.Unsigned ),
		[UnformattedMacro] = Value( ValueFormat.Unformatted ),
		["ASCIIChar"] = new( RichPresencePartType.AsciiCharacter ),
		["UnicodeChar"] = new( RichPresencePartType.UnicodeCharacter ),
	};

	private readonly MemrefPool _pool;
	private readonly string[] _lines;
	private readonly Dictionary<string, RichPresencePart> _macros = [];
	private readonly List<Variable> _variables = [];
	private int _next;

	private RichPresenceParser( string script, MemrefPool pool )
	{
		_pool = pool;
		_lines = script.Split( '\n' ).Select( WithoutComment ).ToArray();
	}

	public static RichPresence Parse( string script, MemrefPool pool )
	{
		(int, int) mark = pool.Mark();
		try
		{
			return new RichPresenceParser( script, pool ).Parse();
		}
		catch ( FormatException )
		{
			pool.ReturnTo( mark );
			throw;
		}
	}

	private static RichPresencePart Value( ValueFormat format ) => new( RichPresencePartType.Value ) { Format = format };

	private static string WithoutComment( string line )
	{
		if ( line.StartsWith( "//" ) )
			return null;

		for ( int at = line.IndexOf( "//" ); at >= 0; at = line.IndexOf( "//", at + 1 ) )
		{
			if ( line[at - 1] != '\\' )
				return line[..at].TrimEnd();
		}
		return line.EndsWith( '\r' ) ? line[..^1] : line;
	}

	private string ReadLine() => _next < _lines.Length ? _lines[_next++] : "";

	private RichPresence Parse()
	{
		int display = -1;
		while ( _next < _lines.Length )
		{
			string line = ReadLine() ?? "";
			if ( line.StartsWith( LookupHeader ) )
			{
				RichPresencePart macro = new( RichPresencePartType.Lookup ) { Lookup = ParseLookup() };
				_macros.TryAdd( line[LookupHeader.Length..], macro );
			}
			else if ( line.StartsWith( FormatHeader ) )
			{
				ParseFormat( line[FormatHeader.Length..], ReadLine() ?? "" );
			}
			else if ( line.StartsWith( DisplayHeader ) )
			{
				display = _next;
				do
					line = ReadLine();
				while ( line == null || line.StartsWith( '?' ) );
			}
		}

		if ( display < 0 )
			throw new FormatException( "The script has no display string" );

		_next = display;
		return new RichPresence( ParseDisplays(), _variables );
	}

	private void ParseFormat( string name, string type )
	{
		if ( name == UnformattedMacro )
			return;

		ValueFormat format = type.StartsWith( FormatTypeHeader )
			? ValueFormatExtensions.Parse( type[FormatTypeHeader.Length..] )
			: ValueFormat.Value;
		_macros.TryAdd( name, Value( format ) );
	}

	private RichPresenceLookup ParseLookup()
	{
		RichPresenceLookup lookup = new();
		for ( string line = ReadLine(); line is null or { Length: >= 2 }; line = ReadLine() )
		{
			if ( line == null )
				continue;

			int separator = line.IndexOf( '=' );
			if ( separator < 0 )
				throw new FormatException( $"'{line}' has no label" );

			string label = line[(separator + 1)..];
			if ( line.StartsWith( "*=" ) )
				lookup.Default = label;
			else
				ParseKeys( lookup, new DefinitionReader( line ), label );
		}
		return lookup;
	}

	private static void ParseKeys( RichPresenceLookup lookup, DefinitionReader reader, string label )
	{
		do
		{
			uint first = ParseKey( reader );
			uint last = reader.TryRead( '-' ) ? ParseKey( reader ) : first;
			while ( reader.TryRead( ' ' ) ) { }
			lookup.Add( first, last, label );
		} while ( reader.TryRead( ',' ) );
		reader.Expect( '=' );
	}

	private static uint ParseKey( DefinitionReader reader )
	{
		bool isHexadecimal = reader.Current == '0' && reader.Peek( 1 ) == 'x';
		reader.TryReadNumber( isHexadecimal ? 16 : 10, out uint key );
		return key;
	}

	private RichPresenceDisplay[] ParseDisplays()
	{
		List<RichPresenceDisplay> displays = [];
		string line = ReadLine();
		for ( ; line == null || line.StartsWith( '?' ); line = ReadLine() )
		{
			int end = line?.IndexOf( '?', 1 ) ?? -1;
			if ( end < 0 )
				continue;

			RichPresencePart[] parts = ParseParts( line[(end + 1)..] );
			DefinitionReader reader = new( line, 1 );
			Trigger trigger = DefinitionParser.ParseTrigger( reader, _pool );
			reader.Expect( '?' );
			displays.Add( new RichPresenceDisplay( trigger, parts ) );
		}

		displays.Add( new RichPresenceDisplay( null, ParseParts( line ) ) );
		return [.. displays];
	}

	private RichPresencePart[] ParseParts( string line )
	{
		if ( line.Length == 0 )
			throw new FormatException( "A display string is empty" );

		List<RichPresencePart> parts = [];
		int start = 0;
		while ( start < line.Length )
		{
			int macro = FindMacro( line, start );
			if ( macro > start )
				parts.Add( Text( Unescape( line[start..macro] ) ) );
			if ( macro == line.Length )
				break;

			int open = line.IndexOf( '(', macro );
			if ( open < 0 )
				throw new FormatException( "A macro has no parameter" );

			int close = line.IndexOf( ')', open );
			if ( close < 0 )
			{
				parts.Add( Text( line[macro..] ) );
				break;
			}

			start = close + 1;
			string name = line[(macro + 1)..open];
			if ( _macros.TryGetValue( name, out RichPresencePart part ) || _builtInMacros.TryGetValue( name, out part ) )
				parts.Add( part with { Value = ParseValue( line[(open + 1)..close], new DefinitionReader( line, open + 1 ) ) } );
			else
				parts.Add( Text( $"[Unknown macro]{line[(macro + 1)..start]}" ) );
		}
		return [.. parts];
	}

	private static RichPresencePart Text( string text ) => new( RichPresencePartType.Text ) { Text = text };

	private static int FindMacro( string line, int start )
	{
		for ( int at = start; at < line.Length; at++ )
		{
			if ( line[at] == '@' && (at == start || line[at - 1] != '\\') )
				return at;
		}
		return line.Length;
	}

	private static string Unescape( string text )
	{
		StringBuilder result = new();
		for ( int at = 0; at < text.Length; at++ )
		{
			if ( text[at] == '\\' && ++at == text.Length )
				break;
			result.Append( text[at] );
		}
		return result.ToString();
	}

	private Operand ParseValue( string definition, DefinitionReader reader )
	{
		ConditionSet[] clauses = DefinitionParser.ParseValue( reader, _pool );
		if ( clauses is [{ IsSingleMeasurement: true }] )
			return clauses[0].Conditions.First( x => x.Type == ConditionType.Measured ).First;

		Variable variable = _variables.Find( x => x.Name == definition );
		if ( variable == null )
		{
			variable = new Variable( definition, clauses );
			_variables.Add( variable );
		}
		return Operand.FromMemref( variable, MemorySize.Bits32 );
	}
}
