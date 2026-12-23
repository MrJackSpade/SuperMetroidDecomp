namespace Rebirth.Values.Game;

/// <summary>The sound files of the map of where a saved game was saved shown in the style of the HUD, beside those the cartridge's map has.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudSaveMapSoundsData
{
    /// <summary>The planet coming up.</summary>
    public string Opens { get; set; } = "";

    /// <summary>Words coming up: the planet's title, the name of the area saved in, and those about the area's map.</summary>
    public string Words { get; set; } = "";

    /// <summary>The areas' maps lighting up across the planet, heard again and again as they do.</summary>
    public string Lights { get; set; } = "";

    /// <summary>The area's map closing onto the HUD's.</summary>
    public string Closes { get; set; } = "";

    /// <summary>The HUD taking its place.</summary>
    public string Lands { get; set; } = "";
}
