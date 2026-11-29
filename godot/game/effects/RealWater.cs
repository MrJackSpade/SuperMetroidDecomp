using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The look of a room's water (the experiment of #3999, in place of the cartridge's tiled water pictures): what lies
/// behind the water seen through it, bent by its moving, tinted by it more the deeper it lies, with light playing
/// on it under the surface, and a surface that rolls in small waves with a pale edge of foam. It takes its colours
/// from the water's own picture and draws from the water's surface to the bottom of the display. The water itself (the
/// liquid placed beside it with its own number),
/// its level and its rising and falling, stays the room's liquid's, which it hides and follows. Presentation alone:
/// nothing of play reads it.
/// </summary>
public partial class RealWater : Node2D, IPlaced
{
    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform vec4 shallow : source_color;
        uniform vec4 deep : source_color;
        uniform float surface;
        uniform float light = 1.0;
        varying vec2 world;
        void vertex() {
            world = VERTEX;
        }
        void fragment() {
            float wave = sin(world.x * 0.08 + TIME * 2.0) * 1.2 + sin(world.x * 0.21 - TIME * 3.1) * 0.6;
            float below = world.y - surface - wave;
            if (below < 0.0) {
                discard;
            }
            float depth = clamp(below / 140.0, 0.0, 1.0);
            vec2 bend = vec2(sin(world.y * 0.09 + TIME * 2.2) + sin(world.x * 0.05 + TIME * 1.3),
                cos(world.x * 0.07 - TIME * 1.7)) * 0.0016;
            vec3 behind = texture(screen, SCREEN_UV + bend).rgb;
            vec3 tint = mix(shallow.rgb, deep.rgb, depth);
            // What is behind shows through, filtered by the water more the deeper it lies, with a little of the
            // water's own colour scattered back.
            vec3 seen = behind * mix(vec3(1.0), tint * 1.35, 0.35 + 0.4 * depth) + tint * light * (0.06 + 0.1 * depth);
            float play = pow(abs(sin(world.x * 0.11 + sin(world.y * 0.07 + TIME * 1.5) * 2.0 + TIME * 0.8)
                * sin(world.y * 0.13 - TIME)), 6.0);
            seen += tint * play * 0.3 * (1.0 - depth) * light;
            float foam = smoothstep(2.5, 0.0, below);
            seen = mix(seen, vec3(0.82, 0.94, 1.0) * max(light, 0.4), foam * 0.65);
            COLOR = vec4(seen, 1.0);
        }
        """;

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    private Liquid? _water;
    private Room? _room;
    private ShaderMaterial? _look;

    /// <inheritdoc/>
    public override void _Ready()
    {
        // It is the look of the liquid placed beside it with its own number: "WaterLook2" of "Liquid2".
        string number = Name.ToString()["WaterLook".Length..];
        _water = GetParent().GetNode<Liquid>($"Liquid{number}");
        _room = GetParent() as Room;
        _look = new ShaderMaterial { Shader = new Shader { Code = Code } };
        Material = _look;
        ZIndex = RoomDepth.Liquid;
        ZAsRelative = false;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_water is not { } water || _room is not { } room || _look is not { } look)
            return;

        // The liquid draws itself no more; its colours, once it is set up, are this one's.
        water.Visible = false;
        if (look.GetShaderParameter("shallow").VariantType == Variant.Type.Nil && water.Type.Body is { } body)
        {
            Color own = OwnColour(room.Session.Content.DrawnWith(room.Terrain.Graphics).LoadTexture(body.Steps[0].Picture));
            look.SetShaderParameter("shallow", own.Lightened(0.25f));
            look.SetShaderParameter("deep", own.Darkened(0.55f));
        }

        look.SetShaderParameter("surface", water.Surface.Whole);
        look.SetShaderParameter("light", room.Session.Light.Left * 2.2f);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_water is not { } water || _room is not { } room || water.LiesBelowRoom)
            return;
        // Across what the display shows of the room's own drawn area, from just above the surface down.
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Rect2 area = new Rect2(shown.Left, shown.Top, shown.Width, shown.Height).Intersection(room.DrawnArea);
        float top = Math.Max(area.Position.Y, water.Surface.Whole - 4);
        float bottom = area.End.Y;
        if (top < bottom && area.Size.X > 0)
            DrawRect(new Rect2(area.Position.X - Position.X, top - Position.Y, area.Size.X, bottom - top), Colors.White);
    }

    /// <summary>A picture's own colour: the average of its opaque pixels, brightened to its brightest part.</summary>
    private static Color OwnColour(Texture2D picture)
    {
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] pixels = image.GetData();
        float red = 0, green = 0, blue = 0, count = 0;
        for (int i = 0; i < pixels.Length; i += 4)
        {
            float a = pixels[i + 3] / 255f;
            (red, green, blue, count) = (red + pixels[i] * a, green + pixels[i + 1] * a, blue + pixels[i + 2] * a, count + a);
        }

        if (count == 0)
            return new Color(0.3f, 0.5f, 0.9f);
        var colour = new Color(red / count / 255f, green / count / 255f, blue / count / 255f);
        float brightest = Math.Max(colour.R, Math.Max(colour.G, colour.B));
        return brightest > 0 ? new Color(colour.R / brightest, colour.G / brightest, colour.B / brightest) * 0.8f : colour;
    }
}
