namespace Rebirth.Values.Game;

/// <summary>What the data file of a crocomire gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class CrocomireValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to wake it.</summary>
    public int WakeDistance { get; set; } = 224;

    /// <summary>How far across the room, in pixels, it charges the spike wall from.</summary>
    public int SpikeWallChargeX { get; set; } = 768;

    /// <summary>How far across the room the bridge begins to crumble under it, in pixels.</summary>
    public int BridgeApproachX { get; set; } = 1536;

    /// <summary>How far across the room the bridge gives way under it, in pixels.</summary>
    public int BridgeCollapseX { get; set; } = 1600;

    /// <summary>How far down the room it sinks to in the acid, and rises back to, in pixels.</summary>
    public int SunkenY { get; set; } = 280;

    /// <summary>How far down the room it rises to out of the acid, in pixels.</summary>
    public int RisenY { get; set; } = 218;

    /// <summary>How many updates it rests under the acid between heaves.</summary>
    public int SubmergedPause { get; set; } = 49;

    /// <summary>How many updates each of its two meltings takes.</summary>
    public int MeltUpdates { get; set; } = 54;

    /// <summary>How many updates apart the acid is heard burning it.</summary>
    public int AcidSoundUpdates { get; set; } = 32;

    /// <summary>How many updates apart the acid smokes about it while it sinks, rises and melts.</summary>
    public int AcidSmokeUpdates { get; set; } = 6;

    /// <summary>How far below the acid's surface its smoke starts before its rise, in pixels.</summary>
    public int AcidSmokeDepth { get; set; } = 16;

    /// <summary>How far across the room Samus must have come back, in pixels, for its skeleton to break out.</summary>
    public int WallApproachX { get; set; } = 640;

    /// <summary>
    /// How far above and below its middle it is solid to Samus once the bridge has given way under it, in pixels.
    /// </summary>
    public int SinkingHalfHeight { get; set; } = 16;

    /// <summary>How many updates it flashes as Samus's grapple takes hold of it.</summary>
    public int LatchedFlashUpdates { get; set; } = 4;

    /// <summary>
    /// How many updates the wall shows its spikes after it has rumbled, before the skeleton breaks through.
    /// </summary>
    public int SpikedWallUpdates { get; set; } = 129;

    /// <summary>How many updates its skeleton waits, broken out, before it falls.</summary>
    public int FallDelay { get; set; } = 80;

    /// <summary>How many things it drops when its skeleton falls apart.</summary>
    public int DeathDrops { get; set; } = 16;

    /// <summary>How far past the left of the view its near edge may be for a step back to move it, in pixels.</summary>
    public int StepBackScreenReach { get; set; } = 260;

    /// <summary>
    /// How far past the left of the view its near edge may be for a shot in the mouth to count for what it is, in
    /// pixels.
    /// </summary>
    public int MouthShotScreenReach { get; set; } = 256;

    /// <summary>How many updates a shot in the mouth holds it as it is.</summary>
    public int MouthShotHold { get; set; } = 8;

    /// <summary>How many updates a shot in the mouth makes it flash.</summary>
    public int MouthShotFlash { get; set; } = 14;

    /// <summary>How many updates a power bomb makes it flash.</summary>
    public int PowerBombFlash { get; set; } = 4;

    /// <summary>How many steps back a charged beam in the mouth drives it.</summary>
    public int ChargedBeamSteps { get; set; } = 2;

    /// <summary>How many steps back a missile in the mouth drives it.</summary>
    public int MissileSteps { get; set; } = 1;

    /// <summary>How many steps back a super missile in the mouth drives it.</summary>
    public int SuperMissileSteps { get; set; } = 3;

    /// <summary>How many steps a power bomb sets it charging.</summary>
    public int PowerBombSteps { get; set; } = 3;

    /// <summary>How far a claw's touch knocks Samus back, in pixels; left, when less than nothing.</summary>
    public int ClawPush { get; set; } = -4;

    /// <summary>How far right of its place its tongue is, in pixels.</summary>
    public int TongueAcross { get; set; } = 23;

    /// <summary>The effect of a cloud of dust, by the data file of its timeline.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the smoke the acid raises about it.</summary>
    public string AcidSmokeEffect { get; set; } = "";

    /// <summary>The effect of a shot bursting harmlessly on it.</summary>
    public string DudEffect { get; set; } = "";

    /// <summary>The effect of a super missile bursting harmlessly on it.</summary>
    public string BigDudEffect { get; set; } = "";

    /// <summary>The sound of it spitting fire, by name.</summary>
    public string SpitSound { get; set; } = "";

    /// <summary>The sound of its step shaking the room.</summary>
    public string ShakeSound { get; set; } = "";

    /// <summary>The sound of the bridge giving way.</summary>
    public string BridgeSound { get; set; } = "";

    /// <summary>The sound of the acid burning it.</summary>
    public string AcidSound { get; set; } = "";

    /// <summary>The sound of the wall rumbling before its skeleton breaks out.</summary>
    public string RumbleSound { get; set; } = "";

    /// <summary>The sound of a big explosion.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The sound of the wall crumbling as its skeleton breaks through.</summary>
    public string CrumbleSound { get; set; } = "";

    /// <summary>The sound of the spike wall breaking apart.</summary>
    public string WallBreakSound { get; set; } = "";

    /// <summary>The poses of its colliders, each by its name.</summary>
    public Dictionary<string, CrocomirePoseData> Poses { get; set; } = [];

    /// <summary>Its volley of spit.</summary>
    public CrocomireVolleyData Volley { get; set; } = new();

    /// <summary>Where its spit leaves it.</summary>
    public CrocomireSpitData Spit { get; set; } = new();

    /// <summary>Its rumbles.</summary>
    public List<CrocomireRumbleData> Rumbles { get; set; } = [];

    /// <summary>What it does in the acid, each step a word and its numbers, parted by colons; it begins with a sink.</summary>
    public List<string> AcidScript { get; set; } = [];

    /// <summary>The looks of its rows melting, by its body.</summary>
    public Dictionary<string, List<CrocomireMeltLookData>> MeltLooks { get; set; } = [];

    /// <summary>The fragments of the bridge it breaks.</summary>
    public CrocomireFragmentsData BridgeFragments { get; set; } = new();

    /// <summary>The pieces of the spike wall it breaks.</summary>
    public CrocomireSpikePiecesData SpikePieces { get; set; } = new();

    /// <summary>How far across its room Samus is when the screen left of the bridge is shut to the view.</summary>
    public int BridgeLeftShutFromX { get; set; }

    /// <summary>How hard the room shakes at its timeline's cue "shake", counted from one, the lightest.</summary>
    public int ShakeStrength { get; set; } = 2;

    /// <summary>How many updates the room shakes at its timeline's cue "shake".</summary>
    public int ShakeUpdates { get; set; } = 5;

    /// <summary>How far it steps at each cue of its charge near the spike wall, in pixels; left, where less than nothing.</summary>
    public int WallChargeStep { get; set; } = -4;

    /// <summary>How far to one side of its middle or the other a step of that charge raises dust, in pixels, before what chance adds.</summary>
    public int WallChargeDustAcross { get; set; } = 32;

    /// <summary>How far above its feet the dust it raises lies, in pixels.</summary>
    public int DustAboveFeet { get; set; } = 16;

    /// <summary>How far Samus is pushed, across and down, when she comes up against it, in pixels.</summary>
    public Point BlockPush { get; set; } = new();

    /// <summary>A power bomb's charge goes on while it has at least this many steps left to charge after the one it takes.</summary>
    public int PowerBombChargeLeastSteps { get; set; } = 2;

    /// <summary>How far apart the stages of its coming onto the bridge are, and the dust each raises, in pixels.</summary>
    public int BridgeStageWidth { get; set; } = 16;

    /// <summary>How far down the room the dust of its coming onto the bridge is raised, in pixels.</summary>
    public int BridgeDustY { get; set; }

    /// <summary>How far apart across the puffs of dust are as the bridge gives way, from where the bridge begins, in pixels.</summary>
    public int BridgeCollapsePuffSpacing { get; set; } = 16;

    /// <summary>How far down the room each puff of dust is as the bridge gives way, in pixels, from where the bridge begins on; one for each puff.</summary>
    public List<int> BridgeCollapsePuffYs { get; set; } = [];

    /// <summary>The quickening its sinking begins with from rest, as the bridge gives way under it and once a melt is over.</summary>
    public Pixels SinkQuickeningFromRest { get; set; }

    /// <summary>How much the quickening of its sinking grows each update.</summary>
    public Pixels SinkQuickeningGrowth { get; set; }

    /// <summary>The most the quickening of its sinking grows to.</summary>
    public Pixels MostSinkQuickening { get; set; }

    /// <summary>The most whole pixels an update it sinks at: past it, its speed keeps this many with its own part of a pixel.</summary>
    public int FastestSink { get; set; } = 3;

    /// <summary>How fast it begins to rise once it has rested under the acid, in pixels an update.</summary>
    public int RiseStartSpeed { get; set; } = 3;

    /// <summary>How much the slowing of its rise grows each update.</summary>
    public Pixels RiseSlowingGrowth { get; set; }

    /// <summary>The most the slowing of its rise grows to.</summary>
    public Pixels MostRiseSlowing { get; set; }

    /// <summary>The speed its rise takes on an update its slowing would have turned it back.</summary>
    public Pixels RiseSpeedOnceSpent { get; set; }

    /// <summary>How fast its skeleton drifts back along the river, in pixels an update.</summary>
    public int RiverSpeed { get; set; } = 2;

    /// <summary>How far down the room its skeleton drifts along the river, in pixels.</summary>
    public int RiverY { get; set; } = 220;

    /// <summary>Where its skeleton waits behind the hidden wall, and breaks through from, in the room's pixels: it has drifted there once it is left of it.</summary>
    public Point BehindWallPlace { get; set; } = new();

    /// <summary>How much faster across its skeleton falls each update.</summary>
    public Pixels SkeletonQuickening { get; set; }

    /// <summary>The most whole pixels an update its skeleton falls across at: past it, its speed keeps this many with its own part of a pixel.</summary>
    public int SkeletonFastestAcross { get; set; } = 5;

    /// <summary>How fast its skeleton falls down as it falls forward.</summary>
    public Pixels SkeletonFallSpeed { get; set; }

    /// <summary>How far across the room its skeleton lands and falls apart, in pixels.</summary>
    public int SkeletonLandsX { get; set; } = 576;

    /// <summary>How far its dead skeleton lies from where it fell apart, in pixels.</summary>
    public Point DeadShift { get; set; } = new();

    /// <summary>Where what its dead skeleton leaves is scattered.</summary>
    public ScatterData DropScatter { get; set; } = new();

    /// <summary>How many updates after its skeleton lies dead the fight counts as won; the way on opens on the first of them.</summary>
    public int SettlingUpdates { get; set; } = 4;

    /// <summary>How far either side of its middle the last dust is raised as the fight is won, in pixels.</summary>
    public int FinalDustAcross { get; set; } = 16;
}
