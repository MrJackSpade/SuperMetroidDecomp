namespace Rebirth.Values;

/// <summary>
/// A mod's manifest, <c>mod.json</c> at the top of its archive (#4860): what the mod is, who made it, the game versions it
/// is made for, and where newer releases of it are found.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ModManifestData
{
    /// <summary>
    /// What the mod is known by: lower-case letters, figures, '-' and '_'. A mod installed under an id already installed
    /// takes that one's place.
    /// </summary>
    public string Id { get; set; } = "";

    /// <summary>Its name, as the MODS page shows it.</summary>
    public string Name { get; set; } = "";

    /// <summary>Its version.</summary>
    public string Version { get; set; } = "";

    /// <summary>Who made it.</summary>
    public string Author { get; set; } = "";

    /// <summary>The game versions it is made for, as its maker writes them.</summary>
    public string GameVersions { get; set; } = "";

    /// <summary>The GitHub repository whose releases carry it, <c>owner/repository</c>; none for a mod with no source to update from.</summary>
    public string? Source { get; set; }
}
