namespace Rebirth.Values.Game;

/// <summary>What the data file of a ripper gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class RipperValues : EnemyValues
{
    /// <summary>Whether the grapple beam can latch onto it.</summary>
    [Engine.Json.JsonName("can_be_latched")]
    public bool Latchable { get; set; }
}
