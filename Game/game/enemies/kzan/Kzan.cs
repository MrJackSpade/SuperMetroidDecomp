using Engine.Actors;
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

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It hangs at the top of its run.</summary>
        WaitingToFall,

        /// <summary>It drops, faster and faster.</summary>
        Falling,

        /// <summary>It rests at the bottom of its run.</summary>
        WaitingToRise,

        /// <summary>It climbs back.</summary>
        Rising,
    }

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The updates left of its wait at the top, counted within sixteen bits, so that one of none goes round to the longest.</summary>
    private int _wait;

    /// <summary>The updates left of its rest at the bottom.</summary>
    private Countdown _rest;

    /// <summary>How fast it drops now, in pixels an update; set to its first speed again before each drop.</summary>
    private Pixels _speed;

    /// <summary>The height in the room it was placed at, in pixels: the top of its run.</summary>
    private int _top;

    /// <summary>The height in the room of the bottom of its run, in pixels.</summary>
    private int _bottom;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        _speed = Pixels.FromNumber(FallSpeed);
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
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.WaitingToFall:
                // The wait counts down past nothing and round again, so a wait of none is the longest of all.
                _wait = (_wait - 1) & 0xFFFF;
                if (_wait != 0)
                    return;
                _wait = FallWait;
                _speed = Pixels.FromNumber(FallSpeed);
                _doing = Doing.Falling;
                return;

            case Doing.Falling:
                Pixels fallen = Position.Y + _speed;
                if (fallen.Whole >= _bottom)
                {
                    fallen = fallen.WithWhole(_bottom);
                    _rest = Countdown.Of(Values.RiseWait);
                    _doing = Doing.WaitingToRise;
                    Sound(Values.LandingSound);
                }

                MoveTo(fallen);
                Pixels faster = _speed + Pixels.FromNumber(Values.FallQuickening), fastest = Pixels.FromNumber(Values.FastestFall);
                _speed = faster < fastest ? faster : fastest;
                return;

            case Doing.WaitingToRise:
                if (_rest.IsOver)
                    return;
                _rest = _rest.Stepped();
                if (_rest.IsOver)
                    _doing = Doing.Rising;
                return;

            case Doing.Rising:
                Pixels risen = Position.Y - Pixels.FromNumber(Values.RiseSpeed);
                if (risen.Whole < _top)
                {
                    risen = risen.WithWhole(_top);
                    _doing = Doing.WaitingToFall;
                }

                MoveTo(risen);
                return;

            default:
                throw new InvalidOperationException($"Undefined Kzan stage {_doing}.");
        }
    }
}
