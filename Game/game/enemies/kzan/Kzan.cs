using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Kzan: a spiked crusher that hangs from the ceiling. It waits, drops faster and faster to the bottom of its run,
/// rests there, and climbs slowly back. Its top can be stood on, and carries whoever stands there; its underside
/// hurts.
/// </summary>
/// <remarks>Its timeline is "idle". Its solid collider is its top and its hitbox its spiked underside.</remarks>
[ModOverridable]
public partial class Kzan : Enemy
{
    /// <inheritdoc/>
    public override KzanValues Values => (KzanValues)base.Values;

    /// <inheritdoc/>
    protected override KzanValues NewValues() => new();

    /// <summary>The speed its drop starts at, as a number of pixels an update.</summary>
    [Export]
    public virtual double FallSpeed { get; set; } = 1;

    /// <summary>How many updates it waits at the top before dropping.</summary>
    [Export]
    public virtual int FallWait { get; set; } = 64;

    /// <summary>How far it drops, in pixels.</summary>
    [Export]
    public virtual int FallDistance { get; set; } = 64;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Kzan> _doing;

    /// <summary>A Kzan, hanging at the top of its run.</summary>
    public Kzan() => _doing = new StateMachine<Kzan>(this, new WaitingToFall());

    /// <summary>The updates left of its wait at the top, counted within sixteen bits, so that one of none goes round to the longest.</summary>
    private int _wait;

    /// <summary>The height in the room it was placed at, in pixels: the top of its run.</summary>
    private int _top;

    /// <summary>The height in the room of the bottom of its run, in pixels.</summary>
    private int _bottom;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        _top = Position.Y.Whole;
        _bottom = _top + FallDistance;
        _wait = FallWait;
    }

    /// <summary>How much lower Samus's middle is taken to be when it is asked whether she stands on a Kzan.</summary>
    private const int StandingBias = 5;

    /// <summary>
    /// Moves it to a height, and gives Samus the whole pixels it went to move by, if she rides it where it then is
    /// (<see cref="Enemy.IsRiddenByPlayer"/>, by its own closeness): her feet need not be at its top, and risen into
    /// it from below with her middle above its own she is carried too. That is all it does to her as it moves: one
    /// it comes down on is not pushed ahead of it, and what it gives her is part of her own move of that update, so
    /// a Samus whose state makes no such move is left where she is.
    /// </summary>
    /// <param name="height">Where in the room it goes to, down from the top, part of a pixel and all.</param>
    protected virtual void MoveTo(Pixels height)
    {
        MoveWithRider(StandingBias, () => Position = Position with { Y = height }, riddenWhereItComes: true);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It hangs at the top of its run.</summary>
    private sealed class WaitingToFall : State<Kzan>
    {
        /// <inheritdoc/>
        public override State<Kzan> Step(Kzan kzan)
        {
            // The wait counts down past nothing and round again, so a wait of none is the longest of all.
            kzan._wait = (kzan._wait - 1) & 0xFFFF;
            if (kzan._wait != 0)
                return this;
            kzan._wait = kzan.FallWait;
            return new Falling(Pixels.FromNumber(kzan.FallSpeed));
        }
    }

    /// <summary>It drops, faster and faster.</summary>
    /// <param name="speed">How fast it drops at first, in pixels an update.</param>
    private sealed class Falling(Pixels speed) : State<Kzan>
    {
        /// <summary>How fast it drops now, in pixels an update.</summary>
        private Pixels _speed = speed;

        /// <inheritdoc/>
        public override State<Kzan> Step(Kzan kzan)
        {
            State<Kzan> next = this;
            Pixels fallen = kzan.Position.Y + _speed;
            if (fallen.Whole >= kzan._bottom)
            {
                fallen = fallen.WithWhole(kzan._bottom);
                next = new WaitingToRise(Countdown.Of(kzan.Values.RiseWait));
                kzan.Sound(kzan.Values.LandingSound);
            }

            kzan.MoveTo(fallen);
            Pixels faster = _speed + Pixels.FromNumber(kzan.Values.FallQuickening), fastest = Pixels.FromNumber(kzan.Values.FastestFall);
            _speed = faster < fastest ? faster : fastest;
            return next;
        }
    }

    /// <summary>It rests at the bottom of its run. One given no time to rest stays as it is.</summary>
    /// <param name="rest">The updates left of its rest.</param>
    private sealed class WaitingToRise(Countdown rest) : State<Kzan>
    {
        /// <summary>The updates left of its rest.</summary>
        private Countdown _rest = rest;

        /// <inheritdoc/>
        public override State<Kzan> Step(Kzan kzan)
        {
            if (_rest.IsOver)
                return this;
            _rest = _rest.Stepped();
            return _rest.IsOver ? new Rising() : this;
        }
    }

    /// <summary>It climbs back.</summary>
    private sealed class Rising : State<Kzan>
    {
        /// <inheritdoc/>
        public override State<Kzan> Step(Kzan kzan)
        {
            State<Kzan> next = this;
            Pixels risen = kzan.Position.Y - Pixels.FromNumber(kzan.Values.RiseSpeed);
            if (risen.Whole < kzan._top)
            {
                risen = risen.WithWhole(kzan._top);
                next = new WaitingToFall();
            }

            kzan.MoveTo(risen);
            return next;
        }
    }
}
