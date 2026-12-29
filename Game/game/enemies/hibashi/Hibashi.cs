using Engine.Mods;
using System.Globalization;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Hibashi: a jet of flame that bursts up out of the lava, again and again, with a rest between. Only the flame
/// itself hurts, so the part of it that hurts grows as the jet climbs.
/// </summary>
/// <remarks>
/// Its timeline is "flame". Its cue "reach:&lt;rise&gt;:&lt;half height&gt;" puts the part that hurts that far above
/// where the jet starts and makes it that tall each way, and "done" ends the burst.
/// </remarks>
[ModOverridable]
public partial class Hibashi : Enemy
{
    /// <inheritdoc/>
    public override HibashiValues Values => (HibashiValues)base.Values;

    /// <inheritdoc/>
    protected override HibashiValues NewValues() => new();

    /// <summary>How many updates it rests between bursts.</summary>
    [Export]
    public virtual int RestUpdates { get; set; } = 64;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Hibashi> _doing;

    /// <summary>A Hibashi, at rest.</summary>
    public Hibashi() => _doing = new StateMachine<Hibashi>(this, new Resting(Countdown.Over));

    /// <summary>
    /// Its flame's part that touches is shaped by the step of the eruption it takes on the same update, before it
    /// touches, as the cartridge's unseen part is an enemy placed after the flame that sets it.
    /// </summary>
    public override bool SettlesHitsAfterActing => true;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _doing.ChangeTo(new Resting(Countdown.Of(Values.FirstWait)));
        Flame.Enabled = false;
        Visual?.SetShown(false);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "done")
        {
            _doing.ChangeTo(new Spent());
            Flame.Enabled = false;
            Visual?.SetShown(false);
            return;
        }

        Cue parts = Cue.Of(cue);
        if (parts.Length != 3 || parts[0] != "reach")
        {
            base.OnCue(cue);
            return;
        }

        int rise = parts.Whole(1), halfHeight = parts.Whole(2);
        Flame.Rect = new PixelRect(-Values.HalfWidth, -rise - halfHeight, Values.HalfWidth * 2, halfHeight * 2);
        Flame.Enabled = true;
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It is out of sight, counting down to its next burst.</summary>
    /// <param name="rest">The updates left before it bursts, at first as its data says and after that as it is placed with.</param>
    private sealed class Resting(Countdown rest) : State<Hibashi>
    {
        /// <summary>The updates left before it bursts.</summary>
        private Countdown _rest = rest;

        /// <inheritdoc/>
        public override State<Hibashi> Step(Hibashi hibashi)
        {
            _rest = _rest.Stepped();
            if (_rest.IsRunning)
                return this;
            hibashi.Play("flame", restart: true);
            hibashi.Visual?.SetShown(true);
            return new Bursting();
        }
    }

    /// <summary>Its jet is up, until its timeline's cue "done".</summary>
    private sealed class Bursting : State<Hibashi>
    {
        /// <inheritdoc/>
        public override State<Hibashi> Step(Hibashi hibashi) => this;
    }

    /// <summary>Its burst is over, and its next turn starts its rest.</summary>
    private sealed class Spent : State<Hibashi>
    {
        /// <inheritdoc/>
        public override State<Hibashi> Step(Hibashi hibashi) => new Resting(Countdown.Of(hibashi.RestUpdates + 1));
    }

    /// <summary>
    /// The part of the flame that touches: Samus, whom it hurts, and her shots and the grapple's line, which it takes
    /// by its reactions. It is one box for all three, as the cartridge's unseen part of the flame is, there only while
    /// the flame erupts and shaped by each step of the eruption.
    /// </summary>
    protected virtual Collider Flame =>
        EntityNode.CollidersOf(this).FirstOrDefault(collider => collider.Role == ColliderRole.Hurtbox)
        ?? throw new InvalidOperationException($"The Hibashi \"{Name}\" has no hurtbox collider.");
}
