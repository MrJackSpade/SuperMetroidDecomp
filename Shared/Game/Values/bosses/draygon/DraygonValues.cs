namespace Rebirth.Values.Game;

/// <summary>What the data file of a draygon gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DraygonValues : EnemyValues
{
    /// <summary>How far down the room the line it swims along is, in pixels.</summary>
    public int SwimLineY { get; set; } = 384;

    /// <summary>
    /// How far across the room it turns back on the right, in pixels; a goop pass leaves the room there.
    /// </summary>
    public int RightSideDistance { get; set; } = 672;

    /// <summary>How many updates pass before its brood begins to dance.</summary>
    public int IntroUpdates { get; set; } = 256;

    /// <summary>How many updates its brood dances for before it first comes at Samus.</summary>
    public int IntroDanceUpdates { get; set; } = 1232;

    /// <summary>The speed its swoop gains each update to start with, as a number of pixels.</summary>
    public double SwoopQuickening { get; set; } = 0.09375;

    /// <summary>How much more its swoop gains each update for every hit it takes.</summary>
    public double SwoopQuickeningPerHit { get; set; } = 0.03125;

    /// <summary>What its swoop's gain each update must stay under.</summary>
    public double SwoopQuickeningLimit { get; set; } = 0.625;

    /// <summary>How near across Samus must be, in pixels, for it to start spitting goop.</summary>
    public int GoopRange { get; set; } = 208;

    /// <summary>How many goops it spits in one pass at most.</summary>
    public int GoopsPerPass { get; set; } = 16;

    /// <summary>How fast it chases a slowed Samus, and carries her, in pixels an update.</summary>
    public int ChaseSpeed { get; set; } = 2;

    /// <summary>How many times Samus must press a new way on the pad to struggle free.</summary>
    public int EscapePresses { get; set; } = 60;

    /// <summary>The harm the current does it each time it runs through, while Samus holds a broken cannon.</summary>
    public int GrappleShockDamage { get; set; } = 256;

    /// <summary>How hard the room shakes when its tail lands.</summary>
    public int WhipShakeStrength { get; set; } = 3;

    /// <summary>How many things it drops when it has sunk away.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>On every how manieth update of the clock one of its wall cannons, or none, is picked to fire.</summary>
    public int CannonEvery { get; set; } = 64;

    /// <summary>On every how manieth update of its own its breath bubbles up, while it breathes.</summary>
    public int BreathEvery { get; set; } = 128;

    /// <summary>Where its breath bubbles up from, from its place, in pixels.</summary>
    public Point BreathOffset { get; set; } = new();

    /// <summary>On every how manieth update of its own bubbles rise from by its eye, while its eye follows Samus.</summary>
    public int EyeBubbleEvery { get; set; } = 128;

    /// <summary>Where its eye is from its place as it looks out to the right, in pixels; as far the other way across as it looks out to the left.</summary>
    public Point EyeOffset { get; set; } = new();

    /// <summary>Where its mouth is from its place as it faces right, in pixels; as far the other way across as it faces left.</summary>
    public Point MouthOffset { get; set; } = new();

    /// <summary>Where a goop leaves from, from its place, on a pass to the right, in pixels.</summary>
    public Point GoopFromRight { get; set; } = new();

    /// <summary>Where a goop leaves from, from its place, on a pass to the left, in pixels.</summary>
    public Point GoopFromLeft { get; set; } = new();

    /// <summary>How far across the room it has left the chamber on the left, in pixels: a pass of goop to the right begins there.</summary>
    public int LeftSideX { get; set; } = -80;

    /// <summary>How fast it swims along a pass of goop, in pixels an update.</summary>
    public int SwimSpeed { get; set; } = 1;

    /// <summary>How far above and below the swim line it bobs on a pass of goop, in pixels.</summary>
    public int BobReach { get; set; } = 32;

    /// <summary>How far its bobbing turns each update, in turns of 256.</summary>
    public int BobTurn { get; set; } = 1;

    /// <summary>How far across the room it is put once a pass of goop to the right has left the chamber, in pixels.</summary>
    public int AfterGoopRightX { get; set; } = 592;

    /// <summary>How far across the room it is put once a pass of goop to the left has left the chamber, in pixels.</summary>
    public int AfterGoopLeftX { get; set; } = -80;

    /// <summary>How far down the room it is put once a pass of goop has left the chamber, in pixels.</summary>
    public int AfterGoopY { get; set; } = -80;

    /// <summary>The place in a swoop, counted from the swim line, at which its arms reach out on the way down and draw back on the way up.</summary>
    public int ArmsReachAt { get; set; } = 26;

    /// <summary>How far across from its place its claws are, in pixels, on the side it faces.</summary>
    public int ClawAcross { get; set; } = 8;

    /// <summary>How near its claws must come to Samus, across and down, to close on her: nearer than this many pixels.</summary>
    public int GrabNearness { get; set; } = 8;

    /// <summary>How far below its place it holds Samus, in pixels.</summary>
    public int HeldBelow { get; set; } = 40;

    /// <summary>The middle of the chamber, where it carries Samus to and its spiral winds about, in the room's pixels.</summary>
    public Point SpiralMiddle { get; set; } = new();

    /// <summary>How near the middle it must carry her, across and down, for its spiral to begin: nearer than this many pixels.</summary>
    public int CarryNearness { get; set; } = 2;

    /// <summary>The angle its spiral begins at, in turns of 256, none right and a quarter turn up.</summary>
    public int SpiralStartAngle { get; set; } = 192;

    /// <summary>How far it turns along its spiral each update to begin with, in 256ths of a turn of 256.</summary>
    public int SpiralStartTurn { get; set; } = 2048;

    /// <summary>By how much its turning along its spiral lessens each update, in 256ths of a turn of 256.</summary>
    public int SpiralTurnSlowing { get; set; } = 1;

    /// <summary>How much wider its spiral grows each update, as a number of pixels.</summary>
    public double SpiralWidening { get; set; } = 0.125;

    /// <summary>How wide its spiral is, in pixels from the middle, when it ends in its last lashes.</summary>
    public int SpiralWidest { get; set; } = 160;

    /// <summary>How many times as wide as it is tall its spiral is.</summary>
    public int SpiralFlatness { get; set; } = 4;

    /// <summary>How far its spiral rises each update, as a number of pixels.</summary>
    public double SpiralRise { get; set; } = 0.25;

    /// <summary>How far down the room its spiral ends in its last lashes, once it has risen above it, in pixels.</summary>
    public int SpiralTop { get; set; } = 64;

    /// <summary>On every how manieth update of its own foam leaves its mouth as it spirals.</summary>
    public int SpiralFoamEvery { get; set; } = 8;

    /// <summary>How many updates it hangs in its spiral for a lash of its tail.</summary>
    public int TailWhipUpdates { get; set; } = 64;

    /// <summary>How fast it flies up out of the chamber, in pixels an update.</summary>
    public int FlyUpSpeed { get; set; } = 4;

    /// <summary>On every how manieth update of its own the current harms it, while it is hurt and Samus's grapple beam is on a live wire.</summary>
    public int GrappleShockEvery { get; set; } = 8;

    /// <summary>How many updates the room shakes when its tail lands.</summary>
    public int WhipShakeUpdates { get; set; } = 32;

    /// <summary>Where the dust of its tail's blow is left, from Samus's place, in pixels.</summary>
    public Point WhipDustOffset { get; set; } = new();

    /// <summary>How far across the room its brood waits to dance, in pixels.</summary>
    public int DancersStartX { get; set; } = 16;

    /// <summary>On every how manieth update of its own foam leaves its mouth as it drifts down dying.</summary>
    public int DyingFoamEvery { get; set; } = 16;

    /// <summary>Where it drifts to and lies, dead, in the room's pixels.</summary>
    public Point RestingPlace { get; set; } = new();

    /// <summary>How near where it will lie it must drift, across and down, to lie there: nearer than this many pixels.</summary>
    public int RestingNearness { get; set; } = 4;

    /// <summary>How fast it drifts to where it will lie, in pixels an update.</summary>
    public int DyingDriftSpeed { get; set; } = 1;

    /// <summary>How fast each of the brood that buries it drifts, in pixels an update.</summary>
    public int BurialBroodSpeed { get; set; } = 1;

    /// <summary>How many updates it lies on the floor while its brood gathers, before it sinks.</summary>
    public int BurialUpdates { get; set; } = 416;

    /// <summary>How fast it sinks away, in pixels an update.</summary>
    public int SinkSpeed { get; set; } = 1;

    /// <summary>How far down the room it has sunk away, in pixels: it is gone there.</summary>
    public int SunkY { get; set; } = 576;

    /// <summary>On every how manieth update of the clock smoke is left over where it lies.</summary>
    public int SmokeEvery { get; set; } = 8;

    /// <summary>The corner of where the smoke over it is scattered, in the room's pixels.</summary>
    public Point SmokeCorner { get; set; } = new();

    /// <summary>The effect that shows one of its brood dancing, by the data file of its timeline.</summary>
    public string DancerEffect { get; set; } = "";

    /// <summary>The effect of the foam at its mouth.</summary>
    public string FoamEffect { get; set; } = "";

    /// <summary>The effect of its breath bubbling up.</summary>
    public string BubbleEffect { get; set; } = "";

    /// <summary>The effect of the bubbles that rise from by its eye.</summary>
    public string EyeBubbleEffect { get; set; } = "";

    /// <summary>The effect of dust where its tail strikes.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the smoke over where it lies.</summary>
    public string SmokeEffect { get; set; } = "";
    /// <summary>The steps of the dance of its coming.</summary>
    public List<Point> IntroDance { get; set; } = [];

    /// <summary>The delays of the dancers of its coming.</summary>
    public List<int> IntroDancerDelays { get; set; } = [];

    /// <summary>The brood that buries it.</summary>
    public List<DraygonBurierData> BurialBrood { get; set; } = [];

    /// <summary>The sizes of its colliders facing each way.</summary>
    public DraygonFacingCollidersData FacingColliders { get; set; } = new();

    /// <summary>The bands of its health; at least one.</summary>
    public List<int> HealthBands { get; set; } = [];

    /// <summary>The digits of the draw that choose a cannon.</summary>
    public DigitFieldData CannonChoice { get; set; } = new();

    /// <summary>The cannon's turn for every number its choice of cannon can draw.</summary>
    public List<DraygonCannonTurnData> CannonTurns { get; set; } = [];

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>Where its dying is scattered.</summary>
    public ScatterData DyingScatter { get; set; } = new();
}
