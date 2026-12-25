using Engine.Actors;
using Engine.Collision;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;

namespace Game.Enemies;

/// <summary>
/// A mouth creature: a mottled, floating ball that is mostly mouth. It waits a moment, takes aim at Samus and drifts
/// toward where she was, gathering speed, and once she is well off its line it stops and aims again. Its mouth opens as it
/// nears her; wide open, it bites her by touching her, draws back a little way and comes on again. Nothing in the room
/// stops it, and shots hurt it as they do an ordinary enemy. The cartridge has its pictures alone, and no room of this game
/// places it: it is here for mods to place (#5472).
/// </summary>
/// <remarks>
/// What it does is made up for this game, for the cartridge has no code for it: its pictures lie unused among those of
/// Mother Brain's attacks ($B7:A000). It drifts as the <see cref="Bang"/> does, by the Bang's numbers: a wait of 16 updates,
/// a gain of speed every 5 that itself grows by 22 256ths of a pixel, no more gained from a speed of 3.99609375, and 48
/// 256ths of a turn off its line before it stops. These are no numbers of the cartridge's at all: its 200 health is the
/// Reflec's and its 40 damage the Stoke's; its mouth is part open within 96 pixels of her and wide within 48; it draws back
/// for 24 updates at a speed of 3, of which it goes nearly half; and its tongue moves every 8 updates.
/// <para>Its timelines are "shut", "part_open" and "wide_open", drawn facing right and shown mirrored as it faces left.</para>
/// </remarks>
[ModOverridable]
public partial class MouthCreature : Enemy
{
    /// <summary>The timelines of its mouth, by how far it is open.</summary>
    private const string Shut = "shut", PartOpen = "part_open", WideOpen = "wide_open";

    /// <inheritdoc/>
    public override MouthCreatureValues Values => (MouthCreatureValues)base.Values;

    /// <inheritdoc/>
    protected override MouthCreatureValues NewValues() => new();

    /// <summary>How it is moving.</summary>
    protected internal enum Doing
    {
        /// <summary>It floats still for a moment, and aims at Samus as that ends.</summary>
        Waiting,

        /// <summary>It drifts along its line, gathering speed, until she is well off it.</summary>
        Chasing,

        /// <summary>It has bitten her, and draws back.</summary>
        DrawingBack,
    }

    /// <summary>How it is moving.</summary>
    private Doing _doing;

    /// <summary>The updates it goes on waiting, or drawing back.</summary>
    private Countdown _left;

    /// <summary>The updates until its speed next grows.</summary>
    private Countdown _interval;

    /// <summary>The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.</summary>
    private int _angle;

    /// <summary>Its speed, in pixels an update, of which it drifts at nearly half; and what that last grew by.</summary>
    private Pixels _speed, _gain;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Visual?.Mirror(Facing == Facing.Left);
        Wait();
        Play(Shut);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Waiting:
                _left = _left.Stepped();
                if (_left.IsOver)
                    Aim();
                break;

            case Doing.Chasing:
                Chase();
                break;

            case Doing.DrawingBack:
                Drift();
                _left = _left.Stepped();
                if (_left.IsOver)
                    Wait();
                break;

            default:
                throw new InvalidOperationException($"Undefined mouth creature movement {_doing}.");
        }

        Play(PlayerWithin(Values.WideOpenWithin, Values.WideOpenWithin) ? WideOpen
            : PlayerWithin(Values.PartOpenWithin, Values.PartOpenWithin) ? PartOpen : Shut);
    }

    /// <summary>Floats still for its wait.</summary>
    protected virtual void Wait() => (_doing, _left) = (Doing.Waiting, Countdown.Of(Values.WaitUpdates));

    /// <summary>Takes its line toward where Samus is, to drift along from its next turn, from no speed.</summary>
    protected virtual void Aim()
    {
        _angle = CartridgeDrift.AngleToward(Position, Target);
        (_speed, _gain) = (Pixels.Zero, Pixels.Zero);
        _interval = Countdown.Of(Values.AccelerationInterval);
        _doing = Doing.Chasing;
    }

    /// <summary>Drifts one update toward where Samus was, gathering speed, and stops once she is well off its line.</summary>
    protected virtual void Chase()
    {
        Drift();
        _interval = _interval.Stepped();
        if (_interval.IsOver)
        {
            _interval = Countdown.Of(Values.AccelerationInterval);
            if (_speed < Pixels.FromNumber(Values.MaximumSpeed))
            {
                _gain += Pixels.FromNumber(Values.AccelerationStep);
                _speed += _gain;
            }
        }

        // How far she is off its line, the short way round, from where it has just moved to.
        int off = Turns.Wrap(CartridgeDrift.AngleToward(Position, Target) - _angle);
        if (Math.Min(off, Turns.PerTurn - off) >= Values.OffTargetTurn)
            Wait();
    }

    /// <summary>Drifts one update along its line, facing the way it goes; going straight up or down it faces as it did.</summary>
    protected virtual void Drift()
    {
        PixelOffset step = CartridgeDrift.Step(_angle, _speed);
        Position += step;
        if (step.X.IsZero)
            return;
        Facing way = step.X.IsNegative ? Facing.Left : Facing.Right;
        if (way == Facing)
            return;
        Facing = way;
        Visual?.Mirror(way == Facing.Left);
    }

    /// <inheritdoc/>
    /// <remarks>It hurts her only with its mouth wide open. Her own body, where that is a weapon, strikes it however its mouth is.</remarks>
    protected override void Touch(Collider part)
    {
        if (Playing == WideOpen || Room.Player.BodyPowers.Any(power => power.IsActive))
            base.Touch(part);
    }

    /// <summary>It has bitten her: it draws back, straight away from her.</summary>
    protected override void OnTouchedPlayer()
    {
        _angle = Turns.Wrap(CartridgeDrift.AngleToward(Position, Target) + Turns.PerTurn / 2);
        _speed = Pixels.FromNumber(Values.DrawBackSpeed);
        (_doing, _left) = (Doing.DrawingBack, Countdown.Of(Values.DrawBackUpdates));
    }
}
