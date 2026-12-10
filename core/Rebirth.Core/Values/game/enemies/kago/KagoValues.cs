namespace Rebirth.Values;

/// <summary>What the data file of a kago gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KagoValues : EnemyValues
{
    /// <summary>How hard each hit shakes the room.</summary>
    public int ShakeStrength { get; set; } = 1;

    /// <summary>How many updates each hit shakes the room for.</summary>
    public int ShakeUpdates { get; set; } = 16;

    /// <summary>The way each hit shakes the room: "across", "down" or "both".</summary>
    [Rebirth.Json.JsonName("shake_way")]
    public string ShakeWayName { get; set; } = "across";

    /// <summary>
    /// What of the room each hit shakes: "tiles", "tiles_and_backdrops", "everything" or "backdrops_and_things".
    /// </summary>
    [Rebirth.Json.JsonName("shake_reach")]
    public string ShakeReachName { get; set; } = "tiles";
}
