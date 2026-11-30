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
/// beam's burst, the missiles' and the bomb's explosions, a shot's spark on what it cannot hurt) are built and lit the
/// same way, frame by frame, wherever they burn. While she charges, the flare at
/// her cannon is built from its own pictures too (<see cref="FlareInDepth"/>). The shots' and the flare's own pictures
/// are made clear, not hidden, so everything of play goes on reading them as before. Presentation alone: nothing of
/// play reads it.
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

    /// <summary>A picture's 3D body, its own colour for its light (its most coloured pixel's), and how far it reaches from its middle.</summary>
    private sealed record Made(ShotModel.Form Form, Color Colour, float Reach);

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
        // The shots give off their own light: the world's dark does not dim them.
        _shown.SelfModulate = room.Session.Light.Shining;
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
            if (ReferenceEquals(shot.Launcher, samus) && shot.Hit.Kinds.Contains(Beam) && shot.GetChildren().OfType<ActorVisual>().FirstOrDefault() is { } visual)
                Show(shot, visual);
        }

        // The blasts her weapons leave (each beam's burst, the missiles', the bomb's, a shot's on what it cannot hurt) are
        // built from their pictures the same way, frame by frame, and light the room as they burn.
        foreach (Node2D thing in room.GetChildren().OfType<Node2D>())
        {
            if (thing is Effect or Projectile && thing.GetChildren().OfType<ActorVisual>().FirstOrDefault() is { } visual && IsBlast(visual.Picture))
                Show(thing, visual);
        }

        foreach (ulong gone in _shots.Where(pair => !pair.Value.Seen).Select(pair => pair.Key).ToList())
        {
            _shots[gone].Body.QueueFree();
            _shots[gone].Light.QueueFree();
            _shots.Remove(gone);
        }

        (_flare ??= new FlareInDepth(_scene, this)).Show(samus, InScene);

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
                solid.Light.Enabled = false;
                return;
            }

            Made made = SolidOf(picture, IsBlast(visual.Picture));
            Vector2 middle = visual.ToGlobal(visual.ShownMiddle);
            solid.Body.Visible = true;
            ShotModel.Dress(solid.Body, made.Form);
            solid.Body.Position = InScene(middle);
            solid.Body.Scale = new Vector3(visual.ShownMirrored ? -1 : 1, 1, 1);
            solid.Light.Enabled = true;
            solid.Light.GlobalPosition = middle;
            solid.Light.Color = made.Colour;
            // A ball of energy lights the room about it, as far again as it is large and more, and shows in the air.
            solid.Light.TextureScale = 0.45f + made.Reach / 50f;
        }
    }

    /// <summary>
    /// Whether a picture is one of the blasts Samus's weapons leave: a beam's burst, a missile's, a super missile's or a
    /// bomb's explosion (her shots' pictures named for an explosion), or the spark of a shot on what it cannot hurt.
    /// </summary>
    private static bool IsBlast(string picture) =>
        (picture.StartsWith("samus/shots/", StringComparison.Ordinal) && picture.Contains("_explosion_", StringComparison.Ordinal))
        || picture.StartsWith("effects/dud_shot/", StringComparison.Ordinal);

    private Solid MakeSolid()
    {
        var body = new MeshInstance3D();
        _scene.AddChild(body);
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, Height = 40, Energy = 3.2f, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
        };
        AirLight.ShowIn(light);
        AddChild(light);
        return new Solid { Body = body, Light = light };
    }

    /// <summary>
    /// A picture's 3D body, worked out once (<see cref="ShotModel"/>); its most coloured pixel's colour for its light;
    /// and how far its pixels reach from its middle.
    /// </summary>
    private static Made SolidOf(Texture2D picture, bool blast)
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

        return Solids[picture] = new Made(ShotModel.Build(image, blast), coloured, reach);
    }
}
