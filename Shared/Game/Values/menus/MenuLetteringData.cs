namespace Rebirth.Values.Game;

/// <summary>One lettering of the game's own menus: a font's file, the size it is drawn at, and its shadow.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MenuLetteringData
{
    /// <summary>The font's file, a path within the assets tree.</summary>
    public string Font { get; set; } = "";

    /// <summary>The size it is drawn at, at which a pixel of its letters is a pixel of the game's.</summary>
    public int Size { get; set; }

    /// <summary>The colour of its shadow, written as a picture's colour is, "#" and six figures.</summary>
    public string Shadow { get; set; } = "";

    /// <summary>How far right of the letters their shadow lies, in pixels.</summary>
    public int ShadowAcross { get; set; }

    /// <summary>How far below them it lies.</summary>
    public int ShadowDown { get; set; }
}
