namespace Emulotl;

public static class ButtonMapping
{
	private static bool _isRequested;

	public static void Open() => _isRequested = true;

	public static void OpenOnRelease()
	{
		if ( !_isRequested || Input.Down( "UI_Accept" ) )
			return;

		_isRequested = false;
		Game.Overlay.ShowBinds();
	}
}
