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
/// The stages of his death: his last swoop, his fades and explosions, his breaking up, and the ship's power coming back.
/// </content>
public partial class Phantoon
{
    /// <summary>The word that has its room shown at each step of the ship's power coming back, by the step's number (<see cref="ToldOfRoom"/>).</summary>
    private string[] _powerWords = [];

    /// <summary>How many of its dying fades are done, out of sight and back into it counted apart.</summary>
    private int _fadeCycles;

    /// <summary>The number in <see cref="PhantoonValues.DeathExplosions"/> of the explosion that comes next.</summary>
    private int _explosion;

    /// <summary>How many times its explosions have been gone through to the last.</summary>
    private int _explosionPasses;

    /// <summary>The size of the blocks its dead body has broken up into, from one.</summary>
    private int _dissolve;

    /// <summary>The room's own colours at each step of the ship's power coming back, the last of which stays, and how many steps have been taken.</summary>
    private readonly List<Engine.Ui.ColourChange> _powerOn = [];

    /// <summary>How many steps of the ship's power coming back have been taken.</summary>
    private int _powerStep;

    /// <summary>Where his body is put, by its whole pixels, as what is left of him is cleared away ("cleared_place").</summary>
    private Vector2I _clearedPlace;

    /// <summary>Killed in a swoop, it swoops on until it is near the middle of the room.</summary>
    private sealed class FatalSwoop : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.Swoop(phantoon.Values.FatalSwoopHeight);
            int across = phantoon.Position.X.Whole;
            if (across >= phantoon.Values.FatalSwoopEndsFrom && across < phantoon.Values.FatalSwoopEndsBelow)
                phantoon._phase.ChangeTo(new DyingFades());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Dying, it fades from sight and back, over and over.</summary>
    private sealed class DyingFades : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            bool done = phantoon._fadeCycles % 2 == 1 ? phantoon.FadeIn(clock, phantoon.Values.FadeSteps) : phantoon.FadeOut(clock);
            if (!done)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.ResumeFade();
            if (++phantoon._fadeCycles < phantoon.Values.DyingFadeCount)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.ShowWhole(1);
            phantoon._phase.ChangeTo(new DyingExplosions());
            phantoon._wait = phantoon.Values.BeforeExplosionsUpdates;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It bursts, one explosion after another.</summary>
    private sealed class DyingExplosions : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            PhantoonExplosionData explosion = phantoon.Values.DeathExplosions[phantoon._explosion];
            (int offsetX, int offsetY, bool big, int next) = (explosion.X, explosion.Y, explosion.Big, explosion.Wait);
            phantoon._wait = next;
            // Each explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while
            // it plays, and is not made with none free.
            string effect = big ? phantoon.Values.BigExplosionEffect : phantoon.Values.SmallExplosionEffect;
            if (effect.Length > 0)
                Compatibility.EnemyEffects.Leave(phantoon.Room, effect, PixelPosition.FromWhole(phantoon.Position.X.Whole + offsetX, phantoon.Position.Y.Whole + offsetY));
            phantoon.Sound(big ? phantoon.Values.BigExplosionSound : phantoon.Values.SmallExplosionSound);
            if (++phantoon._explosion < phantoon.Values.DeathExplosions.Count)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._explosion = phantoon.Values.RepeatedExplosionsFrom;
            if (++phantoon._explosionPasses < phantoon.Values.ExplosionPasses)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new BeginDissolve());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its eye goes, it cries out, and it begins to break up.</summary>
    private sealed class BeginDissolve : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            // An update of its own, as on the cartridge: its parts go, it cries out, and its body begins to break up.
            phantoon._dissolve = 1;
            phantoon._phase.ChangeTo(new Dissolving());

            // Its body wavers as it goes: a longer wave that starts flat and grows a pixel an update.
            (phantoon._waveQuarters, phantoon._waveAsked) = (0, phantoon.Values.DyingWaveLines);
            phantoon.Whole.ShowInBlocks(phantoon._dissolve);

            // His eye goes; his mouth and tentacles stay, and are drawn out with his body until he is gone, as
            // the cartridge's body layer shows the whole of him.
            phantoon.PartVisual("Eye")?.SetShown(false);
            phantoon.Sound(phantoon.Values.DyingCry);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It breaks up into larger and larger blocks, wavering.</summary>
    private sealed class Dissolving : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon._waveQuarters = Math.Min(phantoon._waveQuarters + phantoon.Values.DyingWaveGrowth, phantoon.Values.DyingWaveQuarters);

            // The blocks grow a size on each update the clock gives them, and on the one that finds them at their
            // largest its body begins to fade.
            if (clock % phantoon.Values.DissolveEvery != 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (phantoon._dissolve < phantoon.Values.DissolveSizes)
            {
                // Its body is shown in blocks of the size it has reached.
                phantoon._dissolve++;
                phantoon.Whole.ShowInBlocks(phantoon._dissolve);
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon._phase.ChangeTo(new DyingFadeOut());
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>What is left of it fades away.</summary>
    private sealed class DyingFadeOut : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon._waveQuarters = Math.Min(phantoon._waveQuarters + phantoon.Values.DyingWaveGrowth, phantoon.Values.DyingWaveQuarters);
            if (phantoon.FadeOut(clock))
                phantoon._phase.ChangeTo(new AlmostDead());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>What is left of it is put out of the way.</summary>
    private sealed class AlmostDead : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            // An update of its own, on which what is left of it is cleared away and the wait for the power begins.
            // His body is put out of the way as the cartridge puts it, its parts of a pixel kept.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(phantoon._clearedPlace.X), phantoon.Position.Y.WithWhole(phantoon._clearedPlace.Y));
            (phantoon._waving, phantoon._waveAsked) = (false, null);
            phantoon.Whole.ShiftRows(null);
            phantoon.Whole.ShowInBlocks(1);
            phantoon._phase.ChangeTo(new Dead());
            phantoon._wait = phantoon.Values.PowerWaitUpdates;
            phantoon._powerStep = 0;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>The ship's power comes back, after which it scatters its drops and is gone.</summary>
    private sealed class Dead : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            // The wait runs out on its last update, which is the first the power may take a step on. The power
            // comes back over the room a step on each update the clock gives it: the first moves nothing, each
            // of the next an equal part of the way, the last is shown once more, and on the step after that the
            // room keeps its powered colours and everything else of its going is done.
            if (phantoon._wait > 0 && --phantoon._wait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (clock % phantoon.Values.PowerStepEvery != 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            if (phantoon._powerStep <= phantoon._powerOn.Count + 1)
            {
                int part = Math.Min(phantoon._powerStep, phantoon._powerOn.Count);
                if (part > 0)
                    phantoon.Tell(phantoon.ToldOfRoom, phantoon._powerWords[part - 1]);
                phantoon._powerStep++;
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon.DropScattered(phantoon._scatteredDrops, phantoon.Values.DeathDrops, phantoon._dropScatter, PixelPosition.Origin);

            phantoon.AskVictoryMusic();
            phantoon.SetFightDoor(false);
            phantoon.Die();
            return phantoon._phase.Current;
        }
    }
}
