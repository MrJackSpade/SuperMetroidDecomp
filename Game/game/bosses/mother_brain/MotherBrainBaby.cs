using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The giant Metroid that comes to Samus's aid against Mother Brain. It swoops in as her last beam fires, latches
/// onto her head and drains her until she stands lifeless; then it flies to Samus and gives her energy back. When
/// Mother Brain wakes and fires on them it shields Samus until it can take no more, lets go, and charges; her last
/// volley kills it. As it falls Samus takes in what it leaves her, the hyper beam.
/// </summary>
/// <remarks>
/// It plays the timelines "idle_pulse", "draining_mother_brain" and "taking_fatal_blow". Mother Brain makes it and
/// tells it whose fight it has come to.
/// </remarks>
[ModOverridable]
public partial class MotherBrainBaby : Enemy
{
    /// <inheritdoc/>
    public override MotherBrainBabyValues Values => (MotherBrainBabyValues)base.Values;

    /// <inheritdoc/>
    protected override MotherBrainBabyValues NewValues() => new();

    /// <summary>A plasma beam stops on it, as the cartridge's does: it is one of the few a beam does not pass through.</summary>
    /// <param name="hit">The shot's hit; one that is a beam is stopped.</param>
    /// <param name="part">The part of it the shot met, which makes no difference.</param>
    public override bool Stops(Hit hit, Collider part) => hit.Carries(new HitKind(Game.Data.HitKinds.Beam));

    /// <summary>The music that plays once it is dead, by name.</summary>
    [Export]
    public virtual string SamusThemeMusic { get; set; } = "";

    /// <summary>Where it comes in, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I ArrivalPlace { get; set; } = new(320, 96);

    /// <summary>What it is doing, in the order it does it.</summary>
    protected internal enum Phase
    {
        /// <summary>It waits out of view while Mother Brain's last beam gathers.</summary>
        DashOntoScreen,

        /// <summary>It swoops in, curving slowly.</summary>
        CurveTowardHead,

        /// <summary>It curves hard up toward Mother Brain's head, faster.</summary>
        GetInHerFace,

        /// <summary>It is drawn onto the top of her head.</summary>
        LatchOntoMotherBrain,

        /// <summary>It has her stumble back a step.</summary>
        SetMotherBrainStumbling,

        /// <summary>It closes the last of the way to her head, and begins to drain her there.</summary>
        BeginDraining,

        /// <summary>It drains her until she is lifeless.</summary>
        WaitForCorpse,

        /// <summary>It holds on to her a while longer.</summary>
        StopDraining,

        /// <summary>It lets go of her with a puff of dust, and begins to rise.</summary>
        LetGo,

        /// <summary>It rises to the ceiling.</summary>
        MoveToCeiling,

        /// <summary>It flies its way to Samus, crying now and then.</summary>
        MoveToSamus,

        /// <summary>It is drawn to Samus until it settles on her.</summary>
        LatchOntoSamus,

        /// <summary>It gives her energy, one each update, until she is full, and fills her reserve.</summary>
        HealSamus,

        /// <summary>It stays on her and takes Mother Brain's rings, until it can take no more.</summary>
        ShieldSamus,

        /// <summary>It lets go of her, and tells Mother Brain so.</summary>
        ReleaseSamus,

        /// <summary>It rises over Samus.</summary>
        StareDown,

        /// <summary>It flies to the room's right edge.</summary>
        FlyToRightEdge,

        /// <summary>It drops to where its charge starts, and has Mother Brain fire her last volley.</summary>
        MoveToChargeStart,

        /// <summary>It sets off toward her.</summary>
        BeginCharge,

        /// <summary>It charges her, until her rings have killed it.</summary>
        Charge,

        /// <summary>It shakes where it was struck, the room dark and silent.</summary>
        TakeFinalBlow,

        /// <summary>It begins to sink, and the music that plays for Samus is asked for at the end of it.</summary>
        PlaySamusTheme,

        /// <summary>Samus is held still to take in what it leaves her.</summary>
        PrepareSamus,

