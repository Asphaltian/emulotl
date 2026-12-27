using System.Runtime.CompilerServices;
using System.Threading;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Emulotl.Switch;

public interface IAddress
{
	static abstract ulong Get( ulong[] x, ref Frame i );
}

public struct AtOffset<N, K> : IAddress where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i ) => N.Read( x, ref i ) + K.Of( ref i );
}

public struct AtNear<N, C> : IAddress where N : struct, IIndex where C : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i ) => N.Read( x, ref i ) + (ulong)(Unsafe.SizeOf<C>() - 1);
}

public struct BeforeIndex<N, K> : IAddress where N : struct, IIndex where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i )
	{
		ulong address = N.Read( x, ref i ) + K.Of( ref i );
		N.Write( x, ref i, address );
		return address;
	}
}

public struct AfterIndex<N, B> : IAddress where N : struct, IIndex where B : struct, IValue
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i )
	{
		ulong address = N.Read( x, ref i );
		N.Write( x, ref i, address + B.Get( x, ref i ) );
		return address;
	}
}

public struct AtRegister<N, B> : IAddress where N : struct, IIndex where B : struct, IValue
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i ) => N.Read( x, ref i ) + B.Get( x, ref i );
}

public struct AtFixed<K> : IAddress where K : struct, INumber
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, ref Frame i ) => K.Of( ref i );
}

public interface IAccess
{
	static abstract int Bytes { get; }
	static abstract ulong Read( ArmThread t, ulong address );
	static abstract void Write( ArmThread t, ulong address, ulong value );
	static virtual Float4 ReadVector( ArmThread t, ulong address ) => throw new NotSupportedException();
	static virtual void WriteVector( ArmThread t, ulong address, Float4 value ) => throw new NotSupportedException();
	static abstract void ReadPair( ArmThread t, ulong address, ulong[] target, int indices );
	static abstract void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second );
	static abstract void WritePair( ArmThread t, ulong address, ulong[] source, int indices );
	static abstract void WritePair( ArmThread t, ulong address, ulong first, ulong second );
}

public static class Pair
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( int first, int second ) => first | second << 8;
}

