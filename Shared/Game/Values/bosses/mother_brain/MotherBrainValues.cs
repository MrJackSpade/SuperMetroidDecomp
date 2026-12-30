namespace Rebirth.Values.Game;

/// <summary>What the data file of a mother brain gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainValues : EnemyValues
{
    /// <summary>Her health in the tank.</summary>
    public int FirstPhaseHealth { get; set; } = 3000;

    /// <summary>Her health once she has her body.</summary>
    public int SecondPhaseHealth { get; set; } = 18000;

    /// <summary>Her health once she has come back to life.</summary>
    public int ThirdPhaseHealth { get; set; } = 36000;

    /// <summary>At or above this health, with her body, she mostly walks and only now and then attacks.</summary>
    public int FullStrengthHealth { get; set; } = 4500;

    /// <summary>The sound of one of her blasts, by name.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>
    /// The effects she leaves, by the data files of their timelines: small dust, a small blast, smoke, a big blast.
    /// </summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of a small blast.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of smoke.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>The effect of a big blast.</summary>
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>The effect of the bigger dust her rising throws up as often as not.</summary>
    public string BigDustEffect { get; set; } = "";

    /// <summary>How many updates each step of a change of her colours takes when she seems to die.</summary>
    public int FakeDeathGreyStepUpdates { get; set; } = 9;

    /// <summary>How many updates each step of her colours coming back takes.</summary>
    public int FromGreyStepUpdates { get; set; } = 5;

    /// <summary>The sound of the dust of her rising, by name.</summary>
    public string AscentDustSound { get; set; } = "";

    /// <summary>The sound of her great beam while it fires, by name.</summary>
    public string RainbowBeamSound { get; set; } = "";

    /// <summary>The sound that takes the place of her great beam's when it stops.</summary>
    public string RainbowBeamStopSound { get; set; } = "";

    /// <summary>The sound that takes the place of her gathering her beam when she has gathered it.</summary>
    public string ChargeStopSound { get; set; } = "";

    /// <summary>Her cry as she attacks the giant Metroid.</summary>
    public string AttackCrySound { get; set; } = "";

    /// <summary>With at least this much energy Samus can get up after the beam.</summary>
    public int SamusStandsEnergy { get; set; } = 700;

    /// <summary>
    /// With less than this much energy after the beam, she is finished off rather than fired on again.
    /// </summary>
    public int FinishOffEnergy { get; set; } = 400;

    /// <summary>How many updates each step of her colours takes as she is drained grey and as she comes back.</summary>
    public int DrainedGreyStepUpdates { get; set; } = 17;

    /// <summary>The sound of the beam from her hand.</summary>
    public string HandBeamSound { get; set; } = "";

    /// <summary>The sound of the laser from her eye.</summary>
    public string LaserSound { get; set; } = "";

    /// <summary>The sound of her gathering her great beam.</summary>
    public string ChargeSound { get; set; } = "";

    /// <summary>The effect of the little breath at her mouth, by the data file of its timeline.</summary>
    public string SmallBreathEffect { get; set; } = "";

    /// <summary>The effect of the big breath at her mouth.</summary>
    public string BigBreathEffect { get; set; } = "";

    /// <summary>The effect of the dust her corpse crumbles into.</summary>
    public string CorpseDustEffect { get; set; } = "";

    /// <summary>The sound of her corpse crumbling.</summary>
    public string CorpseDustSound { get; set; } = "";

    /// <summary>The effect that shows a piece thrown from the way out.</summary>
    public string DoorFragmentEffect { get; set; } = "";
    /// <summary>The boxes each part of her touches with, by the part, each by its edges.</summary>
    public Dictionary<string, List<EdgesData>> Contacts { get; set; } = [];

    /// <summary>The shapes of her colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> Shapes { get; set; } = [];

    /// <summary>Her colours as her fight changes them.</summary>
    public MotherBrainColoursData Colours { get; set; } = new();

    /// <summary>The lights of her room.</summary>
    public MotherBrainLightsData RoomLights { get; set; } = new();

    /// <summary>The rise and drain of her room's liquid.</summary>
    public LiquidMotionsData Liquid { get; set; } = new();

    /// <summary>The drops of her room's tubes as she seems to die.</summary>
    public List<TubeDropData> TubeDrops { get; set; } = [];

    /// <summary>Where the explosions of her seeming death are shown.</summary>
    public List<Point> FakeDeathExplosions { get; set; } = [];

    /// <summary>Where the dust of her ascent is shown.</summary>
    public List<Point> AscentDust { get; set; } = [];

    /// <summary>Where the dust of the sealed wall is shown.</summary>
    public List<Point> SealedWallDust { get; set; } = [];

    /// <summary>The patches of the sealed wall.</summary>
    public List<string> SealedWallPatches { get; set; } = [];

    /// <summary>The patches of the mural.</summary>
    public List<string> MuralPatches { get; set; } = [];

    /// <summary>The patch of the ceiling.</summary>
    public string CeilingPatch { get; set; } = "";

    /// <summary>The flash of her room as she seems to die.</summary>
    public MotherBrainFlashData RoomFlash { get; set; } = new();

    /// <summary>Where the explosions of her rainbow beam are shown, from her place.</summary>
    public List<Point> RainbowExplosions { get; set; } = [];

    /// <summary>The groups of four places the explosions of her death are shown at, from her place.</summary>
    public List<List<Point>> DeathExplosions { get; set; } = [];

    /// <summary>Where the dust of the escape door is shown.</summary>
    public List<Point> EscapeDoorDust { get; set; } = [];

    /// <summary>The fragments of the escape door.</summary>
    public List<DoorFragmentData> EscapeDoorFragments { get; set; } = [];

    /// <summary>The change of the escape door.</summary>
    public PatchSequenceData EscapeDoorChange { get; set; } = new();

    /// <summary>How far along the lower part of her neck each of its three joints lies from her shoulder, in pixels.</summary>
    public int[] NeckLowerLengths { get; set; } = [];

    /// <summary>How far along the upper part of her neck each of its two joints lies from the lower part's end, in pixels.</summary>
    public int[] NeckUpperLengths { get; set; } = [];

    /// <summary>How fast her neck turns before anything sets it, and after her laser.</summary>
    public int NeckSteady { get; set; }

    /// <summary>Where her mouth is from her head: where her rings leave her.</summary>
    public Point MouthFromHead { get; set; } = new();

    /// <summary>How many updates pass from one blast of her seeming death to the next.</summary>
    public int FakeDeathBlastEvery { get; set; }

    /// <summary>How many updates pass from one blast along her great beam to the next.</summary>
    public int BeamBlastEvery { get; set; }

    /// <summary>How far along the great beam from her mouth the lamps that throw its light stand, in pixels.</summary>
    public float[] BeamLampsAt { get; set; } = [];

    /// <summary>How strong each of the great beam's lamps is, at the full share of light given.</summary>
    public float BeamLampEnergy { get; set; }

    /// <summary>How much of what lies behind the great beam its colour covers, of 1.</summary>
    public float BeamCovers { get; set; }

    /// <summary>The narrowest a lamp of the great beam's light is spread, in pixels across, where the beam is no wider than a line.</summary>
    public float BeamNarrowestLamp { get; set; }

    /// <summary>How far past the great beam's own width its light is thrown, as a share of that width.</summary>
    public float BeamLightThrow { get; set; }

    /// <summary>How many updates a piece of the way out flies before it ends in dust.</summary>
    public int FragmentFlightUpdates { get; set; }

    /// <summary>How fast her neck turns at its slowest, in 256ths of a step of angle an update, as all its speeds are.</summary>
    public int NeckSlow { get; set; } = 64;

    /// <summary>How fast her neck turns as she rises.</summary>
    public int NeckRising { get; set; } = 80;

    /// <summary>How fast her neck turns when it turns quickly.</summary>
    public int NeckQuick { get; set; } = 512;

    /// <summary>How fast her neck turns when it turns fast.</summary>
    public int NeckFast { get; set; } = 1280;

    /// <summary>How fast her neck turns as she is taken aback.</summary>
    public int NeckTakenAback { get; set; } = 1792;

    /// <summary>How fast her neck turns as her head recoils.</summary>
    public int NeckRecoil { get; set; } = 2304;

    /// <summary>The speed of her neck's turning from which her drool is that of her dying.</summary>
    public int NeckDyingDrool { get; set; } = 128;

    /// <summary>The points of her mouth her drool hangs from, from her head, taken in turn; at least one.</summary>
    public List<Point> DroolMouthPoints { get; set; } = [];

    /// <summary>How fast her neck turns as it bobs in her last form.</summary>
    public int NeckBobbing { get; set; } = 128;

    /// <summary>How many times in one update her brain's timelines may start one another before that is taken for a mistake in them.</summary>
    public int MostBrainSwitches { get; set; } = 16;

    /// <summary>The stages of her stagger as the Metroid drains her, in order: each speed forward and then back, slower and slower.</summary>
    public List<MotherBrainStaggerData> Staggers { get; set; } = [];

    /// <summary>How far across the room Samus is thrown to and held by the great beam, in pixels.</summary>
    public int BeamWallX { get; set; } = 235;

    /// <summary>The highest the great beam holds Samus, in the room's pixels.</summary>
    public int BeamCeiling { get; set; } = 48;

    /// <summary>The lowest the great beam holds Samus, in the room's pixels.</summary>
    public int BeamFloor { get; set; } = 192;

    /// <summary>The height the great beam draws Samus toward, in the room's pixels.</summary>
    public int BeamMiddleY { get; set; } = 124;

    /// <summary>The narrowest the great beam gets, in halves of a step of angle.</summary>
    public int BeamNarrowest { get; set; } = 4;

    /// <summary>The widest the great beam gets, in halves of a step of angle.</summary>
    public int BeamWidest { get; set; } = 24;

    /// <summary>How fast the great beam widens, in halves of a step of angle an update.</summary>
    public int BeamWidening { get; set; } = 3;

    /// <summary>How far below a pipe from the top its dust shows as it starts to fall, in pixels.</summary>
    public int TopTubeDustBelow { get; set; } = 8;

    /// <summary>How far from a falling pipe's middle each puff of its dust is left, in pixels right, the places taken in turn.</summary>
    public int[] TubeSmokeAcross { get; set; } = [];

    /// <summary>What a shot of the hyper beam costs her advance.</summary>
    public int HyperBeamCost { get; set; } = 266;

    /// <summary>How many rows of her corpse crumble away.</summary>
    public int CorpseRows { get; set; } = 48;

    /// <summary>What a shot at her head that is no missile takes off her advance.</summary>
    public int ShotWalkCost { get; set; } = 256;

    /// <summary>How hard a footfall of hers shakes the room.</summary>
    public int FootfallShakeStrength { get; set; } = 1;

    /// <summary>How many updates a footfall of hers shakes the room.</summary>
    public int FootfallShakeUpdates { get; set; } = 4;

    /// <summary>How far across the room Samus must have come short of for her to seem to die, in pixels.</summary>
    public int FakeDeathSamusX { get; set; } = 236;

    /// <summary>Where her head is, from the last joint of her neck.</summary>
    public Point HeadFromNeck { get; set; } = new();

    /// <summary>Where her breath is left, from her head.</summary>
    public Point BreathFromHead { get; set; } = new();

    /// <summary>The angle the lower part of her neck bobs down to, in steps of angle.</summary>
    public int NeckLowerBobLowest { get; set; } = 40;

    /// <summary>The angle the lower part of her neck bobs up to, in steps of angle.</summary>
    public int NeckLowerBobHighest { get; set; } = 144;

    /// <summary>The angle the lower part of her neck is lowered to, in steps of angle.</summary>
    public int NeckLowerLowered { get; set; } = 48;

    /// <summary>The angle the lower part of her neck is raised to, in steps of angle.</summary>
    public int NeckLowerRaised { get; set; } = 144;

    /// <summary>How far down the room her head must be for the lower part of her neck to bob up, in pixels.</summary>
    public int NeckBobCeiling { get; set; } = 60;

    /// <summary>How far past the lower part of her neck the upper part turns up at most, in steps of angle.</summary>
    public int NeckUpperLead { get; set; } = 8;

    /// <summary>The angle the upper part of her neck bobs down to, in steps of angle.</summary>
    public int NeckUpperBobLowest { get; set; } = 32;

    /// <summary>The angle the upper part of her neck is lowered to, in steps of angle.</summary>
    public int NeckUpperLowered { get; set; } = 32;

    /// <summary>How far below her head the height lies that is measured against Samus, in pixels.</summary>
    public int HeadLevelBelow { get; set; } = 4;

    /// <summary>Where her neck begins, from her body.</summary>
    public Point ShoulderFromBody { get; set; } = new();

    /// <summary>How far down the room Samus must be short of for a push to turn her rise back, in pixels.</summary>
    public int PushTurnsBackAbove { get; set; } = 192;

    /// <summary>How far right of her body its front is, past which her push hurts, in pixels.</summary>
    public int BodyFrontAcross { get; set; } = 24;

    /// <summary>How many updates she stretches her neck before her head bobs.</summary>
    public int StretchUpdates { get; set; } = 257;

    /// <summary>How many updates her head bobs before she fights.</summary>
    public int StretchBobUpdates { get; set; } = 65;

    /// <summary>How many updates pass from her firing the laser until her head bobs again.</summary>
    public int LaserFiredUpdates { get; set; } = 17;

    /// <summary>How many updates she rests after an attack.</summary>
    public int AttackRestUpdates { get; set; } = 64;

    /// <summary>How many updates she waits once she has begun to throw a bomb.</summary>
    public int BombThrownUpdates { get; set; } = 45;

    /// <summary>How many updates her head swings toward Samus before the laser.</summary>
    public int LaserAimUpdates { get; set; } = 5;

    /// <summary>At full strength she attacks when the number drawn, of 65536, is under this, and paces otherwise.</summary>
    public int FullStrengthAttackChance { get; set; } = 4096;

    /// <summary>Worn down she paces when the number drawn, of 65536, is under this.</summary>
    public int WornPaceChance { get; set; } = 8192;

    /// <summary>Worn down she attacks when the number drawn, of 65536, is this or more; between the two she fires from her hand.</summary>
    public int WornAttackChance { get; set; } = 40960;

    /// <summary>What her advance begins again at once it is spent.</summary>
    public int WalkCreditStart { get; set; } = 1;

    /// <summary>How far across the room she must be to step back, in pixels.</summary>
    public int BackWallX { get; set; } = 48;

    /// <summary>What each turn of thought earns her toward a step forward.</summary>
    public int PaceCredit { get; set; } = 6;

    /// <summary>What her advance must reach for her to step forward.</summary>
    public int WalkCreditForStep { get; set; } = 256;

    /// <summary>She steps forward unearned when the number drawn, of 4096, is this or more.</summary>
    public int PaceStepChance { get; set; } = 4032;

    /// <summary>What a step forward leaves of her advance.</summary>
    public int WalkCreditAfterStep { get; set; } = 128;

    /// <summary>How far across the room she comes forward at most, in pixels.</summary>
    public int FrontWallX { get; set; } = 128;

    /// <summary>With Samus in the air she fires rings when the number drawn, of 256, is this or more, and the laser otherwise.</summary>
    public int AirborneRingsChance { get; set; } = 128;

    /// <summary>With Samus on the ground she throws a bomb when the number drawn, of 256, is this or more and none of hers is bouncing.</summary>
    public int BombChance { get; set; } = 128;

    /// <summary>How near her head's height Samus must be to count as level with it, in pixels.</summary>
    public int LevelWithin { get; set; } = 32;

    /// <summary>Level with Samus she does nothing when the number drawn, of 256, is under this.</summary>
    public int LevelNeutralChance { get; set; } = 16;

    /// <summary>Level with Samus she fires rings when the number drawn, of 256, is under this.</summary>
    public int LevelRingsChance { get; set; } = 32;

    /// <summary>Level with Samus she fires the laser when the number drawn, of 256, is under this, and throws a bomb otherwise.</summary>
    public int LevelLaserChance { get; set; } = 208;

    /// <summary>How much of the number drawn, of 256, each of her four attacks takes when Samus is not level with her.</summary>
    public int EvenChoiceSpan { get; set; } = 64;

    /// <summary>Before a bomb she backs off when the number drawn, of 65536, is under this.</summary>
    public int BombBackOffChance { get; set; } = 65408;

    /// <summary>Before a bomb she backs off the shorter way when the number drawn, of 65536, is under this.</summary>
    public int BombShortBackOffChance { get; set; } = 24576;

    /// <summary>How far across the room she backs off to the shorter way, in pixels.</summary>
    public int BombShortBackOffX { get; set; } = 96;

    /// <summary>How far across the room she backs off to the longer way, in pixels.</summary>
    public int BombLongBackOffX { get; set; } = 64;

    /// <summary>How far across the room the back of it is, which she backs off to, in pixels.</summary>
    public int BackOfRoomX { get; set; } = 40;

    /// <summary>Where the beam from her hand begins, from her body.</summary>
    public Point HandFromBody { get; set; } = new();

    /// <summary>How far down the room a piece of her hand's beam must lie not to blow up, in pixels.</summary>
    public int HandBeamTop { get; set; } = 34;

    /// <summary>How far down the room a piece of her hand's beam blows up from, in pixels.</summary>
    public int HandBeamFloor { get; set; } = 206;

    /// <summary>How far across the room a piece of her hand's beam must lie not to blow up, in pixels.</summary>
    public int HandBeamLeft { get; set; } = 2;

    /// <summary>How far across the room a piece of her hand's beam blows up from, in pixels.</summary>
    public int HandBeamRight { get; set; } = 238;

    /// <summary>How hard a piece of her hand's beam that blows up shakes the room.</summary>
    public int HandBeamBurstShakeStrength { get; set; } = 2;

    /// <summary>How many updates a piece of her hand's beam that blows up shakes the room.</summary>
    public int HandBeamBurstShakeUpdates { get; set; } = 10;

    /// <summary>How many updates her brain shakes when her fight has it shake.</summary>
    public int BrainShakeUpdates { get; set; } = 50;

    /// <summary>Where her eye is, from her head: her laser leaves it and her great beam is aimed from it.</summary>
    public Point EyeFromHead { get; set; } = new();

    /// <summary>Where a bomb leaves her, from her head.</summary>
    public Point BombFromHead { get; set; } = new();

    /// <summary>The speed across a bomb is thrown with, in pixels an update.</summary>
    public Pixels BombThrowAcross { get; set; }

    /// <summary>The speed down a bomb is thrown with, in pixels an update.</summary>
    public Pixels BombThrowDown { get; set; }

    /// <summary>She holds her look a while before the next when the number drawn, of 16, is under this.</summary>
    public int HoldLookChance { get; set; } = 15;

    /// <summary>Her damaged head holds its look when the number drawn, of 4096, is under this.</summary>
    public int LateHoldLookChance { get; set; } = 3776;

    /// <summary>Dying she drools again when the number drawn, of 4096, is this or more.</summary>
    public int DroolAgainChance { get; set; } = 4064;

    /// <summary>The lowest angle she turns her rings to, in 256ths of a turn from straight down toward the right.</summary>
    public int RingAimLowest { get; set; } = 16;

    /// <summary>The highest angle she turns her rings to, short of which an aim is kept as it is.</summary>
    public int RingAimHighest { get; set; } = 72;

    /// <summary>The angle short of which an aim past the highest is taken as the highest; any other is taken as the lowest.</summary>
    public int RingAimBehind { get; set; } = 192;

    /// <summary>How many updates pass from the wall shutting behind Samus until she is held still.</summary>
    public int SealedPauseUpdates { get; set; } = 65;

    /// <summary>How many updates Samus is held still before the music stops.</summary>
    public int LockedPauseUpdates { get; set; } = 33;

    /// <summary>How many updates pass from the music stopping until Samus is let go.</summary>
    public int MusicPauseUpdates { get; set; } = 13;

    /// <summary>How many updates pass from Samus being let go until the room flashes.</summary>
    public int UnlockedPauseUpdates { get; set; } = 9;

    /// <summary>A blast of her seeming death is only smoke when the number drawn, of 65536, is under this.</summary>
    public int FakeDeathSmokeChance { get; set; } = 16384;

    /// <summary>The speed down a falling pipe of her tank gains each update, in pixels an update.</summary>
    public Pixels TubeGravity { get; set; }

    /// <summary>How far down the room the pipe that carries her brain is no longer shown from, in pixels.</summary>
    public int MainTubeHiddenBelow { get; set; } = 244;

    /// <summary>How far above the pipe that carries it her brain rides, in pixels.</summary>
    public int BrainAboveMainTube { get; set; } = 56;

    /// <summary>How far down the room her brain rests on the floor, in pixels.</summary>
    public int BrainFloor { get; set; } = 196;

    /// <summary>How many updates pass between the puffs of dust a falling pipe trails.</summary>
    public int TubeSmokeEvery { get; set; } = 9;

    /// <summary>How far down the room the dust a falling pipe trails is left, in pixels.</summary>
    public int TubeSmokeY { get; set; } = 208;

    /// <summary>How hard her brain's landing shakes the room.</summary>
    public int BrainLandsShakeStrength { get; set; } = 3;

    /// <summary>How many updates her brain's landing shakes the room.</summary>
    public int BrainLandsShakeUpdates { get; set; } = 32;

    /// <summary>The angle of the lower part of her neck as her brain lands, in steps of angle.</summary>
    public int LandedLowerNeck { get; set; } = 72;

    /// <summary>The angle of the upper part of her neck as her brain lands, in steps of angle.</summary>
    public int LandedUpperNeck { get; set; } = 80;

    /// <summary>How many rows of the wall behind her show through each update.</summary>
    public int MuralRowsAnUpdate { get; set; } = 2;

    /// <summary>How many updates nothing stirs once her brain is set on her neck.</summary>
    public int SuspenseUpdates { get; set; } = 129;

    /// <summary>How many updates more pass before her brain shows as a whole head.</summary>
    public int BeforeHeadShowsUpdates { get; set; } = 33;

    /// <summary>How many updates pass from her head showing until the long pause before she rises.</summary>
    public int HeadShownUpdates { get; set; } = 12;

    /// <summary>How many updates the long pause before she rises lasts.</summary>
    public int BeforeRisingUpdates { get; set; } = 257;

    /// <summary>How hard her rising shakes the room.</summary>
    public int RisingShakeStrength { get; set; } = 1;

    /// <summary>How many updates her rising shakes the room at most.</summary>
    public int RisingShakeUpdates { get; set; } = 256;

    /// <summary>How many updates pass between the steps of her rising.</summary>
    public int RiseEvery { get; set; } = 4;

    /// <summary>How far she rises at each step of it, in pixels.</summary>
    public int RiseStep { get; set; } = 2;

    /// <summary>How many updates she waits, her colours back, before she stretches.</summary>
    public int RisenPauseUpdates { get; set; } = 24;

    /// <summary>The most volleys at the Metroid she counts.</summary>
    public int MostBabyAttacksCounted { get; set; } = 12;

    /// <summary>The count of volleys at the Metroid at which she gives no cry.</summary>
    public int SilentBabyAttack { get; set; } = 11;

    /// <summary>How many updates her head bobs before she gathers her great beam.</summary>
    public int BeamBobUpdates { get; set; } = 257;

    /// <summary>How many updates her great beam gathers, her head drawn back.</summary>
    public int BeamChargeUpdates { get; set; } = 257;

    /// <summary>How many updates at least Samus cannot fire as the great beam is about to fire, and again as it lets her go.</summary>
    public int BeamWeaponsWait { get; set; } = 8;

    /// <summary>How many updates she aims her great beam before it fires.</summary>
    public int BeamAimUpdates { get; set; } = 17;

    /// <summary>How hard the room shakes as the great beam pins Samus to the wall.</summary>
    public int PinnedShakeStrength { get; set; } = 3;

    /// <summary>How many updates the room shakes as the great beam pins Samus to the wall.</summary>
    public int PinnedShakeUpdates { get; set; } = 8;

    /// <summary>How many updates the great beam drains Samus at the wall.</summary>
    public int BeamDrainUpdates { get; set; } = 300;

    /// <summary>How hard the room shakes while the great beam drains Samus.</summary>
    public int BeamDrainShakeStrength { get; set; } = 3;

    /// <summary>How many updates the room shakes while the great beam drains Samus.</summary>
    public int BeamDrainShakeUpdates { get; set; } = 299;

    /// <summary>How fast the great beam draws Samus toward its middle height as it drains her, in pixels an update.</summary>
    public Pixels BeamDrift { get; set; }

    /// <summary>The speed across Samus drops from the wall with as the great beam lets her go, in pixels an update; left, being less than nothing.</summary>
    public Pixels BeamLetGoAcross { get; set; }

    /// <summary>How many updates pass from Samus landing until she decides what comes next.</summary>
    public int AfterBeamUpdates { get; set; } = 129;

    /// <summary>How far forward she comes to finish Samus off, in pixels.</summary>
    public int FinishOffStep { get; set; } = 16;

    /// <summary>How fast the great beam throws Samus toward the wall, in pixels an update.</summary>
    public Pixels BeamPush { get; set; }

    /// <summary>The energy the great beam takes from Samus each update.</summary>
    public int BeamDrain { get; set; } = 2;

    /// <summary>The energy the great beam takes each update from a Samus protected from it.</summary>
    public int BeamDrainProtected { get; set; } = 1;

    /// <summary>How many of the enemies' turns pass between the missiles the great beam takes.</summary>
    public int BeamMissilesEvery { get; set; } = 4;

    /// <summary>The speed across Samus loses each update as she drops from the wall, in pixels an update.</summary>
    public Pixels BeamFallDrag { get; set; }

    /// <summary>The speed down Samus gains each update as she drops from the wall, in pixels an update.</summary>
    public Pixels BeamFallGravity { get; set; }

    /// <summary>Where the great beam is drawn from, from her head.</summary>
    public Point BeamMouthFromHead { get; set; } = new();

    /// <summary>How far the great beam is drawn out, in pixels.</summary>
    public int BeamLength { get; set; } = 512;

    /// <summary>How many colours of the rainbow the great beam is drawn in, in turn.</summary>
    public int BeamColours { get; set; } = 12;

    /// <summary>How many updates she stands bursting at the back of the room.</summary>
    public int DeathBurstingUpdates { get; set; } = 129;

    /// <summary>How far across the room she stumbles forward to as she dies, in pixels.</summary>
    public int DeathStumbleX { get; set; } = 96;

    /// <summary>How many updates her head hangs before her brain comes away.</summary>
    public int HeadHangsUpdates { get; set; } = 33;

    /// <summary>How many updates each step of her dying body's fade takes.</summary>
    public int DeathFadeStepUpdates { get; set; } = 17;

    /// <summary>How many updates the last bursts go off once her body is gone.</summary>
    public int LastBurstsUpdates { get; set; } = 17;

    /// <summary>The speed down her brain gains each update as it drops, in pixels an update.</summary>
    public Pixels BrainFallGravity { get; set; }

    /// <summary>How hard her brain's drop to the floor shakes the room.</summary>
    public int BrainDropsShakeStrength { get; set; } = 1;

    /// <summary>How many updates her brain's drop to the floor shakes the room.</summary>
    public int BrainDropsShakeUpdates { get; set; } = 20;

    /// <summary>How many updates her brain takes to come to rest.</summary>
    public int BrainSettlesUpdates { get; set; } = 6;

    /// <summary>How many updates her brain lies still in its own colours.</summary>
    public int BrainLiesUpdates { get; set; } = 33;

    /// <summary>How many updates her corpse lies tipped over before it crumbles.</summary>
    public int CorpseTipsUpdates { get; set; } = 257;

    /// <summary>How many updates pass once her corpse is gone, the escape's music being loaded.</summary>
    public int EscapeMusicPauseUpdates { get; set; } = 21;

    /// <summary>How many updates pass between her later bursts.</summary>
    public int MixedBurstEvery { get; set; } = 9;

    /// <summary>How many updates pass between her early bursts.</summary>
    public int BurstEvery { get; set; } = 17;

    /// <summary>At how many places of a group she bursts early on.</summary>
    public int EarlyBurstPlaces { get; set; } = 2;

    /// <summary>A later burst is a small blast when the number drawn, of 8, is under this.</summary>
    public int BurstBlastChance { get; set; } = 2;

    /// <summary>A later burst is smoke when the number drawn, of 8, is under this, and a big blast otherwise.</summary>
    public int BurstSmokeChance { get; set; } = 7;

    /// <summary>Where the dust of her corpse is left, from her head, before chance moves it right.</summary>
    public Point CorpseDustFromHead { get; set; } = new();

    /// <summary>How many of the enemies' turns pass between the sounds of her corpse crumbling.</summary>
    public int CorpseDustSoundEvery { get; set; } = 8;

    /// <summary>How many updates her head is held back as the Metroid latches on.</summary>
    public int TakenAbackUpdates { get; set; } = 49;

    /// <summary>How many updates she is slumped before she greys.</summary>
    public int SlumpedUpdates { get; set; } = 65;

    /// <summary>How far across the room she staggers forward to, in pixels.</summary>
    public int StaggerForwardX { get; set; } = 72;

    /// <summary>How many updates more pass before the alarm.</summary>
    public int BeforeAlarmUpdates { get; set; } = 7;

    /// <summary>How many updates pass before the alarm begins.</summary>
    public int AlarmStartUpdates { get; set; } = 2;

    /// <summary>How hard the room shakes once the alarm has begun.</summary>
    public int AlarmShakeStrength { get; set; } = 2;

    /// <summary>How many updates dust and blasts go off at the way out before it is blown open.</summary>
    public int EscapeDoorBurstUpdates { get; set; } = 33;

    /// <summary>How many updates pass between the bursts at the way out.</summary>
    public int EscapeDoorBurstEvery { get; set; } = 5;

    /// <summary>A burst at the way out is only smoke when the number drawn, of 65536, is under this.</summary>
    public int EscapeDoorSmokeChance { get; set; } = 16384;

    /// <summary>The speed across a piece of the way out loses each update, in pixels an update.</summary>
    public Pixels FragmentDrag { get; set; }

    /// <summary>The speed down a piece of the way out gains each update, in pixels an update.</summary>
    public Pixels FragmentGravity { get; set; }

    /// <summary>How far above where a piece of the way out ends its dust is left, in pixels.</summary>
    public int FragmentDustAbove { get; set; } = 4;

    /// <summary>How fast a piece of the way out flies across as it is blown off, in pixels an update.</summary>
    public int FragmentSpeedAcross { get; set; } = 5;

    /// <summary>How many updates she looks on, on her feet, before she stretches.</summary>
    public int AdmireUpdates { get; set; } = 17;

    /// <summary>How many updates she stretches before she gathers her last beam.</summary>
    public int LastStretchUpdates { get; set; } = 257;

    /// <summary>How many updates pass from her gathering her last beam until the giant Metroid comes.</summary>
    public int BeforeBabyUpdates { get; set; } = 4;

    /// <summary>How many updates her last beam gathers.</summary>
    public int LastBeamChargeUpdates { get; set; } = 257;

    /// <summary>How many rings must nearly kill Samus for her to stop toying with her.</summary>
    public int ToyRings { get; set; } = 4;

    /// <summary>The energy over what her shots would take that Samus must keep for her to go on toying.</summary>
    public int ToyEnergyMargin { get; set; } = 20;

    /// <summary>Toying with Samus she only watches when the number drawn, of 4096, is under this.</summary>
    public int ToyWatchChance { get; set; } = 4000;

    /// <summary>How many updates pass between the times she may change how she stands as she watches.</summary>
    public int PostureEvery { get; set; } = 32;

    /// <summary>Toying with Samus she spits a bomb and not rings when the number drawn, of 4096, is this or more.</summary>
    public int ToyBombChance { get; set; } = 4080;

    /// <summary>She keeps how she stands when the number drawn, of 256, is under this.</summary>
    public int PostureKeptChance { get; set; } = 192;

    /// <summary>How many updates she pauses, the Metroid dead, before she fights on.</summary>
    public int LastFormPauseUpdates { get; set; } = 33;

    /// <summary>How far back each of her retreats in her last form takes her, in pixels.</summary>
    public int LastFormRetreat { get; set; } = 14;

    /// <summary>In her last form she attacks when the number drawn, of 65536, is this or more.</summary>
    public int LastFormAttackChance { get; set; } = 32768;

    /// <summary>In her last form her attack is a bomb when the number drawn, of 256, is under this, and rings otherwise.</summary>
    public int LastFormBombChance { get; set; } = 128;

    /// <summary>How many updates she rests after an attack in her last form.</summary>
    public int LastFormRestUpdates { get; set; } = 65;

    /// <summary>What each update earns her toward a step forward in her last form.</summary>
    public int LastFormCredit { get; set; } = 32;

    /// <summary>How far forward a step in her last form is to take her at least, in pixels.</summary>
    public int LastFormAdvance { get; set; } = 1;

    /// <summary>What her advance begins again at after her retreat in her last form.</summary>
    public int WalkCreditAfterRetreat { get; set; } = 64;

    /// <summary>How many updates her head swings down again after the hyper beam threw it back.</summary>
    public int RecoilRecoveryUpdates { get; set; } = 17;

    /// <summary>How many updates the hyper beam throws her head back.</summary>
    public int RecoilUpdates { get; set; } = 12;

    /// <summary>How many updates she stands grey and lifeless.</summary>
    public int LifelessUpdates { get; set; } = 769;

    /// <summary>How many updates she breathes again before her colours begin to come back.</summary>
    public int BeforeColoursReturnUpdates { get; set; } = 225;

    /// <summary>How many updates her head swings down as she wakes.</summary>
    public int WakingUpdates { get; set; } = 17;

    /// <summary>How many updates she stretches once awake.</summary>
    public int WakeStretchUpdates { get; set; } = 129;

    /// <summary>How far across the room she walks up to the Metroid and Samus, in pixels.</summary>
    public int BabyApproachX { get; set; } = 80;

    /// <summary>She fires a volley at the Metroid when the number drawn, of 65536, is this or more.</summary>
    public int BabyAttackChance { get; set; } = 32768;

    /// <summary>How many updates she rests after a volley at the Metroid.</summary>
    public int BabyAttackRestUpdates { get; set; } = 65;

    /// <summary>How far across the room she backs off to for her last volley at the Metroid, in pixels.</summary>
    public int LastBabyAttackX { get; set; } = 64;

    /// <summary>How far back she stumbles as the Metroid flies into her face, in pixels.</summary>
    public int StumbleBack { get; set; } = 1;
}
