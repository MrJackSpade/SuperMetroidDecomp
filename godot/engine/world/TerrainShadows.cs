using Godot;

namespace Engine.World;

/// <summary>
/// How light meets a room's solid terrain (the experiment of #3999), worked out from the terrain's solid pixels
/// (<see cref="Terrain.SolidPixels"/>), each tile's own shape, a slope's and a step's as much as a block's. Every solid
/// pixel's distance to the nearest open one is measured once, for how deep into rock each pixel lies
/// (<see cref="Depth"/>, over which the light on the rock fades to nothing <see cref="Reach"/> pixels in:
/// <see cref="TerrainLight"/>). Light is stopped two ways: by the outline of the rock at least that deep, casting from
/// either side, so it goes no further into rock than it is seen to; and by the rock's own outline, casting only on its
/// far side, so light that has gone into rock stops where it would come out again: nothing beyond a thin wall, a step
/// or a block's corner is lit. Each outline is traced whole, a loop or, where it meets the room's edge, a line, and is
/// one occluder: a room has a few dozen, not thousands, as each occluder keeps buffers of its own on the graphics card
/// and each light draws every occluder near it into its shadows every update. Its terrain makes it and has it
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

    /// <summary>The room's solid pixels as light meets them when it was last built, row by row, and the room's width in pixels.</summary>
    private bool[]? _solid;
    private int _width;

    /// <summary>Whether it has been built: what light meets is known.</summary>
    internal bool IsBuilt => _solid is not null;

    /// <summary>
    /// Whether light meets rock at <paramref name="at"/>, a point on the canvas: the solid pixel of the room under it,
    /// as the shadows were last built and as they are turned now. Past the room's edges is rock.
    /// </summary>
    internal bool StopsLightAt(Vector2 at)
    {
        bool[] solid = _solid ?? throw new InvalidOperationException("The terrain's shadows are asked about light before they are built.");
        Vector2 local = ToLocal(at);
        int x = Mathf.FloorToInt(local.X), y = Mathf.FloorToInt(local.Y);
        return x < 0 || y < 0 || x >= _width || y >= solid.Length / _width || solid[y * _width + x];
    }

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
        (_solid, _width) = (solid, width);
        int[] apart = Apart(solid, width, height);
        var depth = new byte[width * height];
        for (int i = 0; i < depth.Length; i++)
            depth[i] = (byte)Math.Round(Math.Clamp((apart[i] / 3f - 0.5f) / Reach, 0f, 1f) * 255);
        Depth = ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.R8, depth));
        // Rock at least so deep stops light from going on through it, from either side; the rock's outline stops what
        // has gone into the rock where it would come out again.
        bool[] deep = [.. apart.Select(distance => distance >= Reach * 3)];
        foreach ((Vector2[] points, bool closed) in Contours(deep, width, height))
            Cast(points, closed, OccluderPolygon2D.CullModeEnum.Disabled);
        foreach ((Vector2[] points, bool closed) in Contours(solid, width, height))
            Cast(points, closed, FarSide);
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
    /// The outlines of the pixels <paramref name="inside"/> marks, each traced whole and running with the marked pixels
    /// on its right as the screen shows it (down a left face, along a top face left to right), so the side an edge faces
    /// is the unmarked side; its corners only, straight runs between them. Past the room's edges counts as marked, so an
    /// outline that meets the room's edge is a line from that edge to it again, and one that does not is a loop.
    /// </summary>
    private static List<(Vector2[] Points, bool Closed)> Contours(bool[] inside, int width, int height)
    {
        bool In(int x, int y) => x < 0 || y < 0 || x >= width || y >= height || inside[y * width + x];

        // Every edge between a marked pixel and an unmarked one, from the corner it starts at to the one it ends at.
        int stride = width + 1;
        int Corner(int x, int y) => y * stride + x;
        var leaving = new Dictionary<int, List<int>>();
        var arriving = new HashSet<int>();
        void Edge(int fromX, int fromY, int toX, int toY)
        {
            int from = Corner(fromX, fromY), to = Corner(toX, toY);
            if (!leaving.TryGetValue(from, out List<int>? ends))
                leaving[from] = ends = [];
            ends.Add(to);
            arriving.Add(to);
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!inside[y * width + x])
                    continue;
                if (!In(x, y - 1))
                    Edge(x, y, x + 1, y);
                if (!In(x + 1, y))
                    Edge(x + 1, y, x + 1, y + 1);
                if (!In(x, y + 1))
                    Edge(x + 1, y + 1, x, y + 1);
                if (!In(x - 1, y))
                    Edge(x, y + 1, x, y);
            }
        }

        // Lines first, from the corners nothing arrives at (the room's edge), then the loops that are left.
        var contours = new List<(Vector2[], bool)>();
        foreach (int start in leaving.Keys.Where(corner => !arriving.Contains(corner)).ToList())
        {
            while (leaving.ContainsKey(start))
                contours.Add((Trace(start, leaving, stride), false));
        }

        while (leaving.Count > 0)
        {
            // A loop comes back to where it began: its last corner is its first.
            Vector2[] loop = Trace(leaving.Keys.First(), leaving, stride);
            contours.Add((loop[..^1], true));
        }
        return contours;
    }

    /// <summary>
    /// Follows edges from <paramref name="start"/>, taking each from <paramref name="leaving"/> as it goes, until none
    /// leaves the corner reached; the corners where its way turns, the first and last among them.
    /// </summary>
    private static Vector2[] Trace(int start, Dictionary<int, List<int>> leaving, int stride)
    {
        Vector2 At(int corner) => new(corner % stride, corner / stride);
        var points = new List<Vector2> { At(start) };
        int here = start;
        while (leaving.TryGetValue(here, out List<int>? ends))
        {
            int next = ends[^1];
            ends.RemoveAt(ends.Count - 1);
            if (ends.Count == 0)
                leaving.Remove(here);

            // A corner the way goes straight on through is no corner of the outline.
            Vector2 to = At(next);
            if (points.Count >= 2 && (points[^1] - points[^2]).Normalized() == (to - points[^1]).Normalized())
                points[^1] = to;
            else
                points.Add(to);
            here = next;
        }

        return [.. points];
    }

    /// <summary>
    /// An occluder along <paramref name="points"/>, a loop where <paramref name="closed"/>, casting as
    /// <paramref name="cull"/> says. Its polygon is let go of here once the occluder holds it, so it is freed with the
    /// occluder.
    /// </summary>
    private void Cast(Vector2[] points, bool closed, OccluderPolygon2D.CullModeEnum cull)
    {
        // A loop is cast as a line that comes back to its first corner: this renderer casts a closed polygon's edges
        // otherwise than a line's, and a closed loop of the rock's outline shadowed the very faces it should light.
        Vector2[] line = closed ? [.. points, points[0]] : points;
        using var polygon = new OccluderPolygon2D { Polygon = line, Closed = false, CullMode = cull };
        AddChild(new LightOccluder2D { Occluder = polygon });
    }

    /// <summary>
    /// Which way an outline that casts only on its far side is culled, for an outline run with the rock on its right: the
    /// light falls on the rock and stops behind it.
    /// </summary>
    internal const OccluderPolygon2D.CullModeEnum FarSide = OccluderPolygon2D.CullModeEnum.CounterClockwise;
}
