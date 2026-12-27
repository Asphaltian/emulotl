namespace Emulotl;

public readonly record struct MenuInput( FocusInput.NavTriggers Nav, bool Accept, bool Back, bool Options, int PageStep )
{
	public static MenuInput Read( FocusInput focus )
	{
		MenuInput input = new(
			focus.Tick(),
			Input.Pressed( "UI_Accept" ) || Input.Pressed( "UI_Start" ),
			Input.Pressed( "UI_Back" ),
			Input.Pressed( "UI_Details" ) || Input.EscapePressed && Input.UsingController,
			(Input.Pressed( "UI_R" ) ? 1 : 0) - (Input.Pressed( "UI_L" ) ? 1 : 0) );

		if ( input.Accept || input.Back || input.Options || input.PageStep != 0 )
			FocusInput.SetGamepad();
		return input;
	}
}
