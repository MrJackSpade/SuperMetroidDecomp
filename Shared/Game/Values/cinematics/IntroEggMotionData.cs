namespace Rebirth.Values.Game;

/// <summary>How the intro egg hatches and its larva moves: where and when, how fast, and how its shell and slime are thrown.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroEggMotionData
{
    /// <summary>How near Samus comes, across the room, before it hatches.</summary>
    public int HatchX { get; set; }

    /// <summary>The height at which the larva sheds its slime.</summary>
    public int SlimeShedY { get; set; }

    /// <summary>The height at which slime and shell land.</summary>
    public int LandingY { get; set; }

    /// <summary>How far above Samus the larva rises.</summary>
    public int RiseAboveSamus { get; set; }

    /// <summary>How far above Samus the larva keeps as it follows her.</summary>
    public int DanceAboveSamus { get; set; }

    /// <summary>How long the larva hangs at the top of its rise.</summary>
    public int HangUpdates { get; set; }

    /// <summary>For how long it cries as it follows her.</summary>
    public int CryingUpdates { get; set; }

    /// <summary>What the larva's speed changes by each update, in pixels an update.</summary>
    public double Gain { get; set; }

    /// <summary>The most its speed comes to up or down, in pixels an update.</summary>
    public double MostDown { get; set; }

    /// <summary>The most its speed comes to across, in pixels an update.</summary>
    public double MostAcross { get; set; }

    /// <summary>How fast a thrown thing rises on each of its first updates; after them it falls faster each update.</summary>
    public List<double> LowThrow { get; set; } = [];

    /// <summary>The faster updates a thing thrown high begins with, before those of the low throw.</summary>
    public List<double> HighThrowStart { get; set; } = [];

    /// <summary>The shell's pieces, in the order of their pictures.</summary>
    public List<IntroEggShellPieceData> ShellPieces { get; set; } = [];

    /// <summary>The drops of slime.</summary>
    public List<IntroEggSlimeDropData> SlimeDrops { get; set; } = [];
}
