using Engine.Content;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The glow of a hot room's rock (the experiment of #3999): the rock's glowing colours, which the room's heat colour
/// effects pulse, give off light. Each of those effects shows its colours on this as on the room's tiles
/// (<see cref="GlowsWith"/>), and every pixel of the room's tiles in a colour an effect changes glows: drawn again over
/// itself, added on and with the world's dark undone, so it shines whatever the dark, and spread out and softened into
/// a light over the room that falls on the rock about it and on Samus, and shows in the room's air. Each effect's glow
/// pulses as its step shows its colours brighter or darker. Which pixels glow is worked out once for a room's tiles
/// and an effect's colours, and kept. Presentation alone: nothing of play reads it.
/// </summary>
public partial class HeatGlow : Node2D, IPlaced, IRecoloured
{
    /// <summary>How far a glowing pixel's light spreads, in pixels: the side of each of the three boxes it is softened by.</summary>
    private const int Spread = 13;

    /// <summary>How strongly the softened glow lights what is about it.</summary>
    private const float Strength = 1.7f;

    /// <summary>How much brighter than the glowing pixels' own colours their softened light is laid down, as so few pixels glow.</summary>
    private const float LightGain = 5f;

    /// <summary>How strongly a glowing pixel shines on itself.</summary>
    private const float Glow = 0.55f;

    /// <summary>The glow of each room's tiles in each effect's colours, worked out once: what shines, and the light it gives.</summary>
    private static readonly Dictionary<(string Layout, string Colours), (ImageTexture Shine, ImageTexture Light)> Made = [];

    /// <summary>Which of each tile picture's pixels glow in each effect's colours, worked out once: the pixels themselves, or null for none.</summary>
    private static readonly Dictionary<(string Picture, string Colours), byte[]?> Glowing = [];

    /// <summary>The room's heat colour effects, whose colours glow.</summary>
    [Export]
    public Godot.Collections.Array<NodePath> GlowsWith { get; set; } = [];

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    private Room? _room;
    private bool _shownOn;

    /// <summary>Each effect's glow, by the effect's name: what shines, its light, and how bright its step shows its colours.</summary>
    private readonly Dictionary<string, (Sprite2D Shine, PointLight2D Light, float Brightness)> _glows = [];

    /// <inheritdoc/>
    public override void _Ready()
    {
        _room = GetParent<Room>();
        Material = new CanvasItemMaterial
        {
            BlendMode = CanvasItemMaterial.BlendModeEnum.Add,
            LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
        };
        // Over all the room's tiles and behind what stands in the room, as its air is; the part of a tile drawn in front
        // of the room's things covers it there, and its light falls on that part.
        ZIndex = RoomDepth.Air;
        ZAsRelative = false;
        LightMask = 0;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room)
            return;

        // The room's effects are set up with the room, before anything in it is played: each shows its colours on
        // this from its next step on.
        if (!_shownOn)
        {
            if (GlowsWith.Count == 0)
                throw new InvalidOperationException($"The heat glow \"{Name}\" of \"{room.Name}\" glows with no colour effect.");
            foreach (NodePath path in GlowsWith)
                GetNode<ColourEffect>(path).ShowOn(this);
            _shownOn = true;
        }

