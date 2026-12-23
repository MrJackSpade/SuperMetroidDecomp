namespace Rebirth.Values.Game;

/// <summary>An area on the world's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapAreaData
{
    /// <summary>The colour behind the planet while it is the area saved in.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Its part of the planet lit, for the area saved in: a picture laid at the screen's corner, clear where the planet is another area's.</summary>
    public string Lit { get; set; } = "";

    /// <summary>Its part of the planet dim, while another area is the one saved in.</summary>
    public string Dim { get; set; } = "";

    /// <summary>The glow laid brightly over the planet while it is the area saved in.</summary>
    public string Glow { get; set; } = "";

    /// <summary>Its label.</summary>
    public SaveMapLabelData Label { get; set; } = new();

    /// <summary>Where the window onto its map opens from.</summary>
    public PlaceData LabelAt { get; set; } = new();

    /// <summary>How the window onto its map opens.</summary>
    public SaveMapRevealData Reveal { get; set; } = new();
}
