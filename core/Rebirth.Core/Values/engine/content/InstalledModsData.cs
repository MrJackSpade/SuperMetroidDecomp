namespace Rebirth.Values;

/// <summary>The mods installed in the game's data (#4860), in the player's order, the first laid over the rest.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class InstalledModsData
{
    /// <summary>Each mod installed, first first.</summary>
    public List<InstalledModData> Mods { get; set; } = [];
}

/// <summary>A mod installed: which, and whether it is switched on.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class InstalledModData
{
    /// <summary>Its id, which names its folder.</summary>
    public string Id { get; set; } = "";

    /// <summary>Whether it is switched on: laid over the assets.</summary>
    public bool On { get; set; }

    /// <summary>The tag of the GitHub release it was installed from; none for one imported from a file.</summary>
    public string? Release { get; set; }
}
