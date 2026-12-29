namespace Rebirth.Values.Game;

/// <summary>Where the names of the FLOATING style stand, in pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class HudNamesLayoutData
{
    /// <summary>How long a rule is at most.</summary>
    public int RuleMost { get; set; }

    /// <summary>How long a rule is at least: one that would be shorter is not drawn.</summary>
    public int RuleLeast { get; set; }

    /// <summary>How far each rule lies from the words.</summary>
    public int RuleGap { get; set; }

    /// <summary>The clear space on each side of a name.</summary>
    public int Clear { get; set; }

    /// <summary>How far a name keeps from the energy and from the map beside it, and from an escape's countdown.</summary>
    public int Apart { get; set; }

    /// <summary>How high a line is.</summary>
    public int Line { get; set; }

    /// <summary>The gap between two lines.</summary>
    public int LineGap { get; set; }

    /// <summary>How far down a name stands at the top.</summary>
    public int Top { get; set; }

    /// <summary>How far down it stands there with WEAPON SELECT CLASSIC and nothing carried.</summary>
    public int TopInStrip { get; set; }

    /// <summary>How far down it stands where it does not fit at the top.</summary>
    public int UnderTop { get; set; }

    /// <summary>How far down it stands under the icons of what is carried.</summary>
    public int UnderItems { get; set; }
}
