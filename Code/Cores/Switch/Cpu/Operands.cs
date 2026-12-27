using System.Runtime.CompilerServices;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Emulotl.Switch;

public enum Flow : byte
{
	None,
	Jump,
	Conditional,
	Call,
	Indirect,
	Exit,
}

public struct Inst
{
	public Operation Op;
	public ulong Imm;
	public ulong Imm2;
	public byte D;
	public byte N;
	public byte M;
	public byte A;
	public Flow Flow;
	public bool ReadsFlags;
	public bool WritesFlags;
}

public interface IOp
{
	static abstract void Run( ArmThread t, ulong[] x, Float4[] v, ref Frame i );
}

public interface IShared : IOp { }

public interface IIndex
{
	static virtual int Of( ref Frame i ) => throw new NotSupportedException();
	static virtual ulong Read( ulong[] x, ref Frame i ) => throw new NotSupportedException();
	static virtual void Write( ulong[] x, ref Frame i, ulong value ) => throw new NotSupportedException();
	static virtual ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => throw new NotSupportedException();
	static virtual void SetBits( Float4[] v, ref Frame i, ulong value ) => throw new NotSupportedException();
	static virtual float Single( Float4[] v, ref Frame i ) => throw new NotSupportedException();
	static virtual void SetSingle( Float4[] v, ref Frame i, float value ) => throw new NotSupportedException();
	static virtual Float4 Whole( Float4[] v, ref Frame i ) => throw new NotSupportedException();
	static virtual void SetWhole( Float4[] v, ref Frame i, Float4 value ) => throw new NotSupportedException();
}

public interface INumber
{
	static abstract ulong Of( ref Frame i );
}

public struct RegD : IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( ref Frame i ) => i.D;

	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => Reg.Get( x, i.D );

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value ) => Reg.Set( x, i.D, value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( v[i.D] );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => v[i.D] = Vector.Of( value );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => v[i.D].X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => v[i.D] = Float4.CreateScalar( value );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => v[i.D];

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value ) => v[i.D] = value;
}

public struct RegN : IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( ref Frame i ) => i.N;

	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => Reg.Get( x, i.N );

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value ) => Reg.Set( x, i.N, value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( v[i.N] );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => v[i.N] = Vector.Of( value );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => v[i.N].X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => v[i.N] = Float4.CreateScalar( value );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => v[i.N];

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value ) => v[i.N] = value;
}

public struct RegM : IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( ref Frame i ) => i.M;

	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => Reg.Get( x, i.M );

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value ) => Reg.Set( x, i.M, value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( v[i.M] );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => v[i.M] = Vector.Of( value );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => v[i.M].X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => v[i.M] = Float4.CreateScalar( value );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => v[i.M];

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value ) => v[i.M] = value;
}

public struct RegA : IIndex
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( ref Frame i ) => i.A;

	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => Reg.Get( x, i.A );

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value ) => Reg.Set( x, i.A, value );

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( v[i.A] );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => v[i.A] = Vector.Of( value );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => v[i.A].X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => v[i.A] = Float4.CreateScalar( value );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => v[i.A];

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value ) => v[i.A] = value;
}

public struct Imm : INumber { [MethodImpl( AggressiveInlining )] public static ulong Of( ref Frame i ) => i.Imm; }
public struct Imm2 : INumber { [MethodImpl( AggressiveInlining )] public static ulong Of( ref Frame i ) => i.Imm2; }

public interface IConst
{
	static abstract ulong Value { get; }
}

public struct Const1<A> : IConst, INumber where A : struct
{
	public static ulong Value { [MethodImpl( AggressiveInlining )] get => (ulong)(uint)(Unsafe.SizeOf<A>() - 1); }

	[MethodImpl( AggressiveInlining )]
	public static ulong Of( ref Frame i ) => (ulong)(uint)(Unsafe.SizeOf<A>() - 1);
}

public struct Const2<A, B> : IConst, INumber where A : struct where B : struct
{
	public static ulong Value { [MethodImpl( AggressiveInlining )] get => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1); }

	[MethodImpl( AggressiveInlining )]
	public static ulong Of( ref Frame i ) => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1);
}