public struct Access8 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 1; }
	[MethodImpl( AggressiveInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read8( address );
	[MethodImpl( AggressiveInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write8( address, (byte)value );
	public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => throw new NotSupportedException();
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => throw new NotSupportedException();
}

public struct Access16 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 2; }
	[MethodImpl( AggressiveInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read16( address );
	[MethodImpl( AggressiveInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write16( address, (ushort)value );
	public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => throw new NotSupportedException();
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => throw new NotSupportedException();
}

public struct Access32 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 4; }
	[MethodImpl( AggressiveInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read32( address );
	[MethodImpl( AggressiveInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write32( address, (uint)value );
	[MethodImpl( AggressiveInlining )] public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => t.Memory.ReadPair32( address, target, indices );
	[MethodImpl( AggressiveInlining )]
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => t.Memory.ReadPair32( address, out first, out second );
	[MethodImpl( AggressiveInlining )] public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => t.Memory.WritePair32( address, source, indices );
	[MethodImpl( AggressiveInlining )] public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => t.Memory.WritePair32( address, first, second );
}

public struct Access64 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 8; }
	[MethodImpl( AggressiveInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read64( address );
	[MethodImpl( AggressiveInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write64( address, value );
	[MethodImpl( AggressiveInlining )] public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => t.Memory.ReadPair64( address, target, indices );
	[MethodImpl( AggressiveInlining )]
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => t.Memory.ReadPair64( address, out first, out second );
	[MethodImpl( AggressiveInlining )] public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => t.Memory.WritePair64( address, source, indices );
	[MethodImpl( AggressiveInlining )] public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => t.Memory.WritePair64( address, first, second );
	[MethodImpl( AggressiveInlining )] public static Float4 ReadVector( ArmThread t, ulong address ) => t.Memory.ReadVector( address );
	[MethodImpl( AggressiveInlining )] public static void WriteVector( ArmThread t, ulong address, Float4 value ) => t.Memory.WriteVector( address, value );
}

public struct Far8 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 1; }
	[MethodImpl( NoInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read8( address );
	[MethodImpl( NoInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write8( address, (byte)value );
	public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => throw new NotSupportedException();
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => throw new NotSupportedException();
}

public struct Far16 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 2; }
	[MethodImpl( NoInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read16( address );
	[MethodImpl( NoInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write16( address, (ushort)value );
	public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => throw new NotSupportedException();
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => throw new NotSupportedException();
	public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => throw new NotSupportedException();
}

public struct Far32 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 4; }
	[MethodImpl( NoInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read32( address );
	[MethodImpl( NoInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write32( address, (uint)value );
	[MethodImpl( NoInlining )] public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => t.Memory.ReadPair32( address, target, indices );
	[MethodImpl( AggressiveInlining )]
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => t.Memory.ReadPair32( address, out first, out second );
	[MethodImpl( NoInlining )] public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => t.Memory.WritePair32( address, source, indices );
	[MethodImpl( NoInlining )] public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => t.Memory.WritePair32( address, first, second );
}

public struct Far64 : IAccess
{
	public static int Bytes { [MethodImpl( AggressiveInlining )] get => 8; }
	[MethodImpl( NoInlining )] public static ulong Read( ArmThread t, ulong address ) => t.Memory.Read64( address );
	[MethodImpl( NoInlining )] public static void Write( ArmThread t, ulong address, ulong value ) => t.Memory.Write64( address, value );
	[MethodImpl( NoInlining )] public static void ReadPair( ArmThread t, ulong address, ulong[] target, int indices ) => t.Memory.ReadPair64( address, target, indices );
	[MethodImpl( AggressiveInlining )]
	public static void ReadPair( ArmThread t, ulong address, out ulong first, out ulong second ) => t.Memory.ReadPair64( address, out first, out second );
	[MethodImpl( NoInlining )] public static void WritePair( ArmThread t, ulong address, ulong[] source, int indices ) => t.Memory.WritePair64( address, source, indices );
	[MethodImpl( NoInlining )] public static void WritePair( ArmThread t, ulong address, ulong first, ulong second ) => t.Memory.WritePair64( address, first, second );
	[MethodImpl( NoInlining )] public static Float4 ReadVector( ArmThread t, ulong address ) => t.Memory.ReadVector( address );
	[MethodImpl( NoInlining )] public static void WriteVector( ArmThread t, ulong address, Float4 value ) => t.Memory.WriteVector( address, value );
}

public struct Load<W, E, S, D, P> : IOp where W : struct, IAccess where E : struct, IExtend where S : struct, ISize where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = W.Read( t, P.Get( x, ref i ) );
		if ( typeof( E ) != typeof( Uxtx ) )
			value = E.Apply( value );
		D.Write( x, ref i, typeof( S ) == typeof( X ) ? value : (uint)value );
	}
}

public struct LoadAcquire<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = W.Read( t, P.Get( x, ref i ) );
		t.Acquire();
		D.Write( x, ref i, value );
	}
}

public struct Store<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = D.Read( x, ref i );
		W.Write( t, P.Get( x, ref i ), value );
	}
}

public struct StoreRelease<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong value = D.Read( x, ref i );
		ulong address = P.Get( x, ref i );
		t.Memory.Monitor.Enter( address );
		W.Write( t, address, value );
		t.Memory.Monitor.Leave( address );
	}
}

public struct LoadPair<W, E, D, A, P> : IOp where W : struct, IAccess where E : struct, IExtend where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		W.ReadPair( t, P.Get( x, ref i ), out ulong first, out ulong second );
		if ( typeof( E ) != typeof( Uxtx ) )
		{
			first = E.Apply( first );
			second = E.Apply( second );
		}

		A.Write( x, ref i, second );
		D.Write( x, ref i, first );
	}
}

public struct StorePair<W, D, A, P> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong first = D.Read( x, ref i );
		ulong second = A.Read( x, ref i );
		W.WritePair( t, P.Get( x, ref i ), first, second );
	}
}

public struct LoadVector<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => D.SetBits( v, ref i, W.Read( t, P.Get( x, ref i ) ) );
}

public struct StoreVector<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => W.Write( t, P.Get( x, ref i ), D.Bits<LaneD>( v, ref i ) );
}

public struct LoadPlaces<W, D, A, P> : IOp where W : struct, IAccess where D : struct where A : struct where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => W.ReadPair( t, P.Get( x, ref i ), x, (Unsafe.SizeOf<A>() - 1) << 8 | Unsafe.SizeOf<D>() - 1 );
}

public struct StorePlaces<W, D, A, P> : IOp where W : struct, IAccess where D : struct where A : struct where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => W.WritePair( t, P.Get( x, ref i ), x, (Unsafe.SizeOf<A>() - 1) << 8 | Unsafe.SizeOf<D>() - 1 );
}

public struct LoadSingle<D, P> : IOp where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => D.SetSingle( v, ref i, BitConverter.UInt32BitsToSingle( t.Memory.Read32( P.Get( x, ref i ) ) ) );
}

public struct StoreSingle<D, P> : IOp where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => t.Memory.Write32( P.Get( x, ref i ), BitConverter.SingleToUInt32Bits( D.Single( v, ref i ) ) );
}

public struct LoadSinglePair<D, A, P> : IOp where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong both = t.Memory.Read64( P.Get( x, ref i ) );
		D.SetSingle( v, ref i, BitConverter.UInt32BitsToSingle( (uint)both ) );
		A.SetSingle( v, ref i, BitConverter.UInt32BitsToSingle( (uint)(both >> 32) ) );
	}
}

