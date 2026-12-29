using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Boyon: a blob that rests until Samus comes near across, and then bounces straight up and down on the spot for
/// as long as she stays near, always finishing the bounce it is in. It moves by whole pixels only.
/// </summary>
/// <remarks>
/// Its bounce follows a curve of its own: the speed at each step from the top of the arc is the sum of the whole
/// numbers up to that step, in 256ths of a pixel, times its multiplier, and never more than 255 256ths times it. Its
/// timelines are "idle" and "bouncing".
/// </remarks>
[ModOverridable]
public partial class Boyon : Enemy
{
    /// <summary>What its bounce curve is multiplied by.</summary>
    [Export]
    public virtual int SpeedMultiplier { get; set; } = 1;

    /// <summary>How high its bounce carries it, in pixels.</summary>
    [Export]
    public virtual int JumpHeight { get; set; } = 32;

    /// <summary>How near across Samus must come, in pixels, for it to bounce.</summary>
    [Export]
    public virtual int Reach { get; set; } = 80;

    /// <summary>How many steps the curve has before its speed stops growing.</summary>
    private const int CurveSteps = 23;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Boyon> _doing;

    /// <summary>A Boyon, yet to work out its bounce.</summary>
    public Boyon() => _doing = new StateMachine<Boyon>(this, new FindingBaseline());

    /// <summary>How many steps down from the top of its arc it is; -1 once it has risen past the top.</summary>
    private int _step;

    /// <summary>The step at which a fall has brought it back to where it rests.</summary>
    private int _baseline;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("idle");

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>Its first update: it works out the step its bounce starts at.</summary>
    private sealed class FindingBaseline : State<Boyon>
    {
        /// <inheritdoc/>
        public override State<Boyon> Step(Boyon boyon)
        {
            // Its first update only works out where on the curve its bounce begins and ends: it neither moves nor looks
            // for Samus.
            Pixels fallen = Pixels.Zero;
            boyon._step = 0;
            do
            {
                fallen += boyon.SpeedAt(boyon._step);
                boyon._step++;
            }
            while (fallen < Pixels.FromWhole(boyon.JumpHeight));
            boyon._baseline = boyon._step;
            return new Resting();
        }
    }

    /// <summary>It rests until Samus comes near, and rises on the update she does.</summary>
    private sealed class Resting : State<Boyon>
    {
        /// <inheritdoc/>
        public override State<Boyon> Step(Boyon boyon)
        {
            if (!boyon.PlayerWithinAcross(boyon.Reach))
                return this;
            boyon.Play("bouncing", restart: true);
            return new Rising().Step(boyon);
        }
    }

    /// <summary>It rises in a bounce.</summary>
    private sealed class Rising : State<Boyon>
    {
        /// <inheritdoc/>
        public override State<Boyon> Step(Boyon boyon)
        {
            boyon.Position -= new PixelOffset(Pixels.Zero, Pixels.FromWhole(boyon.SpeedAt(boyon._step).Whole));
            boyon._step--;
            return boyon._step < 0 ? new Falling() : this;
        }
    }

    /// <summary>It falls in one.</summary>
    private sealed class Falling : State<Boyon>
    {
        /// <inheritdoc/>
        public override State<Boyon> Step(Boyon boyon)
        {
            boyon._step++;
            boyon.Position += new PixelOffset(Pixels.Zero, Pixels.FromWhole(boyon.SpeedAt(boyon._step).Whole));
            return boyon._step >= boyon._baseline ? new Landed() : this;
        }
    }

    /// <summary>It is back where it rests, still shown bouncing: it bounces again, or rests if she has gone.</summary>
    private sealed class Landed : State<Boyon>
    {
        /// <inheritdoc/>
        public override State<Boyon> Step(Boyon boyon)
        {
            if (!boyon.PlayerWithinAcross(boyon.Reach))
            {
                boyon.Play("idle");
                return new Resting();
            }

            boyon.Play("bouncing", restart: true);
            return new Rising().Step(boyon);
        }
    }

    /// <summary>The speed of the bounce at a step down from the top of its arc.</summary>
    /// <param name="step">How many steps down from the top it is, the top being none.</param>
    /// <returns>The speed, in pixels an update.</returns>
    protected virtual Pixels SpeedAt(int step)
    {
        int parts = step < CurveSteps ? step * (step + 1) / 2 : 255;
        return Pixels.FromParts(0, parts * 256) * SpeedMultiplier;
    }
}
