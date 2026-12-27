using System.Text;

namespace Emulotl.RetroAchievements;

public enum RichPresencePartType
{
	Text,
	Value,
	Lookup,
	AsciiCharacter,
	UnicodeCharacter,
}

public sealed record RichPresencePart( RichPresencePartType Type )
{
	public string Text { get; init; }
	public ValueFormat Format { get; init; }
	public RichPresenceLookup Lookup { get; init; }
	public Operand Value { get; init; }
}

public sealed record RichPresenceDisplay( Trigger Trigger, RichPresencePart[] Parts );

public sealed class RichPresence
{
	private const uint ReplacementCharacter = 0xFFFD;

	private readonly RichPresenceDisplay[] _displays;
	private readonly List<Variable> _variables;

	public IReadOnlyList<Variable> Variables => _variables;
	public bool HasTriggers => _displays.Length > 1;
	public IEnumerable<Trigger> Triggers => _displays.Where( x => x.Trigger != null ).Select( x => x.Trigger );

	public RichPresence( RichPresenceDisplay[] displays, List<Variable> variables )
	{
		_displays = displays;
		_variables = variables;
	}

	public void Update()
	{
		foreach ( Variable variable in _variables )
			variable.Update();

		foreach ( RichPresenceDisplay display in _displays )
		{
			if ( display.Trigger is { HasRequiredHits: true } )
				display.Trigger.Test();
		}
	}

	public void Reset()
	{
		ResetTriggers();
		foreach ( Variable variable in _variables )
			variable.Reset();
	}

	public void ResetTriggers()
	{
		foreach ( Trigger trigger in Triggers )
			trigger.Reset();
	}

	public string Describe()
	{
		foreach ( RichPresenceDisplay display in _displays )
		{
			if ( IsShown( display.Trigger ) )
				return Describe( display.Parts );
		}
		return "";
	}

	private static bool IsShown( Trigger trigger )
	{
		if ( trigger == null )
			return true;

		return trigger.HasRequiredHits ? trigger.State == TriggerState.Triggered : trigger.Test();
	}

	private static string Describe( RichPresencePart[] parts )
	{
		StringBuilder text = new();
		bool isPastEnd = false;
		RichPresencePartType previous = RichPresencePartType.Text;
		foreach ( RichPresencePart part in parts )
		{
			isPastEnd &= part.Type == previous;
			previous = part.Type;
			switch ( part.Type )
			{
				case RichPresencePartType.Text:
					text.Append( part.Text );
					break;
				case RichPresencePartType.Value:
					text.Append( part.Format.Format( part.Value.Evaluate() ) );
					break;
				case RichPresencePartType.Lookup:
					text.Append( part.Lookup[part.Value.Evaluate().As( ValueType.Unsigned ).Bits] );
					break;
				default:
					uint character = part.Value.Evaluate().Bits;
					isPastEnd |= character == 0;
					if ( !isPastEnd )
						text.Append( ToPrintable( character, part.Type ) );
					break;
			}
		}
		return text.ToString();
	}

	private static char ToPrintable( uint character, RichPresencePartType type )
	{
		if ( type == RichPresencePartType.AsciiCharacter )
			return character is >= 32 and < 127 ? (char)character : '?';

		bool isSupported = character is >= 32 and < 0xD800 or >= 0xE000 and <= 0xFFFF;
		return (char)(isSupported ? character : ReplacementCharacter);
	}
}
