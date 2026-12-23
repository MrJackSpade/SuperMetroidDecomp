namespace Rebirth.Values.Game;

/// <summary>The cover of Samus's arm cannon.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ArmCannonData
{
    /// <summary>How many updates it is held steady.</summary>
    public int SteadyUpdates { get; set; }

    /// <summary>Where the corner of its pictures lies from its middle, which they are turned about.</summary>
    public Point Offset { get; set; } = new();

    /// <summary>The weapons that open it.</summary>
    public List<string> OpenedBy { get; set; } = [];

    /// <summary>How it is shown at each aim, each with as many pictures.</summary>
    public Dictionary<string, ArmCannonAimData> Aims { get; set; } = [];

    /// <summary>Where its middle lies at each step of each timeline, by the timeline.</summary>
    public Dictionary<string, List<ArmCannonPlaceData>> Places { get; set; } = [];
}
