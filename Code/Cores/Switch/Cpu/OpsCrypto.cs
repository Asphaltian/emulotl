using System.Numerics;

namespace Emulotl.Switch;

public static class Aes
{
	private static readonly byte[] Box = new byte[256];
	private static readonly byte[] InverseBox = new byte[256];

	static Aes()
	{
		byte p = 1;
		byte q = 1;
		do
		{
			p = (byte)(p ^ p << 1 ^ (p & 0x80) / 0x80 * 0x1B);
			q ^= (byte)(q << 1);
			q ^= (byte)(q << 2);
			q ^= (byte)(q << 4);
			if ( (q & 0x80) != 0 ) q ^= 0x09;
			byte value = (byte)(q ^ Rotate( q, 1 ) ^ Rotate( q, 2 ) ^ Rotate( q, 3 ) ^ Rotate( q, 4 ) ^ 0x63);
			Box[p] = value;
			InverseBox[value] = p;
		}
		while ( p != 1 );

		Box[0] = 0x63;
		InverseBox[0x63] = 0;
	}

	public static byte Substitute( byte value ) => Box[value];

	private static byte Rotate( byte value, int count ) => (byte)(value << count | value >> (8 - count));

	private static byte Multiply( byte a, int b )
	{
		int result = 0;
		int factor = a;
		for ( ; b != 0; b >>= 1 )
		{
			if ( (b & 1) != 0 ) result ^= factor;
			factor = factor << 1 ^ (factor >> 7) * 0x11B;
		}

		return (byte)result;
	}

	public static Float4 SubstituteAndShift( Float4 state, bool inverse )
	{
		ulong low = Vector.Low( state );
		ulong high = Vector.High( state );
		byte[] box = inverse ? InverseBox : Box;
		ulong resultLow = 0;
		ulong resultHigh = 0;
		for ( int i = 0; i < 16; i++ )
		{
			int from = (inverse ? i + (i & 3) * 12 : i + (i & 3) * 4) & 15;
			ulong value = box[(byte)(from < 8 ? low >> (from * 8) : high >> (from * 8 - 64))];
			if ( i < 8 ) resultLow |= value << (i * 8);
			else resultHigh |= value << (i * 8 - 64);
		}

		return Vector.Of( resultLow, resultHigh );
	}

	public static Float4 MixColumns( Float4 state, bool inverse ) => Vector.Of( Mix( Vector.Low( state ), inverse ), Mix( Vector.High( state ), inverse ) );

	private static ulong Mix( ulong value, bool inverse )
	{
		ulong result = 0;
		for ( int i = 0; i < 8; i++ )
		{
			int column = i & 4;
			byte a = (byte)(value >> ((column | i & 3) * 8));
			byte b = (byte)(value >> ((column | (i + 1) & 3) * 8));
			byte c = (byte)(value >> ((column | (i + 2) & 3) * 8));
			byte e = (byte)(value >> ((column | (i + 3) & 3) * 8));
			int mixed = inverse
				? Multiply( a, 14 ) ^ Multiply( b, 11 ) ^ Multiply( c, 13 ) ^ Multiply( e, 9 )
				: Multiply( a, 2 ) ^ Multiply( b, 3 ) ^ c ^ e;
			result |= (ulong)(byte)mixed << (i * 8);
		}

		return result;
	}
}

public struct AesRound<G, D, N> : IShared where G : struct, ISwitch where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> D.SetWhole( v, ref i, Aes.SubstituteAndShift( D.Whole( v, ref i ) ^ N.Whole( v, ref i ), typeof( G ) == typeof( Yes ) ) );
}

public struct AesMix<G, D, N> : IShared where G : struct, ISwitch where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> D.SetWhole( v, ref i, Aes.MixColumns( N.Whole( v, ref i ), typeof( G ) == typeof( Yes ) ) );
}

public enum Sha1Kind
{
	Choose,
	Parity,
	Majority,
}

public struct Sha1Hash<K, D, N, M> : IShared where K : struct, IConst where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		uint a = (uint)Lane.Get<LaneS>( d, 0 );
		uint b = (uint)Lane.Get<LaneS>( d, 1 );
		uint c = (uint)Lane.Get<LaneS>( d, 2 );
		uint e = (uint)Lane.Get<LaneS>( d, 3 );
		uint last = (uint)N.Bits<LaneS>( v, ref i );
		for ( int round = 0; round < 4; round++ )
		{
			uint mixed = (Sha1Kind)K.Value switch
			{
				Sha1Kind.Choose => (c ^ e) & b ^ e,
				Sha1Kind.Parity => b ^ c ^ e,
				_ => b & c | (b | c) & e,
			};
			uint next = last + BitOperations.RotateLeft( a, 5 ) + mixed + (uint)Lane.Get<LaneS>( m, round );
			last = e;
			e = c;
			c = BitOperations.RotateLeft( b, 30 );
			b = a;
			a = next;
		}

		D.SetWhole( v, ref i, Vector.Of( a | (ulong)b << 32, c | (ulong)e << 32 ) );
	}
}

