using System.Threading;

namespace Emulotl;

public sealed partial class EmulatorComponent
{
	private const float StickDeadzone = 0.3f;
	private const float StartTapSeconds = 0.1f;
	private const float RumbleThreshold = 1f / 128f;
	private const int RumbleMilliseconds = 67;
	private const float CursorMouseWakeThreshold = 5f;
	private const float CursorStickDeadzone = 0.05f;

	private int _inputKeys;
	private int _touchState;
	private long _sticks;
	private bool _isRumbling;
	private int _inputCooldown;
	private RealTimeUntil _startTapEnds;
	private readonly MotionSource _motionSource = new();
	private bool _cursorGamepadMode;

	public bool HasTouchscreen => Profile?.HasTouchscreen == true;

	public void ApplyGameplayCursor()
	{
		if ( !HasTouchscreen || _spectating )
		{
			Mouse.Visibility = MouseVisibility.Hidden;
			return;
		}

		_cursorGamepadMode = false;
		Mouse.Visibility = MouseVisibility.Visible;
	}

	private void UpdateGameplayCursor( InputButton[] buttons, float stickX, float stickY )
	{
		if ( !HasTouchscreen )
			return;

		float rsx = Input.GetAnalog( InputAnalog.RightStickX );
		float rsy = Input.GetAnalog( InputAnalog.RightStickY );
		bool stickActive =
			Math.Abs( stickX ) > CursorStickDeadzone || Math.Abs( stickY ) > CursorStickDeadzone ||
			Math.Abs( rsx ) > CursorStickDeadzone || Math.Abs( rsy ) > CursorStickDeadzone;
		bool gamepadActive = stickActive || AnyButtonHeld( buttons, stickX, stickY );
		bool mouseMoved = !stickActive && Mouse.Delta.Length > CursorMouseWakeThreshold;

		if ( _cursorGamepadMode )
		{
			if ( mouseMoved )
				_cursorGamepadMode = false;
		}
		else if ( gamepadActive )
		{
			_cursorGamepadMode = true;
		}

		Mouse.Visibility = _cursorGamepadMode ? MouseVisibility.Hidden : MouseVisibility.Visible;
	}

	private void UpdateRumble( Vector2 level )
	{
		if ( !GamePreferences.Vibration )
			level = default;

		bool wasRumbling = _isRumbling;
		_isRumbling = !_paused && Math.Max( level.x, level.y ) > RumbleThreshold;
		if ( _isRumbling )
			Input.TriggerHaptics( level.x, level.y, duration: RumbleMilliseconds );
		else if ( wasRumbling )
			Input.StopAllHaptics();
	}

	private ushort ReadInputKeysActive()
	{
		return (ushort)(Interlocked.CompareExchange( ref _inputKeys, 0, 0 ) | Interlocked.CompareExchange( ref _scriptKeys, 0, 0 ));
	}

	private long ReadSticks()
	{
		return Interlocked.Read( ref _sticks );
	}

	private int ReadTouchState()
	{
		return Interlocked.CompareExchange( ref _touchState, 0, 0 );
	}

	public void SetUiTouch( bool down, float fx, float fy )
	{
		if ( !down || !HasTouchscreen )
		{
			Interlocked.Exchange( ref _touchState, TouchState.Released );
			return;
		}

		ScreenSpec screen = Profile.Screens[^1];
		int x = Math.Clamp( (int)(fx * screen.Width), 0, screen.Width - 1 );
		int y = Math.Clamp( (int)(fy * screen.Height), 0, screen.Height - 1 );
		Interlocked.Exchange( ref _touchState, TouchState.Pack( x, y ) );
	}

	private void PollInput()
	{
		if ( _paused )
			return;

		if ( Prompt is { IsCovering: true } )
		{
			ReleaseInput();
			_inputCooldown = 2;
			return;
		}

		InputButton[] buttons = Profile?.Buttons;
		if ( buttons == null )
			return;

		float stickX = Input.GetAnalog( InputAnalog.LeftStickX );
		float stickY = Input.GetAnalog( InputAnalog.LeftStickY );

		UpdateGameplayCursor( buttons, stickX, stickY );

		if ( _inputCooldown > 0 )
		{
			if ( AnyButtonHeld( buttons, stickX, stickY ) )
				return;

			_inputCooldown = 0;
		}

		ulong mask = 0;
		for ( int i = 0; i < buttons.Length; i++ )
		{
			if ( IsButtonPressed( buttons[i], stickX, stickY ) || !_startTapEnds && IsStart( buttons[i] ) )
				mask |= 1UL << i;
		}

		Interlocked.Exchange( ref _inputKeys, (int)mask );
		if ( Profile.Sticks is [var left, var right] )
			Interlocked.Exchange( ref _sticks, StickState.Pack( ReadStick( left ), ReadStick( right ) ) );
	}

	public void TapStart() => _startTapEnds = StartTapSeconds;

	private static bool IsStart( in InputButton button ) => Input.GetButtonOrigin( button.ActionName ) == nameof( GamepadCode.SwitchRightMenu );

	private static StickState ReadStick( in InputStick stick )
	{
		var tilt = new Vector2( Input.GetAnalog( stick.Horizontal ), -Input.GetAnalog( stick.Vertical ) );
		tilt.x += ReadKey( stick.Right ) - ReadKey( stick.Left );
		tilt.y += ReadKey( stick.Up ) - ReadKey( stick.Down );
		tilt = tilt.ClampLength( 1f );
		return new StickState( tilt.x, tilt.y );
	}

	private static float ReadKey( string action ) => Input.Down( action ) ? 1f : 0f;

	private static bool IsButtonPressed( in InputButton button, float stickX, float stickY )
	{
		if ( Input.Down( button.ActionName ) )
			return true;

		return button.Dpad switch
		{
			DpadDirection.Up => stickY < -StickDeadzone,
			DpadDirection.Down => stickY > StickDeadzone,
			DpadDirection.Left => stickX < -StickDeadzone,
			DpadDirection.Right => stickX > StickDeadzone,
			_ => false,
		};
	}

	private static bool AnyButtonHeld( InputButton[] buttons, float stickX, float stickY )
	{
		for ( int i = 0; i < buttons.Length; i++ )
		{
			if ( IsButtonPressed( buttons[i], stickX, stickY ) )
				return true;
		}

		return false;
	}

	private void ReleaseInput()
	{
		Interlocked.Exchange( ref _inputKeys, 0 );
		Interlocked.Exchange( ref _sticks, 0 );
	}
}
