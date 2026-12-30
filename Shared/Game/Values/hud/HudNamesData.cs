namespace Rebirth.Values.Game;

/// <summary>The names the FLOATING style shows of areas, stations and bosses as Samus comes to them: their words, lettering and sounds, and where they stand.</summary>
[Engine.Json.JsonSerializable]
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

    /// <summary>How many updates a name shows for.</summary>
    public int ShownFor { get; set; }

    /// <summary>How many updates in a name's first letter begins to settle.</summary>
    public int LettersFrom { get; set; }

    /// <summary>How many updates after a letter the next begins to settle.</summary>
    public int LetterApart { get; set; }

    /// <summary>How many updates each letter is scrambled for.</summary>
    public int LetterScrambled { get; set; }

    /// <summary>Over how many updates the rules draw outward.</summary>
    public int RulesDrawnBy { get; set; }

    /// <summary>
    /// How many updates in all a boss must show itself to be named, so that one dropping in has landed; not in a row, so that one
    /// that keeps darting in and out, as Draygon swooping past, is named too.
    /// </summary>
    public int BossSeenFor { get; set; }

    /// <summary>How solid a boss must be shown to be seen.</summary>
    public double SeenSolid { get; set; }

    /// <summary>The name of each area that is named, by the words it goes by.</summary>
    public Dictionary<string, string> Areas { get; set; } = [];

    /// <summary>The name of each boss that is named, by the words it goes by: a boss is known by the name its definition's file has.</summary>
    public Dictionary<string, string> Bosses { get; set; } = [];

    /// <summary>Where a name stands.</summary>
    public HudNamesLayoutData Layout { get; set; } = new();
}
