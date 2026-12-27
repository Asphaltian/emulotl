namespace Emulotl.RetroAchievements;

public sealed class MemrefPool
{
	private readonly List<Memref> _memrefs = [];
	private readonly List<ModifiedMemref> _modified = [];
	private readonly Dictionary<(uint, MemorySize), Memref> _lookup = [];

	public IReadOnlyList<Memref> Memrefs => _memrefs;

	public Memref Find( uint address, MemorySize size ) => _lookup.GetValueOrDefault( (address, size) );

	public Memref Get( uint address, MemorySize size )
	{
		if ( Find( address, size ) is { } existing )
			return existing;

		Memref memref = new() { Address = address, Size = size };
		_memrefs.Add( memref );
		_lookup.Add( (address, size), memref );
		return memref;
	}

	public ModifiedMemref Modify( MemorySize size, in Operand parent, ConditionOperator with, in Operand modifier )
	{
		foreach ( ModifiedMemref existing in _modified )
		{
			if ( existing.Matches( size, parent, with, modifier ) )
				return existing;
		}

		ModifiedMemref memref = new( size, parent, with, modifier );
		_modified.Add( memref );
		return memref;
	}

	public void CheckAddresses( IAchievementMemory memory, Action<Memref> onUnreadable )
	{
		foreach ( Memref memref in _memrefs )
		{
			if ( memory.Read( memref.Address ) == null )
				Disable( memref, onUnreadable );
		}
	}

	private static void Disable( Memref memref, Action<Memref> onUnreadable )
	{
		memref.Type = ValueType.None;
		onUnreadable( memref );
	}

	public void Update( IAchievementMemory memory, Action<Memref> onUnreadable )
	{
		foreach ( Memref memref in _memrefs )
		{
			if ( memref.Type == ValueType.None )
				continue;

			if ( Memref.TryRead( memory, memref.Address, memref.Size, out uint value ) )
				memref.Update( value );
			else
				Disable( memref, onUnreadable );
		}

		foreach ( ModifiedMemref memref in _modified )
			memref.Update( memref.Compute( memory ) );
	}

	public void RestoreModified()
	{
		foreach ( ModifiedMemref memref in _modified )
			memref.RestoreFromOperands();
	}

	public (int, int) Mark() => (_memrefs.Count, _modified.Count);

	public void ReturnTo( (int Memrefs, int Modified) mark )
	{
		for ( int i = mark.Memrefs; i < _memrefs.Count; i++ )
			_lookup.Remove( (_memrefs[i].Address, _memrefs[i].Size) );

		_memrefs.RemoveRange( mark.Memrefs, _memrefs.Count - mark.Memrefs );
		_modified.RemoveRange( mark.Modified, _modified.Count - mark.Modified );
	}
}
