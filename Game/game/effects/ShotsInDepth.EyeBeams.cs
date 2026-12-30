using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The space pirates' eye beams: a bolt laid across each one's picture.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>A space pirate's eye beam in the scene, and its light in the room.</summary>
    private sealed class Zapping
    {
        /// <summary>The beam's bolt, or the knot of its flare before it.</summary>
        public required BoltInDepth Bolt { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Its light's strength and colour, steadied with SOFT FLASHES.</summary>
        public SteadyLight Steady { get; } = new();

        /// <summary>Whether its shot was found in the frame being settled: one whose was not is freed.</summary>
        public bool Seen { get; set; }
    }

    /// <summary>The pirates' eye beams in the scene, each by Godot's number of its shot.</summary>
    private readonly Dictionary<ulong, Zapping> _beams = [];

    /// <summary>For each picture, how far across its drawn pixels reach from its middle, worked out once.</summary>
    private static readonly PerPicture<float> HalfWidths = new();

    /// <summary>A pirate's eye beam: a bolt across its picture's length, or the knot of its flare alone, and its light.</summary>
    /// <param name="frame">The frame being settled.</param>
    /// <param name="thing">What shows it in the room.</param>
    /// <param name="visual">The visual that shows its picture, which is made clear.</param>
    /// <param name="form">What the data says of the form the step it shows names: whether it is a dim beam, or a beam's flare.</param>
    private void SettleEyeBeam(Settling frame, Node2D thing, ActorVisual visual, InDepthFormData form)
    {
        Room room = frame.Room;
        float delta = frame.Delta;
        float given = frame.Given;
        ulong id = thing.GetInstanceId();
        if (!_beams.TryGetValue(id, out Zapping? zapping))
        {
            if (IsTaken(BoltLookName, id))
                return;
            room.LoadLook(BoltLookName, (Shots: this, Id: id, Thing: thing), static of => SeenOf(of.Thing),
                static of => of.Shots._beams[of.Id] = new Zapping { Bolt = new BoltInDepth(of.Shots._shotsLayer.Scene, BoltInDepth.Zigzag), Light = of.Shots.MakeLight() });
            if (!_beams.TryGetValue(id, out zapping))
            {
                Take(BoltLookName, id, visual);
                return;
            }
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        zapping.Seen = true;
        if (visual.ShownPicture is not { } picture)
        {
            zapping.Bolt.Hide();
            zapping.Light.Enabled = false;
            zapping.Steady.Dark();
            return;
        }

        float half = HalfWidthOf(picture);
        Color colour = MostColoured(picture);
        InDepthEyeBeamData told = Told.EyeBeams;
        float strength = form.Dim == true ? (float)told.DimStrength : 1f;
        Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
        Vector3 at = frame.InScene(middle);
        if (form.Flare == true)
            zapping.Bolt.Show(at, at, 0, colour, strength, half * (float)told.FlareWidth, delta);
        else
        {
            // Along its picture as that is turned: the scene's heights go up, where the display's go down.
            (float sine, float cosine) = MathF.SinCos(visual.ShownAngle);
            Vector3 along = new Vector3(cosine, -sine, 0) * half;
            zapping.Bolt.Show(at - along, at + along, 5, colour, strength, 0, delta);
        }
        zapping.Light.Enabled = true;
        zapping.Light.GlobalPosition = middle;
        zapping.Light.Color = zapping.Steady.Colour(room.Light, frame.Played, colour);
        // With SOFT FLASHES it goes from bright to dim and back by a fifth of its strength an update at most.
        zapping.Light.Energy = zapping.Steady.Energy(room.Light, frame.Played, 2.2f * strength * given, 2.2f * given);
        zapping.Light.TextureScale = 0.3f + half / 40f;
    }

    /// <summary>Frees the bolt and the light of each pirate's eye beam not found in the frame being settled.</summary>
    private void FreeEyeBeamsUnseen()
    {
        foreach ((ulong gone, Zapping kept) in _beams)
        {
            if (kept.Seen)
                continue;
            kept.Bolt.Free();
            kept.Light.QueueFree();
            _beams.Remove(gone);
        }
    }

    /// <summary>How far across a picture's drawn pixels reach from its middle, worked out once: an eye beam's half length.</summary>
    /// <param name="picture">The eye beam's picture; one lit by a normal map is measured by its plain picture.</param>
    /// <returns>Half the width of what is drawn of it, in pixels; nothing where nothing is.</returns>
    private static float HalfWidthOf(Texture2D picture)
    {
        if (HalfWidths.TryGetValue(picture, out float known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight(), left = width, right = -1;
        byte[] data = image.GetData();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (data[(y * width + x) * 4 + 3] < 128)
                    continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        return HalfWidths[picture] = right < left ? 0 : (right - left + 1) / 2f;
    }
}
