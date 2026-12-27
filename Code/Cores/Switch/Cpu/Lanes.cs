using System.Runtime.CompilerServices;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Emulotl.Switch;

public interface ILane
{
	static abstract int Bits { get; }
	static abstract ulong Mask { get; }
}

public struct LaneB : ILane
{
	public static int Bits { [MethodImpl( AggressiveInlining )] get => 8; }
	public static ulong Mask { [MethodImpl( AggressiveInlining )] get => 0xFF; }
}

public struct LaneH : ILane
{
	public static int Bits { [MethodImpl( AggressiveInlining )] get => 16; }
	public static ulong Mask { [MethodImpl( AggressiveInlining )] get => 0xFFFF; }
}

public struct LaneS : ILane
{
	public static int Bits { [MethodImpl( AggressiveInlining )] get => 32; }
	public static ulong Mask { [MethodImpl( AggressiveInlining )] get => 0xFFFFFFFF; }
}

public struct LaneD : ILane
{
	public static int Bits { [MethodImpl( AggressiveInlining )] get => 64; }
	public static ulong Mask { [MethodImpl( AggressiveInlining )] get => ulong.MaxValue; }
}

public interface IShape
{
	static abstract bool Single { get; }
	static abstract bool Wide { get; }
}

public struct Scalar : IShape
{
	public static bool Single { [MethodImpl( AggressiveInlining )] get => true; }
	public static bool Wide { [MethodImpl( AggressiveInlining )] get => false; }
}

public struct Shape64 : IShape
{
	public static bool Single { [MethodImpl( AggressiveInlining )] get => false; }
	public static bool Wide { [MethodImpl( AggressiveInlining )] get => false; }
}

public struct Shape128 : IShape
{
	public static bool Single { [MethodImpl( AggressiveInlining )] get => false; }
	public static bool Wide { [MethodImpl( AggressiveInlining )] get => true; }
}

public static class Lane
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get<L>( Float4 value, int index ) where L : struct, ILane
	{
		if ( typeof( L ) == typeof( LaneS ) )
			return Fp.Bits( value[index] );

		int bit = index * L.Bits;
		return Vector.Word( value, bit >> 6 ) >> (bit & 63) & L.Mask;
	}

	[MethodImpl( AggressiveInlining )]
	public static Float4 With<L>( Float4 target, int index, ulong value ) where L : struct, ILane
	{
		if ( typeof( L ) == typeof( LaneS ) )
		{
			target[index] = Fp.F32( value );
			return target;
		}

		int bit = index * L.Bits;
		int shift = bit & 63;
		ulong word = Vector.Word( target, bit >> 6 ) & ~(L.Mask << shift) | (value & L.Mask) << shift;
		return bit < 64 ? Vector.WithLow( target, word ) : Vector.WithHigh( target, word );
	}

	[MethodImpl( AggressiveInlining )]
	public static long Signed<L>( ulong value ) where L : struct, ILane => (long)(value << (64 - L.Bits)) >> (64 - L.Bits);

	[MethodImpl( AggressiveInlining )]
	public static ulong Extend<G, L>( ulong value ) where G : struct, ISwitch where L : struct, ILane => typeof( G ) == typeof( Yes ) ? (ulong)Signed<L>( value ) : value & L.Mask;

	[MethodImpl( AggressiveInlining )]
	public static bool Less<G>( ulong a, ulong b ) where G : struct, ISwitch => typeof( G ) == typeof( Yes ) ? (long)a < (long)b : a < b;

	[MethodImpl( AggressiveInlining )]
	public static ulong Repeat<L>( ulong value ) where L : struct, ILane
	{
		value &= L.Mask;
		if ( L.Bits <= 8 ) value |= value << 8;
		if ( L.Bits <= 16 ) value |= value << 16;
		if ( L.Bits <= 32 ) value |= value << 32;
		return value;
	}

	public static ulong Saturate<G, L>( ArmThread t, Int128 value ) where G : struct, ISwitch where L : struct, ILane
	{
		Int128 high = typeof( G ) == typeof( Yes ) ? (Int128)(L.Mask >> 1) : (Int128)L.Mask;
		Int128 low = typeof( G ) == typeof( Yes ) ? -(Int128)(L.Mask >> 1) - 1 : 0;
		if ( value > high )
		{
			t.Fpsr |= Saturated;
			return (ulong)high;
		}

		if ( value < low )
		{
			t.Fpsr |= Saturated;
			return (ulong)low;
		}

		return (ulong)value;
	}

	public const uint Saturated = 1u << 27;
}

public interface ISource
{
	static abstract ulong Lane<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane;
	static abstract ulong Word<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane;
	static abstract Float4 Whole<L>( Float4[] v, ref Frame i ) where L : struct, ILane;
}

