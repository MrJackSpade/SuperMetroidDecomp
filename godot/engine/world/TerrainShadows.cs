using Godot;

namespace Engine.World;

/// <summary>
/// How light meets a room's solid terrain (the experiment of #3999), worked out from the terrain's solid pixels
/// (<see cref="Terrain.SolidPixels"/>), each tile's own shape, a slope's and a step's as much as a block's. Every solid
/// pixel's distance to the nearest open one is measured once, for how deep into rock each pixel lies
/// (<see cref="Depth"/>, over which the light on the rock fades to nothing <see cref="Reach"/> pixels in:
/// <see cref="TerrainLight"/>). Light is stopped two ways: by occluders over every pixel at least that deep, joined
/// along rows and down rows of the same span into rectangles, so it goes no further into rock than it is seen to; and
/// by the rock's outline, each run of edge between solid and open pixels an occluder that casts only on its far side,
/// so light that has gone into rock stops where it would come out again: nothing beyond a thin wall, a step or a
/// block's corner is lit (each light draws every occluder near it into its shadows every update). Its terrain makes it and has it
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

    /// <summary>The terrain whose solid pixels cast the shadows.</summary>
    internal Terrain? Of { get; set; }

    /// <summary>Which tiles were solid when it was last built, row by row; none before the first time.</summary>
    private bool[]? _built;

    /// <summary>Builds the depth and the outline again from the tiles as they are now, if which of them are solid has changed.</summary>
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
        bool[] solid = tiles.SolidPixels();
        int[] apart = Apart(solid, width, height);
        var depth = new byte[width * height];
        for (int i = 0; i < depth.Length; i++)
            depth[i] = (byte)Math.Round(Math.Clamp((apart[i] / 3f - 0.5f) / Reach, 0f, 1f) * 255);
        Depth = ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.R8, depth));
        foreach (Rect2I covered in Joined(Deep(apart), width, height))
            Cast(covered);
        foreach ((Vector2I from, Vector2I to) in Outline(solid, width, height))
            Cast(from, to);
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
    /// The rock's outline, as runs of the edges between solid and open pixels, each run running with the rock on its
    /// right as the screen shows it (down a left face, along a top face left to right): the side an edge faces is the
    /// open side. Edges at the room's own edges are none: past them is solid.
    /// </summary>
    private static List<(Vector2I From, Vector2I To)> Outline(bool[] solid, int width, int height)
    {
        var runs = new List<(Vector2I, Vector2I)>();
        bool At(int x, int y) => solid[y * width + x];
        // Along the rows: between the row above and the row below each line.
        for (int y = 1; y < height; y++)
        {
            int x = 0;
            while (x < width)
            {
                bool below = At(x, y);
                if (below == At(x, y - 1))
                {
                    x++;
                    continue;
                }

                int start = x;
                while (x < width && At(x, y) == below && At(x, y - 1) != below)
                    x++;
                // Rock below is a top face, run left to right; rock above, a bottom face, right to left.
                runs.Add(below ? (new Vector2I(start, y), new Vector2I(x, y)) : (new Vector2I(x, y), new Vector2I(start, y)));
            }
        }

        // Down the columns: between the column to the left and the column to the right of each line.
        for (int x = 1; x < width; x++)
        {
            int y = 0;
            while (y < height)
            {
                bool right = At(x, y);
                if (right == At(x - 1, y))
                {
                    y++;
                    continue;
                }

                int start = y;
                while (y < height && At(x, y) == right && At(x - 1, y) != right)
                    y++;
                // Rock to the right is a left face, run upward; rock to the left, a right face, downward.
                runs.Add(right ? (new Vector2I(x, y), new Vector2I(x, start)) : (new Vector2I(x, start), new Vector2I(x, y)));
            }
        }

        return runs;
    }

    /// <summary>The pixels at least <see cref="Reach"/> deep in rock, past which no light goes on.</summary>
    private static bool[] Deep(int[] apart)
    {
        var deep = new bool[apart.Length];
        for (int i = 0; i < apart.Length; i++)
            deep[i] = apart[i] >= Reach * 3;
        return deep;
    }

    /// <summary>The deep pixels as rectangles: runs along each row, joined down the rows where a run below has the same span.</summary>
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
    /// An occluder over <paramref name="covered"/>, rock at least <see cref="Reach"/> deep, casting from all its edges,
    /// so what lies inside it is in shadow too. Its polygon is let go of here once the occluder holds it, so it is freed
    /// with the occluder.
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

    /// <summary>
    /// An edge of the rock that casts a shadow only on its far side, away from the open side it faces: light falls into
    /// the rock (on which it fades within <see cref="Reach"/>) and stops where it would come out again, so nothing
    /// beyond a wall or a block's corner is lit, however thin. Its polygon is let go of here once the occluder holds it,
    /// so it is freed with the occluder.
    /// </summary>
    private void Cast(Vector2I from, Vector2I to)
    {
        using var polygon = new OccluderPolygon2D { Polygon = [from, to], Closed = false, CullMode = FarSide };
        AddChild(new LightOccluder2D { Occluder = polygon });
    }

    /// <summary>Which way an edge that casts only on its far side is culled, for an edge run with the rock on its right.</summary>
    internal const OccluderPolygon2D.CullModeEnum FarSide = OccluderPolygon2D.CullModeEnum.CounterClockwise;
}
