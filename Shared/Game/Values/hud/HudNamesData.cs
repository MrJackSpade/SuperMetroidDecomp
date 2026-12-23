namespace Rebirth.Values.Game;

/// <summary>The names the FLOATING style shows of areas, stations and bosses as Samus comes to them: their words, lettering and sounds, and where they stand.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudNamesData
{
    /// <summary>The lettering of a name, by its data file.</summary>
    public string Lettering { get; set; } = "";

    /// <summary>The letters of its lettering a name is scrambled in as it comes.</summary>
    public string Scrambled { get; set; } = "";

    /// <summary>The lettering of the line under a station's name, by its data file.</summary>
    public string UnderLettering { get; set; } = "";

    /// <summary>The letters of its lettering that line is scrambled in as it comes.</summary>
    public string UnderScrambled { get; set; } = "";

    /// <summary>The colour of the line under a station's name.</summary>
    public string UnderColour { get; set; } = "";

    /// <summary>The colour of the rule each side of a name.</summary>
    public string RuleColour { get; set; } = "";

    /// <summary>The sound heard as an area's or a station's name reads whole.</summary>
    public string Sound { get; set; } = "";

    /// <summary>How many times as loud as it is that sound is heard.</summary>
    public float SoundGain { get; set; }

    /// <summary>The sound heard as a boss's name reads whole.</summary>
    public string BossSound { get; set; } = "";

    /// <summary>How many times as loud as it is that sound is heard.</summary>
    public float BossSoundGain { get; set; }

    /// <summary>The name of each area that is named, by the words it goes by.</summary>
    public Dictionary<string, string> Areas { get; set; } = [];

    /// <summary>The name of each boss that is named, by the words it goes by: a boss is known by the name its definition's file has.</summary>
    public Dictionary<string, string> Bosses { get; set; } = [];

    /// <summary>Where a name stands.</summary>
    public HudNamesLayoutData Layout { get; set; } = new();
}

/// <summary>Where the names of the FLOATING style stand, in pixels.</summary>
[Rebirth.Json.JsonSerializable]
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
