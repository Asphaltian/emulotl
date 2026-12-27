using System.Runtime.CompilerServices;

namespace Emulotl.Nds;

public interface IJitStep
{
	static abstract long Run( long s, ARM cpu, ulong a, ulong b );
}

public interface IJitCode
{
	static abstract long Run( long s, ARM cpu );
}

public interface IJitWord
{
	static abstract ulong Value { get; }
}

public struct JitWord<A, B, C, D, E, F, G, H> : IJitWord
	where A : struct where B : struct where C : struct where D : struct where E : struct where F : struct where G : struct where H : struct
{
	public static ulong Value
	{
		[MethodImpl( MethodImplOptions.AggressiveInlining )]
		get => (ulong)(uint)(Unsafe.SizeOf<A>() - 1) << 56 | (ulong)(uint)(Unsafe.SizeOf<B>() - 1) << 48
			| (ulong)(uint)(Unsafe.SizeOf<C>() - 1) << 40 | (ulong)(uint)(Unsafe.SizeOf<D>() - 1) << 32
			| (ulong)(uint)(Unsafe.SizeOf<E>() - 1) << 24 | (ulong)(uint)(Unsafe.SizeOf<F>() - 1) << 16
			| (ulong)(uint)(Unsafe.SizeOf<G>() - 1) << 8 | (ulong)(uint)(Unsafe.SizeOf<H>() - 1);
	}
}

public struct JitCode<S, A, B> : IJitCode where S : struct, IJitStep where A : struct, IJitWord where B : struct, IJitWord
{
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static long Run( long s, ARM cpu ) => JitSteps.At( s, A.Value ) ? S.Run( s, cpu, A.Value, B.Value ) : s;
}

public struct JitNothing : IJitCode
{
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static long Run( long s, ARM cpu ) => s;
}

public struct JitSequence<A, B, C, D> : IJitCode where A : struct, IJitCode where B : struct, IJitCode where C : struct, IJitCode where D : struct, IJitCode
{
	[MethodImpl( MethodImplOptions.AggressiveInlining )]
	public static long Run( long s, ARM cpu )
	{
		s = A.Run( s, cpu );
		s = B.Run( s, cpu );
		s = C.Run( s, cpu );
		return D.Run( s, cpu );
	}
}

public abstract class JitRoutine
{
	public abstract long Run( ARM cpu, long state );
}

public sealed class JitRoutine<T> : JitRoutine where T : struct, IJitCode
{
	[MethodImpl( MethodImplOptions.AggressiveOptimization )]
	public override long Run( ARM cpu, long state ) => T.Run( state, cpu );
}
