using System.Runtime.CompilerServices;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Emulotl.Switch;

public struct Frame
{
	public ulong X0, X1, X2, X3, X4, X5, X6, X7, X8, X9, X10, X11, X12, X13, X14, X15;
	public ulong X16, X17, X18, X19, X20, X21, X22, X23, X24, X25, X26, X27, X28, X29, X30, X31;
	public Float4 V0, V1, V2, V3, V4, V5, V6, V7, V8, V9, V10, V11, V12, V13, V14, V15;
	public Float4 V16, V17, V18, V19, V20, V21, V22, V23, V24, V25, V26, V27, V28, V29, V30, V31;
	public ulong Imm;
	public ulong Imm2;
	public byte D;
	public byte N;
	public byte M;
	public byte A;
}

public struct Known { }
public struct Fetched { }
public struct Written { }
public struct Held { }

public struct HolderX0<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[0] : typeof( S ) == typeof( Fetched ) ? i.X0 = x[0] : i.X0;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[0] = value;
		i.X0 = value;
	}
}

public struct HolderX1<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[1] : typeof( S ) == typeof( Fetched ) ? i.X1 = x[1] : i.X1;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[1] = value;
		i.X1 = value;
	}
}

public struct HolderX2<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[2] : typeof( S ) == typeof( Fetched ) ? i.X2 = x[2] : i.X2;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[2] = value;
		i.X2 = value;
	}
}

public struct HolderX3<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[3] : typeof( S ) == typeof( Fetched ) ? i.X3 = x[3] : i.X3;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[3] = value;
		i.X3 = value;
	}
}

public struct HolderX4<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[4] : typeof( S ) == typeof( Fetched ) ? i.X4 = x[4] : i.X4;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[4] = value;
		i.X4 = value;
	}
}

public struct HolderX5<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[5] : typeof( S ) == typeof( Fetched ) ? i.X5 = x[5] : i.X5;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[5] = value;
		i.X5 = value;
	}
}

public struct HolderX6<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[6] : typeof( S ) == typeof( Fetched ) ? i.X6 = x[6] : i.X6;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[6] = value;
		i.X6 = value;
	}
}

public struct HolderX7<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[7] : typeof( S ) == typeof( Fetched ) ? i.X7 = x[7] : i.X7;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[7] = value;
		i.X7 = value;
	}
}

public struct HolderX8<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[8] : typeof( S ) == typeof( Fetched ) ? i.X8 = x[8] : i.X8;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[8] = value;
		i.X8 = value;
	}
}

public struct HolderX9<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[9] : typeof( S ) == typeof( Fetched ) ? i.X9 = x[9] : i.X9;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[9] = value;
		i.X9 = value;
	}
}

public struct HolderX10<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[10] : typeof( S ) == typeof( Fetched ) ? i.X10 = x[10] : i.X10;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[10] = value;
		i.X10 = value;
	}
}

public struct HolderX11<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[11] : typeof( S ) == typeof( Fetched ) ? i.X11 = x[11] : i.X11;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[11] = value;
		i.X11 = value;
	}
}

public struct HolderX12<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[12] : typeof( S ) == typeof( Fetched ) ? i.X12 = x[12] : i.X12;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[12] = value;
		i.X12 = value;
	}
}

public struct HolderX13<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[13] : typeof( S ) == typeof( Fetched ) ? i.X13 = x[13] : i.X13;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[13] = value;
		i.X13 = value;
	}
}

public struct HolderX14<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[14] : typeof( S ) == typeof( Fetched ) ? i.X14 = x[14] : i.X14;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[14] = value;
		i.X14 = value;
	}
}

public struct HolderX15<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[15] : typeof( S ) == typeof( Fetched ) ? i.X15 = x[15] : i.X15;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[15] = value;
		i.X15 = value;
	}
}

public struct HolderX16<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[16] : typeof( S ) == typeof( Fetched ) ? i.X16 = x[16] : i.X16;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[16] = value;
		i.X16 = value;
	}
}

public struct HolderX17<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[17] : typeof( S ) == typeof( Fetched ) ? i.X17 = x[17] : i.X17;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[17] = value;
		i.X17 = value;
	}
}

public struct HolderX18<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[18] : typeof( S ) == typeof( Fetched ) ? i.X18 = x[18] : i.X18;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[18] = value;
		i.X18 = value;
	}
}

public struct HolderX19<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[19] : typeof( S ) == typeof( Fetched ) ? i.X19 = x[19] : i.X19;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[19] = value;
		i.X19 = value;
	}
}

public struct HolderX20<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[20] : typeof( S ) == typeof( Fetched ) ? i.X20 = x[20] : i.X20;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[20] = value;
		i.X20 = value;
	}
}

