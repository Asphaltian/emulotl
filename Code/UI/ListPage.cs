using System.Threading.Tasks;
using Sandbox.UI;

namespace Emulotl;

public abstract class ListPage : Panel
{
	private const int RowsPerPage = 8;

	protected const float RowHeight = 88f;

	[Parameter] public string Topic { get; set; }

	public bool IsOpen { get; private set; }
	public bool HasItems => Count > 0;
	public virtual bool CanAccept => HasItems;

	protected VirtualList Rows { get; set; }
	protected int SelectedRow { get; private set; }
	protected bool IsBusy { get; private set; }

	protected abstract int Count { get; }
	protected abstract bool HasLoaded { get; }

	protected string RootClass => IsOpen ? "page-root visible" : "page-root";
	protected string Title => $"#{Topic}.title";
	protected virtual string Status => $"#{Topic}.{(IsBusy ? "loading" : HasLoaded ? "empty" : "failed")}";

	protected abstract void Activate();

	protected abstract Task LoadAsync();

	public void Open()
	{
		IsOpen = true;
		_ = RunAsync( LoadAsync );
	}

	public void Close() => IsOpen = false;

	public virtual void Update( MenuInput input )
	{
		Move( input );
		if ( input.Accept )
			Activate();
		else if ( input.Back )
			Leave();
	}

	public virtual void Leave()
	{
		Sound.Play( UiSound.Back );
		Close();
	}

	protected void Move( MenuInput input )
	{
		int step = (input.Nav.Down ? 1 : 0) - (input.Nav.Up ? 1 : 0) + input.PageStep * RowsPerPage;
		if ( Count == 0 || step == 0 )
			return;

		int next = Math.Clamp( SelectedRow + step, 0, Count - 1 );
		if ( next == SelectedRow )
			return;

		SelectedRow = next;
		ScrollFade.ShowRow( Rows, next, Count );
		Sound.Play( UiSound.Move );
	}

	protected void SelectFirst()
	{
		SelectedRow = 0;
		if ( Rows.IsValid() )
			Rows.ScrollTo( Vector2.Zero );
	}

	protected void Hover( int row )
	{
		FocusInput.SetMouse();
		SelectedRow = row;
	}

	protected void Click( int row )
	{
		Hover( row );
		Activate();
	}

	protected async Task RunAsync( Func<Task> work )
	{
		if ( IsBusy )
			return;

		IsBusy = true;
		try
		{
			await work();
			if ( SelectedRow >= Count )
				SelectedRow = 0;
		}
		catch ( Exception ex )
		{
			Log.Warning( $"[Emulotl] The {Topic} page failed: {ex.Message}" );
		}
		finally
		{
			IsBusy = false;
		}
	}

	protected override int BuildHash() => HashCode.Combine( Topic, IsOpen, IsBusy, HasLoaded, Count, SelectedRow );
}
