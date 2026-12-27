using System.Buffers.Binary;
using System.IO;
using Emulotl.RetroAchievements;

namespace Emulotl.Nds;

public static class NdsAchievementHash
{
	private const int HashedHeaderSize = 0x160;
	private const int BannerSize = 0xA00;
	private const int MostCode = 16 * 1024 * 1024;
	private const int Arm9Entry = 0x20;
	private const int Arm7Entry = 0x30;
	private const int BannerEntry = 0x68;
	private const int SizeOffset = 0xC;
	private const int SuperCardMarkOffset = 0xB0;
	private const uint SuperCardStart = 0xEA00002E;
	private const uint SuperCardMark = 0x00964644;

	public static string Read( Stream rom )
	{
		if ( rom.Length < NdsConstants.HeaderSize )
			return null;

		int start = 0;
		byte[] header = ReadAt( rom, 0, NdsConstants.HeaderSize );
		if ( ReadNumber( header, 0 ) == SuperCardStart && ReadNumber( header, SuperCardMarkOffset ) == SuperCardMark )
		{
			start = NdsConstants.HeaderSize;
			header = ReadAt( rom, start, NdsConstants.HeaderSize );
		}

		uint arm9Size = ReadNumber( header, Arm9Entry + SizeOffset );
		uint arm7Size = ReadNumber( header, Arm7Entry + SizeOffset );
		if ( (ulong)arm9Size + arm7Size > MostCode )
			return null;

		return RomHash.Of(
		[
			.. header.AsSpan( 0, HashedHeaderSize ),
			.. ReadAt( rom, start + ReadNumber( header, Arm9Entry ), (int)arm9Size ),
			.. ReadAt( rom, start + ReadNumber( header, Arm7Entry ), (int)arm7Size ),
			.. ReadAt( rom, start + ReadNumber( header, BannerEntry ), BannerSize )
		] );
	}

	private static uint ReadNumber( byte[] header, int offset ) => BinaryPrimitives.ReadUInt32LittleEndian( header.AsSpan( offset ) );

	private static byte[] ReadAt( Stream rom, long offset, int size )
	{
		byte[] data = new byte[size];
		rom.Position = offset;
		rom.ReadAtLeast( data, size, throwOnEndOfStream: false );
		return data;
	}
}
