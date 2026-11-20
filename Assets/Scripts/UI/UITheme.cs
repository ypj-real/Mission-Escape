using UnityEngine;

// Single source of truth for the UI colour palette (see Docs/UI_StyleGuide.md).
// Cyan accent + orange hazard are complementary colours; green/red give status feedback.
public static class UITheme
{
    public static readonly Color Background    = Hex("0B1220");
    public static readonly Color Panel         = Hex("111B2E");
    public static readonly Color PanelLight    = Hex("1E2D4A");
    public static readonly Color Accent        = Hex("22D3EE");
    public static readonly Color ButtonNormal  = Hex("164E63");
    public static readonly Color ButtonHover   = Hex("0891B2");
    public static readonly Color ButtonPressed = Hex("0E7490");
    public static readonly Color Text          = Hex("F1F5F9");
    public static readonly Color TextDim       = Hex("94A3B8");
    public static readonly Color Success       = Hex("34D399");
    public static readonly Color Warning       = Hex("FB923C");
    public static readonly Color Danger        = Hex("F87171");
    public static readonly Color Dim           = new Color(0f, 0f, 0f, 0.7f);

    static Color Hex(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }
}
