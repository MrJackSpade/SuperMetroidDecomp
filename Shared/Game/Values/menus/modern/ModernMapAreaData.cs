namespace Rebirth.Values.Game;

/// <summary>An area on the modern menus' map.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernMapAreaData
{
    /// <summary>The area's name in the game's files.</summary>
    public string Area { get; set; } = "";

    /// <summary>The colours, by their name, of a saved game's mark that is in it.</summary>
    public string Paint { get; set; } = "";

    /// <summary>How light it is while another is lit, those deeper down the darker.</summary>
    public double Light { get; set; }

    /// <summary>Its cells.</summary>
    public List<ModernMapCellData> Cells { get; set; } = [];
}
