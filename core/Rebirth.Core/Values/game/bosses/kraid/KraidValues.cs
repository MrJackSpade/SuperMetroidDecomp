namespace Rebirth.Values;

/// <summary>What the data file of a kraid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidValues : EnemyValues
{
    /// <summary>How many updates it waits under the floor.</summary>
    public int RiseWaitUpdates { get; set; } = 300;

    /// <summary>How many updates pass between its lunges.</summary>
    public int LungeDelayUpdates { get; set; } = 300;

    /// <summary>How many updates each step of its thinking lasts; chance says how many steps.</summary>
    public int ThinkingStepUpdates { get; set; } = 64;

    /// <summary>How many updates apart the rocks leave its wide-open mouth.</summary>
    public int SpitCadenceUpdates { get; set; } = 16;

    /// <summary>How many steps the room's backdrop takes to fade.</summary>
    public int BackdropFadeSteps { get; set; } = 12;

    /// <summary>How many things it drops when it has sunk.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces right.</summary>
    public int SamusInViewFacingRight { get; set; } = 64;

    /// <summary>How many pixels from the view's left edge its fight keeps Samus while she faces left.</summary>
    public int SamusInViewFacingLeft { get; set; } = 80;

    /// <summary>The effect of a shot that does it no harm, by the data file of its timeline.</summary>
    public string DudEffect { get; set; } = "";

    /// <summary>The effect of a super missile or a power bomb that does it no harm.</summary>
    public string BigDudEffect { get; set; } = "";

    /// <summary>The effect of a shot in its mouth that does it no harm, by the data file of its timeline.</summary>
    public string MouthDudEffect { get; set; } = "";

    /// <summary>The sound of a shot that does it no harm, by name.</summary>
    public string DudSound { get; set; } = "";

    /// <summary>The sound of a rock flying, and of its rumbling as it sinks, by name.</summary>
    public string RockSound { get; set; } = "";
}
