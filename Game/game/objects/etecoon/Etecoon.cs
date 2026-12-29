using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World.Objects;
using Godot;

namespace Game.Objects;

/// <summary>
/// One of the three Etecoons that show Samus the wall jump. It sleeps until she comes level with it, flexes, hops,
/// and when she is near runs to the shaft and climbs it, kicking off one wall and then the other. At the top it
/// hops in place to show how it is done; by its route, it may hop on for ever, run off on a long leap across the
/// gap when Samus comes close, or come back down and climb again. Asleep or flexing, it does nothing while a door's
/// passage lasts.
/// </summary>
/// <remarks>
/// Its timelines are "starting_crouch", "flexing", "hopping_left", "hopping_right", "continue_hopping_left",
/// "continue_hopping_right", "hop_from_crest", "look_right_then_run_left", "look_left_then_run_right",
/// "begin_running_left", "begin_running_right", "running_left", "running_right", "jumping_right",
/// "clinging_to_right_wall", "clinging_to_left_wall", "wall_jump_left" and "wall_jump_right".
/// </remarks>
[ModOverridable]
public partial class Etecoon : Creature
{
    /// <inheritdoc/>
    public override EtecoonValues Values => (EtecoonValues)base.Values;

    /// <inheritdoc/>
    protected override EtecoonValues NewValues() => new();

    /// <summary>What an Etecoon does once it has climbed the shaft.</summary>
    public enum Routes
    {
        /// <summary>It runs left to where the lesson is given, hops four times, and goes back down to climb again.</summary>
        RunLeftToTeachingStart,

        /// <summary>It runs right to where the lesson is given, hops four times, and goes back down to climb again.</summary>
        RunRightToTeachingStart,

        /// <summary>It hops where it lands for as long as it is left to, and takes the long leap when Samus comes close.</summary>
        TeachAtOnce,
    }

    /// <summary>What it does once it has climbed the shaft.</summary>
    [Export]
    public virtual Routes Route { get; set; }

    /// <summary>
    /// Whether it cries the Etecoons' theme, the item obtained melody, as it wakes: the one that runs left to where the
    /// lesson is given, as on the cartridge (#4742).
    /// </summary>
    protected virtual bool CriesOnWaking => Route == Routes.RunLeftToTeachingStart;

    /// <summary>How far across the room, in pixels, the first lesson is given.</summary>
    [Export]
    public virtual int FirstTeachingX { get; set; } = 537;

    /// <summary>Where its runs to the right start their leaps.</summary>
    [Export]
    public virtual int RunStartX { get; set; } = 600;

    /// <summary>The middle of its long leap.</summary>
    [Export]
    public virtual int LongLeapMiddleX { get; set; } = 680;

    /// <summary>The end of its long leap.</summary>
    [Export]
    public virtual int LongLeapEndX { get; set; } = 840;

    /// <summary>The furthest across it takes the long leap from.</summary>
    [Export]
    public virtual int LongRunFromBefore { get; set; } = 832;

    /// <summary>Samus hears it only when she is at least this far across the room.</summary>
    [Export]
    public virtual int HeardFromSamusX { get; set; } = 256;

    /// <summary>How fast things fall here, in pixels an update each update.</summary>
    [Export]
    public virtual double Gravity { get; set; } = 0.109375;

    /// <summary>The speed a hop or a kick off a wall sends it up at, in pixels an update.</summary>
    private static readonly Pixels Hop = Pixels.FromWhole(-3);

    /// <summary>How fast it goes to the right, on the ground or in the air, in pixels an update.</summary>
    private static readonly Pixels RunRight = Pixels.FromWhole(2);

    /// <summary>How fast it goes to the left, as a number below nothing.</summary>
    private static readonly Pixels RunLeft = Pixels.FromWhole(-2);

    /// <summary>The speed past which its fall gathers no more, in pixels an update.</summary>
    private static readonly Pixels FastestFall = Pixels.FromWhole(5);

    /// <summary>How long it crouches before a hop, and how near counts as near, in updates and pixels.</summary>
    private const int HopCrouch = 11, Near = 64;

