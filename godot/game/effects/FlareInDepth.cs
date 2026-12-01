using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The charge flare at the end of Samus's arm cannon, built in three dimensions from the flare's own pictures (the
/// experiment of #3999). Its glow goes through the flare's stages as the pictures do, each its picture made solid: the
/// ember, a small sphere in the beam's colour; the glow, a little larger and lighter with a small cross of points; the
/// white ball, a white sphere in a shell of the beam's colour; the starburst, a white core in a shell with eight
/// points, as far as the picture's arms reach or as short as its shorter ones, coming out a new random way each update
/// and flickering: a ball of energy spiking out all ways, not a still cross. Each spark of
/// the rings closing in is a small glowing sphere where its pixel is in the rings' picture, in its colour. Sizes and
/// colours come from the pictures; which stage shows is the flare's own picture's name. Its starburst is shown in a
/// colour asked for too (<see cref="ShowBurst"/>): the burst at her cannon as her grapple beam leaves it, in the beam's
/// colour. Its spheres, points and shell are not smooth about their outsides: pushed in and out by the moving noise as
/// a blast's orb is, as strongly for their size (the owner's, 2026-11-30). Presentation alone: nothing of play reads it.
/// </summary>
public sealed class FlareInDepth
{
    /// <summary>A picture's colours: its most coloured, its brightest that is not white, and each opaque pixel with its place from the picture's middle.</summary>
    private sealed record Colours(Color Beam, Color Light, (Vector2 At, Color Colour)[] Pixels);

    private static readonly Dictionary<Texture2D, Colours> Known = [];

    /// <summary>
    /// How a piece's surface is pushed in and out, as a blast's orb's is (<see cref="BlastInDepth"/>): the moving noise
    /// sampled over the piece at its own size (<c>size</c>, a sphere's radius or a point's width), pushing it as far as
    /// 0.38 of that size.
    /// </summary>
    private const string RoughCode = """
        uniform float size = 1.0;
        uniform float seed;
        """ + EffectNoise.Code + """
        void vertex() {
            VERTEX += NORMAL * churn(VERTEX / size * 2.4, seed) * 0.38 * size;
        }
        """;

    /// <summary>A solid piece, shaded, that glows with its own colour too; rough about its outside.</summary>
    private static readonly Shader SolidLook = new()
    {
        Code = """
            shader_type spatial;
            uniform vec3 colour : source_color;
            uniform vec3 glow : source_color;
            """ + RoughCode + """
            void fragment() {
                ALBEDO = colour;
                EMISSION = glow * 0.9;
                ROUGHNESS = 0.25;
                RIM = 0.8;
                RIM_TINT = 0.3;
            }
            """,
    };

    /// <summary>A see-through shell, added on; rough about its outside.</summary>
    private static readonly Shader ShellLook = new()
    {
        Code = """
            shader_type spatial;
            render_mode unshaded, blend_add, depth_draw_never;
            uniform vec4 colour : source_color;
            """ + RoughCode + """
            void fragment() {
                ALBEDO = colour.rgb;
                ALPHA = colour.a;
            }
            """,
    };

    private readonly Node3D _root = new() { Name = "Flare" };
    private readonly MeshInstance3D _core = Solid();
    private readonly MeshInstance3D _shell = Glowing();
    private readonly MeshInstance3D _halo = Halo();
    private readonly MeshInstance3D[] _points = [.. Enumerable.Range(0, 8).Select(_ => Solid())];
    private readonly List<(MeshInstance3D Spark, MeshInstance3D Halo)> _sparks = [];
    private readonly RandomNumberGenerator _random = new();
    private readonly PointLight2D _light = new()
    {
        Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    /// <summary>The flare's pieces, put into <paramref name="scene"/>, its light among <paramref name="lights"/>.</summary>
    public FlareInDepth(Node scene, Node lights)
    {
        _root.AddChild(_halo);
        _root.AddChild(_shell);
        _root.AddChild(_core);
        foreach (MeshInstance3D point in _points)
            _root.AddChild(point);
        scene.AddChild(_root);
        lights.AddChild(_light);
    }

    /// <summary>Shows nothing.</summary>
    public void Hide()
    {
        _root.Visible = false;
        _light.Enabled = false;
    }

    /// <summary>
    /// Shows the flare's starburst at <paramref name="middle"/> (<paramref name="at"/> in the scene) in
    /// <paramref name="colour"/>, its light the colour made lighter, with no sparks: the burst at her cannon as her
    /// grapple beam leaves it.
    /// </summary>
    public void ShowBurst(Vector2 middle, Vector3 at, Color colour)
    {
        HideSparksFrom(0);
        Lay(middle, at, "flare_main_starburst", new Colours(colour, colour.Lerp(Colors.White, 0.45f), []));
    }

    /// <summary>Shows the flare as Samus's is now, its pictures made clear; nothing while it shows nothing.</summary>
    public void Show(Samus samus, Func<Vector2, Vector3> inScene)
    {
        Hide();
        if (samus.Flare is not { } flare)
            return;
        flare.Modulate = new Color(1, 1, 1, 0);
        int sparks = 0;
        foreach (string ring in new[] { "SlowSparks", "FastSparks" })
        {
            if (flare.GetNodeOrNull<ActorVisual>(ring) is not { Visible: true, ShownPicture: { } picture } visual)
                continue;
            foreach ((Vector2 at, Color colour) in ColoursOf(picture).Pixels)
            {
                Vector2 place = visual.ToGlobal(visual.ShownMiddle + (visual.ShownMirrored ? new Vector2(-at.X, at.Y) : at));
                (MeshInstance3D spark, MeshInstance3D sparkHalo) = Spark(sparks++);
                spark.Position = inScene(place) - _root.Position;
                Shape(spark, Sphere(0.75f), 0.75f);
                Paint(spark, colour, colour);
                sparkHalo.Position = spark.Position + new Vector3(0, 0, -2);
                sparkHalo.Scale = new Vector3(5, 5, 1);
                Tint(sparkHalo, colour with { A = 0.7f });
            }
        }

        HideSparksFrom(sparks);
        if (flare.GetNodeOrNull<ActorVisual>("Glow") is not { Visible: true, ShownPicture: { } shown } glow)
        {
            _root.Visible = sparks > 0;
            return;
        }

        Vector2 middle = glow.ToGlobal(glow.ShownMiddle);
        Lay(middle, inScene(middle), Path.GetFileNameWithoutExtension(glow.Picture), ColoursOf(shown));
    }

    /// <summary>Hides the sparks from the one numbered <paramref name="first"/> on.</summary>
    private void HideSparksFrom(int first)
    {
        for (int unused = first; unused < _sparks.Count; unused++)
        {
            _sparks[unused].Spark.Visible = false;
            _sparks[unused].Halo.Visible = false;
        }
    }

    /// <summary>Lays the flare's glow at a stage, at <paramref name="middle"/> (<paramref name="at"/> in the scene), in its colours.</summary>
    private void Lay(Vector2 middle, Vector3 at, string stage, Colours colours)
    {
        _root.Visible = true;
        _root.Position = at;
        (float core, float shell, float straight, float slanted, float halo, float light, Color centre) = stage switch
        {
            "flare_main_ember" => (1.3f, 0f, 0f, 0f, 7f, 0.5f, colours.Beam),
            "flare_main_glow" => (1.5f, 2.1f, 1.4f, 0f, 9f, 0.7f, colours.Light),
            "flare_main_white_ball" => (1.8f, 3.3f, 0f, 0f, 12f, 1.0f, Colors.White),
            "flare_main_starburst" => (2.9f, 3.7f, 6.4f, 3.8f, 18f, 1.6f, Colors.White),
            _ => throw new InvalidOperationException($"The flare shows a picture of no stage it is built for: \"{stage}\"."),
        };

        Shape(_core, Sphere(core), core);
        Paint(_core, centre, centre.Lerp(colours.Light, 0.3f));
        _shell.Visible = shell > 0;
        Shape(_shell, Sphere(shell), shell);
        Tint(_shell, (stage == "flare_main_starburst" ? colours.Light : colours.Beam) with { A = 0.6f });
        _halo.Scale = new Vector3(halo, halo, 1);
        Tint(_halo, colours.Beam with { A = 0.8f });

        // The spikes: a ball of energy spiking out all ways (the owner's, 2026-11-30). As many as the picture has
        // points (four at the glow, eight at the starburst), each update every one comes out a new random way, mostly
        // across the picture and some toward or away from the eye, as long as the picture's points reach or as short as
        // its shorter ones, from inside the core; and each now and then goes out for an update, so they flicker.
        int spikes = slanted > 0 ? _points.Length : straight > 0 ? _points.Length / 2 : 0;
        float shortest = slanted > 0 ? slanted : straight * 0.5f;
        for (int i = 0; i < _points.Length; i++)
        {
            MeshInstance3D point = _points[i];
            point.Visible = i < spikes && _random.Randf() < 0.8f;
            if (!point.Visible)
                continue;
            float length = _random.RandfRange(shortest, straight) + core * 0.6f;
            float width = core * _random.RandfRange(0.3f, 0.45f);
            float angle = _random.RandfRange(0, Mathf.Tau);
            var way = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), _random.RandfRange(-0.6f, 0.6f)).Normalized();
            Shape(point, Point(width, length), width);
            point.Basis = Pointing(way);
            point.Position = way * (length / 2 + core * 0.35f);
            Paint(point, colours.Beam, colours.Beam);
        }

        _light.Enabled = true;
        _light.GlobalPosition = middle;
        _light.Color = colours.Beam;
        _light.Energy = 1.4f * light;
        _light.TextureScale = 0.1f + 0.12f * light;
    }

    private (MeshInstance3D Spark, MeshInstance3D Halo) Spark(int index)
    {
        while (_sparks.Count <= index)
        {
            (MeshInstance3D spark, MeshInstance3D halo) made = (Solid(), Halo());
            _root.AddChild(made.halo);
            _root.AddChild(made.spark);
            _sparks.Add(made);
        }

        (MeshInstance3D spark, MeshInstance3D halo) = _sparks[index];
        spark.Visible = true;
        halo.Visible = true;
        return (spark, halo);
    }

    /// <summary>
    /// The forms the flare is made of, made once for each size and kept: the flare changes form every update while she
    /// charges, and a form made new each time holds its buffers on the graphics card until it is collected.
    /// </summary>
    private static readonly Dictionary<float, SphereMesh> Spheres = [];
    private static readonly Dictionary<(float Base, float Length), CylinderMesh> Points = [];

    private static SphereMesh Sphere(float radius)
    {
        if (!Spheres.TryGetValue(radius, out SphereMesh? sphere))
            Spheres[radius] = sphere = new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 20, Rings = 10 };
        return sphere;
    }

    private static CylinderMesh Point(float width, float length)
    {
        if (!Points.TryGetValue((width, length), out CylinderMesh? point))
            Points[(width, length)] = point = new CylinderMesh { TopRadius = 0, BottomRadius = width, Height = length, RadialSegments = 12, Rings = 8 };
        return point;
    }

    /// <summary>A turn that stands a point (made along its up) pointing <paramref name="way"/>.</summary>
    private static Basis Pointing(Vector3 way)
    {
        Vector3 side = way.Cross(Mathf.Abs(way.Z) < 0.9f ? Vector3.Back : Vector3.Right).Normalized();
        return new Basis(side, way, side.Cross(way).Normalized());
    }

    /// <summary>A solid, shaded piece that glows with its own colour too.</summary>
    private static MeshInstance3D Solid() => new() { MaterialOverride = Rough(SolidLook) };

    /// <summary>A see-through shell, added on.</summary>
    private static MeshInstance3D Glowing() => new() { MaterialOverride = Rough(ShellLook) };

    /// <summary>A rough look of its own, its noise begun at a place of its own so no two pieces move alike.</summary>
    private static ShaderMaterial Rough(Shader look)
    {
        var made = new ShaderMaterial { Shader = look };
        made.SetShaderParameter("seed", GD.Randf() * 100);
        return made;
    }

    /// <summary>Gives a rough piece its form, and the size its noise is reckoned at.</summary>
    private static void Shape(MeshInstance3D piece, Mesh mesh, float size)
    {
        piece.Mesh = mesh;
        ((ShaderMaterial)piece.MaterialOverride).SetShaderParameter("size", size);
    }

    /// <summary>A soft round glow facing the camera, added on.</summary>
    private static MeshInstance3D Halo() => new()
    {
        Mesh = new QuadMesh { Size = Vector2.One },
        Position = new Vector3(0, 0, -4),
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add, AlbedoTexture = LightPictures.Round,
        },
    };

    private static void Paint(MeshInstance3D piece, Color colour, Color glow)
    {
        var look = (ShaderMaterial)piece.MaterialOverride;
        look.SetShaderParameter("colour", colour);
        look.SetShaderParameter("glow", glow);
    }

    /// <summary>Gives a shell or a halo its colour, its alpha how much of it is added.</summary>
    private static void Tint(MeshInstance3D piece, Color colour)
    {
        if (piece.MaterialOverride is ShaderMaterial shell)
            shell.SetShaderParameter("colour", colour);
        else
            ((StandardMaterial3D)piece.MaterialOverride).AlbedoColor = colour;
    }

    /// <summary>A picture's colours and opaque pixels, worked out once.</summary>
    private static Colours ColoursOf(Texture2D picture)
    {
        if (Known.TryGetValue(picture, out Colours? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight();
        byte[] data = image.GetData();
        var pixels = new List<(Vector2, Color)>();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (data[i + 3] >= 128)
                    pixels.Add((new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f), Color.Color8(data[i], data[i + 1], data[i + 2])));
            }
        }

        if (pixels.Count == 0)
            throw new InvalidOperationException("A flare picture shows nothing to build from.");
        Color beam = pixels.MaxBy(p => p.Item2.S * p.Item2.V).Item2;
        // Its light colour is its brightest coloured pixel; a picture with none coloured (the last sparks, near white)
        // has its most coloured as its light too.
        var coloured = pixels.Where(p => p.Item2.S > 0.15f).ToList();
        Color light = coloured.Count > 0 ? coloured.MaxBy(p => p.Item2.V).Item2 : beam;
        return Known[picture] = new Colours(beam, light, [.. pixels]);
    }
}
