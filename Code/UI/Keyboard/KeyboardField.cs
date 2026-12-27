using Sandbox.UI;

namespace Emulotl;

public sealed class KeyboardField : TextEntry
{
	private const char Dot = '\u25CF';

	private string _hidden = "";

	public TextPrompt Prompt { get; set; }
	public string Entry => IsHidden ? _hidden : Text;

	[Parameter] public Action Edited { get; set; }
	[Parameter] public Action Submitted { get; set; }
	[Parameter] public Action Escaped { get; set; }

	private bool IsHidden => Prompt is { IsHidden: true };

	public override bool AcceptsImeInput => !IsHidden;

	public override bool CanEnterCharacter( char letter ) => letter != Dot && Prompt?.Allows( letter ) == true;

	public override void OnButtonTyped( ButtonEvent e )
	{
		if ( e.Button is "enter" or "pad_enter" && (e.HasCtrl || Prompt is not { AllowsLineBreaks: true }) )
		{
			e.StopPropagation = true;
			Submitted?.Invoke();
			return;
		}

		int caret = CaretPosition;
		base.OnButtonTyped( e );
		if ( caret != CaretPosition )
			Edited?.Invoke();
	}

	protected override void OnEscape( PanelEvent e )
	{
		e.StopPropagation();
		Escaped?.Invoke();
	}

	public override void OnValueChanged()
	{
		if ( IsHidden )
			HideText();
		base.OnValueChanged();
		Edited?.Invoke();
	}

	public void Load( TextEdit edit )
	{
		_hidden = "";
		Text = edit.Text;
		CaretPosition = edit.Caret;
		if ( IsHidden )
			HideText();
	}

	private void HideText()
	{
		string typed = Text.Replace( Dot.ToString(), "" );
		int start = typed.Length > 0 ? Text.IndexOf( typed, StringComparison.Ordinal ) : CaretPosition;
		int after = Text.Length - start - typed.Length;
		_hidden = _hidden[..start] + typed + _hidden[^after..];
		Text = new string( Dot, _hidden.Length );
		CaretPosition = start + typed.Length;
		ClearUndoHistory();
	}

	public bool Erase()
	{
		if ( Label.HasSelection() )
		{
			Label.ReplaceSelection( string.Empty );
		}
		else if ( CaretPosition > 0 )
		{
			Label.MoveCaretPos( -1 );
			Label.RemoveText( CaretPosition, 1 );
		}
		else
		{
			return false;
		}

		OnValueChanged();
		return true;
	}

	public bool MoveCaret( int step )
	{
		int caret = CaretPosition;
		Label.MoveCaretPos( step );
		if ( caret == CaretPosition )
			return false;

		Edited?.Invoke();
		return true;
	}
}
