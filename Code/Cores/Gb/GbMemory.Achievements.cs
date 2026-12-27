using Emulotl.RetroAchievements;

namespace Emulotl.Gb;

public sealed partial class GbMemory : IAchievementMemory
{
	private const int EchoOffset = 0x2000;
	private const int CartridgeRamBankSize = 0x2000;
	private const int CartridgeRamBankCount = 16;
	private const int ColorBanksStart = 0x10000;
	private const int CartridgeBanksStart = 0x16000;
	private const int CartridgeBanksEnd = CartridgeBanksStart + (CartridgeRamBankCount - 1) * CartridgeRamBankSize;

	byte? IAchievementMemory.Read( uint address ) => address switch
	{
		< 0x8000 => gb.Cartridge.PeekRom( (int)address ),
		< 0xA000 => gb.Video.Vram[address - 0x8000],
		< 0xC000 => gb.Cartridge.PeekRam( (int)address - 0xA000 ),
		< 0xE000 => _ram[address - 0xC000],
		< 0xFE00 => _ram[address - EchoOffset - 0xC000],
		< 0xFEA0 => gb.Video.Oam[address - 0xFE00],
		< 0xFF00 => null,
		< 0xFF80 => gb.Io[address - 0xFF00],
		< 0xFFFF => _highRam[address - 0xFF80],
		0xFFFF => gb.InterruptEnable,
		< CartridgeBanksStart => gb.IsColor ? _ram[address - ColorBanksStart + RamSize] : null,
		< CartridgeBanksEnd => gb.Cartridge.PeekRam( (int)address - CartridgeBanksStart + CartridgeRamBankSize ),
		_ => null
	};
}
