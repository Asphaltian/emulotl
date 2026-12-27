using System.Globalization;

namespace Emulotl.RetroAchievements;

public enum ValueFormat
{
	Value,
	Frames,
	Seconds,
	Centiseconds,
	Score,
	Minutes,
	SecondsAsMinutes,
	Float1,
	Float2,
	Float3,
	Float4,
	Float5,
	Float6,
	Fixed1,
	Fixed2,
	Fixed3,
	Tens,
	Hundreds,
	Thousands,
	Unsigned,
	Unformatted,
}

public static class ValueFormatExtensions
{
	private static readonly Dictionary<string, ValueFormat> _names = new()
	{
		["VALUE"] = ValueFormat.Value,
		["FRAMES"] = ValueFormat.Frames,
		["TIME"] = ValueFormat.Frames,
		["SECS"] = ValueFormat.Seconds,
		["TIMESECS"] = ValueFormat.Seconds,
		["MILLISECS"] = ValueFormat.Centiseconds,
		["SCORE"] = ValueFormat.Score,
		["POINTS"] = ValueFormat.Score,
		["OTHER"] = ValueFormat.Score,
		["MINUTES"] = ValueFormat.Minutes,
		["SECS_AS_MINS"] = ValueFormat.SecondsAsMinutes,
		["FLOAT1"] = ValueFormat.Float1,
		["FLOAT2"] = ValueFormat.Float2,
		["FLOAT3"] = ValueFormat.Float3,
		["FLOAT4"] = ValueFormat.Float4,
		["FLOAT5"] = ValueFormat.Float5,
		["FLOAT6"] = ValueFormat.Float6,
		["FIXED1"] = ValueFormat.Fixed1,
		["FIXED2"] = ValueFormat.Fixed2,
		["FIXED3"] = ValueFormat.Fixed3,
		["TENS"] = ValueFormat.Tens,
		["HUNDREDS"] = ValueFormat.Hundreds,
		["THOUSANDS"] = ValueFormat.Thousands,
		["UNSIGNED"] = ValueFormat.Unsigned,
	};

	public static ValueFormat Parse( string name ) => _names.GetValueOrDefault( name, ValueFormat.Value );

	public static string Format( this ValueFormat format, TypedValue value )
	{
		int signed = value.As( ValueType.Signed ).Signed;
		uint unsigned = value.As( ValueType.Unsigned ).Bits;
		return format switch
		{
			ValueFormat.Frames => Centiseconds( unsigned * 10 / 6 ),
			ValueFormat.Centiseconds => Centiseconds( unsigned ),
			ValueFormat.Seconds => Seconds( unsigned ),
			ValueFormat.SecondsAsMinutes => Minutes( unsigned / 60 ),
			ValueFormat.Minutes => Minutes( unsigned ),
			ValueFormat.Score => signed < 0 ? $"-{-(long)signed:D5}" : $"{signed:D6}",
			>= ValueFormat.Float1 and <= ValueFormat.Float6 => Decimal( value.As( ValueType.Float ).Float, format - ValueFormat.Float1 + 1 ),
			ValueFormat.Fixed1 => Fixed( signed, 10, "D1" ),
			ValueFormat.Fixed2 => Fixed( signed, 100, "D2" ),
			ValueFormat.Fixed3 => Fixed( signed, 1000, "D3" ),
			ValueFormat.Tens => Grouped( signed * 10L ),
			ValueFormat.Hundreds => Grouped( signed * 100L ),
			ValueFormat.Thousands => Grouped( signed * 1000L ),
			ValueFormat.Unsigned => Grouped( unsigned ),
			ValueFormat.Unformatted => unsigned.ToString( CultureInfo.InvariantCulture ),
			_ => Grouped( signed ),
		};
	}

	private static string Grouped( long value ) => value.ToString( "N0", CultureInfo.InvariantCulture );

	private static string Decimal( float value, int digits ) =>
		Math.Round( (double)value, digits, MidpointRounding.ToEven ).ToString( $"N{digits}", CultureInfo.InvariantCulture );

	private static string Fixed( int value, int factor, string digits ) =>
		$"{Grouped( value / factor )}.{Math.Abs( value % factor ).ToString( digits )}";

	private static string Minutes( uint minutes ) => $"{Grouped( minutes / 60 )}h{minutes % 60:D2}";

	private static string Seconds( uint seconds )
	{
		uint minutes = seconds / 60;
		return minutes < 60 ? $"{minutes}:{seconds % 60:D2}" : $"{Minutes( minutes )}:{seconds % 60:D2}";
	}

	private static string Centiseconds( uint centiseconds ) => $"{Seconds( centiseconds / 100 )}.{centiseconds % 100:D2}";
}
