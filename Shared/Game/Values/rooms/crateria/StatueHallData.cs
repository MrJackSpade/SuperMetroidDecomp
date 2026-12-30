namespace Rebirth.Values.Game;

/// <summary>
/// The hall of the guardians' statue in front of Tourian: its statues, its base, its dust and its crumbling floor.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class StatueHallData
{
    /// <summary>Each guardian's statue, by the guardian's name in lower case.</summary>
    public Dictionary<string, StatueData> Statues { get; set; } = [];

    /// <summary>The base of the statues.</summary>
    public StatueBaseData Base { get; set; } = new();

    /// <summary>The timeline of a puff of dust.</summary>
    public string Dust { get; set; } = "";

    /// <summary>How many puffs of dust are thrown at once.</summary>
    public int DustPuffs { get; set; }

    /// <summary>How many rounds of dust are thrown.</summary>
    public int DustRounds { get; set; }

    /// <summary>How many updates pass between rounds of dust.</summary>
    public int DustUpdates { get; set; }

    /// <summary>Where the dust is thrown.</summary>
    public DustScatterData DustScatter { get; set; } = new();

    /// <summary>The floor's crumbling.</summary>
    public PatchSequenceData FloorCrumble { get; set; } = new();

    /// <summary>The sound of the quake as the statue sinks.</summary>
    public string QuakeSound { get; set; } = "";

    /// <summary>The sound of a guardian's release.</summary>
    public string ReleaseSound { get; set; } = "";

    /// <summary>How long a light at a guardian's eyes lasts before it bursts, in updates.</summary>
    public int EyeGlowUpdates { get; set; }

    /// <summary>How many sparks a light at a guardian's eyes bursts into.</summary>
    public int Sparks { get; set; }

    /// <summary>How long the statue waits once all four guardians are grey, in updates.</summary>
    public int DescentDelay { get; set; }

    /// <summary>How far the statue sinks, in pixels.</summary>
    public int DescentDistance { get; set; }

    /// <summary>How far the statue sinks each update, in pixels.</summary>
    public Pixels DescentStep { get; set; }

    /// <summary>How long a shake is kept going each time it is asked for, in updates.</summary>
    public int ShakeUpdates { get; set; }

    /// <summary>How long after it is entered the hall may settle, in updates.</summary>
    public int SettleUpdates { get; set; }
}
