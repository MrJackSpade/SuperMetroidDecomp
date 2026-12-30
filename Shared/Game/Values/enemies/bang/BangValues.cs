namespace Rebirth.Values.Game;

/// <summary>What the data file of a bang gives it.</summary>
[Engine.Json.JsonSerializable]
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

    /// <summary>The last of its stages, counted from 0: growing at its largest size, after which it bursts.</summary>
    public int LastStage { get; set; } = 9;

    /// <summary>The first stage it has electricity about it as it grows.</summary>
    public int FirstElectricStage { get; set; } = 7;

    /// <summary>How near Samus must be along one axis, in pixels, for its shot to fly straight along the other.</summary>
    public int StraightWithin { get; set; } = 32;
}