public struct HolderX21<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[21] : typeof( S ) == typeof( Fetched ) ? i.X21 = x[21] : i.X21;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[21] = value;
		i.X21 = value;
	}
}

public struct HolderX22<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[22] : typeof( S ) == typeof( Fetched ) ? i.X22 = x[22] : i.X22;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[22] = value;
		i.X22 = value;
	}
}

public struct HolderX23<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[23] : typeof( S ) == typeof( Fetched ) ? i.X23 = x[23] : i.X23;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[23] = value;
		i.X23 = value;
	}
}

public struct HolderX24<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[24] : typeof( S ) == typeof( Fetched ) ? i.X24 = x[24] : i.X24;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[24] = value;
		i.X24 = value;
	}
}

public struct HolderX25<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[25] : typeof( S ) == typeof( Fetched ) ? i.X25 = x[25] : i.X25;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[25] = value;
		i.X25 = value;
	}
}

public struct HolderX26<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[26] : typeof( S ) == typeof( Fetched ) ? i.X26 = x[26] : i.X26;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[26] = value;
		i.X26 = value;
	}
}

public struct HolderX27<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[27] : typeof( S ) == typeof( Fetched ) ? i.X27 = x[27] : i.X27;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[27] = value;
		i.X27 = value;
	}
}

public struct HolderX28<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[28] : typeof( S ) == typeof( Fetched ) ? i.X28 = x[28] : i.X28;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[28] = value;
		i.X28 = value;
	}
}

public struct HolderX29<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[29] : typeof( S ) == typeof( Fetched ) ? i.X29 = x[29] : i.X29;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[29] = value;
		i.X29 = value;
	}
}

public struct HolderX30<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[30] : typeof( S ) == typeof( Fetched ) ? i.X30 = x[30] : i.X30;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[30] = value;
		i.X30 = value;
	}
}

public struct HolderX31<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Read( ulong[] x, ref Frame i ) => typeof( S ) == typeof( Written ) ? x[31] : typeof( S ) == typeof( Fetched ) ? i.X31 = x[31] : i.X31;

	[MethodImpl( AggressiveInlining )]
	public static void Write( ulong[] x, ref Frame i, ulong value )
	{
		if ( typeof( S ) != typeof( Held ) )
			x[31] = value;
		i.X31 = value;
	}
}

public struct HolderV0<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[0] : typeof( S ) == typeof( Fetched ) ? i.V0 = v[0] : i.V0;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[0] = value;
		i.V0 = value;
	}
}

public struct HolderV1<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[1] : typeof( S ) == typeof( Fetched ) ? i.V1 = v[1] : i.V1;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[1] = value;
		i.V1 = value;
	}
}

public struct HolderV2<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[2] : typeof( S ) == typeof( Fetched ) ? i.V2 = v[2] : i.V2;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[2] = value;
		i.V2 = value;
	}
}

public struct HolderV3<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[3] : typeof( S ) == typeof( Fetched ) ? i.V3 = v[3] : i.V3;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[3] = value;
		i.V3 = value;
	}
}

public struct HolderV4<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[4] : typeof( S ) == typeof( Fetched ) ? i.V4 = v[4] : i.V4;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[4] = value;
		i.V4 = value;
	}
}

public struct HolderV5<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[5] : typeof( S ) == typeof( Fetched ) ? i.V5 = v[5] : i.V5;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[5] = value;
		i.V5 = value;
	}
}

public struct HolderV6<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[6] : typeof( S ) == typeof( Fetched ) ? i.V6 = v[6] : i.V6;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[6] = value;
		i.V6 = value;
	}
}

public struct HolderV7<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[7] : typeof( S ) == typeof( Fetched ) ? i.V7 = v[7] : i.V7;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[7] = value;
		i.V7 = value;
	}
}

public struct HolderV8<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[8] : typeof( S ) == typeof( Fetched ) ? i.V8 = v[8] : i.V8;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[8] = value;
		i.V8 = value;
	}
}

public struct HolderV9<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[9] : typeof( S ) == typeof( Fetched ) ? i.V9 = v[9] : i.V9;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[9] = value;
		i.V9 = value;
	}
}

public struct HolderV10<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[10] : typeof( S ) == typeof( Fetched ) ? i.V10 = v[10] : i.V10;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[10] = value;
		i.V10 = value;
	}
}

public struct HolderV11<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[11] : typeof( S ) == typeof( Fetched ) ? i.V11 = v[11] : i.V11;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[11] = value;
		i.V11 = value;
	}
}

public struct HolderV12<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[12] : typeof( S ) == typeof( Fetched ) ? i.V12 = v[12] : i.V12;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[12] = value;
		i.V12 = value;
	}
}

