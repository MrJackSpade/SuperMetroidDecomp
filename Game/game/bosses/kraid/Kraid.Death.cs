using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its death: sinking back into the floor, the platforms crumbling after it, and what follows once it has sunk.
/// </content>
public partial class Kraid
{
    /// <summary>What it scatters when it has sunk.</summary>
    private DropTable _scatteredDrops = DropTable.Nothing;

    /// <summary>The crumbling of the floor's spikes as it dies; null until its values are read.</summary>
    private PatchSequence? _deathSpikes;

    /// <summary>The pieces of the platforms that crumble as it sinks, each at its height.</summary>
    private readonly List<Crumble> _sinkCrumbles = [];

    /// <summary>How many more updates until its sinking is next heard.</summary>
    private int _sinkSound;

    /// <summary>Its death: a last cry in the dark, and then it sinks, the platforms crumbling after it.</summary>
    protected virtual void StepDeath()
    {
        _death.Step();
    }

    /// <summary>It cries out as its room fades to black.</summary>
    private sealed class FadeOut : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            // The room fades from what it shows: its colours once its growth's fade is done, its own before.
            if (!kraid.StepBackdropFade(kraid.HasGrown ? kraid._dyingBackdrop : kraid._dyingUngrownBackdrop))
                return kraid._death.Current;
            // With the room dark its body is drawn behind the room's tiles again, grown or not.
            kraid._death.ChangeTo(new DeathShowBody());
            kraid.SetPartDepth("Visual", RoomDepth.BehindRoom);
            return kraid._death.Current;
        }
    }

    /// <summary>Its body is behind the room's tiles again, for one update.</summary>
    private sealed class DeathShowBody : State<Kraid>
    {
        /// <inheritdoc/>
        public override string Name => "ShowBody";

        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            kraid._death.ChangeTo(new StartSinking());
            return kraid._death.Current;
        }
    }

    /// <summary>The room begins to shake and its parts take the poses it sinks in.</summary>
    private sealed class StartSinking : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            kraid._death.ChangeTo(new Sink());
            kraid._sinkSound = kraid.Values.SinkFirstSoundUpdates;
            kraid.Room.Shake(kraid.Values.SinkShakeStrength, kraid.Values.SinkShakeUpdates, ShakeWay.Down, ShakeReach.Tiles);
            kraid.PlayPart("Arm", "arm_rising_or_sinking", restart: true);
            kraid.PlayPart("Foot", "foot_initial", restart: true);
            kraid._foot.ChangeTo(new Resting());
            return kraid._death.Current;
        }
    }

    /// <summary>It sinks a pixel an update, the platforms crumbling after it.</summary>
    private sealed class Sink : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.StepHead();
            if (--kraid._sinkSound <= 0)
            {
                kraid.Sound(kraid.Values.RockSound);
                kraid._sinkSound = kraid.Values.SinkSoundUpdates;
            }

            // It says which piece of the platforms crumbles, the first at its height, by its number; what it tells crumbles it.
            int crumble = kraid._sinkCrumbles.FindIndex(step => step.At == kraid.Position.Y.Whole);
            if (crumble >= 0)
            {
                kraid.DropCeilingRock(kraid._sinkCrumbles[crumble].RockX);
                kraid.Tell(kraid.ToldOfRoom, $"sink_crumble_{crumble}");
            }

            kraid.Position += PixelOffset.FromWhole(0, kraid.Values.SinkPixels);
            if (kraid.Position.Y.Whole < kraid.SunkY)
                return kraid._death.Current;
            // Sunk, it has the room given back its own place for Samus in the view, before its drops.
            kraid.Tell(kraid.ToldWhenSunk, "sunk");
            kraid.DropScattered(kraid._scatteredDrops, kraid.Values.DeathDrops, Engine.Shared.Scatter.From(kraid.Values.DropScatter), PixelPosition.Origin);

            foreach (string part in new[] { "Arm", "Foot", "Head" })
                kraid.GetNodeOrNull<ActorVisual>(part)?.SetShown(false);

            // Its room is drawn anew before its last fade too, and the shared count starts over.
            kraid.FadeCount.Restart();
            kraid._backdropStep = 0;
            kraid._stage.ChangeTo(new SunkStage());
            kraid._sinking.ChangeTo(new HideBody());
            return kraid._death.Current;
        }
    }

    /// <summary>Once it has sunk the room comes back out of the dark, and it is gone.</summary>
    protected virtual void StepSunk()
    {
        _sinking.Step();
    }

    /// <summary>Its body is no longer shown.</summary>
    private sealed class HideBody : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.Visual?.SetShown(false);
            kraid._wait = kraid.Values.SunkWaitUpdates;
            kraid._sinking.ChangeTo(new SinkingWait());
            return kraid._sinking.Current;
        }
    }

    /// <summary>A few updates pass in the dark.</summary>
    private sealed class SinkingWait : State<Kraid>
    {
        /// <inheritdoc/>
        public override string Name => "Wait";

        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (--kraid._wait <= 0)
                kraid._sinking.ChangeTo(new FadeIn());
            return kraid._sinking.Current;
        }
    }

    /// <summary>The room comes back out of the dark, and its victory's music is asked for.</summary>
    private sealed class FadeIn : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // What is left of it in a room it was beaten in takes the count's steps alone: the room has the
            // fade's last colours already.
            if (!(kraid.Sunk ? kraid.FadeCount.TakeStep(kraid.Values.BackdropFadeSteps - 1) : kraid.StepBackdropFade(kraid._sunkBackdrop)))
                return kraid._sinking.Current;
            kraid.AskVictoryMusic();
            kraid._sinking.ChangeTo(new Finished());

            // Beaten here and now, it is gone. What was left of it stays as it is, and does nothing more.
            if (!kraid.Sunk)
                kraid.Die();
            return kraid._sinking.Current;
        }
    }

    /// <summary>All of it is over.</summary>
    private sealed class Finished : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            return kraid._sinking.Current;
        }
    }
}
