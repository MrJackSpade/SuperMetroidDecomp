using Engine.World.Effects;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <content>
/// What is read of a shot's picture: its pixels, its colours smoothed, its pieces and how they lie.
/// </content>
public static partial class ShotModel
{
    /// <summary>
    /// A picture's pixels, read once (four bytes a pixel), each as Godot reads a pixel's colour, and which of them are
    /// opaque: the picture is read here, not a pixel at a time across to Godot.
    /// </summary>
    private sealed class Pixels
    {
        /// <summary>How many pixels across the picture is.</summary>
        public int Width { get; }

        /// <summary>How many pixels down it is.</summary>
        public int Height { get; }

        /// <summary>Each pixel's colour, row by row.</summary>
        private readonly Color[] _colours;

        /// <summary>Whether each pixel is opaque, at least half, row by row.</summary>
        private readonly bool[] _opaque;

        /// <summary>Reads a picture's pixels.</summary>
        /// <param name="picture">The shot's picture, which is read once here and not kept.</param>
        /// <exception cref="ArgumentException">The picture is compressed, or not four bytes to a pixel.</exception>
        public Pixels(Image picture)
        {
            if (picture.IsCompressed() || picture.GetFormat() != Image.Format.Rgba8)
                throw new ArgumentException($"A shot is modelled from a picture of four bytes a pixel, not {picture.GetFormat()}.", nameof(picture));
            (Width, Height) = (picture.GetWidth(), picture.GetHeight());
            byte[] data = picture.GetData();
            _colours = new Color[Width * Height];
            _opaque = new bool[Width * Height];
            for (int i = 0; i < _colours.Length; i++)
            {
                _colours[i] = new Color(Level(data[i * 4]), Level(data[i * 4 + 1]), Level(data[i * 4 + 2]), Level(data[i * 4 + 3]));
                _opaque[i] = _colours[i].A >= 0.5f;
            }
        }

        /// <summary>A byte's level, as Godot's own reading of a pixel works it.</summary>
        /// <param name="value">A pixel's red, green, blue or alpha, 0 to 255.</param>
        /// <returns>The level, 0 to 1.</returns>
        private static float Level(byte value) => (float)(value / 255.0);

        /// <summary>The colour of a pixel, which must lie within the picture.</summary>
        /// <param name="x">The pixel's column.</param>
        /// <param name="y">Its row, counted down from the top.</param>
        public Color this[int x, int y] => _colours[y * Width + x];

        /// <summary>Whether a pixel is opaque; one outside the picture is not.</summary>
        /// <param name="x">The pixel's column.</param>
        /// <param name="y">Its row, counted down from the top.</param>
        public bool Opaque(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height && _opaque[y * Width + x];
    }

    /// <summary>
    /// The picture's colours spread into its empty pixels (each empty pixel taking its filled neighbours' mean, ring by
    /// ring outward), so nothing at a form's edge is mixed with the empty black. The look enlarges it smoothly as it
    /// draws: enlarging it eight times over here held the frame 16 to 30 ms for each new picture (#4326).
    /// </summary>
    /// <param name="picture">The picture's pixels.</param>
    /// <returns>A picture as large, opaque all over; black where the picture has no opaque pixel at all.</returns>
    private static Image Smoothed(Pixels picture)
    {
        int width = picture.Width, height = picture.Height;
        var colours = new Color[width * height];
        var known = new bool[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (picture.Opaque(x, y))
                    (colours[y * width + x], known[y * width + x]) = (picture[x, y] with { A = 1 }, true);
            }
        }

