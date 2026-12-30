namespace Rebirth.Values.Game;

/// <summary>How the destruction of Ceres is staged: how long its parts last, the points its floors turn about, and its blasts.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CeresDestructionStagingData
{
    /// <summary>How many updates pass before the station is set up.</summary>
    public int OpeningUpdates { get; set; }

    /// <summary>How many turns of the music's queue the station's piece of music waits once at its front.</summary>
    public int MusicWait { get; set; }

    /// <summary>How many updates a fade takes.</summary>
    public int FadeUpdates { get; set; }

    /// <summary>How many steps a fade goes in.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How many updates the title of Zebes takes to fade in, and again to fade out.</summary>
    public int TitleFadeUpdates { get; set; }

    /// <summary>How long the last blast is watched.</summary>
    public int ExplosionHoldUpdates { get; set; }

    /// <summary>How long Zebes is held close.</summary>
    public int ZebesHoldUpdates { get; set; }

    /// <summary>The point of the station's floor that stays put as it turns.</summary>
    public Point CeresCentre { get; set; } = new();

    /// <summary>The point of the approach's floor that stays put as it turns.</summary>
    public Point ZebesCentre { get; set; } = new();

    /// <summary>How many points the great blast's oval is drawn with.</summary>
    public int BlastOvalPoints { get; set; }

    /// <summary>How far a blast is carried each update, as the gunship flies from it.</summary>
    public FinePoint BlastDrift { get; set; } = new();

    /// <summary>The first blasts over the station, each from the station's middle.</summary>
    public List<TimedBlastData> FirstBlasts { get; set; } = [];

    /// <summary>Where each of the blasts that follow, one after another, goes off from the station's middle.</summary>
    public List<Point> FollowingBlasts { get; set; } = [];

    /// <summary>The last, larger blasts.</summary>
    public List<TimedBlastData> LastBlasts { get; set; } = [];
}
