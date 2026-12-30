namespace Rebirth.Values.Game;

/// <summary>What the data file of a botwoon gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class BotwoonValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How many segments its body has behind its head; its scene has a visual for each.</summary>
    public int Segments { get; set; }

    /// <summary>How many of its head's places its trail keeps for its body to follow, the oldest written over once it is full.</summary>
    public int TrailLength { get; set; }

    /// <summary>How many of the last steps its head followed its movement it points from: from where it was that many steps ago to where it is.</summary>
    public int HeadTrailLength { get; set; }

    /// <summary>How many updates pass before it first moves.</summary>
    public int OpeningDelay { get; set; } = 256;

    /// <summary>How far down the room its floor is, in pixels: where its pieces land.</summary>
    public int FloorY { get; set; } = 200;

    /// <summary>How many updates pass between its death and its head falling.</summary>
    public int PreFallWait { get; set; } = 16;

    /// <summary>How many updates the wall takes to come down.</summary>
    public int WallUpdates { get; set; } = 192;

    /// <summary>How many things it drops as the wall comes down.</summary>
    public int WallDrops { get; set; } = 16;

    /// <summary>How far across the room the wall is, in pixels: where its explosions are.</summary>
    public int WallX { get; set; } = 232;

    /// <summary>How far along the speed curve a falling piece goes each update, in 256ths of a mark.</summary>
    public int FallStep { get; set; } = 192;

    /// <summary>How many updates a segment in the first of the room's places waits before it falls.</summary>
    public int SegmentFallWait { get; set; } = 160;

    /// <summary>How many updates fewer a segment waits for each place of the room's its own is past the first.</summary>
    public int SegmentFallWaitLessPerPlace { get; set; } = 8;

    /// <summary>Whole and out of its wall, how many of a roll of eight send it on another path, in place of a stop to spit.</summary>
    public int PathRollsOfEight { get; set; } = 3;

    /// <summary>Its second stage is below the health it began with divided by this.</summary>
    public int SecondStageBelowPart { get; set; } = 2;

    /// <summary>Its third stage is below the health it began with divided by this.</summary>
    public int ThirdStageBelowPart { get; set; } = 4;

    /// <summary>How many gobs of spit one volley fans out.</summary>
    public int SpitShots { get; set; } = 5;

    /// <summary>How many of them fly to one side of its aim.</summary>
    public int SpitShotsToOneSide { get; set; } = 2;

    /// <summary>The angle between one of them and the next, in the steps of an angle a whole turn has 256 of.</summary>
    public int SpitAngleBetween { get; set; } = 16;

    /// <summary>How many updates it stays as it is once it has spat.</summary>
    public int SpitCooldownUpdates { get; set; } = 48;

    /// <summary>How far up and left of a hole's middle its mouth begins, in pixels.</summary>
    public int HoleMouthReach { get; set; } = 4;

    /// <summary>How wide and tall a hole's mouth is, in pixels.</summary>
    public int HoleMouthSize { get; set; } = 8;

    /// <summary>The box of the room what its wall drops is scattered about in.</summary>
    public ScatterData WallDropScatter { get; set; } = new();

    /// <summary>From which update of the wall's fall explosions and smoke work down it.</summary>
    public int WallBurstsFromUpdate { get; set; } = 64;

    /// <summary>How many pixels above as far down the room as the fall's updates count they begin.</summary>
    public int WallBurstsAbove { get; set; } = 8;

    /// <summary>How many updates apart the explosions on the falling wall are.</summary>
    public int WallExplosionEvery { get; set; } = 13;

    /// <summary>How many digits of a number drawn at random are how far right of the wall an explosion is, in pixels.</summary>
    public int WallExplosionAcrossDigits { get; set; } = 5;

    /// <summary>How many digits of another are how far down from there it is.</summary>
    public int WallExplosionDownDigits { get; set; } = 5;

    /// <summary>How many updates apart the puffs of smoke on the falling wall are.</summary>
    public int WallSmokeEvery { get; set; } = 5;

    /// <summary>How many puffs come at once.</summary>
    public int WallSmokePuffs { get; set; } = 2;

    /// <summary>How far left of the wall the puffs begin, in pixels.</summary>
    public int WallSmokeLeft { get; set; } = 8;

    /// <summary>How many digits of a number drawn at random are how far right of there a puff is, in pixels.</summary>
    public int WallSmokeAcrossDigits { get; set; } = 6;

    /// <summary>How many digits of another are how far down it is.</summary>
    public int WallSmokeDownDigits { get; set; } = 5;

    /// <summary>The three stages of the fight, by how hurt it is: whole, below half, below a quarter.</summary>
    public List<BotwoonStageData> Stages { get; set; } = [];

    /// <summary>The effect of an explosion, by the data file of its timeline.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of an explosion on its wall as it falls.</summary>
    public string WallExplosionEffect { get; set; } = "";

    /// <summary>The effect of a puff of smoke.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>The sound of an explosion, by name.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The data file of the speed curve its falls follow.</summary>
    [Engine.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>Its four holes: left, bottom, top, right.</summary>
    public List<Point> Holes { get; set; } = [];

    /// <summary>The paths it takes.</summary>
    public List<BotwoonPathData> Paths { get; set; } = [];

    /// <summary>The shades it is shown in below each health.</summary>
    public List<HealthShadeData> HealthShades { get; set; } = [];

    /// <summary>The crumbling of the wall it breaks out of.</summary>
    public PatchSequenceData WallCrumble { get; set; } = new();
}
