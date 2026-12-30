namespace Rebirth.Values.Game;

/// <summary>What the data file of a ridley gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class RidleyValues : EnemyValues
{
    /// <summary>
    /// How many hits drive it off; where play is not held to the cartridge's, <see cref="OwnPlayHitsTimes"/> as many kill it.
    /// </summary>
    public int HitsToDriveOff { get; set; } = 100;

    /// <summary>
    /// How many times the hits given here it takes where play is not held to the cartridge's: those that kill it, and those
    /// its bands' looks come at.
    /// </summary>
    public int OwnPlayHitsTimes { get; set; } = 1;

    /// <summary>Below this energy of Samus's it stops fighting and goes.</summary>
    public int SamusLowEnergy { get; set; } = 30;

    /// <summary>How many updates its opening roar holds it on the ground.</summary>
    public int RoarHoldUpdates { get; set; } = 253;

    /// <summary>How many updates each hit makes it flash.</summary>
    public int HitFlashUpdates { get; set; } = 13;

    /// <summary>The capsule's cry, by name.</summary>
    public string BabyCrySound { get; set; } = "";

    /// <summary>How many updates pass, once Samus is in the room, before its eyes show.</summary>
    public int RevealDelay { get; set; } = 171;

    /// <summary>How many steps its eyes, and then its body, take to come out of the dark.</summary>
    public int FadeSteps { get; set; } = 16;

    /// <summary>How many updates each step of its eyes' showing lasts.</summary>
    public int EyeFadeStepUpdates { get; set; } = 1;

    /// <summary>How many updates its eyes glow alone before the rest of it begins to show.</summary>
    public int EyeHoldUpdates { get; set; } = 48;

    /// <summary>How many updates each step of its body's showing lasts.</summary>
    public int BodyFadeStepUpdates { get; set; } = 2;

    /// <summary>
    /// The angle the first of its tail tip's pictures begins at, in 256ths of a turn from straight down toward the
    /// right.
    /// </summary>
    public int TailTipArcStart { get; set; } = -8;

    /// <summary>How many updates pass between its body showing and its roar.</summary>
    public int BeforeRoarUpdates { get; set; } = 5;

    /// <summary>The harm its tail's tip does.</summary>
    public int TailDamage { get; set; } = 120;

    /// <summary>Its roar, by name.</summary>
    public string RoarSound { get; set; } = "";

    /// <summary>How many updates the room takes to come out of the dark as it roars.</summary>
    public int ArenaRevealUpdates { get; set; } = 46;

    /// <summary>How many updates each step of the room's coming out of the dark shows.</summary>
    public int ArenaRevealStepUpdates { get; set; } = 3;

    /// <summary>Below this health it no longer waits for Samus to be low in the room to bounce.</summary>
    public int WoundedHealth { get; set; } = 14400;

    /// <summary>How many lunges it makes with its health gone before it dies without taking hold of her.</summary>
    public int DeathLunges { get; set; } = 10;

    /// <summary>How long its death roar lasts, in updates.</summary>
    public int DeathRoarUpdates { get; set; } = 33;

    /// <summary>How long the blasts break out over it before it breaks up, in updates.</summary>
    public int DeathExplosionsUpdates { get; set; } = 161;

    /// <summary>How many updates pass from one blast of its death to the next.</summary>
    public int DeathExplosionEvery { get; set; }

    /// <summary>
    /// How much its wings' count runs down an update as it climbs, for each quarter of a pixel an update it flies, the
    /// last for every speed beyond; half of it as it does not climb.
    /// </summary>
    public int[] WingPaces { get; set; } = [];

    /// <summary>The fastest it flies toward a place, each way, in pixels an update.</summary>
    public Pixels MostSpeed { get; set; }

    /// <summary>Aboard Ceres, where it hovers between its attacks.</summary>
    public Point HoverPoint { get; set; } = new();

    /// <summary>Aboard Ceres, where it makes for as it leaves, above the room.</summary>
    public Point RetreatPoint { get; set; } = new();

    /// <summary>In Norfair, where it makes for as it leaves the ground, and its fight begins.</summary>
    public Point ArenaEntry { get; set; } = new();

    /// <summary>In Norfair, where it dies, in the middle of the room.</summary>
    public Point DeathSpot { get; set; } = new();

    /// <summary>
    /// In Norfair, how many of the map's rows its arena takes, from its room's own cell down: the cartridge marks them
    /// explored as it begins.
    /// </summary>
    public int ArenaMapRows { get; set; } = 2;

    /// <summary>In Norfair, how many updates the picture it shows is held before its turn's own pictures begin.</summary>
    public int TurnHeldUpdates { get; set; } = 1;

    /// <summary>Where its middle is as it comes into its room, in the room's pixels.</summary>
    public Point StartPlace { get; set; } = new();

    /// <summary>How far behind its middle its claws are, in pixels; turning about, they are under its middle.</summary>
    public int ClawsBehind { get; set; }

    /// <summary>How far below its middle its claws are with its legs drawn up, or as it stands, in pixels.</summary>
    public int ClawsDownStanding { get; set; }

    /// <summary>How far below its middle its claws are with its legs half out, in pixels.</summary>
    public int ClawsDownHalf { get; set; }

    /// <summary>How far below its middle its claws are with its legs all the way out, in pixels.</summary>
    public int ClawsDownExtended { get; set; }

    /// <summary>The count its wings' beat runs down from, at the end of which they go on to their next picture.</summary>
    public int WingBeatCount { get; set; }

    /// <summary>The count its wings' beat begins at, as it comes into its room.</summary>
    public int FirstWingCount { get; set; }

    /// <summary>The count its wings' beat is given as it takes off.</summary>
    public int TakeOffWingCount { get; set; }

    /// <summary>How many afterburns the fireball of a burst that leaves any leaves where it lands.</summary>
    public int FireballAfterburns { get; set; }

    /// <summary>How fast it moves down as it leaves the ground, in pixels an update; less than nothing is up.</summary>
    public Pixels LiftOffVelocity { get; set; }

    /// <summary>Where its fireballs leave its mouth, from its middle, as it faces right; as far the other way across as it faces left.</summary>
    public Point Muzzle { get; set; } = new();

    /// <summary>
    /// Facing left, the aim of its fireball nearest to straight down, in 256ths of a turn from straight down toward the
    /// right; an aim past it, or behind it, is held to it.
    /// </summary>
    public int FireballSteepestLeft { get; set; }

    /// <summary>Facing left, the aim of its fireball farthest from straight down, in the same; an aim past it is held to it.</summary>
    public int FireballShallowestLeft { get; set; }

    /// <summary>Facing left, an aim below this angle is behind it, in the same.</summary>
    public int FireballBehindLeft { get; set; }

    /// <summary>Facing right, the aim of its fireball nearest to straight down, in the same; an aim short of it, or behind it, is held to it.</summary>
    public int FireballSteepestRight { get; set; }

    /// <summary>Facing right, the aim of its fireball farthest from straight down, in the same; an aim past it is held to it.</summary>
    public int FireballShallowestRight { get; set; }

    /// <summary>Facing right, an aim at this angle or beyond is behind it, in the same.</summary>
    public int FireballBehindRight { get; set; }

    /// <summary>The greatest number its distance from a place it flies toward is divided by to give its pull: the gentlest pull.</summary>
    public int GentlestPullDivisor { get; set; }

    /// <summary>What is taken off a speed carrying it away from a place it flies toward, besides the pull, in pixels an update.</summary>
    public Pixels ReversalCheck { get; set; }

    /// <summary>By how much an update its speed along a swoop moves toward the speed asked of it, in pixels an update.</summary>
    public Pixels SwoopSpeedGain { get; set; }

    /// <summary>Of the 256 numbers chance gives, those from this up have its swaying tail lash a whole turn round.</summary>
    public int TailWhipChance { get; set; }

    /// <summary>Within this many pixels across of Samus its swaying tail lashes at her.</summary>
    public int TailWhipNearness { get; set; }

    /// <summary>With Samus left of this place across the room its tail, come to rest, sways slowly; otherwise fast.</summary>
    public int TailSlowSwayLeftOf { get; set; }

    /// <summary>How far below Samus's middle a lash of its tail is aimed, in pixels.</summary>
    public int TailAimBelowSamus { get; set; }

    /// <summary>How near its tail's tip a missile of hers must be, each way beyond the missile's own half size, for the lash to be aimed at it, in pixels.</summary>
    public int TailMissileReach { get; set; }

    /// <summary>Where its tail hangs from, from its middle, as it faces left; as far the other way across as it faces right, and under its middle as it turns about.</summary>
    public Point TailRoot { get; set; } = new();

    /// <summary>Its tail as it is made: its links, its swings and its limits.</summary>
    public RidleyTailData Tail { get; set; } = new();

    /// <summary>How far each way from its tail's tip the tip hurts Samus, in pixels.</summary>
    public int TailTipReach { get; set; }

    /// <summary>How far each way from its tail's tip the armour there stops shots, in pixels.</summary>
    public int TailTipArmourReach { get; set; }

    /// <summary>How far each way from the link before its tail's tip the armour there stops shots, in pixels.</summary>
    public int TailJointArmourReach { get; set; }

    /// <summary>How much a piece of its breakup slows across each update, and how much faster it falls, in pixels an update.</summary>
    public Pixels PieceDrag { get; set; }

    /// <summary>How near a place it makes for it must come to have reached it, each way beyond half its body's size, in pixels.</summary>
    public int ArrivalReach { get; set; }

    /// <summary>How gently it is pulled to where its swoop starts: its pull is the distance over this.</summary>
    public int SwoopStartDivisor { get; set; }

    /// <summary>How gently it is pulled to where it roars its last, in the same way.</summary>
    public int DeathDivisor { get; set; }

    /// <summary>In Norfair, hurt, it acts on every how manieth update.</summary>
    public int HurtActsEvery { get; set; }

    /// <summary>In Norfair, the most its hurt loosens its grip, which grows by one each update it is hurt: only at this does it move Samus with it while hurt.</summary>
    public int HurtLagMost { get; set; }

    /// <summary>In Norfair, by how much its grip tightens again each update it is not hurt.</summary>
    public int HurtLagEase { get; set; }

    /// <summary>In Norfair, how gently it is pulled to where its fight begins: its pull is the distance over this.</summary>
    public int ArenaEntryDivisor { get; set; }

    /// <summary>In Norfair, how many updates it may take to reach its hovering place after a lunge that missed.</summary>
    public int HoverUpdates { get; set; }

    /// <summary>In Norfair, where across the room it hovers.</summary>
    public RidleyAcrossData HoverAcross { get; set; } = new();

    /// <summary>In Norfair, how far down the room it hovers, in pixels.</summary>
    public int HoverHeight { get; set; }

    /// <summary>In Norfair, where across the room its swoop starts.</summary>
    public RidleyAcrossData SwoopStartAcross { get; set; } = new();

    /// <summary>In Norfair, how far down the room its swoop starts, in pixels.</summary>
    public int SwoopStartHeight { get; set; }

    /// <summary>In Norfair, the first leg of its swoop: its drop, all but straight down. Its heading is for when it faces right.</summary>
    public RidleySwoopLegData SwoopDrop { get; set; } = new();

    /// <summary>In Norfair, the second leg of its swoop: its drop turns across the room.</summary>
    public RidleySwoopLegData SwoopAcross { get; set; } = new();

    /// <summary>In Norfair, the third leg of its swoop: it turns upward.</summary>
    public RidleySwoopLegData SwoopTurnUp { get; set; } = new();

    /// <summary>In Norfair, the fourth leg of its swoop: it climbs.</summary>
    public RidleySwoopLegData SwoopClimb { get; set; } = new();

    /// <summary>In Norfair, the last leg of its swoop: it slows as it climbs on.</summary>
    public RidleySwoopLegData SwoopRecover { get; set; } = new();

    /// <summary>In Norfair, the speed its swoop's drop moves toward, as a number of pixels an update.</summary>
    public double SwoopDropSpeed { get; set; }

    /// <summary>In Norfair, the speed its swoop moves toward as it turns across the room, as a number of pixels an update.</summary>
    public double SwoopAcrossSpeed { get; set; }

    /// <summary>In Norfair, the speed its swoop moves toward as it turns upward, as a number of pixels an update.</summary>
    public double SwoopTurnUpSpeed { get; set; }

    /// <summary>In Norfair, the speed its swoop moves toward as it climbs, as a number of pixels an update.</summary>
    public double SwoopClimbSpeed { get; set; }

    /// <summary>In Norfair, the speed its swoop slows toward as it climbs on, as a number of pixels an update.</summary>
    public double SwoopRecoverSpeed { get; set; }

    /// <summary>In Norfair, how far a link of its tail swings before the next sets off as it sweeps from wall to wall.</summary>
    public int SweepTailSpacing { get; set; }

    /// <summary>In Norfair, how fast a link of its tail stretches out as it sweeps from wall to wall, in pixels an update.</summary>
    public Pixels SweepTailExtension { get; set; }

    /// <summary>In Norfair, the least updates its first sweep lasts; chance adds to it.</summary>
    public int SweepFirstUpdates { get; set; }

    /// <summary>In Norfair, how many updates each sweep after the first lasts.</summary>
    public int SweepUpdates { get; set; }

    /// <summary>In Norfair, where across the room it sweeps to at the wall at its back.</summary>
    public RidleyAcrossData SweepBehindAcross { get; set; } = new();

    /// <summary>In Norfair, where across the room it sweeps to at the wall it faces.</summary>
    public RidleyAcrossData SweepAheadAcross { get; set; } = new();

    /// <summary>In Norfair, the lowest it follows Samus down the room as it sweeps, in pixels.</summary>
    public int SweepLowest { get; set; }

    /// <summary>In Norfair, of the 256 numbers chance gives, those from this up have it breathe fire as it sweeps.</summary>
    public int SweepFireChance { get; set; }

    /// <summary>In Norfair, how far down the room Samus counts as low in it, in pixels: there it bounces on its tail.</summary>
    public int SamusLowInRoom { get; set; }

    /// <summary>In Norfair, how far down the room it starts bouncing from, in pixels.</summary>
    public int PogoHeight { get; set; }

    /// <summary>In Norfair, where across the room it makes for before it bounces.</summary>
    public RidleyAcrossData PogoSideAcross { get; set; } = new();

    /// <summary>In Norfair, how gently it is pulled to where it starts bouncing from: its pull is the distance over this.</summary>
    public int PogoDivisor { get; set; }

    /// <summary>In Norfair, how many updates it settles at the height it starts bouncing from.</summary>
    public int PogoSettleUpdates { get; set; }

    /// <summary>In Norfair, the least updates its bouncing lasts; chance adds to it.</summary>
    public int PogoUpdates { get; set; }

    /// <summary>In Norfair, how far beyond Samus's body's side, and above or below it, its claws may be to snatch her up as it falls, in pixels.</summary>
    public Point PogoSnatchReach { get; set; } = new();

    /// <summary>In Norfair, the least speed it rises with as it snatches her up, in pixels an update.</summary>
    public Pixels SnatchLift { get; set; }

    /// <summary>In Norfair, the fastest it falls toward a bounce, in pixels an update.</summary>
    public Pixels PogoMostFall { get; set; }

    /// <summary>In Norfair, how far below its tail's tip the dust of a bounce is left, in pixels.</summary>
    public int PogoDustBelowTip { get; set; }

    /// <summary>In Norfair, how hard a bounce shakes the room, in pixels.</summary>
    public int PogoShakeStrength { get; set; }

    /// <summary>In Norfair, how many updates a bounce shakes the room.</summary>
    public int PogoShakeUpdates { get; set; }

    /// <summary>In Norfair, the length each link of its tail stretches toward as it bounces, in pixels.</summary>
    public Pixels BounceLinkLength { get; set; }

    /// <summary>In Norfair, the length each link of its tail is drawn to as it readies a stab, in pixels.</summary>
    public Pixels StabLinkLength { get; set; }

    /// <summary>In Norfair, on every how manieth bounce it breathes fire.</summary>
    public int BouncesToFire { get; set; }

    /// <summary>In Norfair, how far past Samus across its lunge may carry it before it has missed, in pixels.</summary>
    public int GrabPastSamus { get; set; }

    /// <summary>In Norfair, how far below its middle its claws count as being as it lunges: level with Samus's middle or lower, the lunge has missed.</summary>
    public int GrabClawsDown { get; set; }

    /// <summary>In Norfair, where its lunge makes for, from Samus's middle, as it faces right or turns; as far the other way across as it faces left.</summary>
    public Point GrabAim { get; set; } = new();

    /// <summary>In Norfair, how far beyond Samus's body's side, and above or below it, its claws may be to seize her as it lunges, in pixels.</summary>
    public Point GrabClawReach { get; set; } = new();

    /// <summary>In Norfair, how many updates it carries Samus toward a side of the room.</summary>
    public int CarryUpdates { get; set; }

    /// <summary>In Norfair, how many updates it then carries her up.</summary>
    public int CarryRiseUpdates { get; set; }

    /// <summary>In Norfair, how gently it is pulled along as it carries her, and as it flies clear of her: its pull is the distance over this.</summary>
    public int CarryDivisor { get; set; }

    /// <summary>In Norfair, how far down the room it carries her up to, in pixels.</summary>
    public int CarryHeight { get; set; }

    /// <summary>In Norfair, taking hold of her above this place down the room it carries her to <see cref="CarryHeight"/>; at it or lower, <see cref="CarryLift"/> above where it took hold.</summary>
    public int CarryHighAbove { get; set; }

    /// <summary>In Norfair, how far above where it took hold of her low in the room it carries her first, in pixels.</summary>
    public int CarryLift { get; set; }

    /// <summary>In Norfair, where across the room it carries her to.</summary>
    public RidleyAcrossData CarryAcross { get; set; } = new();

    /// <summary>In Norfair, by how many pixels an update, each way, Samus is drawn in to its claws.</summary>
    public int GripDrawIn { get; set; }

    /// <summary>In Norfair, how far a link of its tail swings before the next sets off once it has let her go.</summary>
    public int ReleaseTailSpacing { get; set; }

    /// <summary>In Norfair, how far a link of its tail swings before the next sets off as a rule.</summary>
    public int TailSpacing { get; set; }

    /// <summary>In Norfair, how fast a link of its tail stretches out as a rule, in pixels an update.</summary>
    public Pixels TailExtension { get; set; }

    /// <summary>In Norfair, how many updates it flies clear of her once it has let her go.</summary>
    public int CarryReleaseUpdates { get; set; }

    /// <summary>In Norfair, where across the room it flies to, clear of her.</summary>
    public RidleyAcrossData ReleaseAcross { get; set; } = new();

    /// <summary>In Norfair, how far down the room it flies to, clear of her, in pixels.</summary>
    public int ReleaseHeight { get; set; }

    /// <summary>In Norfair, what more is taken off a speed carrying it away from where it dies, in pixels an update.</summary>
    public Pixels DeathReversalBoost { get; set; }

    /// <summary>In Norfair, how near where it dies it must come to roar its last, each way beyond half its body's size, in pixels.</summary>
    public int DeathSpotReach { get; set; }

    /// <summary>In Norfair, how many updates pass from its breaking up until the room is still.</summary>
    public int PiecesFallUpdates { get; set; }

    /// <summary>In Norfair, how many updates the room is still before it scatters its drops and is gone.</summary>
    public int DeathStillUpdates { get; set; }

    /// <summary>In Norfair, wounded, of eight chances how many are to bounce; the rest are to swoop.</summary>
    public int WoundedPogoChances { get; set; }

    /// <summary>In Norfair, able to take hold of Samus, of eight chances how many are to lunge; the rest are to bounce.</summary>
    public int GrabChances { get; set; }

    /// <summary>In Norfair, otherwise, of eight chances how many are to bounce; the rest are to swoop.</summary>
    public int PogoChances { get; set; }

    /// <summary>In Norfair, the middle of its room across, in pixels: it turns to face it, and bounces toward it from a standstill.</summary>
    public int RoomMiddle { get; set; }

    /// <summary>In Norfair, of the 65536 numbers chance gives, those below this have its next bounce go away from Samus.</summary>
    public int PogoAwayChance { get; set; }

    /// <summary>In Norfair, how far below its tail's tip the floor is felt for, in pixels.</summary>
    public int TailTipFloorReach { get; set; }

    /// <summary>In Norfair, how many links of its tail before the tip feel for the floor too.</summary>
    public int TailLinksProbed { get; set; }

    /// <summary>In Norfair, how far below each of those links the floor is felt for, in pixels.</summary>
    public int TailLinkFloorReach { get; set; }

    /// <summary>In Norfair, the place in the room a power bomb is told by: right of it or left, below it or above.</summary>
    public Point DodgeSplit { get; set; } = new();

    /// <summary>In Norfair, where it keeps from a power bomb to the right of that place (across) and below it (down).</summary>
    public Point DodgeTopLeft { get; set; } = new();

    /// <summary>In Norfair, where it keeps from a power bomb to the left of that place (across) and above it (down).</summary>
    public Point DodgeBottomRight { get; set; } = new();

    /// <summary>Aboard Ceres, where the capsule is in its arms, from its middle.</summary>
    public Point BabyInArms { get; set; } = new();

    /// <summary>Aboard Ceres, where the capsule is in its feet, from its middle.</summary>
    public Point BabyInFeet { get; set; } = new();

    /// <summary>Aboard Ceres, how far left of and above the fallen capsule the place it makes for is, to take it up.</summary>
    public Point RetrieveFrom { get; set; } = new();

    /// <summary>Aboard Ceres, how near its feet the capsule must be, each way, for it to take it up, in pixels.</summary>
    public int RetrieveReach { get; set; }

    /// <summary>Aboard Ceres, how fast it moves down as it takes the capsule up, in pixels an update; less than nothing is up.</summary>
    public Pixels RetrieveVelocity { get; set; }

    /// <summary>Aboard Ceres, how gently it is pulled down to the fallen capsule: its pull is the distance over this.</summary>
    public int RetrieveDivisor { get; set; }

    /// <summary>Aboard Ceres, how many updates it goes on once its fire is cut short.</summary>
    public int FireCutShortUpdates { get; set; }

    /// <summary>Aboard Ceres, how fast it must fly into the left wall to shake the room, in pixels an update.</summary>
    public Pixels WallShakeSpeed { get; set; }

    /// <summary>Aboard Ceres, how hard that shakes the room, in pixels.</summary>
    public int WallShakeStrength { get; set; }

    /// <summary>Aboard Ceres, how many updates that shakes the room.</summary>
    public int WallShakeUpdates { get; set; }

    /// <summary>Aboard Ceres, the least a link of its tail swings before the next sets off when chance curls it; chance adds to it.</summary>
    public int CurlLeastSpacing { get; set; }

    /// <summary>Aboard Ceres, the speed up it gains each update as it rises from the floor, in pixels an update.</summary>
    public Pixels LiftOffGain { get; set; }

    /// <summary>Aboard Ceres, above this place down the room its rise begins to slow.</summary>
    public int LiftOffSlowsAbove { get; set; }

    /// <summary>Aboard Ceres, the speed up it loses each update as its rise slows, in pixels an update.</summary>
    public Pixels LiftOffSlowing { get; set; }

    /// <summary>Aboard Ceres, above this place down the room its rise is over and its fight begins.</summary>
    public int LiftOffEndsAbove { get; set; }

    /// <summary>Aboard Ceres, how gently it is pulled to where it hovers: its pull is the distance over this.</summary>
    public int CeresHoverDivisor { get; set; }

    /// <summary>Aboard Ceres, how many updates it hovers, unless it comes to its hovering place first.</summary>
    public int HoverWaitUpdates { get; set; }

    /// <summary>Aboard Ceres, of the sixteen numbers chance gives, the first that has it lunge.</summary>
    public int LungeRollFrom { get; set; }

    /// <summary>Aboard Ceres, the first of them past those that have it lunge.</summary>
    public int LungeRollBelow { get; set; }

    /// <summary>Aboard Ceres, of the sixteen numbers chance gives, the first that has it swoop.</summary>
    public int SwoopRollFrom { get; set; }

    /// <summary>Aboard Ceres, the first of them past those that have it swoop; any other has it breathe fire.</summary>
    public int SwoopRollBelow { get; set; }

    /// <summary>Aboard Ceres, how many updates it may spend too high to breathe fire before it swoops instead.</summary>
    public int FireballWaitUpdates { get; set; }

    /// <summary>Aboard Ceres, the least speed up or down it keeps as it goes to the height it breathes fire from, in pixels an update.</summary>
    public Pixels FireballLeastSpeed { get; set; }

    /// <summary>Aboard Ceres, how far down the room it makes for to breathe fire, in pixels.</summary>
    public int FireballHeight { get; set; }

    /// <summary>Aboard Ceres, above this place down the room it is too high to breathe fire.</summary>
    public int FireballTooHigh { get; set; }

    /// <summary>Aboard Ceres, at this place down the room or lower it is too low to breathe fire.</summary>
    public int FireballTooLow { get; set; }

    /// <summary>Aboard Ceres, how many updates it wavers breathing fire.</summary>
    public int FireballUpdates { get; set; }

    /// <summary>Aboard Ceres, how gently it is pulled to where it breathes fire: its pull is the distance over this.</summary>
    public int FireballDivisor { get; set; }

    /// <summary>Aboard Ceres, how many updates a lunge may last.</summary>
    public int LungeUpdates { get; set; }

    /// <summary>Aboard Ceres, with Samus above this place down the room its lunge makes for <see cref="LungeHighest"/>.</summary>
    public int LungeHighSamus { get; set; }

    /// <summary>Aboard Ceres, how far down the room its lunge makes for over a Samus that high, in pixels.</summary>
    public int LungeHighest { get; set; }

    /// <summary>Aboard Ceres, how far above Samus's middle its lunge makes for otherwise, in pixels.</summary>
    public int LungeAboveSamus { get; set; }

    /// <summary>Aboard Ceres, how hard it is pulled as it lunges: its pull is the distance over this.</summary>
    public int LungeDivisor { get; set; }

    /// <summary>Aboard Ceres, how near where its lunge makes for it must come to end it, each way beyond half its body's size, in pixels.</summary>
    public int LungeReach { get; set; }

    /// <summary>Aboard Ceres, where its swoop starts.</summary>
    public Point SwoopStartPoint { get; set; } = new();

    /// <summary>Aboard Ceres, above this place down the room it begins its swoop's dive.</summary>
    public int SwoopBeginsAbove { get; set; }

    /// <summary>Aboard Ceres, the first leg of its swoop: its dive, its heading turned a little leftward.</summary>
    public RidleySwoopLegData CeresSwoopDive { get; set; } = new();

    /// <summary>Aboard Ceres, the second leg of its swoop: it sweeps leftward across the room.</summary>
    public RidleySwoopLegData CeresSwoopSweep { get; set; } = new();

    /// <summary>Aboard Ceres, the third leg of its swoop: it turns upward.</summary>
    public RidleySwoopLegData CeresSwoopClimb { get; set; } = new();

    /// <summary>Aboard Ceres, the last leg of its swoop: it turns the last of the way up.</summary>
    public RidleySwoopLegData CeresSwoopFinalClimb { get; set; } = new();

    /// <summary>Aboard Ceres, the speed its swoop moves toward, in pixels an update.</summary>
    public Pixels CeresSwoopSpeed { get; set; }

    /// <summary>Aboard Ceres, beaten, where it makes for as if to leave.</summary>
    public Point FakeRetreatPoint { get; set; } = new();

    /// <summary>Aboard Ceres, at this place across the room or right of it, it rises as if to leave.</summary>
    public int FakeRetreatAcross { get; set; }

    /// <summary>Aboard Ceres, how gently it is pulled as it leaves, and as it makes as if to: its pull is the distance over this.</summary>
    public int RetreatDivisor { get; set; }

    /// <summary>Aboard Ceres, above this place down the room it lets the capsule drop.</summary>
    public int DropsBabyAbove { get; set; }

    /// <summary>Aboard Ceres, how many updates it hangs without the capsule before it goes down after it.</summary>
    public int BeforeRetrievingUpdates { get; set; }

    /// <summary>Aboard Ceres, above this place down the room, which is above the room, it is out of it.</summary>
    public int GoneAbove { get; set; }

    /// <summary>Aboard Ceres, how many updates it is out of the room before it is gone.</summary>
    public int GoneDelayUpdates { get; set; }

    /// <summary>Aboard Ceres, how far above the room's top it may fly as it leaves, in pixels.</summary>
    public int RetreatCeiling { get; set; }

    /// <summary>Aboard Ceres, the speed down the fallen capsule gains each update, in pixels an update.</summary>
    public Pixels BabyFallGain { get; set; }

    /// <summary>Aboard Ceres, how far down the room the floor the capsule falls to is, in pixels.</summary>
    public int BabyFloor { get; set; }

    /// <summary>The effect of dust where its tail strikes the floor, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of one of the blasts of its death.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>What a piece of it goes off as when it has lasted its time, by the data file of its timeline.</summary>
    public string PieceEndEffect { get; set; } = "";

    /// <summary>The sound of its tail striking the floor, by name.</summary>
    public string BounceSound { get; set; } = "";

    /// <summary>The sound of one of the blasts of its death.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>How many things it drops when it is gone.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How far left of the view's corner the window in which it meets Samus begins, in pixels.</summary>
    public int TouchMarginAcross { get; set; } = 32;

    /// <summary>How far above the view's corner that window begins, in pixels.</summary>
    public int TouchMarginDown { get; set; } = 32;

    /// <summary>How wide that window is, in pixels.</summary>
    public int TouchWindowWidth { get; set; } = 320;

    /// <summary>How tall that window is, in pixels.</summary>
    public int TouchWindowHeight { get; set; } = 288;
    /// <summary>His wing pictures.</summary>
    public List<string> WingPictures { get; set; } = [];

    /// <summary>A picture for each link of his tail but the tip.</summary>
    public List<string> TailPictures { get; set; } = [];

    /// <summary>The pictures of his tail's tip.</summary>
    public List<string> TailTipPictures { get; set; } = [];

    /// <summary>The boxes of each of his poses, by the pose's picture.</summary>
    public Dictionary<string, List<Box>> PoseBoxes { get; set; } = [];

    /// <summary>The bounds of his flight, by their edges.</summary>
    public EdgesData FlightBounds { get; set; } = new();

    /// <summary>His colours as he shows himself.</summary>
    public RidleyColoursData Colours { get; set; } = new();

    /// <summary>The bands of his health, or aboard Ceres of the hits he has taken.</summary>
    public List<RidleyBandData> HealthBands { get; set; } = [];

    /// <summary>In Norfair, the colours of his arena.</summary>
    public RidleyArenaData? ArenaColours { get; set; }

    /// <summary>Where his death's explosions are shown, from his place.</summary>
    public List<Point>? DeathExplosions { get; set; }

    /// <summary>The pieces of his breakup.</summary>
    public List<RidleyPieceData>? Breakup { get; set; }

    /// <summary>In Norfair, what his death scatters.</summary>
    public DropTableData? ScatteredDrops { get; set; }

    /// <summary>In Norfair, what the pieces of his breakup leave; nothing when not given.</summary>
    public DropTableData? PieceDrops { get; set; }

    /// <summary>In Norfair, where what his death leaves is scattered.</summary>
    public ScatterData? DropScatter { get; set; }
}
