namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The styles of lettering the extractor completes the cartridge's letterings from (#4834), carried in itself
/// (<c>Styles/</c>): the fonts of Patrick H. Lauke's FontStruct collection that draw the cartridge's letterings, written as
/// pixels by <c>Tools/Fonts</c> (write-styles), and the two alphabets drawn for the game for the small letterings the
/// collection has none of, <c>thin</c> and <c>narrow</c>.
/// </summary>
internal static class LetteringStyles
{
    /// <summary>The name the styles are carried under, before each one's file name.</summary>
    private const string Resource = "Styles.";

    /// <summary>The styles drawn for the game, which no lettering is matched to: letters are taken from them by size.</summary>
    public const string Thin = "thin", Narrow = "narrow";

    /// <summary>The collection's bold style, which a bold lettering no font draws takes its letters from, by size.</summary>
    public const string Bold = "snes";

    /// <summary>Every style carried, by name, read the first time one is asked for.</summary>
    private static readonly Lazy<IReadOnlyDictionary<string, LetteringStyle>> All = new(Read);

    /// <summary>The style named <paramref name="name"/>.</summary>
    /// <param name="name">Its file's name without the ending; one the extractor does not carry throws.</param>
    public static LetteringStyle Named(string name) =>
        All.Value.TryGetValue(name, out LetteringStyle? style) ? style : throw new InvalidOperationException($"The extractor carries no style of lettering {name}.");

    /// <summary>The styles of the collection, which a lettering is matched to by the shapes of its letters.</summary>
    public static IEnumerable<LetteringStyle> Collection => All.Value.Values.Where(style => style.Name is not Thin and not Narrow);

    /// <summary>Reads every style the extractor carries, by name in the order of the names.</summary>
    /// <exception cref="InvalidOperationException">It carries none, or one of them could not be opened.</exception>
    private static IReadOnlyDictionary<string, LetteringStyle> Read()
    {
        System.Reflection.Assembly carrier = typeof(LetteringStyles).Assembly;
        var styles = new SortedDictionary<string, LetteringStyle>(StringComparer.Ordinal);
        foreach (string resource in carrier.GetManifestResourceNames().Where(name => name.StartsWith(Resource, StringComparison.Ordinal)))
        {
            using Stream stream = carrier.GetManifestResourceStream(resource) ?? throw new InvalidOperationException($"The extractor's resource {resource} could not be opened.");
            using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            string name = Path.GetFileNameWithoutExtension(resource[Resource.Length..]);
            styles[name] = LetteringStyle.Parse(name, reader.ReadToEnd());
        }

        if (styles.Count == 0)
            throw new InvalidOperationException("The extractor carries no styles of lettering.");
        return styles;
    }
}

/// <summary>A style of lettering: each character's shape, the pixels it draws, in rows of one height for the style.</summary>
internal sealed class LetteringStyle
{
    /// <summary>The shape of each character it draws.</summary>
    private readonly Dictionary<char, Shape> _shapes;

    /// <summary>A style as its file gives it, which <see cref="Parse"/> alone makes.</summary>
    /// <param name="name">Its file's name without the ending.</param>
    /// <param name="rows">How many rows of pixels each character is drawn in.</param>
    /// <param name="shapes">The shape of each character it draws.</param>
    private LetteringStyle(string name, int rows, Dictionary<char, Shape> shapes)
    {
        Name = name;
        Rows = rows;
        _shapes = shapes;
    }

    /// <summary>Its name.</summary>
    public string Name { get; }

    /// <summary>How many rows its characters are laid in.</summary>
    public int Rows { get; }

    /// <summary>The shape of <paramref name="character"/> in its rows, if it draws one.</summary>
    /// <param name="character">The character looked for, small letters apart from capitals.</param>
    /// <returns>The shape, or null where the style does not draw it.</returns>
    public Shape? ShapeOf(char character) => _shapes.TryGetValue(character, out Shape? shape) ? shape : null;

