namespace Emulotl;

public class ToggleItem( string name )
{
	public string Name { get; } = name;
	public string Problem { get; init; }
	public bool IsOn { get; set; }
}

public sealed record ToggleCategory( string Name, List<ToggleItem> Items )
{
	public int ActiveCount => Items.Count( item => item.IsOn );
}

public interface IToggleList
{
	IReadOnlyList<ToggleCategory> Categories { get; }

	void Apply( EmulatorComponent emulator );
}