public struct LaneOf<M> : ISource where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Lane<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => Switch.Lane.Get<L>( M.Whole( v, ref i ), index );

	[MethodImpl( AggressiveInlining )]
	public static ulong Word<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => Vector.Word( M.Whole( v, ref i ), index );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole<L>( Float4[] v, ref Frame i ) where L : struct, ILane => M.Whole( v, ref i );
}

public struct ElementOf<M, K> : ISource where M : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Lane<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => Switch.Lane.Get<L>( M.Whole( v, ref i ), (int)K.Of( ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static ulong Word<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => Switch.Lane.Repeat<L>( Lane<L>( v, index, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole<L>( Float4[] v, ref Frame i ) where L : struct, ILane
		=> typeof( L ) == typeof( LaneS ) ? new Float4( M.Whole( v, ref i )[(int)K.Of( ref i )] ) : Vector.Of( Word<L>( v, 0, ref i ), Word<L>( v, 1, ref i ) );
}

public struct Immediate<K> : ISource where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Lane<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => K.Of( ref i );

	[MethodImpl( AggressiveInlining )]
	public static ulong Word<L>( Float4[] v, int index, ref Frame i ) where L : struct, ILane => K.Of( ref i );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole<L>( Float4[] v, ref Frame i ) where L : struct, ILane
		=> Fp.HasSignaling( K.Of( ref i ) ) ? Vector.Exactly( K.Of( ref i ), K.Of( ref i ) ) : Vector.Of( K.Of( ref i ), K.Of( ref i ) );
}

public interface IElement
{
	static abstract ulong Apply<L>( ArmThread t, ulong d, ulong a, ulong b ) where L : struct, ILane;

	static virtual bool IsWhole { [MethodImpl( AggressiveInlining )] get => false; }
	static virtual bool IsSensitive { [MethodImpl( AggressiveInlining )] get => false; }
	static virtual bool IsBitwise { [MethodImpl( AggressiveInlining )] get => false; }
	static virtual ulong ApplyWord<L>( ArmThread t, ulong d, ulong a, ulong b ) where L : struct, ILane => throw new NotSupportedException();
	static virtual Float4 ApplyWhole<L>( Float4 d, Float4 a, Float4 b ) where L : struct, ILane => throw new NotSupportedException();
}

public interface IWordElement : IElement
{
	static bool IElement.IsWhole { [MethodImpl( AggressiveInlining )] get => true; }
}

public interface IBitElement : IWordElement
{
	static bool IElement.IsBitwise { [MethodImpl( AggressiveInlining )] get => true; }
}

public interface IFloatElement : IElement
{
	static abstract ulong Compute<L>( ulong d, ulong a, ulong b ) where L : struct, ILane;
	static abstract Float4 Of( Float4 d, Float4 a, Float4 b );
	static virtual bool IsFlushing { [MethodImpl( AggressiveInlining )] get => false; }

	[MethodImpl( AggressiveInlining )]
	static virtual bool NeedsExact( ArmThread t, Float4 result, Float4 a, Float4 b ) => Fp.HasNan( result );
}

public struct Each<F, L, Q, D, N, B> : IOp
	where F : struct, IElement where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where B : struct, ISource
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		if ( Q.Single )
		{
			D.SetBits( v, ref i, F.Apply<L>( t, D.Bits<L>( v, ref i ), N.Bits<L>( v, ref i ), B.Lane<L>( v, 0, ref i ) ) & L.Mask );
			return;
		}

		if ( F.IsBitwise )
		{
			Float4 result = F.ApplyWhole<L>( D.Whole( v, ref i ), N.Whole( v, ref i ), B.Whole<L>( v, ref i ) );
			if ( !Q.Wide )
				result = Vector.KeepLow( result );
			D.SetWhole( v, ref i, result );
			return;
		}

		ulong low = Word( t, v, 0, ref i );
		if ( Q.Wide )
			D.SetWhole( v, ref i, Vector.Of( low, Word( t, v, 1, ref i ) ) );
		else
			D.SetBits( v, ref i, low );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ArmThread t, Float4[] v, int word, ref Frame i )
	{
		ulong old = Vector.Word( D.Whole( v, ref i ), word );
		ulong a = Vector.Word( N.Whole( v, ref i ), word );
		if ( F.IsWhole )
			return F.ApplyWord<L>( t, old, a, B.Word<L>( v, word, ref i ) );

		if ( typeof( L ) == typeof( LaneD ) )
			return F.Apply<L>( t, old, a, B.Lane<L>( v, word, ref i ) );

		if ( typeof( L ) == typeof( LaneS ) )
			return (uint)F.Apply<L>( t, (uint)old, (uint)a, B.Lane<L>( v, word * 2, ref i ) ) | F.Apply<L>( t, old >> 32, a >> 32, B.Lane<L>( v, word * 2 + 1, ref i ) ) << 32;

		int count = 64 / L.Bits;
		ulong result = 0;
		for ( int lane = 0; lane < count; lane++ )
		{
			int shift = lane * L.Bits;
			result |= (F.Apply<L>( t, old >> shift & L.Mask, a >> shift & L.Mask, B.Lane<L>( v, word * count + lane, ref i ) ) & L.Mask) << shift;
		}

		return result;
	}
}

