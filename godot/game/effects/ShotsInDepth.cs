using Engine.Actors;
using Engine.Actors.Components;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn in three dimensions (the experiment of #3999). A scene of its own, drawn at
/// the window's size and added onto the room at the depth of what is launched, holds each of her beam shots as a glowing
/// body built from its picture: each band of the picture's colours, from its darkest rim in to its brightest middle,
/// is a smooth, rounded, glowing shell with that band's own outline, deeper where the band is wider, the shells nested
/// as the bands are and each brighter one standing a step further out, so that from the front each part of the shot
/// shows its own band's colour as the picture does. So a shot keeps its picture's size, outline and colours and is a
/// rounded, glowing thing in terraces, lit from above and to the left. It stands where the
/// shot's picture stands and turns as the picture is mirrored, and casts its most coloured band's colour into the room
/// as a light. While she charges, the flare at her cannon is built from its own pictures too
/// (<see cref="FlareInDepth"/>). The shots' and the flare's own pictures are made clear, not hidden, so everything of
/// play goes on reading them as before. Presentation alone: nothing of play reads it.
/// </summary>
public partial class ShotsInDepth : Node2D
{
    /// <summary>One shot in the scene: its picture made solid, and its light in the room.</summary>
    private sealed class Solid
    {
        public required MeshInstance3D Body { get; init; }
        public required PointLight2D Light { get; init; }
        public bool Seen { get; set; }
    }

    /// <summary>A picture's glowing body, its own colour for its light (its most coloured band's), and how far it reaches from its middle.</summary>
    private sealed record Made(ArrayMesh Mesh, Color Colour, float Reach);

    /// <summary>How finely a picture's outlines are followed: so many samples across each of its pixels.</summary>
    private const int Fine = 4;

    /// <summary>How deep a shell is at a distance in from its outline: this, times the square root of that distance in pixels.</summary>
    private const float Roundness = 1.2f;

    /// <summary>How much further forward, and back, each brighter band's shell stands than the band about it, in pixels.</summary>
    private const float BandStep = 0.8f;

    private static readonly HitKind Beam = new("beam");
    private static readonly Dictionary<Texture2D, Made> Solids = [];

    /// <summary>The Samus whose shots and charge these are.</summary>
    internal Samus? Of { get; set; }

    private readonly SubViewport _scene = new()
    {
        Name = "Scene", OwnWorld3D = true, TransparentBg = false, Msaa3D = Viewport.Msaa.Msaa4X, Size = new Vector2I(2, 2),
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };

    private readonly Camera3D _camera = new()
    {
        Name = "Camera", Projection = Camera3D.ProjectionType.Orthogonal, Near = 1, Far = 400,
        Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black,
            AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.75f,
        },
    };

    private readonly Sprite2D _shown = new() { Name = "Shown", Centered = false, ZAsRelative = false, ZIndex = RoomDepth.Launched };
    private readonly Dictionary<ulong, Solid> _shots = [];
    private FlareInDepth? _flare;

    public ShotsInDepth()
    {
        _scene.AddChild(_camera);

        // A light from above and to the left, so each shot shows its roundness.
        _scene.AddChild(new DirectionalLight3D { Name = "Key", Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 0.6f });
        AddChild(_scene);
        _shown.Texture = _scene.GetTexture();
        _shown.Material = new CanvasItemMaterial
        {
            BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
        AddChild(_shown);
    }

    /// <inheritdoc/>
    public override void _Ready() => _camera.Current = true;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (Of is not { } samus || samus.GetParent() is not Room room)
        {
            _shown.Visible = false;
            return;
        }

        // The scene covers the display, a unit to a pixel of the game, drawn at the window's size.
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Vector2I window = GetWindow().Size;
        if (_scene.Size != window)
            _scene.Size = window;
        _shown.Visible = true;
        _shown.GlobalPosition = room.ToGlobal(new Vector2(shown.Left, shown.Top));
        _shown.Scale = new Vector2((float)shown.Width / window.X, (float)shown.Height / window.Y);
        _camera.Size = shown.Height;
        _camera.Position = new Vector3(shown.Width / 2f, -shown.Height / 2f, 100);

        Vector3 InScene(Vector2 global)
        {
            Vector2 inRoom = room.ToLocal(global);
            return new Vector3(inRoom.X - shown.Left, -(inRoom.Y - shown.Top), 0);
        }

        foreach (Solid solid in _shots.Values)
            solid.Seen = false;
        foreach (Projectile shot in room.GetChildren().OfType<Projectile>())
        {
            if (!ReferenceEquals(shot.Launcher, samus) || !shot.Hit.Kinds.Contains(Beam) || shot.GetChildren().OfType<ActorVisual>().FirstOrDefault() is not { } visual)
                continue;
            visual.Modulate = new Color(1, 1, 1, 0);
            ulong id = shot.GetInstanceId();
            if (!_shots.TryGetValue(id, out Solid? solid))
                _shots[id] = solid = MakeSolid();
            solid.Seen = true;
            if (visual.ShownPicture is not { } picture)
            {
                solid.Body.Visible = false;
                solid.Light.Enabled = false;
                continue;
            }

            Made made = SolidOf(picture);
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            solid.Body.Visible = true;
            solid.Body.Mesh = made.Mesh;
            solid.Body.Position = InScene(middle);
            solid.Body.Scale = new Vector3(visual.ShownMirrored ? -1 : 1, 1, 1);
            solid.Light.Enabled = true;
            solid.Light.GlobalPosition = middle;
            solid.Light.Color = made.Colour;
            solid.Light.TextureScale = 0.2f + made.Reach / 100f;
        }

        foreach (ulong gone in _shots.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _shots[gone].Body.QueueFree();
            _shots[gone].Light.QueueFree();
            _shots.Remove(gone);
        }

        (_flare ??= new FlareInDepth(_scene, this)).Show(samus, InScene);
    }

    private Solid MakeSolid()
    {
        var body = new MeshInstance3D();
        _scene.AddChild(body);
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, Energy = 2.4f, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        };
        AddChild(light);
        return new Solid { Body = body, Light = light };
    }

    /// <summary>
    /// A picture's glowing body, worked out once. Its opaque pixels' colours, darkest to brightest to the eye, are its bands; each
    /// band and every band brighter than it make one shell (<see cref="Shell"/>), from the picture's middle with up as
    /// up, each band's a step further out than the band about it. The brightest is lit by nothing but itself; the others
    /// are shaded and glow with their own colour.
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
        var colours = new Color?[width * height];
        float reach = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (data[i + 3] < 128)
                    continue;
                colours[y * width + x] = Color.Color8(data[i], data[i + 1], data[i + 2]);
                reach = Math.Max(reach, new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f).Length());
            }
        }

        // Bands go by how bright each colour looks, darkest first: orange, yellow and white are all at full value, and
        // only their brightness to the eye tells them apart.
        List<Color> bands = [.. colours.OfType<Color>().Distinct().OrderBy(Brightness)];
        if (bands.Count == 0)
            throw new InvalidOperationException("A shot's picture shows nothing to build from.");
        var mesh = new ArrayMesh();
        for (int band = 0; band < bands.Count; band++)
        {
            float least = Brightness(bands[band]);
            bool[] inside = [.. colours.Select(c => c is { } colour && Brightness(colour) >= least)];
            if (!Shell(mesh, inside, width, height, band * BandStep))
                continue;
            bool middle = band == bands.Count - 1;
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, middle
                ? new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = bands[band] }
                : new StandardMaterial3D
                {
                    AlbedoColor = bands[band], EmissionEnabled = true, Emission = bands[band], EmissionEnergyMultiplier = 0.85f,
                    Roughness = 0.3f, RimEnabled = true, Rim = 0.5f, RimTint = 0.5f,
                });
        }

        Color coloured = bands.MaxBy(c => c.S * c.V);
        return Solids[picture] = new Made(mesh, coloured, reach);
    }

    /// <summary>How bright a colour looks to the eye.</summary>
    private static float Brightness(Color colour) => 0.299f * colour.R + 0.587f * colour.G + 0.114f * colour.B;

    /// <summary>
    /// Adds to <paramref name="mesh"/> one smooth, rounded shell over the pixels <paramref name="inside"/>: their outline
    /// followed <see cref="Fine"/> samples to a pixel and rounded at its corners, each sample as deep, before and behind
    /// the picture's plane, as <see cref="Roundness"/> times the square root of how far in from the outline it lies and
    /// <paramref name="lift"/> more, the outline of the outermost closing its front onto its back. Whether there was
    /// anything to add.
    /// </summary>
    private static bool Shell(ArrayMesh mesh, bool[] inside, int width, int height, float lift)
    {
        int across = width * Fine, down = height * Fine;

        // A sample is inside where the pixels about it, weighed by nearness, are mostly inside: the outline rounded.
        float Covered(float px, float py)
        {
            float fx = px - 0.5f, fy = py - 0.5f;
            int x0 = (int)Math.Floor(fx), y0 = (int)Math.Floor(fy);
            float tx = fx - x0, ty = fy - y0;
            float At(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && inside[y * width + x] ? 1 : 0;
            return Mathf.Lerp(Mathf.Lerp(At(x0, y0), At(x0 + 1, y0), tx), Mathf.Lerp(At(x0, y0 + 1), At(x0 + 1, y0 + 1), tx), ty);
        }

        var within = new bool[across * down];
        for (int sy = 0; sy < down; sy++)
        {
            for (int sx = 0; sx < across; sx++)
                within[sy * across + sx] = Covered((sx + 0.5f) / Fine, (sy + 0.5f) / Fine) >= 0.5f;
        }

        if (!within.Any(sample => sample))
            return false;

        // How far each sample lies in from the outline, in samples, by two passes over the grid.
        var apart = new float[within.Length];
        for (int i = 0; i < apart.Length; i++)
            apart[i] = within[i] ? float.MaxValue : 0;
        float Near(int x, int y) => x < 0 || y < 0 || x >= across || y >= down ? 0 : apart[y * across + x];
        for (int sy = 0; sy < down; sy++)
        {
            for (int sx = 0; sx < across; sx++)
            {
                int i = sy * across + sx;
                if (within[i])
                    apart[i] = Math.Min(apart[i], Math.Min(Math.Min(Near(sx - 1, sy) + 1, Near(sx, sy - 1) + 1), Math.Min(Near(sx - 1, sy - 1) + 1.414f, Near(sx + 1, sy - 1) + 1.414f)));
            }
        }

        for (int sy = down - 1; sy >= 0; sy--)
        {
            for (int sx = across - 1; sx >= 0; sx--)
            {
                int i = sy * across + sx;
                if (within[i])
                    apart[i] = Math.Min(apart[i], Math.Min(Math.Min(Near(sx + 1, sy) + 1, Near(sx, sy + 1) + 1), Math.Min(Near(sx + 1, sy + 1) + 1.414f, Near(sx - 1, sy + 1) + 1.414f)));
            }
        }

        // The front and the back, a vertex for each sample inside; the outline's samples are shared by both.
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        var front = new int[within.Length];
        var back = new int[within.Length];
        int count = 0;
        for (int sy = 0; sy < down; sy++)
        {
            for (int sx = 0; sx < across; sx++)
            {
                int i = sy * across + sx;
                if (!within[i])
                    continue;
                bool rim = apart[i] <= 1 && lift == 0;
                float depth = rim ? 0 : lift + Roundness * Mathf.Sqrt(Math.Max(0, apart[i] - 1) / Fine);
                float x = (sx + 0.5f) / Fine - width / 2f, y = height / 2f - (sy + 0.5f) / Fine;
                tool.AddVertex(new Vector3(x, y, depth));
                front[i] = count++;
                if (rim)
                {
                    back[i] = front[i];
                }
                else
                {
                    tool.AddVertex(new Vector3(x, y, -depth));
                    back[i] = count++;
                }
            }
        }

        for (int sy = 0; sy < down - 1; sy++)
        {
            for (int sx = 0; sx < across - 1; sx++)
            {
                int a = sy * across + sx, b = a + 1, c = a + across, d = c + 1;
                if (!(within[a] && within[b] && within[c] && within[d]))
                    continue;
                // Wound clockwise as each side is seen, which Godot takes as its front.
                foreach (int at in new[] { front[a], front[b], front[c], front[b], front[d], front[c] })
                    tool.AddIndex(at);
                foreach (int at in new[] { back[a], back[c], back[b], back[b], back[c], back[d] })
                    tool.AddIndex(at);
            }
        }

        tool.GenerateNormals();
        tool.Commit(mesh);
        return true;
    }
}