    /// <summary>What it is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<Etecoon> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Etecoon()
    {
        _doing = new StateMachine<Etecoon>(this, new Dormant());
    }

    /// <summary>How many updates are left of the wait it is in: its flexing, a crouch, a look at Samus or a cling to a wall.</summary>
    private int _timer;

    /// <summary>How many updates it still stops for because the room shook.</summary>
    private int _quakePause;

    /// <summary>How many hops of the lesson it has done, begun again after the fourth.</summary>
    private int _teachingHops;

    /// <summary>Whether it is on its way to the right, and not to the left.</summary>
    private bool _headsRight;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_timer, _quakePause, _teachingHops, _headsRight) = (0, 0, 0, false);
        _doing.ChangeTo(new Dormant());
        Velocity = PixelVelocity.Zero;
        Play("starting_crouch");
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        // Through a quake's pause it does nothing, and the picture it was showing as the pause began stays.
        if (_quakePause > 0)
        {
            _quakePause--;
            return;
        }

        base.OnStep();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {

        // Asleep or flexing it does nothing while a door's passage lasts, as the cartridge's first function does
        // nothing through one (`$A7:E9AF`): it wakes no sooner than the first update of play in its room, and its
        // flexing is not counted on through the door Samus leaves by.
        if (_doing.Current is Dormant or Flexing && Room.Mode is DoorTransitionMode { PassageBegun: true })
            return;

        _doing.Step();
    }

    /// <summary>Asleep, until Samus comes level with it.</summary>
    private sealed class Dormant : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            if (!etecoon.WithinDown(samus, 128))
                return etecoon._doing.Current;
            if (etecoon.CriesOnWaking)
                etecoon.Sound(etecoon.Values.WakeSound);
            etecoon.Play("flexing", restart: true);
            etecoon._timer = 256;
            etecoon._doing.ChangeTo(new Flexing());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Awake and flexing, before its first hop.</summary>
    private sealed class Flexing : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon.Play("hopping_left", restart: true);
            etecoon._timer = HopCrouch;
            etecoon._doing.ChangeTo(new PreJumpCountdown());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Crouched before a hop where it woke.</summary>
    private sealed class PreJumpCountdown : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon.Velocity = etecoon.Velocity.WithY(Hop);
            etecoon.Play("continue_hopping_left", restart: true);
            etecoon._doing.ChangeTo(new InitialJump());
            etecoon.JumpCry(samus);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Hopping where it woke, over and over until she is near as it lands.</summary>
    private sealed class InitialJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            if (!etecoon.MoveDown())
                return etecoon._doing.Current;
            if (etecoon.Velocity.Y.IsNegative)
            {
                etecoon.Crest();
                return etecoon._doing.Current;
            }

            if (etecoon.WithinDown(samus, Near) && etecoon.WithinAcross(samus, Near))
            {
                // It looks at her, and then runs the other way.
                bool samusLeft = etecoon.SamusIsToItsLeft(samus);
                etecoon.Play(samusLeft ? "look_left_then_run_right" : "look_right_then_run_left", restart: true);
                etecoon.Head(right: samusLeft);
                etecoon._timer = 32;
                etecoon._doing.ChangeTo(new FaceSamusPause());
            }
            else
            {
                etecoon._timer = HopCrouch;
                etecoon._doing.ChangeTo(new PreJumpCountdown());
                etecoon.Play("hopping_left", restart: true);
            }

            return etecoon._doing.Current;
        }
    }

    /// <summary>Looking at her a moment before it runs the other way.</summary>
    private sealed class FaceSamusPause : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon.Play(etecoon._headsRight ? "begin_running_right" : "begin_running_left", restart: true);
            etecoon.Velocity = new PixelVelocity(etecoon._headsRight ? RunRight : RunLeft, Hop);
            etecoon._doing.ChangeTo(etecoon._headsRight ? new RunRightToWall() : new RunLeftToWall());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running left until a wall turns it.</summary>
    private sealed class RunLeftToWall : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            if (!etecoon.MoveAcross())
                return etecoon._doing.Current;
            etecoon.Velocity = etecoon.Velocity.WithX(RunRight);
            etecoon._doing.ChangeTo(new RunRightToWall());
            etecoon.Play("running_right", restart: true);
            etecoon.Head(right: true);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running right until the shaft's wall is just ahead, which it leaps at.</summary>
    private sealed class RunRightToWall : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            // With the shaft's wall just ahead it leaps at it.
            if (etecoon.Room.Terrain.IsSolidIn(etecoon.MovingBody.RoomRect.MovedBy(32, 0), SlopeTreatment.Wall))
            {
                etecoon.Play("jumping_right", restart: true);
                etecoon._doing.ChangeTo(new Airborne());
                return etecoon._doing.Current;
            }

            etecoon.MoveAcross();
            return etecoon._doing.Current;
        }
    }

    /// <summary>In the air in the shaft, on its way to the wall across or to the ground at the top.</summary>
    private sealed class Airborne : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            etecoon.PauseForQuake();
            if (etecoon.MoveAcross())
            {
                // It clings to the wall a moment before kicking off it.
                etecoon.Play(etecoon._headsRight ? "clinging_to_right_wall" : "clinging_to_left_wall", restart: true);
                etecoon.Head(right: !etecoon._headsRight);
                etecoon._timer = 8;
                etecoon._doing.ChangeTo(new WallPause());
                if (samus.Position.X.Whole >= etecoon.HeardFromSamusX)
                    etecoon.Sound(etecoon.Values.WallSound);
                return etecoon._doing.Current;
            }

            if (!etecoon.MoveDown())
                return etecoon._doing.Current;
            etecoon.Play(etecoon._headsRight ? "hopping_left" : "hopping_right", restart: true);
            etecoon._timer = HopCrouch;
            etecoon._doing.ChangeTo(new RouteAfterLanding());
            etecoon.Velocity = etecoon.Velocity.WithY(Hop);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Clinging to a wall before it kicks off it.</summary>
    private sealed class WallPause : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.PauseForQuake();
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon.Play(etecoon._headsRight ? "wall_jump_right" : "wall_jump_left", restart: true);
            etecoon.Velocity = new PixelVelocity(etecoon._headsRight ? RunRight : RunLeft, Hop);
            etecoon._doing.ChangeTo(new Airborne());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Landed at the top, crouched before it goes on by its route.</summary>
    private sealed class RouteAfterLanding : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon.Velocity = etecoon.Velocity.WithY(Hop);
            etecoon.TakeRoute();
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running left to where the first lesson is given.</summary>
    private sealed class MoveLeftToTeachingStart : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.Position.X.Whole < etecoon.FirstTeachingX)
                etecoon.BeginLessonPause();
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running right to where the other lesson is given.</summary>
    private sealed class MoveRightToTeachingStart : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.Position.X.Whole >= etecoon.RunStartX)
                etecoon.BeginLessonPause();
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running right to where its long leap starts.</summary>
    private sealed class RunRightToLongJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.Position.X.Whole < etecoon.RunStartX)
                return etecoon._doing.Current;
            etecoon._doing.ChangeTo(new LongJump());
            etecoon.Velocity = etecoon.Velocity.WithY(Pixels.FromWhole(-4));
            etecoon.Play("jumping_right", restart: true);
            return etecoon._doing.Current;
        }
    }

    /// <summary>In the first half of its long leap.</summary>
    private sealed class LongJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            etecoon.MoveDown();
            if (etecoon.Position.X.Whole < etecoon.LongLeapMiddleX)
                return etecoon._doing.Current;
            etecoon.Play("running_right", restart: true);
            etecoon._doing.ChangeTo(new RunRightAfterLongJump());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Running level across the gap, from the middle of the long leap to its end.</summary>
    private sealed class RunRightAfterLongJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.Position.X.Whole < etecoon.LongLeapEndX)
                return etecoon._doing.Current;
            etecoon.Play("jumping_right", restart: true);
            etecoon._doing.ChangeTo(new LongJumpLanding());
            etecoon.Velocity = etecoon.Velocity.WithY(Pixels.FromWhole(-1));
            return etecoon._doing.Current;
        }
    }

    /// <summary>Coming down from the long leap.</summary>
    private sealed class LongJumpLanding : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.MoveDown())
                etecoon.BeginLessonPause();
            return etecoon._doing.Current;
        }
    }

    /// <summary>Hopping in place to show how it is done.</summary>
    private sealed class TeachingJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.PauseForQuake();
            if (!etecoon.MoveDown())
                return etecoon._doing.Current;
            if (etecoon.Velocity.Y.IsNegative)
            {
                etecoon.Crest();
                return etecoon._doing.Current;
            }

            etecoon._timer = HopCrouch;
            etecoon.Play("hopping_left", restart: true);
            etecoon._doing.ChangeTo(etecoon.Route == Routes.TeachAtOnce && etecoon.Position.X.Whole < etecoon.LongRunFromBefore
                ? new WaitForSamusBeforeLongRun()
                : new IdleBetweenTeachingJumps());
            return etecoon._doing.Current;
        }
    }

    /// <summary>Crouched between those hops.</summary>
    private sealed class IdleBetweenTeachingJumps : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            etecoon.PauseForQuake();
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            etecoon._teachingHops++;
            bool lessonGoesOn = etecoon._teachingHops < 4;
            if (!lessonGoesOn)
                etecoon._teachingHops = 0;
            if (lessonGoesOn || etecoon.Route == Routes.TeachAtOnce)
            {
                etecoon._doing.ChangeTo(new TeachingJump());
                etecoon.Play("continue_hopping_left", restart: true);
            }
            else
            {
                etecoon._doing.ChangeTo(new RunRightToReturnJump());
                etecoon.Play("running_right", restart: true);
                etecoon.Velocity = etecoon.Velocity.WithX(RunRight);
            }

            etecoon.Velocity = etecoon.Velocity.WithY(Hop);
            etecoon.JumpCry(samus);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Crouched between them where the long leap can be taken, which it takes if Samus is close.</summary>
    private sealed class WaitForSamusBeforeLongRun : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            Player samus = etecoon.Room.Player;
            etecoon.PauseForQuake();
            if (--etecoon._timer > 0)
                return etecoon._doing.Current;
            if (etecoon.WithinDown(samus, Near) && etecoon.WithinAcross(samus, 48))
            {
                etecoon.Play("running_right", restart: true);
                etecoon._doing.ChangeTo(new RunRightToLongJump());
                return etecoon._doing.Current;
            }

            etecoon.Velocity = etecoon.Velocity.WithY(Hop);
            etecoon.Play("continue_hopping_left", restart: true);
            etecoon._doing.ChangeTo(new TeachingJump());
            etecoon.JumpCry(samus);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Its lesson over, running right to where it leaps back down.</summary>
    private sealed class RunRightToReturnJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (etecoon.Position.X.Whole < etecoon.RunStartX)
                return etecoon._doing.Current;
            etecoon._doing.ChangeTo(new ReturnJump());
            etecoon.Play("jumping_right", restart: true);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Leaping back down, to climb again.</summary>
    private sealed class ReturnJump : State<Etecoon>
    {
        /// <inheritdoc/>
        public override State<Etecoon> Step(Etecoon etecoon)
        {
            etecoon.MoveAcross();
            if (!etecoon.MoveDown())
                return etecoon._doing.Current;
            etecoon.Velocity = new PixelVelocity(RunLeft, Hop);
            etecoon._doing.ChangeTo(new RunLeftToWall());
            etecoon.Play("running_left", restart: true);
            return etecoon._doing.Current;
        }
    }

    /// <summary>Having climbed the shaft and landed, it does what its route says.</summary>
    protected virtual void TakeRoute()
    {
        switch (Route)
        {
            case Routes.RunLeftToTeachingStart:
                _doing.ChangeTo(new MoveLeftToTeachingStart());
                Play("running_left", restart: true);
                Velocity = Velocity.WithX(RunLeft);
                break;
            case Routes.RunRightToTeachingStart:
                _doing.ChangeTo(new MoveRightToTeachingStart());
                Play("running_right", restart: true);
                Velocity = Velocity.WithX(RunRight);
                break;
            case Routes.TeachAtOnce:
                _doing.ChangeTo(new TeachingJump());
                Play(_headsRight ? "continue_hopping_left" : "continue_hopping_right", restart: true);
                Velocity = Velocity.WithX(RunRight);
                break;
            default:
                throw new InvalidOperationException($"The Etecoon has no route {Route}.");
        }
    }

    /// <summary>Crouches where it has got to, before a hop of the lesson.</summary>
    protected virtual void BeginLessonPause()
    {
        _timer = HopCrouch;
        _doing.ChangeTo(new IdleBetweenTeachingJumps());
        Play("hopping_left", restart: true);
    }

    /// <summary>It has struck its head on the way up: it hangs a moment and comes down.</summary>
    protected virtual void Crest()
    {
        Velocity = Velocity.WithY(Pixels.Zero);
        Play("hop_from_crest", restart: true);
    }

    /// <summary>Sets which way it is on its way, and starts the count of the lesson's hops over; its speed is not changed.</summary>
    /// <param name="right">Whether that is to the right.</param>
    protected virtual void Head(bool right)
    {
        _headsRight = right;
        _teachingHops = 0;
    }

    /// <summary>Cries as it hops, where Samus is far enough across the room to hear it.</summary>
    /// <param name="samus">Samus, whose place across the room is set against <see cref="HeardFromSamusX"/>.</param>
    protected virtual void JumpCry(Player samus)
    {
        if (samus.Position.X.Whole >= HeardFromSamusX)
            Sound(Values.JumpSound);
    }

    /// <summary>While the room shakes it stops what it is doing for a while, holding the picture it is on.</summary>
    protected virtual void PauseForQuake()
    {
        if (Room.ShakeStrength <= 0)
            return;
        _quakePause = 128;
    }

    /// <summary>Moves it across at its speed. Returns whether something stopped it.</summary>
    /// <returns>True where something stopped it.</returns>
    [ModName("move_across_at_speed")]
    protected virtual bool MoveAcross() => MoveAcrossBy(Velocity.X).Blocked;

    /// <summary>Moves it up or down at its speed, which gravity then adds to. Returns whether something stopped it.</summary>
    /// <returns>True where something stopped it.</returns>
    [ModName("move_down_at_speed")]
    protected virtual bool MoveDown()
    {
        Pixels by = Velocity.Y;
        if (Velocity.Y < FastestFall)
            Velocity = Velocity.WithY(Velocity.Y + Pixels.FromNumber(Gravity));
        return MoveDownBy(by).Blocked;
    }

    /// <summary>Whether Samus's middle is nearer than so far across from its own, however far up or down.</summary>
    /// <param name="samus">Samus, whose place is looked at.</param>
    /// <param name="distance">In whole pixels, itself too far.</param>
    /// <returns>True while she is nearer than that.</returns>
    protected virtual bool WithinAcross(Player samus, int distance) => Math.Abs(Position.X.Whole - samus.Position.X.Whole) < distance;

    /// <summary>Whether Samus's middle is nearer than so far up or down from its own, however far across.</summary>
    /// <param name="samus">Samus, whose place is looked at.</param>
    /// <param name="distance">In whole pixels, itself too far.</param>
    /// <returns>True while she is nearer than that.</returns>
    protected virtual bool WithinDown(Player samus, int distance) => Math.Abs(Position.Y.Whole - samus.Position.Y.Whole) < distance;

    /// <summary>Whether Samus is to its left; one straight above or below it counts as to its right.</summary>
    /// <param name="samus">Samus; straight above or below is 32 pixels or more up or down and less than 32 across.</param>
    /// <returns>True while she is.</returns>
    protected virtual bool SamusIsToItsLeft(Player samus)
    {
        PixelOffset to = samus.Position - Position;
        bool straightAboveOrBelow = Math.Abs(to.Y.Whole) >= 32 && Math.Abs(to.X.Whole) < 32;
        return to.X.Whole < 0 && !straightAboveOrBelow;
    }
}