public struct EachFloat<F, L, Q, D, N, B> : IOp
	where F : struct, IFloatElement where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where B : struct, ISource
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 a = N.Whole( v, ref i );
		Float4 b = B.Whole<L>( v, ref i );
		Float4 result;
		bool needsExact;
		if ( typeof( L ) == typeof( LaneS ) )
		{
			result = F.Of( D.Whole( v, ref i ), a, b );
			if ( !Q.Wide )
				result = Vector.KeepLow( result );
			needsExact = F.NeedsExact( t, result, a, b );
		}
		else
		{
			needsExact = Compute( t, Vector.Low( D.Whole( v, ref i ) ), Vector.Low( a ), Vector.Low( b ), out ulong low );
			needsExact |= Compute( t, Vector.High( D.Whole( v, ref i ) ), Vector.High( a ), Vector.High( b ), out ulong high );
			result = Vector.Of( low, high );
		}

		if ( needsExact )
			result = Exact( t, D.Whole( v, ref i ), a, b );
		D.SetWhole( v, ref i, result );
	}

	[MethodImpl( AggressiveInlining )]
	private static bool Compute( ArmThread t, ulong d, ulong a, ulong b, out ulong result )
	{
		result = F.Compute<L>( d, a, b );
		return Fp.NeedsExact<F, L>( result, a, b ) || F.IsFlushing && Fp.Flushes<L>( t, a, b );
	}

	[MethodImpl( NoInlining )]
	private static Float4 Exact( ArmThread t, Float4 d, Float4 a, Float4 b )
		=> Vector.Of( Exact( t, Vector.Low( d ), Vector.Low( a ), Vector.Low( b ) ), Q.Wide ? Exact( t, Vector.High( d ), Vector.High( a ), Vector.High( b ) ) : 0 );

	private static ulong Exact( ArmThread t, ulong d, ulong a, ulong b )
		=> typeof( L ) == typeof( LaneD ) ? F.Apply<L>( t, d, a, b ) : (uint)F.Apply<L>( t, (uint)d, (uint)a, (uint)b ) | F.Apply<L>( t, d >> 32, a >> 32, b >> 32 ) << 32;
}

public struct Pairwise<F, L, Q, D, N, M> : IOp
	where F : struct, IElement where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		if ( Q.Single )
			D.SetBits( v, ref i, F.Apply<L>( t, 0, Lane.Get<L>( n, 0 ), Lane.Get<L>( n, 1 ) ) & L.Mask );
		else if ( Q.Wide )
			D.SetWhole( v, ref i, Vector.Of( JoinHalves( t, Vector.Low( n ), Vector.High( n ) ), JoinHalves( t, Vector.Low( m ), Vector.High( m ) ) ) );
		else
			D.SetBits( v, ref i, Join( t, Vector.Low( n ), Vector.Low( m ) ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong JoinHalves( ArmThread t, ulong low, ulong high ) => typeof( L ) == typeof( LaneD ) ? F.Apply<L>( t, 0, low, high ) : Join( t, low, high );

	[MethodImpl( AggressiveInlining )]
	private static ulong Join( ArmThread t, ulong low, ulong high )
	{
		if ( F.IsWhole )
			return F.ApplyWord<L>( t, 0, Packed.Narrow<L>( low, high ), Packed.Narrow<L>( low >> L.Bits, high >> L.Bits ) );

		int half = 32 / L.Bits;
		ulong result = 0;
		for ( int lane = 0; lane < half; lane++ )
		{
			int shift = lane * L.Bits;
			int from = shift * 2;
			result |= (F.Apply<L>( t, 0, low >> from & L.Mask, low >> (from + L.Bits) & L.Mask ) & L.Mask) << shift;
			result |= (F.Apply<L>( t, 0, high >> from & L.Mask, high >> (from + L.Bits) & L.Mask ) & L.Mask) << (shift + 32);
		}

		return result;
	}
}

public struct PairwiseAdd<Q, D, N, M> : IOp where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		float first = n.X + n.Y;
		float second = Q.Wide ? n.Z + n.W : m.X + m.Y;
		float third = Q.Wide ? m.X + m.Y : 0;
		float fourth = Q.Wide ? m.Z + m.W : 0;
		if ( float.IsNaN( first + second + third + fourth ) )
		{
			D.SetWhole( v, ref i, Exact( t, n, m ) );
			return;
		}

		D.SetWhole( v, ref i, new Float4( first, second, third, fourth ) );
	}

	[MethodImpl( NoInlining )]
	private static Float4 Exact( ArmThread t, Float4 n, Float4 m )
	{
		ulong first = Add( t, Vector.Low( n ) );
		ulong second = Add( t, Q.Wide ? Vector.High( n ) : Vector.Low( m ) );
		return Vector.Of( first | second << 32, Q.Wide ? Add( t, Vector.Low( m ) ) | Add( t, Vector.High( m ) ) << 32 : 0 );
	}

	private static ulong Add( ArmThread t, ulong pair ) => FloatAdd.Apply<LaneS>( t, 0, (uint)pair, pair >> 32 );
}

