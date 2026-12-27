using System.Collections.Concurrent;

namespace Emulotl.Switch;

public struct Source<K> : IIndex where K : struct { }
public struct Target<K> : IIndex where K : struct { }

public static class KeptRegisters
{
	private const ulong All = ulong.MaxValue;
	private const int FloatStart = 32;

	private static readonly Type[] _integerSlots =
	[
		typeof( HolderX0<> ), typeof( HolderX1<> ), typeof( HolderX2<> ), typeof( HolderX3<> ),
		typeof( HolderX4<> ), typeof( HolderX5<> ), typeof( HolderX6<> ), typeof( HolderX7<> ),
		typeof( HolderX8<> ), typeof( HolderX9<> ), typeof( HolderX10<> ), typeof( HolderX11<> ),
		typeof( HolderX12<> ), typeof( HolderX13<> ), typeof( HolderX14<> ), typeof( HolderX15<> ),
		typeof( HolderX16<> ), typeof( HolderX17<> ), typeof( HolderX18<> ), typeof( HolderX19<> ),
		typeof( HolderX20<> ), typeof( HolderX21<> ), typeof( HolderX22<> ), typeof( HolderX23<> ),
		typeof( HolderX24<> ), typeof( HolderX25<> ), typeof( HolderX26<> ), typeof( HolderX27<> ),
		typeof( HolderX28<> ), typeof( HolderX29<> ), typeof( HolderX30<> ), typeof( HolderX31<> ),
	];

	private static readonly Type[] _floatSlots =
	[
		typeof( HolderV0<> ), typeof( HolderV1<> ), typeof( HolderV2<> ), typeof( HolderV3<> ),
		typeof( HolderV4<> ), typeof( HolderV5<> ), typeof( HolderV6<> ), typeof( HolderV7<> ),
		typeof( HolderV8<> ), typeof( HolderV9<> ), typeof( HolderV10<> ), typeof( HolderV11<> ),
		typeof( HolderV12<> ), typeof( HolderV13<> ), typeof( HolderV14<> ), typeof( HolderV15<> ),
		typeof( HolderV16<> ), typeof( HolderV17<> ), typeof( HolderV18<> ), typeof( HolderV19<> ),
		typeof( HolderV20<> ), typeof( HolderV21<> ), typeof( HolderV22<> ), typeof( HolderV23<> ),
		typeof( HolderV24<> ), typeof( HolderV25<> ), typeof( HolderV26<> ), typeof( HolderV27<> ),
		typeof( HolderV28<> ), typeof( HolderV29<> ), typeof( HolderV30<> ), typeof( HolderV31<> ),
	];

	[SkipHotload]
	private static readonly HashSet<Type> _fusedNodes =
	[
		typeof( Decide<> ), typeof( DifferenceTest<,,,,> ), typeof( SumTest<,,,,> ), typeof( LogicTest<,,,,,> ), typeof( DifferenceTestIf<,,,,,> ),
		typeof( JumpRegister<> ), typeof( CallRegister<,> ),
	];

	[SkipHotload]
	private static readonly HashSet<Type> _uncertainNodes =
	[
		typeof( CompareIf<,,,,,> ), typeof( DifferenceTestIf<,,,,,> ), typeof( FloatTestIf<,,,,> ), typeof( FloatsTestIf<,,,,,> ), typeof( FloatSelect<,,,,> ),
	];

	[SkipHotload]
	private static readonly HashSet<Type> _toVectorNodes =
	[
		typeof( RegisterToFloat<,,,,,> ), typeof( MoveToVector<,,> ), typeof( MoveToVectorTop<,> ), typeof( DuplicateRegister<,,,> ), typeof( InsertRegister<,,,> ),
	];

	[SkipHotload]
	private static readonly HashSet<Type> _fromVectorNodes = [typeof( FloatToRegister<,,,,,,> ), typeof( MoveFromVector<,,,> ), typeof( MoveToRegister<,,,,,> )];

