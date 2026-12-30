using Engine.Mods;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The stages of its fight: stepping forward and being driven back, its volleys and its charges.
/// </content>
public partial class Crocomire
{
    /// <summary>The timeline the stage of its fight chose as it was last asked, or none where what it shows plays on.</summary>
    private string? _decided;

    /// <summary>How many steps it has yet to be driven back, or, set off by a power bomb, to charge.</summary>
    private int _steps;

    /// <summary>Whether a shot in its mouth has yet to be answered at the next "fight" cue.</summary>
    private bool _hitPending;

    /// <summary>Decides, at a pause in its timeline, what it does next; returns the timeline to change to, if any.</summary>
    /// <returns>The timeline's name; none to go on as it is.</returns>
    protected virtual string? Decide()
    {
        _phase.Step();
        return _decided;
    }

    /// <summary>It sways, and has yet to find Samus near.</summary>
    private sealed class Dormant : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (!crocomire.PlayerWithinAcross(crocomire.Values.WakeDistance))
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            // It wakes with no change of music: the old game asks for none here.
            crocomire._phase.ChangeTo(new WaitingForFirstDamage());
            crocomire._decided = "awaiting_hit";
            return crocomire._phase.Current;
        }
    }

    /// <summary>Awake, it stands until a shot in its mouth drives it back for the first time.</summary>
    private sealed class WaitingForFirstDamage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new WaitingForSecondDamage());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It stands until a second hit sets it fighting.</summary>
    private sealed class WaitingForSecondDamage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new SteppingBack());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It lumbers toward Samus, now and then stopping to spit.</summary>
    private sealed class SteppingForward : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.TakePendingHit() && crocomire._steps != 0)
            {
                crocomire._phase.ChangeTo(new SteppingBack());
                crocomire._decided = "step_back";
                return crocomire._phase.Current;
            }

            if (crocomire.Position.X.Whole >= crocomire.Values.SpikeWallChargeX)
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new NearSpikeWallCharge());
            crocomire._decided = "near_spike_wall_charge";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It is driven back, for as many steps as its hits have earned.</summary>
    private sealed class SteppingBack : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._steps != 0)
                crocomire._steps--;
            if (crocomire._steps != 0)
            {
                crocomire._decided = "stepping_back";
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It stands and spits its volley.</summary>
    private sealed class ProjectileAttack : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.StepBackIfHit() is { } back)
            {
                crocomire._phase.ChangeTo(new SteppingBack());
                crocomire._decided = back;
                return crocomire._phase.Current;
            }
            if (crocomire._shotsSpat < crocomire._volley.Count)
            {
                crocomire.Spit(crocomire._volley[crocomire._shotsSpat++]);
                crocomire._decided = null;
                return crocomire._phase.Current;
            }

            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward_after_delay";
            return crocomire._phase.Current;
        }
    }

    /// <summary>It is close to the spike wall and charges it.</summary>
    private sealed class NearSpikeWallCharge : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire._decided = crocomire.StepBackIfHit();
            if (crocomire._decided is not null)
                crocomire._phase.ChangeTo(new SteppingBack());
            return crocomire._phase.Current;
        }
    }

    /// <summary>It has run into the spike wall and backs away from it.</summary>
    private sealed class BackingOffSpikeWall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.Position.X.Whole < crocomire.Values.SpikeWallChargeX)
            {
                crocomire._decided = null;
                return crocomire._phase.Current;
            }
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>A power bomb has set it charging for some steps.</summary>
    private sealed class PowerBombCharge : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._steps - 1 >= crocomire.Values.PowerBombChargeLeastSteps)
            {
                crocomire._steps--;
                crocomire._decided = null;
                return crocomire._phase.Current;
            }

            crocomire._steps = 0;
            crocomire._phase.ChangeTo(new SteppingForward());
            crocomire._decided = "step_forward";
            return crocomire._phase.Current;
        }
    }

    /// <summary>Takes note of a waiting hit, and returns whether there was one.</summary>
    /// <returns>True where a hit was waiting.</returns>
    protected virtual bool TakePendingHit()
    {
        bool pending = _hitPending;
        _hitPending = false;
        return pending;
    }

    /// <summary>Steps back if a hit is waiting; the stage that asked goes on to the next where it does.</summary>
    /// <returns>The timeline to change to, or null with no hit waiting.</returns>
    protected virtual string? StepBackIfHit()
    {
        if (!TakePendingHit())
            return null;
        return "step_back";
    }
}
