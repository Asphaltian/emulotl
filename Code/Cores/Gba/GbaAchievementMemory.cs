using Emulotl.RetroAchievements;

namespace Emulotl.Gba;

public sealed class GbaAchievementMemory( Gba gba ) : IAchievementMemory
{
	private const int WramStart = GbaConstants.IwramSize;
	private const int SaveStart = WramStart + GbaConstants.EwramSize;
	private const int SaveEnd = SaveStart + 0x10000;

	public byte? Read( uint address ) => address switch
	{
		< WramStart => gba.Memory.Iwram[address],
		< SaveStart => gba.Memory.Wram[address - WramStart],
		< SaveEnd => ReadSave( (int)address - SaveStart ),
		_ => null
	};

	private byte? ReadSave( int offset )
	{
		if ( gba.Savedata.Type == SavedataType.None )
			return null;

		byte[] data = gba.Savedata.Data;
		return offset < data.Length ? data[offset] : (byte)0xFF;
	}
}
