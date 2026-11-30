using Godot;

namespace Engine.World;

/// <summary>
/// How light meets a room's solid terrain (the experiment of #3999), worked out from the terrain's solid pixels
/// (<see cref="Terrain.SolidPixels"/>), each tile's own shape, a slope's and a step's as much as a block's. Every solid
/// pixel's distance to the nearest open one is measured once; from that come both how deep into rock each pixel lies
/// (<see cref="Depth"/>, over which the light on the rock fades to nothing <see cref="Reach"/> pixels in:
/// <see cref="TerrainLight"/>) and where light is stopped: occluders over every solid pixel at least that deep, and over
/// the middle line of any rock thinner than that, so a thin wall or a step still throws its shadow. The occluders'
/// pixels are joined along rows and then down rows of the same span into rectangles, so a floor or a wall is a few long
/// occluders (each light draws every occluder near it into its shadows every update). Its terrain makes it and has it
/// follow its tiles; it is built again only when which tiles are solid changes (a slope's shape never does), not each
/// time a block's picture steps. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainShadows : Node2D
{
    /// <summary>How deep into rock light reaches, in pixels: the light on rock fades to nothing over it.</summary>
    public const int Reach = 8;

    /// <summary>
    /// How deep into rock each of the room's pixels lies, as a share of <see cref="Reach"/> (none in the open, all of
    /// it from <see cref="Reach"/> in), one texel a pixel.
    /// </summary>
    public ImageTexture? Depth { get; private set; }

    /// <summary>Where rock is drawn, one texel a pixel: a solid tile's own picture, not rock a larger picture shows (<see cref="AirLight"/>).</summary>
    public ImageTexture? Rock { get; private set; }

    /// <summary>The terrain whose solid pixels cast the shadows.</summary>
    internal Terrain? Of { get; set; }

    /// <summary>Which tiles were solid when it was last built, row by row; none before the first time.</summary>
    private bool[]? _built;

    /// <summary>Builds the depth and the occluders again from the tiles as they are now, if which of them are solid has changed.</summary>
    public void Follow()
    {
        Terrain tiles = Of ?? throw new InvalidOperationException("The terrain's shadows have no terrain.");
        var casts = new bool[tiles.Rows * tiles.Columns];
        for (int row = 0; row < tiles.Rows; row++)
        {
            for (int column = 0; column < tiles.Columns; column++)
                casts[row * tiles.Columns + column] = tiles.CastsShadow(row, column);
        }

        if (_built is { } built && built.AsSpan().SequenceEqual(casts))
            return;
        _built = casts;
        foreach (Node old in GetChildren())
        {
            RemoveChild(old);
            old.QueueFree();
        }

        int width = tiles.WidthInPixels, height = tiles.HeightInPixels;
        int[] apart = Apart(tiles.SolidPixels(), width, height);
        var depth = new byte[width * height];
        for (int i = 0; i < depth.Length; i++)
            depth[i] = (byte)Math.Round(Math.Clamp((apart[i] / 3f - 0.5f) / Reach, 0f, 1f) * 255);
        Depth = ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.R8, depth));
        byte[] rock = [.. tiles.SolidPixels(drawnOnly: true).Select(solid => solid ? (byte)255 : (byte)0)];
        Rock = ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.R8, rock));
        foreach (Rect2I covered in Joined(Stopping(apart, width, height), width, height))
            Cast(covered);
    }

    /// <summary>
    /// Every pixel's distance to the nearest open pixel, in thirds of a pixel (a step across or down three, a step
    /// slantwise four, close to the true distance): none in the open. Past the room's edges is solid.
    /// </summary>
    private static int[] Apart(bool[] solid, int width, int height)
    {
        const int Far = int.MaxValue / 2;
        var apart = new int[solid.Length];
        for (int i = 0; i < apart.Length; i++)
            apart[i] = solid[i] ? Far : 0;
        int At(int x, int y) => x < 0 || y < 0 || x >= width || y >= height ? Far : apart[y * width + x];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                if (apart[i] == 0)
                    continue;
                apart[i] = Math.Min(apart[i], Math.Min(Math.Min(At(x - 1, y) + 3, At(x, y - 1) + 3), Math.Min(At(x - 1, y - 1) + 4, At(x + 1, y - 1) + 4)));
            }
        }

        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = width - 1; x >= 0; x--)
            {
                int i = y * width + x;
                if (apart[i] == 0)
                    continue;
                apart[i] = Math.Min(apart[i], Math.Min(Math.Min(At(x + 1, y) + 3, At(x, y + 1) + 3), Math.Min(At(x + 1, y + 1) + 4, At(x - 1, y + 1) + 4)));
            }
        }

        return apart;
    }

    /// <summary>
    /// The pixels that stop light: every solid pixel at least <see cref="Reach"/> deep, and in rock thinner than that
    /// its middle line, the pixels no neighbour of which lies deeper.
    /// </summary>
    private static bool[] Stopping(int[] apart, int width, int height)
    {
        var stops = new bool[apart.Length];
        int deep = Reach * 3;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                int here = apart[i];
                if (here == 0)
                    continue;
                if (here >= deep)
                {
                    stops[i] = true;
                    continue;
                }

                stops[i] = (x == 0 || apart[i - 1] <= here) && (x == width - 1 || apart[i + 1] <= here)
                    && (y == 0 || apart[i - width] <= here) && (y == height - 1 || apart[i + width] <= here);
            }
        }

        return stops;
    }

    /// <summary>The stopping pixels as rectangles: runs along each row, joined down the rows where a run below has the same span.</summary>
    private static List<Rect2I> Joined(bool[] stops, int width, int height)
    {
        var done = new List<Rect2I>();
        // Those of the row above, by their left and right, still open to joining with one below.
        var open = new Dictionary<(int Left, int Right), Rect2I>();
        for (int y = 0; y < height; y++)
        {
            var stillOpen = new Dictionary<(int Left, int Right), Rect2I>();
            int x = 0;
            while (x < width)
            {
                if (!stops[y * width + x])
                {
                    x++;
                    continue;
                }

                int start = x;
                while (x < width && stops[y * width + x])
                    x++;
                (int, int) span = (start, x);
                stillOpen[span] = open.Remove(span, out Rect2I above)
                    ? new Rect2I(above.Position, above.Size.X, above.Size.Y + 1)
                    : new Rect2I(start, y, x - start, 1);
            }

            done.AddRange(open.Values);
            open = stillOpen;
        }

        done.AddRange(open.Values);
        return done;
    }

    /// <summary>
    /// An occluder over <paramref name="covered"/>, casting from all its edges, so what lies inside it is in shadow too.
    /// Its polygon is let go of here once the occluder holds it, so it is freed with the occluder.
    /// </summary>
    private void Cast(Rect2I covered)
    {
        Vector2 a = covered.Position, b = covered.End;
        using var polygon = new OccluderPolygon2D
        {
            Polygon = [a, new(b.X, a.Y), b, new(a.X, b.Y)],
            CullMode = OccluderPolygon2D.CullModeEnum.Disabled,
        };
        AddChild(new LightOccluder2D { Occluder = polygon });
    }
}