public interface IWideElement
{
	static abstract ulong Apply<L>( ArmThread t, ulong d, ulong a, ulong b ) where L : struct, ILane;
}

public struct LengthenLanes<F, G, L, U, Q, D, N, B> : IShared
	where F : struct, IWideElement where G : struct, ISwitch where L : struct, ILane where U : struct, ISwitch where Q : struct, IShape where D : struct, IIndex
	where N : struct, IIndex where B : struct, ISource
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		int wide = L.Bits * 2;
		int count = Q.Single ? 1 : 64 / L.Bits;
		int first = typeof( U ) == typeof( Yes ) ? count : 0;
		ulong mask = typeof( L ) == typeof( LaneS ) ? ulong.MaxValue : (1UL << wide) - 1;
		ulong low = 0;
		ulong high = 0;
		for ( int lane = 0; lane < count; lane++ )
		{
			int bit = lane * wide;
			int shift = bit & 63;
			ulong old = Vector.Word( d, bit >> 6 ) >> shift & mask;
			ulong a = Lane.Extend<G, L>( Lane.Get<L>( N.Whole( v, ref i ), first + lane ) );
			ulong b = Lane.Extend<G, L>( B.Lane<L>( v, first + lane, ref i ) );
			ulong value = (F.Apply<L>( t, old, a, b ) & mask) << shift;
			if ( bit < 64 ) low |= value;
			else high |= value;
		}

		D.SetWhole( v, ref i, Vector.Of( low, high ) );
	}
}

public struct Lengthen<F, G, L, U, D, N, B> : IOp
	where F : struct, IWordElement where G : struct, ISwitch where L : struct, ILane where U : struct, ISwitch where D : struct, IIndex where N : struct, IIndex
	where B : struct, ISource
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		ulong a = Vector.Part<U>( N.Whole( v, ref i ) );
		ulong b = B.Word<L>( v, typeof( U ) == typeof( Yes ) ? 1 : 0, ref i );
		D.SetWhole( v, ref i, Vector.Of( Word( t, Vector.Low( d ), a, b ), Word( t, Vector.High( d ), a >> 32, b >> 32 ) ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ArmThread t, ulong d, ulong a, ulong b )
	{
		a = Packed.Widen<G, L>( a );
		b = Packed.Widen<G, L>( b );
		if ( typeof( L ) == typeof( LaneB ) )
			return F.ApplyWord<LaneH>( t, d, a, b );
		return typeof( L ) == typeof( LaneH ) ? F.ApplyWord<LaneS>( t, d, a, b ) : F.ApplyWord<LaneD>( t, d, a, b );
	}
}

public struct LengthenShift<G, L, U, D, N, K> : IOp
	where G : struct, ISwitch where L : struct, ILane where U : struct, ISwitch where D : struct, IIndex where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong a = Vector.Part<U>( N.Whole( v, ref i ) );
		int shift = (int)K.Of( ref i );
		D.SetWhole( v, ref i, Vector.Of( Word( a, shift ), Word( a >> 32, shift ) ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ulong a, int shift )
	{
		a = Packed.Widen<G, L>( a );
		if ( typeof( L ) == typeof( LaneB ) )
			return (a & Lane.Repeat<LaneH>( LaneH.Mask >> shift )) << shift;
		return typeof( L ) == typeof( LaneH ) ? (a & Lane.Repeat<LaneS>( LaneS.Mask >> shift )) << shift : a << shift;
	}
}

public struct Widen<F, G, L, U, D, N, M> : IOp
	where F : struct, IWordElement where G : struct, ISwitch where L : struct, ILane where U : struct, ISwitch where D : struct, IIndex where N : struct, IIndex
	where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		ulong b = Vector.Part<U>( M.Whole( v, ref i ) );
		D.SetWhole( v, ref i, Vector.Of( Word( t, Vector.Low( n ), b ), Word( t, Vector.High( n ), b >> 32 ) ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ArmThread t, ulong a, ulong b )
	{
		b = Packed.Widen<G, L>( b );
		if ( typeof( L ) == typeof( LaneB ) )
			return F.ApplyWord<LaneH>( t, 0, a, b );
		return typeof( L ) == typeof( LaneH ) ? F.ApplyWord<LaneS>( t, 0, a, b ) : F.ApplyWord<LaneD>( t, 0, a, b );
	}
}

