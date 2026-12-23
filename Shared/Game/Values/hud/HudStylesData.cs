namespace Rebirth.Values.Game;

/// <summary>What the HUD styles other than CLASSIC show the HUD by: FLOATING over the room, and the mods' as their looks have it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStylesData
{
    /// <summary>Each picture of the strip's, with the copy of it these styles draw: its ground clear and a dark edge about it, a pixel larger each way.</summary>
    public Dictionary<string, string> Pictures { get; set; } = [];

    /// <summary>The word over her energy, which on the strip is part of its picture, and where it lies on the strip.</summary>
    public PlacedPictureData EnergyLabel { get; set; } = new();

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
