using Sandbox.UI;

namespace Emulotl;

public sealed class LevelSlider : Panel
{
	private const float GripRadius = 16f;
	private const float TrackHeight = 8f;

	private static readonly Color TrackColor = new( 0.773f, 0.788f, 0.816f );
	private static readonly Color FillColor = new( 0f, 0.412f, 0.8f );
	private static readonly Color EdgeColor = new( 0.137f, 0.153f, 0.18f, 0.28f );

	[Parameter] public int Level { get; set; }
	[Parameter] public int LevelCount { get; set; }
	[Parameter] public Action<int> Changed { get; set; }

	protected override void OnMouseDown( MousePanelEvent e )
	{
		base.OnMouseDown( e );
		Slide( e.LocalPosition.x );
	}

	protected override void OnMouseMove( MousePanelEvent e )
	{
		base.OnMouseMove( e );
		if ( HasActive )
			Slide( e.LocalPosition.x );
	}

	private void Slide( float x )
	{
		float inset = GripRadius * ScaleToScreen;
		int level = (int)MathF.Round( (x - inset) / (Box.Rect.Width - inset * 2f) * LevelCount );
		level = level.Clamp( 0, LevelCount );
		if ( level != Level )
			Changed?.Invoke( level );
	}

	public override void OnDraw( Painter painter )
	{
		Rect bounds = painter.Bounds;
		float radius = GripRadius * ScaleToScreen;
		float height = TrackHeight * ScaleToScreen;
		Rect track = new( bounds.Left + radius, bounds.Center.y - height * 0.5f, bounds.Width - radius * 2f, height );
		Rect fill = track;
		fill.Width *= Level / (float)LevelCount;

		using var scope = painter.Scope();
		painter.Stroke = Stroke.None;
		painter.Fill = TrackColor;
		painter.Rect( track, height * 0.5f );
		if ( Level > 0 )
		{
			painter.Fill = FillColor;
			painter.Rect( fill, height * 0.5f );
		}

		painter.Fill = Color.White;
		painter.Stroke = Stroke.Solid( EdgeColor, MathF.Max( 1f, 2f * ScaleToScreen ) ).WithAlignment( Stroke.StrokeAlignment.Inside );
		painter.Circle( new Vector2( fill.Right, bounds.Center.y ), radius );
	}
}