public struct HolderV13<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[13] : typeof( S ) == typeof( Fetched ) ? i.V13 = v[13] : i.V13;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[13] = value;
		i.V13 = value;
	}
}

public struct HolderV14<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[14] : typeof( S ) == typeof( Fetched ) ? i.V14 = v[14] : i.V14;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[14] = value;
		i.V14 = value;
	}
}

public struct HolderV15<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[15] : typeof( S ) == typeof( Fetched ) ? i.V15 = v[15] : i.V15;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[15] = value;
		i.V15 = value;
	}
}

public struct HolderV16<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[16] : typeof( S ) == typeof( Fetched ) ? i.V16 = v[16] : i.V16;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[16] = value;
		i.V16 = value;
	}
}

public struct HolderV17<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[17] : typeof( S ) == typeof( Fetched ) ? i.V17 = v[17] : i.V17;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[17] = value;
		i.V17 = value;
	}
}

public struct HolderV18<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[18] : typeof( S ) == typeof( Fetched ) ? i.V18 = v[18] : i.V18;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[18] = value;
		i.V18 = value;
	}
}

public struct HolderV19<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[19] : typeof( S ) == typeof( Fetched ) ? i.V19 = v[19] : i.V19;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[19] = value;
		i.V19 = value;
	}
}

public struct HolderV20<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[20] : typeof( S ) == typeof( Fetched ) ? i.V20 = v[20] : i.V20;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[20] = value;
		i.V20 = value;
	}
}

public struct HolderV21<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[21] : typeof( S ) == typeof( Fetched ) ? i.V21 = v[21] : i.V21;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[21] = value;
		i.V21 = value;
	}
}

public struct HolderV22<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[22] : typeof( S ) == typeof( Fetched ) ? i.V22 = v[22] : i.V22;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[22] = value;
		i.V22 = value;
	}
}

public struct HolderV23<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[23] : typeof( S ) == typeof( Fetched ) ? i.V23 = v[23] : i.V23;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[23] = value;
		i.V23 = value;
	}
}

public struct HolderV24<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[24] : typeof( S ) == typeof( Fetched ) ? i.V24 = v[24] : i.V24;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[24] = value;
		i.V24 = value;
	}
}

public struct HolderV25<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[25] : typeof( S ) == typeof( Fetched ) ? i.V25 = v[25] : i.V25;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[25] = value;
		i.V25 = value;
	}
}

public struct HolderV26<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[26] : typeof( S ) == typeof( Fetched ) ? i.V26 = v[26] : i.V26;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[26] = value;
		i.V26 = value;
	}
}

public struct HolderV27<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[27] : typeof( S ) == typeof( Fetched ) ? i.V27 = v[27] : i.V27;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[27] = value;
		i.V27 = value;
	}
}

public struct HolderV28<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[28] : typeof( S ) == typeof( Fetched ) ? i.V28 = v[28] : i.V28;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[28] = value;
		i.V28 = value;
	}
}

public struct HolderV29<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[29] : typeof( S ) == typeof( Fetched ) ? i.V29 = v[29] : i.V29;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[29] = value;
		i.V29 = value;
	}
}

public struct HolderV30<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[30] : typeof( S ) == typeof( Fetched ) ? i.V30 = v[30] : i.V30;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[30] = value;
		i.V30 = value;
	}
}

public struct HolderV31<S> : IIndex where S : struct
{
	[MethodImpl( AggressiveInlining )]
	public static ulong Bits<L>( Float4[] v, ref Frame i ) where L : struct, ILane => Vector.Bits<L>( Whole( v, ref i ) );

	[MethodImpl( AggressiveInlining )]
	public static void SetBits( Float4[] v, ref Frame i, ulong value ) => SetWhole( v, ref i, Vector.Of( value ) );

	[MethodImpl( AggressiveInlining )]
	public static float Single( Float4[] v, ref Frame i ) => Whole( v, ref i ).X;

	[MethodImpl( AggressiveInlining )]
	public static void SetSingle( Float4[] v, ref Frame i, float value ) => SetWhole( v, ref i, Float4.CreateScalar( value ) );

	[MethodImpl( AggressiveInlining )]
	public static Float4 Whole( Float4[] v, ref Frame i ) => typeof( S ) == typeof( Written ) ? v[31] : typeof( S ) == typeof( Fetched ) ? i.V31 = v[31] : i.V31;

	[MethodImpl( AggressiveInlining )]
	public static void SetWhole( Float4[] v, ref Frame i, Float4 value )
	{
		if ( typeof( S ) != typeof( Held ) )
			v[31] = value;
		i.V31 = value;
	}
}
