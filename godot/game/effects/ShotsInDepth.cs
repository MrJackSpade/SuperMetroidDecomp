using Engine.Actors;
using Engine.Actors.Components;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn in three dimensions (the experiment of #3999). A scene of its own, drawn at
/// the window's size and added onto the room at the depth of what is launched, holds each of her beam shots modelled
/// from its picture (<see cref="ShotModel"/>): smooth forms (spheres, stars of cones, cylinders, tori, bars of energy
/// with a bolt over them, a bullet trailing a jet of flame) as large as the picture's pieces and lying as they lie,
/// coloured from the picture. It stands where the shot's picture stands and turns as the picture is
/// mirrored, and casts the picture's most coloured colour into the room as a light. The blasts her weapons leave (each
/// beam's burst, the missiles' and the bomb's explosions, a shot's spark on what it cannot hurt) are drawn
/// as designed effects of their own (<see cref="BlastInDepth"/>), wherever they burn, each lighting the room as it flares and fades. While she charges, the flare at
/// her cannon is built from its own pictures too (<see cref="FlareInDepth"/>). Her grapple beam is a bundle of thin
/// crackling strands of lightning from her cannon to the line's end, in the line's colour, over everything of the room as the line is drawn, a knot of
/// light at its end and lights along it, and the charge flare's starburst at her cannon in the line's colour, the burst
/// it leaves from; and a space pirate's eye beam is one too, laid across its picture's length in its
/// colour, flickering as its picture goes bright and dim, the flare at the pirate's eye before it a knot of light alone
/// (<see cref="BoltInDepth"/>). What an enemy spits in flight is built in a scene of its own behind all the room's
/// things, so it comes out of its spitter's mouth (<see cref="SpitInDepth"/>: a Fune's or a Namihe's fireball, an eye
/// door's spit), its bursts blasts. The shots', the flare's, the line's, the beams' and the
/// spits' own pictures are made clear, not
/// hidden, so everything of play goes on reading them as before. Presentation alone: nothing of play reads it.
/// </summary>
public partial class ShotsInDepth : Node2D
{
    /// <summary>One shot in the scene: its picture made solid, the flame it burns with, and its light in the room.</summary>
    private sealed class Solid
    {
        public required MeshInstance3D Body { get; init; }
        public List<MeshInstance3D> Flames { get; } = [];
        public required PointLight2D Light { get; init; }
        public bool Seen { get; set; }
    }

    /// <summary>A picture's 3D body, its own colour for its light (its most coloured pixel's), and how far it reaches from its middle.</summary>
    private sealed record Made(ShotModel.Form Form, Color Colour, float Reach);

    private static readonly HitKind Beam = new("beam");
    private static readonly Dictionary<Texture2D, Made> Solids = [];

    /// <summary>The Samus whose shots and charge these are.</summary>
    internal Samus? Of { get; set; }

    /// <summary>
    /// A 3D scene of its own covering the display, a unit to a game pixel, drawn at the window's size and added onto the
    /// room at one depth: one for the shots, among what is launched, and one for the blasts, over everything of the room.
    /// </summary>
    private sealed class Layer
    {
        public SubViewport Scene { get; } = new()
        {
            Name = "Scene", OwnWorld3D = true, TransparentBg = false, Msaa3D = Viewport.Msaa.Msaa4X, Size = new Vector2I(2, 2),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };

        public Camera3D Camera { get; } = new()
        {
            Name = "Camera", Projection = Camera3D.ProjectionType.Orthogonal, Near = 1, Far = 400,
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black,
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.75f,
            },
        };

        public Sprite2D Shown { get; } = new() { Name = "Shown", Centered = false, ZAsRelative = false, ZIndex = RoomDepth.Launched };

        public Layer(Node owner, string name)
        {
            (Scene.Name, Shown.Name) = (name + "Scene", name + "Shown");
            Scene.AddChild(Camera);

            // A light from above and to the left, so each form shows its roundness.
            Scene.AddChild(new DirectionalLight3D { Name = "Key", Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 0.6f });
            owner.AddChild(Scene);
            Shown.Texture = Scene.GetTexture();
            Shown.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
            owner.AddChild(Shown);
        }

        /// <summary>Covers <paramref name="shown"/>, the display in the room, drawn at the window's size.</summary>
        public void Cover(Room room, PixelRect shown, Vector2I window)
        {
            if (Scene.Size != window)
                Scene.Size = window;
            Shown.Visible = true;
            // What is drawn gives off its own light: the world's dark does not dim it.
            Shown.SelfModulate = room.Session.Light.Shining;
            Shown.GlobalPosition = room.ToGlobal(new Vector2(shown.Left, shown.Top));
            Shown.Scale = new Vector2((float)shown.Width / window.X, (float)shown.Height / window.Y);
            Camera.Size = shown.Height;
            Camera.Position = new Vector3(shown.Width / 2f, -shown.Height / 2f, 100);
        }
    }

    private readonly Layer _shotsLayer;
    private readonly Layer _blastsLayer;
    private readonly Layer _spitsLayer;
    private readonly Dictionary<ulong, Solid> _shots = [];

    /// <summary>A blast burning in the scene, and its light in the room.</summary>
    private sealed class Burning
    {
        public required BlastInDepth Blast { get; init; }
        public required PointLight2D Light { get; init; }
        public bool Seen { get; set; }
    }

    private readonly Dictionary<ulong, Burning> _blasts = [];

    /// <summary>A space pirate's eye beam in the scene, and its light in the room.</summary>
    private sealed class Zapping
    {
        public required BoltInDepth Bolt { get; init; }
        public required PointLight2D Light { get; init; }
        public bool Seen { get; set; }
    }

    private readonly Dictionary<ulong, Zapping> _beams = [];

    /// <summary>What an enemy spits, in the scene (<see cref="SpitInDepth"/>).</summary>
    private sealed class Spitting
    {
        public required SpitInDepth Spit { get; init; }
        public bool Seen { get; set; }
    }

    private readonly Dictionary<ulong, Spitting> _spits = [];

    /// <summary>For each picture, how far across its drawn pixels reach from its middle, worked out once.</summary>
    private static readonly Dictionary<Texture2D, float> HalfWidths = [];

    /// <summary>Her grapple beam's bolt, the burst at her cannon it leaves from, and its lights, made the first time it is shown.</summary>
    private BoltInDepth? _grappleBolt;
    private FlareInDepth? _grappleBurst;
    private readonly List<PointLight2D> _grappleLights = [];
    private static readonly Dictionary<Texture2D, Color> Coloured = [];
    private FlareInDepth? _flare;

    public ShotsInDepth()
    {
        _shotsLayer = new Layer(this, "Shots");
        // A blast is drawn over everything of the room, the tiles drawn in front of what stands in it as well (a door's
        // shell, the near side of a pipe): it bursts where the shot meets them.
        _blastsLayer = new Layer(this, "Blasts");
        _blastsLayer.Shown.ZIndex = RoomDepth.InFrontOfRoom;
        // What an enemy spits lies behind all the room's things, as launched things that they are drawn over: a
        // fireball comes out of its spitter's mouth, not over its face.
        _spitsLayer = new Layer(this, "Spits");
        _spitsLayer.Shown.ZIndex = RoomDepth.BehindAllThings;
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _shotsLayer.Camera.Current = true;
        _blastsLayer.Camera.Current = true;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (Of is not { } samus || samus.GetParent() is not Room room)
        {
            _shotsLayer.Shown.Visible = false;
            _blastsLayer.Shown.Visible = false;
            _spitsLayer.Shown.Visible = false;
            return;
        }

        // Each scene covers the display, a unit to a pixel of the game, drawn at the window's size.
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Vector2I window = GetWindow().Size;
        _shotsLayer.Cover(room, shown, window);
        _blastsLayer.Cover(room, shown, window);
        _spitsLayer.Cover(room, shown, window);

        Vector3 InScene(Vector2 global)
        {
            Vector2 inRoom = room.ToLocal(global);
            return new Vector3(inRoom.X - shown.Left, -(inRoom.Y - shown.Top), 0);
        }

        foreach (Solid solid in _shots.Values)
            solid.Seen = false;
        foreach (Zapping zapping in _beams.Values)
            zapping.Seen = false;
        foreach (Spitting spitting in _spits.Values)
            spitting.Seen = false;
        foreach (Projectile shot in room.GetChildren().OfType<Projectile>())
        {
            if (shot.GetChildren().OfType<ActorVisual>().FirstOrDefault() is not { } visual)
                continue;
            // Her beam shots, by their pictures: a shinespark's echoes hit as a beam does, and repeat her body's picture.
            if (ReferenceEquals(shot.Launcher, samus) && shot.Hit.Kinds.Contains(Beam) && visual.Picture.StartsWith("samus/shots/", StringComparison.Ordinal))
                Show(shot, visual);
            else if (IsPirateBeam(visual.Picture))
                Zap(shot, visual);
            else if (!BlastInDepth.IsBlast(visual.Picture) && SpitInDepth.Of(visual.Picture) is { } spat)
                Spit(shot, visual, spat);
        }

        foreach (ulong gone in _spits.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _spits[gone].Spit.Free();
            _spits.Remove(gone);
        }

        foreach (ulong gone in _beams.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _beams[gone].Bolt.Free();
            _beams[gone].Light.QueueFree();
            _beams.Remove(gone);
        }

        ShowGrapple();

        // The blasts her weapons leave (each beam's burst, the missiles', the bomb's, a shot's on what it cannot hurt) are
        // each a designed effect of their own, lighting the room as they burn.
        foreach (Burning burning in _blasts.Values)
            burning.Seen = false;
        foreach (Node2D thing in room.GetChildren().OfType<Node2D>())
        {
            // An enemy's death plays on its remains, which then leave its drop; an effect, a shot's burst, plays on its own.
            if (thing is not (Effect or Projectile or Remains) || thing.GetChildren().OfType<ActorVisual>().FirstOrDefault() is not { } visual
                || !BlastInDepth.IsBlast(visual.Picture) || visual.ShownPicture is not { } picture)
                continue;
            visual.Modulate = new Color(1, 1, 1, 0);
            ulong id = thing.GetInstanceId();
            if (!_blasts.TryGetValue(id, out Burning? burning))
            {
                if (BlastInDepth.Begin(_blastsLayer.Scene, visual.Picture, MostColoured(picture)) is not { } begun)
                    continue;


                _blasts[id] = burning = new Burning { Blast = begun, Light = MakeLight() };
            }

            burning.Seen = true;
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            burning.Blast.Show(InScene(middle), (float)delta);
            burning.Light.Enabled = burning.Blast.Brightness > 0.02f;
            burning.Light.GlobalPosition = middle;
            burning.Light.Color = burning.Blast.Colour;
            burning.Light.Energy = 3.6f * burning.Blast.Brightness;
            burning.Light.TextureScale = 0.35f + burning.Blast.Reach / 28f;
        }

        foreach (ulong gone in _blasts.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _blasts[gone].Blast.Free();
            _blasts[gone].Light.QueueFree();
            _blasts.Remove(gone);
        }

        foreach (ulong gone in _shots.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _shots[gone].Body.QueueFree();
            foreach (MeshInstance3D flame in _shots[gone].Flames)
                flame.QueueFree();
            _shots[gone].Light.QueueFree();
            _shots.Remove(gone);
        }

        (_flare ??= new FlareInDepth(_shotsLayer.Scene, this)).Show(samus, InScene);

        // A pirate's eye beam: a bolt across its picture's length, or the knot of its flare alone, and its light.
        void Zap(Node2D thing, ActorVisual visual)
        {
            visual.Modulate = new Color(1, 1, 1, 0);
            ulong id = thing.GetInstanceId();
            if (!_beams.TryGetValue(id, out Zapping? zapping))
                _beams[id] = zapping = new Zapping { Bolt = new BoltInDepth(_shotsLayer.Scene, BoltInDepth.Zigzag), Light = MakeLight() };
            zapping.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                zapping.Bolt.Hide();
                zapping.Light.Enabled = false;
                return;
            }

            string name = System.IO.Path.GetFileNameWithoutExtension(visual.Picture);
            float half = HalfWidthOf(picture);
            Color colour = MostColoured(picture);
            float strength = name.EndsWith("_dim", StringComparison.Ordinal) ? 0.55f : 1f;
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            Vector3 at = InScene(middle);
            if (name.Contains("_flare_", StringComparison.Ordinal))
                zapping.Bolt.Show(at, at, 0, colour, strength, half * 2.6f, (float)delta);
            else
                zapping.Bolt.Show(at - new Vector3(half, 0, 0), at + new Vector3(half, 0, 0), 5, colour, strength, 0, (float)delta);
            zapping.Light.Enabled = true;
            zapping.Light.GlobalPosition = middle;
            zapping.Light.Color = colour;
            zapping.Light.Energy = 2.2f * strength;
            zapping.Light.TextureScale = 0.3f + half / 40f;
        }

        // What an enemy spits, its picture made clear, built in the scene in flight.
        void Spit(Node2D thing, ActorVisual visual, SpitInDepth.Kind kind)
        {
            visual.Modulate = new Color(1, 1, 1, 0);
            ulong id = thing.GetInstanceId();
            if (!_spits.TryGetValue(id, out Spitting? spitting))
                _spits[id] = spitting = new Spitting { Spit = new SpitInDepth(_spitsLayer.Scene, this, kind) };
            spitting.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                spitting.Spit.Hide();
                return;
            }

            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            spitting.Spit.Show(middle, InScene(middle), visual.Picture, picture, (float)delta);
        }

        // Her grapple beam: a bolt from her cannon to the line's end, its pictures made clear, and lights along it.
        void ShowGrapple()
        {
            if (samus.Grapple is not { } grapple)
                return;
            Texture2D? linkPicture = null;
            foreach (ActorVisual part in grapple.GetChildren().OfType<ActorVisual>())
            {
                part.Modulate = new Color(1, 1, 1, 0);
                linkPicture ??= part.Visible ? part.ShownPicture : null;
            }

            if (grapple.ShownLine is not { } line || linkPicture is null)
            {
                _grappleBolt?.Hide();
                _grappleBurst?.Hide();
                foreach (PointLight2D light in _grappleLights)
                    light.Enabled = false;
                return;
            }

            Vector2 from = room.ToGlobal(new Vector2(line.From.X.Whole, line.From.Y.Whole));
            Vector2 to = room.ToGlobal(new Vector2(line.To.X.Whole, line.To.Y.Whole));
            Color colour = MostColoured(linkPicture);
            (_grappleBolt ??= new BoltInDepth(_blastsLayer.Scene, BoltInDepth.Crackling)).Show(InScene(from), InScene(to), 1.3f, colour, 1f, 8, (float)delta);
            // The burst at her cannon it leaves from: the charge flare's starburst, in the beam's colour.
            (_grappleBurst ??= new FlareInDepth(_blastsLayer.Scene, this)).ShowBurst(from, InScene(from), colour);
            while (_grappleLights.Count < 3)
                _grappleLights.Add(MakeLight());
            for (int i = 0; i < _grappleLights.Count; i++)
            {
                PointLight2D light = _grappleLights[i];
                light.Enabled = true;
                light.GlobalPosition = from.Lerp(to, (i + 1) / 3f);
                light.Color = colour;
                light.Energy = 1.6f;
                light.TextureScale = 0.45f;
            }
        }

        // A shot's or a blast's picture made clear, and its 3D body and its light in its place.
        void Show(Node2D thing, ActorVisual visual)
        {
            visual.Modulate = new Color(1, 1, 1, 0);
            ulong id = thing.GetInstanceId();
            if (!_shots.TryGetValue(id, out Solid? solid))
                _shots[id] = solid = MakeSolid();
            solid.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                solid.Body.Visible = false;
                foreach (MeshInstance3D hidden in solid.Flames)
                    hidden.Visible = false;
                solid.Light.Enabled = false;
                return;
            }

            Made made = SolidOf(picture);
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            solid.Body.Visible = true;
            ShotModel.Dress(solid.Body, made.Form);
            solid.Body.Position = InScene(middle);
            solid.Body.Scale = new Vector3(visual.ShownMirrored ? -1 : 1, 1, 1);

            // Each of its pieces burns as the Fune's fireball does: a flame of its own colours about it, its round head
            // at the piece's front and its tip trailing behind the way it flies (behind the way it faces, at rest), as
            // long as the piece is along the way it flies and more, as wide as it is across and more, licked ragged by
            // moving noise.
            Vector2 flying = thing is Projectile shot ? new Vector2(shot.Velocity.X.ToDisplay(), shot.Velocity.Y.ToDisplay()) : Vector2.Zero;
            if (flying.IsZeroApprox())
                flying = new Vector2(visual.ShownMirrored ? -1 : 1, 0);
            var behind = new Vector3(-flying.X, flying.Y, 0).Normalized();
            while (solid.Flames.Count < made.Form.Pieces.Count)
                solid.Flames.Add(MakeFlame());
            float mirrored = visual.ShownMirrored ? -1 : 1;
            for (int i = 0; i < solid.Flames.Count; i++)
            {
                MeshInstance3D flame = solid.Flames[i];
                flame.Visible = i < made.Form.Pieces.Count;
                if (!flame.Visible)
                    continue;
                (Vector2 pieceMiddle, Vector2 size) = made.Form.Pieces[i];
                float lengthwise = Math.Abs(behind.X) * size.X + Math.Abs(behind.Y) * size.Y;
                float crosswise = Math.Abs(behind.Y) * size.X + Math.Abs(behind.X) * size.Y;
                float length = lengthwise * 1.3f + 10, height = crosswise * 1.9f + 4;
                Vector3 front = InScene(middle) + new Vector3(pieceMiddle.X * mirrored, pieceMiddle.Y, 0) - behind * (lengthwise / 2);
                flame.Scale = new Vector3(length, height, 1);
                flame.Rotation = new Vector3(0, 0, Mathf.Atan2(behind.Y, behind.X));
                flame.Position = front + behind * (length / 2 - length * 0.22f) + new Vector3(0, 0, -1);
                var flameLook = (ShaderMaterial)flame.MaterialOverride;
                flameLook.SetShaderParameter("hot", made.Colour.Lerp(Colors.White, 0.5f));
                flameLook.SetShaderParameter("mid", made.Colour);
                flameLook.SetShaderParameter("deep", new Color(made.Colour.R * 0.35f, made.Colour.G * 0.35f, made.Colour.B * 0.35f));
            }
            solid.Light.Enabled = true;
            solid.Light.GlobalPosition = middle;
            solid.Light.Color = made.Colour;
            // A ball of energy lights the room about it, as far again as it is large and more, and shows in the air.
            solid.Light.TextureScale = 0.45f + made.Reach / 50f;
        }
    }


    /// <summary>Whether a picture is a space pirate's eye beam's (its flare's too): in a pirate's folder of its laser.</summary>
    private static bool IsPirateBeam(string picture) =>
        picture.Contains("_pirate_", StringComparison.Ordinal)
        && (picture.Contains("/laser_left/", StringComparison.Ordinal) || picture.Contains("/laser_right/", StringComparison.Ordinal));

    /// <summary>How far across a picture's drawn pixels reach from its middle, worked out once: an eye beam's half length.</summary>
    private static float HalfWidthOf(Texture2D picture)
    {
        if (HalfWidths.TryGetValue(picture, out float known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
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

    /// <summary>A light in the room for a shot or a blast, showing in the air too.</summary>
    private PointLight2D MakeLight()
    {
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, Energy = 3.2f, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
        };
        AirLight.ShowIn(light);
        AddChild(light);
        return light;
    }

    /// <summary>A picture's most coloured pixel's colour, worked out once: a blast's colour, which its first picture shows.</summary>
    private static Color MostColoured(Texture2D picture)
    {
        if (Coloured.TryGetValue(picture, out Color known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        Color coloured = Colors.White;
        float most = -1;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.A >= 0.5f && colour.S * colour.V > most)
                    (most, coloured) = (colour.S * colour.V, colour);
            }
        }

        return Coloured[picture] = coloured;
    }

    /// <summary>A flame for a piece of a shot (<see cref="EffectNoise.Flame"/>), at a little more than half the fireball's strength: a shot is small and bright.</summary>
    private MeshInstance3D MakeFlame()
    {
        var look = new ShaderMaterial { Shader = EffectNoise.Flame };
        look.SetShaderParameter("seed", (float)GD.RandRange(0.0, 100.0));
        look.SetShaderParameter("strength", 0.6f);
        var flame = new MeshInstance3D { Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = look };
        _shotsLayer.Scene.AddChild(flame);
        return flame;
    }

    private Solid MakeSolid()
    {
        var body = new MeshInstance3D();
        _shotsLayer.Scene.AddChild(body);
        return new Solid { Body = body, Light = MakeLight() };
    }

    /// <summary>
    /// A picture's 3D body, worked out once (<see cref="ShotModel"/>); its most coloured pixel's colour for its light;
    /// and how far its pixels reach from its middle.
    /// </summary>
    private static Made SolidOf(Texture2D picture)
    {
        if (Solids.TryGetValue(picture, out Made? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight();
        byte[] data = image.GetData();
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

        return Solids[picture] = new Made(ShotModel.Build(image), coloured, reach);
    }
}
