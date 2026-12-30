namespace Rebirth.Values.Game;

/// <summary>What the data file of a torizo gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class TorizoValues : EnemyValues
{
    /// <summary>The timeline it starts on.</summary>
    public string StartTimeline { get; set; } = "";

    /// <summary>The timeline of its waking.</summary>
    public string AwakeningTimeline { get; set; } = "";

    /// <summary>The look its body starts with.</summary>
    public string StartLook { get; set; } = "";

    /// <summary>The colouring it starts with, by name.</summary>
    public string StartColouring { get; set; } = "";

    /// <summary>Below this health it drools, and Bomb Torizo's gut blows up.</summary>
    public int GutHealth { get; set; } = 350;

    /// <summary>Below this health Bomb Torizo's face blows up.</summary>
    public int FaceHealth { get; set; } = 100;

    /// <summary>With fewer missiles than this, Samus always gets its first attack.</summary>
    public int FirstAttackMissiles { get; set; } = 5;

    /// <summary>How many updates it walks on with Samus behind it before it turns.</summary>
    public int TurnDelay { get; set; } = 72;

    /// <summary>How many orbs it spews at a time.</summary>
    public int OrbsPerBurst { get; set; } = 3;

    /// <summary>The speed across of an orb as it is spewed, before chance has its say, as a number of pixels.</summary>
    public double OrbSpeedAcross { get; set; } = 1.5625;

    /// <summary>The upward speed of an orb as it is spewed, before chance has its say.</summary>
    public double OrbSpeedUp { get; set; } = 1.625;

    /// <summary>How near in front Samus must be for it to jump back, in pixels.</summary>
    public int CloseInFront { get; set; } = 32;

    /// <summary>How near behind Samus must be for Bomb Torizo to swipe, in pixels.</summary>
    public int CloseBehind { get; set; } = 56;

    /// <summary>At this health or less the golden one may let out its eggs.</summary>
    public int EggsHealth { get; set; } = 1928;

    /// <summary>Above this health the golden one staggers when stunned.</summary>
    public int StaggerHealth { get; set; } = 10800;

    /// <summary>
    /// How long Samus must have been in the space jump's spin, in updates, for the golden one to leap at her whatever
    /// she does.
    /// </summary>
    public int SpaceJumpUpdates { get; set; } = 360;

    /// <summary>How many steps the golden one takes before it jumps back wherever Samus is.</summary>
    public int RepeatedJumpSteps { get; set; } = 8;

    /// <summary>
    /// The last value of the fades' shared count at which a step of its body's fade counts as one: the step after
    /// completes a fade by that count, whatever its own steps show. Its fade's colours move in as many parts, one
    /// for each of its own steps after its first.
    /// </summary>
    public int SharedFadeLastStep { get; set; } = 13;

    /// <summary>The farthest down it ever feels for the ground as it walks, in pixels.</summary>
    public int FarthestGroundReach { get; set; } = 15;

    /// <summary>How far down it feels for the ground before it has taken a step, and as it begins to fall, in pixels.</summary>
    public int StandingGroundReach { get; set; }

    /// <summary>The speed down it presses on the ground with at rest, in pixels an update.</summary>
    public double RestingFall { get; set; } = 1;

    /// <summary>The speed down it gains each update as it falls, in pixels an update.</summary>
    public double StatueGravity { get; set; } = 0.15625;

    /// <summary>The speed down it gains each update of a leap, in pixels an update.</summary>
    public double LeapGravity { get; set; } = 0.15625;

    /// <summary>How hard the room shakes when it lands.</summary>
    public int LandingShakeStrength { get; set; } = 2;

    /// <summary>How many updates the room shakes when it lands.</summary>
    public int LandingShakeUpdates { get; set; } = 32;

    /// <summary>Where the dust of its landing is left by its right foot, from its place, in pixels; as far the other way across by its left.</summary>
    public Point LandingDustOffset { get; set; } = new();

    /// <summary>How many updates each explosion of its death flashes it.</summary>
    public int DeathExplosionFlash { get; set; } = 1;

    /// <summary>Where an orb leaves it, from its place as it faces right, in pixels; as far the other way across as it faces left.</summary>
    public Point OrbFrom { get; set; } = new();

    /// <summary>Where the higher of its sonic booms leaves it, from its place as it faces right, in pixels.</summary>
    public Point SonicBoomFromHigh { get; set; } = new();

    /// <summary>Where the lower of its sonic booms leaves it, from its place as it faces right, in pixels.</summary>
    public Point SonicBoomFromLow { get; set; } = new();

    /// <summary>How fast across it jumps back, in pixels an update.</summary>
    public int JumpBackSpeedAcross { get; set; } = 3;

    /// <summary>The speed down its jump back begins with, as a number of pixels an update; less than nothing, as it rises.</summary>
    public double JumpBackFall { get; set; } = -4.5;

    /// <summary>Where its mouth is, which it drools from, from its place as it faces right, in pixels; as far the other way across as it faces left.</summary>
    public Point MouthOffset { get; set; } = new();

    /// <summary>The slowest a drop of its drool starts to fall, in 256ths of a pixel an update, before what chance adds.</summary>
    public int DroolLeastFall { get; set; } = 49;

    /// <summary>The heading a gob from its broken gut flies along as it faces right, in turns of 256 from straight up, before what chance adds; mirrored as it faces left.</summary>
    public int DroolHeading { get; set; } = 32;

    /// <summary>How fast a gob from its broken gut flies, in 256ths of a pixel an update.</summary>
    public int DroolSpeed { get; set; } = 256;

    /// <summary>Where the explosions of Bomb Torizo's gut blowing up are, from its place as it faces right, in pixels.</summary>
    public Point GutExplosionSite { get; set; } = new();

    /// <summary>Where the explosions of Bomb Torizo's face blowing up are, from its place as it faces right, in pixels.</summary>
    public Point FaceExplosionSite { get; set; } = new();

    /// <summary>How many explosions there are as Bomb Torizo's gut or face blows up.</summary>
    public int LowHealthExplosions { get; set; } = 6;

    /// <summary>How many updates those explosions flash it.</summary>
    public int LowHealthExplosionFlash { get; set; } = 40;

    /// <summary>How many gobs Bomb Torizo's gut throws as it blows up.</summary>
    public int GutPieces { get; set; } = 6;

    /// <summary>Where the golden one's egg leaves it, from its place as it faces right, in pixels.</summary>
    public Point EggFrom { get; set; } = new();

    /// <summary>How fast across the golden one's egg leaves it, as a number of pixels an update.</summary>
    public double EggSpeedAcross { get; set; } = 0.5;

    /// <summary>How fast upward the golden one's egg leaves it, as a number of pixels an update.</summary>
    public double EggSpeedUp { get; set; } = 1.5;

    /// <summary>Where the super missile the golden one has caught appears, from its place as it faces right, in pixels.</summary>
    public Point SuperMissileFrom { get; set; } = new();

    /// <summary>Where the golden one's eye beam leaves it, from its place as it faces right, in pixels.</summary>
    public Point EyeBeamFrom { get; set; } = new();

    /// <summary>The heading the golden one's eye beam flies along as it faces right, in turns of 256 from straight up, before what chance adds; mirrored as it faces left.</summary>
    public int EyeBeamHeading { get; set; } = 96;

    /// <summary>The nearest across Samus may be for the golden one to fire its eye beam, in pixels.</summary>
    public int EyeBeamNearest { get; set; } = 32;

    /// <summary>How far across Samus must be nearer than for the golden one to fire its eye beam, in pixels.</summary>
    public int EyeBeamFarthest { get; set; } = 96;

    /// <summary>The nearest across behind it a rolled-up Samus may be for the golden one to sit on her, in pixels.</summary>
    public int SitNearest { get; set; } = 4;

    /// <summary>How far across behind it a rolled-up Samus must be nearer than for the golden one to sit on her, in pixels.</summary>
    public int SitFarthest { get; set; } = 40;

    /// <summary>The nearest across Samus may be for the golden one to leap at her, in pixels.</summary>
    public int LeapNearest { get; set; } = 112;

    /// <summary>How fast across the golden one leaps at her, in pixels an update.</summary>
    public int LeapSpeedAcross { get; set; } = 2;

    /// <summary>The speed down the golden one's leap begins with, as a number of pixels an update; less than nothing, as it rises.</summary>
    public double LeapFall { get; set; } = -5.75;

    /// <summary>The energy the golden one's secret code gives, held and in all.</summary>
    public int CodeEnergy { get; set; } = 700;

    /// <summary>The reserve energy the golden one's secret code gives, held and in all.</summary>
    public int CodeReserveEnergy { get; set; } = 300;

    /// <summary>The missiles the golden one's secret code gives, held and in all.</summary>
    public int CodeMissiles { get; set; } = 100;

    /// <summary>The super missiles the golden one's secret code gives, held and in all.</summary>
    public int CodeSuperMissiles { get; set; } = 20;

    /// <summary>The power bombs the golden one's secret code gives, held and in all.</summary>
    public int CodePowerBombs { get; set; } = 20;

    /// <summary>How many things it drops when it is gone.</summary>
    public int DeathDrops { get; set; } = 16;
    /// <summary>Its colourings, each by its name.</summary>
    public Dictionary<string, ColourChangeData> Colourings { get; set; } = [];

    /// <summary>Its colours from each health down; none when not given.</summary>
    public List<TorizoHealthColouringData>? HealthColourings { get; set; }

    /// <summary>The colours of its belly glowing, each by its name.</summary>
    public Dictionary<string, ColourChangeData> GlowingBellies { get; set; } = [];

    /// <summary>The steps of its belly's glow.</summary>
    public ColourStepsData BellyGlow { get; set; } = new();

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>The box of its body in its fight; none when not given.</summary>
    public Box? FightBody { get; set; }
}