	[SkipHotload]
	private static readonly HashSet<Type> _vectorNodes =
	[
		typeof( LoadVector<,,> ), typeof( StoreVector<,,> ), typeof( LoadVectorPair<,,,> ), typeof( StoreVectorPair<,,,> ), typeof( CopyVector<,> ),
		typeof( ScalarFloat<,,,,> ), typeof( FloatMulAdd4<,,,,,,> ), typeof( Each<,,,,,> ), typeof( FloatTestFlags<,,> ), typeof( FloatsTest<,,,> ),
		typeof( FloatTestIf<,,,,> ), typeof( FloatsTestIf<,,,,,> ), typeof( FloatSelect<,,,,> ), typeof( SetVector<,,> ),
		typeof( LaneOf<> ), typeof( ElementOf<,> ), typeof( EachFloat<,,,,,> ), typeof( LoadQuad<,,> ), typeof( StoreQuad<,,> ), typeof( LoadQuadPair<,,,> ),
		typeof( StoreQuadPair<,,,> ), typeof( Pairwise<,,,,,> ), typeof( PairwiseAdd<,,,> ), typeof( Lengthen<,,,,,,> ), typeof( LengthenShift<,,,,,> ),
		typeof( Widen<,,,,,,> ), typeof( NarrowHigh<,,,,,,> ), typeof( NarrowShift<,,,,,,,,,> ), typeof( PairLong<,,,,,> ), typeof( Permute<,,,,,> ),
		typeof( ExtractVector<,,,,> ), typeof( Duplicate<,,,> ), typeof( InsertElement<,,,,> ), typeof( ConvertScalar<,,> ),
	];

	[SkipHotload]
	private static readonly HashSet<Type> _mergingNodes =
	[
		typeof( MoveKeep<,,,> ), typeof( BitfieldInsert<,,,,> ), typeof( Each<,,,,,> ), typeof( BeforeIndex<,> ), typeof( AfterIndex<,> ),
		typeof( EachFloat<,,,,,> ), typeof( Lengthen<,,,,,,> ), typeof( NarrowHigh<,,,,,,> ), typeof( NarrowShift<,,,,,,,,,> ), typeof( PairLong<,,,,,> ),
		typeof( InsertElement<,,,,> ), typeof( InsertRegister<,,,> ), typeof( MoveToVectorTop<,> ),
	];

	public record struct Access( ulong Read, ulong Set, ulong Lost, ulong Touched );

	private enum Kind
	{
		Unknown,
		Integer,
		Vector,
		Float,
	}

	[SkipHotload]
	private static ConcurrentDictionary<Type, Mark> _marks = new();

	private readonly record struct Mark( int Register, bool IsTarget );

	private ref struct Scan
	{
		public ulong Known;
		public ulong Unsaved;
		public ulong Needed;
		public Access Access;
		public bool IsHot;
		public bool IsMeasuring;
	}

	public static Type MakeMark( int register, bool isTarget )
	{
		Type type = MakeIndex( isTarget ? typeof( Target<> ) : typeof( Source<> ), register );
		_marks.TryAdd( type, new Mark( register, isTarget ) );
		return type;
	}

	private static Type MakeIndex( Type definition, int register ) => TypeTree.Make( definition, Sizes.Get( register + 1 ) );

	public static Type MakePlace( int register ) => MakeIndex( typeof( Register<> ), register );

	public static Access Measure( Type type, in Inst inst, bool isHot )
	{
		if ( inst.Op.IsShared )
			return new Access( All, 0, All, All );

		Scan scan = new() { IsHot = isHot, IsMeasuring = true };
		Visit( type, inst, true, false, ref scan );
		Access access = scan.Access;
		ulong lost = inst.Flow == Flow.Call ? Bit( ArmThread.LR, false ) : 0;
		if ( TypeTree.TryGet( type, out TypeTree.Node root ) && GetKind( root, true, false ) == Kind.Unknown )
			lost |= Both( inst.D ) | Both( inst.N ) | Both( inst.M ) | Both( inst.A );
		lost |= access.Lost;
		return access with { Set = access.Set & ~lost, Lost = lost, Touched = access.Touched | lost };
	}

	public static Type Apply( Type type, in Inst inst, bool isHot, ulong unsaved, ulong needed, ref ulong known )
	{
		Access access = Measure( type, inst, isHot );
		if ( !inst.Op.IsShared )
		{
			Scan scan = new() { Known = known, Unsaved = unsaved, Needed = needed, IsHot = isHot };
			type = Visit( type, inst, true, false, ref scan );
			known = known & ~access.Set | scan.Access.Read & ~access.Set | scan.Access.Set;
		}

		known &= ~access.Lost;
		return type;
	}

	private static ulong Bit( int register, bool isFloat ) => register < FloatStart ? 1UL << (isFloat ? FloatStart + register : register) : 0;

	private static ulong Both( int register ) => Bit( register, false ) | Bit( register, true );

