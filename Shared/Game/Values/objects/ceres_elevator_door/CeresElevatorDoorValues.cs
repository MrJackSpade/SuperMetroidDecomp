namespace Rebirth.Values.Game;

/// <summary>What the data file of a ceres elevator door gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CeresElevatorDoorValues : RoomObjectValues
{
    /// <summary>The picture of it shut.</summary>
    [Engine.Json.JsonName("blocked")]
    public string BlockedPicture { get; set; } = "";

    /// <summary>The effect of a blast, by the data file of its timeline.</summary>
    [Engine.Json.JsonName("explosion")]
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of a burst of smoke.</summary>
    [Engine.Json.JsonName("smoke")]
    public string SmokeEffect { get; set; } = "";

    /// <summary>The sound of a blast, by name.</summary>
    public string ExplosionSound { get; set; } = "";
    /// <summary>The steps of the room's glow, in order; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];
}