        /// <summary>It sinks, flickering and bursting, and fades to black.</summary>
        DeathSequence,

        /// <summary>It is gone from sight, and Samus's glow slows on.</summary>
        PauseAfterFade,

        /// <summary>Samus glows on as she is.</summary>
        LetSamusGlow,

        /// <summary>The room's lights come back, after which Samus has the hyper beam and Mother Brain fights on.</summary>
        LightsReturn,
    }

    /// <summary>How the glow it gives Samus as it dies stands.</summary>
    protected internal enum SamusGlow
    {
        /// <summary>It gives her none yet.</summary>
        None,

        /// <summary>She is to glow once it has sunk nearly to her.</summary>
        WhenItHasFallenToHer,

        /// <summary>She glows, each colour held longer as time goes on.</summary>
        Slowing,
    }

    /// <summary>The way it takes to Samus: each place, and what turns it about when it strays out of view on the way.</summary>
    private static readonly (PixelPosition Target, Pixels Kick)[] Route =
    [
        (PixelPosition.FromWhole(160, 120), Pixels.FromNumber(1 / 16.0)), (PixelPosition.FromWhole(304, 122), Pixels.FromNumber(1 / 16.0)),
        (PixelPosition.FromWhole(192, 64), Pixels.FromNumber(1 / 16.0)), (PixelPosition.FromWhole(192, 112), Pixels.FromNumber(1 / 16.0)),
        (PixelPosition.FromWhole(224, 128), Pixels.FromNumber(1 / 16.0)), (PixelPosition.FromWhole(205, 144), Pixels.FromNumber(1 / 32.0)),
        (PixelPosition.FromWhole(204, 160), Pixels.FromNumber(1 / 32.0)), (PixelPosition.FromWhole(203, 176), Pixels.FromNumber(1 / 32.0)),
    ];

    /// <summary>The places it shakes between, each for two updates.</summary>
    private static readonly PixelOffset[] ShakeOffsets = [PixelOffset.FromWhole(0, 0), PixelOffset.FromWhole(-1, 1), PixelOffset.FromWhole(0, -1), PixelOffset.FromWhole(1, 1)];

    /// <summary>Where the dust of its letting go is left, from Mother Brain's head.</summary>
    private static readonly PixelOffset[] ReleaseDust = [PixelOffset.FromWhole(-16, -8), PixelOffset.FromWhole(0, -16), PixelOffset.FromWhole(16, -8)];

    /// <summary>Where it bursts as it dies, from its own place, taken in turn.</summary>
    private static readonly PixelOffset[] DeathScatter =
    [
        PixelOffset.FromWhole(-20, 20), PixelOffset.FromWhole(16, -30), PixelOffset.FromWhole(30, -3), PixelOffset.FromWhole(14, -13), PixelOffset.FromWhole(-2, 18),
        PixelOffset.FromWhole(-2, -32), PixelOffset.FromWhole(-31, 8), PixelOffset.FromWhole(-4, -10), PixelOffset.FromWhole(19, 19), PixelOffset.FromWhole(-24, -24),
    ];

    /// <summary>Where it sits on Mother Brain's head, from the head's place.</summary>
    private static readonly PixelOffset OnHerHead = PixelOffset.FromWhole(0, -24);

    /// <summary>Where it sits on Samus, from her place.</summary>
    private static readonly PixelOffset OnSamus = PixelOffset.FromWhole(0, -20);

    /// <summary>What turns it about a little when it strays out of view, and the speed it gains each update as it settles on Samus.</summary>
    private static readonly Pixels Gentle = Pixels.FromNumber(1 / 16.0);

    /// <summary>What turns it about at once when it strays out of view.</summary>
    private static readonly Pixels Hard = Pixels.FromWhole(4);

    /// <summary>How far it reaches from its middle, across and down.</summary>
    private const int Reach = 36;

    /// <summary>The Mother Brain whose fight it has come to; null until it is told.</summary>
    private MotherBrain? _mother;

    /// <summary>What it is doing.</summary>
    private Phase _phase;

    /// <summary>How many more updates it goes on with what it is doing, where that has a length.</summary>
    private int _timer;

