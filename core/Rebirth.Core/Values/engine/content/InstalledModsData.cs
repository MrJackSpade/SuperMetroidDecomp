namespace Rebirth.Values;

/// <summary>
/// The mods installed in the game's data (#4860), in the player's order, the first laid over the rest, and the places
/// the player added to find mods in.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class InstalledModsData
{
    /// <summary>Each mod installed, first first.</summary>
    public List<InstalledModData> Mods { get; set; } = [];

    /// <summary>The places the player added to find mods in, beside the game's own, in the order they were added.</summary>
    public List<string> Sources { get; set; } = [];
}

/// <summary>A mod installed: which, and whether it is switched on.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class InstalledModData
{
    /// <summary>Its id, which names its folder.</summary>
    public string Id { get; set; } = "";

    /// <summary>Whether it is switched on: laid over the assets.</summary>
    public bool On { get; set; }

}