public struct Sha1Rotate<D, N> : IShared where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => D.SetBits( v, ref i, BitOperations.RotateLeft( (uint)N.Bits<LaneS>( v, ref i ), 30 ) );
}

public struct Sha1Schedule0<D, N, M> : IShared where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		ulong low = Vector.High( d ) ^ Vector.Low( d ) ^ Vector.Low( m );
		ulong high = Vector.Low( n ) ^ Vector.High( d ) ^ Vector.High( m );
		D.SetWhole( v, ref i, Vector.Of( low, high ) );
	}
}

public struct Sha1Schedule1<D, N> : IShared where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		Float4 n = N.Whole( v, ref i );
		ulong low = Vector.Low( d ) ^ (Vector.Low( n ) >> 32 | Vector.High( n ) << 32);
		ulong high = Vector.High( d ) ^ Vector.High( n ) >> 32;
		uint first = BitOperations.RotateLeft( (uint)low, 1 );
		uint second = BitOperations.RotateLeft( (uint)(low >> 32), 1 );
		uint third = BitOperations.RotateLeft( (uint)high, 1 );
		uint fourth = BitOperations.RotateLeft( (uint)(high >> 32), 1 ) ^ BitOperations.RotateLeft( (uint)low, 2 );
		D.SetWhole( v, ref i, Vector.Of( first | (ulong)second << 32, third | (ulong)fourth << 32 ) );
	}
}

public struct Sha256Hash<U, D, N, M> : IShared where U : struct, ISwitch where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 first = typeof( U ) == typeof( Yes ) ? N.Whole( v, ref i ) : D.Whole( v, ref i );
		Float4 second = typeof( U ) == typeof( Yes ) ? D.Whole( v, ref i ) : N.Whole( v, ref i );
		uint a = (uint)Lane.Get<LaneS>( first, 0 );
		uint b = (uint)Lane.Get<LaneS>( first, 1 );
		uint c = (uint)Lane.Get<LaneS>( first, 2 );
		uint d = (uint)Lane.Get<LaneS>( first, 3 );
		uint e = (uint)Lane.Get<LaneS>( second, 0 );
		uint f = (uint)Lane.Get<LaneS>( second, 1 );
		uint g = (uint)Lane.Get<LaneS>( second, 2 );
		uint h = (uint)Lane.Get<LaneS>( second, 3 );
		for ( int round = 0; round < 4; round++ )
		{
			uint upper = BitOperations.RotateRight( e, 6 ) ^ BitOperations.RotateRight( e, 11 ) ^ BitOperations.RotateRight( e, 25 );
			uint lower = BitOperations.RotateRight( a, 2 ) ^ BitOperations.RotateRight( a, 13 ) ^ BitOperations.RotateRight( a, 22 );
			uint sum = h + upper + ((f ^ g) & e ^ g) + (uint)Lane.Get<LaneS>( M.Whole( v, ref i ), round );
			uint next = sum + lower + (a & b | (a | b) & c);
			h = g;
			g = f;
			f = e;
			e = d + sum;
			d = c;
			c = b;
			b = a;
			a = next;
		}

		if ( typeof( U ) == typeof( Yes ) )
			D.SetWhole( v, ref i, Vector.Of( e | (ulong)f << 32, g | (ulong)h << 32 ) );
		else
			D.SetWhole( v, ref i, Vector.Of( a | (ulong)b << 32, c | (ulong)d << 32 ) );
	}
}

public struct Sha256Schedule0<D, N> : IShared where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		uint next = (uint)N.Bits<LaneS>( v, ref i );
		for ( int lane = 0; lane < 4; lane++ )
		{
			uint value = lane < 3 ? (uint)Lane.Get<LaneS>( d, lane + 1 ) : next;
			uint mixed = BitOperations.RotateRight( value, 7 ) ^ BitOperations.RotateRight( value, 18 ) ^ value >> 3;
			d = Lane.With<LaneS>( d, lane, Lane.Get<LaneS>( d, lane ) + mixed );
		}

		D.SetWhole( v, ref i, d );
	}
}

public struct Sha256Schedule1<D, N, M> : IShared where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		Float4 d = D.Whole( v, ref i );
		uint first = Sum( d, 0, (uint)Lane.Get<LaneS>( n, 1 ), (uint)Lane.Get<LaneS>( m, 2 ) );
		uint second = Sum( d, 1, (uint)Lane.Get<LaneS>( n, 2 ), (uint)Lane.Get<LaneS>( m, 3 ) );
		uint third = Sum( d, 2, (uint)Lane.Get<LaneS>( n, 3 ), first );
		uint fourth = Sum( d, 3, (uint)Lane.Get<LaneS>( m, 0 ), second );
		D.SetWhole( v, ref i, Vector.Of( first | (ulong)second << 32, third | (ulong)fourth << 32 ) );
	}

	private static uint Sum( Float4 d, int lane, uint addend, uint value )
		=> (uint)Lane.Get<LaneS>( d, lane ) + addend + (BitOperations.RotateRight( value, 17 ) ^ BitOperations.RotateRight( value, 19 ) ^ value >> 10);
}
