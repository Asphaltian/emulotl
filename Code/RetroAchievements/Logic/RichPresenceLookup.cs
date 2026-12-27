namespace Emulotl.RetroAchievements;

public sealed class RichPresenceLookup
{
	private readonly record struct Entry( uint First, uint Last, string Label );

	private readonly List<Entry> _entries = [];

	public string Default { get; set; } = "";

	public string this[uint value]
	{
		get
		{
			foreach ( Entry entry in _entries )
			{
				if ( value >= entry.First && value <= entry.Last )
					return entry.Label;
			}
			return Default;
		}
	}

	public void Add( uint first, uint last, string label )
	{
		foreach ( Entry entry in _entries )
		{
			if ( first <= entry.Last && last >= entry.First )
				throw new FormatException( $"The lookup already has a label for {first}" );
		}
		_entries.Add( new Entry( first, last, label ) );
	}
}