    /// <summary>
    /// Reads a style's file: "rows" and its count, then each character on a line of its own followed by a line of "#" and
    /// "." for each row; lines beginning "# " are comments.
    /// </summary>
    /// <param name="name">What the style is called, which is not in the file.</param>
    /// <param name="text">What the file holds; empty lines are passed over.</param>
    /// <exception cref="InvalidDataException">The file is not so.</exception>
    public static LetteringStyle Parse(string name, string text)
    {
        // A comment is a line beginning with "# ", which no row of pixels does: they have no space.
        string[] lines = [.. text.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Length > 0 && !line.StartsWith("# ", StringComparison.Ordinal))];
        if (lines.Length == 0 || !lines[0].StartsWith("rows ", StringComparison.Ordinal) || !int.TryParse(lines[0][5..], out int rows) || rows <= 0)
            throw new InvalidDataException($"The style {name} does not begin with its rows.");
        var shapes = new Dictionary<char, Shape>();
        for (int at = 1; at < lines.Length; at += rows + 1)
        {
            if (lines[at].Length != 1 || at + rows > lines.Length - 1)
                throw new InvalidDataException($"The style {name} has \"{lines[at]}\" where a character belongs.");
            string[] grid = lines[(at + 1)..(at + 1 + rows)];
            if (grid.Length != rows || grid.Any(row => row.Any(pixel => pixel is not '#' and not '.')))
                throw new InvalidDataException($"The style {name} does not draw {lines[at]} in {rows} rows of \"#\" and \".\".");
            int across = grid.Max(row => row.Length);
            var drawn = new bool[rows, across];
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < grid[y].Length; x++)
                    drawn[y, x] = grid[y][x] == '#';
            }

            if (!shapes.TryAdd(lines[at][0], Shape.Of(drawn)))
                throw new InvalidDataException($"The style {name} draws {lines[at]} twice.");
        }

        return new LetteringStyle(name, rows, shapes);
    }
}

/// <summary>
/// The pixels a character draws, trimmed to where it draws: its rows and columns from its first drawn to its last, and
/// where in the rows it was drawn in its top-left lay.
/// </summary>
/// <param name="drawn">Which pixels it draws, by row and then column, already trimmed.</param>
/// <param name="top">The row its top lay at.</param>
/// <param name="left">The column its left lay at.</param>
internal sealed class Shape(bool[,] drawn, int top, int left)
{
    /// <summary>Which pixels of its span it draws, by row and then column.</summary>
    private readonly bool[,] _drawn = drawn;

    /// <summary>The row its top lay at.</summary>
    public int Top { get; } = top;

    /// <summary>The column its left lay at.</summary>
    public int Left { get; } = left;

    /// <summary>How many rows it spans.</summary>
    public int Height => _drawn.GetLength(0);

    /// <summary>How many columns it spans.</summary>
    public int Width => _drawn.GetLength(1);

    /// <summary>Whether it draws the pixel at (<paramref name="x"/>, <paramref name="y"/>) of its span.</summary>
    /// <param name="x">The column, from the leftmost it draws in.</param>
    /// <param name="y">The row, from the topmost it draws in.</param>
    public bool this[int x, int y] => _drawn[y, x];

    /// <summary>The shape of what <paramref name="drawn"/> draws, trimmed; null where it draws nothing.</summary>
    /// <param name="drawn">Which pixels are drawn, by row and then column, of a whole cell.</param>
    public static Shape? OfOrNone(bool[,] drawn)
    {
        int rows = drawn.GetLength(0), columns = drawn.GetLength(1);
        int top = -1, bottom = -1, left = int.MaxValue, right = -1;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (!drawn[y, x])
                    continue;
                if (top < 0)
                    top = y;
                bottom = y;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        if (top < 0)
            return null;
        var trimmed = new bool[bottom - top + 1, right - left + 1];
        for (int y = top; y <= bottom; y++)
        {
            for (int x = left; x <= right; x++)
                trimmed[y - top, x - left] = drawn[y, x];
        }

        return new Shape(trimmed, top, left);
    }

    /// <summary>The shape of what <paramref name="drawn"/> draws, trimmed.</summary>
    /// <exception cref="InvalidDataException">It draws nothing.</exception>
    /// <param name="drawn">Which pixels are drawn, by row and then column, of a whole cell.</param>
    public static Shape Of(bool[,] drawn) => OfOrNone(drawn) ?? throw new InvalidDataException("A character of a style draws nothing.");

