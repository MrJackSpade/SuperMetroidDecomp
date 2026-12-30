namespace Rebirth.Values.Game;

/// <summary>How the map of where a saved game was saved is shown as a page in the style of the HUD, with a mod's style that draws pages.</summary>
[Engine.Json.JsonSerializable]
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

    /// <summary>How bright the ground is on the planet, 1 being all of it.</summary>
    public float GroundFar { get; set; }

    /// <summary>How bright the ground is once the view has closed in on the area.</summary>
    public float GroundNear { get; set; }

    /// <summary>How bright the other areas' maps are on the planet, 1 being all of it.</summary>
    public float OthersFar { get; set; }

    /// <summary>How bright the other areas' maps are once the view has closed in on the area.</summary>
    public float OthersNear { get; set; }

    /// <summary>How far past each line of a page a look's light may reach, in pixels, which the words about the map are laid clear of it by.</summary>
    public int LightMargin { get; set; }

    /// <summary>How many updates before the page began a line of it is said to have come on that is there from its first, with nothing of its coming on seen.</summary>
    public int LongLit { get; set; }

    /// <summary>What is heard as the parts of it come and go.</summary>
    public HudSaveMapSoundsData Sounds { get; set; } = new();

    /// <summary>When it moves.</summary>
    public HudSaveMapMotionData Motion { get; set; } = new();

    /// <summary>Where each area's map lies on the planet, by the area's name.</summary>
    public Dictionary<string, HudSaveMapAreaData> Areas { get; set; } = [];
}
