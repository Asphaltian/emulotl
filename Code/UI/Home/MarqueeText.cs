using Sandbox.UI;

namespace Emulotl;

public sealed class MarqueeText : Panel
{
	private const float FontSize = 34f;
	private const float Speed = 92f;
	private const float StartHold = 0.65f;
	private const float MinGap = 88f;
	private const float GapShare = 0.35f;
	private const float TextSlack = 8f;
	private static readonly Color TextColor = new( 0.12f, 0.46f, 0.68f, 1f );

	private readonly Label _first;
	private readonly Label _second;
	private readonly MarqueeFade _fade;
	private string _shownTitle;
	private float _shownScale;
	private float _textWidth;
	private RealTimeSince _started;

	[Parameter] public string Title { get; set; }

	public MarqueeText()
	{
		_first = AddLabel();
		_second = AddLabel();
		_fade = AddChild<MarqueeFade>();
	}

	public override void Tick()
	{
		base.Tick();

		float width = Box.Rect.Width / ScaleToScreen;
		if ( width <= 0f )
			return;

		if ( _shownTitle != Title || _shownScale != ScaleToScreen )
			ShowTitle();

		float span = _textWidth + MathF.Max( MinGap, width * GapShare );
		float elapsed = _started % (StartHold + span / Speed);
		float offset = MathF.Max( 0f, elapsed - StartHold ) * Speed;
		_first.Style.Left = -offset;
		_second.Style.Left = span - offset;
		_fade.Travelled = offset;
		_fade.Remaining = span - offset;
	}

	private void ShowTitle()
	{
		TextRendering.Scope scope = new( Title, TextColor, FontSize * ScaleToScreen, UiFont.Family, 400 );
		_textWidth = scope.Measure().x / ScaleToScreen + TextSlack;
		_shownTitle = Title;
		_shownScale = ScaleToScreen;
		_started = 0f;
		foreach ( Label label in (ReadOnlySpan<Label>)[_first, _second] )
		{
			label.Text = Title;
			label.Style.Width = _textWidth;
		}
	}

	private Label AddLabel()
	{
		Label label = AddChild<Label>();
		label.Selectable = false;
		label.Style.Position = PositionMode.Absolute;
		label.Style.Top = 0f;
		label.Style.Height = Length.Percent( 100 );
		label.Style.FontFamily = UiFont.Family;
		label.Style.FontSize = FontSize;
		label.Style.FontWeight = 400;
		label.Style.FontColor = TextColor;
		label.Style.AlignItems = Align.Center;
		label.Style.WhiteSpace = WhiteSpace.NoWrap;
		return label;
	}
}
