using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// Her beam shots: each modelled from its picture, where it stands and how it turns, and the light it casts.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>One shot in the scene: its picture made solid, and its light in the room.</summary>
    private sealed class Solid
    {
        /// <summary>What shows the shot in the scene, in the form of the picture it shows now.</summary>
        public required MeshInstance3D Body { get; init; }

        /// <summary>Its light in the room.</summary>
        public required PointLight2D Light { get; init; }

        /// <summary>Whether its shot was found in the frame being settled: one that was not is freed.</summary>
        public bool Seen { get; set; }

        /// <summary>The rainbow laid over a hyper shot's body, made the first time it is one.</summary>
        public StandardMaterial3D? Rainbow { get; set; }

        /// <summary>A hyper shot's colour as its body and its light show it, steadied with SOFT FLASHES.</summary>
        public Engine.World.SteadyLight Steady { get; } = new();
    }

    /// <summary>How far round the rainbow a hyper shot's colour moves each second, in turns.</summary>
    private const float RainbowTurns = 3f;

    /// <summary>A picture's 3D body, about the shot's place, its own colour for its light (its most coloured pixel's), and how far it reaches from that place.</summary>
    /// <param name="Form">The body's form and the jets it trails.</param>
    /// <param name="Colour">The colour of its light.</param>
    /// <param name="Reach">How far its furthest pixel lies from the shot's place, in pixels.</param>
    private sealed record Made(ShotModel.Form Form, Color Colour, float Reach);

    /// <summary>The kind every beam's hit is of, by which her beam shots are told from her other shots.</summary>
    private static readonly HitKind Beam = new("beam");

    /// <summary>
    /// Each shot picture's body, by the name of the picture drawn (<see cref="ActorVisual.ShownName"/>), one drawing turned to
    /// each way a shot flies being a picture for each, and where that picture lies from the shot's place, one sprite moved
    /// from side to side being the same picture at each: worked out once a session. Kept by the picture's texture, it was
    /// worked out again in every room, the texture let go of with the room before (a missile's first flight in a room
    /// held its frame 15 to 30 ms); a shot's pictures are few.
    /// </summary>
    private static readonly KeptOfLibrary<(string Name, Vector2I Offset), Made> Solids = new();

    /// <summary>Her beam shots in the scene, each by Godot's number of its shot.</summary>
    private readonly Dictionary<ulong, Solid> _shots = [];

    /// <summary>One of her beam shots: its picture made clear, and its 3D body and its light in its place.</summary>
    /// <param name="frame">The frame being settled.</param>
    /// <param name="shot">The shot.</param>
    /// <param name="visual">The visual that shows its picture, which is made clear.</param>
    private void SettleShot(Settling frame, Projectile shot, ActorVisual visual)
    {
        Room room = frame.Room;
        float given = frame.Given;
        long played = frame.Played;
        ulong id = shot.GetInstanceId();
        if (!_shots.TryGetValue(id, out Solid? solid))
        {
            if (IsTaken(ShotLookName, id))
                return;
            room.LoadLook(ShotLookName, (Shots: this, Id: id, Shot: shot), static of => new Engine.Looks.SeenShot(of.Shot), static of => of.Shots._shots[of.Id] = of.Shots.MakeSolid());
            if (!_shots.TryGetValue(id, out solid))
            {
                Take(ShotLookName, id, visual);
                return;
            }
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        solid.Seen = true;
        if (visual.ShownPicture is not { } picture)
        {
            solid.Body.Visible = false;
            solid.Light.Enabled = false;
            return;
        }

        Made made = SolidOf(room.Content, room.Content.Named(visual.ShownName), visual.ShownOffset, picture);
        // Its light stands at the shot's own place, about which its body is built, wherever its sprites lie: the Wave
        // Beam's orb swings from side to side of a light that flies straight.
        Vector2 place = visual.GlobalPosition;
        solid.Body.Visible = true;
        ShotModel.Dress(solid.Body, made.Form);
        solid.Body.Position = frame.InScene(place);
        solid.Body.Scale = new Vector3(visual.ShownMirrored ? -1 : 1, 1, 1);
        solid.Light.Enabled = true;
        solid.Light.Energy = ShotStrength * given;
        solid.Light.GlobalPosition = place;
        solid.Light.Color = made.Colour;
        // A hyper shot cycles through the rainbow, as the cartridge's does: its body washed in the colour and its
        // light that colour (the owner's, 2026-12-01); with SOFT FLASHES each channel of it moves a fifth an update at most.
        if (shot.OwnTimeline is { Length: > 0 } own && Engine.Shared.FrameTimeline.Read(room.Content, own).Steps is [{ Form: var first }, ..]
            && Told.Forms.GetValueOrDefault(first) is { Hyper: true })
        {
            Color hue = solid.Steady.Colour(room.Light, played, Color.FromHsv(room.PlaySeconds * RainbowTurns % 1f, 0.85f, 1f));
            solid.Rainbow ??= new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, BlendMode = BaseMaterial3D.BlendModeEnum.Mul,
            };
            solid.Rainbow.AlbedoColor = hue;
            solid.Body.MaterialOverlay = solid.Rainbow;
            solid.Light.Color = hue;
        }
        else
        {
            solid.Body.MaterialOverlay = null;
        }

        // A ball of energy lights the room about it, as far again as it is large and more, and shows in the air.
        solid.Light.TextureScale = 0.45f + made.Reach / 50f;
    }

    /// <summary>Frees the body and the light of each of her beam shots not found in the frame being settled.</summary>
    private void FreeShotsUnseen()
    {
        foreach ((ulong gone, Solid kept) in _shots)
        {
            if (kept.Seen)
                continue;
            kept.Body.QueueFree();
            kept.Light.QueueFree();
            _shots.Remove(gone);
        }
    }

    /// <summary>
    /// Whether <paramref name="shot"/>, shown by <paramref name="visual"/>, is one of her beam shots, which are drawn in
    /// depth: known by the form the step it shows names (<see cref="InDepthFormData.BeamShot"/>), since a shinespark's echoes hit as a beam does and repeat her body's picture. A VAR
    /// Beam shot is not: it is black with white highlights (<see cref="VarBeamLook"/>, #4624), which a scene added onto the
    /// room cannot show, so its picture shows as it is, in that look.
    /// </summary>
    /// <param name="shot">Any projectile in the room, hers or an enemy's.</param>
    /// <param name="visual">The visual that shows it.</param>
    /// <param name="samus">Samus, who must have launched it.</param>
    private bool IsBeamShotInDepth(Projectile shot, ActorVisual visual, Samus samus) =>
        ReferenceEquals(shot.Launcher, samus) && shot.Hit.Kinds.Contains(Beam) && FormOf(visual) is { BeamShot: true }
        && shot.GetNodeOrNull<VarBeamLook>("Look") is null;

    /// <summary>A shot's body, with no form yet, put into the scene of shots, and its light.</summary>
    private Solid MakeSolid()
    {
        var body = new MeshInstance3D();
        _shotsLayer.Scene.AddChild(body);
        return new Solid { Body = body, Light = MakeLight() };
    }

    /// <summary>
    /// A picture's 3D body, worked out once (<see cref="ShotModel"/>); its most coloured pixel's colour for its light;
    /// and how far its pixels reach from the shot's place.
    /// </summary>
    /// <param name="content">The library the picture comes from, for which its body is kept while its mods are laid as they are.</param>
    /// <param name="name">The name of the picture drawn, by which, with where it lies, its body is kept.</param>
    /// <param name="offset">Where its top-left corner lies from the shot's place, before it is mirrored.</param>
    /// <param name="picture">The picture, read only the first time.</param>
    private static Made SolidOf(ContentLibrary content, string name, Vector2I offset, Texture2D picture)
    {
        Dictionary<(string Name, Vector2I Offset), Made> solids = Solids.For(content);
        if (solids.TryGetValue((name, offset), out Made? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        // Laid on a picture whose middle is the shot's place, from which its body is built and its reach measured.
        Vector2I end = offset + image.GetSize(), half = (-offset).Max(end);
        Image about = Image.CreateEmpty(half.X * 2, half.Y * 2, false, Image.Format.Rgba8);
        about.BlitRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), half + offset);
        int width = about.GetWidth(), height = about.GetHeight();
        byte[] data = about.GetData();
        Color coloured = Colors.White;
        float mostColoured = -1, reach = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (data[i + 3] < 128)
                    continue;
                Color colour = Color.Color8(data[i], data[i + 1], data[i + 2]);
                if (colour.S * colour.V > mostColoured)
                    (mostColoured, coloured) = (colour.S * colour.V, colour);
                reach = Math.Max(reach, new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f).Length());
            }
        }

        return solids[(name, offset)] = new Made(ShotModel.Build(about), coloured, reach);
    }
}
