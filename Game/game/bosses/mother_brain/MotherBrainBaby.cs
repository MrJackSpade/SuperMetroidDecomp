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

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrainBaby> _phase;

    /// <summary>Whether the step of its stage asked for the next to be played on this update too.</summary>
    private bool _again;

    /// <summary>Where Mother Brain's head was as this update began.</summary>
    private PixelPosition _motherHead;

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

    /// <summary>How the glow it gives Samus stands, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrainBaby> _samusGlow;

    /// <summary>Makes it, in the first of its stages.</summary>
    public MotherBrainBaby()
    {
        _phase = new StateMachine<MotherBrainBaby>(this, new DashOntoScreen());
        _samusGlow = new StateMachine<MotherBrainBaby>(this, new None());
    }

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
        _timer = 249;
        _phase.ChangeTo(new DashOntoScreen());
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

        if (_pendingCries != 0 && _phase.Current is HealSamus or ShieldSamus)
        {
            _pendingCries = 0;
            Sound(Values.CrySound);
        }

        // Once it touches her it closes the last of the way and settles on her.
        if (_phase.Current is LatchOntoSamus && Touches(samus) && CloseOn(samus.Position + OnSamus, Gentle))
        {
            Velocity = PixelVelocity.Zero;
            _phase.ChangeTo(new HealSamus());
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
        _motherHead = head;
        _phase.Step();
        return _again;
    }

    /// <summary>It waits out of view while Mother Brain's last beam gathers.</summary>
    private sealed class DashOntoScreen : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            (baby._heading, baby._speed) = (216 * 256, Pixels.FromWhole(10));
            baby._timer = 11;
            baby._phase.ChangeTo(new CurveTowardHead());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It swoops in, curving slowly.</summary>
    private sealed class CurveTowardHead : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            baby.Swoop(384, 176 * 256, Pixels.FromWhole(10));
            if (--baby._timer <= 0)
            {
                baby._timer = 10;
                baby._phase.ChangeTo(new GetInHerFace());
            }
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It curves hard up toward Mother Brain's head, faster.</summary>
    private sealed class GetInHerFace : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            baby.Swoop(1536, 130 * 256, Pixels.FromWhole(14));
            if (!baby.IsAt(head, 4) && --baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._phase.ChangeTo(new LatchOntoMotherBrain());
            baby.PutSamus(samus, DrainedState.Pose.Standing);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is drawn onto the top of her head.</summary>
    private sealed class LatchOntoMotherBrain : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            baby.FlyToward(head + OnHerHead, 16, Hard);
            if (baby.IsAt(head + OnHerHead, 8))
                baby._phase.ChangeTo(new SetMotherBrainStumbling());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It has her stumble back a step.</summary>
    private sealed class SetMotherBrainStumbling : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            mother.StumbleFromBaby();
            baby._phase.ChangeTo(new BeginDraining());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It closes the last of the way to her head, and begins to drain her there.</summary>
    private sealed class BeginDraining : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            if (!baby.CloseOn(head + OnHerHead, Pixels.FromWhole(2)))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Velocity = PixelVelocity.Zero;
            baby.PlaceAt(head + OnHerHead);
            baby.Play("draining_mother_brain", restart: true);
            baby._phase.ChangeTo(new WaitForCorpse());
            mother.BeDrainedByBaby();
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It drains her until she is lifeless.</summary>
    private sealed class WaitForCorpse : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            PixelOffset shake = ShakeOffsets[baby.Updates / 2 % 4];
            baby.PlaceAt(head + shake + OnHerHead);
            if (mother.IsDrainedLifeless)
            {
                baby._timer = 65;
                baby._phase.ChangeTo(new StopDraining());
            }
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It holds on to her a while longer.</summary>
    private sealed class StopDraining : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            baby.PlaceAt(head + OnHerHead);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Play("idle_pulse", restart: true);
            baby._timer = 33;
            baby._phase.ChangeTo(new LetGo());
            baby.Velocity = PixelVelocity.Zero;
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It lets go of her with a puff of dust, and begins to rise.</summary>
    private sealed class LetGo : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            if (--baby._timer <= 0)
            {
                foreach (PixelOffset dust in ReleaseDust)
                    baby.Leave(baby.Values.DustEffect, head + dust);
                baby._phase.ChangeTo(new MoveToCeiling());
            }

            baby.RiseToCeiling(samus, head);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It rises to the ceiling.</summary>
    private sealed class MoveToCeiling : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            baby.RiseToCeiling(samus, head);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It flies its way to Samus, crying now and then.</summary>
    private sealed class MoveToSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if ((baby.Random.Last.Number & 0xFFF) >= 4000)
                baby.Sound(baby.Values.RemorseCrySound);
            (PixelPosition target, Pixels kick) = Route[baby._leg];
            baby.FlyToward(target, 16, kick);
            if (!baby.IsAt(target, 4))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            if (baby._leg + 1 < Route.Length)
                baby._leg++;
            else
                baby._phase.ChangeTo(new LatchOntoSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is drawn to Samus until it settles on her.</summary>
    private sealed class LatchOntoSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.FlyToward(samus.Position + OnSamus, 16, Hard);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It gives her energy, one each update, until she is full, and fills her reserve.</summary>
    private sealed class HealSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelOffset shake = ShakeOffsets[baby.Updates / 2 % 4];
            baby.PlaceAt(samus.Position + shake + OnSamus);
            Inventory inventory = samus.Inventory;
            if (inventory.Amount(Inventory.Energy) >= 81 && baby.Room.EnemyPasses % 8 == 0 && baby.Values.HealSound.Length > 0)
                baby.Room.Sounds.Request(baby.Values.HealSound, channel: "pickups", priority: SoundPriority.Low, from: baby);
            samus.Restore(Inventory.Energy, 1);
            if (!inventory.IsFull(Inventory.Energy))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            samus.RestoreAll(Amounts.ReserveEnergy);
            baby._phase.ChangeTo(new ShieldSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It stays on her and takes Mother Brain's rings, until it can take no more.</summary>
    private sealed class ShieldSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            if (baby._ringShake > 0)
            {
                PixelOffset jolt = ShakeOffsets[baby._ringShake / 2 % 4];
                baby.PlaceAt(samus.Position + jolt + jolt + OnSamus);
            }

            if (baby._energyLeft != 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._energyLeft = 320;
            baby._phase.ChangeTo(new ReleaseSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It lets go of her, and tells Mother Brain so.</summary>
    private sealed class ReleaseSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            mother.PrepareForLastBabyAttack();
            baby._phase.ChangeTo(new StareDown());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It rises over Samus.</summary>
    private sealed class StareDown : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var stare = PixelPosition.FromWhole(samus.Position.X.Whole - 4, 96);
            baby.FlyToward(stare, 16, Gentle);
            if (baby.IsAt(stare, 4))
                baby._phase.ChangeTo(new FlyToRightEdge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It flies to the room's right edge.</summary>
    private sealed class FlyToRightEdge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            var edge = PixelPosition.FromWhole(272, 64);
            baby.FlyToward(edge, 16, Gentle);
            if (baby.IsAt(edge, 4))
                baby._phase.ChangeTo(new MoveToChargeStart());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It drops to where its charge starts, and has Mother Brain fire her last volley.</summary>
    private sealed class MoveToChargeStart : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            var start = PixelPosition.FromWhole(305, 160);
            baby.FlyToward(start, 16, Gentle);
            if (!baby.IsAt(start, 4))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._energyLeft = 79;
            mother.FireLastBabyAttack();
            baby._phase.ChangeTo(new BeginCharge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It sets off toward her.</summary>
    private sealed class BeginCharge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            var aim = PixelPosition.FromWhole(290, 128);
            baby.FlyToward(aim, 6, Hard);
            if (baby.IsAt(aim, 4))
                baby._phase.ChangeTo(new Charge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It charges her, until her rings have killed it.</summary>
    private sealed class Charge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            baby.FlyToward(head + PixelOffset.FromWhole(0, -32), 4, Hard);
            if (baby._energyLeft != 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Play("taking_fatal_blow", restart: true);
            baby.Velocity = PixelVelocity.Zero;
            baby._timer = 17;
            baby._phase.ChangeTo(new TakeFinalBlow());
            baby._struckAt = baby.Position;
            baby.Sound(baby.Values.DeathSound);
            mother.PutLightsOut();
            baby.Room.Sounds.RequestMusic("");
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It shakes where it was struck, the room dark and silent.</summary>
    private sealed class TakeFinalBlow : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelOffset shake = ShakeOffsets[baby.Updates / 2 % 4];
            baby.Velocity = baby.Velocity.WithY(baby.Velocity.Y - Pixels.FromNumber(1 / 256.0));
            baby.PlaceAt(baby._struckAt + shake);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.PlaceAt(baby._struckAt);
            baby._timer = 57;
            baby._phase.ChangeTo(new PlaySamusTheme());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It begins to sink, and the music that plays for Samus is asked for at the end of it.</summary>
    private sealed class PlaySamusTheme : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            Compatibility.CartridgeSounds.Of(baby.Room.Session).AskMusicSet(Game.Data.MusicSets.SamusThemeUpperCrateria);
            if (baby.SamusThemeMusic.Length > 0)
                baby.Room.Sounds.RequestMusic(baby.SamusThemeMusic);
            baby._timer = 13;
            baby._phase.ChangeTo(new PrepareSamus());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>Samus is held still to take in what it leaves her.</summary>
    private sealed class PrepareSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            // Only a drained Samus is frozen as she takes in the hyper beam: the cartridge sets no pose here, only
            // the picture of her drained animation, so one who got away from the drain is left as she is.
            ((IDrained)samus).PoseDrained(DrainedState.Pose.Frozen);
            baby._samusGlow.ChangeTo(new WhenItHasFallenToHer());
            baby._phase.ChangeTo(new DeathSequence());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It sinks, flickering and bursting, and fades to black.</summary>
    private sealed class DeathSequence : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.StepSamusGlow(samus);
            // It sinks, slowing across.
            Pixels across = baby.Velocity.X.Abs() - Pixels.FromNumber(0.125);
            across = across.IsNegative ? Pixels.Zero : baby.Velocity.X.IsNegative ? -across : across;
            baby.Velocity = new PixelVelocity(across, baby.Velocity.Y + Pixels.FromNumber(1 / 128.0));
            if (baby.FadeToBlack())
            {
                baby.Visual?.SetShown(false);
                baby._timer = 132;
                baby._phase.ChangeTo(new PauseAfterFade());
                baby._again = false;
                return baby._phase.Current;
            }

            if (baby._blasts.Step() is { } from)
            {
                baby.Leave(baby.Values.ExplosionEffect, baby.Position + from);
                baby.Sound(baby.Values.ExplosionSound);
            }

            baby.Visual?.SetShown(baby.Updates % 2 != 0);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is gone from sight, and Samus's glow slows on.</summary>
    private sealed class PauseAfterFade : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.StepSamusGlow(samus);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._timer = 177;
            baby._phase.ChangeTo(new LetSamusGlow());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>Samus glows on as she is.</summary>
    private sealed class LetSamusGlow : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._lightsShown = 0;
            baby._phase.ChangeTo(new LightsReturn());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>The room's lights come back, after which Samus has the hyper beam and Mother Brain fights on.</summary>
    private sealed class LightsReturn : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            MotherBrain mother = baby._mother!;
            // Each update shows the next step of the lights' coming back, the first on the update the glow's wait
            // ran out; the update after the last ends the scene.
            if (baby._lightsShown < mother.LightsBackSteps)
            {
                mother.ShowLightsBack(baby._lightsShown++);
                baby._again = false;
                return baby._phase.Current;
            }

            mother.BeginThirdPhase();
            // Samus stops glowing, is released and gets to her feet, and has the hyper beam.
            var her = (IDrained)samus;
            her.EndDrainedGlow();
            her.PoseDrained(DrainedState.Pose.Released);

            ((ITakesTheHyperBeam)samus).GiveHyperBeam();
            baby.Vanish();
            baby._again = false;
            return baby._phase.Current;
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
        _leg = 0;
        _phase.ChangeTo(new MoveToSamus());
    }

    /// <summary>Samus begins to glow once it has fallen nearly to her, and the glow slows as it goes on.</summary>
    /// <param name="samus">The player; one no longer drained has no glow from it.</param>
    protected virtual void StepSamusGlow(Player samus)
    {
        var drained = (IDrained)samus;
        if (!drained.IsDrained)
            return;
        _samusGlow.Step();
    }

    /// <summary>It gives her none yet.</summary>
    private sealed class None : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            return baby._samusGlow.Current;
        }
    }

    /// <summary>She is to glow once it has sunk nearly to her.</summary>
    private sealed class WhenItHasFallenToHer : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var drained = (IDrained)samus;
            if (baby.Position.Y.Whole + 16 < samus.Position.Y.Whole)
                return baby._samusGlow.Current;
            drained.BeginDrainedGlow();
            baby._samusGlow.ChangeTo(new Slowing());
            return baby._samusGlow.Current;
        }
    }

    /// <summary>She glows, each colour held longer as time goes on.</summary>
    private sealed class Slowing : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var drained = (IDrained)samus;
            baby._glowPart += 3;
            if (baby._glowPart < 256)
                return baby._samusGlow.Current;
            baby._glowPart -= 256;
            drained.SlowDrainedGlow(10);
            return baby._samusGlow.Current;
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
        ((IDrained)samus).BeDrainedIn(pose);
    }

    /// <summary>Draws it toward a place.</summary>
    /// <param name="target">The place in the room.</param>
    /// <param name="divisor">How gently it is drawn, from 1, the hardest, to 16: its pull is its distance from the place over this.</param>
    /// <param name="wrongWayKick">What more turns it about each update it flies away from the place across, out of view.</param>
    protected virtual void FlyToward(PixelPosition target, int divisor, Pixels wrongWayKick) =>
        Velocity = GradualFlight.Toward(Position, Velocity, target, divisor, wrongWayKick, Room.Camera.View);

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
        Velocity = CartridgeAngles.AlongHeadingFromDown(CartridgeAngles.In256ths(_speed), angle);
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
            Compatibility.EnemyEffects.Leave(Room, effect, at);
    }
}
