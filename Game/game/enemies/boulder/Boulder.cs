using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Boulder: it hangs out of sight until Samus passes below and ahead of it, then drops, bounces a few times, each
/// lower than the last, and rolls on, gathering speed, until it breaks against a wall. Some break on their first
/// landing, and some roll from the start.
/// </summary>
/// <remarks>Its timelines are "left" and "right". Its speeds, down and across, come from the speed curve its data names.</remarks>
[ModOverridable]
public partial class Boulder : Enemy
{
    /// <inheritdoc/>
    public override BoulderValues Values => (BoulderValues)base.Values;

    /// <inheritdoc/>
    protected override BoulderValues NewValues() => new();

    /// <summary>How far below it Samus may be, in pixels, and still set it off.</summary>
    [Export]
    public virtual int TriggerHeight { get; set; } = 256;

    /// <summary>How far ahead of it across Samus may be, in pixels, and still set it off.</summary>
    [Export]
    public virtual int TriggerReach { get; set; } = 64;

    /// <summary>How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start.</summary>
    [Export]
    public virtual int DropHeight { get; set; }

    /// <summary>The way it rolls.</summary>
    [Export]
    public virtual Facing Rolls { get; set; } = Facing.Left;

    /// <summary>Whether it breaks the first time it lands rather than bouncing on.</summary>
    [Export]
    public virtual bool BreaksOnLanding { get; set; }

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Boulder> _doing;

    /// <summary>A boulder, waiting for Samus to pass.</summary>
    public Boulder() => _doing = new StateMachine<Boulder>(this, new Waiting());

    /// <summary>The mark of the speed curve each later rebound starts at, one for each landing; the last landing sets it rolling instead.</summary>
    private readonly List<int> _reboundMarks = [];

    /// <summary>The speed curve its data names; null until it is in a room.</summary>
    private SpeedCurve? _curve;

    /// <summary>How far down the room it was placed, in pixels, which is where its first drop ends.</summary>
    private int _restsAt;

    /// <summary>How far down the room it was on the update before, as it rolls: the ground runs level where that has not changed.</summary>
    private Pixels _lastY;

    /// <summary>Where on the speed curve its rise or fall is, in the curve's parts of a mark.</summary>
    private int _bouncePlace;

    /// <summary>Where on the speed curve its way across is, in the curve's parts of a mark.</summary>
    private int _travelPlace;

    /// <summary>How many times it has landed from a rebound.</summary>
    private int _landings;

