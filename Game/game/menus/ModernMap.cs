using System.Globalization;
using System.Text;
using Godot;

namespace Game.Menus;

/// <summary>
/// The areas of Zebes as the cartridge's own map of them stands, cell for cell
/// and in its colours, drawn as plain shapes at the display's own resolution. One area is lit, and the rest are dark.
/// Its cells and their colours are data (<see cref="ModernMapData"/>).
/// </summary>
internal sealed class ModernMap
{
    /// <summary>The part of the cartridge's picture the areas fill, in its pixels.</summary>
    public Rect2 Box { get; }

    /// <summary>What every corner of a cell stands on a multiple of, in the picture's pixels: a whole number of the display's make its edges sharp.</summary>
    private const int Step = 4;

    /// <summary>A cell's colours: its top, and its left, front and right sides; and how many times its area's light it has while it is not lit.</summary>
    private readonly record struct Paint(string Top, string Left, string Front, string Right, float Unlit);

    /// <summary>The middle of a cell's top, and how far down its sides go.</summary>
    private readonly record struct Cell(Paint Paint, int X, int Y, int Deep);

    /// <summary>An area: its cells, and how light it is while another is lit, those deeper down the darker.</summary>
    private sealed record Area(Paint Paint, float Light, Cell[] Cells);

    private readonly Dictionary<string, Area> _areas;

    /// <summary>The colours of a mark that is not lit, and of one of a saved game that is nowhere.</summary>
    private readonly Paint _unlitMark, _nowhereMark;

    private static readonly Dictionary<(string Of, int Deep, int Each), Texture2D> Made = [];

    /// <summary>Every cell with the area it is of: those in front over those behind, a tall one over the one it stands before.</summary>
    private readonly (string Area, Cell Cell)[] _drawn;

    /// <summary>The map <paramref name="data"/> gives.</summary>
    public ModernMap(ModernMapData data)
    {
        Box = new Rect2(data.Box.Left, data.Box.Top, data.Box.Right - data.Box.Left, data.Box.Bottom - data.Box.Top);
        Dictionary<string, Paint> paints = data.Paints.ToDictionary(paint => paint.Key,
            paint => new Paint(paint.Value.Top, paint.Value.Left, paint.Value.Front, paint.Value.Right, (float)paint.Value.Unlit));
        (_unlitMark, _nowhereMark) = (paints[data.UnlitMark], paints[data.NowhereMark]);
        _spread = data.Spread;
        _areas = data.Areas.ToDictionary(area => area.Area,
            area => new Area(paints[area.Paint], (float)area.Light, [.. area.Cells.Select(cell => new Cell(paints[cell.Paint], cell.X, cell.Y, cell.Deep))]));
        _drawn = [.. data.Areas.SelectMany(area => _areas[area.Area].Cells.Select(cell => (Area: area.Area, Cell: cell)))
            .OrderBy(each => each.Cell.Y + each.Cell.Deep + (each.Cell.Deep > 8 ? 1 : 0)).ThenBy(each => each.Cell.Y)];
    }

    /// <summary>How much of an area's lighting goes by before the last of its cells begins.</summary>
    private readonly float _spread;

    /// <summary>
    /// The map in <paramref name="place"/>, each area as far lit as <paramref name="lights"/> says, and not at all where it
    /// says nothing: its cells light one after another from the left, each rising as it does and settling again; all
    /// together where they stand if <paramref name="still"/>.
    /// </summary>
    public void Draw(CanvasItem on, Rect2 place, IReadOnlyDictionary<string, float> lights, bool still)
    {
        int each = EachOf(on, place, Box.Size.X);
        Transform2D display = ToPixels(on), back = display.AffineInverse();
        Vector2 from = display * Sharp(on, place, Box.Size).Position;
        foreach ((string name, Cell cell) in _drawn)
        {
            Area area = _areas[name];
            void Put(Paint paint, float up, float shown) => on.DrawTextureRect(Picture(paint, cell.Deep, each),
                back * new Rect2(from + new Vector2(cell.X - 12 - Box.Position.X, cell.Y - 8 - Box.Position.Y) / Step * each - new Vector2(0, up), new Vector2(24, 16 + cell.Deep) / Step * each),
                tile: false, new Color(1, 1, 1, shown));

            int left = area.Cells.Min(other => other.X), right = area.Cells.Max(other => other.X);
            float after = right > left && !still ? (cell.X - left) / (float)(right - left) * _spread : 0, taken = still ? 1 : 1 - _spread;
            float lit = Math.Clamp((lights.GetValueOrDefault(name) - after) / taken, 0, 1);
            if (lit < 1)
                Put(Unlit(area.Light * cell.Paint.Unlit), 0, 1);
            if (lit <= 0)
                continue;
            // Its foot stays where it stands, so that it grows rather than leaves the ground.
            float up = still ? 0 : MathF.Round(MathF.Sin(lit * MathF.PI) * each * 0.9f);
            Put(cell.Paint, 0, lit);
            if (up > 0)
                Put(cell.Paint, up, lit);
        }
    }

