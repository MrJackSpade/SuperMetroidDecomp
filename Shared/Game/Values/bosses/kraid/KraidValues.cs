namespace Rebirth.Values.Game;

/// <summary>What the data file of a kraid gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class KraidValues : EnemyValues
{
    /// <summary>How many updates it waits under the floor.</summary>
    public int RiseWaitUpdates { get; set; } = 300;

    /// <summary>How many updates pass between its lunges.</summary>
    public int LungeDelayUpdates { get; set; } = 300;

    /// <summary>How many updates each step of its thinking lasts; chance says how many steps.</summary>
    public int ThinkingStepUpdates { get; set; } = 64;

    /// <summary>How many updates apart the rocks leave its wide-open mouth.</summary>
    public int SpitCadenceUpdates { get; set; } = 16;

    /// <summary>How many steps the room's backdrop takes to fade.</summary>
    public int BackdropFadeSteps { get; set; } = 12;

    /// <summary>How many things it drops when it has sunk.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect of a shot that does it no harm, by the data file of its timeline.</summary>
    public string DudEffect { get; set; } = "";

    /// <summary>The effect of a super missile or a power bomb that does it no harm.</summary>
    public string BigDudEffect { get; set; } = "";

    /// <summary>The effect of a shot in its mouth that does it no harm, by the data file of its timeline.</summary>
    public string MouthDudEffect { get; set; } = "";

    /// <summary>The sound of a shot that does it no harm, by name.</summary>
    public string DudSound { get; set; } = "";

    /// <summary>The sound of a rock flying, and of its rumbling as it sinks, by name.</summary>
    public string RockSound { get; set; } = "";
    /// <summary>The poses of his head's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> HeadPoses { get; set; } = [];

    /// <summary>The poses of his arm's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> ArmPoses { get; set; } = [];

    /// <summary>The poses of his foot's colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> FootPoses { get; set; } = [];

    /// <summary>The colours of his eyes.</summary>
    public KraidEyeColoursData EyeColours { get; set; } = new();

    /// <summary>His colours from each health down; at least one.</summary>
    public List<KraidShadeData> HealthShades { get; set; } = [];

    /// <summary>His colours as he is hit in the mouth.</summary>
    public KraidHurtColoursData MouthHitColours { get; set; } = new();

    /// <summary>His colours as he dies.</summary>
    public ColourChangeData DeathColours { get; set; } = [];

    /// <summary>What his death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>The fades of his backdrop.</summary>
    public KraidBackdropFadesData BackdropFades { get; set; } = new();

    /// <summary>His flash on being hurt.</summary>
    public KraidHurtFlashData HurtFlash { get; set; } = new();

    /// <summary>His spit.</summary>
    public KraidSpitData Spit { get; set; } = new();

    /// <summary>The spikes that show as he dies.</summary>
    public PatchSequenceData DeathSpikes { get; set; } = new();

    /// <summary>The rows of his body's edge; at least one.</summary>
    public List<KraidEdgeData> BodyEdge { get; set; } = [];

    /// <summary>The rocks of the ceiling that crumble as he rises.</summary>
    public List<KraidRockData> CeilingRocks { get; set; } = [];

    /// <summary>The crumblings of the floor as he sinks.</summary>
    public List<KraidSinkCrumbleData> SinkCrumbles { get; set; } = [];

    /// <summary>The walks he may take, by the place they start at.</summary>
    public List<KraidWalksData> Walks { get; set; } = [];

    /// <summary>How strongly his eyes glow on themselves, the world's dark undone.</summary>
    public float EyeGlowStrength { get; set; } = 1.2f;

    /// <summary>How strongly his eyes' light falls about them at their brightest.</summary>
    public float EyeLightStrength { get; set; } = 2.2f;

    /// <summary>How high his eyes' light stands over what it lights, in pixels.</summary>
    public float EyeLightHeight { get; set; }

    /// <summary>How far his eyes' softened shape is spread past its own size, for their light.</summary>
    public float EyeLightReach { get; set; }

    /// <summary>How many times its mouth opens for a charged shot at its body.</summary>
    public int ChargedShotMouthOpenings { get; set; } = 3;

    /// <summary>How far its arm, and its body as it pushes her out, knock Samus, in pixels: across and down.</summary>
    public Point SamusKnock { get; set; } = new();

    /// <summary>Where its arm is from its place, in pixels.</summary>
    public Point ArmPlace { get; set; } = new();

    /// <summary>Where its foot is from its place, in pixels, before its timeline moves it.</summary>
    public Point FootPlace { get; set; } = new();

    /// <summary>How many parts the health it begins with is cut into, by which it grows and its arm slows.</summary>
    public int HealthParts { get; set; } = 8;

    /// <summary>Below how many of those parts of its health the swing of its arm slows.</summary>
    public int ArmSlowsBelowParts { get; set; } = 4;

    /// <summary>Below how many of those parts of its health it rises to its full height.</summary>
    public int GrowsBelowParts { get; set; } = 7;

    /// <summary>How far a step of its foot carries it across, in pixels.</summary>
    public int StridePixels { get; set; } = 3;

    /// <summary>How far its body rises and falls with a step, in pixels.</summary>
    public int BodyLiftPixels { get; set; } = 1;

    /// <summary>How strongly the room shakes as its body comes down on a step.</summary>
    public int FootfallShakeStrength { get; set; } = 1;

    /// <summary>How many updates the room shakes as its body comes down on a step.</summary>
    public int FootfallShakeUpdates { get; set; } = 10;

    /// <summary>At or right of here, in the room's pixels, Samus is moved left as its body pushes her out.</summary>
    public int PushedOutPastX { get; set; } = 40;

    /// <summary>How far left its body moves Samus as it pushes her out, in pixels.</summary>
    public int PushOutAcross { get; set; } = 8;

    /// <summary>How far up its body moves Samus as it pushes her out, in pixels.</summary>
    public int PushOutUp { get; set; } = 8;

    /// <summary>Sunk in the floor, how high Samus can be pushed up out of its body: no higher than this, in the room's pixels.</summary>
    public int SunkEjectionLimitY { get; set; }

    /// <summary>Grown, how high Samus can be pushed up out of its body: no higher than this, in the room's pixels.</summary>
    public int GrownEjectionLimitY { get; set; } = 164;

    /// <summary>How strongly the room shakes as it rises out of the floor.</summary>
    public int RiseShakeStrength { get; set; } = 2;

    /// <summary>How many updates the room shakes as it rises out of the floor.</summary>
    public int RiseShakeUpdates { get; set; } = 496;

    /// <summary>At or right of here, in the room's pixels, Samus is held back while it rises.</summary>
    public int RiseHoldsSamusLeftOf { get; set; } = 256;

    /// <summary>How many updates rocks fly up at their slow pace as its rise begins.</summary>
    public int SlowRocksUpdates { get; set; } = 120;

    /// <summary>On every how manieth of those updates a rock flies up.</summary>
    public int SlowRockEvery { get; set; } = 16;

    /// <summary>How many updates rocks then fly up at their fast pace, before its body comes up.</summary>
    public int FastRocksUpdates { get; set; } = 96;

    /// <summary>On every how manieth of those updates a rock flies up.</summary>
    public int FastRockEvery { get; set; } = 8;

    /// <summary>How fast its body comes up out of the floor, as a number of pixels an update.</summary>
    public double RiseSpeed { get; set; } = 0.5;

    /// <summary>How far down the room the rocks that fly up out of the floor start, in pixels.</summary>
    public int RisingRockY { get; set; } = 432;

    /// <summary>The speed down those rocks start with, in pixels an update; up, where less than nothing.</summary>
    public int RisingRockRise { get; set; } = -5;

    /// <summary>How many steps it thinks for when chance gives none.</summary>
    public int ThinkingStepsForNone { get; set; } = 2;

    /// <summary>How many updates it waits, hit in the mouth with openings yet to come, before its eye glows again.</summary>
    public int MouthReopenWaitUpdates { get; set; } = 64;

    /// <summary>How many updates it stands where its lunge has carried it before it backs off.</summary>
    public int LungeHoldUpdates { get; set; } = 1;

    /// <summary>How many updates pass, an eighth of its health gone, before it rises to its full height.</summary>
    public int GrowthWaitUpdates { get; set; } = 180;

    /// <summary>How strongly the room shakes as it rises to its full height.</summary>
    public int GrowthShakeStrength { get; set; } = 2;

    /// <summary>How many updates the room shakes as it rises to its full height.</summary>
    public int GrowthShakeUpdates { get; set; } = 340;

    /// <summary>How far it rises each update as it grows, in pixels.</summary>
    public int GrowthPixels { get; set; } = 1;

    /// <summary>On every how manieth update a rock flies up out of the floor as it grows.</summary>
    public int GrowthRockEvery { get; set; } = 8;

    /// <summary>At every how manieth pixel of its height a piece of the ceiling breaks as it grows.</summary>
    public int CeilingRockEveryPixels { get; set; } = 4;

    /// <summary>The slowest a rock of the ceiling starts to fall, as a number of pixels an update; chance adds to it.</summary>
    public double CeilingRockFall { get; set; } = 0.25;

    /// <summary>How far down the room the rocks of the ceiling fall from, in pixels.</summary>
    public int CeilingRockY { get; set; } = 312;

    /// <summary>Grown, how many updates it stands where its walks begin before its first walk.</summary>
    public int WalkStartWaitUpdates { get; set; } = 180;

    /// <summary>How far across the room its first walk ends, in pixels.</summary>
    public int FirstWalkTo { get; set; } = 352;

    /// <summary>How many updates it thinks once its first walk is done.</summary>
    public int FirstWalkThinkUpdates { get; set; } = 180;

    /// <summary>The place whose walks are taken where it stands at none its walks are given from, in pixels across the room.</summary>
    public int WalksElsewhereFrom { get; set; } = 352;

    /// <summary>How many updates after it starts to sink its sinking is first heard.</summary>
    public int SinkFirstSoundUpdates { get; set; } = 43;

    /// <summary>How many updates apart its sinking is heard after that.</summary>
    public int SinkSoundUpdates { get; set; } = 30;

    /// <summary>How strongly the room shakes as it sinks.</summary>
    public int SinkShakeStrength { get; set; } = 1;

    /// <summary>How many updates the room shakes as it sinks.</summary>
    public int SinkShakeUpdates { get; set; } = 256;

    /// <summary>How far it sinks each update, in pixels.</summary>
    public int SinkPixels { get; set; } = 1;

    /// <summary>The box of the room what it drops is scattered about in.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>How many updates pass in the dark once it has sunk, before the room comes back.</summary>
    public int SunkWaitUpdates { get; set; } = 5;
}
