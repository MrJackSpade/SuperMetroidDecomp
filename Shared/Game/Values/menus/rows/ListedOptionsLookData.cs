namespace Rebirth.Values.Game;

/// <summary>Where the options menu's pages as lists stand what they draw besides their rows, in pixels of the standard screen.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ListedOptionsLookData
{
    /// <summary>Where the line under a heading stands down, between the heading and the rows.</summary>
    public int SubheadingY { get; set; }

    /// <summary>How far apart the lines of a page's words above its rows stand.</summary>
    public int NoticeStep { get; set; }

    /// <summary>How far under a row's slot its glyphs stand.</summary>
    public int GlyphsDown { get; set; }

    /// <summary>How far apart a row's glyphs stand.</summary>
    public int GlyphGap { get; set; }

    /// <summary>Where the settings of a page's rows stand across, where the page gives no place of its own.</summary>
    public int ValueX { get; set; }
}
