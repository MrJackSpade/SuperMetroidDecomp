namespace Rebirth.Values.Game;

/// <summary>What the data file of a phantoon gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PhantoonValues : EnemyValues
{
    /// <summary>How many steps a fade in or out takes; it takes one every other update.</summary>
    public int FadeSteps { get; set; } = 12;

    /// <summary>The harm, in one opening of its eye, that makes it shut and go.</summary>
    public int RoundDamage { get; set; } = 300;

    /// <summary>How many things it drops when it dies.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>The effect of a big explosion, by the data file of its timeline.</summary>
    public string BigExplosionEffect { get; set; } = "";

    /// <summary>The effect of a small explosion.</summary>
    public string SmallExplosionEffect { get; set; } = "";

    /// <summary>The sound of a flame, by name.</summary>
    public string FlameSound { get; set; } = "";

    /// <summary>The sound of the spiral of eight flames it throws out as its eye opens, by name.</summary>
    public string SpiralSound { get; set; } = "";

    /// <summary>Its cry when shot, by name.</summary>
    public string ShotCry { get; set; } = "";

    /// <summary>Its cry as it dies.</summary>
    public string DyingCry { get; set; } = "";

    /// <summary>The sound of a wave of its rage.</summary>
    public string RageSound { get; set; } = "";

    /// <summary>The sound of a big explosion on it as it dies.</summary>
    public string BigExplosionSound { get; set; } = "";

    /// <summary>The sound of a small explosion on it as it dies.</summary>
    public string SmallExplosionSound { get; set; } = "";
    /// <summary>Its path, each step a way on a number pad.</summary>
    public string Path { get; set; } = "";

    /// <summary>The place it clears.</summary>
    public Point ClearedPlace { get; set; } = new();

    /// <summary>Its eight rain patterns.</summary>
    public List<PhantoonRainData> RainPatterns { get; set; } = [];

    /// <summary>The sounds of its appearing; at least one.</summary>
    public List<string> AppearSounds { get; set; } = [];

    /// <summary>The bands of its health; at least one.</summary>
    public List<int> HealthBands { get; set; } = [];

    /// <summary>What its death scatters.</summary>
    public DropTableData ScatteredDrops { get; set; } = new();

    /// <summary>Where what its death leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>The steps of the ship's power coming back; at least one.</summary>
    public List<ColourChangeData> PowerOn { get; set; } = [];

    /// <summary>How many steps it takes to come back into view over its rain of flames.</summary>
    public int RainFadeSteps { get; set; } = 1;

    /// <summary>How long it wavers as it first appears, in updates.</summary>
    public int WaverUpdates { get; set; } = 120;

    /// <summary>
    /// How long the wavering then takes to die away, in updates: twelve pixels of it, a quarter of a pixel an update,
    /// and the update that finds it gone.
    /// </summary>
    public int WaverSettlingUpdates { get; set; } = 49;

    /// <summary>
    /// How many 256ths of a turn an update the angle of its body's wave turns: a sine down the screen, as the cartridge
    /// moves the lines of the layer its body is drawn on.
    /// </summary>
    public int WaveTurn { get; set; } = 8;

    /// <summary>
    /// How many lines of the screen one whole wave of its body takes as it appears, as the cartridge moves the lines of
    /// the layer its body is drawn on.
    /// </summary>
    public int AppearingWaveLines { get; set; }

    /// <summary>How many lines of the screen one whole wave takes as it dies.</summary>
    public int DyingWaveLines { get; set; } = 128;

    /// <summary>How wide the wave is at its widest as it appears, in quarters of a pixel.</summary>
    public int AppearingWaveQuarters { get; set; } = 48;

    /// <summary>By how many quarters of a pixel an update the wave grows wider as it dies.</summary>
    public int DyingWaveGrowth { get; set; } = 4;

    /// <summary>How wide the wave grows to as it dies, in quarters of a pixel.</summary>
    public int DyingWaveQuarters { get; set; } = 960;

    /// <summary>Dead, its body breaks up into ever larger blocks before it fades: how many sizes of block.</summary>
    public int DissolveSizes { get; set; } = 16;

    /// <summary>On every how manieth update of the clock its dead body's blocks grow a size.</summary>
    public int DissolveEvery { get; set; } = 16;

    /// <summary>How long after its body is gone the ship's power begins to come back, in updates.</summary>
    public int PowerWaitUpdates { get; set; } = 61;

    /// <summary>On every how manieth update of the clock the ship's power coming back takes a step.</summary>
    public int PowerStepEvery { get; set; } = 4;

    /// <summary>How many updates its eye tracks Samus, open to harm, chance picking one of the eight.</summary>
    public int[] VulnerableWindows { get; set; } = [];

    /// <summary>How many updates its eye stays shut as it drifts, chance picking one of the eight, and the clock one of the first four for its first round.</summary>
    public int[] EyeClosedWaits { get; set; } = [];

    /// <summary>How many updates it stays out of sight before a rain of flames, chance picking one of the eight.</summary>
    public int[] RainHidingWaits { get; set; } = [];

    /// <summary>The bursts of flames it may drop as it drifts, each the updates before each of its flames, chance picking one of the four.</summary>
    public List<List<int>> FlameBursts { get; set; } = [];

    /// <summary>The explosions of its death, in order; the first five come once, and those after them go round three times.</summary>
    public List<PhantoonExplosionData> DeathExplosions { get; set; } = [];

    /// <summary>How far below its middle the middle of the circles its flames turn in is, in pixels.</summary>
    public int FlameCentreDown { get; set; }

    /// <summary>How far below its middle its mouth is, where its flames fall and fan out from, in pixels.</summary>
    public int MouthDown { get; set; }

    /// <summary>How many updates pass, as it comes into its room, before the first flame of its opening ring is lit.</summary>
    public int FirstFlameWait { get; set; }

    /// <summary>How many flames its opening ring has, shared out evenly round the turn.</summary>
    public int RingFlames { get; set; }

    /// <summary>How many updates pass from one flame of its opening ring being lit to the next, and from the last to the ring's hanging.</summary>
    public int RingFlameEvery { get; set; }

    /// <summary>How many updates its opening ring turns and closes in before it fades into sight.</summary>
    public int RingHangUpdates { get; set; }

    /// <summary>How many updates it stands, once it has first come into sight, before its first round.</summary>
    public int BeforeFirstRoundUpdates { get; set; }

    /// <summary>On every how manieth update of the clock a fade takes a step.</summary>
    public int FadeEvery { get; set; }

    /// <summary>How many flames spiral out from it as its eye opens, shared out evenly round the turn.</summary>
    public int SpiralFlames { get; set; }

    /// <summary>The way the first of those flames sets off, in 256ths of a turn clockwise from straight up; each after it sets off a share of the turn before.</summary>
    public int SpiralFirstAngle { get; set; }

    /// <summary>Hurt with its eye open, how many updates pass once the eye's time is up before it turns solid and swoops.</summary>
    public int BeforeSwoopUpdates { get; set; }

    /// <summary>The wait it is given as a round is set up, in updates.</summary>
    public int RoundWaitUpdates { get; set; }

    /// <summary>How far above Samus's middle the height its swoop is pulled toward is, in pixels.</summary>
    public int SwoopAboveTarget { get; set; }

    /// <summary>How many updates it stays out of sight after a swoop, and after its rage.</summary>
    public int HiddenUpdates { get; set; }

    /// <summary>How many updates it stays out of sight before its rage.</summary>
    public int HiddenBeforeRageUpdates { get; set; }

    /// <summary>Where it comes back into sight at the right of the room, and the place on its path it drifts on from.</summary>
    public PhantoonRainData AppearsRight { get; set; } = new();

    /// <summary>Where it comes back into sight at the left of the room, and the place on its path it drifts on from.</summary>
    public PhantoonRainData AppearsLeft { get; set; } = new();

    /// <summary>How many updates it hangs in sight beneath a rain of flames, its eye open to harm.</summary>
    public int RainWindowUpdates { get; set; }

    /// <summary>Where it comes into sight for its rage, at the top of the room.</summary>
    public Point RagePlace { get; set; } = new();

    /// <summary>How many updates pass, once it is in sight for its rage, before the first wave of flames.</summary>
    public int BeforeRageUpdates { get; set; }

    /// <summary>How many waves of flame its rage throws.</summary>
    public int RageWaves { get; set; }

    /// <summary>How many updates pass from one wave of its rage to the next.</summary>
    public int RageWaveUpdates { get; set; }

    /// <summary>How many flames every other wave of its rage has, the first wave among them.</summary>
    public int RageFlamesEven { get; set; }

    /// <summary>How many flames the waves between have.</summary>
    public int RageFlamesOdd { get; set; }

    /// <summary>The way the first flame of the first wave, and of every other one after, sets off, in 256ths of a turn clockwise from straight up; each after it that much less <see cref="RageFlameApart"/>.</summary>
    public int RageEvenFirstAngle { get; set; }

    /// <summary>How far apart the flames of a wave set off, in 256ths of a turn.</summary>
    public int RageFlameApart { get; set; }

    /// <summary>How far round a flame of its rage goes each update, in 256ths of a turn: clockwise in the first wave and every other one after, the other way in those between.</summary>
    public int RageFlameTurn { get; set; }

    /// <summary>First hurt with its eye open, its eye stays open no more than this many updates more.</summary>
    public int HurtWindowUpdates { get; set; }

    /// <summary>How many steps of its figure of eight an update it gains each update as its drifting eases in.</summary>
    public Pixels DriftEasing { get; set; }

    /// <summary>How many steps an update it gains each update as its drifting surges, and loses as it settles.</summary>
    public Pixels DriftSurge { get; set; }

    /// <summary>At this many whole steps an update its drifting stops easing in and surges.</summary>
    public int DriftSurgesAt { get; set; }

    /// <summary>At this many whole steps an update its drifting stops surging and settles.</summary>
    public int DriftSettlesAt { get; set; }

    /// <summary>How many steps an update it settles from, going forward.</summary>
    public int DriftMostForward { get; set; }

    /// <summary>How many steps an update it settles from, going backward: less than nothing.</summary>
    public int DriftMostBackward { get; set; }

    /// <summary>How many updates pass after a burst of flames before the next is picked.</summary>
    public int BurstPauseUpdates { get; set; }

    /// <summary>How far across the room the first column a rain of flames may hang in is, in pixels.</summary>
    public int RainLeft { get; set; }

    /// <summary>How far apart the columns of a rain are, in pixels.</summary>
    public int RainColumnWidth { get; set; }

    /// <summary>How many columns a rain may hang in, the row wrapping round them.</summary>
    public int RainColumns { get; set; }

    /// <summary>How many flames a rain has.</summary>
    public int RainFlames { get; set; }

    /// <summary>How far down the room a rain hangs, in pixels.</summary>
    public int RainHeight { get; set; }

    /// <summary>How many updates longer each flame of a rain hangs than the one before it, the first hanging this long.</summary>
    public int RainHangStep { get; set; }

    /// <summary>How fast it moves across as a swoop begins, in pixels an update.</summary>
    public Pixels SwoopStartAcross { get; set; }

    /// <summary>How fast it moves down as a swoop begins, in pixels an update.</summary>
    public Pixels SwoopStartDown { get; set; }

    /// <summary>How many updates a swoop lasts.</summary>
    public int SwoopUpdates { get; set; }

    /// <summary>How far an update the spot its swoop is pulled after moves across the room, in pixels.</summary>
    public int SwoopSpotStep { get; set; }

    /// <summary>How far across the room that spot goes before it turns back, in pixels.</summary>
    public int SwoopSpotMost { get; set; }

    /// <summary>Pulled leftward, its swoop gains speed that way while its speed across is no less than this, in pixels an update.</summary>
    public Pixels SwoopMostLeft { get; set; }

    /// <summary>Pulled rightward, its swoop gains speed that way while its speed across is less than this, in pixels an update.</summary>
    public Pixels SwoopMostRight { get; set; }

    /// <summary>The speed across its swoop gains each update, in pixels an update.</summary>
    public Pixels SwoopGainAcross { get; set; }

    /// <summary>Pulled upward, its swoop gains speed that way while its speed down is no less than this, in pixels an update.</summary>
    public Pixels SwoopMostUp { get; set; }

    /// <summary>Pulled downward, its swoop gains speed that way while its speed down is less than this, in pixels an update.</summary>
    public Pixels SwoopMostDown { get; set; }

    /// <summary>The speed up or down its swoop gains each update, in pixels an update.</summary>
    public Pixels SwoopGainDown { get; set; }

    /// <summary>The whole pixels its swoop keeps its middle within, by their edges.</summary>
    public EdgesData SwoopBounds { get; set; } = new();

    /// <summary>With Samus less than this many pixels above or below it, its eye looks straight across.</summary>
    public int LookLevelWithin { get; set; }

    /// <summary>Otherwise, with Samus less than this many pixels left or right of it, its eye looks straight up or down.</summary>
    public int LookAboveWithin { get; set; }

    /// <summary>Killed in a swoop, the height in the room its last swoop is pulled toward, in pixels.</summary>
    public int FatalSwoopHeight { get; set; }

    /// <summary>Its last swoop ends once its middle is at this place across the room or right of it, and left of <see cref="FatalSwoopEndsBelow"/>.</summary>
    public int FatalSwoopEndsFrom { get; set; }

    /// <summary>The place across the room its middle must be left of for its last swoop to end.</summary>
    public int FatalSwoopEndsBelow { get; set; }

    /// <summary>How many fades it makes as it dies, out of sight and back into it counted apart.</summary>
    public int DyingFadeCount { get; set; }

    /// <summary>How many updates pass after those fades before its first explosion.</summary>
    public int BeforeExplosionsUpdates { get; set; }

    /// <summary>The number in <see cref="DeathExplosions"/>, from nothing, of the first explosion that goes round again.</summary>
    public int RepeatedExplosionsFrom { get; set; }

    /// <summary>How many times its explosions are gone through to the last.</summary>
    public int ExplosionPasses { get; set; }
}
