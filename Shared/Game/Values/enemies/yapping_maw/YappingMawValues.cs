namespace Rebirth.Values.Game;

/// <summary>What the data file of a yapping maw gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class YappingMawValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How near Samus must be, in pixels, for it to hold back rather than strike.</summary>
    public int SafetyDistance { get; set; } = 32;

    /// <summary>The furthest it reaches, in pixels.</summary>
    public int LongestReach { get; set; } = 64;

    /// <summary>
    /// How many updates after letting go, or drawing back, it refuses to catch Samus; it may catch her from the second
    /// update after them.
    /// </summary>
    public int GrabCooldown { get; set; } = 48;

    /// <summary>How many updates it stays drawn back before it lets go and watches again.</summary>
    public int RetractedHold { get; set; } = 65;

    /// <summary>The steps of curl at which its neck is stretched as far as it goes.</summary>
    public int FullStretch { get; set; } = 128;

    /// <summary>How many links its neck has, the last its mouth; its scene has a visual for each.</summary>
    public int Links { get; set; }

    /// <summary>The steps of curl for each step a link bends by.</summary>
    public int CurlPerBendStep { get; set; } = 4;

    /// <summary>How far from its mouth's resting place its root sits, in pixels.</summary>
    public int RootDistance { get; set; } = 8;

    /// <summary>The sound of it biting, by name, heard only while its mouth is in view.</summary>
    public string BiteSound { get; set; } = "";

    /// <summary>The data file of the speed curve its darting follows.</summary>
    [Engine.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>Where what it holds lies from it, by the way it reaches.</summary>
    public Dictionary<string, Point> HeldOffsets { get; set; } = [];
}
