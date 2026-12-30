namespace Rebirth.Values.Game;

/// <summary>What the data file of an intro mother brain gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroMotherBrainValues : EnemyValues
{
    /// <summary>The effect of a ring, by the data file of its timeline.</summary>
    [Engine.Json.JsonName("ring")]
    public string RingEffect { get; set; } = "";

    /// <summary>The effect of a small blast.</summary>
    [Engine.Json.JsonName("small_explosion")]
    public string SmallExplosionEffect { get; set; } = "";

    /// <summary>The effect of a big blast.</summary>
    [Engine.Json.JsonName("big_explosion")]
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>How her fight goes, which the project's own file of her gives.</summary>
    public IntroMotherBrainFightData? Fight { get; set; }
}
