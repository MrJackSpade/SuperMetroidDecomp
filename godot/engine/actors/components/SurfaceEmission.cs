using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A thing whose surface gives off light (the experiment of #3999): its picture, as its visual shows it now, drawn
/// again over itself unlit and added on, at the picture's own depth and with the world's dark undone for it, so its
/// surface shines whatever the dark; and a light cast
/// from all of it, shaped as the picture spread out and softened, in the picture's own colour, that shows in the room's
/// air about it too. It follows its visual from picture to picture and
/// goes dark while the visual shows nothing, or while its thing is dark (<see cref="IDarkened"/>). No other light
/// falls on the picture. Presentation alone: nothing of play
/// reads it.
/// </summary>
public partial class SurfaceEmission : Node2D
{
    /// <summary>How far the light spreads past the picture's edges, in pixels.</summary>
    private const int Spread = 40;

    /// <summary>The lights cast by each picture, and each picture's own colour, made once.</summary>
    private static readonly Dictionary<Texture2D, (ImageTexture Light, Color Colour)> Cast = [];

    /// <summary>The visual whose picture gives off light.</summary>
    [Export]
    public NodePath Visual { get; set; } = "../Visual";

    /// <summary>How strongly the picture glows on itself.</summary>
    [Export]
    public float Glow { get; set; } = 0.9f;

    /// <summary>How strongly its light falls on what is around it.</summary>
    [Export]
    public float Strength { get; set; } = 2.6f;

    private ActorVisual? _of;
    private readonly PointLight2D _light = new()
    {
        Name = "Light", Height = 60, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
    };

    /// <inheritdoc/>
    public override void _Ready()
    {
        _of = GetNode<ActorVisual>(Visual);
        Material = new CanvasItemMaterial
        {
            BlendMode = CanvasItemMaterial.BlendModeEnum.Add,
            LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
        SelfModulate = new Color(Glow, Glow, Glow);
        // Its light shows in the room's air about it, as a lamp's does.
        World.AirLight.ShowIn(_light);
        AddChild(_light);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        QueueRedraw();
        // Dark (a door held shut), it gives off nothing and takes the room's lights as anything does.
        bool dark = GetParent() is IDarkened { IsDark: true };
        if (_of is { } of)
            of.GivesOwnLight = !dark;
        if (_of is not { } visual || !visual.IsVisibleInTree() || visual.ShownPicture is not { } picture || dark)
        {
            _light.Enabled = false;
            Visible = false;
            return;
        }

        Visible = true;
        // The world's dark is drawn over the glow as over everything: undone for it, the picture shines at its full
        // brightness and more, as a lamp's does, whatever the dark.
        float shining = FindRoom()?.Session.Light.Shining.R ?? 1f;
        SelfModulate = new Color(Glow * shining, Glow * shining, Glow * shining);

        // The part of the picture drawn in front of the room's things glows too, at its own depth over it.
        if (visual.HasFront && _frontGlow is null)
        {
            _frontGlow = new GlowFront { Name = "FrontGlow", Draws = DrawFront, ZAsRelative = false, ZIndex = World.RoomDepth.TilesInFront, UseParentMaterial = true };
            AddChild(_frontGlow);
        }

        if (_frontGlow is not null)
        {
            _frontGlow.Visible = visual.HasFront;
            _frontGlow.SelfModulate = SelfModulate;
            _frontGlow.QueueRedraw();
        }
        // Its glow is drawn at its picture's own depth, over the picture: behind it, an opaque picture hides it.
        (ZIndex, ZAsRelative) = (visual.ZIndex, visual.ZAsRelative);

        (ImageTexture light, Color colour) = LightOf(picture);
        _light.Texture = light;
        _light.Color = colour;
        _light.Energy = Strength;
        // The softened shape spread twice as far again, so the light reaches well past the picture.
        _light.TextureScale = 2;
        _light.Enabled = true;
        _light.Position = visual.Position + visual.ShownMiddle;
    }

    /// <summary>The glow of the part of the picture drawn in front of the room's things, made the first time there is one.</summary>
    private GlowFront? _frontGlow;

    private void DrawFront(CanvasItem on)
    {
        if (_of is { } visual && visual.IsVisibleInTree())
        {
            on.DrawSetTransformMatrix(visual.Transform);
            visual.DrawFrontOn(on);
        }
    }

    /// <summary>The room it is in: the nearest above it.</summary>
    private World.Room? FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is World.Room room)
                return room;
        }

        return null;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_of is { } visual && visual.IsVisibleInTree())
        {
            DrawSetTransformMatrix(visual.Transform);
            visual.DrawShownOn(this);
        }
    }

    /// <summary>The light a picture casts, and its own colour: the colour of its most coloured parts.</summary>
    private static (ImageTexture Light, Color Colour) LightOf(Texture2D picture)
    {
        if (Cast.TryGetValue(picture, out (ImageTexture, Color) made))
            return made;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = own.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        int width = image.GetWidth(), height = image.GetHeight();
        byte[] pixels = image.GetData();

        // The colour: each pixel counted as much as it is opaque and coloured.
        float red = 0, green = 0, blue = 0, weight = 0;
        var alpha = new float[(width + 2 * Spread) * (height + 2 * Spread)];
        int across = width + 2 * Spread;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                var colour = Color.Color8(pixels[i], pixels[i + 1], pixels[i + 2], pixels[i + 3]);
                float counted = colour.A * (0.15f + colour.S);
                (red, green, blue, weight) = (red + colour.R * counted, green + colour.G * counted, blue + colour.B * counted, weight + counted);
                alpha[(y + Spread) * across + x + Spread] = colour.A;
            }
        }

        Color own_colour = weight > 0 ? new Color(red / weight, green / weight, blue / weight) : Colors.White;
        float brightest = Math.Max(own_colour.R, Math.Max(own_colour.G, own_colour.B));
        if (brightest > 0)
            own_colour = new Color(own_colour.R / brightest, own_colour.G / brightest, own_colour.B / brightest);

        // The light: the picture's shape softened outward, by boxes passed over it again and again.
        int down = height + 2 * Spread;
        for (int pass = 0; pass < 4; pass++)
            // Four passes reach four times as far as one: within the margin, so the light never meets its picture's edge.
            alpha = Soften(alpha, across, down, Spread / 5);
        float peak = alpha.Max();
        var light = Image.CreateEmpty(across, down, false, Image.Format.Rgba8);
        for (int y = 0; y < down; y++)
        {
            for (int x = 0; x < across; x++)
            {
                float s = peak > 0 ? alpha[y * across + x] / peak : 0;
                light.SetPixel(x, y, new Color(s, s, s, s));
            }
        }

        made = (ImageTexture.CreateFromImage(light), own_colour);
        Cast[picture] = made;
        return made;
    }

    /// <summary>One pass of a box blur <paramref name="reach"/> pixels each way, across and then down.</summary>
    private static float[] Soften(float[] values, int width, int height, int reach)
    {
        var across = new float[values.Length];
        var down = new float[values.Length];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float sum = 0;
                for (int d = -reach; d <= reach; d++)
                    sum += values[y * width + Math.Clamp(x + d, 0, width - 1)];
                across[y * width + x] = sum / (2 * reach + 1);
            }
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float sum = 0;
                for (int d = -reach; d <= reach; d++)
                    sum += across[Math.Clamp(y + d, 0, height - 1) * width + x];
                down[y * width + x] = sum / (2 * reach + 1);
            }
        }

        return down;
    }
}

/// <summary>The glow of the part of a glowing picture drawn in front of the room's things, at that part's own depth.</summary>
internal partial class GlowFront : Node2D
{
    /// <summary>What it draws: the front part of the glowing picture.</summary>
    internal Action<CanvasItem>? Draws { get; init; }

    /// <inheritdoc/>
    public override void _Draw() => Draws?.Invoke(this);
}
