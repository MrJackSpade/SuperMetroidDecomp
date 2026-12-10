namespace Rebirth.Values;

/// <summary>A font drawn from a picture of its characters side by side, each in a cell of one size.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PixelFontData
{
    /// <summary>The size of each character's cell.</summary>
    public CellSizeData Cell { get; set; } = new();

    /// <summary>The characters, in the order the picture holds them.</summary>
    public string Characters { get; set; } = "";

    /// <summary>The picture of the characters.</summary>
    public string Picture { get; set; } = "";

    /// <summary>How far apart its lines lie; the height of a cell when not given.</summary>
    public int? LineHeight { get; set; }
}
