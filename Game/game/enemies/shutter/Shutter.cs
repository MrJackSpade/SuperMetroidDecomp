using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shutter: a solid slab that slides up or down a set way and stops, and Samus can ride. What sets it off is a
/// setting: time passing, Samus coming near, nothing at all, or being struck, once or every time. It may rest at
/// each end and go back. The shootable shutter, the Kamer and the shutter that can be destroyed are all this, with
/// their own settings and data; the one that can be destroyed has health like any enemy. A power bomb's blast
/// strikes any of them and harms none.
/// </summary>
/// <remarks>Its timeline is "idle".</remarks>
[ModOverridable]
public partial class Shutter : Enemy
{
    /// <inheritdoc/>
    public override ShutterValues Values => (ShutterValues)base.Values;

    /// <inheritdoc/>
    protected override ShutterValues NewValues() => new();

    /// <summary>What sets a shutter moving.</summary>
    public enum Triggers
    {
        /// <summary>A set time passing.</summary>
        Timer,

        /// <summary>Samus coming within a set distance across.</summary>
        SamusNear,

        /// <summary>Nothing: it moves at once.</summary>
        AtOnce,

        /// <summary>Being struck, the first time only.</summary>
        StruckOnce,

        /// <summary>Being struck, every time; each time it goes the other way.</summary>
        StruckEachTime,
    }

    /// <summary>What sets it moving.</summary>
    [Export]
    public virtual Triggers Trigger { get; set; }

    /// <summary>For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across.</summary>
    [Export]
    public virtual int TriggerAmount { get; set; }

    /// <summary>Whether it first moves up, not down.</summary>
    [Export]
    public virtual bool MovesUpFirst { get; set; }

    /// <summary>How fast it moves, in pixels an update.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1;

    /// <summary>How far it travels, in pixels.</summary>
    [Export]
    public virtual int Travel { get; set; } = 32;

    /// <summary>How many updates it rests after moving up before going back; negative to stay.</summary>
    [Export]
    public virtual int RestAfterUp { get; set; } = -1;

    /// <summary>How many updates it rests after moving down before going back; negative to stay.</summary>
    [Export]
    public virtual int RestAfterDown { get; set; } = -1;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Shutter> _doing;

    /// <summary>A shutter, still until its room says what sets it moving.</summary>
    public Shutter() => _doing = new StateMachine<Shutter>(this, new Still());

    /// <summary>How many updates a timer's count goes round in.</summary>
    private const int TimerTurn = 0x10000;

    /// <summary>For one on a timer: the updates left before it sets off.</summary>
    private int _timer;

    /// <summary>The updates left of its rest at an end of its travel.</summary>
    private int _rest;

    /// <summary>The height in the room of the top of its travel, in pixels.</summary>
    private int _top;

    /// <summary>The height in the room of the bottom of its travel, in pixels.</summary>
    private int _bottom;

    /// <summary>For one set off by the first strike only: whether that strike has come.</summary>
    private bool _struckOnce;

    /// <summary>For one set off by being struck: whether the next strike that moves it sends it up.</summary>
    private bool _nextStrikeUp;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A power bomb's blast only strikes a shutter, the one that can be destroyed too: the cartridge's shutters
        // answer the blast with their own reaction (`$A2:F0B6`) in place of the harm other enemies take of it. It
        // strikes on every update it reaches them, and, as everything it reaches, they act from then on wherever
        // the view is.
        if (hit.Carries(new HitKind(HitKinds.PowerBomb)))
        {
            AlwaysActive = true;
            React();
            return HitResult.Ignored;
        }

