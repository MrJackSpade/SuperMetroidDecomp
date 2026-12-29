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

    /// <summary>The name her room's lights are shown under.</summary>
    private const string RoomLights = "MotherBrainLights";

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

    /// <summary>One stage of her stagger as the Metroid drains her: how she walks, how fast her neck turns, and how long she then pauses.</summary>
    /// <param name="Speed">How fast she steps, as the walks are named: "really_fast" through "really_slow".</param>
    /// <param name="NeckTurn">How fast her neck turns, in 256ths of a step of angle an update.</param>
    /// <param name="Pause">How many updates she pauses at the end of it.</param>
    /// <param name="Forward">Whether she staggers forward, or back.</param>
    /// <param name="BeamRunsOut">Whether her beam gives out as it begins.</param>
    protected internal sealed record Stagger(string Speed, int NeckTurn, int Pause, bool Forward, bool BeamRunsOut = false);

    /// <summary>The stages of her stagger, in order: each speed forward and then back, slower and slower.</summary>
    private static readonly Stagger[] Staggers =
    [
        new("really_fast", 1280, 16, Forward: true), new("really_fast", 1280, 16, Forward: false),
        new("medium", 512, 32, Forward: true), new("medium", 512, 32, Forward: false),
        new("slow", 192, 48, Forward: true), new("slow", 192, 48, Forward: false),
        new("really_slow", 64, 64, Forward: true, BeamRunsOut: true), new("really_slow", 64, 64, Forward: false),
    ];

    /// <summary>Where Samus is thrown to and held by the beam, in the room's pixels.</summary>
    private const int BeamWallX = 235, BeamCeiling = 48, BeamFloor = 192, BeamMiddleY = 124;

    /// <summary>The narrowest and widest the beam gets and how fast it widens, in halves of a step of angle.</summary>
    private const int BeamNarrowest = 4, BeamWidest = 24, BeamWidening = 3;

    /// <summary>Where the blasts of her great beam go off, from Samus, taken in turn over and over.</summary>
    private readonly List<PixelOffset> _rainbowExplosions = [];

    /// <summary>The beam's blasts still playing, each with where it stays from Samus.</summary>
    private readonly List<(Effect Blast, PixelOffset From)> _followingBlasts = [];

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

    /// <summary>How wide the beam is, in halves of a step of angle.</summary>
    private int _beamWidth;

    /// <summary>The way the beam points, in 256ths of a turn from straight down toward the right.</summary>
    private int _beamAngle;

    /// <summary>What sets off the blasts along her rainbow beam, one every few updates at each of its places in turn.</summary>
    private Emitter<PixelOffset> _beamBlasts = new(BeamBlastEvery, []);
    private const int BeamBlastEvery = 9;

    /// <summary>Whether the beam's sound has been asked for and not stopped.</summary>
    private bool _beamSounding;

    /// <summary>How fast Samus drops from the wall once the beam lets her go: down faster and faster, and left ever more slowly.</summary>
    private PixelVelocity _samusFall;

    /// <summary>Whether the giant Metroid has been brought into the room and is not known to be dead, by which she picks the volley she fires.</summary>
    private bool _babyCalled;

    /// <summary>The giant Metroid; null before it comes and once it is dead.</summary>
    private MotherBrainBaby? _baby;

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

    /// <summary>The number in <see cref="Staggers"/> of the stage of her stagger she is at.</summary>
    private int _stagger;

    /// <summary>How many more updates she pauses at the end of that stage; none while she walks.</summary>
    private int _staggerPause;

    /// <summary>How fast she staggers, as the walks are named, taken from the stage once a turn of it has begun.</summary>
    private string _staggerSpeed = "really_fast";

    /// <summary>Whether the Metroid has drained the life from her; she stays so until she wakes.</summary>
    public virtual bool IsDrainedLifeless => _isCorpse || _hasRevived;

    /// <summary>Takes what her values give of her great beam, and then of her death.</summary>
    protected virtual void ReadLateFightValues()
    {
        _rainbowExplosions.Clear();
        _rainbowExplosions.AddRange(Values.RainbowExplosions.Select(place => PixelOffset.FromWhole(place.X, place.Y)));
        _beamBlasts = new Emitter<PixelOffset>(BeamBlastEvery, _rainbowExplosions);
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
            WalkCredit = missile ? 0 : Math.Max(0, WalkCredit - 256);
            return;
        }

        // The hyper beam costs her more than a step; without that much to lose, it throws her head back.
        if (WalkCredit >= HyperBeamCost)
        {
            WalkCredit -= HyperBeamCost;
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
                _babyAttacks = Math.Min(_babyAttacks + 1, 12);
                break;

            case "reset_baby_attacks":
                _babyAttacks = 0;
                break;

            case "baby_attack_sound":
                // Her eleventh volley in a row is silent.
                if (_babyAttacks != 11)
                    Sound(Values.AttackCrySound);
                break;

            default:
                throw new InvalidOperationException($"Mother Brain's brain timeline \"{_headPlaying}\" gives the cue \"{parts.Text}\", which she does not know.");
        }
    }

    // ---- The great beam ----

    /// <summary>Has her head bob slowly for a while, after which she gathers the beam.</summary>
    protected virtual void BeginExtendingNeck()
    {
        PlayHead("neutral_phase2");
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        (RainbowStage, PhaseTimer) = (Rainbow.StartCharging, 257);
    }

    /// <summary>Draws her head back.</summary>
    protected virtual void RetractHead() =>
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckRising, true, NeckMove.Raise, NeckMove.Lower);

    /// <summary>Plays one step of her great beam.</summary>
    /// <param name="samus">The player it is fired at.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepRainbow(Player samus)
    {
        switch (RainbowStage)
        {
            case Rainbow.ExtendNeck:
                BeginExtendingNeck();
                return false;

            case Rainbow.StartCharging:
                if (--PhaseTimer > 0)
                    return false;
                PlayHead("charging_rainbow_beam");
                RainbowStage = Rainbow.RetractNeck;
                return true;

            case Rainbow.RetractNeck:
                if (!WalkBackward(40, "really_slow"))
                    return false;
                RetractHead();
                (RainbowStage, PhaseTimer) = (Rainbow.WaitForCharge, 257);
                return true;

            case Rainbow.WaitForCharge:
                if (--PhaseTimer > 0)
                    return false;
                Sound(Values.ChargeStopSound);
                RainbowStage = Rainbow.ExtendNeckDown;
                return true;

            case Rainbow.ExtendNeckDown:
                samus.Weapons.WaitAtLeast(8);
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
                (RainbowStage, PhaseTimer) = (Rainbow.StartFiring, 17);
                return true;

            case Rainbow.StartFiring:
                WidenBeam();
                AimBeam(samus);
                // She holds her fire while one of Samus's power bombs is going off.
                if (!PowerBombBlasts.AnyBombIn(Room) && --PhaseTimer <= 0)
                    StartActiveBeam(samus);
                return false;

            case Rainbow.MoveSamusTowardWall:
                ContinueBeam(samus, widening: true);
                if (ThrowSamusTowardWall(samus))
                    (RainbowStage, PhaseTimer) = (Rainbow.PinSamusToWall, 1);
                return false;

            case Rainbow.PinSamusToWall:
                ContinueBeam(samus, widening: true);
                ThrowSamusTowardWall(samus);
                if (--PhaseTimer > 0)
                    return false;
                Room.Shake(3, 8, ShakeWay.Both, ShakeReach.Tiles);
                RainbowStage = Rainbow.StartDrainingSamus;
                return false;

            case Rainbow.StartDrainingSamus:
                (RainbowStage, PhaseTimer) = (Rainbow.DrainingSamus, 300);
                Room.Shake(3, 299, ShakeWay.Both, ShakeReach.Tiles);
                return true;

            case Rainbow.DrainingSamus:
                ContinueBeam(samus, widening: true);
                DrainSamus(samus);
                if (!((IDrained)samus).IsDrained)
                    return false;
                MoveSamusDown(samus, samus.Position.Y.Whole <= BeamMiddleY ? Pixels.FromNumber(0.25) : Pixels.FromNumber(-0.25));
                if (--PhaseTimer <= 0)
                    RainbowStage = Rainbow.FinishFiring;
                return false;

            case Rainbow.FinishFiring:
                ContinueBeam(samus, widening: false);
                _beamWidth -= BeamWidening;
                if (_beamWidth >= BeamNarrowest)
                    return false;
                _beamWidth = BeamNarrowest;
                _samusFall = new PixelVelocity(Pixels.FromWhole(-1), Pixels.Zero);
                // The beam lets her go: her own move on this update is hers, as the cartridge gives her back her
                // control, and she is put back on her knees on the next.
                var pinned = (IDrained)samus;
                if (pinned.IsDrained)
                {
                    _samusCanStand = pinned.CanStandDrained;
                    pinned.LetGoFromBeam();
                }

                StopBeamSound();
                Colours.ShowRestored();
                Room.RunShake(0);
                samus.Weapons.WaitAtLeast(8);
                RainbowStage = Rainbow.LetSamusFall;
                return false;

            case Rainbow.LetSamusFall:
                // She is let fall on her knees from whatever her own move made of her (Samus.LetFallDrained). She is
                // carried down meanwhile, and once her collapse is over she falls by herself as well.
                ((IDrained)samus).LetFallDrained(_samusCanStand);
                RainbowStage = Rainbow.WaitForSamusToLand;
                return true;

            case Rainbow.WaitForSamusToLand:
                if (DropSamus(samus))
                    RainbowStage = Rainbow.LowerHead;

                return false;

            case Rainbow.LowerHead:
                (RainbowStage, PhaseTimer) = (Rainbow.DecideNextAction, 129);
                return false;

            case Rainbow.DecideNextAction:
                if (--PhaseTimer > 0)
                    return false;
                if (samus.Inventory.Amount(Inventory.Energy) >= Values.FinishOffEnergy)
                {
                    RainbowStage = Rainbow.ExtendNeck;
                    return false;
                }

                WalkForward(Position.X.Whole + 16, "really_slow");
                _babyCalled = false;
                LateStage = Late.FinishingOff;
                _finishOff.ChangeTo(new AttackUntilSamusIsLow());
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's great beam has no step {RainbowStage}.");
        }
    }

    /// <summary>Whether the great beam is firing.</summary>
    protected virtual bool BeamIsFiring => LateStage == Late.RainbowBeam && RainbowStage is >= Rainbow.MoveSamusTowardWall and <= Rainbow.FinishFiring;

    /// <summary>The beam takes hold of Samus.</summary>
    /// <param name="samus">The player, pinned in the beam from now, and able to stand after it with energy enough.</param>
    protected virtual void StartActiveBeam(Player samus)
    {
        PlayHead("firing_rainbow_beam");
        _beamWidth = BeamNarrowest;
        _beamBlasts.Begin();
        _beamSounding = false;
        (NeckTurn, NeckMoves, LowerNeckMove, UpperNeckMove) = (NeckSlow, true, NeckMove.BobDown, NeckMove.BobUp);
        ((IDrained)samus).PinInBeam(samus.Inventory.Amount(Inventory.Energy) >= Values.SamusStandsEnergy);
        RainbowStage = Rainbow.MoveSamusTowardWall;
    }

    /// <summary>Widens the beam by one update's worth, up to its widest.</summary>
    protected virtual void WidenBeam() => _beamWidth = Math.Min(BeamWidest, _beamWidth + BeamWidening);

    /// <summary>Whether Samus, as the beam let her go, had the strength to get to her feet once she is on her knees.</summary>
    private bool _samusCanStand;

    /// <summary>Turns the beam toward Samus.</summary>
    /// <param name="samus">The player it is aimed at.</param>
    protected virtual void AimBeam(Player samus)
    {
        // The cartridge reads the way to Samus from whole pixels, clockwise from straight up as its grapple beam does,
        // and counts the beam's angle back from a half turn.
        PixelPosition from = HeadPosition + PixelOffset.FromWhole(16, 4);
        int bearing = CartridgeAngles.AngleClockwiseFromUp(samus.Position.X.Whole - from.X.Whole, samus.Position.Y.Whole - from.Y.Whole);
        _beamAngle = Turns.Wrap(Turns.PerTurn / 2 - bearing);
    }

    /// <summary>What the beam does every update it fires: its sound, her colours, its aim, and a blast on Samus every few updates.</summary>
    /// <param name="samus">The player it holds, about whom its blasts go off.</param>
    /// <param name="widening">Whether it widens as well, as it does until it is let run out.</param>
    protected virtual void ContinueBeam(Player samus, bool widening)
    {
        if (!_beamSounding)
        {
            _beamSounding = true;
            if (Values.RainbowBeamSound.Length > 0)
                Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
        }

        _rainbowColours = true;
        if (widening)
            WidenBeam();
        AimBeam(samus);
        if (_beamBlasts.Step() is not { } from)
            return;
        if (Values.ExplosionEffect.Length > 0 && LeaveHoldingPlace(Values.ExplosionEffect, samus.Position + from) is { } blast)
        {
            Compatibility.CartridgeEnemySlots.Of(Room).LeaveSpeed(blast, SpeedLeftByFollowing(from));
            _followingBlasts.Add((blast, from));
        }
        Sound(Values.ExplosionSound);
    }

    /// <summary>
    /// The pause hushed her great beam's sound, which sounds on while the beam holds Samus and while the Metroid drains
    /// her: it is asked for again, as her unpause hook asks for it ($A9:8763, #5642).
    /// </summary>
    public virtual void GoOnAfterPause()
    {
        if (_beamSounding && Values.RainbowBeamSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
    }

    /// <summary>Ends the beam's sound, with the sound her data names for that.</summary>
    protected virtual void StopBeamSound()
    {
        _beamSounding = false;
        if (Values.RainbowBeamStopSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamStopSound, channel: "beam", from: this);
    }

    /// <summary>The blasts of the beam stay on Samus as she is thrown about.</summary>
    /// <param name="samus">The player they stay on.</param>
    protected virtual void StepFollowingBlasts(Player samus)
    {
        _followingBlasts.RemoveAll(blast => !IsInstanceValid(blast.Blast) || Room.IsLeaving(blast.Blast));
        foreach ((Effect blast, PixelOffset from) in _followingBlasts)
            blast.Position = samus.Position + from;
    }

    /// <summary>Throws Samus along the beam toward the far wall. Returns whether she is against it.</summary>
    /// <param name="samus">The player; one the beam no longer holds counts as being there.</param>
    /// <returns>True once she is against the wall.</returns>
    protected virtual bool ThrowSamusTowardWall(Player samus)
    {
        if (!((IDrained)samus).IsDrained)
            return true;
        Pixels speed = Pixels.FromWhole(16);
        if (MoveSamusAcross(samus, speed))
            return true;
        // Down by the push's speed along the beam's sine a quarter turn on, in 256ths of a pixel.
        MoveSamusDown(samus, CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(CartridgeAngles.In256ths(speed), _beamAngle + Turns.PerTurn / 4)));
        return false;
    }

    /// <summary>Moves Samus across by the beam's push. Returns whether she has reached the wall.</summary>
    /// <param name="samus">The player, moved with no terrain asked.</param>
    /// <param name="by">How far right; left, where less than nothing.</param>
    /// <returns>True once she has reached the wall.</returns>
    protected virtual bool MoveSamusAcross(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(by, Pixels.Zero);
        // Every way out of the push tells the view she stood where it leaves her: the view sees no whole pixel of it.
        if (moved.X.Whole >= BeamWallX)
        {
            samus.BeMovedAcrossUnfollowed(new PixelPosition(Pixels.FromWhole(BeamWallX), samus.Position.Y));
            return true;
        }

        samus.BeMovedAcrossUnfollowed(moved);
        return false;
    }

    /// <summary>Moves Samus up or down by the beam's push. Returns whether she has reached the ceiling or the floor.</summary>
    /// <param name="samus">The player, moved with no terrain asked.</param>
    /// <param name="by">How far down; up, where less than nothing.</param>
    /// <returns>True once she has reached the ceiling or the floor.</returns>
    protected virtual bool MoveSamusDown(Player samus, Pixels by)
    {
        PixelPosition moved = samus.Position + new PixelOffset(Pixels.Zero, by);
        bool high = moved.Y.Whole < BeamCeiling;
        if (high || moved.Y.Whole >= BeamFloor)
        {
            samus.BeMovedDownUnfollowed(new PixelPosition(samus.Position.X, Pixels.FromWhole(high ? BeamCeiling : BeamFloor)));
            return true;
        }

        samus.BeMovedDownUnfollowed(moved);
        return false;
    }

    /// <summary>The beam takes Samus's energy every update, and her missiles and bombs as it goes.</summary>
    /// <param name="samus">The player, who loses half as much energy with equipment that protects her from it.</param>
    protected virtual void DrainSamus(Player samus)
    {
        Inventory inventory = samus.Inventory;
        int energy = inventory.Amount(Inventory.Energy);
        int taken = inventory.Can(Abilities.DrainProtection) ? 1 : 2;
        samus.Drain(Math.Min(energy, taken));
        var her = (IDrained)samus;
        if (Room.EnemyPasses % 4 == 0)
        {
            her.LoseOneToDrain(Amounts.Missiles);
            her.LoseOneToDrain(Amounts.SuperMissiles);
        }

        her.LoseOneToDrain(Amounts.PowerBombs);
        if (inventory.Amount(Inventory.Energy) == 0)
            samus.Sap(new Hit(0, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <summary>Lets Samus drop from the wall, drifting back from it. Returns whether she has landed.</summary>
    /// <param name="samus">The player; one no longer on her knees counts as having landed.</param>
    /// <returns>True once she has landed.</returns>
    protected virtual bool DropSamus(Player samus)
    {
        if (!((IDrained)samus).IsDrained)
            return true;
        Pixels across = _samusFall.X + Pixels.FromNumber(1 / 128.0);
        _samusFall = _samusFall.WithX(across.IsNegative ? across : Pixels.Zero);
        MoveSamusAcross(samus, _samusFall.X);
        _samusFall = _samusFall.WithY(_samusFall.Y + Pixels.FromNumber(3 / 32.0));
        return MoveSamusDown(samus, _samusFall.Y);
    }

    /// <summary>Shows the beam as a wedge from her mouth, as wide as it has grown.</summary>
    protected virtual void ShowBeam()
    {
        if (GetNodeOrNull<MotherBrainBeam>("Beam") is not { } beam)
            return;
        if (!BeamIsFiring)
        {
            beam.Stop();
            return;
        }

        PixelOffset mouth = HeadPosition + PixelOffset.FromWhole(14, 5) - Position;
        int half = _beamWidth / 2 / 2;
        // Each edge leaves the mouth the way the cartridge's fine sine points it, 512 pixels out.
        const float reach = 512f / 32767f;
        Vector2 Edge(int angle) => new Vector2(mouth.X.Whole, mouth.Y.Whole)
            + new Vector2(CartridgeAngles.FineSignedSine(angle), CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4)) * reach;
        // Every colour of the rainbow in turn, each pure: paler, the owner found them "too flat" (2026-12-07, #4711).
        beam.Show(new Vector2(mouth.X.Whole, mouth.Y.Whole), Edge(_beamAngle - half), Edge(_beamAngle + half),
            Color.FromHsv(_rainbowColour % 12 / 12f, 1f, 1f), Room.Light);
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

    // ---- Finishing Samus off ----

    /// <summary>Plays one step of her finishing off a weak Samus.</summary>
    /// <param name="samus">The player she toys with.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepFinishOff(Player samus)
    {
        _finishOff.Step();
        return _again;
    }

    /// <summary>She toys with Samus until a volley of rings would nearly kill her.</summary>
    private sealed class AttackUntilSamusIsLow : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain.ToyWithSamus(samus);
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She gets to her feet.</summary>
    private sealed class StandUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PhaseTimer = 17;
            motherBrain._finishOff.ChangeTo(new Admire());
            motherBrain._again = true;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She looks on for a moment, and then stretches.</summary>
    private sealed class Admire : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("stretching_phase2");
            motherBrain.PhaseTimer = 257;
            motherBrain._finishOff.ChangeTo(new ChargeFinalBeam());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She stretches, and then begins to gather her last beam.</summary>
    private sealed class ChargeFinalBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("charging_rainbow_beam");
            motherBrain.PhaseTimer = 4;
            motherBrain._finishOff.ChangeTo(new BringInBaby());
            motherBrain._again = true;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>A few updates later she draws her head back, and the giant Metroid comes into the room.</summary>
    private sealed class BringInBaby : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.RetractHead();
            motherBrain.CallBaby();
            motherBrain.PhaseTimer = 257;
            motherBrain._finishOff.ChangeTo(new FireFinalBeam());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>The beam gathers until she swings her head down and fires.</summary>
    private sealed class FireFinalBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("firing_rainbow_beam");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
            motherBrain.Sound(motherBrain.Values.ChargeStopSound);
            motherBrain._rainbowColour = 0;
            motherBrain._finishOff.ChangeTo(new FinalBeamHolding());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She fires, until the giant Metroid takes her.</summary>
    private sealed class FinalBeamHolding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>
    /// With Samus on her knees she mostly watches, now and then leaning down over her or standing again, and now and
    /// then spitting rings or a bomb, though never what would kill. Once four rings would nearly do it, she stops.
    /// </summary>
    /// <param name="samus">The player, asked how much energy they have and would lose to her shots.</param>
    protected virtual void ToyWithSamus(Player samus)
    {
        int energy = samus.Inventory.Amount(Inventory.Energy);
        if (samus.EnergyLostTo(HitOf("ring")) * 4 + 20 >= energy)
        {
            _finishOff.ChangeTo(new StandUp());
            return;
        }

        uint roll = Random.Last.Number & 0xFFFF;
        if ((roll & 0xFFF) < 4000)
        {
            if (Updates % 32 == 0)
                MaybeChangePosture(roll);
            return;
        }

        bool bomb = samus.EnergyLostTo(HitOf("bomb")) + 20 < energy && (roll & 0xFFF) >= 4080;
        PlayHead(bomb ? "bomb_phase2" : "two_onion_rings_phase2");
    }

    /// <summary>The hit of one of her shots.</summary>
    /// <param name="shot">The shot's name in her data.</param>
    /// <returns>The hit, as the shot would do it.</returns>
    protected virtual Hit HitOf(string shot)
    {
        ShotType type = Shot(shot);
        return new Hit(type.Damage, HitSide.Enemies, [.. type.Kinds]) { Source = this };
    }

    /// <summary>One time in four she changes how she stands: leaning down if upright, and upright if leaning.</summary>
    /// <param name="roll">The number drawn, whose lowest eight binary digits decide it.</param>
    protected virtual void MaybeChangePosture(uint roll)
    {
        if ((roll & 0xFF) < 192)
            return;
        if (CurrentPose == Pose.Standing)
            Play("lean_down", restart: true);
        else if (CurrentPose == Pose.Leaning)
            TryStand();
    }

    /// <summary>Brings the giant Metroid into the room.</summary>
    protected virtual void CallBaby()
    {
        _babyCalled = true;
        _baby = (MotherBrainBaby)Room.Content.MakeEnemy(Baby);
        _baby.ComeFor(this);
        Room.Spawn(_baby);
    }

    // ---- What the giant Metroid tells her ----

    /// <summary>The Metroid has flown into her face: she stumbles back a step.</summary>
    internal virtual void StumbleFromBaby() => WalkBackward(Position.X.Whole - 1, "really_fast");

    /// <summary>The Metroid has latched on and begun to drain her.</summary>
    internal virtual void BeDrainedByBaby()
    {
        LateStage = Late.Drained;
        _drain.ChangeTo(new TakenAback());
        _beamSounding = true;
        if (Values.RainbowBeamSound.Length > 0)
            Room.Sounds.Request(Values.RainbowBeamSound, channel: "beam", from: this);
    }

    /// <summary>The Metroid, hurt, has let go of Samus: she backs off for her last volley at it.</summary>
    internal virtual void PrepareForLastBabyAttack()
    {
        LateStage = Late.Reviving;
        _revival.ChangeTo(new PrepareForFinalBabyAttack());
    }

    /// <summary>The Metroid is coming at her: she fires her last volley at it.</summary>
    internal virtual void FireLastBabyAttack()
    {
        LateStage = Late.Reviving;
        _revival.ChangeTo(new ExecuteFinalBabyAttack());
    }

    /// <summary>The Metroid is dead and Samus has its gift: her last form's fight begins.</summary>
    internal virtual void BeginThirdPhase()
    {
        LateStage = Late.ThirdPhase;
        _third.ChangeTo(new RecoverMakeSomeDistance());
        _babyCalled = false;
        _baby = null;
    }

    /// <summary>Puts her room's lights out: the room's own pictures in the colours her data gives for it.</summary>
    internal virtual void PutLightsOut() => Room.Recolour(RoomLights, _lightsOut);

    /// <summary>How many steps her room's lights come back by.</summary>
    internal virtual int LightsBackSteps => _lightsBack.Count;

    /// <summary>Shows one step of her room's lights coming back; the last stays.</summary>
    /// <param name="step">The step, counted from none and less than <see cref="LightsBackSteps"/>.</param>
    internal virtual void ShowLightsBack(int step) => Room.Recolour(RoomLights, _lightsBack[step]);

    // ---- Drained by the giant Metroid ----

    /// <summary>Plays one step of her being drained by the giant Metroid.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepDrain()
    {
        _drain.Step();
        return _again;
    }

    /// <summary>It has latched on, and her head is thrown back.</summary>
    private sealed class TakenAback : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.CurrentForm = Form.Drained;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Raise, NeckMove.Raise, NeckTakenAback);
            motherBrain.PhaseTimer = 49;
            motherBrain._drain.ChangeTo(new RegainBalance());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>Her head is held back a while, her colours going round the rainbow.</summary>
    private sealed class RegainBalance : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._rainbowColours = true;
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            (motherBrain._stagger, motherBrain._staggerPause, motherBrain._staggerSpeed) = (0, 0, "really_fast");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.BobDown, NeckMove.BobUp);
            motherBrain._drain.ChangeTo(new FiringRainbowBeam());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She staggers to and fro with her beam still firing, more and more slowly.</summary>
    private sealed class FiringRainbowBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.BrainShake == 0)
                motherBrain.BrainShake = 50;
            motherBrain._rainbowColours = true;
            motherBrain.StepStagger();
            Stagger stage = Staggers[motherBrain._stagger];
            (motherBrain._staggerSpeed, motherBrain.NeckTurn) = (stage.Speed, stage.NeckTurn);
            if (!stage.BeamRunsOut)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            // Her beam gives out, and she is left pale.
            motherBrain._rainbowColours = false;
            motherBrain.Colours.ShowDrainedRainbow();
            motherBrain.StopBeamSound();
            motherBrain._drain.ChangeTo(new RainbowBeamRunOut());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>Her beam has given out, and she staggers through the last of it.</summary>
    private sealed class RainbowBeamRunOut : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.StepStagger())
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckSlow, NeckMove.Raise, NeckMove.Raise);
            motherBrain.PlayHead("dying_drool");
            motherBrain._drain.ChangeTo(new MoveToBackOfRoom());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She backs to the end of the room.</summary>
    private sealed class MoveToBackOfRoom : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(40, "really_slow"))
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain._drain.ChangeTo(new SlumpOnceNeckIsRaised());
            motherBrain.UpperNeckMove = NeckMove.None;
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She slumps into a crouch once her neck is still and she stands.</summary>
    private sealed class SlumpOnceNeckIsRaised : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.LowerNeckMove != NeckMove.None || motherBrain.UpperNeckMove != NeckMove.None)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain.Drools = false;
            if (motherBrain.CurrentPose != Pose.Standing)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain.Play("crouch_fast", restart: true);
            motherBrain.PhaseTimer = 65;
            motherBrain._drain.ChangeTo(new WaitBeforeGreying());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She is slumped, her own colours still on her.</summary>
    private sealed class WaitBeforeGreying : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            // Her first step toward grey shows a step's length from now, counting this update.
            (motherBrain._greyStep, motherBrain._greyWait) = (0, motherBrain.Values.DrainedGreyStepUpdates);
            motherBrain._drain.ChangeTo(new TransitionToGrey());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She greys a step at a time, and lies lifeless at the end of it.</summary>
    private sealed class TransitionToGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step shows for its updates, the last as well: she lies grey only on the update after the last
            // has had them.
            if (--motherBrain._greyWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            if (motherBrain._greyStep < motherBrain.Colours.DrainSteps)
            {
                motherBrain._greyWait = motherBrain.Values.DrainedGreyStepUpdates;
                motherBrain.Colours.ShowDrain(motherBrain._greyStep++);
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }

            motherBrain.HeadHealth = motherBrain.Values.ThirdPhaseHealth;
            motherBrain._isCorpse = true;
            motherBrain.Breathes = false;
            motherBrain.CurrentForm = Form.SecondPhase;
            motherBrain.LateStage = Late.Reviving;
            motherBrain._revival.ChangeTo(new InanimateGrey());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>
    /// Her stagger: forward and back across the room, more slowly each time, with a pause at each end. Returns
    /// whether the last of it is done.
    /// </summary>
    /// <returns>True once the last of it is over.</returns>
    protected virtual bool StepStagger()
    {
        if (_staggerPause > 0)
        {
            if (--_staggerPause > 0)
                return false;
            if (_stagger + 1 >= Staggers.Length)
                return true;
            _stagger++;
            return false;
        }

        Stagger stage = Staggers[_stagger];
        bool reached = stage.Forward ? WalkForward(72, _staggerSpeed) : WalkBackward(40, _staggerSpeed);
        if (reached)
            _staggerPause = stage.Pause;
        return false;
    }

    // ---- Coming back to life ----

    /// <summary>Plays one step of her coming back to life and of her killing the giant Metroid.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepRevival()
    {
        _revival.Step();
        return _again;
    }

    /// <summary>She is grey and lifeless, and how long she stays so is set.</summary>
    private sealed class InanimateGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PhaseTimer = 769;
            motherBrain._revival.ChangeTo(new ShowSignsOfLife());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She is grey and lifeless, until she breathes and drools again.</summary>
    private sealed class ShowSignsOfLife : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain.Breathes, motherBrain.Drools) = (true, true);
            (motherBrain._greyStep, motherBrain._greyWait) = (motherBrain.Colours.DrainSteps, 225);
            motherBrain._revival.ChangeTo(new TransitionFromGrey());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her colours come back a step at a time.</summary>
    private sealed class TransitionFromGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step shows for its updates, the last as well: she wakes only on the update after the last has
            // had them.
            if (--motherBrain._greyWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            if (motherBrain._greyStep > 0)
            {
                motherBrain._greyWait = motherBrain.Values.DrainedGreyStepUpdates;
                motherBrain.Colours.ShowRevival(motherBrain.Colours.DrainSteps - motherBrain._greyStep--);
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }

            motherBrain._revival.ChangeTo(new WakeUp());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She gets to her feet.</summary>
    private sealed class WakeUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn, motherBrain.NeckMoves) = (NeckMove.Lower, NeckMove.Lower, NeckFast, true);
            motherBrain.PhaseTimer = 17;
            motherBrain._revival.ChangeTo(new WakeUpStretch());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her head swings down for a moment before she stretches.</summary>
    private sealed class WakeUpStretch : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.PlayHead("stretching_phase3");
            motherBrain.PhaseTimer = 129;
            motherBrain._revival.ChangeTo(new WalkUpToBaby());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She stretches, and then walks up to the Metroid and Samus.</summary>
    private sealed class WalkUpToBaby : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.PhaseTimer > 0 && --motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.WalkForward(80, "fast");
            if (motherBrain.Position.X.Whole <= 80)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain._isCorpse, motherBrain._hasRevived, motherBrain._showsHealth) = (false, true, true);
            motherBrain._revival.ChangeTo(new PrepareNeckForBabyDeath());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her head begins to bob.</summary>
    private sealed class PrepareNeckForBabyDeath : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._babyAttacks = 0;
            (motherBrain.NeckMoves, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (true, NeckMove.BobDown, NeckMove.BobUp, NeckSlow);
            motherBrain._revival.ChangeTo(new FinishPreparingForBabyDeath());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She makes sure that she stands, and comes on.</summary>
    private sealed class FinishPreparingForBabyDeath : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain._revival.ChangeTo(new MurderBabyAttack());
            motherBrain.WalkForward(80, "really_slow");
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She waits for chance to have her fire a volley at the Metroid, shifting how she stands meanwhile.</summary>
    private sealed class MurderBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            uint roll = motherBrain.Random.Last.Number & 0xFFFF;
            motherBrain.MaybeChangePosture(roll);
            if (roll < 32768)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.PlayHead(motherBrain._babyCalled ? "attacking_baby_metroid" : "four_onion_rings_phase3");
            motherBrain.PhaseTimer = 65;
            motherBrain._revival.ChangeTo(new MurderBabyAttackCooldown());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She rests after a volley.</summary>
    private sealed class MurderBabyAttackCooldown : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._revival.ChangeTo(new MurderBabyAttack());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>The Metroid has let go of Samus, and she backs off for her last volley at it.</summary>
    private sealed class PrepareForFinalBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.TryStand();
            motherBrain.WalkBackward(64, "fast");
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>The Metroid comes at her, and she fires it.</summary>
    private sealed class ExecuteFinalBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PlayHead("attacking_baby_metroid");
            motherBrain._revival.ChangeTo(new FinalBabyAttackHolding());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She stands while the Metroid dies, until it says that her last form begins.</summary>
    private sealed class FinalBabyAttackHolding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }
}
