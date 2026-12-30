namespace Rebirth.Values.Game;

/// <summary>What the data file of a dead torizo gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DeadTorizoValues : HuskValues
{
    /// <summary>Makes them, with the rows of its own picture.</summary>
    public DeadTorizoValues() => Rows = 96;

    /// <summary>The timeline it lies in.</summary>
    [Engine.Json.JsonName("look")]
    public string LiesIn { get; set; } = "corpse";

    /// <summary>How many rows the heap of sand has.</summary>
    public int SandRows { get; set; } = 16;

    /// <summary>How many of them gather.</summary>
    public int SandLines { get; set; } = 15;

    /// <summary>How many updates each takes to gather.</summary>
    public int SandLineUpdates { get; set; } = 15;
    /// <summary>The areas of it that crumble at a touch.</summary>
    public List<DeadTorizoAreaData> TouchAreas { get; set; } = [];

    /// <summary>What the speed it sinks at grows by each update, in pixels an update.</summary>
    public Pixels SinkGain { get; set; }
}
