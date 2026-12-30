namespace Rebirth.Values.Game;

/// <summary>What the data file of a mother brain baby gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainBabyValues : EnemyValues
{
    /// <summary>Its cry.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>The cry it gives now and then as it comes to Samus.</summary>
    public string RemorseCrySound { get; set; } = "";

    /// <summary>The sound of its death.</summary>
    public string DeathSound { get; set; } = "";

    /// <summary>The sound of the energy it gives Samus.</summary>
    public string HealSound { get; set; } = "";

    /// <summary>The sound of the blasts of its death.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>The effect of the dust it leaves as it lets go of Mother Brain.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of the blasts of its death.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>How much of Mother Brain's rings it can take while it shields Samus.</summary>
    public int ShieldingHealth { get; set; } = 3200;

    /// <summary>The way it takes to Samus, a place after another.</summary>
    public List<MotherBrainBabyLegData> Route { get; set; } = [];

    /// <summary>Where the dust of its letting go is left, from Mother Brain's head.</summary>
    public List<Point> ReleaseDust { get; set; } = [];

    /// <summary>How many updates pass from one blast of its death to the next.</summary>
    public int DeathBlastEvery { get; set; }

    /// <summary>Where it bursts as it dies, from its own place, taken in turn.</summary>
    public List<Point> DeathScatter { get; set; } = [];

    /// <summary>Where it sits on Mother Brain's head, from the head's place.</summary>
    public Point OnHerHead { get; set; } = new();

    /// <summary>Where it sits on Samus, from her place.</summary>
    public Point OnSamus { get; set; } = new();

    /// <summary>What turns it about a little when it strays out of view, and the speed it gains each update as it settles on Samus, in pixels an update.</summary>
    public Pixels GentleKick { get; set; }

    /// <summary>What turns it about at once when it strays out of view, in pixels an update.</summary>
    public Pixels HardKick { get; set; }

    /// <summary>How far it reaches from its middle, across and down, in pixels.</summary>
    public int Reach { get; set; } = 36;
    /// <summary>Its colours as it comes and as it dies.</summary>
    public MotherBrainBabyColoursData Colours { get; set; } = new();

    /// <summary>How many updates it waits out of view before it swoops in.</summary>
    public int ArrivalWaitUpdates { get; set; } = 249;

    /// <summary>How many updates a ring that strikes it shakes it.</summary>
    public int RingShakeUpdates { get; set; } = 16;

    /// <summary>How many updates a ring that strikes it flashes it.</summary>
    public int RingFlashUpdates { get; set; } = 16;

    /// <summary>How far down the room it must have sunk to fade to black, in pixels.</summary>
    public int FadesBelow { get; set; } = 128;

    /// <summary>How many updates each step of its fade to black takes.</summary>
    public int FadeStepUpdates { get; set; } = 9;

    /// <summary>How gently it is drawn toward a place it flies to: its pull is its distance from the place over this.</summary>
    public int DrawnGently { get; set; } = 16;

    /// <summary>How far past its own reach a place it flies to may lie for it to be there, in pixels.</summary>
    public int NearEnough { get; set; } = 4;

    /// <summary>How far left of Samus it rises over her before its last charge, in pixels.</summary>
    public int StareLeftOfSamus { get; set; } = 4;

    /// <summary>How far down the room it rises to over Samus, in pixels.</summary>
    public int StareY { get; set; } = 96;

    /// <summary>Where it flies to at the room's right edge before its last charge.</summary>
    public Point RightEdge { get; set; } = new();

    /// <summary>Where its last charge starts.</summary>
    public Point ChargeStart { get; set; } = new();

    /// <summary>How much of Mother Brain's rings it can take in its last charge.</summary>
    public int ChargeHealth { get; set; } = 79;

    /// <summary>Where it sets off toward as its last charge begins.</summary>
    public Point ChargeAim { get; set; } = new();

    /// <summary>How gently it is drawn toward where its last charge sets off for.</summary>
    public int ChargeAimDraw { get; set; } = 6;

    /// <summary>Where it charges at, from Mother Brain's head.</summary>
    public Point ChargeAtHead { get; set; } = new();

    /// <summary>How gently it is drawn toward her head as it charges.</summary>
    public int ChargeDraw { get; set; } = 4;

    /// <summary>How many updates it shakes where it was struck its last.</summary>
    public int FatalBlowUpdates { get; set; } = 17;

    /// <summary>The speed up it gains each update it shakes where it was struck, in pixels an update.</summary>
    public Pixels FatalBlowLift { get; set; }

    /// <summary>How many updates it sinks before the music that plays for Samus is asked for.</summary>
    public int BeforeThemeUpdates { get; set; } = 57;

    /// <summary>How many updates more pass before Samus is held still.</summary>
    public int BeforeSamusHeldUpdates { get; set; } = 13;

    /// <summary>The speed across it loses each update as it sinks, in pixels an update.</summary>
    public Pixels SinkDrag { get; set; }

    /// <summary>The speed down it gains each update as it sinks, in pixels an update.</summary>
    public Pixels SinkGravity { get; set; }

    /// <summary>How many updates pass once it has faded from sight.</summary>
    public int AfterFadeUpdates { get; set; } = 132;

    /// <summary>How many updates more Samus glows on before the room's lights come back.</summary>
    public int GlowUpdates { get; set; } = 177;

    /// <summary>How much its speed changes each update as it swoops in, in pixels an update.</summary>
    public Pixels SwoopSpeedStep { get; set; }

    /// <summary>The way it swoops in at first, in 256ths of a turn from straight down toward the right.</summary>
    public int SwoopHeading { get; set; } = 216;

    /// <summary>How fast it swoops in at first, in pixels an update.</summary>
    public Pixels SwoopSpeed { get; set; }

    /// <summary>How many updates it curves slowly as it swoops in.</summary>
    public int CurveUpdates { get; set; } = 11;

    /// <summary>How much its slow curve turns it each update, in 256ths of a 256th of a turn.</summary>
    public int CurveTurn { get; set; } = 384;

    /// <summary>The heading its slow curve turns it no further than, in 256ths of a turn.</summary>
    public int CurveHeading { get; set; } = 176;

    /// <summary>The speed its slow curve moves it toward, in pixels an update.</summary>
    public Pixels CurveSpeed { get; set; }

    /// <summary>How many updates at most it curves hard up toward Mother Brain's head.</summary>
    public int FaceUpdates { get; set; } = 10;

    /// <summary>How much its hard curve turns it each update, in 256ths of a 256th of a turn.</summary>
    public int FaceTurn { get; set; } = 1536;

    /// <summary>The heading its hard curve turns it no further than, in 256ths of a turn.</summary>
    public int FaceHeading { get; set; } = 130;

    /// <summary>The speed its hard curve moves it toward, in pixels an update.</summary>
    public Pixels FaceSpeed { get; set; }

    /// <summary>How far past its own reach its place on her head may lie for it to have latched on, in pixels.</summary>
    public int OnHeadNearEnough { get; set; } = 8;

    /// <summary>The speed it gains each update as it closes the last of the way to her head, in pixels an update.</summary>
    public Pixels HeadClosingGain { get; set; }

    /// <summary>How many updates it holds on to her once she is lifeless.</summary>
    public int HoldsOnUpdates { get; set; } = 65;

    /// <summary>How many updates pass before it lets go of her with its dust.</summary>
    public int LetGoUpdates { get; set; } = 33;

    /// <summary>On its way to Samus it cries when the number drawn, of 4096, is this or more.</summary>
    public int RemorseCryChance { get; set; } = 4000;

    /// <summary>The energy Samus must have for the sound of its healing to be heard.</summary>
    public int HealSoundFromEnergy { get; set; } = 81;

    /// <summary>How many of the enemies' turns pass between the sounds of its healing.</summary>
    public int HealSoundEvery { get; set; } = 8;

    /// <summary>The energy it gives Samus each update.</summary>
    public int HealEachUpdate { get; set; } = 1;

    /// <summary>How much of Mother Brain's rings it can take once it has let go of Samus.</summary>
    public int LastHealth { get; set; } = 320;

    /// <summary>How far above Samus it may still be for her to begin to glow, in pixels.</summary>
    public int GlowWhenWithin { get; set; } = 16;

    /// <summary>How much nearer each update brings her glow to holding each colour an update longer, in 256ths.</summary>
    public int GlowSlowing { get; set; } = 3;

    /// <summary>The most updates her glow comes to hold each colour.</summary>
    public int GlowSlowest { get; set; } = 10;
}
