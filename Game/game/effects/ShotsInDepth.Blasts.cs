using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The blasts her weapons leave, and which things burn as one.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>A blast burning in the scene, and its light in the room.</summary>
    private sealed class Burning
    {
        /// <summary>What burns in the scene, in place of the picture the room would show.</summary>
        public required BlastInDepth Blast { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Its light's strength, steadied with SOFT FLASHES.</summary>
        public SteadyLight Steady { get; } = new();

        /// <summary>Whether what shows it was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The brightest any blast lights the room (<see cref="BlastInDepth.Brightness"/> at its most), by which its light's steadying is measured.</summary>
    private const float BlastBrightest = 1.3f;

    /// <summary>The blasts burning, each by Godot's number of what shows it: an effect, a shot or an enemy's remains.</summary>
    private readonly Dictionary<ulong, Burning> _blasts = [];

    /// <summary>The blasts burning in the room are each shown and lit as they burn, and those whose thing is gone are freed.</summary>
    /// <param name="frame">The frame being settled.</param>
    private void SettleBlasts(Settling frame)
    {
        Room room = frame.Room;
        float delta = frame.Delta;
        float given = frame.Given;
        long played = frame.Played;
        // The blasts her weapons leave (each beam's burst, the missiles', the bomb's, a shot's on what it cannot hurt) are
        // each a designed effect of their own, lighting the room as they burn.
        foreach (Burning burning in _blasts.Values)
            burning.Seen = false;
        foreach (Node2D thing in ChildrenOf<Node2D>(room))
        {
            // An enemy's death plays on its remains, which then leave its drop; an effect, a shot's burst, plays on its own.
            if (thing is not (Effect or Projectile or Remains) || Showing(thing) is not { ShownPicture: { } picture } visual
                || !ShowsBlast(visual)
                || (thing is Remains remains && Crumbling(room, remains)))
                continue;
            ulong id = thing.GetInstanceId();
            if (!_blasts.TryGetValue(id, out Burning? burning))
            {
                if (IsTaken(BlastLookName, id))
                    continue;
                _blastIsGames = false;
                room.LoadLook(BlastLookName, (Shots: this, Id: id, Thing: thing, Visual: visual, Picture: picture),
                    static of => SeenOf(of.Thing), static of => of.Shots.BeginBlast(of.Id, of.Visual, of.Picture));
                if (!_blastIsGames)
                {
                    Take(BlastLookName, id, visual);
                    continue;
                }

                visual.Modulate = new Color(1, 1, 1, 0);
                if (!_blasts.TryGetValue(id, out burning))
                    continue;
            }

            visual.Modulate = new Color(1, 1, 1, 0);
            burning.Seen = true;
            // An enemy's death burns where its remains lie, whatever they show: the middle of sprites flying apart (#5532) moves.
            Vector2 middle = visual.ToGlobal(thing is Remains ? Vector2.Zero : visual.ShownMiddle);
            burning.Blast.Show(frame.InScene(middle), delta);
            burning.Light.Enabled = burning.Blast.Brightness > 0.02f;
            burning.Light.GlobalPosition = middle;
            burning.Light.Color = burning.Blast.Colour;
            // With SOFT FLASHES it flares and fades by a fifth of its strongest an update at most.
            burning.Light.Energy = burning.Steady.Energy(room.Light, played, 3.6f * burning.Blast.Brightness * given, 3.6f * BlastBrightest * given);
            burning.Light.TextureScale = 0.35f + burning.Blast.Reach / 28f;
        }

        foreach ((ulong gone, Burning kept) in _blasts)
        {
            if (kept.Seen)
                continue;
            kept.Blast.Free();
            kept.Light.QueueFree();
            _blasts.Remove(gone);
        }
    }

    /// <summary>Whether the game's own is made for the blast now beginning: false where a look took its place.</summary>
    private bool _blastIsGames;

    /// <summary>The game's own blast is made for the thing <paramref name="id"/>, shown by <paramref name="visual"/> in <paramref name="picture"/>: burning in the scene, where the step it shows names a form that begins a blast.</summary>
    /// <param name="id">Godot's number of the thing.</param>
    /// <param name="visual">The visual that shows it, whose step's form says which blast it is.</param>
    /// <param name="picture">The picture shown, whose most coloured colour the blast takes.</param>
    private void BeginBlast(ulong id, ActorVisual visual, Texture2D picture)
    {
        _blastIsGames = true;
        // A shot may show a blast as it flies, as a bomb's burst a Reflec sent down shows a missile's.
        if (BlastInDepth.Of(FormOf(visual), Told) is { } blast)
            _blasts[id] = new Burning { Blast = BlastInDepth.Begin(_blastsLayer.Scene, blast, MostColoured(picture)), Light = MakeLight() };
    }

    /// <summary>Whether a thing shows a blast now: whether the step its visual shows names a form that begins one (<see cref="InDepthFormData.Blast"/>).</summary>
    /// <param name="visual">The visual that shows a thing of the room that is no enemy and no pickup.</param>
    private bool ShowsBlast(ActorVisual visual) => FormOf(visual) is { Blast: not null };

    /// <summary>Whether the death of an enemy a power bomb killed is crumbling to dust (DustCrumble), and is not seen.</summary>
    /// <param name="room">The room it died in.</param>
    /// <param name="remains">What its death left.</param>
    private static bool Crumbling(Room room, Remains remains)
    {
        foreach (DustCrumble crumble in ChildrenOf<DustCrumble>(room))
        {
            if (crumble.Hides(remains))
                return true;
        }

        return false;
    }
}
