namespace Rebirth.Values.Game;

/// <summary>What the data file of a sbug gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SbugValues : EnemyValues
{
    /// <summary>How many updates one dash lasts.</summary>
    public int DashUpdates { get; set; } = 33;

    /// <summary>How many updates each leg of its zigzag lasts.</summary>
    [Engine.Json.JsonName("zigzag_leg_updates")]
    public int ZigZagLegUpdates { get; set; } = 16;
}
