using System.Runtime.CompilerServices;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Emulotl.Switch;

public abstract class Operation
{
	public Type Type { get; private set; }
	public bool IsShared { get; private set; }
	public int Weight { get; private set; }

	[MethodImpl( NoInlining )]
	protected Operation() { }

	public abstract void Run( ArmThread t, ref Inst i );

	[SkipHotload]
	private static Dictionary<Type, Operation> _known = new();

	[SkipHotload]
	private static readonly Dictionary<Type, int> _weights = new()
	{
		[typeof( LoadQuadPair<,,,> )] = 30,
		[typeof( StoreQuadPair<,,,> )] = 27,
		[typeof( LoadQuad<,,> )] = 18,
		[typeof( StoreQuad<,,> )] = 15,
		[typeof( LoadPair<,,,,> )] = 14,
		[typeof( StorePair<,,,> )] = 10,
		[typeof( LoadVectorPair<,,,> )] = 18,
		[typeof( StoreVectorPair<,,,> )] = 14,
		[typeof( Load<,,,,> )] = 10,
		[typeof( LoadVector<,,> )] = 10,
		[typeof( StoreVector<,,> )] = 8,
		[typeof( StoreRelease<,,> )] = 8,
		[typeof( LoadOneLane<,,,,> )] = 19,
		[typeof( FloatMulAdd4<,,,,,,> )] = 14,
		[typeof( InsertElement<,,,,> )] = 22,
		[typeof( Duplicate<,,,> )] = 16,
		[typeof( ScalarFloat<,,,,> )] = 16,
		[typeof( FloatSelect<,,,,> )] = 13,
		[typeof( DuplicateRegister<,,,> )] = 12,
		[typeof( Permute<,,,,,> )] = 11,
		[typeof( PairwiseAdd<,,,> )] = 10,
		[typeof( Lengthen<,,,,,,> )] = 30,
		[typeof( LengthenShift<,,,,,> )] = 10,
		[typeof( Widen<,,,,,,> )] = 30,
		[typeof( NarrowHigh<,,,,,,> )] = 30,
		[typeof( NarrowShift<,,,,,,,,,> )] = 10,
		[typeof( PairLong<,,,,,> )] = 30,
		[typeof( Pairwise<,,,,,> )] = 30,
		[typeof( SetValue<,,> )] = 5,
		[typeof( MoveKeep<,,,> )] = 5,
		[typeof( CopyVector<,> )] = 4,
		[typeof( Logic<,,,,,> )] = 5,
	};

	public static Operation Get( Type type )
	{
		lock ( _known )
		{
			if ( _known.TryGetValue( type, out Operation operation ) )
				return operation;

			operation = TypeLibrary.GetType( typeof( Operation<> ) ).CreateGeneric<Operation>( [type] );
			operation.Type = type;
			operation.IsShared = ShouldShare( type );
			operation.Weight = operation.IsShared ? 1 : Weigh( type );
			_known[type] = operation;
			return operation;
		}
	}

	private static int Weigh( Type type )
	{
		if ( !TypeTree.TryGet( type, out TypeTree.Node node ) )
			return 1;

		Type definition = node.Definition;
		if ( definition == typeof( EachFloat<,,,,,> ) )
			return node.Arguments[0] == typeof( FloatAdd ) || node.Arguments[0] == typeof( FloatSub ) || node.Arguments[0] == typeof( FloatMul ) ? 11 : 24;
		if ( definition == typeof( Each<,,,,,> ) )
			return 30;
		return _weights.GetValueOrDefault( definition, 7 );
	}

	private static bool ShouldShare( Type type )
	{
		if ( type.IsAssignableTo( typeof( IShared ) ) )
			return true;

		if ( !TypeTree.TryGet( type, out TypeTree.Node node ) || node.Arguments.Length == 0 || node.Arguments[0].IsAssignableTo( typeof( IWordElement ) ) )
			return false;

		return node.Definition == typeof( Pairwise<,,,,,> )
			|| node.Definition == typeof( Each<,,,,,> ) && node.Arguments[2] != typeof( Scalar ) && (node.Arguments[1] == typeof( LaneB ) || node.Arguments[1] == typeof( LaneH ));
	}
}

public sealed class Operation<T> : Operation where T : struct, IOp
{
	[MethodImpl( AggressiveOptimization )]
	public override void Run( ArmThread t, ref Inst i )
	{
		ref Frame frame = ref t.Operands;
		frame.Imm = i.Imm;
		frame.Imm2 = i.Imm2;
		frame.D = i.D;
		frame.N = i.N;
		frame.M = i.M;
		frame.A = i.A;
		T.Run( t, t.X, t.V, ref frame );
	}
}
