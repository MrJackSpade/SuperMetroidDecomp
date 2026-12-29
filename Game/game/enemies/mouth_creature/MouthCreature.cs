using Engine.Actors;
using Engine.Actors.Components;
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

    /// <summary>How it is moving, each way of it a state of its own.</summary>
    private readonly StateMachine<MouthCreature> _doing;

    /// <summary>A mouth creature, floating still.</summary>
    public MouthCreature() => _doing = new StateMachine<MouthCreature>(this, new Waiting(Countdown.Over));

    /// <summary>The line it drifts along, in 256ths of a turn: 0 straight right and a quarter turn straight down.</summary>
    private int _angle;

    /// <summary>Its speed, in pixels an update, of which it drifts at nearly half.</summary>
    private Pixels _speed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Visual?.Mirror(Facing == Facing.Left);
        _doing.ChangeTo(new Waiting(Countdown.Of(Values.WaitUpdates)));
        Play(Shut);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();
        Play(PlayerWithin(Values.WideOpenWithin, Values.WideOpenWithin) ? WideOpen
            : PlayerWithin(Values.PartOpenWithin, Values.PartOpenWithin) ? PartOpen : Shut);
    }

    /// <summary>It floats still for a moment, and aims at Samus as that ends.</summary>
    /// <param name="left">The updates it goes on waiting.</param>
    private sealed class Waiting(Countdown left) : State<MouthCreature>
    {
        /// <summary>The updates it goes on waiting.</summary>
        private Countdown _left = left;

        /// <inheritdoc/>
        public override State<MouthCreature> Step(MouthCreature creature)
        {
            _left = _left.Stepped();
            if (!_left.IsOver)
                return this;

            // It takes its line toward where Samus is, to drift along from its next turn, from no speed.
            creature._angle = CartridgeDrift.AngleToward(creature.Position, creature.Target);
            creature._speed = Pixels.Zero;
            return new Chasing(Countdown.Of(creature.Values.AccelerationInterval));
        }
    }

    /// <summary>It drifts along its line, gathering speed, until she is well off it.</summary>
    /// <param name="interval">The updates until its speed first grows.</param>
    private sealed class Chasing(Countdown interval) : State<MouthCreature>
    {
        /// <summary>The updates until its speed next grows.</summary>
        private Countdown _interval = interval;

        /// <summary>What its speed last grew by.</summary>
        private Pixels _gain;

        /// <inheritdoc/>
        public override State<MouthCreature> Step(MouthCreature creature)
        {
            creature.Drift();
            _interval = _interval.Stepped();
            if (_interval.IsOver)
            {
                _interval = Countdown.Of(creature.Values.AccelerationInterval);
                if (creature._speed < Pixels.FromNumber(creature.Values.MaximumSpeed))
                {
                    _gain += Pixels.FromNumber(creature.Values.AccelerationStep);
                    creature._speed += _gain;
                }
            }

            // How far she is off its line, the short way round, from where it has just moved to.
            int off = Turns.Wrap(CartridgeDrift.AngleToward(creature.Position, creature.Target) - creature._angle);
            return Math.Min(off, Turns.PerTurn - off) >= creature.Values.OffTargetTurn
                ? new Waiting(Countdown.Of(creature.Values.WaitUpdates))
                : this;
        }
    }

    /// <summary>It has bitten her, and draws back.</summary>
    /// <param name="left">The updates it goes on drawing back.</param>
    private sealed class DrawingBack(Countdown left) : State<MouthCreature>
    {
        /// <summary>The updates it goes on drawing back.</summary>
        private Countdown _left = left;

        /// <inheritdoc/>
        public override State<MouthCreature> Step(MouthCreature creature)
        {
            creature.Drift();
            _left = _left.Stepped();
            return _left.IsOver ? new Waiting(Countdown.Of(creature.Values.WaitUpdates)) : this;
        }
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
        _doing.ChangeTo(new DrawingBack(Countdown.Of(Values.DrawBackUpdates)));
    }
}
