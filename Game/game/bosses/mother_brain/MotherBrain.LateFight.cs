using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// What follows once Mother Brain's second health is gone. She gathers a great beam and fires it: it throws Samus
/// to the far wall, pins her there and drains her energy and her ammunition, and lets her drop. With Samus still
/// strong she does it again; with Samus weak she toys with her, and then gathers a last beam, which the giant
/// Metroid takes instead. It drains her until she stands grey and lifeless, heals Samus, and shields her when
/// Mother Brain wakes and turns her rings on it.
/// </summary>
/// <remarks>
/// Her brain plays "charging_rainbow_beam", "firing_rainbow_beam", "two_onion_rings_phase2", "dying_drool",
/// "stretching_phase3", "attacking_baby_metroid" and "four_onion_rings_phase3" here, with the cues
/// "aim_rings_at_baby", "count_baby_attack", "reset_baby_attacks" and "baby_attack_sound". Her "Beam"
/// (<see cref="MotherBrainBeam"/>) draws the beam. Her data gives "rainbow_explosions", the places from Samus of the
/// blasts of the beam. Her glows shine only while her colours go round the rainbow as she fires it (#4711).
/// </remarks>
public partial class MotherBrain
{
    /// <summary>The definition of the giant Metroid that comes to Samus's aid, a data file of the assets.</summary>
    [Export]
    public virtual string Baby { get; set; } = "";

    /// <summary>
    /// Her room's colours with its lights out, and at each step of their coming back, as her data gives them
    /// ("room_lights": "out", and the list "back", whose last stays).
    /// </summary>
    private Engine.Ui.ColourChange _lightsOut = Engine.Ui.ColourChange.None;

    /// <summary>Her room's colours at each step of its lights coming back, in order; the last stays.</summary>
    private readonly List<Engine.Ui.ColourChange> _lightsBack = [];

    /// <summary>The word that has her room shown at each step of its lights coming back, by the step's number (<see cref="ToldOfRoom"/>).</summary>
    private string[] _lightsBackWords = [];

    /// <summary>What is told to "start" as the alarm of her death begins: the room sequence that writes the warning out, which she waits for.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenEscapeBegins { get; set; } = [];

    /// <summary>The parts of her late fight.</summary>
    protected internal enum Late
    {
        /// <summary>She gathers and fires her great beam, again and again while Samus is strong (<see cref="Rainbow"/>).</summary>
        RainbowBeam,

        /// <summary>She toys with a weak Samus and gathers a last beam (<see cref="FinishOff"/>).</summary>
        FinishingOff,

        /// <summary>The giant Metroid drains her until she is grey (<see cref="Drain"/>).</summary>
        Drained,

        /// <summary>She stands lifeless, wakes, and turns on the Metroid (<see cref="Revival"/>).</summary>
        Reviving,

        /// <summary>She fights in her last form (<see cref="StepThirdPhase"/>).</summary>
        ThirdPhase,

        /// <summary>She dies, and the escape begins (<see cref="StepDeath"/>).</summary>
        Dying,
    }

    /// <summary>The steps of her great beam.</summary>
    protected internal enum Rainbow
    {
        /// <summary>Her head begins to bob, before a beam that follows another.</summary>
        ExtendNeck,

        /// <summary>Her head bobs a while, at the end of which she begins to gather the beam.</summary>
        StartCharging,

        /// <summary>She backs off to the end of the room, and then draws her head back.</summary>
        RetractNeck,

        /// <summary>The beam gathers.</summary>
        WaitForCharge,

        /// <summary>It is gathered, and her head swings down to fire.</summary>
        ExtendNeckDown,

        /// <summary>She aims at Samus, and fires after a few updates, but not while a power bomb is going off.</summary>
        StartFiring,

        /// <summary>The beam throws Samus toward the far wall.</summary>
        MoveSamusTowardWall,

        /// <summary>Samus is against the wall, and the room shakes with it.</summary>
        PinSamusToWall,

