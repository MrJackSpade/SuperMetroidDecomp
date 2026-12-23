namespace Rebirth.Values.Game;

/// <summary>What the HUD styles other than CLASSIC show the HUD by: FLOATING over the room, and the mods' as their looks have it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStylesData
{
    /// <summary>Each picture of the strip's, with the copy of it these styles draw: its ground clear and a dark edge about it, a pixel larger each way.</summary>
    public Dictionary<string, string> Pictures { get; set; } = [];

    /// <summary>Each lettering of the strip's figures and words, with that of the dark edge these styles write under it, its cells a pixel larger all round.</summary>
    public Dictionary<string, string> Darks { get; set; } = [];

    /// <summary>The glow maps of what is written in a lettering of the strip's, for a mod's style whose HUD brings its own glow, by the lettering: each figure's, from nought, or its one word's. AUTO has none of its own: its light is in the reserves' sign's.</summary>
    public Dictionary<string, List<string>> Glows { get; set; } = [];

    /// <summary>The edges of the map the strip draws, its top and its right, and where they lie.</summary>
    public PlacedPictureData MapBorder { get; set; } = new();

    /// <summary>The colour of the dark edge drawn about what has no picture of its own: a bar, a dot, the map.</summary>
    public string Edge { get; set; } = "";

    /// <summary>What an escape's countdown takes up, for a mod's style of the HUD.</summary>
    public HudCountdownData Countdown { get; set; } = new();

    /// <summary>The names the FLOATING style shows of the areas, the stations and the bosses Samus comes to.</summary>
    public HudNamesData Names { get; set; } = new();

    /// <summary>How the map of where a saved game was saved is laid out as a page in the style of the HUD, for a mod's style that draws pages.</summary>
    public HudSaveMapData SaveMap { get; set; } = new();
}
