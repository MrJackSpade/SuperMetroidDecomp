namespace Rebirth.Values.Game;

/// <summary>The colours of a cell of the modern menus' map, each written as a picture's colour is, "#" and six figures.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernMapPaintData
{
    /// <summary>Its top.</summary>
    public string Top { get; set; } = "";

    /// <summary>Its left side.</summary>
    public string Left { get; set; } = "";

    /// <summary>Its front.</summary>
    public string Front { get; set; } = "";

    /// <summary>Its right side.</summary>
    public string Right { get; set; } = "";

    /// <summary>How many times its area's light a cell of these colours has while it is not lit.</summary>
    public double Unlit { get; set; }
}