    /// <summary>How much further down than its own speed it presses as it rolls, in pixels; none once the ground has run level.</summary>
    private int _reach;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        // The mark each later rebound starts at, one for each landing; after the last it rolls.
        _reboundMarks.Clear();
        _reboundMarks.AddRange(Values.ReboundMarks);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _restsAt = Position.Y.Whole;
        _lastY = Position.Y;
        // One that rolls from the start still begins a pixel above where it is placed.
        Position -= PixelOffset.FromWhole(0, DropHeight > 0 ? DropHeight : 1);
        _reach = Values.GroundReach;
        Play(Rolls.Word());
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_curve is null)
            throw new InvalidOperationException($"The Boulder \"{Name}\" is not in a room.");
        _doing.Step();
    }

    /// <summary>The furthest along the speed curve its rise, fall and way across go while it bounces, in the curve's parts of a mark.</summary>
    protected virtual int FastestBouncing => Values.FastestBouncingMark * SpeedCurve.PartsPerMark;

    /// <summary>Has it drop from where it hangs, from its next turn.</summary>
    protected virtual void BeginDrop() => _doing.ChangeTo(new FirstDrop());

    /// <summary>It hangs, or stands where it will roll from, until Samus passes.</summary>
    private sealed class Waiting : State<Boulder>
    {
        /// <inheritdoc/>
        public override State<Boulder> Step(Boulder boulder)
        {
            int below = boulder.Target.Y.Whole - boulder.Position.Y.Whole;
            if (below < 0 || below >= boulder.TriggerHeight)
                return this;

            // Its own and not the engine's questions: Samus level with it counts as below, and to its left
            // exactly the reach off still counts.
            int across = boulder.Target.X.Whole - boulder.Position.X.Whole;
            bool ahead = boulder.Rolls == Facing.Left ? across < 0 && -across <= boulder.TriggerReach : across >= 0 && across < boulder.TriggerReach;
            if (!ahead)
                return this;
            return boulder.DropHeight > 0 ? new FirstDrop() : new Rolling();
        }
    }

    /// <summary>It drops through everything to where it was placed.</summary>
    private sealed class FirstDrop : State<Boulder>
    {
        /// <inheritdoc/>
        public override State<Boulder> Step(Boulder boulder)
        {
            // Its first drop passes through everything, down to where it was placed.
            boulder.Position += new PixelOffset(Pixels.Zero, boulder._curve!.SpeedAt(boulder._bouncePlace));
            if (boulder.Position.Y.Whole < boulder._restsAt)
            {
                boulder._bouncePlace = Math.Min(boulder._bouncePlace + SpeedCurve.PartsPerMark, boulder.FastestBouncing);
                return this;
            }

            boulder.Position = new PixelPosition(boulder.Position.X, boulder.Position.Y.WithWhole(boulder._restsAt));
            boulder._bouncePlace = boulder.Values.FirstReboundMark * SpeedCurve.PartsPerMark;
            return new Rebounding();
        }
    }

    /// <summary>It rises from a landing, slowing.</summary>
    private sealed class Rebounding : State<Boulder>
    {
        /// <inheritdoc/>
        public override State<Boulder> Step(Boulder boulder)
        {
            SpeedCurve curve = boulder._curve!;
            boulder.Position -= new PixelOffset(Pixels.Zero, curve.SpeedAt(boulder._bouncePlace));
            if (boulder._bouncePlace < SpeedCurve.PartsPerMark)
            {
                boulder._bouncePlace = 0;
                return new Falling();
            }

            boulder._bouncePlace -= SpeedCurve.PartsPerMark;
            boulder.Position += new PixelOffset(boulder.Rolls.Toward(curve.SpeedAt(boulder._travelPlace)), Pixels.Zero);
            boulder._travelPlace = Math.Min(boulder._travelPlace + boulder.Values.BouncingTravelStep, boulder.FastestBouncing);
            return this;
        }
    }

    /// <summary>It falls from the top of a rebound until it meets the ground.</summary>
    private sealed class Falling : State<Boulder>
    {
        /// <inheritdoc/>
        public override State<Boulder> Step(Boulder boulder)
        {
            SpeedCurve curve = boulder._curve!;
            if (boulder.MoveDownBy(curve.SpeedAt(boulder._bouncePlace)).Blocked)
            {
                boulder.Sound(boulder.Values.ImpactSound);
                if (boulder.BreaksOnLanding)
                {
                    boulder.Break();
                    return this;
                }

                if (boulder._landings >= boulder._reboundMarks.Count)
                    throw new InvalidOperationException($"The Boulder \"{boulder.Name}\" has landed more often than its data lists rebounds for.");
                boulder._bouncePlace = boulder._reboundMarks[boulder._landings] * SpeedCurve.PartsPerMark;
                if (++boulder._landings != boulder._reboundMarks.Count)
                    return new Rebounding();
                boulder._lastY = boulder.Position.Y;
                return new Rolling();
            }

            boulder._bouncePlace += SpeedCurve.PartsPerMark;
            boulder.Position += new PixelOffset(boulder.Rolls.Toward(curve.SpeedAt(boulder._travelPlace)), Pixels.Zero);
            boulder._travelPlace = Math.Min(boulder._travelPlace + boulder.Values.BouncingTravelStep, boulder.FastestBouncing);
            return this;
        }
    }

    /// <summary>It rolls along the ground until it breaks against a wall.</summary>
    private sealed class Rolling : State<Boulder>
    {
        /// <inheritdoc/>
        public override State<Boulder> Step(Boulder boulder)
        {
            SpeedCurve curve = boulder._curve!;

            // It presses down to stay on the ground, reaching a little further until the ground runs level.
            boulder.MoveDownBy(curve.SpeedAt(boulder._travelPlace) + Pixels.FromWhole(boulder._reach));
            boulder.Position -= PixelOffset.FromWhole(0, boulder._reach);
            if (boulder.MoveAcrossBy(boulder.Rolls.Toward(curve.SpeedAt(boulder._travelPlace))).Blocked)
            {
                boulder.Sound(boulder.Values.ImpactSound);
                boulder.Break();
                return this;
            }

            boulder._travelPlace = Math.Min(
                boulder._travelPlace + boulder.Values.RollingTravelStep, boulder.Values.FastestRollingMark * SpeedCurve.PartsPerMark);
            if (boulder.Position.Y == boulder._lastY)
                boulder._reach = 0;
            boulder._lastY = boulder.Position.Y;
            return this;
        }
    }

    /// <summary>
    /// Breaks the boulder up: it is gone, leaving its dust, one of the enemies' shots on the cartridge, which holds one
    /// of the room's places while it plays and is not made with none free.
    /// </summary>
    protected virtual void Break()
    {
        if (Values.BreakEffect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, Values.BreakEffect, Position);
        Sound(Values.BreakSound);
        Vanish();
    }
}
