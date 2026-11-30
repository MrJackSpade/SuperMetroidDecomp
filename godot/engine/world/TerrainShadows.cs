using Godot;

namespace Engine.World;

/// <summary>
/// The shadows a room's solid terrain casts (the experiment of #3999). Every solid tile on the terrain's surface (one
/// beside a tile that is not solid) is covered by an occluder, set back <see cref="Reach"/> pixels from each of its
/// sides that face the open, so a light falling on the surface reaches only a skin of it, over which the light on the
/// rock fades (<see cref="Depth"/>, <see cref="TerrainLight"/>), and the ground behind stays dark; every block throws
/// its shadow behind it. The occluders of tiles
/// side by side are joined into one, along a row and then down rows of the same span, so a floor, a ceiling or a wall
/// is a few long occluders rather than one a tile: each light draws every occluder near it into its shadows every
/// update. Its terrain makes it and has it follow its tiles; it is built again only when which tiles cast shadows
/// changes. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainShadows : Node2D
{
    /// <summary>
    /// How deep into rock light reaches, in pixels: the occluders stand this far back from open faces, and the light
    /// on the rock (<see cref="TerrainLight"/>) fades to nothing over it.
    /// </summary>
    public const int Reach = 8;

    /// <summary>
    /// How deep into rock each of the room's pixels lies, as a share of <see cref="Reach"/> (none in the open, all of
    /// it from <see cref="Reach"/> in), one texel a pixel; built with the occluders.
    /// </summary>
    public ImageTexture? Depth { get; private set; }

    /// <summary>The terrain whose solid tiles cast the shadows.</summary>
    internal Terrain? Of { get; set; }

    /// <summary>Which tiles cast shadows when the occluders were last built, row by row; none before the first time.</summary>
    private bool[]? _built;

    /// <summary>Builds the occluders again from the tiles as they are now, if which of them cast shadows has changed.</summary>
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

        foreach (Rect2I covered in Joined(tiles, casts))
            Cast(covered);
        Depth = DepthOf(tiles, casts);
    }

    /// <summary>
    /// How deep into rock each pixel lies: none in an open tile, all of it in a solid tile with no open tile beside it,
    /// and in a solid tile on the surface its nearness to the open tiles about it, corners included.
    /// </summary>
    private static ImageTexture DepthOf(Terrain tiles, bool[] casts)
    {
        int size = tiles.TileSize, width = tiles.Columns * size, height = tiles.Rows * size;
        bool Solid(int r, int c) => r < 0 || c < 0 || r >= tiles.Rows || c >= tiles.Columns || casts[r * tiles.Columns + c];
        var depth = new byte[width * height];
        var open = new List<Rect2>();
        for (int row = 0; row < tiles.Rows; row++)
        {
            for (int column = 0; column < tiles.Columns; column++)
            {
                if (!Solid(row, column))
                    continue;
                open.Clear();
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (!Solid(row + dr, column + dc))
                            open.Add(new Rect2((column + dc) * size, (row + dr) * size, size, size));
                    }
                }

                for (int y = row * size; y < (row + 1) * size; y++)
                {
                    for (int x = column * size; x < (column + 1) * size; x++)
                    {
                        float nearest = Reach;
                        var middle = new Vector2(x + 0.5f, y + 0.5f);
                        foreach (Rect2 rect in open)
                        {
                            float across = Math.Max(0, Math.Max(rect.Position.X - middle.X, middle.X - rect.End.X));
                            float down = Math.Max(0, Math.Max(rect.Position.Y - middle.Y, middle.Y - rect.End.Y));
                            nearest = Math.Min(nearest, new Vector2(across, down).Length());
                        }

                        depth[y * width + x] = (byte)Math.Round(nearest / Reach * 255);
                    }
                }
            }
        }

        return ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.R8, depth));
    }

    /// <summary>
    /// The occluders' rectangles: each surface tile's, set back from its open sides, joined with the next along its row
    /// where the two meet edge to edge with the same top and bottom, then down the rows where a rectangle below has the
    /// same sides and meets it.
    /// </summary>
    private static List<Rect2I> Joined(Terrain tiles, bool[] casts)
    {
        int size = tiles.TileSize;
        bool Solid(int r, int c) => r < 0 || c < 0 || r >= tiles.Rows || c >= tiles.Columns || casts[r * tiles.Columns + c];
        var done = new List<Rect2I>();
        // Those of the row above, by their left and right, still open to joining with one below.
        var open = new Dictionary<(int Left, int Right), Rect2I>();
        for (int row = 0; row < tiles.Rows; row++)
        {
            var inRow = new List<Rect2I>();
            Rect2I? running = null;
            for (int column = 0; column < tiles.Columns; column++)
            {
                bool surface = Solid(row, column) && !(Solid(row - 1, column) && Solid(row + 1, column) && Solid(row, column - 1) && Solid(row, column + 1));
                if (!surface)
                {
                    if (running is { } ended)
                        inRow.Add(ended);
                    running = null;
                    continue;
                }

                // Set back from each open side; a tile open on both opposite sides keeps a sliver at its middle, so a wall
                // a tile thick still stops light.
                int across = Solid(row, column - 1) || Solid(row, column + 1) ? Reach : Math.Min(Reach, size / 2 - 1);
                int down = Solid(row - 1, column) || Solid(row + 1, column) ? Reach : Math.Min(Reach, size / 2 - 1);
                int left = column * size + (Solid(row, column - 1) ? 0 : across);
                int right = (column + 1) * size - (Solid(row, column + 1) ? 0 : across);
                int top = row * size + (Solid(row - 1, column) ? 0 : down);
                int bottom = (row + 1) * size - (Solid(row + 1, column) ? 0 : down);
                var tile = new Rect2I(left, top, right - left, bottom - top);
                if (running is { } run && run.End.X == tile.Position.X && run.Position.Y == tile.Position.Y && run.End.Y == tile.End.Y)
                    running = new Rect2I(run.Position, tile.End.X - run.Position.X, run.Size.Y);
                else
                {
                    if (running is { } ended)
                        inRow.Add(ended);
                    running = tile;
                }
            }

            if (running is { } last)
                inRow.Add(last);

            var stillOpen = new Dictionary<(int Left, int Right), Rect2I>();
            foreach (Rect2I rect in inRow)
            {
                (int, int) span = (rect.Position.X, rect.End.X);
                if (open.Remove(span, out Rect2I above))
                {
                    if (above.End.Y == rect.Position.Y)
                    {
                        stillOpen[span] = new Rect2I(above.Position, above.Size.X, rect.End.Y - above.Position.Y);
                        continue;
                    }

                    done.Add(above);
                }

                stillOpen[span] = rect;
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
