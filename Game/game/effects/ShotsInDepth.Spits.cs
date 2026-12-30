using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// What enemies spit in flight.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>What an enemy spits, in the scene (<see cref="SpitInDepth"/>), and where in the room it stood last.</summary>
    private sealed class Spitting
    {
        /// <summary>What is spat, as it is built in the scene.</summary>
        public required SpitInDepth Spit { get; init; }

        /// <summary>Whether what shows it was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }

        /// <summary>Where its middle was as it was last shown, in the room's pixels; null before it first was.</summary>
        public Vector2? Last { get; set; }
    }

    /// <summary>What enemies have spat, enemies that look so and energy to be picked up, each by Godot's number of what shows it.</summary>
    private readonly Dictionary<ulong, Spitting> _spits = [];

    /// <summary>What an enemy spits, its picture made clear, built in the scene in flight.</summary>
    /// <param name="frame">The frame being settled.</param>
    /// <param name="thing">What shows it in the room.</param>
    /// <param name="visual">The visual that shows its picture, which is made clear.</param>
    /// <param name="form">What the data says of the form the step it shows names.</param>
    /// <param name="kind">What kind of thing spat that form is of.</param>
    /// <param name="layer">The scene it is built in.</param>
    private void SettleSpit(Settling frame, Node2D thing, ActorVisual visual, InDepthFormData form, SpitInDepth.Kind kind, Layer layer)
    {
        Room room = frame.Room;
        float delta = frame.Delta;
        float given = frame.Given;
        ulong id = thing.GetInstanceId();
        if (!_spits.TryGetValue(id, out Spitting? spitting))
        {
            if (IsTaken(SpitLookName, id))
                return;
            room.LoadLook(SpitLookName, (Shots: this, Id: id, Thing: thing, Layer: layer, Kind: kind), static of => SeenOf(of.Thing),
                static of => of.Shots._spits[of.Id] = new Spitting { Spit = new SpitInDepth(of.Layer.Scene, of.Shots, of.Kind, of.Shots.Told.Spits) });
            if (!_spits.TryGetValue(id, out spitting))
            {
                Take(SpitLookName, id, visual);
                return;
            }
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        spitting.Seen = true;
        // Hidden, as a killed rinka waiting to form again is (#4705), it shows nothing.
        if (visual.ShownPicture is not { } picture || !visual.IsVisibleInTree())
        {
            spitting.Spit.Hide();
            return;
        }

        Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
        // The way it flies, in the room, from where it stood last: none while it stands.
        Vector2 inRoom = room.ToLocal(middle);
        Vector2 going = spitting.Last is { } last ? inRoom - last : Vector2.Zero;
        spitting.Last = inRoom;
        // Its colours as they are shown now, frozen or flashing from a hit (#4710); a spit's pictures are of one region.
        spitting.Spit.Show(middle, frame.InScene(middle), form, picture, colour => visual.ShownAs(colour, 0), delta, going, given, room.Light, frame.Played);
    }

    /// <summary>Frees each thing spat that was not found in the frame being settled.</summary>
    private void FreeSpitsUnseen()
    {
        foreach ((ulong gone, Spitting kept) in _spits)
        {
            if (kept.Seen)
                continue;
            kept.Spit.Free();
            _spits.Remove(gone);
        }
    }
}