public struct StoreSinglePair<D, A, P> : IOp where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		t.Memory.Write64( address, BitConverter.SingleToUInt32Bits( D.Single( v, ref i ) ) | (ulong)BitConverter.SingleToUInt32Bits( A.Single( v, ref i ) ) << 32 );
	}
}

public struct LoadQuad<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => D.SetWhole( v, ref i, W.ReadVector( t, P.Get( x, ref i ) ) );
}

public struct StoreQuad<W, D, P> : IOp where W : struct, IAccess where D : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => W.WriteVector( t, P.Get( x, ref i ), D.Whole( v, ref i ) );
}

public struct LoadVectorPair<W, D, A, P> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		W.ReadPair( t, P.Get( x, ref i ), out ulong first, out ulong second );
		A.SetBits( v, ref i, second );
		D.SetBits( v, ref i, first );
	}
}

public struct StoreVectorPair<W, D, A, P> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> W.WritePair( t, P.Get( x, ref i ), Vector.Low( D.Whole( v, ref i ) ), Vector.Low( A.Whole( v, ref i ) ) );
}

public struct LoadQuadPair<W, D, A, P> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		D.SetWhole( v, ref i, W.ReadVector( t, address ) );
		A.SetWhole( v, ref i, W.ReadVector( t, address + 16 ) );
	}
}

public struct StoreQuadPair<W, D, A, P> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where P : struct, IAddress
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		ulong address = P.Get( x, ref i );
		W.WriteVector( t, address, D.Whole( v, ref i ) );
		W.WriteVector( t, address + 16, A.Whole( v, ref i ) );
	}
}

public static class Exclusive
{
	[MethodImpl( NoInlining )]
	public static void Load<W>( ArmThread t, ulong address ) where W : struct, IAccess
	{
		t.ExclusiveVersion = t.Memory.Monitor.Read( address );
		t.ExclusiveLow = W.Read( t, address );
		t.ExclusiveAddress = address;
	}

	[MethodImpl( NoInlining )]
	public static void LoadPair<W>( ArmThread t, ulong address ) where W : struct, IAccess
	{
		t.ExclusiveVersion = t.Memory.Monitor.Read( address );
		W.ReadPair( t, address, out t.ExclusiveLow, out t.ExclusiveHigh );
		t.ExclusiveAddress = address;
	}

	[MethodImpl( NoInlining )]
	public static ulong Store<W>( ArmThread t, ulong address, ulong value ) where W : struct, IAccess
	{
		if ( !TryEnter( t, address ) )
			return 1;

		bool isOwned = W.Read( t, address ) == t.ExclusiveLow;
		if ( isOwned )
			W.Write( t, address, value );
		t.Memory.Monitor.Leave( address );
		return isOwned ? 0UL : 1UL;
	}

	[MethodImpl( NoInlining )]
	public static ulong StorePair<W>( ArmThread t, ulong address, ulong first, ulong second ) where W : struct, IAccess
	{
		if ( !TryEnter( t, address ) )
			return 1;

		W.ReadPair( t, address, out ulong low, out ulong high );
		bool isOwned = low == t.ExclusiveLow && high == t.ExclusiveHigh;
		if ( isOwned )
			W.WritePair( t, address, first, second );
		t.Memory.Monitor.Leave( address );
		return isOwned ? 0UL : 1UL;
	}

	private static bool TryEnter( ArmThread t, ulong address )
	{
		bool isMarked = t.ExclusiveAddress == address;
		t.ExclusiveAddress = ulong.MaxValue;
		return isMarked && t.Memory.Monitor.TryEnter( address, t.ExclusiveVersion );
	}
}

public struct LoadExclusive<W, D, N> : IOp where W : struct, IAccess where D : struct, IIndex where N : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Exclusive.Load<W>( t, N.Read( x, ref i ) );
		D.Write( x, ref i, t.ExclusiveLow );
	}
}

public struct LoadExclusivePair<W, D, A, N> : IOp where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where N : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
	{
		Exclusive.LoadPair<W>( t, N.Read( x, ref i ) );
		D.Write( x, ref i, t.ExclusiveLow );
		A.Write( x, ref i, t.ExclusiveHigh );
	}
}

public struct StoreExclusive<W, D, N, M> : IOp where W : struct, IAccess where D : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => M.Write( x, ref i, Exclusive.Store<W>( t, N.Read( x, ref i ), D.Read( x, ref i ) ) );
}

public struct StoreExclusivePair<W, D, A, N, M> : IOp
	where W : struct, IAccess where D : struct, IIndex where A : struct, IIndex where N : struct, IIndex where M : struct, IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i )
		=> M.Write( x, ref i, Exclusive.StorePair<W>( t, N.Read( x, ref i ), D.Read( x, ref i ), A.Read( x, ref i ) ) );
}

public struct ClearExclusive : IOp
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => t.ExclusiveAddress = ulong.MaxValue;
}

public struct MemoryBarrier : IOp
{
	[MethodImpl( AggressiveInlining )]
	public static void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i ) => Interlocked.MemoryBarrier();
}
