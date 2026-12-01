using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// What an enemy spits, drawn in flight as a designed 3D effect (the experiment of #3999), built from what its pictures
/// mean and not from their pixels. The Fune's fireball is, in the owner's words, an example of a perfect "reimagining"
/// (2026-11-30): a sprite's meaning, a ball of blue fire spat across the room, designed anew in three dimensions, not a
/// copy of its pixels; the way every effect of the experiment is to be made.
/// <list type="bullet">
/// <item>A Fune's or a Namihe's fireball: a white-hot core of blue fire in a blue shell, a tail of blue flame streaming
/// behind it the way it flies, licking and flickering (a flame shader of its own), a soft glow about it.</item>
/// <item>An eye door's spit as it forms and flies: a ring of blue energy that tightens and fills into a ball, as its
/// pictures go (a faint ring, a ring, a ring with a core, the whole ball), the ball white at its heart in a blue shell,
/// pulsing, a soft glow about it.</item>
/// </list>
/// Its colours are its picture's (its brightest, its most coloured and its darkest). Each lights the room about it in its
/// colour, flickering, the eye door's spit more brightly as it fills. Its burst, and the cloud of fire a shot leaves of
/// the eye door's spit, are blasts (<see cref="BlastInDepth"/>). It lies in a scene drawn a unit to a game pixel
/// (<see cref="ShotsInDepth"/>). Presentation alone: nothing of play reads it.
/// </summary>
public sealed class SpitInDepth
{
    /// <summary>What is spat.</summary>
    public enum Kind
    {
        /// <summary>A Fune's or a Namihe's fireball.</summary>
        Fireball,

        /// <summary>An eye door's spit as it forms and flies.</summary>
        EnergyBall,
    }

    /// <summary>What a picture is the spit of, if it is one's in flight.</summary>
    public static Kind? Of(string picture) =>
        picture.Contains("/projectile_fune_namihe_fireball_", StringComparison.Ordinal) ? Kind.Fireball
        : picture.StartsWith("enemies/eye_door_spit/fired/", StringComparison.Ordinal) ? Kind.EnergyBall
        : null;

    /// <summary>A picture's colours: its brightest, its most coloured, and its darkest.</summary>
    private sealed record Colours(Color Hot, Color Mid, Color Deep);

    private static readonly Dictionary<Texture2D, Colours> Known = [];

    /// <summary>How long the fireball's tail of flame is, and how tall, in game pixels; how far along it its round head's middle lies.</summary>
    private const float FlameLength = 26, FlameHeight = 13, FlameHead = 0.22f * FlameLength;

    /// <summary>
    /// How much of their own colours its pieces show: the scene is brightened as it is laid over the room (the world's dark
    /// undone), and at full strength they would wash out to one flat colour.
    /// </summary>
    private const float CoreShows = 0.5f, ShellShows = 0.25f, HaloShows = 0.3f;

    private const string FlameCode = """
        shader_type spatial;
        render_mode unshaded, blend_add, cull_disabled, depth_draw_never;
        uniform vec4 hot : source_color;
        uniform vec4 mid : source_color;
        uniform vec4 deep : source_color;
        uniform float seed;
        float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        void fragment() {
            // Along it from its head (0) to its tip (1), and across it from its middle.
            float along = UV.x;
            float across = (UV.y - 0.5) * 2.0;
            float t = TIME * 7.0 + seed;
            float n = noise(vec2(along * 5.0 + t, across * 2.5 + seed)) * 0.6 + noise(vec2(along * 11.0 + t * 1.6, across * 6.0 - t * 0.4)) * 0.4;
            // The flame is round at its head, about the core, and narrows to its tip, its edge licked ragged by the
            // noise, breaking up toward the tip.
            float cap = 0.22;
            float envelope = along < cap ? sqrt(max(0.0, 1.0 - pow((cap - along) / cap, 2.0)))
                : mix(1.0, 0.05, pow((along - cap) / (1.0 - cap), 0.7));
            float width = 0.95 * envelope;
            float body = 1.0 - smoothstep(width * 0.55, width, abs(across) + (n - 0.5) * 0.45);
            body *= 1.0 - smoothstep(0.45, 1.0, along + (n - 0.5) * 0.5);
            float heat = body * (1.0 - along * 0.9) * (0.75 + 0.5 * n);
            vec3 colour = mix(deep.rgb, mid.rgb, smoothstep(0.05, 0.45, heat));
            colour = mix(colour, hot.rgb, smoothstep(0.55, 0.95, heat));
            // The scene is brightened as it is laid over the room (the world's dark undone), so it is drawn at half.
            ALBEDO = colour * body * 0.5;
        }
        """;

