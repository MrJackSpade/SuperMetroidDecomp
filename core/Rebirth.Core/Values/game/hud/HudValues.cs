namespace Rebirth.Values;

/// <summary>What the data file of a hud gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudValues
{
    /// <summary>
    /// The folder, within the assets tree, of the files of the areas' maps: one a file, named for its area.
    /// </summary>
    public string AreaFolder { get; set; } = "areas";
}
