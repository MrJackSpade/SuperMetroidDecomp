using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Bull: a floating bag of gas that waits a moment, takes aim at Samus, and drifts toward where she was, gathering
/// speed; once she is well off its line it slows to a stop and starts again. A shot that cannot hurt it knocks it
/// away the way the shot was going. Nothing in the room stops it.
/// </summary>
/// <remarks>Its timelines are "idle" and "shot".</remarks>
[ModOverridable]
public partial class Bull : Drifter
{
    /// <inheritdoc/>
    public override BullValues Values => (BullValues)base.Values;

    /// <inheritdoc/>
    protected override BullValues NewValues() => new();

    /// <summary>How many updates pass between one gain of speed and the next.</summary>
    [Export]
    public virtual int AccelerationInterval { get; set; } = 1;

    /// <summary>How many updates pass between one loss of speed and the next.</summary>
    [Export]
    public virtual int DecelerationInterval { get; set; } = 1;

    /// <summary>The speed at which it stops gathering more, as a number of pixels.</summary>
    [Export]
    public virtual double MaximumSpeed { get; set; } = 2;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Bull> _doing;

    /// <summary>A Bull, floating still.</summary>
    public Bull() => _doing = new StateMachine<Bull>(this, new Waiting());

    /// <summary>The updates it goes on waiting.</summary>
    private Countdown _wait;

    /// <summary>The updates it cannot be knocked again for.</summary>
    private Countdown _guard = Countdown.Over;

    /// <summary>
    /// How much its gain of speed itself changes each time: its acceleration step from when it takes aim, and nothing
    /// once it has stopped. A knock leaves it as it stands, so one knocked while waiting slows by its whole loss each time.
    /// </summary>
    private Pixels _gainStep;

    /// <summary>Whether the hit being taken has frozen it.</summary>
    private bool _frozenByHit;

    /// <summary>
    /// The Bull that takes its place has what is left of its guard against a knock: the cartridge's setup does not
    /// write the guard, so a new Bull whose predecessor's was still running cannot be knocked until it runs out.
    /// </summary>
    /// <param name="replacement">The enemy that takes its place, which must be a Bull.</param>
    protected override void OnReplacedBy(Enemy replacement) => ((Bull)replacement)._guard = _guard;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        _wait = Countdown.Of(Values.WaitUpdates);
        Interval = Countdown.Of(AccelerationInterval);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _guard = _guard.Stepped();
        _doing.Step();
    }

    /// <summary>It floats still for a moment.</summary>
    private sealed class Waiting : State<Bull>
    {
        /// <inheritdoc/>
        public override State<Bull> Step(Bull bull)
        {
            bull._wait = bull._wait.Stepped();
            if (bull._wait.IsRunning)
                return this;
            bull._wait = Countdown.Of(bull.Values.WaitUpdates);
            return new Aiming();
        }
    }

    /// <summary>It takes its line toward Samus.</summary>
    private sealed class Aiming : State<Bull>
    {
        /// <inheritdoc/>
        public override State<Bull> Step(Bull bull)
        {
            bull.Angle = bull.AngleToSamus();
            bull._gainStep = Pixels.FromNumber(bull.Values.AccelerationStep);
            return new Gathering();
        }
    }

    /// <summary>It drifts along its line, gathering speed, until she is well off it.</summary>
    private sealed class Gathering : State<Bull>
    {
        /// <inheritdoc/>
        public override State<Bull> Step(Bull bull)
        {
            if (bull.Speed < Pixels.FromNumber(bull.MaximumSpeed) && bull.Tick(bull.AccelerationInterval))
            {
                bull.Gain += bull._gainStep;
                bull.Speed += bull.Gain;
            }

            bull.Drift();

            // The cartridge counts the turn the short way round only when Samus's bearing is a half turn or more on
            // from its heading; one behind its heading it counts as it stands, which may be the long way round.
            int turn = bull.AngleToSamus() - bull.Angle;
            int off = turn >= Turns.PerTurn / 2 ? Turns.PerTurn - turn : Math.Abs(turn);
            if (off < bull.Values.OffTargetTurn)
                return this;
            bull._gainStep = Pixels.FromNumber(bull.Values.AccelerationStep);
            return new Slowing();
        }
    }

    /// <summary>It drifts on, slowing to a stop, after a drift or a knock.</summary>
    private sealed class Slowing : State<Bull>
    {
        /// <inheritdoc/>
        public override State<Bull> Step(Bull bull)
        {
            if (bull.Speed.IsZero || bull.Speed.IsNegative || bull.Gain.IsZero || bull.Gain.IsNegative)
            {
                bull.Gain = Pixels.Zero;
                bull._gainStep = Pixels.Zero;
                bull.Speed = Pixels.Zero;
                return new Waiting();
            }

            bull.Drift();
            if (bull.Tick(bull.DecelerationInterval))
            {
                bull.Gain -= bull._gainStep;
                bull.Speed -= bull.Gain;
            }

            return this;
        }
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A shot that freezes it knocks it as one that cannot hurt it does, whatever else the shot did.
        _frozenByHit = false;
        HitResult result = base.TakeHit(hit, part);
        if (_frozenByHit && !IsDead)
            Knock(hit);
        _frozenByHit = false;
        return result;
    }

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        if (status == Frozen)
            _frozenByHit = true;
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part) => Knock(hit);

    /// <summary>Knocks it away along <paramref name="hit"/>, unless a knock not long before still guards it.</summary>
    /// <param name="hit">The hit, whose direction alone is used; one with none knocks it upward.</param>
    protected virtual void Knock(Hit hit)
    {
        if (_guard.IsRunning)
            return;
        Angle = CartridgeDrift.AngleOfKnock(hit.Direction);
        // The count between changes of speed runs on from where it stood.
        Gain = Pixels.FromNumber(Values.KickAcceleration);
        Speed = Pixels.FromNumber(Values.KickSpeed);
        _doing.ChangeTo(new Slowing());
        _guard = Countdown.Of(Values.KickGuardUpdates);
        Play("shot", restart: true);
    }
}
