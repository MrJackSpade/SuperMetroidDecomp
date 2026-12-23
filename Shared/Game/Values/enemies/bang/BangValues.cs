namespace Rebirth.Values.Game;

/// <summary>What the data file of a bang gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BangValues : EnemyValues
{
    /// <summary>How many updates it waits before each drift.</summary>
    public int WaitUpdates { get; set; } = 16;

    /// <summary>How much its gain of speed itself grows each time, as a number of pixels.</summary>
    public double AccelerationStep { get; set; } = 0.0859375;

    /// <summary>How far off its line Samus must be, in 256ths of a turn, for it to stop and aim again.</summary>
    public int OffTargetTurn { get; set; } = 48;

    /// <summary>The speed a shot knocks it away with.</summary>
    public double KickSpeed { get; set; } = 6;

    /// <summary>The loss of speed a knock starts with.</summary>
    public double KickAcceleration { get; set; } = 1;

    /// <summary>The timeline it bursts in while as many of Samus's shots are out as may be, in place of its death's own.</summary>
    public string DeathWithShotsFull { get; set; } = "";
}