    private static readonly Shader Flame = new() { Code = FlameCode };

    private readonly Kind _kind;
    private readonly Node3D _root = new() { Name = "Spit" };
    private readonly MeshInstance3D _core = Solid();
    private readonly MeshInstance3D _shell = Glowing();
    private readonly MeshInstance3D _ring = Glowing();
    private readonly MeshInstance3D _halo = Halo();
    private readonly MeshInstance3D _flame;
    private readonly ShaderMaterial _flameLook = new() { Shader = Flame };
    private readonly RandomNumberGenerator _random = new();
    private float _age;

    /// <summary>Its light in the room.</summary>
    private readonly PointLight2D _light = new()
    {
        Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    /// <summary>A spit of a kind, put into <paramref name="scene"/>, its light among <paramref name="lights"/>.</summary>
    public SpitInDepth(Node scene, Node lights, Kind kind)
    {
        _kind = kind;
        _random.Randomize();
        _flame = new MeshInstance3D { Mesh = new QuadMesh { Size = new Vector2(FlameLength, FlameHeight) }, MaterialOverride = _flameLook, Visible = kind == Kind.Fireball };
        _flameLook.SetShaderParameter("seed", _random.RandfRange(0, 100));
        _ring.Mesh = new TorusMesh { InnerRadius = 4, OuterRadius = 5.6f, Rings = 32, RingSegments = 12 };
        // A torus lies flat; stood up, it faces the camera.
        _ring.Rotation = new Vector3(Mathf.Pi / 2, 0, 0);
        _root.AddChild(_halo);
        _root.AddChild(_flame);
        _root.AddChild(_ring);
        _root.AddChild(_shell);
        _root.AddChild(_core);
        scene.AddChild(_root);
        AirLight.ShowIn(_light);
        lights.AddChild(_light);
    }

    /// <summary>Shows nothing.</summary>
    public void Hide()
    {
        _root.Visible = false;
        _light.Enabled = false;
    }

    /// <summary>
    /// Shows it at <paramref name="middle"/> (<paramref name="at"/> in the scene) as its picture
    /// <paramref name="picture"/>, shown as <paramref name="shown"/>, has it, <paramref name="delta"/> seconds on.
    /// </summary>
    public void Show(Vector2 middle, Vector3 at, string picture, Texture2D shown, float delta)
    {
        _age += delta;
        Colours colours = ColoursOf(shown);
        float flicker = _random.RandfRange(0.85f, 1.15f);
        _root.Visible = true;
        _root.Position = at;
        float light = _kind == Kind.Fireball ? ShowFireball(picture, colours, flicker) : ShowEnergyBall(picture, colours);
        _light.Enabled = true;
        _light.GlobalPosition = middle;
        _light.Color = colours.Mid;
        _light.Energy = 2.0f * light * flicker;
        _light.TextureScale = 0.3f;
    }

    /// <summary>Takes it out of the scene and the room.</summary>
    public void Free()
    {
        _root.QueueFree();
        _light.QueueFree();
    }

    /// <summary>The fireball: its core and shell at its head, its tail of flame behind it the way it flies; how bright its light is.</summary>
    private float ShowFireball(string picture, Colours colours, float flicker)
    {
        float going = picture.Contains("_left_", StringComparison.Ordinal) ? -1 : 1;
        var head = new Vector3(going * 2.5f, 0, 2);
        _core.Mesh = Sphere(3f);
        _core.Position = head;
        Paint(_core, Shown(colours.Hot, CoreShows));
        _shell.Visible = true;
        _shell.Mesh = Sphere(4.4f * flicker);
        _shell.Position = head;
        Tint(_shell, colours.Mid with { A = ShellShows });
        _ring.Visible = false;
        _halo.Scale = new Vector3(18, 18, 1);
        Tint(_halo, colours.Mid with { A = HaloShows });
        // Its round head about the ball, its tip behind it: mirrored when it flies right, so the head is always the ball's side.
        _flame.Position = head + new Vector3(-going * (FlameLength / 2 - FlameHead), 0, -1);
        _flame.Scale = new Vector3(-going, 1, 1);
        _flameLook.SetShaderParameter("hot", colours.Hot);
        _flameLook.SetShaderParameter("mid", colours.Mid);
        _flameLook.SetShaderParameter("deep", colours.Deep);
        return 1;
    }

    /// <summary>The eye door's spit: its ring tightening and filling into a ball as its picture goes; how bright its light is.</summary>
    private float ShowEnergyBall(string picture, Colours colours)
    {
        string stage = Path.GetFileNameWithoutExtension(picture);
        (float ring, float ringStrength, float core, float shell, float light) = stage switch
        {
            "projectile_eye_door_ball_ring_faint" => (1.15f, 0.45f, 0f, 0f, 0.35f),
            "projectile_eye_door_ball_ring" => (1f, 0.9f, 0f, 0f, 0.6f),
            "projectile_eye_door_ball_ring_cored" => (0.95f, 0.9f, 2.4f, 0f, 0.8f),
            "projectile_eye_door_ball_whole" => (0f, 0f, 3.6f, 5f, 1f),
            _ => throw new InvalidOperationException($"The eye door's spit shows a picture of no stage it is built for: \"{picture}\"."),
        };
        float pulse = 1 + 0.08f * Mathf.Sin(_age * 18);
        _ring.Visible = ring > 0;
        _ring.Scale = new Vector3(ring, ring, ring);
        Tint(_ring, colours.Mid with { A = ringStrength * 0.6f });
        _core.Visible = core > 0;
        if (core > 0)
        {
            _core.Mesh = Sphere(core);
            _core.Scale = new Vector3(pulse, pulse, pulse);
            _core.Position = Vector3.Zero;
            Paint(_core, Shown(colours.Hot, CoreShows));
        }

        _shell.Visible = shell > 0;
        if (shell > 0)
        {
            _shell.Mesh = Sphere(shell);
            _shell.Scale = new Vector3(pulse, pulse, pulse);
            _shell.Position = Vector3.Zero;
            Tint(_shell, colours.Mid with { A = ShellShows });
        }

        _halo.Scale = new Vector3(10 + 8 * light, 10 + 8 * light, 1);
        Tint(_halo, colours.Mid with { A = HaloShows * (0.5f + 0.5f * light) });
        return light;
    }

    /// <summary>The spheres it is made of, made once for each size and kept.</summary>
    private static readonly Dictionary<float, SphereMesh> Spheres = [];

    private static SphereMesh Sphere(float radius)
    {
        radius = MathF.Round(radius * 10) / 10;
        if (!Spheres.TryGetValue(radius, out SphereMesh? sphere))
            Spheres[radius] = sphere = new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 20, Rings = 10 };
        return sphere;
    }