        // Ring by ring: each empty pixel beside a known one takes their mean, from the ring before only.
        var next = new Color[colours.Length];
        var nextKnown = new bool[known.Length];
        bool spread = true;
        while (spread)
        {
            spread = false;
            Array.Copy(colours, next, colours.Length);
            Array.Copy(known, nextKnown, known.Length);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (known[y * width + x])
                        continue;
                    Color sum = new(0, 0, 0, 0);
                    int count = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx >= 0 && ny >= 0 && nx < width && ny < height && known[ny * width + nx])
                                (sum, count) = (sum + colours[ny * width + nx], count + 1);
                        }
                    }

                    if (count > 0)
                    {
                        (next[y * width + x], nextKnown[y * width + x]) = (sum / count, true);
                        spread = true;
                    }
                }
            }

            (colours, next) = (next, colours);
            (known, nextKnown) = (nextKnown, known);
        }

        var filled = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                filled.SetPixel(x, y, known[y * width + x] ? colours[y * width + x] : Colors.Black);
        }

        return filled;
    }

    /// <summary>The picture's opaque pixels, gathered into pieces that touch, corners included.</summary>
    /// <param name="picture">The picture's pixels.</param>
    /// <returns>Each piece's pixels, by column and row.</returns>
    private static IEnumerable<List<Vector2I>> PiecesOf(Pixels picture)
    {
        int width = picture.Width, height = picture.Height;
        var seen = new bool[width, height];
        for (int y0 = 0; y0 < height; y0++)
        {
            for (int x0 = 0; x0 < width; x0++)
            {
                if (seen[x0, y0] || !picture.Opaque(x0, y0))
                    continue;
                var piece = new List<Vector2I>();
                var open = new Stack<Vector2I>();
                open.Push(new Vector2I(x0, y0));
                seen[x0, y0] = true;
                while (open.Count > 0)
                {
                    Vector2I at = open.Pop();
                    piece.Add(at);
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = at.X + dx, ny = at.Y + dy;
                            if (picture.Opaque(nx, ny) && !seen[nx, ny])
                            {
                                seen[nx, ny] = true;
                                open.Push(new Vector2I(nx, ny));
                            }
                        }
                    }
                }

                yield return piece;
            }
        }
    }

    /// <summary>
    /// The piece's pixels that its empty middle does not reach: those that touch, side by side, the empty pixels
    /// joined to the picture's edge. With an empty middle of more than a few pixels the piece is a ring and these are
    /// it; the rest lie inside it. Null when the piece has no such middle.
    /// </summary>
    /// <param name="piece">The piece's pixels, by column and row.</param>
    private static HashSet<Vector2I>? RingOf(List<Vector2I> piece)
    {
        var inPiece = piece.ToHashSet();
        int left = piece.Min(p => p.X) - 1, right = piece.Max(p => p.X) + 1;
        int top = piece.Min(p => p.Y) - 1, bottom = piece.Max(p => p.Y) + 1;
        var outside = new HashSet<Vector2I>();
        var open = new Stack<Vector2I>();
        open.Push(new Vector2I(left, top));
        outside.Add(new Vector2I(left, top));
        Vector2I[] sides = [Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down];
        while (open.Count > 0)
        {
            Vector2I at = open.Pop();
            foreach (Vector2I side in sides)
            {
                Vector2I next = at + side;
                if (next.X < left || next.X > right || next.Y < top || next.Y > bottom || inPiece.Contains(next) || !outside.Add(next))
                    continue;
                open.Push(next);
            }
        }

        int enclosed = (right - left + 1) * (bottom - top + 1) - outside.Count - piece.Count;
        if (enclosed < 6)
            return null;
        return piece.Where(p => sides.Any(side => outside.Contains(p + side))).ToHashSet();
    }

    /// <summary>A pixel's middle, from the picture's middle with up as up.</summary>
    /// <param name="picture">The picture, whose size alone is used.</param>
    /// <param name="pixel">The pixel's column and row.</param>
    private static Vector2 Place(Image picture, Vector2I pixel) =>
        new(pixel.X + 0.5f - picture.GetWidth() / 2f, picture.GetHeight() / 2f - pixel.Y - 0.5f);

    /// <summary>How bright a colour looks to the eye.</summary>
    /// <param name="colour">The colour, whose green counts most and whose alpha does not count.</param>
    /// <returns>0 for black to 1 for white.</returns>
    private static float Brightness(Color colour) => 0.299f * colour.R + 0.587f * colour.G + 0.114f * colour.B;

    /// <summary>
    /// How many pixels a bar's colours take to repeat along it, read along each of its lines: the longest of the lines'
    /// own repeats, when it is a few pixels (a zigzag); null when some line repeats less often or never.
    /// </summary>
    /// <param name="picture">The picture the bar is a piece of.</param>
    /// <param name="piece">The bar's pixels, by column and row.</param>
    /// <param name="along">The way the bar lies, a unit long, with up as up.</param>
    /// <param name="across">The way across it, not used.</param>
    private static int? RepeatOf(Image picture, List<Vector2I> piece, Vector2 along, Vector2 across)
    {
        // A step of one pixel along the bar's main way, in the picture's own pixels (down as down).
        var step = new Vector2(along.X, -along.Y) / Math.Max(Mathf.Abs(along.X), Mathf.Abs(along.Y));
        var stepI = new Vector2I(Mathf.RoundToInt(step.X), Mathf.RoundToInt(step.Y));
        var inPiece = piece.ToHashSet();
        int longest = 1;
        // Each line starts at a pixel with no pixel of the piece behind it.
        foreach (Vector2I start in piece.Where(p => !inPiece.Contains(p - stepI)))
        {
            var line = new List<Color>();
            for (Vector2I at = start; inPiece.Contains(at); at += stepI)
                line.Add(picture.GetPixel(at.X, at.Y));
            if (line.Count < 8)
                continue;
            int? own = Enumerable.Range(1, 6).Cast<int?>()
                .FirstOrDefault(p => Enumerable.Range(0, line.Count - p!.Value).All(i => line[i].IsEqualApprox(line[i + p!.Value])));
            if (own is not { } repeat)
                return null;
            longest = Math.Max(longest, repeat);
        }

        return longest >= 2 ? longest : null;
    }

    /// <summary>The pixels gathered into pieces that touch, corners included.</summary>
    /// <param name="pixels">The pixels, by column and row: those that lie inside a ring.</param>
    private static IEnumerable<List<Vector2I>> Connected(List<Vector2I> pixels)
    {
        var left = pixels.ToHashSet();
        while (left.Count > 0)
        {
            Vector2I first = left.First();
            left.Remove(first);
            var part = new List<Vector2I> { first };
            for (int i = 0; i < part.Count; i++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        var next = new Vector2I(part[i].X + dx, part[i].Y + dy);
                        if (left.Remove(next))
                            part.Add(next);
                    }
                }
            }

            yield return part;
        }
    }
}