public struct NarrowHigh<F, R, L, U, D, N, M> : IOp
	where F : struct, IWordElement where R : struct, ISwitch where L : struct, ILane where U : struct, ISwitch where D : struct, IIndex where N : struct, IIndex
	where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		ulong low = Word( t, Vector.Low( n ), Vector.Low( m ) );
		ulong high = Word( t, Vector.High( n ), Vector.High( m ) );
		D.SetWhole( v, ref i, Vector.WithPart<U>( D.Whole( v, ref i ), Packed.Narrow<L>( low, high ) ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ArmThread t, ulong a, ulong b )
	{
		if ( typeof( L ) == typeof( LaneB ) )
			return Word<LaneH>( t, a, b );
		return typeof( L ) == typeof( LaneH ) ? Word<LaneS>( t, a, b ) : Word<LaneD>( t, a, b );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word<W>( ArmThread t, ulong a, ulong b ) where W : struct, ILane
	{
		ulong sum = F.ApplyWord<W>( t, 0, a, b );
		if ( typeof( R ) == typeof( Yes ) )
			sum = Packed.Add<W>( sum, Lane.Repeat<W>( 1UL << (L.Bits - 1) ) );
		return sum >> L.Bits;
	}
}

public static class Vector
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Low( Float4 value ) => Fp.Bits( value.X ) | Fp.Bits( value.Y ) << 32;

	[MethodImpl( AggressiveInlining )]
	public static ulong High( Float4 value ) => Fp.Bits( value.Z ) | Fp.Bits( value.W ) << 32;

	[MethodImpl( AggressiveInlining )]
	public static ulong Word( Float4 value, int index ) => index == 0 ? Low( value ) : High( value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Part<U>( Float4 value ) where U : struct, ISwitch => typeof( U ) == typeof( Yes ) ? High( value ) : Low( value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4 value ) where L : struct, ILane => typeof( L ) == typeof( LaneD ) ? Low( value ) : Fp.Bits( value.X ) & L.Mask;

	[MethodImpl( AggressiveInlining )]
	public static Float4 Of( ulong low, ulong high ) => new( Fp.F32( low ), Fp.F32( low >> 32 ), Fp.F32( high ), Fp.F32( high >> 32 ) );

	[MethodImpl( NoInlining )]
	public static Float4 Exactly( ulong low, ulong high ) => Of( low, high );

	[MethodImpl( AggressiveInlining )]
	public static Float4 KeepLow( Float4 value ) => value & Of( ulong.MaxValue, 0 );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Of( ulong low ) => new( Fp.F32( low ), Fp.F32( low >> 32 ), 0, 0 );

	[MethodImpl( AggressiveInlining )]
	public static Float4 WithLow( Float4 value, ulong low ) => new( Fp.F32( low ), Fp.F32( low >> 32 ), value.Z, value.W );

	[MethodImpl( AggressiveInlining )]
	public static Float4 WithHigh( Float4 value, ulong high ) => new( value.X, value.Y, Fp.F32( high ), Fp.F32( high >> 32 ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 WithPart<U>( Float4 value, ulong part ) where U : struct, ISwitch => typeof( U ) == typeof( Yes ) ? WithHigh( value, part ) : Of( part );
}

public struct NarrowShift<G, T, R, C, L, U, Q, D, N, K> : IOp
	where G : struct, ISwitch where T : struct, ISwitch where R : struct, ISwitch where C : struct, ISwitch where L : struct, ILane where U : struct, ISwitch
	where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		int shift = (int)K.Of( ref i );
		ulong low = Vector.Low( n );
		ulong result = Q.Single
			? Packed.Narrow<L>( Word( t, low & (typeof( L ) == typeof( LaneS ) ? ulong.MaxValue : (1UL << L.Bits * 2) - 1), shift ) )
			: Packed.Narrow<L>( Word( t, low, shift ), Word( t, Vector.High( n ), shift ) );
		D.SetWhole( v, ref i, Vector.WithPart<U>( D.Whole( v, ref i ), result ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ArmThread t, ulong a, int shift )
	{
		if ( typeof( L ) == typeof( LaneB ) )
			return Word<LaneH>( t, a, shift );
		return typeof( L ) == typeof( LaneH ) ? Word<LaneS>( t, a, shift ) : Word<LaneD>( t, a, shift );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word<W>( ArmThread t, ulong a, int shift ) where W : struct, ILane
	{
		if ( shift > 0 )
			a = Packed.ShiftRight<G, R, W>( a, shift );
		return typeof( C ) == typeof( Yes ) ? Packed.Clamp<G, T, L, W>( t, a ) : a;
	}
}

public struct Across<F, L, Q, D, N> : IShared where F : struct, IElement where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		int count = (Q.Wide ? 128 : 64) / L.Bits;
		ulong result = Lane.Get<L>( N.Whole( v, ref i ), 0 );
		for ( int lane = 1; lane < count; lane++ )
			result = F.Apply<L>( t, 0, result, Lane.Get<L>( N.Whole( v, ref i ), lane ) ) & L.Mask;
		D.SetWhole( v, ref i, Vector.Of( result, 0 ) );
	}
}

public struct AcrossPairs<F, L, D, N> : IShared where F : struct, IElement where L : struct, ILane where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		ulong low = F.Apply<L>( t, 0, Lane.Get<L>( n, 0 ), Lane.Get<L>( n, 1 ) ) & L.Mask;
		ulong high = F.Apply<L>( t, 0, Lane.Get<L>( n, 2 ), Lane.Get<L>( n, 3 ) ) & L.Mask;
		D.SetWhole( v, ref i, Vector.Of( F.Apply<L>( t, 0, low, high ) & L.Mask, 0 ) );
	}
}