        /// <summary>The beam is about to drain her, for a length set here.</summary>
        StartDrainingSamus,

        /// <summary>The beam drains her energy and her ammunition as it holds her there.</summary>
        DrainingSamus,

        /// <summary>The beam narrows away, and lets her go at the end of it.</summary>
        FinishFiring,

        /// <summary>She is let fall on her knees.</summary>
        LetSamusFall,

        /// <summary>She drops from the wall to the floor.</summary>
        WaitForSamusToLand,

        /// <summary>The pause before what comes next is set.</summary>
        LowerHead,

        /// <summary>After that pause, she fires again at a strong Samus and finishes off a weak one.</summary>
        DecideNextAction,
    }

    /// <summary>The part of her late fight she is in.</summary>
    internal virtual Late LateStage { get; set; }
    /// <summary>The step of her rainbow beam she is at.</summary>
    internal virtual Rainbow RainbowStage { get; set; }

    /// <summary>The step of her finishing off Samus she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _finishOff;

    /// <summary>Whether the step of her late fight's stage asked for the next to be played on this update too.</summary>
    private bool _again;

    /// <summary>The step of her draining she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _drain;

    /// <summary>The step of her coming back she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _revival;

    /// <summary>Whether the giant Metroid has been brought into the room and is not known to be dead, by which she picks the volley she fires.</summary>
    private bool _babyCalled;

    /// <summary>The giant Metroid; null before it comes and once it is dead.</summary>
    private MotherBrainBaby? _baby;

    /// <summary>The giant Metroid she brought, kept for as long as it is in the room, whatever her fight has come to.</summary>
    private MotherBrainBaby? _babyBrought;

    /// <summary>
    /// The giant Metroid while it is in the room, alive and not on its way out, as her rings ask, which it shields Samus
    /// from; null otherwise.
    /// </summary>
    public virtual MotherBrainBaby? BabyThere =>
        _babyBrought is { } baby && IsInstanceValid(baby) && !baby.IsDead && Room.Enemies.Contains(baby) && !Room.IsLeaving(baby) ? baby : null;

    /// <summary>How many volleys she has fired at the Metroid since her timeline last began the count again, up to twelve.</summary>
    private int _babyAttacks;

    /// <summary>Whether she stands grey and lifeless.</summary>
    private bool _isCorpse;

    /// <summary>Whether she has come back to life.</summary>
    private bool _hasRevived;

    /// <summary>Whether her colours go by the health she has left, as from her coming back until her brain comes away.</summary>
    private bool _showsHealth;

    /// <summary>Whether her colours go round the rainbow on this update: put out as each begins and set again by what fires her beam.</summary>
    private bool _rainbowColours;

    /// <summary>The number of the rainbow's colour she shows next, counted on without end.</summary>
    private int _rainbowColour;

    /// <summary>Whether the Metroid has drained the life from her; she stays so until she wakes.</summary>
    public virtual bool IsDrainedLifeless => _isCorpse || _hasRevived;

    /// <summary>Takes what her values give of her great beam, and then of her death.</summary>
    protected virtual void ReadLateFightValues()
    {
        _rainbowExplosions.Clear();
        _rainbowExplosions.AddRange(Values.RainbowExplosions.Select(place => PixelOffset.FromWhole(place.X, place.Y)));
        _beamBlasts = new Emitter<PixelOffset>(Values.BeamBlastEvery, _rainbowExplosions);
        // What draws her great beam has no data of its own: it is given its numbers here, and makes its lamps of them.
        GetNodeOrNull<MotherBrainBeam>("Beam")?.Take(Values);
        ReadDeathValues();
    }

    /// <summary>Her second health is gone: she begins to gather her great beam.</summary>
    protected virtual void BeginLateFight()
    {
        CurrentStage = Stage.LateFight;
        LateStage = Late.RainbowBeam;
        _babyCalled = false;
        BeginExtendingNeck();
    }

