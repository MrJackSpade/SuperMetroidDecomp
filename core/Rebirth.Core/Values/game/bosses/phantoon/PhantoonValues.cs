namespace Rebirth.Values;

/// <summary>What the data file of a phantoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PhantoonValues : EnemyValues
{
    /// <summary>How many steps a fade in or out takes; it takes one every other update.</summary>
    public int FadeSteps { get; set; } = 12;

    /// <summary>The harm, in one opening of its eye, that makes it shut and go.</summary>
    public int RoundDamage { get; set; } = 300;

    /// <summary>How many things it drops when it dies.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect of a big explosion, by the data file of its timeline.</summary>
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>The effect of a small explosion.</summary>
    public string SmallExplosionEffect { get; set; } = "";

    /// <summary>The sound of a flame, by name.</summary>
    public string FlameSound { get; set; } = "";

    /// <summary>The sound of the spiral of eight flames it throws out as its eye opens, by name.</summary>
    public string SpiralSound { get; set; } = "";

    /// <summary>Its cry when shot, by name.</summary>
    public string ShotCry { get; set; } = "";

    /// <summary>Its cry as it dies.</summary>
    public string DyingCry { get; set; } = "";

    /// <summary>The sound of a wave of its rage.</summary>
    public string RageSound { get; set; } = "";

    /// <summary>The sound of a big explosion on it as it dies.</summary>
    public string BigExplosionSound { get; set; } = "";

    /// <summary>The sound of a small explosion on it as it dies.</summary>
    public string SmallExplosionSound { get; set; } = "";
}