    /// <summary>How much more of Mother Brain's rings it can take before it lets go of Samus, and later before it dies.</summary>
    private int _energyLeft;

    /// <summary>The number in <see cref="Route"/> of the place it is making for on its way to Samus.</summary>
    private int _leg;

    /// <summary>How fast it swoops as it comes in, along its heading.</summary>
    private Pixels _speed;

    /// <summary>The way it swoops as it comes in, in 256ths of a 256th of a turn from straight down toward the right.</summary>
    private int _heading;

    /// <summary>How many more updates a ring that struck it shakes it.</summary>
    private int _ringShake;

    /// <summary>How many rings have struck it since it last cried out.</summary>
    private int _pendingCries;

    /// <summary>Where it was as the last ring killed it, which it shakes about.</summary>
    private PixelPosition _struckAt;

    /// <summary>The step of its fade to black that comes next.</summary>
    private int _fadeStep;

    /// <summary>How many more updates until that step.</summary>
    private int _fadeWait;
    /// <summary>What sets off the blasts of its death, one every five updates at each place about it in turn.</summary>
    private readonly Emitter<PixelOffset> _blasts = new(5, DeathScatter);

    /// <summary>How many steps of the room's lights' coming back have been shown.</summary>
    private int _lightsShown;

    /// <summary>How the glow it gives Samus stands.</summary>
    private SamusGlow _samusGlow;

    /// <summary>How far on the glow is toward holding each colour an update longer, in 256ths.</summary>
    private int _glowPart;

    /// <summary>Its colours as it arrives, and each step of its fade to black ("colours": "arrived" and "fade").</summary>
    private Engine.Ui.ColourChange _arrived = Engine.Ui.ColourChange.None;

    /// <summary>The changes of its colours that fade it to black, a step each, laid over those it arrived in.</summary>
    private readonly List<Engine.Ui.ColourChange> _fade = [];

    /// <summary>The step of its fade it shows, or none before its fade.</summary>
    private int? _fadeShown;

    /// <summary>Whether its colours have changed since it was last shown them.</summary>
    private bool _coloursChanged;

    /// <summary>The name its colours are shown under.</summary>
    private const string OwnColours = "Colours";

