namespace Emulotl;

public struct RepeatingInput
{
	private const float Delay = 0.4f;
	private const float Rate = 0.08f;
	private const float FastDelay = 1.6f;
	private const float FastRate = 0.03f;

	private bool _isHeld;
	private float _heldSince;
	private float _nextRepeat;

	public bool Poll( string action, bool isTilted = false )
	{
		if ( !isTilted && !Input.Down( action ) )
		{
			_isHeld = false;
			return false;
		}

		if ( !_isHeld )
		{
			_isHeld = true;
			_heldSince = RealTime.Now;
			_nextRepeat = RealTime.Now + Delay;
			return true;
		}

		if ( RealTime.Now < _nextRepeat )
			return false;

		_nextRepeat = RealTime.Now + (RealTime.Now - _heldSince > FastDelay ? FastRate : Rate);
		return true;
	}
}
