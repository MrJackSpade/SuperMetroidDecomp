using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The stages of his coming: the ring of flames, his first fade into sight, and the pick of his first way round.
/// </content>
public partial class Phantoon
{
    /// <summary>How many flames of the opening ring are lit.</summary>
    private int _startingFlame;

    /// <summary>Out of sight, it lights the flames of its opening ring one after another.</summary>
    private sealed class SpawnStartingFlames : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            // Its flames, one every so often, shared out evenly round the turn.
            var first = (PhantoonFlame)phantoon.Fire("starting_flame", phantoon.FlameCentre, PixelVelocity.Zero);
            first.OrbitAtStart(phantoon, phantoon._startingFlame * (Turns.PerTurn / phantoon.Values.RingFlames));
            phantoon.Sound(phantoon.Values.FlameSound);
            phantoon._wait = phantoon.Values.RingFlameEvery;
            if (++phantoon._startingFlame < phantoon.Values.RingFlames)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._roundDamage = 0;
            phantoon._phase.ChangeTo(new WaitBeforeStartingFlames());
            phantoon.SetFightDoor(true);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ring is lit, and hangs for a while.</summary>
    private sealed class WaitBeforeStartingFlames : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
            {
                phantoon._wait = phantoon.Values.RingHangUpdates;
                phantoon._phase.ChangeTo(new StartingFlamesOrbit());
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ring turns and closes in.</summary>
    private sealed class StartingFlamesOrbit : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeInAtStart());
            phantoon._wait = phantoon.Values.WaverUpdates + phantoon.Values.WaverSettlingUpdates;

            // Its body wavers as it comes: a wave at its widest from the first, set up on the next update.
            (phantoon._waveQuarters, phantoon._waveAsked) = (phantoon.Values.AppearingWaveQuarters, phantoon.Values.AppearingWaveLines);
            phantoon.ResumeFade();
            phantoon.AskFightMusic();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight for the first time, wavering, as the fight's music begins.</summary>
    private sealed class FadeInAtStart : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.FadeIn(clock, phantoon.Values.FadeSteps);

            // The wave keeps its width while it wavers, and then loses a quarter of a pixel an update: the update
            // that ends the wavering leaves it whole, and the last but one of the settling leaves none.
            phantoon._waveQuarters = Math.Clamp(phantoon._wait - 2, 0, phantoon.Values.AppearingWaveQuarters);
            if (phantoon.Ends())
            {
                phantoon._phase.ChangeTo(new PickFirstPattern());
                phantoon._wait = phantoon.Values.BeforeFirstRoundUpdates;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It stands a moment, and then chance picks which way round its figure of eight goes.</summary>
    private sealed class PickFirstPattern : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._eyeClosedWait = phantoon.Values.EyeClosedWaits[(int)(clock / 2 % 4)];
            phantoon._phase.ChangeTo(new FigureEight());
            phantoon._pathStage = 0;
            if (phantoon.Random.Draw().Part(0, 1) == 1)
            {
                phantoon._pathSpeed = Pixels.Zero;
                phantoon._pathBackward = true;
                phantoon._pathPlace = phantoon._path.Count - 1;
            }
            else
            {
                phantoon._pathSpeed = Pixels.FromWhole(1);
                phantoon._pathBackward = false;
                phantoon._pathPlace = 0;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }
}
