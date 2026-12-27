namespace Emulotl.RetroAchievements;

public class Memref
{
	public uint Address { get; init; }
	public MemorySize Size { get; init; }
	public ValueType Type { get; set; } = ValueType.Unsigned;

	public uint Value { get; private set; }
	public uint Prior { get; private set; }
	public bool HasChanged { get; private set; }

	public uint Previous => HasChanged ? Prior : Value;

	public void Update( uint value )
	{
		HasChanged = value != Value;
		if ( !HasChanged )
			return;

		Prior = Value;
		Value = value;
	}

	public void Restore( uint value, uint prior, bool hasChanged )
	{
		Value = value;
		Prior = prior;
		HasChanged = hasChanged;
	}

	public static bool TryRead( IAchievementMemory memory, uint address, MemorySize size, out uint value )
	{
		value = 0;
		uint read = 0;
		for ( int i = 0; i < size.ByteCount(); i++ )
		{
			if ( memory.Read( address + (uint)i ) is not { } part )
				return false;
			read |= (uint)part << i * 8;
		}
		value = read & size.Mask();
		return true;
	}
}
