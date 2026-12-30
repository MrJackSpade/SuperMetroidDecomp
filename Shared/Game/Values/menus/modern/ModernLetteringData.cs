namespace Rebirth.Values.Game;

/// <summary>One lettering of the modern menus: a font's file and how heavy it is drawn.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernLetteringData
{
    /// <summary>The font's file, in the assets' fonts folder.</summary>
    public string File { get; set; } = "";

    /// <summary>How heavy it is drawn, as the font's own weights are numbered.</summary>
    public int Weight { get; set; }
}
