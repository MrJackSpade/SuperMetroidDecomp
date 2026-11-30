using Godot;

namespace Engine.World;

/// <summary>
/// The shadows a room's solid terrain casts (the experiment of #3999). Every solid tile on the terrain's surface (one
/// beside a tile that is not solid) is covered by an occluder, set back <see cref="Reach"/> pixels from each of its
/// sides that face the open, so a light falling on the surface lights only a thin skin of it, softened by the light's
/// own filtering, and the ground behind stays dark; every block throws its shadow behind it. The occluders of tiles
/// side by side are joined into one, along a row and then down rows of the same span, so a floor, a ceiling or a wall
/// is a few long occluders rather than one a tile: each light draws every occluder near it into its shadows every
/// update. Its terrain makes it and has it follow its tiles; it is built again only when which tiles cast shadows
/// changes. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainShadows : Node2D
{
    /// <summary>How deep into a lit surface the light reaches before the shadow, in pixels.</summary>
    public const int Reach = 3;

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

                int left = column * size + (Solid(row, column - 1) ? 0 : Reach);
                int right = (column + 1) * size - (Solid(row, column + 1) ? 0 : Reach);
                int top = row * size + (Solid(row - 1, column) ? 0 : Reach);
                int bottom = (row + 1) * size - (Solid(row + 1, column) ? 0 : Reach);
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
