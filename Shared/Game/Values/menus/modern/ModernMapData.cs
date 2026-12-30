namespace Rebirth.Values.Game;

/// <summary>The modern menus' map of Zebes' areas: its cells, in the pixels of the cartridge's picture of it, and their colours.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernMapData
{
    /// <summary>The part of the cartridge's picture the areas fill, in its pixels.</summary>
    public EdgesData Box { get; set; } = new();

    /// <summary>The colours a cell is painted in, by a name the cells and the areas say them by.</summary>
    public Dictionary<string, ModernMapPaintData> Paints { get; set; } = [];

    /// <summary>The colours, by their name, of a saved game's mark that is not lit.</summary>
    public string UnlitMark { get; set; } = "";

    /// <summary>The colours, by their name, of the mark of a saved game that is in no area.</summary>
    public string NowhereMark { get; set; } = "";

    /// <summary>How much of an area's lighting goes by before the last of its cells begins, 1 being all of it.</summary>
    public float Spread { get; set; }

    /// <summary>The areas, in the order their cells are drawn in where two stand as far forward.</summary>
    public List<ModernMapAreaData> Areas { get; set; } = [];
}
