using Sandbox.UI;

namespace Emulotl;

public sealed class WaitSpinner : Panel
{
	private const float SecondsPerTurn = 1f;
	private const float SweepAngle = 90f;
	private const float RingShare = 0.7f;
	private const float TrackOpacity = 0.3f;

	public override void OnDraw( Painter painter )
	{
		Rect bounds = painter.Bounds;
		Color color = ComputedStyle?.FontColor ?? Color.White;
		float radius = MathF.Min( bounds.Width, bounds.Height ) * 0.5f;

		using var scope = painter.Scope();
		painter.Stroke = Stroke.None;
		painter.Fill = color.WithAlpha( TrackOpacity );
		painter.Ring( bounds.Center, radius * RingShare, radius );
		painter.Fill = color;
		painter.Ring( bounds.Center, radius * RingShare, radius, 360f * (RealTime.Now / SecondsPerTurn % 1f), SweepAngle );
	}
}