public struct Const4<A, B, C, D> : IConst, INumber where A : struct where B : struct where C : struct where D : struct
{
	public static ulong Value
	{
		[MethodImpl( AggressiveInlining )]
		get => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 24 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1) << 16
			| (ulong)(uint)(Unsafe.SizeOf<C>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<D>() - 1);
	}

	[MethodImpl( AggressiveInlining )]
	public static ulong Of( ref Frame i ) => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 24 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1) << 16
		| (ulong)(uint)(Unsafe.SizeOf<C>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<D>() - 1);
}

public struct Const8<A, B, C, D, E, F, G, H> : IConst, INumber
	where A : struct where B : struct where C : struct where D : struct where E : struct where F : struct where G : struct where H : struct
{
	public static ulong Value
	{
		[MethodImpl( AggressiveInlining )]
		get => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 56 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1) << 48
			| (ulong)(uint)(Unsafe.SizeOf<C>() - 1) << 40 | (ulong)(uint)(Unsafe.SizeOf<D>() - 1) << 32
			| (ulong)(uint)(Unsafe.SizeOf<E>() - 1) << 24 | (ulong)(uint)(Unsafe.SizeOf<F>() - 1) << 16
			| (ulong)(uint)(Unsafe.SizeOf<G>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<H>() - 1);
	}

	[MethodImpl( AggressiveInlining )]
	public static ulong Of( ref Frame i ) => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 56 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1) << 48
		| (ulong)(uint)(Unsafe.SizeOf<C>() - 1) << 40 | (ulong)(uint)(Unsafe.SizeOf<D>() - 1) << 32
		| (ulong)(uint)(Unsafe.SizeOf<E>() - 1) << 24 | (ulong)(uint)(Unsafe.SizeOf<F>() - 1) << 16
		| (ulong)(uint)(Unsafe.SizeOf<G>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<H>() - 1);
}

public struct Register<K> : IIndex where K : struct
{
	[MethodImpl( AggressiveInlining )]
	public static int Of( ref Frame i ) => Unsafe.SizeOf<K>() - 1;

	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => Unsafe.SizeOf<K>() - 1 == ArmThread.ZR ? 0 : x[Unsafe.SizeOf<K>() - 1];

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( Unsafe.SizeOf<K>() - 1 != ArmThread.ZR )
			x[Unsafe.SizeOf<K>() - 1] = value;
	}

	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( v[Unsafe.SizeOf<K>() - 1] );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => v[Unsafe.SizeOf<K>() - 1] = Vector.Of( value );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => v[Unsafe.SizeOf<K>() - 1].X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => v[Unsafe.SizeOf<K>() - 1] = Float4.CreateScalar( value );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => v[Unsafe.SizeOf<K>() - 1];

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value ) => v[Unsafe.SizeOf<K>() - 1] = value;
}

public interface ISize
{
	static abstract bool Is64 { get; }
}

public struct W : ISize { public static bool Is64 { [MethodImpl( AggressiveInlining )] get => false; } }
public struct X : ISize { public static bool Is64 { [MethodImpl( AggressiveInlining )] get => true; } }

public interface ISwitch
{
	static abstract bool On { get; }
}

public struct Yes : ISwitch { public static bool On { [MethodImpl( AggressiveInlining )] get => true; } }
public struct No : ISwitch { public static bool On { [MethodImpl( AggressiveInlining )] get => false; } }
public struct SetFlags : ISwitch { public static bool On { [MethodImpl( AggressiveInlining )] get => true; } }
public struct KeepFlags : ISwitch { public static bool On { [MethodImpl( AggressiveInlining )] get => false; } }

public static class Reg
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Get( ulong[] x, int index ) => index == ArmThread.ZR ? 0 : x[index];

	[MethodImpl( AggressiveInlining )]
	public static void Set( ulong[] x, int index, ulong value )
	{
		if ( index != ArmThread.ZR )
			x[index] = value;
	}

	[MethodImpl( AggressiveInlining )]
	public static ulong Trim<S>( ulong value ) where S : struct, ISize => typeof( S ) == typeof( X ) ? value : (uint)value;
}
