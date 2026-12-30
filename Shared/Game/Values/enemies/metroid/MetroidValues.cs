namespace Rebirth.Values.Game;

/// <summary>What the data file of a metroid gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MetroidValues : EnemyValues
{
    /// <summary>How far above Samus's middle it aims and clamps on, in pixels.</summary>
    public int AimAbove { get; set; } = 8;

    /// <summary>How near that spot it must be, in pixels across and down, to clamp on.</summary>
    public int LatchDistance { get; set; } = 8;

    /// <summary>The fastest it flies, in pixels an update.</summary>
    public int FastestChase { get; set; } = 3;

    /// <summary>Thrown back by a shot, its speed is one part in so many of how far it is from where the shot stands.</summary>
    public int ShotRecoilShare { get; set; } = 8;

    /// <summary>Thrown off by Samus's body when it is a weapon, its speed is one part in so many of how far it is from its aim.</summary>
    public int BodyThrowShare { get; set; } = 4;

    /// <summary>Closing on her head, the whole pixels an update of speed it has for each pixel it is from its aim, before its fastest holds it.</summary>
    public int ClosingSpeedAPixel { get; set; } = 32;

    /// <summary>How many updates it stays frozen.</summary>
    public int FrozenUpdates { get; set; } = 400;

    /// <summary>
    /// The energy it drains each update it touches Samus, in hundredths of a point, before her suit lessens it.
    /// </summary>
    public int DrainHundredths { get; set; } = 75;

    /// <summary>How many updates pass between the sounds of it feeding.</summary>
    public int FeedingSoundEvery { get; set; } = 8;

    /// <summary>The least energy Samus must have for its feeding to be heard.</summary>
    public int FeedingSoundLeastEnergy { get; set; } = 30;

    /// <summary>The sound of it feeding, by name.</summary>
    public string FeedingSound { get; set; } = "";

    /// <summary>The sound of a shot knocking it back, by name.</summary>
    public string RecoilSound { get; set; } = "";

    /// <summary>
    /// How many things it drops when it is destroyed, scattered about where it was, beside its death's own drop.
    /// </summary>
    public int DropCount { get; set; } = 5;

    /// <summary>How many updates an ice shot that lands on it, unfrozen, makes it flash.</summary>
    public int IceFlashUpdates { get; set; } = 4;

    /// <summary>
    /// How many updates it flashes for on each turn it is frozen while its count of escape moves runs on.
    /// </summary>
    public int EscapeFlashUpdates { get; set; } = 2;
    /// <summary>Its eight cries, by name.</summary>
    public List<string> Cries { get; set; } = [];

    /// <summary>The moves it makes as a bomb shakes it loose, one an update, in pixels: a small square back to where it was.</summary>
    public List<Point> EscapeMoves { get; set; } = [];

    /// <summary>How much of its shell is drawn: half, as the cartridge's every other update shows it.</summary>
    public float SeenThrough { get; set; } = 0.5f;
}