    /// <summary>Whether it can take no more of Mother Brain's rings.</summary>
    public virtual bool IsSpent => _energyLeft == 0;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _arrived = Engine.Ui.ColourChange.From(Values.Colours.Arrived);
        _fade.Clear();
        _fade.AddRange(Values.Colours.Fade.Select(Engine.Ui.ColourChange.From));
    }

    /// <summary>Says whose fight it has come to.</summary>
    /// <param name="mother">The Mother Brain it drains, told as she makes it.</param>
    public virtual void ComeFor(MotherBrain mother) => _mother = mother;

    /// <summary>Whether it is in the way of something filling <paramref name="area"/>.</summary>
    /// <param name="area">What the thing takes up of the room, in pixels.</param>
    /// <returns>True where the two overlap.</returns>
    public virtual bool Covers(PixelRect area) =>
        Math.Abs(area.Left + area.Width / 2 - Position.X.Whole) < area.Width / 2 + Reach
        && Math.Abs(area.Top + area.Height / 2 - Position.Y.Whole) < area.Height / 2 + Reach;

    /// <summary>Takes one of Mother Brain's rings.</summary>
    /// <param name="damage">What the ring would take from Samus, taken from what it can still bear.</param>
    public virtual void TakeRing(int damage)
    {
        if (_energyLeft == 0)
            return;
        _pendingCries++;
        _ringShake = 16;
        FlashFor(16);
        _energyLeft = Math.Max(0, _energyLeft - damage);
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) => HitResult.Absorbed;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // It does Samus no harm.
    }

    /// <summary>
    /// Puts it at the whole pixels of <paramref name="at"/>, keeping the parts of a pixel it had, as the cartridge places
    /// it where it holds on: on her head, on Samus, and where it was struck. The parts it kept tell once it flies again.
    /// </summary>
    /// <param name="at">The place in the room.</param>
    protected virtual void PlaceAt(PixelPosition at) => Position = new PixelPosition(Position.X.WithWhole(at.X.Whole), Position.Y.WithWhole(at.Y.Whole));

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        // It takes the first free enemy place, which is given only its whole pixels: the part of a pixel down that the
        // last pipe of her fall left there is its own as it arrives, and decides the update it reaches her brain on.
        Position = new PixelPosition(
            Pixels.FromWhole(ArrivalPlace.X), Pixels.FromParts(ArrivalPlace.Y, _mother?.PartOfAPixelLeftInFirstPlace ?? 0));
        Velocity = PixelVelocity.Zero;
        _energyLeft = Values.ShieldingHealth;
        (_phase, _timer) = (Phase.DashOntoScreen, 249);
        (_fadeStep, _fadeWait) = (0, 1);
        _blasts.Begin();
        (_fadeShown, _coloursChanged) = (null, true);
        Play("idle_pulse");
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        ShowOwnColours();
        MotherBrain mother = _mother is { } known && IsInstanceValid(known)
            ? known
            : throw new InvalidOperationException("The giant Metroid of Mother Brain's fight has not been told whose fight it is.");
        Player samus = Room.Player;
        PixelPosition head = mother.HeadPosition;

        if (_pendingCries != 0 && _phase is Phase.HealSamus or Phase.ShieldSamus)
        {
            _pendingCries = 0;
            Sound(Values.CrySound);
        }

        // Once it touches her it closes the last of the way and settles on her.
        if (_phase == Phase.LatchOntoSamus && Touches(samus) && CloseOn(samus.Position + OnSamus, Gentle))
        {
            Velocity = PixelVelocity.Zero;
            _phase = Phase.HealSamus;
        }

        while (StepPhase(mother, samus, head))
        {
        }

        if (IsDead)
            return;
        Position += Velocity.OverOneUpdate;
        if (_ringShake > 0)
            _ringShake--;
    }

    /// <summary>Plays one step of what it is doing. Returns whether the next step is to be played at once.</summary>
    /// <param name="mother">The Mother Brain it has come for, told what it does to her.</param>
    /// <param name="samus">The player it heals and shields.</param>
    /// <param name="head">Where Mother Brain's head is as this update begins.</param>
    /// <returns>True where the next step is played on this update too.</returns>
    protected virtual bool StepPhase(MotherBrain mother, Player samus, PixelPosition head)
    {
        PixelOffset shake = ShakeOffsets[Updates / 2 % 4];
        switch (_phase)
        {
            case Phase.DashOntoScreen:
                if (--_timer > 0)
                    return false;
                (_heading, _speed) = (216 * 256, Pixels.FromWhole(10));
                (_phase, _timer) = (Phase.CurveTowardHead, 11);
                return true;

            case Phase.CurveTowardHead:
                Swoop(384, 176 * 256, Pixels.FromWhole(10));
                if (--_timer <= 0)
                    (_phase, _timer) = (Phase.GetInHerFace, 10);
                return false;

            case Phase.GetInHerFace:
                Swoop(1536, 130 * 256, Pixels.FromWhole(14));
                if (!IsAt(head, 4) && --_timer > 0)
                    return false;
                _phase = Phase.LatchOntoMotherBrain;
                PutSamus(samus, DrainedState.Pose.Standing);
                return false;

            case Phase.LatchOntoMotherBrain:
                FlyToward(head + OnHerHead, 16, Hard);
                if (IsAt(head + OnHerHead, 8))
                    _phase = Phase.SetMotherBrainStumbling;
                return false;

            case Phase.SetMotherBrainStumbling:
                mother.StumbleFromBaby();
                _phase = Phase.BeginDraining;
                return true;

            case Phase.BeginDraining:
                if (!CloseOn(head + OnHerHead, Pixels.FromWhole(2)))
                    return false;
                Velocity = PixelVelocity.Zero;
                PlaceAt(head + OnHerHead);
                Play("draining_mother_brain", restart: true);
                _phase = Phase.WaitForCorpse;
                mother.BeDrainedByBaby();
                return false;

            case Phase.WaitForCorpse:
                PlaceAt(head + shake + OnHerHead);
                if (mother.IsDrainedLifeless)
                    (_phase, _timer) = (Phase.StopDraining, 65);
                return false;

            case Phase.StopDraining:
                PlaceAt(head + OnHerHead);
                if (--_timer > 0)
                    return false;
                Play("idle_pulse", restart: true);
                (_phase, _timer) = (Phase.LetGo, 33);
                Velocity = PixelVelocity.Zero;
                return false;

            case Phase.LetGo:
                if (--_timer <= 0)
                {
                    foreach (PixelOffset dust in ReleaseDust)
                        Leave(Values.DustEffect, head + dust);
                    _phase = Phase.MoveToCeiling;
                }

                RiseToCeiling(samus, head);
                return false;

            case Phase.MoveToCeiling:
                RiseToCeiling(samus, head);
                return false;

            case Phase.MoveToSamus:
                if ((Random.Last.Number & 0xFFF) >= 4000)
                    Sound(Values.RemorseCrySound);
                (PixelPosition target, Pixels kick) = Route[_leg];
                FlyToward(target, 16, kick);
                if (!IsAt(target, 4))
                    return false;
                if (_leg + 1 < Route.Length)
                    _leg++;
                else
                    _phase = Phase.LatchOntoSamus;
                return false;

            case Phase.LatchOntoSamus:
                FlyToward(samus.Position + OnSamus, 16, Hard);
                return false;

            case Phase.HealSamus:
                PlaceAt(samus.Position + shake + OnSamus);
                Inventory inventory = samus.Inventory;
                if (inventory.Amount(Inventory.Energy) >= 81 && Room.Session.EnemyPasses % 8 == 0 && Values.HealSound.Length > 0)
                    Room.Session.Sounds.Request(Values.HealSound, channel: "pickups", priority: SoundPriority.Low, from: this);
                inventory.Add(Inventory.Energy, 1);
                if (!inventory.IsFull(Inventory.Energy))
                    return false;
                inventory.Fill(Amounts.ReserveEnergy);
                _phase = Phase.ShieldSamus;
                return false;

            case Phase.ShieldSamus:
                if (_ringShake > 0)
                {
                    PixelOffset jolt = ShakeOffsets[_ringShake / 2 % 4];
                    PlaceAt(samus.Position + jolt + jolt + OnSamus);
                }

                if (_energyLeft != 0)
                    return false;
                _energyLeft = 320;
                _phase = Phase.ReleaseSamus;
                return false;

            case Phase.ReleaseSamus:
                mother.PrepareForLastBabyAttack();
                _phase = Phase.StareDown;
                return true;

            case Phase.StareDown:
                var stare = PixelPosition.FromWhole(samus.Position.X.Whole - 4, 96);
                FlyToward(stare, 16, Gentle);
                if (IsAt(stare, 4))
                    _phase = Phase.FlyToRightEdge;
                return false;

            case Phase.FlyToRightEdge:
                var edge = PixelPosition.FromWhole(272, 64);
                FlyToward(edge, 16, Gentle);
                if (IsAt(edge, 4))
                    _phase = Phase.MoveToChargeStart;
                return false;

            case Phase.MoveToChargeStart:
                var start = PixelPosition.FromWhole(305, 160);
                FlyToward(start, 16, Gentle);
                if (!IsAt(start, 4))
                    return false;
                _energyLeft = 79;
                mother.FireLastBabyAttack();
                _phase = Phase.BeginCharge;
                return false;

            case Phase.BeginCharge:
                var aim = PixelPosition.FromWhole(290, 128);
                FlyToward(aim, 6, Hard);
                if (IsAt(aim, 4))
                    _phase = Phase.Charge;
                return false;

            case Phase.Charge:
                FlyToward(head + PixelOffset.FromWhole(0, -32), 4, Hard);
                if (_energyLeft != 0)
                    return false;
                Play("taking_fatal_blow", restart: true);
                Velocity = PixelVelocity.Zero;
                (_phase, _timer) = (Phase.TakeFinalBlow, 17);
                _struckAt = Position;
                Sound(Values.DeathSound);
                mother.PutLightsOut();
                Room.Session.Sounds.RequestMusic("");
                return true;

            case Phase.TakeFinalBlow:
                Velocity = Velocity.WithY(Velocity.Y - Pixels.FromNumber(1 / 256.0));
                PlaceAt(_struckAt + shake);
                if (--_timer > 0)
                    return false;
                PlaceAt(_struckAt);
                (_phase, _timer) = (Phase.PlaySamusTheme, 57);
                return true;

            case Phase.PlaySamusTheme:
                if (--_timer > 0)
                    return false;
                Compatibility.CartridgeSounds.Of(Room.Session).AskMusicSet("samus_theme_upper_crateria");
                if (SamusThemeMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(SamusThemeMusic);
                (_phase, _timer) = (Phase.PrepareSamus, 13);
                return true;

            case Phase.PrepareSamus:
                if (--_timer > 0)
                    return false;
                // Only a drained Samus is frozen as she takes in the hyper beam: the cartridge sets no pose here, only
                // the picture of her drained animation, so one who got away from the drain is left as she is.
                if (samus.State is DrainedState heldDrained)
                    heldDrained.Put(DrainedState.Pose.Frozen);
                _samusGlow = SamusGlow.WhenItHasFallenToHer;
                _phase = Phase.DeathSequence;
                return false;

            case Phase.DeathSequence:
                StepSamusGlow(samus);
                // It sinks, slowing across.
                Pixels across = Velocity.X.Abs() - Pixels.FromNumber(0.125);
                across = across.IsNegative ? Pixels.Zero : Velocity.X.IsNegative ? -across : across;
                Velocity = new PixelVelocity(across, Velocity.Y + Pixels.FromNumber(1 / 128.0));
                if (FadeToBlack())
                {
                    Visual?.SetShown(false);
                    (_phase, _timer) = (Phase.PauseAfterFade, 132);
                    return false;
                }

                if (_blasts.Step() is { } from)
                {
                    Leave(Values.ExplosionEffect, Position + from);
                    Sound(Values.ExplosionSound);
                }

                Visual?.SetShown(Updates % 2 != 0);
                return false;

            case Phase.PauseAfterFade:
                StepSamusGlow(samus);
                if (--_timer > 0)
                    return false;
                (_phase, _timer) = (Phase.LetSamusGlow, 177);
                return true;

            case Phase.LetSamusGlow:
                if (--_timer > 0)
                    return false;
                (_phase, _lightsShown) = (Phase.LightsReturn, 0);
                return true;

            case Phase.LightsReturn:
                // Each update shows the next step of the lights' coming back, the first on the update the glow's wait
                // ran out; the update after the last ends the scene.
                if (_lightsShown < mother.LightsBackSteps)
                {
                    mother.ShowLightsBack(_lightsShown++);
                    return false;
                }

                mother.BeginThirdPhase();
                // Samus stops glowing, is released and gets to her feet, and has the hyper beam.
                if (samus.State is DrainedState drained)
                {
                    drained.Glows = false;
                    drained.Put(DrainedState.Pose.Released);
                }

                ((Samus)samus).GiveHyperBeam();
                Vanish();
                return false;

            default:
                throw new InvalidOperationException($"The giant Metroid has no step {_phase}.");
        }
    }

    /// <summary>It rises from her head to the ceiling, and from there sets off for Samus, who sinks to her knees.</summary>
    /// <param name="samus">The player, put on her knees once it is there.</param>
    /// <param name="head">Where Mother Brain's head is, straight above which it rises.</param>
    protected virtual void RiseToCeiling(Player samus, PixelPosition head)
    {
        var target = new PixelPosition(head.X, Pixels.Zero);
        FlyToward(target, 16, Hard);
        if (!IsAt(target, 4))
            return;
        PutSamus(samus, DrainedState.Pose.Kneeling);
        (_phase, _leg) = (Phase.MoveToSamus, 0);
    }

    /// <summary>Samus begins to glow once it has fallen nearly to her, and the glow slows as it goes on.</summary>
    /// <param name="samus">The player; one no longer drained has no glow from it.</param>
    protected virtual void StepSamusGlow(Player samus)
    {
        if (samus.State is not DrainedState drained)
            return;
        switch (_samusGlow)
        {
            case SamusGlow.None:
                break;
            case SamusGlow.WhenItHasFallenToHer:
                if (Position.Y.Whole + 16 < samus.Position.Y.Whole)
                    break;
                (drained.Glows, drained.GlowHold) = (true, 1);
                _samusGlow = SamusGlow.Slowing;
                break;
            case SamusGlow.Slowing:
                _glowPart += 3;
                if (_glowPart < 256)
                    break;
                _glowPart -= 256;
                drained.GlowHold = Math.Min(drained.GlowHold + 1, 10);
                break;
            default:
                throw new InvalidOperationException($"The glow the giant Metroid gives Samus has no step {_samusGlow}.");
        }
    }

    /// <summary>Once it has sunk far enough it fades to black. Returns whether it has gone.</summary>
    /// <returns>True once it is black and gone.</returns>
    protected virtual bool FadeToBlack()
    {
        if (Position.Y.Whole < 128)
            return false;
        if (--_fadeWait > 0)
            return false;
        _fadeWait = 9;
        if (_fadeStep < _fade.Count)
            (_fadeShown, _coloursChanged) = (_fadeStep, true);
        return ++_fadeStep > _fade.Count;
    }

    /// <summary>
    /// Shows it in the colours it arrives in, with its fade to black over them once that has begun, as soon as it
    /// shows a picture to work them out by.
    /// </summary>
    protected virtual void ShowOwnColours()
    {
        if (!_coloursChanged || Visual is not { Picture.Length: > 0 } visual)
            return;
        IReadOnlyList<ColourSwap> swaps = _arrived.On(visual);
        if (_fadeShown is { } step)
            swaps = CartridgeColours.LaidOver(swaps, _fade[step].On(visual));
        visual.Recolour(OwnColours, swaps);
        _coloursChanged = false;
    }

    /// <summary>
    /// Puts a drained Samus in a pose; one who had got up is drained again, the cartridge setting only her pose: what
    /// she was doing goes on moving her beneath it.
    /// </summary>
    /// <param name="samus">Samus, drained already or up again, who is left drained.</param>
    /// <param name="pose">The pose of a drained Samus they are put in.</param>
    protected virtual void PutSamus(Player samus, DrainedState.Pose pose)
    {
        if (samus.State is DrainedState drained)
            drained.Put(pose);
        else
            samus.ChangeState(DrainedState.Of(samus, pose, canStand: false, movesAs: samus.State));
    }

    /// <summary>Draws it toward a place.</summary>
    /// <param name="target">The place in the room.</param>
    /// <param name="divisor">How gently it is drawn, from 1, the hardest, to 16: its pull is its distance from the place over this.</param>
    /// <param name="wrongWayKick">What more turns it about each update it flies away from the place across, out of view.</param>
    protected virtual void FlyToward(PixelPosition target, int divisor, Pixels wrongWayKick) =>
        Velocity = GradualFlight.Toward(Position, Velocity, target, divisor, wrongWayKick, Room.Session.Camera.View);

    /// <summary>Whether it is over a place, give or take <paramref name="reach"/> pixels beyond its own.</summary>
    /// <param name="place">The place in the room.</param>
    /// <param name="reach">How far past its own size the place may lie, across and down, in pixels.</param>
    /// <returns>True while it is over the place.</returns>
    protected virtual bool IsAt(PixelPosition place, int reach) =>
        Math.Abs(place.X.Whole - Position.X.Whole) <= reach + Reach && Math.Abs(place.Y.Whole - Position.Y.Whole) <= reach + Reach;

    /// <summary>Whether it touches Samus. One who has just been hurt it cannot touch.</summary>
    /// <param name="samus">Samus, whose body's rectangle is measured from her middle against its reach.</param>
    /// <returns>True while it touches her.</returns>
    protected virtual bool Touches(Player samus)
    {
        if (samus.IsInvincible)
            return false;
        PixelRect body = samus.BodyRect;
        return Axis(samus.Position.X.Whole, Position.X.Whole, body.Width / 2) && Axis(samus.Position.Y.Whole, Position.Y.Whole, body.Height / 2);

        static bool Axis(int hers, int its, int herReach)
        {
            int apart = Math.Abs(hers - its);
            return apart < herReach || apart - herReach < Reach;
        }
    }

    /// <summary>
    /// Closes the last of the way to a place, gaining speed toward it and stopping dead as it gets there. Returns
    /// whether it is there, across and down.
    /// </summary>
    /// <param name="target">The place in the room, whose whole pixels are asked.</param>
    /// <param name="gain">How much speed it gains toward the place each update, across and down apart, up to five pixels.</param>
    /// <returns>True once it is there.</returns>
    protected virtual bool CloseOn(PixelPosition target, Pixels gain)
    {
        (bool thereAcross, Pixels across) = Close(Position.X.Whole, target.X.Whole, Velocity.X, gain, stopsOnIt: false);
        (bool thereDown, Pixels down) = Close(Position.Y.Whole, target.Y.Whole, Velocity.Y, gain, stopsOnIt: true);
        Velocity = new PixelVelocity(across, down);
        return thereAcross && thereDown;

        static (bool There, Pixels Speed) Close(int at, int target, Pixels speed, Pixels gain, bool stopsOnIt)
        {
            Pixels most = Pixels.FromWhole(5);
            int apart = at - target;
            if (apart == 0 && stopsOnIt)
                return (true, speed);
            if (apart < 0)
            {
                speed = speed + gain > most ? most : speed + gain;
                if (at + speed.Whole < target)
                    return (false, speed);
            }
            else
            {
                speed = speed - gain < -most ? -most : speed - gain;
                if (at + speed.Whole - target > 0)
                    return (false, speed);
            }

            return (true, Pixels.Zero);
        }
    }

    /// <summary>
    /// Flies it along a heading that turns toward a heading and stops there, at a speed that moves toward a speed.
    /// Headings are in 256ths of a 256th of a turn, from straight down toward the right.
    /// </summary>
    /// <param name="turn">How much is taken off its heading this update, which turns it back toward straight down.</param>
    /// <param name="target">The heading it turns no further than.</param>
    /// <param name="speed">The speed it moves toward, by an eighth of a pixel an update.</param>
    protected virtual void Swoop(int turn, int target, Pixels speed)
    {
        Pixels step = Pixels.FromNumber(0.125);
        if (_speed != speed)
            _speed = speed < _speed ? (_speed - step < speed ? speed : _speed - step) : (_speed + step > speed ? speed : _speed + step);
        int full = Turns.PerTurn * 256;
        int turned = _heading - turn;
        int ahead = ((turned - target) % full + full + full / 2) % full - full / 2;
        _heading = ahead >= 0 ? ((turned % full) + full) % full : target;
        // Each part is the speed in 256ths of a pixel along the heading's coarse sine, as the cartridge splits it.
        int angle = Turns.Wrap(_heading >> 8);
        int speedIn256ths = _speed.Whole * 256 + _speed.Fraction / 256;
        Velocity = new PixelVelocity(
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, angle)),
            CartridgeAngles.From256ths(CartridgeAngles.SpeedAlong(speedIn256ths, angle + Turns.PerTurn / 4)));
    }

    /// <summary>
    /// Leaves an effect, if it is named: its dust and its blasts, each one of the enemies' shots on the cartridge, which
    /// holds one of the room's places while it plays and is not made with none free. It is gone on an update of its own
    /// that finds it outside the view, as the cartridge's dust and blasts are.
    /// </summary>
    /// <param name="effect">The data file of the effect's timeline; empty for nothing to be left.</param>
    /// <param name="at">Where in the room it is left.</param>
    protected virtual void Leave(string effect, PixelPosition at)
    {
        if (effect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, effect), at, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
    }
}
