namespace Emulotl.Switch;

public sealed class InputService( SwitchConsole console ) : Service
{
	private ulong _holdType;
	private ulong _handheldActivation;
	private ulong _communicationMode;
	private bool _isMotionUnaltered;

	public override uint Handle( IpcCall call )
	{
		switch ( call.Command )
		{
			case 0:
				return Open( call, new InputResource( console.Input ) );
			case 1:
				console.Input.ActivateDebugPad();
				return 0;
			case 11:
				console.Input.ActivateTouch();
				return 0;
			case 21:
				console.Input.ActivateMouse();
				return 0;
			case 26:
				console.Input.ActivateDebugMouse();
				return 0;
			case 31:
				console.Input.ActivateKeyboard();
				return 0;
			case 103:
			case 109:
				console.Input.ActivatePads();
				return 0;
			case 32 or (>= 40 and <= 67) or 69 or 70 or 72 or 73 or 75 or 76 or 78 or 79 or 81 or 87 or 88 or 91 or 92:
			case 102 or 104 or 107 or (>= 122 and <= 127) or (>= 130 and <= 132) or (>= 134 and <= 136):
			case 207 or 209 or 210 or (>= 300 and <= 308) or 310 or 401 or 522 or 523 or 525 or 527 or 1002 or 1004:
				return 0;
			case 68 or 82 or 211 or 403:
				return Reply( call, true );
			case 83 or 400 or 402 or 1003:
				return Reply( call, false );
			case 71:
				call.Write( 0.03f );
				call.Write( 0.4f );
				return 0;
			case 74:
			case 77:
				call.Write( 0f );
				call.Write( 0f );
				return 0;
			case 80:
				return Reply( call, 1u );
			case 84:
				_isMotionUnaltered = call.ReadBool();
				return 0;
			case 85:
				return Reply( call, _isMotionUnaltered );
			case 100:
				console.Input.SupportedStyles = call.ReadUInt32();
				return 0;
			case 101:
				return Reply( call, console.Input.SupportedStyles );
			case 106:
				return Give( call, console.Input.StyleChanged );
			case 108:
				return Reply( call, 1ul );
			case 120:
				call.ReadUInt64();
				_holdType = call.ReadUInt64();
				return 0;
			case 121:
				return Reply( call, _holdType );
			case 128:
				call.ReadUInt64();
				_handheldActivation = call.ReadUInt64();
				return 0;
			case 129:
				return Reply( call, _handheldActivation );
			case 133:
				call.Write( false );
				call.Write( 0u );
				return 0;
			case 200:
				call.Write( 1u );
				call.Write( (call.ReadUInt32() >> 16 & 0xFF) + 1 );
				return 0;
			case 201:
				console.Input.Vibrate( call.ReadUInt32(), VibrationValue.Read( call.ReadData( VibrationValue.Size, 4 ) ) );
				return 0;
			case 202:
				VibrationValue value = console.Input.GetVibration( call.ReadUInt32() );
				call.Write( value.LowAmplitude );
				call.Write( value.LowFrequency );
				call.Write( value.HighAmplitude );
				call.Write( value.HighFrequency );
				return 0;
			case 203:
				return Open( call, new VibrationDevices() );
			case 204:
				console.Input.IsVibrationPermitted = call.ReadBool();
				return 0;
			case 205:
				return Reply( call, console.Input.IsVibrationPermitted );
			case 206:
				Vibrate( call, call.Sent( 0 ), call.View( call.Sent( 1 ) ) );
				return 0;
			case 208:
				return Reply( call, 0ul );
			case 309:
				call.Write( 1f );
				return 0;
			case 404:
				call.Write( true );
				call.Write( true );
				return 0;
			case 405:
				call.Write( (byte)3 );
				return 0;
			case 406:
				call.Write( (byte)0 );
				call.Write( (byte)0 );
				return 0;
			case 1000:
				call.ReadUInt64();
				_communicationMode = call.ReadUInt64();
				return 0;
			case 1001:
				return Reply( call, _communicationMode );
			default:
				return Unsupported( call );
		}
	}

	private void Vibrate( IpcCall call, IpcBuffer devices, ReadOnlySpan<byte> values )
	{
		int count = Math.Min( (int)devices.Size / sizeof( uint ), values.Length / VibrationValue.Size );
		for ( int i = 0; i < count; i++ )
			console.Input.Vibrate( call.Memory.Read32( devices.Address + (ulong)(i * sizeof( uint )) ), VibrationValue.Read( values[(i * VibrationValue.Size)..] ) );
	}
}

public sealed class InputResource( SwitchInput input ) : Service
{
	public override uint Handle( IpcCall call ) => call.Command switch
	{
		0 => Give( call, input.Shared ),
		_ => Unsupported( call ),
	};
}

public sealed class VibrationDevices : Service
{
	public override uint Handle( IpcCall call ) => call.Command switch
	{
		0 => 0,
		_ => Unsupported( call ),
	};
}
