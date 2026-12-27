using Emulotl.RetroAchievements;

namespace Emulotl.Nds;

public sealed class NdsAchievementMemory( NDS nds ) : IAchievementMemory
{
	private const int DtcmStart = 0x1000000;
	private const int DtcmEnd = DtcmStart + NdsConstants.Arm9DtcmSize;

	public byte? Read( uint address ) => address switch
	{
		< NdsConstants.MainRamSize => nds.MainRAM[address],
		>= DtcmStart and < DtcmEnd => nds.ARM9.DTCM[address - DtcmStart],
		_ => null
	};
}