    /// <summary>
    /// Moves her late fight on by one update: a step that says so goes straight on into the next within it. Her colours
    /// and her beam are shown after.
    /// </summary>
    /// <param name="samus">The player she fights.</param>
    protected virtual void StepLateFight(Player samus)
    {
        _rainbowColours = false;
        StepFollowingBlasts(samus);
        StepBodyBlasts();
        StepFlyingFragments();
        bool again;
        do
        {
            again = LateStage switch
            {
                Late.RainbowBeam => StepRainbow(samus),
                Late.FinishingOff => StepFinishOff(samus),
                Late.Drained => StepDrain(),
                Late.Reviving => StepRevival(),
                Late.ThirdPhase => StepThirdPhase(),
                Late.Dying => StepDeath(samus),
                _ => throw new InvalidOperationException($"Mother Brain's late fight has no stage {LateStage}."),
            };
        }
        while (again && !IsDead);

        if (IsDead)
            return;
        StepLateColours();
        ShowBeam();
    }

    /// <summary>What a hit on her head does to her advance in the late fight.</summary>
    /// <param name="hit">The hit, whose kinds tell a beam: in her last form that is the hyper beam.</param>
    /// <param name="missile">Whether it is a missile's or a super missile's, which takes all of her advance.</param>
    protected virtual void OnLateFightHeadHit(Hit hit, bool missile)
    {
        bool beam = hit.CarriesAny([new HitKind(HitKinds.Beam), new HitKind(HitKinds.Charged)]);
        if (CurrentForm != Form.ThirdPhase || !beam)
        {
            WalkCredit = missile ? 0 : Math.Max(0, WalkCredit - Values.ShotWalkCost);
            return;
        }

        // The hyper beam costs her more than a step; without that much to lose, it throws her head back.
        if (WalkCredit >= Values.HyperBeamCost)
        {
            WalkCredit -= Values.HyperBeamCost;
            return;
        }

        WalkCredit = 0;
        PhaseTimer = 1;
        _thirdNeck.ChangeTo(new StartHyperBeamRecoil());
    }

    /// <summary>Acts on the cues of her brain's timelines that only her late fight gives.</summary>
    /// <param name="parts">The cue, its name and what follows it.</param>
    /// <param name="samus">Samus, whom she strikes at.</param>
    protected virtual void OnLateFightHeadCue(Cue parts, Player samus)
    {
        switch (parts[0])
        {
            case "aim_rings_at_baby":
                if (_baby is not { } baby || !IsInstanceValid(baby) || baby.IsDead)
                    throw new InvalidOperationException("Mother Brain aims her rings at the giant Metroid, but it is not here.");
                AimRings(baby.Position);
                break;

            case "count_baby_attack":
                _babyAttacks = Math.Min(_babyAttacks + 1, Values.MostBabyAttacksCounted);
                break;

            case "reset_baby_attacks":
                _babyAttacks = 0;
                break;

            case "baby_attack_sound":
                // Her eleventh volley in a row is silent.
                if (_babyAttacks != Values.SilentBabyAttack)
                    Sound(Values.AttackCrySound);
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's brain timeline \"{_headPlaying}\" gives the cue \"{parts.Text}\", which she does not know.");
        }
    }

    /// <summary>
    /// Whether her glows give off nothing now: they shine only while her colours go round the rainbow as she fires her
    /// beam, her body flashing every colour in turn with it (#4711).
    /// </summary>
    public virtual bool IsDark => !_rainbowColours;

    /// <summary>Her colours: every colour in turn while her beam fires, and by her health once she has come back.</summary>
    protected virtual void StepLateColours()
    {
        if (_rainbowColours)
        {
            if (Updates % 4 >= 2)
                Colours.ShowRainbow(_rainbowColour++);

            return;
        }

        if (_showsHealth && _hasRevived)
            Colours.ShowHealth(HeadHealth);
    }
}