    /// <summary>One cell of <paramref name="area"/>'s, as a mark: dark where it is not <paramref name="lit"/>, plain for a saved game that is nowhere.</summary>
    public void DrawMark(CanvasItem on, Rect2 place, string? area, bool lit, float shown) =>
        DrawCell(on, place, !lit ? _unlitMark : area is not null && _areas.TryGetValue(area, out Area? found) ? found.Paint : _nowhereMark, shown);

    private static void DrawCell(CanvasItem on, Rect2 place, Paint paint, float shown)
    {
        var size = new Vector2(24, 24);
        on.DrawTextureRect(Picture(paint, 8, EachOf(on, place, size.X)), Sharp(on, place, size), tile: false, new Color(1, 1, 1, shown));
    }

    /// <summary>A cell's picture, a <see cref="Step"/> of it <paramref name="each"/> pixels.</summary>
    private static Texture2D Picture(Paint paint, int deep, int each)
    {
        if (Made.TryGetValue((paint.Top, deep, each), out Texture2D? made))
            return made;
        var shapes = new StringBuilder();
        Shape(shapes, new Cell(paint, 12, 8, deep), paint, each);
        var image = new Image();
        image.LoadSvgFromString($"<svg xmlns='http://www.w3.org/2000/svg' width='{24 / Step * each}' height='{(16 + deep) / Step * each}' viewBox='0 0 24 {16 + deep}'>{shapes}</svg>");
        return Made[(paint.Top, deep, each)] = ImageTexture.CreateFromImage(image);
    }

    /// <summary>From where <paramref name="on"/> draws to the display's own pixels, through how far its picture is stretched.</summary>
    public static Transform2D ToPixels(CanvasItem on) => on.GetViewport().GetFinalTransform() * on.GetGlobalTransformWithCanvas();

    /// <summary>How many of the display's pixels a <see cref="Step"/> takes in <paramref name="place"/>.</summary>
    private static int EachOf(CanvasItem on, Rect2 place, float wide) => Math.Max(1, Mathf.RoundToInt(place.Size.X * ToPixels(on).X.Length() * Step / wide));

    /// <summary>
    /// <paramref name="place"/> as near as a picture of <paramref name="size"/> stands in it on whole pixels of the
    /// display, one of its own to each.
    /// </summary>
    private static Rect2 Sharp(CanvasItem on, Rect2 place, Vector2 size)
    {
        Transform2D display = ToPixels(on);
        Vector2 pixels = size / Step * EachOf(on, place, size.X);
        return display.AffineInverse() * new Rect2((display * place.GetCenter() - pixels / 2).Round(), pixels);
    }

    private static Paint Unlit(float light)
    {
        string Shade(float side) => string.Create(CultureInfo.InvariantCulture, $"rgb({(int)(150 * light * side)},{(int)(135 * light * side)},{(int)(168 * light * side)})");
        return new(Shade(1), Shade(0.78f), Shade(0.55f), Shade(0.38f), 1);
    }

    private static void Shape(StringBuilder on, Cell cell, Paint paint, int each)
    {
        (int x, int y, int deep) = (cell.X, cell.Y, cell.Deep);
        void Fill(FormattableString points, string colour) => on.Append($"<path d='M{points.ToString(CultureInfo.InvariantCulture)}Z' fill='{colour}'/>");
        // The whole of it first, so that nothing behind shows where two of its sides meet.
        Fill($"{x - 12} {y}L{x - 4} {y - 8}H{x + 4}L{x + 12} {y}V{y + deep}L{x + 4} {y + 8 + deep}H{x - 4}L{x - 12} {y + deep}", paint.Left);
        Fill($"{x - 4} {y + 8}H{x + 4}V{y + 8 + deep}H{x - 4}", paint.Front);
        Fill($"{x + 12} {y}L{x + 4} {y + 8}V{y + 8 + deep}L{x + 12} {y + deep}", paint.Right);
        Fill($"{x - 12} {y}L{x - 4} {y - 8}H{x + 4}L{x + 12} {y}L{x + 4} {y + 8}H{x - 4}", paint.Left);
        // Its top stands in a line of whole pixels.
        float line = Math.Max(1, MathF.Round(each * 0.1f)) * Step / each, end = 12 - line * 1.414f, flat = 4 - line * 0.414f;
        Fill($"{x - end} {y}L{x - flat} {y - 8 + line}H{x + flat}L{x + end} {y}L{x + flat} {y + 8 - line}H{x - flat}", paint.Top);
    }
}
