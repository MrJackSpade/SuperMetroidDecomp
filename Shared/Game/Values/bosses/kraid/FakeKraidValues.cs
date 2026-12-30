namespace Rebirth.Values.Game;

/// <summary>What the data file of a fake kraid gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class FakeKraidValues : EnemyValues
{
    /// <summary>How far each step carries it, in pixels.</summary>
    public int StepPixels { get; set; } = 4;

    /// <summary>How many things it scatters when killed.</summary>
    public int DeathDrops { get; set; } = 4;

    /// <summary>Its cry, by name.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>The sound of a spike flying, by name.</summary>
    public string SpikeSound { get; set; } = "";

    /// <summary>How far below its place each row of spikes flies from: top, middle, bottom.</summary>
    public int[] SpikeHeights { get; set; } = [];

    /// <summary>How long after it starts each row first fires.</summary>
    public int[] SpikeStartDelays { get; set; } = [];

    /// <summary>The least it waits at first, in steps, before it turns about and before it spits, which each row's first wait is added to; chance adds to it.</summary>
    public int LeastFirstWait { get; set; } = 2;

    /// <summary>The fewest times a row of spikes is looked at between its firings; chance adds to it.</summary>
    public int LeastSpikeWait { get; set; } = 17;

    /// <summary>The fewest steps it takes before it turns about of itself; chance adds to it.</summary>
    public int LeastStepsBeforeTurn { get; set; } = 7;

    /// <summary>The fewest steps it takes before it next stops to spit; chance adds to it.</summary>
    public int LeastStepsBeforeSpit { get; set; } = 3;

    /// <summary>Where its gobs of spit leave it from its place, in pixels, facing right; mirrored across facing left.</summary>
    public Point SpitFrom { get; set; } = new();

    /// <summary>How fast each gob of spit sets off across, in pixels an update.</summary>
    public int[] SpitSpeeds { get; set; } = [];

    /// <summary>The speed down its gobs of spit start with, in pixels an update; up, where less than nothing.</summary>
    public int SpitRise { get; set; } = -5;

    /// <summary>The box about its place what it drops is scattered in.</summary>
    public ScatterData DropScatter { get; set; } = new();
}
