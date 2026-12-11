namespace Rebirth.Values;

/// <summary>
/// A mod's manifest, <c>mod.json</c> at the top of its archive or folder (#4860): what the mod is, who made it, the game
/// versions it is made for, and where newer versions of it are found.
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

    /// <summary>What it does, as the MODS page shows it among its details; none for a mod that does not say.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// The game versions it is made for, a range written as NuGet writes one: <c>1.5.0</c> that version and every later
    /// one, <c>[1.5.0, 2.0.0)</c> from the one up to but not the other, <c>[1.5.0]</c> that one alone.
    /// </summary>
    public string GameVersions { get; set; } = "";

    /// <summary>
    /// The GitHub repository whose <c>Mods</c> folder holds it, <c>owner/repository</c>, which it is updated from; none for
    /// a mod with no source to update from. The game writes it for a mod it installs from a repository.
    /// </summary>
    public string? Source { get; set; }
}
