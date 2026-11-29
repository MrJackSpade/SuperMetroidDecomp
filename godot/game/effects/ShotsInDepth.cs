using Engine.Actors;
using Engine.Actors.Components;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn as effects in three dimensions (the experiment of #3999). A scene of its
/// own, drawn at the window's size and added onto the room at the depth of what is launched, holds for each of her
/// beam shots a glowing core shaped to the shot's own picture (its colours, its middle, the line and length of its
/// longest reach, so a spazer's bar and a diagonal bolt keep their shapes), a soft halo about it and a short trail of
/// sparks, and casts the shot's colour as a light into the room; and while she charges, a sphere that swells as the
/// flare's glow does, with sparks spiralling in while the flare shows its rings. The shots' and the flare's own
/// pictures are made clear, not hidden, so everything of play goes on reading them as before. Presentation alone:
/// nothing of play reads it.
/// </summary>
public partial class ShotsInDepth : Node2D
{
    /// <summary>A picture's shape as a glowing core: its middle, the angle of its long line, its length and thickness, its colours.</summary>
    private readonly record struct Shape(Vector2 Middle, float Angle, float Length, float Thickness, Color Core, Color Glow);

    /// <summary>One effect in the scene, for one shot or the charge.</summary>
    private sealed class Glowing
    {
        public required Node3D Root { get; init; }
        public required MeshInstance3D Core { get; init; }
        public required MeshInstance3D Hot { get; init; }
        public required MeshInstance3D Halo { get; init; }
        public required CpuParticles3D Sparks { get; init; }
        public required PointLight2D Light { get; init; }
        public bool Seen { get; set; }
    }

    private static readonly HitKind Beam = new("beam");
    private static readonly Dictionary<Texture2D, Shape> Shapes = [];

    /// <summary>The Samus whose shots and charge these are.</summary>
    internal Samus? Of { get; set; }

    private readonly SubViewport _scene = new()
    {
        Name = "Scene", OwnWorld3D = true, TransparentBg = false, Msaa3D = Viewport.Msaa.Msaa4X, Size = new Vector2I(2, 2),
        RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
    };

    private readonly Camera3D _camera = new() { Name = "Camera", Projection = Camera3D.ProjectionType.Orthogonal, Near = 1, Far = 400 };
    private readonly Sprite2D _shown = new() { Name = "Shown", Centered = false, ZAsRelative = false, ZIndex = RoomDepth.Launched };
    private readonly Dictionary<ulong, Glowing> _shots = [];
    private Glowing? _charge;

    public ShotsInDepth()
    {
        _scene.AddChild(_camera);

        // A light from above and to the left, so each core shows its roundness and a highlight.
        _scene.AddChild(new DirectionalLight3D { Name = "Key", Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 1.4f });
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

        foreach (Glowing glowing in _shots.Values)
            glowing.Seen = false;
        foreach (Projectile shot in room.GetChildren().OfType<Projectile>())
        {
            if (!ReferenceEquals(shot.Launcher, samus) || !shot.Hit.Kinds.Contains(Beam) || shot.GetChildren().OfType<ActorVisual>().FirstOrDefault() is not { } visual)
                continue;
            visual.Modulate = new Color(1, 1, 1, 0);
            if (visual.ShownPicture is not { } picture)
                continue;
            ulong id = shot.GetInstanceId();
            if (!_shots.TryGetValue(id, out Glowing? glowing))
                _shots[id] = glowing = Make(trail: true);
            glowing.Seen = true;
            Shape shape = ShapeOf(picture);
            Vector2 middle = visual.ShownMirrored ? new Vector2(-shape.Middle.X, shape.Middle.Y) : shape.Middle;
            float angle = visual.ShownMirrored ? Mathf.Pi - shape.Angle : shape.Angle;
            Place(glowing, shape, InScene(visual.ToGlobal(visual.ShownMiddle + middle)), angle, visual.ToGlobal(visual.ShownMiddle + middle), 1f);
        }

        foreach (ulong gone in _shots.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            Glowing glowing = _shots[gone];
            glowing.Root.QueueFree();
            glowing.Light.QueueFree();
            _shots.Remove(gone);
        }

        ShowCharge(samus, InScene);
    }

    /// <summary>The charge: a sphere at the flare's glow, as large as its picture is, with sparks while its rings show.</summary>
    private void ShowCharge(Samus samus, Func<Vector2, Vector3> inScene)
    {
        _charge ??= Make(trail: false);
        if (samus.Flare is not { } flare)
        {
            Hide(_charge);
            return;
        }

        flare.Modulate = new Color(1, 1, 1, 0);
        ActorVisual? glow = flare.GetNodeOrNull<ActorVisual>("Glow");
        bool sparking = flare.GetNodeOrNull<ActorVisual>("SlowSparks") is { Visible: true } || flare.GetNodeOrNull<ActorVisual>("FastSparks") is { Visible: true };
        if (glow is not { Visible: true, ShownPicture: { } picture })
        {
            Hide(_charge);
            return;
        }

        Shape shape = ShapeOf(picture);
        float size = Math.Max(shape.Length, shape.Thickness) * 1.15f;
        var round = shape with { Length = size, Thickness = size };
        Vector2 at = glow.ToGlobal(glow.ShownMiddle);
        Place(_charge, round, inScene(at), 0, at, 1.4f);
        _charge.Sparks.Emitting = sparking;
    }

    /// <summary>Puts an effect where its shape lies, the way its long line runs, and its light there in the room.</summary>
    private static void Place(Glowing glowing, Shape shape, Vector3 at, float angle, Vector2 lightAt, float strength)
    {
        glowing.Root.Visible = true;
        glowing.Root.Position = at;
        glowing.Root.Rotation = new Vector3(0, 0, -angle);
        float thickness = Math.Max(2f, shape.Thickness);
        float length = Math.Max(thickness, shape.Length);
        glowing.Core.Mesh = new CapsuleMesh { Radius = thickness * 0.32f, Height = length * 0.85f, RadialSegments = 24, Rings = 8 };
        glowing.Core.Rotation = new Vector3(0, 0, Mathf.Pi / 2);
        var core = (StandardMaterial3D)glowing.Core.MaterialOverride;
        core.AlbedoColor = shape.Glow;
        core.Emission = shape.Glow;
        glowing.Hot.Mesh = new CapsuleMesh { Radius = thickness * 0.16f, Height = length * 0.55f, RadialSegments = 16, Rings = 4 };
        glowing.Hot.Rotation = new Vector3(0, 0, Mathf.Pi / 2);
        glowing.Hot.Position = new Vector3(0, 0, thickness * 0.2f);
        ((StandardMaterial3D)glowing.Hot.MaterialOverride).AlbedoColor = shape.Core;
        glowing.Halo.Scale = new Vector3(length * 1.9f, thickness * 3.2f, 1);
        ((StandardMaterial3D)glowing.Halo.MaterialOverride).AlbedoColor = shape.Glow with { A = 0.85f };
        ((StandardMaterial3D)glowing.Sparks.MaterialOverride).AlbedoColor = shape.Glow;
        glowing.Light.Enabled = true;
        glowing.Light.GlobalPosition = lightAt;
        glowing.Light.Color = shape.Glow;
        glowing.Light.Energy = 1.6f * strength;
        glowing.Light.TextureScale = (0.12f + length / 400f) * strength;
    }

    private static void Hide(Glowing glowing)
    {
        glowing.Root.Visible = false;
        glowing.Light.Enabled = false;
        glowing.Sparks.Emitting = false;
    }

    /// <summary>A new effect in the scene, with a trail of sparks left behind it, or sparks closing in on it.</summary>
    private Glowing Make(bool trail)
    {
        var root = new Node3D();
        var core = new MeshInstance3D
        {
            MaterialOverride = new StandardMaterial3D
            {
                EmissionEnabled = true, EmissionEnergyMultiplier = 0.9f, Roughness = 0.2f, MetallicSpecular = 0.9f,
                RimEnabled = true, Rim = 1f, RimTint = 0.2f,
            },
        };
        var hot = new MeshInstance3D
        {
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add, NoDepthTest = true,
            },
        };
        var halo = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = Vector2.One },
            Position = new Vector3(0, 0, -1),
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                AlbedoTexture = LightPictures.Round,
            },
        };
        var spark = new QuadMesh { Size = new Vector2(2.5f, 2.5f) };
        var sparks = new CpuParticles3D
        {
            Mesh = spark,
            Amount = trail ? 24 : 40,
            Lifetime = trail ? 0.22 : 0.35,
            LocalCoords = !trail,
            Gravity = Vector3.Zero,
            EmissionShape = trail ? CpuParticles3D.EmissionShapeEnum.Sphere : CpuParticles3D.EmissionShapeEnum.Ring,
            EmissionSphereRadius = 2,
            EmissionRingAxis = Vector3.Back,
            EmissionRingRadius = 16,
            EmissionRingInnerRadius = 12,
            EmissionRingHeight = 0.1f,
            Spread = 180,
            InitialVelocityMin = trail ? 6 : 0,
            InitialVelocityMax = trail ? 20 : 4,
            RadialAccelMin = trail ? 0 : -260,
            RadialAccelMax = trail ? 0 : -200,
            OrbitVelocityMin = trail ? 0 : 1.2f,
            OrbitVelocityMax = trail ? 0 : 1.6f,
            ScaleAmountMin = 0.6f,
            ScaleAmountMax = 1.2f,
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                AlbedoTexture = LightPictures.Round,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
            },
            Emitting = true,
        };
        root.AddChild(halo);
        root.AddChild(core);
        root.AddChild(hot);
        root.AddChild(sparks);
        _scene.AddChild(root);
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        };
        AddChild(light);
        return new Glowing { Root = root, Core = core, Hot = hot, Halo = halo, Sparks = sparks, Light = light };
    }

    /// <summary>
    /// A picture's shape, worked out once: the middle of its opaque pixels from the picture's middle, the line through
    /// them they spread furthest along and how far along and across it, its brightest colour as the core's, lightened,
    /// and its most coloured as the glow's.
    /// </summary>
    private static Shape ShapeOf(Texture2D picture)
    {
        if (Shapes.TryGetValue(picture, out Shape known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight();
        byte[] pixels = image.GetData();
        var points = new List<(Vector2 At, Color Colour)>();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (pixels[i + 3] >= 128)
                    points.Add((new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f), Color.Color8(pixels[i], pixels[i + 1], pixels[i + 2])));
            }
        }

        if (points.Count == 0)
            return Shapes[picture] = new Shape(Vector2.Zero, 0, 2, 2, Colors.White, Colors.White);
        Vector2 middle = points.Aggregate(Vector2.Zero, (sum, point) => sum + point.At) / points.Count;
        float xx = 0, yy = 0, xy = 0;
        foreach ((Vector2 at, Color _) in points)
        {
            Vector2 d = at - middle;
            (xx, yy, xy) = (xx + d.X * d.X, yy + d.Y * d.Y, xy + d.X * d.Y);
        }

        float angle = 0.5f * Mathf.Atan2(2 * xy, xx - yy);
        var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        var across = new Vector2(-along.Y, along.X);
        float length = points.Max(p => (p.At - middle).Dot(along)) - points.Min(p => (p.At - middle).Dot(along)) + 1;
        float thickness = points.Max(p => (p.At - middle).Dot(across)) - points.Min(p => (p.At - middle).Dot(across)) + 1;
        Color brightest = points.MaxBy(p => p.Colour.V).Colour;
        Color coloured = points.MaxBy(p => p.Colour.S * p.Colour.V).Colour;
        return Shapes[picture] = new Shape(middle, angle, length, thickness, brightest.Lerp(Colors.White, 0.35f), coloured);
    }
}
