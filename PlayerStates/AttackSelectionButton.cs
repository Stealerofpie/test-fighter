using Godot;

[GlobalClass]
public partial class AttackSelectionButton : Button
{
    [Export] private StyleBoxTexture _unfocusedStyle;
	[Export] private StyleBoxTexture _focusedStyle;

    public void SetFocused()
    {
        AddThemeStyleboxOverride("normal", _focusedStyle);
    }

    public void SetUnfocused()
    {
        AddThemeStyleboxOverride("normal", _unfocusedStyle);
    }
}