public struct AcrossLong<G, L, Q, D, N> : IShared where G : struct, ISwitch where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		int count = (Q.Wide ? 128 : 64) / L.Bits;
		ulong result = 0;
		for ( int lane = 0; lane < count; lane++ )
			result += Lane.Extend<G, L>( Lane.Get<L>( N.Whole( v, ref i ), lane ) );
		if ( typeof( L ) != typeof( LaneS ) )
			result &= (1UL << (L.Bits * 2)) - 1;
		D.SetWhole( v, ref i, Vector.Of( result, 0 ) );
	}
}

public struct PairLong<G, P, L, Q, D, N> : IOp
	where G : struct, ISwitch where P : struct, ISwitch where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 d = D.Whole( v, ref i );
		Float4 n = N.Whole( v, ref i );
		ulong high = Q.Wide ? Word( Vector.High( d ), Vector.High( n ) ) : 0;
		D.SetWhole( v, ref i, Vector.Of( Word( Vector.Low( d ), Vector.Low( n ) ), high ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word( ulong old, ulong value )
	{
		if ( typeof( L ) == typeof( LaneB ) )
			return Word<LaneH>( old, value );
		return typeof( L ) == typeof( LaneH ) ? Word<LaneS>( old, value ) : Word<LaneD>( old, value );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Word<W>( ulong old, ulong value ) where W : struct, ILane
	{
		ulong sum = Packed.Add<W>( Packed.Extend<G, L>( value ), Packed.Extend<G, L>( value >> L.Bits ) );
		return typeof( P ) == typeof( Yes ) ? Packed.Add<W>( old, sum ) : sum;
	}
}

public enum PermuteKind
{
	Zip1,
	Zip2,
	Uzp1,
	Uzp2,
	Trn1,
	Trn2,
}

public struct Permute<P, L, Q, D, N, M> : IOp
	where P : struct, IConst where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		ulong low;
		ulong high = 0;
		if ( typeof( L ) == typeof( LaneD ) )
		{
			int part = P.Value is (ulong)PermuteKind.Zip1 or (ulong)PermuteKind.Uzp1 or (ulong)PermuteKind.Trn1 ? 0 : 1;
			low = Vector.Word( n, part );
			high = Vector.Word( m, part );
		}
		else if ( P.Value is (ulong)PermuteKind.Zip1 or (ulong)PermuteKind.Zip2 )
		{
			int part = Q.Wide && P.Value == (ulong)PermuteKind.Zip2 ? 1 : 0;
			ulong a = Vector.Word( n, part );
			ulong b = Vector.Word( m, part );
			low = !Q.Wide && P.Value == (ulong)PermuteKind.Zip2 ? Interleave( a >> 32, b >> 32 ) : Interleave( a, b );
			if ( Q.Wide )
				high = Interleave( a >> 32, b >> 32 );
		}
		else if ( P.Value is (ulong)PermuteKind.Uzp1 or (ulong)PermuteKind.Uzp2 )
		{
			int shift = P.Value == (ulong)PermuteKind.Uzp2 ? L.Bits : 0;
			low = Packed.Narrow<L>( Vector.Low( n ) >> shift, (Q.Wide ? Vector.High( n ) : Vector.Low( m )) >> shift );
			if ( Q.Wide )
				high = Packed.Narrow<L>( Vector.Low( m ) >> shift, Vector.High( m ) >> shift );
		}
		else
		{
			int shift = P.Value == (ulong)PermuteKind.Trn2 ? L.Bits : 0;
			low = Transpose( Vector.Low( n ) >> shift, Vector.Low( m ) >> shift );
			if ( Q.Wide )
				high = Transpose( Vector.High( n ) >> shift, Vector.High( m ) >> shift );
		}

		D.SetWhole( v, ref i, Vector.Of( low, high ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Interleave( ulong a, ulong b ) => Packed.Widen<No, L>( a ) | Packed.Widen<No, L>( b ) << L.Bits;

	[MethodImpl( AggressiveInlining )]
	private static ulong Transpose( ulong a, ulong b ) => Packed.Extend<No, L>( a ) | Packed.Extend<No, L>( b ) << L.Bits;
}

public struct ExtractVector<Q, D, N, M, K> : IOp where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Float4 n = N.Whole( v, ref i );
		Float4 m = M.Whole( v, ref i );
		int start = (int)K.Of( ref i );
		int shift = (start & 7) * 8;
		if ( !Q.Wide )
		{
			D.SetWhole( v, ref i, Vector.Of( Pick( Vector.Low( n ), Vector.Low( m ), shift ), 0 ) );
			return;
		}

		ulong low = start < 8 ? Pick( Vector.Low( n ), Vector.High( n ), shift ) : Pick( Vector.High( n ), Vector.Low( m ), shift );
		ulong high = start < 8 ? Pick( Vector.High( n ), Vector.Low( m ), shift ) : Pick( Vector.Low( m ), Vector.High( m ), shift );
		D.SetWhole( v, ref i, Vector.Of( low, high ) );
	}

	[MethodImpl( AggressiveInlining )]
	private static ulong Pick( ulong low, ulong high, int shift ) => shift == 0 ? low : low >> shift | high << (64 - shift);
}

public struct TableLookup<T, Q, C, D, N, M> : IShared
	where T : struct, ISwitch where Q : struct, IShape where C : struct, IConst where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		int first = N.Of( ref i );
		Float4 indices = M.Whole( v, ref i );
		Float4 kept = typeof( T ) == typeof( Yes ) ? D.Whole( v, ref i ) : default;
		ulong low = Find( v, first, Vector.Low( indices ), Vector.Low( kept ) );
		ulong high = Q.Wide ? Find( v, first, Vector.High( indices ), Vector.High( kept ) ) : 0;
		D.SetWhole( v, ref i, Vector.Of( low, high ) );
	}

	private static ulong Find( Float4[] v, int first, ulong indices, ulong kept )
	{
		ulong low = Vector.Low( v[first] );
		ulong high = Vector.High( v[first] );
		ulong found = 0;
		for ( int shift = 0; shift < 64; shift += 8 )
		{
			int index = (int)(indices >> shift) & 0xFF;
			ulong value;
			if ( index < 16 )
				value = (index < 8 ? low : high) >> index * 8;
			else if ( index < (int)C.Value * 16 )
				value = Lane.Get<LaneB>( v[first + (index >> 4) & 31], index & 15 );
			else
				value = kept >> shift;
			found |= (value & 0xFF) << shift;
		}

		return found;
	}
}

