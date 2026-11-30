using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The look of a room's lava or acid (the experiment of #3999, in place of the cartridge's tiled pictures), a hot
/// liquid that boils, in the colours of its own pictures (<see cref="Liquid"/>, which it hides and follows: the liquid,
/// its level and its moving stay the room's).
/// <list type="bullet">
/// <item>Lava is thick molten rock: opaque, slowly churning, a net of darker crust drifting over hotter cells, hotter
/// and yellower near the top and darker in the deep. Its surface heaves in slow heavy waves; bubbles swell into domes
/// on it and burst, flinging glowing droplets up that arc and fall back.</item>
/// <item>Acid is a seething liquid: what lies behind it seen through it, darkened and tinted by it, small bubbles
/// fizzing up through it fast and popping in a froth along a bright surface.</item>
/// </list>
/// Both shine of themselves whatever the world's dark, and give off light from the surface: a band of light along it,
/// falling on the rock about it and on Samus, and shown in the room's air. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BoilingLiquid : Node2D, IPlaced
{
    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform vec4 body : source_color;
        uniform vec4 hot : source_color;
        uniform float surface;
        uniform bool surfaced = true;
        uniform bool lava = true;
        varying vec2 world;
        void vertex() {
            world = VERTEX;
        }
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float hash1(float n) {
            return fract(sin(n * 91.345) * 47453.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        // How near a point lies to the border between two of a field of cells that drift: 0 on a border.
        float cracks(vec2 p, float time) {
            vec2 cell = floor(p);
            float first = 8.0, second = 8.0;
            for (int y = -1; y <= 1; y++) {
                for (int x = -1; x <= 1; x++) {
                    vec2 near = cell + vec2(float(x), float(y));
                    vec2 seed = vec2(hash(near), hash(near + 17.3));
                    vec2 at = near + 0.5 + 0.4 * sin(time * 0.35 + 6.2831 * seed);
                    float d = length(p - at);
                    if (d < first) {
                        second = first;
                        first = d;
                    } else if (d < second) {
                        second = d;
                    }
                }
            }
            return second - first;
        }
        // Lava's bubbles: along the surface, a bubble in each stretch swells into a dome and bursts on its own beat.
        // Returns the dome's height over the surface at x, and whether a droplet it flung lies at the point.
        const float STRETCH = 26.0;
        float dome(float x, float time) {
            float lane = floor(x / STRETCH);
            float beat = 2.6 + 2.2 * hash1(lane);
            float life = fract(time / beat + hash1(lane + 7.0));
            float middle = (lane + 0.25 + 0.5 * hash1(lane + 3.0)) * STRETCH;
            float size = 3.0 + 4.0 * hash1(lane + 11.0);
            float grown = smoothstep(0.0, 0.62, life) * step(life, 0.66);
            float r = size * grown;
            float across = x - middle;
            return sqrt(max(0.0, r * r - across * across));
        }
        float droplets(vec2 at, float level, float time) {
            float lit = 0.0;
            float lane0 = floor(at.x / STRETCH);
            for (int k = -2; k <= 2; k++) {
                float lane = lane0 + float(k);
                float beat = 2.6 + 2.2 * hash1(lane);
                float life = fract(time / beat + hash1(lane + 7.0));
                if (life < 0.66) {
                    continue;
                }
                float flown = (life - 0.66) * beat;
                float middle = (lane + 0.25 + 0.5 * hash1(lane + 3.0)) * STRETCH;
                for (int d = 0; d < 4; d++) {
                    float seed = lane * 13.0 + float(d);
                    vec2 speed = vec2((hash1(seed) - 0.5) * 55.0, -(38.0 + 40.0 * hash1(seed + 5.0)));
                    vec2 drop = vec2(middle, level) + speed * flown + vec2(0.0, 0.5 * 150.0 * flown * flown);
                    float radius = 1.3 * (1.0 - smoothstep(0.6, 1.2, flown));
                    if (drop.y < level + 1.0) {
                        lit = max(lit, 1.0 - smoothstep(radius * 0.4, radius, length(at - drop)));
                    }
                }
            }
            return lit;
        }
        // Acid's bubbles: in narrow lanes, small bubbles rising fast through the top of it; how much of a ring is here.
        float fizz(vec2 at, float level, float time) {
            const float LANE = 9.0;
            float lane = floor(at.x / LANE);
            float lit = 0.0;
            for (int b = 0; b < 2; b++) {
                float seed = lane * 3.0 + float(b) * 41.0;
                // Only some lanes have a bubble rising at once.
                if (hash1(seed + 23.0 + floor(time * 0.7 + hash1(seed) * 3.0)) > 0.35) {
                    continue;
                }
                float speed = 22.0 + 26.0 * hash1(seed);
                float reach = 36.0;
                float rise = fract(time * speed / reach + hash1(seed + 2.0));
                vec2 bubble = vec2((lane + 0.2 + 0.6 * hash1(seed + 4.0)) * LANE + sin(time * 5.0 + seed) * 0.8, level + reach * (1.0 - rise));
                float radius = 0.5 + 0.7 * hash1(seed + 9.0) + rise * 0.4;
                float d = length(at - bubble);
                float ring = smoothstep(radius + 0.5, radius, d) * smoothstep(radius - 0.8, radius - 0.3, d);
                lit = max(lit, ring * smoothstep(0.0, 0.6, rise));
            }
            return lit;
        }
        void fragment() {
            float time = TIME;
            vec3 seen;
            float alpha = 1.0;
            if (lava) {
                float wave = sin(world.x * 0.03 + time * 0.6) * 1.3 + sin(world.x * 0.083 - time * 0.9) * 0.6
                    + (noise(vec2(world.x * 0.05, time * 0.3)) - 0.5) * 0.8;
                float level = surfaced ? surface + wave : -100000.0;
                float top = level - dome(world.x, time);
                float below = world.y - top;
                if (below < 0.0) {
                    float drop = droplets(world, level, time);
                    if (drop <= 0.0) {
                        discard;
                    }
                    seen = mix(hot.rgb, vec3(1.0, 0.78, 0.35), 0.35);
                    alpha = drop;
                } else {
                    // Molten cells under a drifting net of darker crust, hotter near the top, darker in the deep.
                    // The crust's net is bent by noise, so its veins wander and break rather than tile.
                    vec2 p = world * 0.028 + vec2(time * 0.03, -time * 0.015);
                    p += (vec2(noise(world * 0.035 + time * 0.05), noise(world * 0.035 + 9.1 - time * 0.04)) - 0.5) * 1.3;
                    float crack = cracks(p, time);
                    float churn = noise(world * 0.06 + vec2(time * 0.12, time * 0.08));
                    float flecks = noise(world * 0.25 + vec2(0.0, -time * 0.6));
                    float heat = 1.0 - smoothstep(0.0, 40.0, below);
                    vec3 molten = mix(body.rgb, hot.rgb, 0.2 + 0.5 * churn);
                    molten = mix(molten, mix(hot.rgb, vec3(1.0, 0.72, 0.28), 0.3), heat * 0.55);
                    molten += hot.rgb * 0.15 * smoothstep(0.7, 0.95, flecks);
                    // Darker crust drifting over it, broad and broken, thinning where the melt is hottest.
                    float crust = (1.0 - smoothstep(0.02, 0.2, crack)) * smoothstep(0.25, 0.65, noise(world * 0.02 - time * 0.02));
                    molten *= 1.0 - crust * mix(0.55, 0.3, heat);
                    molten *= mix(1.0, 0.45, smoothstep(30.0, 200.0, below));
                    // A dome is the hottest of all, thin-skinned and bright.
                    float swelling = smoothstep(0.0, 3.0, level - top);
                    molten = mix(molten, mix(hot.rgb, vec3(1.0, 0.78, 0.38), 0.45), swelling * (1.0 - smoothstep(0.0, 4.0, below)) * 0.75);
                    // The surface itself: a hot seam.
                    molten = mix(molten, mix(hot.rgb, vec3(1.0, 0.8, 0.45), 0.4), (1.0 - smoothstep(0.0, 1.6, below)) * 0.7);
                    seen = molten;
                }
            } else {
                // Acid shows yellow: its own colours drawn toward a sulphur yellow, as the cartridge adds them on bright.
                vec3 sharp = mix(hot.rgb, vec3(1.0, 0.88, 0.18), 0.65);
                vec3 murk = mix(body.rgb, vec3(0.8, 0.62, 0.06), 0.6);
                float wave = sin(world.x * 0.16 + time * 3.1) * 0.5 + sin(world.x * 0.05 - time * 1.7) * 0.6
                    + (noise(vec2(world.x * 0.2, time * 1.3)) - 0.5) * 0.7;
                float level = surfaced ? surface + wave : -100000.0;
                float below = world.y - level;
                // A froth of tiny bursting bubbles just over the surface.
                float froth = step(below, 0.0) * step(-1.6, below)
                    * smoothstep(0.66, 0.8, noise(vec2(world.x * 0.6, time * 5.0)));
                if (below < 0.0 && froth <= 0.0) {
                    discard;
                }
                if (below < 0.0) {
                    seen = sharp;
                    alpha = froth * 0.75;
                } else {
                    // What lies behind, seen through it, wavering, darkened and tinted, with its own colour scattered back.
                    vec2 bend = (vec2(noise(world * 0.1 + time * 0.6), noise(world * 0.1 - time * 0.5)) - 0.5) * SCREEN_PIXEL_SIZE * 4.0;
                    vec3 behind = texture(screen, SCREEN_UV + bend).rgb;
                    float deep = smoothstep(0.0, 120.0, below);
                    vec3 tint = mix(sharp, murk, deep);
                    seen = behind * tint * 0.7 + mix(sharp * 0.62, murk * 0.6, deep);
                    float churn = noise(world * 0.05 + vec2(time * 0.5, -time * 0.8));
                    seen += sharp * 0.14 * churn * (1.0 - deep);
                    seen = mix(seen, mix(sharp, vec3(1.0, 0.95, 0.6), 0.3), fizz(world, level, time) * 0.65);
                    seen = mix(seen, mix(sharp, vec3(1.0, 0.95, 0.6), 0.35), (1.0 - smoothstep(0.0, 1.5, below)) * 0.8);
                }
            }
            // It shines of itself: drawn unshaded, the world's dark (a canvas modulate, which darkens only what light
            // falls on) does not reach it.
            COLOR = vec4(seen, alpha);
        }
        """;

    /// <summary>The look, compiled once for every hot liquid.</summary>
    private static readonly Shader Look = new() { Code = Code };

    /// <summary>The light along a hot liquid's surface, made once: a band, brightest at the surface, fading far above it and soon below.</summary>
    private static readonly ImageTexture Band = MakeBand();

    /// <summary>How far above the surface its light reaches, in pixels, and how far below.</summary>
    private const int Above = 120, Below = 24;

    /// <summary>The liquid whose look it is.</summary>
    [Export]
    public NodePath Liquid { get; set; } = "";

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    private Liquid? _liquid;
    private Room? _room;
    private ShaderMaterial? _look;
    private bool _isLava;
    private readonly PointLight2D _light = new() { Name = "Light", Texture = Band, ShadowEnabled = false, Height = 30 };

    /// <summary>What it draws, after the screen is read afresh for it: something behind the room may have read it before.</summary>
    private readonly Node2D _drawn = new() { Name = "Drawn", ZIndex = RoomDepth.Liquid, ZAsRelative = false, LightMask = 0 };

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (Liquid.IsEmpty)
            throw new InvalidOperationException($"The hot liquid's look \"{Name}\" names no liquid.");
        _liquid = GetNode<Liquid>(Liquid);
        _room = GetParent<Room>();
        _look = new ShaderMaterial { Shader = Look };
        _drawn.Material = _look;
        _drawn.Draw += DrawLiquid;
        // Acid shows what lies behind it, read from the screen as it stands at the liquid's depth.
        AddChild(new BackBufferCopy { Name = "ReadScreen", CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZIndex = RoomDepth.Liquid, ZAsRelative = false });
        AddChild(_drawn);
        AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_liquid is not { } liquid || _room is not { } room || _look is not { } look)
            return;

        // The liquid draws itself no more; its colours, once it is set up, are this one's.
        liquid.Visible = false;
        if (look.GetShaderParameter("body").VariantType == Variant.Type.Nil)
        {
            _isLava = liquid.Type.Name switch
            {
                "lava" => true,
                "acid" => false,
                _ => throw new InvalidOperationException($"The hot liquid's look \"{Name}\" is laid over the liquid \"{liquid.Type.Name}\", neither lava nor acid."),
            };
            FrameTimeline own = liquid.Type.Body ?? throw new InvalidOperationException($"The liquid \"{liquid.Type.Name}\" has no picture of its body to take its colours from.");
            (Color body, Color hot) = ColoursOf(room.Session.Content.DrawnWith(room.Terrain.Graphics).LoadTexture(own.Steps[0].Picture));
            look.SetShaderParameter("body", body);
            look.SetShaderParameter("hot", hot);
            look.SetShaderParameter("lava", _isLava);
            _light.Color = hot;
        }

        look.SetShaderParameter("surface", liquid.Surface.Whole);
        look.SetShaderParameter("surfaced", liquid.Surface.Whole > room.Terrain.TileSize);

        // Its light lies along its surface, across what the display shows.
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        bool lit = !liquid.LiesBelowRoom && liquid.Surface.Whole > room.Terrain.TileSize;
        _light.Enabled = lit;
        if (lit)
        {
            _light.Position = new Vector2(shown.Left + shown.Width / 2f, liquid.Surface.Whole) - Position;
            _light.Scale = new Vector2((shown.Width + 2 * Above) / (float)Band.GetWidth(), 1);
            _light.Offset = new Vector2(0, (Below - Above) / 2f);
            _light.Energy = _isLava ? 1.9f : 1.2f;
        }

        _drawn.QueueRedraw();
    }

    /// <summary>Draws the liquid on its drawn part.</summary>
    private void DrawLiquid()
    {
        if (_liquid is not { } liquid || _room is not { } room || liquid.LiesBelowRoom)
            return;
        // Across what the display shows of the room's own drawn area, from a little above the surface (where lava's
        // droplets fly) down.
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Rect2 area = new Rect2(shown.Left, shown.Top, shown.Width, shown.Height).Intersection(room.DrawnArea);
        float top = Math.Max(area.Position.Y, liquid.Surface.Whole - 40);
        float bottom = area.End.Y;
        if (top < bottom && area.Size.X > 0)
            _drawn.DrawRect(new Rect2(area.Position.X - Position.X, top - Position.Y, area.Size.X, bottom - top), Colors.White);
    }

    /// <summary>A liquid's colours from its picture: the colour most of it is, and its brightest.</summary>
    private static (Color Body, Color Hot) ColoursOf(Texture2D picture)
    {
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] pixels = image.GetData();
        var counts = new Dictionary<int, int>();
        for (int i = 0; i < pixels.Length; i += 4)
        {
            if (pixels[i + 3] < 128)
                continue;
            int colour = (pixels[i] << 16) | (pixels[i + 1] << 8) | pixels[i + 2];
            counts[colour] = counts.GetValueOrDefault(colour) + 1;
        }

        if (counts.Count == 0)
            throw new InvalidOperationException("A hot liquid's picture has no pixel to take its colours from.");
        static Color Of(int colour) => Color.Color8((byte)(colour >> 16), (byte)(colour >> 8), (byte)colour);
        Color body = Of(counts.MaxBy(pair => pair.Value).Key);
        Color hot = counts.Keys.Select(Of).MaxBy(colour => colour.Luminance);
        return (body, hot);
    }

    /// <summary>The band of light along a surface: across, even; up and down, brightest at the surface row, fading out <see cref="Above"/> above and <see cref="Below"/> below.</summary>
    private static ImageTexture MakeBand()
    {
        const int width = 64;
        int height = Above + Below;
        var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            float from = y < Above ? (Above - y) / (float)Above : (y - Above) / (float)Below;
            float strength = MathF.Pow(1 - Math.Clamp(from, 0, 1), 2.2f);
            // Faded at its two ends, so the band has no hard sides.
            for (int x = 0; x < width; x++)
            {
                float side = Math.Min(x, width - 1 - x) / 6f;
                float edge = Math.Clamp(side, 0, 1);
                image.SetPixel(x, y, new Color(strength * edge, strength * edge, strength * edge, 1));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
