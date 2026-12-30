using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its death: its head's fall and its body's, a segment at a time.
/// </content>
public partial class Botwoon
{
    /// <summary>How many more updates each segment waits before it falls, once it is dying. This and the three after it are made as its values are read, one place for each segment.</summary>
    private int[] _segmentFallWait = [];

    /// <summary>How far along the speed curve each segment's fall has come, in 256ths of a mark.</summary>
    private int[] _segmentFallPlace = [];

    /// <summary>The part of a pixel each falling segment has fallen beyond the whole pixel it is shown at.</summary>
    private int[] _segmentFallPart = [];

    /// <summary>Whether each segment has fallen to the floor and blown up.</summary>
    private bool[] _segmentLanded = [];

    /// <summary>The speeds its falls follow; null until it is in its room.</summary>
    private SpeedCurve? _curve;

    /// <summary>How far along the speed curve its head's fall has come, in 256ths of a mark.</summary>
    private int _headFallPlace;

    /// <summary>Dead and all of it out of the wall, it hangs before its head falls.</summary>
    private sealed class DeathDelay : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (Countdown.EndsOnStep(ref botwoon._wait))
                botwoon._phase.ChangeTo(new HeadFalling());
            return botwoon._phase.Current;
        }
    }

    /// <summary>Its head falls to the floor.</summary>
    private sealed class HeadFalling : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.Position += new PixelOffset(Pixels.Zero, botwoon.Curve.SpeedAt(botwoon._headFallPlace));
            if (botwoon.Position.Y.Whole < botwoon.Values.FloorY)
            {
                botwoon._headFallPlace += botwoon.Values.FallStep;
                return botwoon._phase.Current;
            }

            botwoon.Position = new PixelPosition(botwoon.Position.X, botwoon.Position.Y.WithWhole(botwoon.Values.FloorY));
            botwoon._phase.ChangeTo(new WaitingForBody());
            botwoon.Explode(botwoon.Position);
            botwoon._headTangible = false;
            botwoon.Visual?.SetShown(false);
            return botwoon._phase.Current;
        }
    }

    /// <summary>Its head has blown up on the floor, and it waits for its tail to land.</summary>
    private sealed class WaitingForBody : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (botwoon._segmentLanded[0])
                botwoon.BeginWallFall();
            return botwoon._phase.Current;
        }
    }

    /// <summary>The speed curve its falls follow.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException("Botwoon is not in a room.");

    /// <summary>Lets its body fall, each segment after its own wait, the one nearest the head first.</summary>
    protected virtual void FallBody()
    {
        for (int segment = Values.Segments - 1; segment >= 0; segment--)
        {
            if (_segments[segment] is not { } held)
                continue;
            if (_segmentFallWait[segment] > 0)
            {
                _segmentFallWait[segment]--;
                continue;
            }

            // It falls by the whole of the curve's speed, parts of a pixel and all, as its head does: slowly at
            // first, so that a segment hangs for a while before it is seen to drop.
            (int x, int y) = (_body.Links[segment].Position.X.Whole, _body.Links[segment].Position.Y.Whole);
            Pixels down = Pixels.FromParts(y, _segmentFallPart[segment]) + Curve.SpeedAt(_segmentFallPlace[segment]);
            (y, _segmentFallPart[segment]) = (down.Whole, down.Fraction);
            _segmentFallPlace[segment] += Values.FallStep;
            if (y >= Values.FloorY)
            {
                y = Values.FloorY;
                _segmentLanded[segment] = true;
                _body.Links[segment].Hidden = true;
                _segments[segment] = null;

                // The segment becomes its explosion, which holds its place until it has played.
                if (Values.ExplosionEffect.Length > 0)
                    Room.SpawnInPlaceOf(held, Effect.Of(FrameTimeline.Read(Room.Content, Values.ExplosionEffect), PixelPosition.FromWhole(x, y), holdsPlace: true));
                else
                    Room.Remove(held);
                Sound(Values.ExplosionSound);
            }

            _body.Links[segment].Position = PixelPosition.FromWhole(x, y);
        }
    }

    /// <summary>Leaves an explosion, with its sound.</summary>
    /// <param name="at">Where in the room, whose whole pixels alone are taken.</param>
    protected virtual void Explode(PixelPosition at)
    {
        // The explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays,
        // and is not made with none free.
        if (Values.ExplosionEffect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, Values.ExplosionEffect, PixelPosition.FromWhole(at.X.Whole, at.Y.Whole));
        Sound(Values.ExplosionSound);
    }
}
