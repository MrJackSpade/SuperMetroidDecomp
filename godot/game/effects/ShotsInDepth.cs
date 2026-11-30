using Engine.Actors;
using Engine.Actors.Components;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Samus's beam shots and her charge drawn in three dimensions (the experiment of #3999). A scene of its own, drawn at
/// the window's size and added onto the room at the depth of what is launched, holds each of her beam shots as its own
/// picture made solid: every opaque pixel a small block in that pixel's colour, the brighter pixels deeper, so the shot
/// keeps its size, its shape and its colours and bulges toward its bright middle, lit from above and to the left. It
/// stands where the shot's picture stands and turns as the picture is mirrored. Each shot casts its colour into the
/// room as a light. While she charges, the flare at her cannon is built from its own pictures too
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

    /// <summary>A picture made solid, its own colour for its light (its most coloured pixel's), and how far it reaches from its middle.</summary>
    private sealed record Made(ArrayMesh Mesh, Color Colour, float Reach);

    /// <summary>How deep a pixel's block is: so deep at its darkest, and so much deeper at its brightest, in pixels.</summary>
    private const float ShallowestBlock = 1f, DeeperWhenBright = 3f;

    private static readonly HitKind Beam = new("beam");
    private static readonly Dictionary<Texture2D, Made> Solids = [];

    private static readonly StandardMaterial3D Look = new()
    {
        VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true, Roughness = 0.35f, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
    };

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
        var body = new MeshInstance3D { MaterialOverride = Look };
        _scene.AddChild(body);
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, Energy = 2.4f, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        };
        AddChild(light);
        return new Solid { Body = body, Light = light };
    }

    /// <summary>
    /// A picture made solid, worked out once: a block for every opaque pixel, placed from the picture's middle with up
    /// as up, in that pixel's colour, as deep as it is bright and set about the picture's plane; its most coloured
    /// pixel's colour; and how far its pixels reach from its middle.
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
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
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
                float left = x - width / 2f, top = height / 2f - y;
                reach = Math.Max(reach, new Vector2(left + 0.5f, top - 0.5f).Length());
                float half = (ShallowestBlock + DeeperWhenBright * colour.V) / 2;
                Block(tool, colour, new Vector3(left, top - 1, -half), new Vector3(left + 1, top, half));
            }
        }

        tool.GenerateNormals();
        return Solids[picture] = new Made(tool.Commit(), coloured, reach);
    }

    /// <summary>One block, from its low corner to its high one, all six faces in one colour.</summary>
    private static void Block(SurfaceTool tool, Color colour, Vector3 low, Vector3 high)
    {
        Vector3[] corner =
        [
            new(low.X, low.Y, low.Z), new(high.X, low.Y, low.Z), new(high.X, high.Y, low.Z), new(low.X, high.Y, low.Z),
            new(low.X, low.Y, high.Z), new(high.X, low.Y, high.Z), new(high.X, high.Y, high.Z), new(low.X, high.Y, high.Z),
        ];
        int[][] faces = [[4, 5, 6, 7], [1, 0, 3, 2], [0, 4, 7, 3], [5, 1, 2, 6], [7, 6, 2, 3], [0, 1, 5, 4]];
        foreach (int[] face in faces)
        {
            foreach (int at in new[] { face[0], face[1], face[2], face[0], face[2], face[3] })
            {
                tool.SetColor(colour);
                tool.AddVertex(corner[at]);
            }
        }
    }
}
