namespace Emulotl;

public abstract class CategoryPage : ListPage
{
	protected string[] Labels { get; private set; } = [];
	protected int Category { get; private set; }
	protected bool OnCategories { get; private set; }
	protected bool HasCategories => Labels.Length > 1;
	protected string BodyClass => HasCategories ? "page-body list-body divided" : "page-body list-body";

	protected void ShowCategories( string[] labels )
	{
		Labels = labels;
		Category = 0;
		OnCategories = HasCategories;
		SelectFirst();
	}

	public override void Update( MenuInput input )
	{
		if ( !OnCategories && HasCategories && (input.Nav.Left || input.Back) )
			FocusCategories( true );
		else if ( !OnCategories )
			base.Update( input );
		else if ( input.Nav.Right || input.Accept )
			FocusCategories( false );
		else if ( input.Back )
			Leave();
		else
			SelectCategory( Category + (input.Nav.Down ? 1 : 0) - (input.Nav.Up ? 1 : 0) + input.PageStep );
	}

	private void FocusCategories( bool onCategories )
	{
		OnCategories = onCategories;
		Sound.Play( UiSound.Move );
	}

	private void SelectCategory( int category )
	{
		if ( category == Category || category < 0 || category >= Labels.Length )
			return;

		Category = category;
		SelectFirst();
		Sound.Play( UiSound.Move );
	}

	protected void ClickCategory( int category )
	{
		FocusInput.SetMouse();
		OnCategories = true;
		SelectCategory( category );
	}

	protected void HoverRow( int row )
	{
		OnCategories = false;
		Hover( row );
	}

	protected void ClickRow( int row )
	{
		HoverRow( row );
		Activate();
	}

	protected override int BuildHash() => HashCode.Combine( base.BuildHash(), Labels, Category, OnCategories );
}
