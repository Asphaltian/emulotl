using Sandbox.UI;

namespace Emulotl;

public sealed class ToggleSwitch : Panel
{
	private const float SlideSeconds = 0.12f;
	private const float KnobMargin = 0.1f;

	private static readonly Color OffColor = new( 0.49f, 0.514f, 0.549f );
	private static readonly Color OnColor = new( 0f, 0.412f, 0.8f );

	[Parameter] public bool On { get; set; }

	private float? _position;

	public override void Tick()
	{
		base.Tick();

		float target = On ? 1f : 0f;
		_position = (_position ?? target).Approach( target, RealTime.Delta / SlideSeconds );
	}

	public override void OnDraw( Painter painter )
	{
		Rect bounds = painter.Bounds;
		float radius = bounds.Height * 0.5f;
		float position = _position ?? 0f;

		using var scope = painter.Scope();
		painter.Stroke = Stroke.None;
		painter.Fill = Color.Lerp( OffColor, OnColor, position );
		painter.Rect( bounds, radius );
		painter.Fill = Color.White;
		painter.Circle( new Vector2( MathX.Lerp( bounds.Left + radius, bounds.Right - radius, position ), bounds.Center.y ), radius - bounds.Height * KnobMargin );
	}
}