        float shining = room.Session.Light.Shining.R;
        foreach ((Sprite2D shine, PointLight2D light, float brightness) in _glows.Values)
        {
            shine.SelfModulate = new Color(Glow * shining * brightness, Glow * shining * brightness, Glow * shining * brightness);
            light.Energy = Strength * brightness;
        }
    }

    /// <inheritdoc/>
    public void Recolour(string source, IReadOnlyList<ColourSwap> swaps)
    {
        ArgumentNullException.ThrowIfNull(swaps);
        if (_room is not { } room)
            throw new InvalidOperationException($"The heat glow \"{Name}\" is shown colours before it is in a room.");

        // Its colours taken back, the effect's glow goes out.
        if (swaps.Count == 0)
        {
            if (_glows.Remove(source, out (Sprite2D Shine, PointLight2D Light, float) gone))
            {
                gone.Shine.QueueFree();
                gone.Light.QueueFree();
            }

            return;
        }

        if (!_glows.TryGetValue(source, out (Sprite2D Shine, PointLight2D Light, float Brightness) glow))
        {
            (ImageTexture shineTexture, ImageTexture lightTexture) = GlowOf(room, swaps);
            var shine = new Sprite2D { Name = $"{source}Shine", Texture = shineTexture, Centered = false, UseParentMaterial = true };
            var light = new PointLight2D
            {
                Name = $"{source}Light", Texture = lightTexture, Position = lightTexture.GetSize() / 2, Height = 30,
                // The light is the glowing rock's own, spread from it: no rock stands between the two.
                ShadowEnabled = false,
            };
            AirLight.ShowIn(light);
            AddChild(shine);
            AddChild(light);
            glow = (shine, light, 0);
        }

        _glows[source] = glow with { Brightness = BrightnessOf(swaps) };
    }

    /// <inheritdoc/>
    public bool ShowsPicturesIn(string place) => _room is { } room && room.Terrain.ShowsPicturesIn(place);

    /// <summary>How bright a step shows the glowing colours, against the colours as the pictures have them.</summary>
    private static float BrightnessOf(IReadOnlyList<ColourSwap> swaps)
    {
        float from = swaps.Average(swap => swap.From.Luminance), to = swaps.Average(swap => swap.To.Luminance * swap.To.A);
        return from > 0 ? to / from : 0;
    }

    /// <summary>The glow of the room's tiles in the colours <paramref name="swaps"/> change, worked out once for the room's tiles and those colours.</summary>
    private static (ImageTexture Shine, ImageTexture Light) GlowOf(Room room, IReadOnlyList<ColourSwap> swaps)
    {
        Terrain terrain = room.Terrain;
        string colours = string.Join(' ', swaps.Select(swap => $"{swap.From.ToHtml(false)}/{swap.Region}").Order(StringComparer.Ordinal));
        (string, string) key = (terrain.LayoutFile, colours);
        if (Made.TryGetValue(key, out (ImageTexture Shine, ImageTexture Light) made))
            return made;

        ContentLibrary content = room.Session.Content.DrawnWith(terrain.Graphics);
        int width = terrain.WidthInPixels, height = terrain.HeightInPixels, size = terrain.TileSize;
        var shine = new byte[width * height * 4];
        for (int row = 0; row < terrain.Rows; row++)
        {
            for (int column = 0; column < terrain.Columns; column++)
            {
                string picture = terrain.PictureShownAt(row, column);
                if (picture.Length == 0 || GlowingIn(content, picture, swaps, colours, size) is not { } pixels)
                    continue;
                for (int y = 0; y < size; y++)
                    Array.Copy(pixels, y * size * 4, shine, ((row * size + y) * width + column * size) * 4, size * 4);
            }
        }

        var light = Softened(shine, width, height);
        made = (ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.Rgba8, shine)),
            ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.Rgba8, light)));
        Made[key] = made;
        return made;
    }

    /// <summary>
    /// The pixels of a tile picture in the colours <paramref name="swaps"/> change, in their own colours, clear
    /// elsewhere; null for a picture with none. A change of one region of the picture holds where the picture's map of
    /// regions says that region lies, as the colours are changed where the picture is drawn.
    /// </summary>
    private static byte[]? GlowingIn(ContentLibrary content, string picture, IReadOnlyList<ColourSwap> swaps, string colours, int size)
    {
        if (Glowing.TryGetValue((picture, colours), out byte[]? known))
            return known;
        var texture = (CanvasTexture)content.LoadTexture(picture);
        byte[] drawn = Pixels(texture.DiffuseTexture, picture, size);
        byte[]? regions = texture.SpecularTexture is { } map ? Pixels(map, picture, size) : null;
        var glowing = new byte[size * size * 4];
        bool any = false;
        for (int i = 0; i < size * size; i++)
        {
            int at = i * 4;
            if (drawn[at + 3] < 128)
                continue;
            int region = regions is null ? 0 : 255 - regions[at];
            foreach (ColourSwap swap in swaps)
            {
                if (swap.Region >= 0 && swap.Region != region)
                    continue;
                if (Math.Abs(drawn[at] - swap.From.R8) > 0 || Math.Abs(drawn[at + 1] - swap.From.G8) > 0 || Math.Abs(drawn[at + 2] - swap.From.B8) > 0)
                    continue;
                Array.Copy(drawn, at, glowing, at, 4);
                any = true;
                break;
            }
        }

        return Glowing[(picture, colours)] = any ? glowing : null;
    }

    /// <summary>A tile picture's pixels, four bytes each, red, green, blue and how opaque.</summary>
    private static byte[] Pixels(Texture2D texture, string picture, int size)
    {
        Image image = texture.GetImage();
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        if (image.GetWidth() != size || image.GetHeight() != size)
            throw new InvalidOperationException($"The tile picture \"{picture}\" is {image.GetWidth()} by {image.GetHeight()}, not a tile's {size}.");
        return image.GetData();
    }

    /// <summary>
    /// The light of the glowing pixels: each spread out and softened by three boxes <see cref="Spread"/> pixels on a
    /// side, close to a bell's falloff, in its own colour, laid down brighter as so few pixels glow.
    /// </summary>
    private static byte[] Softened(byte[] shine, int width, int height)
    {
        var channels = new float[3][];
        for (int c = 0; c < 3; c++)
        {
            var values = new float[width * height];
            for (int i = 0; i < values.Length; i++)
                values[i] = shine[i * 4 + c] * (shine[i * 4 + 3] / 255f);
            for (int pass = 0; pass < 3; pass++)
            {
                values = Boxed(values, width, height, across: true);
                values = Boxed(values, width, height, across: false);
            }

            channels[c] = values;
        }

        var light = new byte[width * height * 4];
        for (int i = 0; i < width * height; i++)
        {
            for (int c = 0; c < 3; c++)
                light[i * 4 + c] = (byte)Math.Min(255f, channels[c][i] * LightGain);
            light[i * 4 + 3] = 255;
        }

        return light;
    }

    /// <summary>Each value the mean of those within half a box of it, along rows or along columns; past the edges counts as none.</summary>
    private static float[] Boxed(float[] values, int width, int height, bool across)
    {
        var boxed = new float[values.Length];
        int lines = across ? height : width, length = across ? width : height, half = Spread / 2;
        for (int line = 0; line < lines; line++)
        {
            int At(int along) => across ? line * width + along : along * width + line;
            float sum = 0;
            for (int along = 0; along < Math.Min(half, length); along++)
                sum += values[At(along)];
            for (int along = 0; along < length; along++)
            {
                if (along + half < length)
                    sum += values[At(along + half)];
                if (along - half - 1 >= 0)
                    sum -= values[At(along - half - 1)];
                boxed[At(along)] = sum / Spread;
            }
        }

        return boxed;
    }
}
