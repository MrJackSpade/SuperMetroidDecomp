using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The motes of light drawn in to her cannon as she charges.
/// </content>
public sealed partial class FlareInDepth
{
    /// <summary>
    /// A spark of the charge, in the room: where it is in the room's pixels, how far it goes an update, its colour, and
    /// the updates it has lived.
    /// </summary>
    /// <param name="at">Where it is born, in the room's pixels.</param>
    /// <param name="colour">Its colour, which it keeps.</param>
    private sealed class Mote(Vector2 at, Color colour)
    {
        /// <summary>Where it is, in the room's pixels.</summary>
        public Vector2 At = at;

        /// <summary>How far it goes an update, in pixels; it is born still.</summary>
        public Vector2 Speed;

        /// <summary>Its colour: that of the picture's pixel it is born of.</summary>
        public readonly Color Colour = colour;

        /// <summary>How many updates it has lived.</summary>
        public int Age;
    }

    /// <summary>How far from the cannon, in pixels, a mote is drawn toward it at all.</summary>
    private const float MoteReach = 48;

    /// <summary>
    /// How much a mote at the cannon is drawn toward it an update, in pixels an update; less the farther it is, none at its
    /// reach. Slowed by a third from 0.6, its life lengthened to match (the owner's, 2026-12-03, #4405).
    /// </summary>
    private const float MotePull = 0.4f;

    /// <summary>How much of its speed a mote keeps from one update to the next.</summary>
    private const float MoteKeeps = 0.85f;

    /// <summary>How near the cannon, in pixels, a mote is taken in.</summary>
    private const float MoteTakenIn = 2;

    /// <summary>The updates a mote lives at most, and the last of them it shrinks away over.</summary>
    private const int MoteLife = 54, MoteFades = 14;

    /// <summary>
    /// How far from the cannon, in pixels, a mote left behind begins to shrink away, and how far it is gone: running, she
    /// leaves only a short trail (the owner's, 2026-11-30).
    /// </summary>
    private const float MoteFadesFrom = 12, MoteGoneAt = 28;

    /// <summary>The sparks of the charge in the room now.</summary>
    private readonly List<Mote> _motes = [];

    /// <summary>
    /// Each ring that has begun again from its widest, its sparks now further out than those it showed before, gives a mote
    /// where each of its pixels is in the room, in the colour it is shown in.
    /// </summary>
    /// <param name="flare">Samus's own flare, whose rings are its "SlowSparks" and "FastSparks".</param>
    /// <param name="room">The room she is in.</param>
    private void BeginMotes(Node2D flare, Room room)
    {
        foreach (string ring in new[] { "SlowSparks", "FastSparks" })
        {
            if (flare.GetNodeOrNull<ActorVisual>(ring) is not { Visible: true, ShownPicture: { } picture } visual)
            {
                _ringSpread.Remove(ring);
                continue;
            }

            // How far they lie on the whole, from the flare's place and not the picture's middle, which is not at that place
            // for every beam: a ring lies as far out on either side of her, and does not begin again as she turns.
            (Vector2 At, Color Colour, int Region)[] sparks = ColoursOf(picture).Pixels;
            float spread = sparks.Average(spark => (visual.ShownMiddle + spark.At).Length());
            bool begun = !_ringSpread.TryGetValue(ring, out float before) || spread > before;
            _ringSpread[ring] = spread;
            if (!begun)
                continue;
            foreach ((Vector2 at, Color colour, int region) in sparks)
                _motes.Add(new Mote(room.ToLocal(visual.ToGlobal(visual.ShownMiddle + at)), visual.ShownAs(colour, region)));
        }
    }

    /// <summary>
    /// Moves every mote an update: drawn toward the cannon at <paramref name="cannon"/> (none while no glow shows), as
    /// strongly as it is near, slowed a little; taken in once at the cannon, and gone once it has lived its life.
    /// </summary>
    /// <param name="cannon">The end of her arm cannon, in the room's pixels; null for none.</param>
    private void MoveMotes(Vector2? cannon)
    {
        foreach (Mote mote in _motes)
        {
            if (cannon is { } to)
            {
                Vector2 toward = to - mote.At;
                float apart = toward.Length();
                if (apart > 0 && apart < MoteReach)
                    mote.Speed += toward / apart * MotePull * (1 - apart / MoteReach);
            }

            mote.Speed *= MoteKeeps;
            mote.At += mote.Speed;
            mote.Age++;
        }

        _motes.RemoveAll(mote => mote.Age >= MoteLife || Near(mote) <= 0 || (cannon is { } at && mote.At.DistanceTo(at) < MoteTakenIn));
    }

    /// <summary>How much of a mote is left by its distance from the cannon: all of it near, none past its reach.</summary>
    /// <param name="mote">The mote, by where it is now.</param>
    /// <returns>The share of it left, 0 to 1; all of it while the cannon has not been seen.</returns>
    private float Near(Mote mote) => _cannonAt is { } at
        ? Math.Clamp((MoteGoneAt - mote.At.DistanceTo(at)) / (MoteGoneAt - MoteFadesFrom), 0, 1)
        : 1;
}
