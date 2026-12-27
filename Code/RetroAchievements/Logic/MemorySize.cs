namespace Emulotl.RetroAchievements;

public enum MemorySize : byte
{
	Bits8,
	Bits16,
	Bits24,
	Bits32,
	Low4,
	High4,
	Bit0,
	Bit1,
	Bit2,
	Bit3,
	Bit4,
	Bit5,
	Bit6,
	Bit7,
	BitCount,
	Bits16BigEndian,
	Bits24BigEndian,
	Bits32BigEndian,
	Float,
	Mbf32,
	Mbf32LittleEndian,
	FloatBigEndian,
	Double32,
	Double32BigEndian,
	Variable,
}

public static class MemorySizeExtensions
{
	public static bool IsFloat( this MemorySize size ) => size is >= MemorySize.Float and <= MemorySize.Double32BigEndian;

	public static int ByteCount( this MemorySize size ) => size.Shared() switch
	{
		MemorySize.Bits8 => 1,
		MemorySize.Bits16 => 2,
		_ => 4,
	};

	public static MemorySize Shared( this MemorySize size ) => size switch
	{
		MemorySize.Bits8 or (>= MemorySize.Low4 and <= MemorySize.BitCount) => MemorySize.Bits8,
		MemorySize.Bits16 or MemorySize.Bits16BigEndian => MemorySize.Bits16,
		_ => MemorySize.Bits32,
	};

	public static uint Mask( this MemorySize size ) => size switch
	{
		MemorySize.Bits8 or MemorySize.BitCount => 0xFF,
		MemorySize.Bits16 or MemorySize.Bits16BigEndian => 0xFFFF,
		MemorySize.Bits24 or MemorySize.Bits24BigEndian => 0xFFFFFF,
		MemorySize.Low4 => 0x0F,
		MemorySize.High4 => 0xF0,
		>= MemorySize.Bit0 and <= MemorySize.Bit7 => 1u << (size - MemorySize.Bit0),
		_ => 0xFFFFFFFF,
	};
}