    /// <summary>Whether it draws as <paramref name="other"/> does, pixel for pixel, wherever each lay.</summary>
    /// <param name="other">The shape it is compared with; one of another size is not the same.</param>
    public bool SameAs(Shape other)
    {
        if (other.Height != Height || other.Width != Width)
            return false;
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_drawn[y, x] != other._drawn[y, x])
                    return false;
            }
        }

        return true;
    }

    /// <summary>This shape turned half a turn, lying where it lay: an inverted ¡ or ¿ of its ! or ?.</summary>
    public Shape Turned()
    {
        var drawn = new bool[Height, Width];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
                drawn[y, x] = _drawn[Height - 1 - y, Width - 1 - x];
        }

        return new Shape(drawn, Top, Left);
    }

    /// <summary>
    /// This shape <paramref name="height"/> rows high: rows taken out, or rows drawn twice, as <see cref="Rows"/> chooses,
    /// where it is not; its top kept.
    /// </summary>
    /// <param name="height">How many rows it is to span.</param>
    public Shape Fitted(int height)
    {
        int[] rows = Rows(Enumerable.Range(0, Height).Select(RowOf).ToArray(), height);
        var drawn = new bool[height, Width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < Width; x++)
                drawn[y, x] = _drawn[rows[y], x];
        }

        return new Shape(drawn, Top, Left);
    }

    /// <summary>Row <paramref name="y"/>, as text of "#" and ".".</summary>
    /// <param name="y">The row, from the topmost it draws in.</param>
    private string RowOf(int y) => new([.. Enumerable.Range(0, Width).Select(x => _drawn[y, x] ? '#' : '.')]);

    /// <summary>
    /// Which of <paramref name="rows"/> make it <paramref name="height"/> rows high, top to bottom: taking out first a row
    /// the same as the one above it, the nearest the middle, then the row nearest the middle; drawing twice the row
    /// nearest three fifths of the way down that is neither the top nor the bottom. Where a letter's strokes are spared
    /// (<paramref name="sparesStrokes"/>), a row that draws nothing the rows above and below it do not both draw, a stem
    /// between two bars, goes before the row nearest the middle, so that an E keeps its middle bar.
    /// </summary>
    /// <param name="rows">Each row as text, compared only to find one the same as the row above it.</param>
    /// <param name="height">How many rows there are to be.</param>
    /// <param name="sparesStrokes">Whether a row that only joins the rows above and below it is taken out before the middle one.</param>
    /// <returns>The number of the row drawn at each height, from 0; one drawn twice is there twice.</returns>
    public static int[] Rows(IReadOnlyList<string> rows, int height, bool sparesStrokes = false)
    {
        var kept = Enumerable.Range(0, rows.Count).ToList();
        while (kept.Count > height)
        {
            double middle = (kept.Count - 1) / 2.0;
            int[] order = [.. Enumerable.Range(1, Math.Max(0, kept.Count - 2)).OrderBy(at => Math.Abs(at - middle)).ThenBy(at => at)];
            bool OnlyJoins(int at) => rows[kept[at]].Select((drawn, x) => drawn != '#' || (rows[kept[at - 1]][x] == '#' && rows[kept[at + 1]][x] == '#')).All(joined => joined);
            int[] same = [.. order.Where(at => rows[kept[at]] == rows[kept[at - 1]])];
            int[] joining = sparesStrokes ? [.. order.Where(OnlyJoins)] : [];
            int drop = same.Length > 0 ? same[0] : joining.Length > 0 ? joining[0] : order.Length > 0 ? order[0] : kept.Count - 1;
            kept.RemoveAt(drop);
        }

        while (kept.Count < height)
        {
            int at = Math.Clamp((int)Math.Round((kept.Count - 1) * 0.6), Math.Min(1, kept.Count - 1), Math.Max(0, kept.Count - 2));
            kept.Insert(at, kept[at]);
        }

        return [.. kept];
    }
}
