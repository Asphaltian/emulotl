using Sandbox.UI;
using Sandbox.Utility;

namespace Emulotl;

public sealed class BackdropLayer : Panel
{
	private const float FadeSeconds = 0.25f;
	private const float ToneSaturation = 0.6f;
	private const float ToneValue = 0.3f;
	private const float MaxStep = 1f / 30f;

	private float _progress;

	public Texture Texture { get; }
	public Color? Tone { get; }
	public bool IsOpaque => _progress >= 1f;

	public BackdropLayer( Texture texture, Color? tone, bool fade )
	{
		Texture = texture;
		Tone = tone;
		_progress = fade ? 0f : 1f;

		AddClass( texture is null ? "home-backdrop-layer" : "home-backdrop-layer art" );
		Style.SetBackgroundImage( texture );
		if ( tone is { } color )
			Style.BackgroundColor = ToBackground( color );
		Style.Opacity = _progress;
	}

	private static Color ToBackground( Color tone )
	{
		ColorHsv hsv = tone.ToHsv();
		return hsv.WithSaturation( hsv.Saturation.Clamp( 0f, ToneSaturation ) ).WithValue( ToneValue );
	}

	public void Advance()
	{
		if ( IsOpaque )
			return;

		_progress = MathF.Min( _progress + MathF.Min( RealTime.Delta, MaxStep ) / FadeSeconds, 1f );
		Style.Opacity = Easing.QuadraticOut( _progress );
	}
}
