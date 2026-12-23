namespace Rebirth.Values.Game;

/// <summary>How a gate's switch of one colour answers what strikes it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GateSwitchColourData
{
    /// <summary>The kinds of hit that set it off, each with the amount it takes off, which is all a switch has at one. A kind not listed is turned away.</summary>
    public Dictionary<string, int> DamagedBy { get; set; } = [];

    /// <summary>The same for one on its gate's right, where that is set off by other kinds; not given where both sides are alike.</summary>
    public Dictionary<string, int>? DamagedByOnRight { get; set; }

    /// <summary>The sound of a hit it turns away, by name; empty for none.</summary>
    public string RefusedSound { get; set; } = "";
}
