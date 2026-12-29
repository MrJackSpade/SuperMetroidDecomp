using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <summary>
/// One of the Etecoons trapped in the escape. Two run back and forth across their cell, more wildly once the acid
/// has risen; the third waits by the wall. When Samus has blown the wall open they show their thanks and run out.
/// None stands in her way: the cartridge's escaping animals ignore her, solid as they are set up.
/// </summary>
/// <remarks>
/// Its timelines are "stationary", "running_left_low_tide", "running_right_low_tide", "running_left_high_tide",
/// "running_right_high_tide", "running_for_escape" and "gratitude_then_escape". Their cues are "low_tide_run:" and
/// "left" or "right", at the start of a run that gives way to the high-tide one when the acid has risen; "move:"
/// with pixels across; "gratitude"; and "escape".
/// </remarks>
[ModOverridable]
public partial class EscapeEtecoon : Creature
{
    /// <summary>Whether it waits by the wall instead of running.</summary>
    [Export]
    public virtual bool Waits { get; set; }

    /// <summary>The way it runs to begin with.</summary>
    [Export]
    public virtual Facing StartsFacing { get; set; } = Facing.Left;

    /// <summary>How fast it runs, in pixels an update.</summary>
    [Export]
    public virtual double RunSpeed { get; set; } = 2;

    /// <summary>The acid counts as low while its surface is at least this far down the room, in pixels.</summary>
    [Export]
    public virtual int LowTideSurface { get; set; } = 206;

    /// <summary>What it is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<EscapeEtecoon> _doing;

    /// <summary>Makes it, in the first of its stages.</summary>
    public EscapeEtecoon()
    {
        _doing = new StateMachine<EscapeEtecoon>(this, new Running());
    }

    /// <summary>Whether the one that waits has begun to show its thanks, which it does once.</summary>
    private bool _thanked;

    /// <summary>Whether Samus has opened the way out for the animals, in this visit or before it.</summary>
    protected virtual bool HaveEscaped => Room.Progress.Has(StoryEvents.AnimalsEscaped);

    /// <inheritdoc/>
    /// <remarks>Come into once the animals have escaped, its cell is empty: it has gone (the owner's, 2026-12-03, #4429).</remarks>
    protected override void OnEnterRoom()
    {
        if (HaveEscaped)
        {
            Room.Remove(this);
            return;
        }

        Facing = StartsFacing;
        _thanked = false;
        _doing.ChangeTo(Waits ? new Waiting() : new Running());
        Play(Waits ? "stationary" : Facing == Facing.Left ? "running_left_low_tide" : "running_right_low_tide");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "low_tide_run":
                if (Room.Liquid is { } acid && acid.Surface.Whole < LowTideSurface)
                    Play(parts[1] == "left" ? "running_left_high_tide" : "running_right_high_tide", restart: true);
                break;
            case "move":
                Position += PixelOffset.FromWhole(parts.Whole(1), 0);
                break;
            case "gratitude":
                _doing.ChangeTo(new Grateful());
                break;
            case "escape":
                _doing.ChangeTo(new Escaping());
                break;
            default:
                throw new InvalidOperationException($"The trapped Etecoon's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _doing.Step();
    }

    /// <summary>Running back and forth between the walls of its cell.</summary>
    private sealed class Running : State<EscapeEtecoon>
    {
        /// <inheritdoc/>
        public override State<EscapeEtecoon> Step(EscapeEtecoon escapeEtecoon)
        {
            if (escapeEtecoon.MoveAcrossBy(Pixels.FromNumber(escapeEtecoon.Facing == Facing.Right ? escapeEtecoon.RunSpeed : -escapeEtecoon.RunSpeed)).Blocked)
            {
                // At each wall it turns; once the way is open, its next run is its way out.
                escapeEtecoon.Facing = escapeEtecoon.Facing.Opposite();
                escapeEtecoon.Play(escapeEtecoon.HaveEscaped ? "running_for_escape" : escapeEtecoon.Facing == Facing.Left ? "running_left_low_tide" : "running_right_low_tide", restart: true);
            }

            escapeEtecoon.MoveDownBy(Pixels.FromWhole(1), SlopeTreatment.Climb);
            return escapeEtecoon._doing.Current;
        }
    }

    /// <summary>Standing by the wall, until the way out is open.</summary>
    private sealed class Waiting : State<EscapeEtecoon>
    {
        /// <inheritdoc/>
        public override State<EscapeEtecoon> Step(EscapeEtecoon escapeEtecoon)
        {
            if (escapeEtecoon.HaveEscaped && !escapeEtecoon._thanked)
            {
                escapeEtecoon._thanked = true;
                escapeEtecoon.Play("gratitude_then_escape", restart: true);
            }

            return escapeEtecoon._doing.Current;
        }
    }

    /// <summary>Showing its thanks where it stands.</summary>
    private sealed class Grateful : State<EscapeEtecoon>
    {
        /// <inheritdoc/>
        public override State<EscapeEtecoon> Step(EscapeEtecoon escapeEtecoon)
        {
            return escapeEtecoon._doing.Current;
        }
    }

    /// <summary>Running out to the right, through anything, until it is past the room's edge.</summary>
    private sealed class Escaping : State<EscapeEtecoon>
    {
        /// <inheritdoc/>
        public override State<EscapeEtecoon> Step(EscapeEtecoon escapeEtecoon)
        {
            escapeEtecoon.Position += new PixelOffset(Pixels.FromNumber(3.5), Pixels.Zero);
            if (escapeEtecoon.Position.X.Whole > escapeEtecoon.Room.Terrain.WidthInPixels + 64)
                escapeEtecoon.Room.Remove(escapeEtecoon);
            return escapeEtecoon._doing.Current;
        }
    }
}