    /// <summary>A piece that shines in its own colour.</summary>
    private static MeshInstance3D Solid() => new()
    {
        MaterialOverride = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded },
    };

    /// <summary>A see-through piece, added on.</summary>
    private static MeshInstance3D Glowing() => new()
    {
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
        },
    };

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

    /// <summary>A colour at so much of its strength.</summary>
    private static Color Shown(Color colour, float by) => new(colour.R * by, colour.G * by, colour.B * by);

    private static void Paint(MeshInstance3D piece, Color colour) => ((StandardMaterial3D)piece.MaterialOverride).AlbedoColor = colour;

    private static void Tint(MeshInstance3D piece, Color colour) => ((StandardMaterial3D)piece.MaterialOverride).AlbedoColor = colour;

    /// <summary>A picture's colours, worked out once.</summary>
    private static Colours ColoursOf(Texture2D picture)
    {
        if (Known.TryGetValue(picture, out Colours? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] data = image.GetData();
        var pixels = new List<Color>();
        for (int i = 0; i < data.Length; i += 4)
        {
            if (data[i + 3] >= 128)
                pixels.Add(Color.Color8(data[i], data[i + 1], data[i + 2]));
        }

        if (pixels.Count == 0)
            throw new InvalidOperationException("A spit's picture shows nothing to take its colours from.");
        // Brightest and darkest by all their light together: by value alone a full blue ties with near white.
        return Known[picture] = new Colours(pixels.MaxBy(c => c.R + c.G + c.B), pixels.MaxBy(c => c.S * c.V), pixels.MinBy(c => c.R + c.G + c.B));
    }
}
