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
/// Its rise out of the floor in a hail of rocks.
/// </content>
public partial class Kraid
{
    /// <summary>How many more updates rocks fly up at the pace they do now, while it rises.</summary>
    private int _rocksWait;

    /// <summary>
    /// Has it wait <paramref name="updates"/> updates before it rises, in place of its own wait: the demonstration
    /// that plays in its room shortens it.
    /// </summary>
    /// <param name="updates">How many updates it waits from now.</param>
    /// <exception cref="InvalidOperationException">It is no longer waiting to rise.</exception>
    public virtual void WaitBeforeRising(int updates)
    {
        if (_stage.Current is not Rising || _rise.Current is not Wait)
            throw new InvalidOperationException("Kraid can be told how long to wait before rising only while it waits to rise.");
        _wait = updates;
    }

    /// <summary>
    /// Its rising out of the floor: Samus is kept to the first screen while rocks fly and it comes up, but not in a
    /// randomizer game, where she may come in by the door of the second and is let go back out by it, as Map Rando has it (#5066).
    /// </summary>
    /// <param name="samus">The player, kept to the first screen.</param>
    protected virtual void StepRise(Player samus)
    {
        if (samus.Position.X.Whole >= Values.RiseHoldsSamusLeftOf && !Room.Progress.Has(StoryEvents.AllItemsSpawn))
        {
            // Only her whole pixels across are set, and the view takes her to have stood there, so that her next move
            // away from the screen's edge is followed as her own.
            samus.BeMovedAcrossUnfollowed(new PixelPosition(samus.Position.X.WithWhole(Values.RiseHoldsSamusLeftOf), samus.Position.Y));
        }
        _rise.Step();
    }

    /// <summary>It waits under the floor, not shown.</summary>
    private sealed class Wait : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            if (--kraid._wait <= 0)
                kraid._rise.ChangeTo(new ShowBody());
            return kraid._rise.Current;
        }
    }

    /// <summary>Its body and head are shown, still under the floor.</summary>
    private sealed class ShowBody : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid.Visual?.SetShown(true);
            kraid.GetNodeOrNull<ActorVisual>("Head")?.SetShown(true);
            kraid._rise.ChangeTo(new StartQuake());
            return kraid._rise.Current;
        }
    }

    /// <summary>The room begins to shake and the fight's music is asked for.</summary>
    private sealed class StartQuake : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid._rise.ChangeTo(new SlowRocks());
            kraid._rocksWait = kraid.Values.SlowRocksUpdates;
            kraid._wait = kraid.Values.RiseShakeUpdates;
            kraid.Room.RunShake(kraid.Values.RiseShakeUpdates);
            kraid.AskFightMusic();
            return kraid._rise.Current;
        }
    }

    /// <summary>A rock flies up every sixteenth update.</summary>
    private sealed class SlowRocks : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid._wait--;
            if (--kraid._rocksWait <= 0)
            {
                kraid._rocksWait = kraid.Values.FastRocksUpdates;
                kraid._rise.ChangeTo(new FastRocks());
            }
            else if (kraid._rocksWait % kraid.Values.SlowRockEvery == 0)
                kraid.ThrowRisingRock();
            return kraid._rise.Current;
        }
    }

    /// <summary>A rock flies up every eighth update.</summary>
    private sealed class FastRocks : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            kraid._wait--;
            if (--kraid._rocksWait <= 0)
                kraid._rise.ChangeTo(new RaiseBody());
            else if (kraid._rocksWait % kraid.Values.FastRockEvery == 0)
                kraid.ThrowRisingRock();
            return kraid._rise.Current;
        }
    }

    /// <summary>It comes up, rocking from side to side, among more rocks.</summary>
    private sealed class RaiseBody : State<Kraid>
    {
        /// <inheritdoc/>
        public override State<Kraid> Step(Kraid kraid)
        {
            // Two rocks fly in every eight updates of the shaking that is left.
            kraid._wait = Math.Max(0, kraid._wait - 1);
            if (kraid._wait % 8 is 0 or 2)
                kraid.ThrowRisingRock();
            kraid.Position = new PixelPosition(kraid.Position.X + Pixels.FromWhole(kraid.Position.Y.Whole % 4 >= 2 ? 1 : -1), kraid.Position.Y - Pixels.FromNumber(kraid.Values.RiseSpeed));
            if (kraid.Position.Y.Whole >= kraid.RisenY)
                return kraid._rise.Current;
            kraid.Position = new PixelPosition(Pixels.FromWhole(kraid.RiseStart.X), kraid.Position.Y);
            kraid._stage.ChangeTo(new Fighting());
            kraid.ShowMouth(kraid._mouth, kraid._openLeft);
            kraid.BeginFirstThinking();
            kraid._foot.ChangeTo(new FootDoingFirstThinking());
            kraid._footWait = kraid.Values.LungeDelayUpdates;
            kraid.PlayPart("Arm", "arm_normal");
            return kraid._rise.Current;
        }
    }

    /// <summary>Throws a rock up out of the floor near it.</summary>
    protected virtual void ThrowRisingRock()
    {
        // Everything about it is read from the number last drawn: how far from Kraid it starts and on which side, how
        // fast it sets off to the right, in sixteenths of a pixel, and which of the two rocks it looks like.
        RandomDraw draw = Random.Last;
        int across = draw.Part(0, 6);
        if (draw.Part(0, 1) == 0)
            across = -(across + 1);
        Pixels side = Pixels.FromNumber(draw.Part(4, 6) / 16.0);
        Projectile rock = Fire(draw.Part(4, 1) == 1 ? "rising_rock_small" : "rising_rock", PixelPosition.FromWhole(Position.X.Whole + across, Values.RisingRockY), new PixelVelocity(side, Pixels.FromWhole(Values.RisingRockRise)));

        // A rock with no place free in the room is not thrown, and not heard.
        if (rock.GetParent() == Room)
            Sound(Values.RockSound);
    }
}
