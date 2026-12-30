namespace Rebirth.Values.Game;

/// <summary>One stage of Mother Brain's stagger as the Metroid drains her: how she walks, how fast her neck turns, and how long she then pauses.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainStaggerData
{
    /// <summary>How fast she steps, as the walks are named: "really_fast" through "really_slow".</summary>
    public string Speed { get; set; } = "";

    /// <summary>How fast her neck turns, in 256ths of a step of angle an update.</summary>
    public int NeckTurn { get; set; }

    /// <summary>How many updates she pauses at the end of it.</summary>
    public int Pause { get; set; }

    /// <summary>Whether she staggers forward, or back.</summary>
    public bool Forward { get; set; }

    /// <summary>Whether her beam gives out as it begins.</summary>
    public bool BeamRunsOut { get; set; }
}
