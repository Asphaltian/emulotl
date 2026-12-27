using System.IO;
using System.Security.Cryptography;

namespace Emulotl.RetroAchievements;

public static class RomHash
{
	public static string Of( byte[] data ) => Convert.ToHexString( MD5.HashData( data ) ).ToLowerInvariant();

	public static string OfFile( Stream rom )
	{
		byte[] data = new byte[rom.Length];
		rom.ReadExactly( data );
		return Of( data );
	}
}
