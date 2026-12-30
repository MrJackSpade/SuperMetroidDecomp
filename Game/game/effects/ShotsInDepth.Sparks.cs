using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The sparks of the enemies, pickups and effects that are drawn in depth where they stand.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>
    /// How far from the display, in pixels, a spark is built (<see cref="SparkInDepth"/>): the furthest anything of it
    /// reaches, its light (128 pixels across its picture's middle, at 0.55) and the sparks it throws (falling 260 pixels a
    /// second each second for their 0.75 seconds, 73 pixels), five tiles.
    /// </summary>
    private const int SparkReach = 80;

    /// <summary>A Wrecked Ship spark, in the scene (<see cref="SparkInDepth"/>).</summary>
    private sealed class Sparking
    {
        /// <summary>The spark, as it is built in the scene.</summary>
        public required SparkInDepth Spark { get; init; }

        /// <summary>Whether what shows it was found near the display in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The sparks near the display, each by Godot's number of what shows it: an enemy, a shot or an effect.</summary>
    private readonly Dictionary<ulong, Sparking> _sparks = [];

    /// <summary>The Wrecked Ship's sparks near the display are each built, and those no longer near it, or gone, are freed.</summary>
    /// <param name="frame">The frame being settled.</param>
    private void SettleSparks(Settling frame)
    {
        Room room = frame.Room;
        PixelRect view = frame.View;
        // The Wrecked Ship's sparks, the ones they drip and the trails those leave: built as what they show, at the depth
        // each stands at. Only those near enough to the display for anything of them to reach into it are: one further
        // off is let go, as one gone is, and built again as it comes near. The awakened Wrecked Ship's main shaft built
        // every spark on its walls and every spark they dripped, the whole shaft over, each frame (#4590).
        foreach (Sparking sparking in _sparks.Values)
            sparking.Seen = false;
        Rect2 near = new Rect2(view.Left, view.Top, view.Width, view.Height).Grow(SparkReach);
        foreach (Node2D thing in ChildrenOf<Node2D>(room).Where(thing => thing is Enemy or Projectile or Effect))
        {
            if (!near.HasPoint(room.ToLocal(thing.GlobalPosition)))
                continue;
            if (ChildrenOf<ActorVisual>(thing).FirstOrDefault() is { } visual && FormOf(visual) is { } form && SparkInDepth.Of(form) is { } sparked)
                SettleSpark(frame, thing, visual, form, sparked, StandingAt(frame, visual.ZAsRelative ? thing.ZIndex + visual.ZIndex : visual.ZIndex));
        }

        foreach ((ulong gone, Sparking kept) in _sparks)
        {
            if (kept.Seen)
                continue;
            kept.Spark.Free();
            _sparks.Remove(gone);
        }
    }

    /// <summary>
    /// A Wrecked Ship spark, its picture made clear, built in the scene: its knot, arcs and sparks while its picture
    /// shows, its sparks burning out between.
    /// </summary>
    /// <param name="frame">The frame being settled.</param>
    /// <param name="thing">What shows it in the room.</param>
    /// <param name="visual">The visual that shows its picture, which is made clear.</param>
    /// <param name="form">What the data says of the form the step it shows names.</param>
    /// <param name="kind">What kind of spark that form is of.</param>
    /// <param name="layer">The scene it is built in.</param>
    private void SettleSpark(Settling frame, Node2D thing, ActorVisual visual, InDepthFormData form, SparkInDepth.Kind kind, Layer layer)
    {
        Room room = frame.Room;
        float delta = frame.Delta;
        long played = frame.Played;
        ulong id = thing.GetInstanceId();
        if (!_sparks.TryGetValue(id, out Sparking? sparking))
        {
            if (IsTaken(SparkLookName, id))
                return;
            room.LoadLook(SparkLookName, (Shots: this, Id: id, Thing: thing, Layer: layer, Kind: kind), static of => SeenOf(of.Thing),
                static of => of.Shots._sparks[of.Id] = new Sparking { Spark = new SparkInDepth(of.Layer.Scene, of.Shots, of.Kind) });
            if (!_sparks.TryGetValue(id, out sparking))
            {
                Take(SparkLookName, id, visual);
                return;
            }
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        sparking.Seen = true;
        if (visual.ShownPicture is not { } picture || !visual.IsVisibleInTree())
        {
            sparking.Spark.Hide(room.Light, played);
            return;
        }

        Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
        sparking.Spark.Show(middle, frame.InScene(middle), visual.Picture, form.Large == true, MostColoured(picture), delta, room.Light, played);
    }
}