public struct Duplicate<L, Q, D, B> : IOp where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where B : struct, ISource
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = Q.Single ? B.Lane<L>( v, 0, ref i ) : Lane.Repeat<L>( B.Lane<L>( v, 0, ref i ) );
		ulong high = Q.Wide ? value : 0;
		D.SetWhole( v, ref i, Vector.Of( value, high ) );
	}
}

public struct DuplicateRegister<L, Q, D, N> : IOp where L : struct, ILane where Q : struct, IShape where D : struct, IIndex where N : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = t.KeepBits( Lane.Repeat<L>( N.Read( x, ref i ) ) );
		ulong high = Q.Wide ? value : 0;
		D.SetWhole( v, ref i, Vector.Of( value, high ) );
	}
}

public struct InsertRegister<L, D, N, K> : IOp where L : struct, ILane where D : struct, IIndex where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = t.KeepBits( N.Read( x, ref i ) );
		D.SetWhole( v, ref i, Lane.With<L>( D.Whole( v, ref i ), (int)K.Of( ref i ), value ) );
	}
}

public struct InsertElement<L, D, N, K, J> : IOp where L : struct, ILane where D : struct, IIndex where N : struct, IIndex where K : struct, INumber where J : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> D.SetWhole( v, ref i, Lane.With<L>( D.Whole( v, ref i ), (int)K.Of( ref i ), Lane.Get<L>( N.Whole( v, ref i ), (int)J.Of( ref i ) ) ) );
}

public struct MoveToRegister<G, S, L, D, N, K> : IOp
	where G : struct, ISwitch where S : struct, ISize where L : struct, ILane where D : struct, IIndex where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> D.Write( x, ref i, Reg.Trim<S>( Lane.Extend<G, L>( Lane.Get<L>( N.Whole( v, ref i ), (int)K.Of( ref i ) ) ) ) );
}

public struct CopyVector<D, N> : IOp where D : struct, IIndex where N : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => D.SetWhole( v, ref i, N.Whole( v, ref i ) );
}

