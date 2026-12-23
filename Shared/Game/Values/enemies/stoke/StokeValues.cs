namespace Rebirth.Values.Game;

/// <summary>What the data file of a stoke gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class StokeValues : EnemyValues
{
    /// <summary>Out of 256, how many of the numbers that can be drawn on an update of walking set off an attack.</summary>
    public int AttackChances { get; set; } = 2;

    /// <summary>How far below where it stands it looks for the floor as it walks, in pixels: with no solid block there it turns round.</summary>
    public int FloorReach { get; set; } = 2;

    /// <summary>How far below its middle its fireball starts, in pixels.</summary>
    public int MouthDrop { get; set; } = 2;
}
