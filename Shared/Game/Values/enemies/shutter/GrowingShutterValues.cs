namespace Rebirth.Values.Game;

/// <summary>What the data file of a growing shutter gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GrowingShutterValues : EnemyValues
{
    /// <summary>The sound of it starting to grow, by name.</summary>
    public string ActivationSound { get; set; } = "";

    /// <summary>How many sections it grows, one after another.</summary>
    public int Sections { get; set; } = 4;

    /// <summary>How long each section is, in pixels.</summary>
    public int SectionLength { get; set; } = 16;

    /// <summary>How far each section starts from the one before, in pixels.</summary>
    public int SectionSpacing { get; set; } = 8;

    /// <summary>How far back a section sits while the next is still to come, in pixels.</summary>
    public int Inset { get; set; } = 7;

    /// <summary>How far above and below its place it reaches for each section it has out, in pixels.</summary>
    public int SectionReach { get; set; } = 8;
}
