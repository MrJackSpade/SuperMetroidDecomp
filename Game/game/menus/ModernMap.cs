using System.Globalization;
using System.Text;
using Godot;

namespace Game.Menus;

/// <summary>
/// The areas of Zebes as the cartridge's own map of them stands, cell for cell
/// and in its colours, drawn as plain shapes at the display's own resolution. One area is lit, and the rest are dark.
/// </summary>
internal static class ModernMap
{
    /// <summary>The part of the cartridge's picture the areas fill, in its pixels.</summary>
    public static readonly Rect2 Box = new(16, 24, 216, 184);

    /// <summary>What every corner of a cell stands on a multiple of, in the picture's pixels: a whole number of the display's make its edges sharp.</summary>
    private const int Step = 4;

    /// <summary>A cell's colours: its top, and its left, front and right sides.</summary>
    private readonly record struct Paint(string Top, string Left, string Front, string Right);

    private static readonly Paint
        Yellow = new("#dece00", "#b5a500", "#847b00", "#5a5200"), Orange = new("#de7300", "#b56300", "#845200", "#5a3900"),
        Green = new("#8cef10", "#6bc610", "#4a9c08", "#216b08"), Red = new("#c81408", "#8c0c08", "#5a0400", "#360000"),
        Blue = new("#1c35e0", "#1020a8", "#0a1478", "#060a48"), Cyan = new("#00e4ec", "#00a8f0", "#0056f0", "#0418d0"),
        Teal = new("#00a5a5", "#008c8c", "#007272", "#005050"), Purple = new("#bd00ce", "#94009c", "#6b0073", "#390042"),
        Dark = new("#57505c", "#443e48", "#302b34", "#221e26"), Bone = new("#f8f5f1", "#cac1b9", "#9d928a", "#6b625c");

    /// <summary>The middle of a cell's top, and how far down its sides go.</summary>
    private readonly record struct Cell(Paint Paint, int X, int Y, int Deep = 8);

    /// <summary>An area: its cells, and how light it is while another is lit, those deeper down the darker.</summary>
    private sealed record Area(Paint Paint, float Light, Cell[] Cells);

    private static readonly Dictionary<string, Area> Areas = new()
    {
        [Data.Areas.Crateria] = new(Yellow, 0.42f,
        [
            new(Yellow, 60, 32), new(Yellow, 44, 40), new(Yellow, 140, 40), new(Yellow, 140, 56), new(Yellow, 124, 64), new(Yellow, 108, 72), new(Yellow, 92, 64),
            new(Yellow, 92, 72, 24), new(Yellow, 76, 72, 16), new(Orange, 60, 56), new(Orange, 44, 64), new(Orange, 60, 72), new(Orange, 76, 64), new(Orange, 92, 56),
            new(Orange, 108, 64), new(Orange, 124, 56), new(Orange, 156, 40), new(Orange, 156, 56), new(Orange, 156, 72), new(Orange, 140, 80), new(Orange, 124, 88),
            new(Orange, 108, 96), new(Orange, 156, 88),
        ]),
        [Data.Areas.WreckedShip] = new(Cyan, 0.38f,
        [
            new(Cyan, 188, 48), new(Cyan, 172, 56), new(Cyan, 188, 64), new(Cyan, 172, 72), new(Cyan, 188, 80), new(Cyan, 172, 88), new(Cyan, 188, 96), new(Cyan, 172, 104),
            new(Cyan, 204, 88), new(Cyan, 220, 64), new(Cyan, 220, 80), new(Teal, 204, 56, 16),
        ]),
        [Data.Areas.Brinstar] = new(Green, 0.38f,
        [
            new(Green, 28, 96), new(Green, 44, 104), new(Green, 44, 120), new(Green, 60, 128), new(Green, 76, 120), new(Green, 92, 128), new(Green, 44, 136),
            new(Green, 76, 136, 16), new(Green, 108, 144),
        ]),
        [Data.Areas.Tourian] = new(Purple, 0.38f, [new(Purple, 132, 120)]),
        [Data.Areas.Norfair] = new(Red, 0.33f,
        [
            new(Red, 92, 168), new(Red, 124, 168), new(Red, 76, 176), new(Red, 108, 176), new(Red, 60, 184), new(Red, 92, 184), new(Red, 124, 184), new(Red, 76, 192),
            new(Red, 108, 192), new(Red, 140, 192),
        ]),
        [Data.Areas.Maridia] = new(Blue, 0.33f,
        [
            new(Blue, 196, 128), new(Blue, 180, 136), new(Blue, 212, 136), new(Blue, 196, 144), new(Blue, 180, 152), new(Blue, 212, 152, 24), new(Blue, 148, 152),
            new(Blue, 164, 160), new(Blue, 196, 160), new(Blue, 180, 168), new(Blue, 164, 176, 16),
        ]),
    };

    private static readonly Dictionary<(string Of, int Deep, int Each), Texture2D> Made = [];

    /// <summary>Every cell with the area it is of: those in front over those behind, a tall one over the one it stands before.</summary>
    private static readonly (string Area, Cell Cell)[] Drawn = [.. Areas.SelectMany(area => area.Value.Cells.Select(cell => (Area: area.Key, Cell: cell)))
        .OrderBy(each => each.Cell.Y + each.Cell.Deep + (each.Cell.Deep > 8 ? 1 : 0)).ThenBy(each => each.Cell.Y)];

    /// <summary>How much of an area's lighting goes by before the last of its cells begins.</summary>
    private const float Spread = 0.55f;

    /// <summary>
    /// The map in <paramref name="place"/>, each area as far lit as <paramref name="lights"/> says, and not at all where it
    /// says nothing: its cells light one after another from the left, each rising as it does and settling again; all
    /// together where they stand if <paramref name="still"/>.
    /// </summary>
    public static void Draw(CanvasItem on, Rect2 place, IReadOnlyDictionary<string, float> lights, bool still)
    {
        int each = EachOf(on, place, Box.Size.X);
        Transform2D display = ToPixels(on), back = display.AffineInverse();
        Vector2 from = display * Sharp(on, place, Box.Size).Position;
        foreach ((string name, Cell cell) in Drawn)
        {
            Area area = Areas[name];
            void Put(Paint paint, float up, float shown) => on.DrawTextureRect(Picture(paint, cell.Deep, each),
                back * new Rect2(from + new Vector2(cell.X - 12 - Box.Position.X, cell.Y - 8 - Box.Position.Y) / Step * each - new Vector2(0, up), new Vector2(24, 16 + cell.Deep) / Step * each),
                tile: false, new Color(1, 1, 1, shown));

            int left = area.Cells.Min(other => other.X), right = area.Cells.Max(other => other.X);
            float after = right > left && !still ? (cell.X - left) / (float)(right - left) * Spread : 0, taken = still ? 1 : 1 - Spread;
            float lit = Math.Clamp((lights.GetValueOrDefault(name) - after) / taken, 0, 1);
            if (lit < 1)
                Put(Unlit(area.Light * (cell.Paint == Yellow || cell.Paint == Teal ? 1.18f : 1)), 0, 1);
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
    public static void DrawMark(CanvasItem on, Rect2 place, string? area, bool lit, float shown) =>
        DrawCell(on, place, !lit ? Dark : area is not null && Areas.TryGetValue(area, out Area? found) ? found.Paint : Bone, shown);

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
        return new(Shade(1), Shade(0.78f), Shade(0.55f), Shade(0.38f));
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