	private static Kind GetKind( in TypeTree.Node node, bool isTarget, bool isSingle )
	{
		Type definition = node.Definition;
		if ( HeldLoop.IsInteger( definition ) || _fusedNodes.Contains( definition ) )
			return Kind.Integer;
		if ( isTarget ? _fromVectorNodes.Contains( definition ) : _toVectorNodes.Contains( definition ) )
			return Kind.Integer;
		if ( isSingle && definition != typeof( CopyVector<,> ) )
			return Kind.Float;
		return _vectorNodes.Contains( definition ) || _toVectorNodes.Contains( definition ) || _fromVectorNodes.Contains( definition ) ? Kind.Vector : Kind.Unknown;
	}

	private static bool IsSingle( in TypeTree.Node node, in Inst inst, bool isInherited )
	{
		if ( node.Definition == typeof( FloatsTest<,,,> ) || node.Definition == typeof( FloatsTestIf<,,,,,> ) )
			return node.Arguments[0] == typeof( LaneS );
		return HeldLoop.IsSingle( node, inst, isInherited );
	}

	private static Type Visit( Type type, in Inst inst, bool isCertain, bool isSingle, ref Scan scan )
	{
		if ( !TypeTree.TryGet( type, out TypeTree.Node node ) )
			return type;

		Type definition = node.Definition;
		Type[] arguments = new Type[node.Arguments.Length];
		isSingle = scan.IsHot && IsSingle( node, inst, isSingle );
		bool isPair = !scan.IsHot && (definition == typeof( LoadPair<,,,,> ) || definition == typeof( StorePair<,,,> ));
		bool isWhole = isCertain && !_uncertainNodes.Contains( definition );
		bool isMerging = _mergingNodes.Contains( definition );
		bool isChanged = false;
		for ( int i = 0; i < arguments.Length; i++ )
		{
			Type argument = node.Arguments[i];
			if ( _marks.TryGetValue( argument, out Mark mark ) )
				arguments[i] = Place( argument, mark, isPair ? Kind.Unknown : GetKind( node, mark.IsTarget, isSingle ), isWhole, isMerging, ref scan );
			else
				arguments[i] = Visit( argument, inst, isWhole, isSingle, ref scan );
			isChanged |= arguments[i] != argument;
		}

		if ( scan.IsMeasuring )
			return type;
		if ( scan.IsHot && definition != typeof( CopyVector<,> ) && HeldLoop.TryGetForm( definition, isSingle, arguments, out Type form ) )
			return form;
		if ( isPair && inst.D != ArmThread.ZR && inst.A != ArmThread.ZR && node.Arguments[1] != typeof( Sxtw ) )
			return ShortForms.MakePlaces( definition, arguments );
		return isChanged || ShortForms.Exists( definition ) ? ShortForms.Make( definition, arguments ) : type;
	}

	private static Type Place( Type type, Mark mark, Kind kind, bool isCertain, bool isMerging, ref Scan scan )
	{
		(int register, bool isTarget) = mark;
		bool isKept = kind != Kind.Unknown && register < FloatStart;
		ulong bit = kind == Kind.Unknown ? Both( register ) : Bit( register, kind != Kind.Integer );
		bool isKnown = (scan.Known & bit) != 0;
		if ( scan.IsMeasuring )
		{
			if ( !isKept )
				scan.Access.Touched |= bit;
			if ( !isKept && isTarget )
				scan.Access.Lost |= bit;
			if ( isKept && isTarget )
				scan.Access.Set |= bit;
			if ( isKept && (!isTarget || isMerging) )
				scan.Access.Read |= bit;
			return type;
		}

		if ( !isKept || !isKnown && !isTarget && !isCertain )
			return MakePlace( register );

		Type slot = (kind == Kind.Integer ? _integerSlots : _floatSlots)[register];
		if ( (scan.Needed & bit) == 0 && !(isKnown && (!isTarget || isMerging)) )
			return TypeTree.Make( slot, typeof( Written ) );
		if ( isTarget )
			scan.Access.Set |= bit;
		else
			scan.Access.Read |= bit;

		bool isUnsaved = isTarget && (scan.Unsaved & bit) != 0 && (isKnown || !isMerging);
		Type state = isUnsaved ? typeof( Held ) : isKnown ? typeof( Known ) : isTarget ? typeof( Written ) : typeof( Fetched );
		return TypeTree.Make( slot, state );
	}
}