public struct SetVector<Q, D, K> : IOp where Q : struct, IShape where D : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = K.Of( ref i );
		if ( Fp.HasSignaling( value ) )
			value = t.KeepBits( value );
		ulong high = Q.Wide ? value : 0;
		D.SetWhole( v, ref i, Vector.Of( value, high ) );
	}
}

public struct LoadStructures<L, Q, G, R, C, D, P> : IShared
	where L : struct, ILane where Q : struct, IShape where G : struct, ISwitch where R : struct, IConst where C : struct, IConst where D : struct, IIndex
	where P : struct, IAddress
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		int lanes = (Q.Wide ? 128 : 64) / L.Bits;
		int repeats = (int)R.Value;
		int structure = (int)C.Value;
		int d = D.Of( ref i );
		ulong at = address;
		if ( structure == 1 )
		{
			int size = Q.Wide ? 16 : 8;
			for ( int repeat = 0; repeat < repeats; repeat++ )
				Whole( t.Memory, v, (d + repeat) & 31, address + (ulong)(repeat * size) );
			return;
		}

		for ( int repeat = 0; repeat < repeats; repeat++ )
		{
			for ( int lane = 0; lane < lanes; lane++ )
			{
				for ( int part = 0; part < structure; part++ )
				{
					int register = (d + repeat + part) & 31;
					if ( typeof( G ) == typeof( Yes ) )
					{
						v[register] = Lane.With<L>( v[register], lane, Structure.Read<L>( t.Memory, at ) );
						if ( !Q.Wide && lane == lanes - 1 )
							v[register] = Vector.KeepLow( v[register] );
					}
					else
					{
						Structure.Write<L>( t.Memory, at, Lane.Get<L>( v[register], lane ) );
					}
					at += (ulong)(L.Bits / 8);
				}
			}
		}
	}

	[MethodImpl( AggressiveInlining )]
	private static void Whole( GuestMemory memory, Float4[] v, int register, ulong address )
	{
		if ( typeof( G ) == typeof( Yes ) )
		{
			v[register] = Vector.Of( memory.Read64( address ), Q.Wide ? memory.Read64( address + 8 ) : 0 );
			return;
		}

		memory.Write64( address, Vector.Low( v[register] ) );
		if ( Q.Wide )
			memory.Write64( address + 8, Vector.High( v[register] ) );
	}
}

public struct LoadOneLane<L, G, D, K, P> : IOp where L : struct, ILane where G : struct, ISwitch where D : struct, IIndex where K : struct, INumber where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		if ( typeof( G ) == typeof( Yes ) )
			D.SetWhole( v, ref i, Lane.With<L>( D.Whole( v, ref i ), (int)K.Of( ref i ), Structure.Read<L>( t.Memory, address ) ) );
		else
			Structure.Write<L>( t.Memory, address, Lane.Get<L>( D.Whole( v, ref i ), (int)K.Of( ref i ) ) );
	}
}

public struct LoadLane<L, G, C, D, K, P> : IShared
	where L : struct, ILane where G : struct, ISwitch where C : struct, IConst where D : struct, IIndex where K : struct, INumber where P : struct, IAddress
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		int lane = (int)K.Of( ref i );
		for ( int part = 0; part < (int)C.Value; part++ )
		{
			int register = (D.Of( ref i ) + part) & 31;
			ulong at = address + (ulong)(part * L.Bits / 8);
			if ( typeof( G ) == typeof( Yes ) )
				v[register] = Lane.With<L>( v[register], lane, Structure.Read<L>( t.Memory, at ) );
			else
				Structure.Write<L>( t.Memory, at, Lane.Get<L>( v[register], lane ) );
		}
	}
}

public struct LoadRepeat<L, Q, C, D, P> : IShared where L : struct, ILane where Q : struct, IShape where C : struct, IConst where D : struct, IIndex where P : struct, IAddress
{
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		for ( int part = 0; part < (int)C.Value; part++ )
		{
			ulong value = Lane.Repeat<L>( Structure.Read<L>( t.Memory, address + (ulong)(part * L.Bits / 8) ) );
			v[(D.Of( ref i ) + part) & 31] = Vector.Of( value, Q.Wide ? value : 0 );
		}
	}
}

public static class Structure
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read<L>( GuestMemory memory, ulong address ) where L : struct, ILane
		=> L.Bits switch { 8 => memory.Read8( address ), 16 => memory.Read16( address ), 32 => memory.Read32( address ), _ => memory.Read64( address ) };

	[MethodImpl( AggressiveInlining )]
	public static void Write<L>( GuestMemory memory, ulong address, ulong value ) where L : struct, ILane
	{
		if ( typeof( L ) == typeof( LaneB ) ) memory.Write8( address, (byte)value );
		else if ( typeof( L ) == typeof( LaneH ) ) memory.Write16( address, (ushort)value );
		else if ( typeof( L ) == typeof( LaneS ) ) memory.Write32( address, (uint)value );
		else memory.Write64( address, value );
	}
}
