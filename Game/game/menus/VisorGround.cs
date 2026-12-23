using Godot;

namespace Game.Menus;

/// <summary>
/// The ground the areas' maps lie in on the planet of the map of a saved game in the style of the HUD (<see cref="VisorSaveMap"/>), built as the cartridge's planet is:
/// columns of six sides seen from a little above, one wherever a map has a cell. Each has its area's colour, the area saved
/// in brighter, until the maps' light gets to it (<see cref="Light"/>), and is then only lines about them. It follows from
/// the maps, so it fits them however the world is laid.
/// </summary>
public partial class VisorGround : Node2D
{
    /// <summary>How far a column's corners lie from its middle and how far its sides go down, in cells; and how flat it is seen.</summary>
    private const float Across = 3.4f, Deep = 1.6f, Flat = 0.62f;

    /// <summary>How far the light goes on while a column turns from its colour to lines, in cells.</summary>
    private const float Turning = 12;

    /// <summary>Its columns, those of the area saved in last.</summary>
    private readonly List<Column> _columns = [];

    /// <summary>The colour of its lines once lit.</summary>
    private readonly Color _lines;

    /// <summary>How far the light goes on while a column turns, in pixels.</summary>
    private readonly float _turning;

    /// <summary>How far the light has got from the place saved at, in pixels; less than nought before there is any.</summary>
    private float _reach = -1;

    /// <summary>What it covers.</summary>
    public Rect2 Reaches { get; }

    /// <summary>How far the light has to go for all of it to have turned.</summary>
    public float Furthest { get; }

    /// <summary>
    /// The ground of maps that have the cells <paramref name="taken"/>, <paramref name="cell"/> pixels each, each of an area
    /// with its own of <paramref name="colours"/>, <paramref name="saved"/> being the one saved in, at <paramref name="from"/>;
    /// in lines of <paramref name="lines"/> once lit.
    /// </summary>
    public VisorGround(IReadOnlyList<(Vector2I Cell, string Area)> taken, string saved, IReadOnlyDictionary<string, Color> colours, Vector2 from, int cell, Color lines)
    {
        ArgumentNullException.ThrowIfNull(taken);
        ArgumentNullException.ThrowIfNull(colours);
        (_lines, _turning) = (lines, Turning * cell);
        float reach = Across * cell, across = 1.5f * reach, down = Mathf.Sqrt(3) * reach * Flat;
        var land = new Dictionary<Vector2I, string>();
        foreach ((Vector2I place, string area) in taken)
        {
            Vector2 middle = ((Vector2)place + new Vector2(0.5f, 0.5f)) * cell;
            int near = Mathf.RoundToInt(middle.X / across);
            Vector2I column = new[] { near - 1, near, near + 1 }
                .Select(x => new Vector2I(x, Mathf.RoundToInt(middle.Y / down - Odd(x))))
                .MinBy(each => ((Middle(each) - middle) / new Vector2(1, Flat)).LengthSquared());
            if (area == saved || !land.ContainsKey(column))
                land[column] = area;
        }

        var deep = new Vector2(0, Deep * cell);
        foreach ((Vector2I column, string area) in land)
        {
            Vector2[] top = [.. Enumerable.Range(0, 6).Select(corner => Middle(column) + Vector2.FromAngle(corner * Mathf.Pi / 3) * reach * new Vector2(1, Flat))];
            var edges = new List<(Vector2 From, Vector2 To)>();
            var sides = new List<Vector2[]>();
            for (int side = 0; side < 6; side++)
            {
                // Its sides go from its right, on downwards. A side two columns share is drawn once, by that of the area saved in.
                (Vector2 one, Vector2 other) = (top[side], top[(side + 1) % 6]);
                bool here = area == saved, shared = land.TryGetValue(Beside(column, side), out string? beside);
                if (!shared || (here && beside != saved) || (here == (beside == saved) && side < 3))
                    edges.Add((one, other));
                if (shared || side > 2)
                    continue;
                edges.AddRange([(one, one + deep), (other, other + deep), (one + deep, other + deep)]);
                sides.Add([one, other, other + deep, one + deep]);
            }

            _columns.Add(new Column(top, sides, edges, colours[area], area == saved, Middle(column).DistanceTo(from)));
        }

        // Those of the area saved in lie over the others, whose sides go down behind them.
        _columns = [.. _columns.OrderBy(column => column.Here)];
        Furthest = _columns.Max(column => column.Away) + _turning;
        Vector2[] ends = [.. _columns.SelectMany(column => column.Edges.SelectMany(edge => new[] { edge.From, edge.To }))];
        Vector2 least = ends.Aggregate((one, other) => one.Min(other));
        Reaches = new Rect2(least, ends.Aggregate((one, other) => one.Max(other)) - least);

        static float Odd(int x) => (x & 1) * 0.5f;
        Vector2 Middle(Vector2I column) => new(column.X * across, (column.Y + Odd(column.X)) * down);
    }

    /// <summary>Has the maps' light be <paramref name="reach"/> pixels from the place saved at; less than nought before there is any.</summary>
    public void Light(float reach)
    {
        if (_reach == reach)
            return;
        _reach = reach;
        QueueRedraw();
    }

    /// <summary>The column that shares side <paramref name="side"/> of <paramref name="column"/>: down to its right, below it, and on around.</summary>
    private static Vector2I Beside(Vector2I column, int side)
    {
        int odd = column.X & 1;
        return column + side switch
        {
            0 => new Vector2I(1, odd), 1 => new Vector2I(0, 1), 2 => new Vector2I(-1, odd),
            3 => new Vector2I(-1, odd - 1), 4 => new Vector2I(0, -1), _ => new Vector2I(1, odd - 1),
        };
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (Column column in _columns)
        {
            float coloured = 1 - Turned(column), bright = column.Here ? 1 : 0.5f;
            if (coloured > 0)
            {
                DrawColoredPolygon(column.Top, Dimmed(column.Colour, 0.42f * bright * coloured));
                foreach (Vector2[] side in column.Sides)
                    DrawColoredPolygon(side, Dimmed(column.Colour, 0.2f * bright * coloured));
            }
        }

        foreach (Column column in _columns)
        {
            Color edge = Dimmed(column.Colour, column.Here ? 1 : 0.5f).Lerp(Dimmed(_lines, column.Here ? 0.46f : 0.2f), Turned(column));
            foreach ((Vector2 from, Vector2 to) in column.Edges)
                DrawLine(from, to, edge, 1);
        }

        static Color Dimmed(Color colour, float by) => new(colour.R * by, colour.G * by, colour.B * by);
        float Turned(Column column) => _reach < 0 ? 0 : Mathf.Clamp((_reach - column.Away) / _turning, 0, 1);
    }

    /// <summary>A column: its top, those of its sides that show, the edges it draws, its area's colour, whether that is the one saved in, and how far it lies from the place saved at.</summary>
    private sealed record Column(Vector2[] Top, List<Vector2[]> Sides, List<(Vector2 From, Vector2 To)> Edges, Color Colour, bool Here, float Away);
}
