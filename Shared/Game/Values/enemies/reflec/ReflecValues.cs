namespace Rebirth.Values.Game;

/// <summary>What the data file of a reflec gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReflecValues : EnemyValues
{
    /// <summary>How many updates it cannot be hit for after a shot or a bomb has met it, turned or not.</summary>
    public int UnhittableUpdates { get; set; } = 10;

    /// <summary>The sound of a shot turned, by name.</summary>
    public string TurnSound { get; set; } = "";

    /// <summary>The steps of its glow, round and round.</summary>
    public ColourStepsData? Glow { get; set; }
}