        // One with health is hurt like any enemy; either way a strike may set it off.
        HitResult result = base.TakeHit(hit, part);
        if (!IsDead)
            React();
        return result;
    }

    /// <summary>
    /// Its touch does Samus no harm, as the cartridge's does none: to touch it is to strike it, and may set it off.
    /// </summary>
    /// <param name="part">The collider of its that met her, which makes no difference.</param>
    protected override void Touch(Collider part) => React();

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        int home = Position.Y.Whole;
        (_top, _bottom) = MovesUpFirst ? (home - Travel, home) : (home, home + Travel);
        (_struckOnce, _nextStrikeUp, _timer) = (false, MovesUpFirst, TriggerAmount);
        _doing.ChangeTo(Trigger switch
        {
            Triggers.Timer => new WaitForTimer(),
            Triggers.SamusNear => new WaitForSamus(),
            Triggers.AtOnce => new Activate(),
            Triggers.StruckOnce or Triggers.StruckEachTime => new Still(),
            _ => throw new InvalidOperationException($"A shutter has no trigger {Trigger}."),
        });
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();

        // One not moving is struck by her body while that is an attack and rests against it, as the screw attack's does.
        if (_doing.Current is not Moving && PlayerRestsAgainstIt() && Room.Player.BodyPowers.Any(power => power.IsActive))
            React();
    }

    /// <summary>It counts down to setting off.</summary>
    private sealed class WaitForTimer : State<Shutter>
    {
        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            // The count is taken down before it is looked at and goes round below nought, as the cartridge's
            // does (`$A2:EF15`): a wait of nought is the longest there is, not none.
            shutter._timer = (shutter._timer - 1 + TimerTurn) % TimerTurn;
            if (shutter._timer != 0)
                return this;
            shutter._timer = shutter.TriggerAmount;
            shutter.SetOff();
            return shutter._doing.Current;
        }
    }

    /// <summary>It waits for Samus to come near across.</summary>
    private sealed class WaitForSamus : State<Shutter>
    {
        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            if (Math.Abs(shutter.Room.Player.Position.X.Whole - shutter.Position.X.Whole) < shutter.TriggerAmount)
                shutter.SetOff();
            return shutter._doing.Current;
        }
    }

    /// <summary>It sets off on its next turn.</summary>
    private sealed class Activate : State<Shutter>
    {
        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            shutter.SetOff();
            return shutter._doing.Current;
        }
    }

    /// <summary>It stays where it is, and only being struck may move it.</summary>
    private sealed class Still : State<Shutter>
    {
        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            return this;
        }
    }

    /// <summary>It slides up or down.</summary>
    /// <param name="up">Whether it slides up.</param>
    private sealed class Moving(bool up) : State<Shutter>
    {
        /// <inheritdoc/>
        public override string Name => up ? "MovingUp" : "MovingDown";

        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            shutter.Move(up);
            return shutter._doing.Current;
        }
    }

    /// <summary>It rests at an end of its travel before it goes back.</summary>
    /// <param name="afterUp">Whether it rests at the top.</param>
    private sealed class Stopped(bool afterUp) : State<Shutter>
    {
        /// <inheritdoc/>
        public override string Name => afterUp ? "StoppedAfterUp" : "StoppedAfterDown";

        /// <inheritdoc/>
        public override State<Shutter> Step(Shutter shutter)
        {
            if (shutter._rest > 0 && --shutter._rest > 0)
                return this;

            // One that waits for Samus waits again before each move in its first direction.
            shutter._doing.ChangeTo(shutter.Trigger == Triggers.SamusNear && shutter.MovesUpFirst != afterUp ? new WaitForSamus() : new Moving(!afterUp));
            shutter.SoundIfInView();
            return shutter._doing.Current;
        }
    }

    /// <summary>Starts it sliding in its first direction, and is heard if it is in view.</summary>
    protected virtual void SetOff()
    {
        _doing.ChangeTo(new Moving(MovesUpFirst));
        SoundIfInView();
    }

    /// <summary>
    /// Slides it one update's way and stops it at the end of its travel. Whoever stood on it before it moved goes
    /// with it by the whole pixels it moved; it pushes no one out of its way.
    /// </summary>
    /// <param name="up">Whether it slides up, to the top of its travel, and not down to the bottom.</param>
    protected virtual void Move(bool up)
    {
        MoveWithRider(Riding.FeetAbove, () => Position += new PixelOffset(Pixels.Zero, Pixels.FromNumber(up ? -Speed : Speed)));
        bool arrived = up ? Position.Y.Whole <= _top : Position.Y.Whole >= _bottom;
        if (!arrived)
            return;
        int rest = up ? RestAfterUp : RestAfterDown;
        if (rest < 0)
        {
            _doing.ChangeTo(new Still());
            return;
        }

        _rest = rest + 1;
        _doing.ChangeTo(new Stopped(up));
    }

    /// <summary>What being struck does to it.</summary>
    protected virtual void React()
    {
        if (Trigger is not (Triggers.StruckOnce or Triggers.StruckEachTime))
        {
            SoundIfInView();
            return;
        }

        if (Trigger == Triggers.StruckOnce)
        {
            if (_struckOnce)
                return;
            _struckOnce = true;
        }

        if (_doing.Current is Moving)
            return;
        _doing.ChangeTo(new Moving(_nextStrikeUp));
        _nextStrikeUp = !_nextStrikeUp;
        SoundIfInView();
    }

    /// <summary>Sounds its start only while its middle is in the enemies' view.</summary>
    protected virtual void SoundIfInView()
    {
        if (Room.IsInView(Position.X.Whole, Position.Y.Whole))
            Sound(Values.ActivationSound);
    }
}
