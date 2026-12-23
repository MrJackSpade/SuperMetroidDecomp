namespace Rebirth.Values.Game;

/// <summary>How the map of where a saved game was saved is shown as a page in the style of the HUD, with a mod's style that draws pages.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudSaveMapData
{
    /// <summary>The colour of the planet's lines and the words.</summary>
    public string Lines { get; set; } = "";

    /// <summary>The lettering of the words about the area's map.</summary>
    public string Letters { get; set; } = "";

    /// <summary>How far the light about the words lies from the map, in pixels.</summary>
    public int Gap { get; set; }

    /// <summary>The most cells more of the area's map that show either side of it on a wide display.</summary>
    public int BesideCells { get; set; }

    /// <summary>The most rows more of the area's map that show under it, where her energy leaves room.</summary>
    public int BelowCells { get; set; }

    /// <summary>What is heard as the parts of it come and go.</summary>
    public HudSaveMapSoundsData Sounds { get; set; } = new();

    /// <summary>Where each area's map lies on the planet, by the area's name.</summary>
    public Dictionary<string, HudSaveMapAreaData> Areas { get; set; } = [];
}
