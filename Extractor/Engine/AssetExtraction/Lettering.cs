using SuperMetroid.AssetExtraction.Engine.Fonts;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A lettering as its writer makes it, before it is written (#4834): its characters in order, each a cell of pixels, all
/// cells one size; for a lettering whose letters are as wide as each is, how far each takes the next; and how far apart
/// its lines lie and how it kerns its pairs, where it says. Every lettering the extractor writes is completed before it is
/// written (<see cref="LetteringCompletion"/>), so that it draws every letter a language needs.
/// </summary>
internal sealed class Lettering
{
    /// <summary>Its characters in the order they were added.</summary>
    private readonly List<char> _characters = [];
    /// <summary>Each character's pixels, row by row: its cell, below any rows it draws in above it.</summary>
    private readonly Dictionary<char, RgbaPixel[]> _cells = [];
    /// <summary>How far each character takes the next, in pixels; null for a lettering whose letters are a cell wide.</summary>
    private readonly Dictionary<char, int>? _widths;

    /// <summary>A lettering of no characters yet, of cells <paramref name="cellWidth"/> by <paramref name="cellHeight"/>; each as wide as it is where <paramref name="proportional"/>.</summary>
    /// <param name="cellWidth">The width of every cell in pixels, one at least.</param>
    /// <param name="cellHeight">The height of every cell in pixels, one at least.</param>
    /// <param name="proportional">Whether each character is given a width of its own.</param>
    public Lettering(int cellWidth, int cellHeight, bool proportional)
    {
        if (cellWidth <= 0 || cellHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(cellWidth), $"A lettering's cell is {cellWidth} by {cellHeight}.");
        CellWidth = cellWidth;
        CellHeight = cellHeight;
        _widths = proportional ? [] : null;
    }

    /// <summary>The lettering of <paramref name="characters"/> drawn side by side in <paramref name="strip"/>, each a cell, as wide as <paramref name="widths"/> give where they are given.</summary>
    /// <param name="strip">The strip's pixels row by row, exactly its cells' and no more.</param>
    /// <param name="characters">The characters, from the strip's left.</param>
    /// <param name="cellWidth">The width of every cell in pixels.</param>
    /// <param name="cellHeight">The strip's height in pixels.</param>
    /// <param name="widths">How far each character takes the next, in the same order; null for letters a cell wide.</param>
    public static Lettering FromStrip(ReadOnlySpan<RgbaPixel> strip, string characters, int cellWidth, int cellHeight, IReadOnlyList<int>? widths = null)
    {
        ArgumentNullException.ThrowIfNull(characters);
        if (strip.Length != characters.Length * cellWidth * cellHeight)
            throw new InvalidDataException($"A strip of {strip.Length} pixels is not {characters.Length} cells of {cellWidth} by {cellHeight}.");
        if (widths is not null && widths.Count != characters.Length)
            throw new InvalidDataException($"A lettering of {characters.Length} characters is given {widths.Count} widths.");
        var lettering = new Lettering(cellWidth, cellHeight, widths is not null);
        for (int index = 0; index < characters.Length; index++)
        {
            var cell = new RgbaPixel[cellWidth * cellHeight];
            for (int y = 0; y < cellHeight; y++)
                strip.Slice((y * characters.Length + index) * cellWidth, cellWidth).CopyTo(cell.AsSpan(y * cellWidth, cellWidth));
            lettering.Add(characters[index], cell, widths?[index]);
        }

        return lettering;
    }

    /// <summary>How wide each cell is.</summary>
    public int CellWidth { get; private set; }

    /// <summary>How high each cell is.</summary>
    public int CellHeight { get; }

    /// <summary>Its characters, in order.</summary>
    public IReadOnlyList<char> Characters => _characters;

    /// <summary>Whether each letter is as wide as it is, not a cell.</summary>
    public bool IsProportional => _widths is not null;

    /// <summary>How far apart its lines lie, where not a cell's height.</summary>
    public int? LineHeight { get; set; }

    /// <summary>How much more or less each pair it kerns lies apart, where it kerns any.</summary>
    public Dictionary<string, int>? Kerning { get; set; }

    /// <summary>Whether it has <paramref name="character"/>.</summary>
    /// <param name="character">The character looked for, small letters apart from capitals.</param>
    public bool Has(char character) => _cells.ContainsKey(character);

    /// <summary>The cell of <paramref name="character"/>.</summary>
    /// <param name="character">One it has; any other throws.</param>
    /// <returns>The cell itself, row by row, not a copy, unless the character draws above it too.</returns>
    public RgbaPixel[] CellOf(char character)
    {
        RgbaPixel[] drawn = DrawingOf(character);
        return drawn.Length == CellWidth * CellHeight ? drawn : drawn[^(CellWidth * CellHeight)..];
    }

    /// <summary>All <paramref name="character"/> draws: its cell, below the rows above it that the mark of an accented capital may stand in.</summary>
    /// <param name="character">One it has; any other throws.</param>
    public RgbaPixel[] DrawingOf(char character) =>
        _cells.TryGetValue(character, out RgbaPixel[]? cell) ? cell : throw new KeyNotFoundException($"The lettering has no {character}.");

    /// <summary>How far <paramref name="character"/> takes the next: its width, or a cell's.</summary>
    /// <param name="character">One it has.</param>
    public int WidthOf(char character) => _widths is null ? CellWidth : _widths[character];

    /// <summary>Adds <paramref name="character"/>, drawn as <paramref name="cell"/>, as wide as <paramref name="width"/> where its letters are as wide as each is.</summary>
    /// <param name="character">One it does not have yet; one it has throws.</param>
    /// <param name="cell">Its pixels row by row, a cell's worth below any rows above the cell, kept and not copied.</param>
    /// <param name="width">How far it takes the next, in pixels; null where every letter is a cell wide, and only there.</param>
    /// <param name="above">How many rows above the cell it is given.</param>
    public void Add(char character, RgbaPixel[] cell, int? width = null, int above = 0)
    {
        ArgumentNullException.ThrowIfNull(cell);
        ArgumentOutOfRangeException.ThrowIfNegative(above);
        if (cell.Length != CellWidth * (CellHeight + above))
            throw new InvalidDataException($"The cell of {character} is not {CellWidth} by {CellHeight + above}.");
        if ((_widths is null) != (width is null))
            throw new InvalidDataException($"The character {character} is given {(width is null ? "no width" : "a width")}, and the lettering's letters are {(_widths is null ? "a cell wide" : "as wide as each is")}.");
        if (!_cells.TryAdd(character, cell))
            throw new InvalidDataException($"The lettering is given {character} twice.");
        _characters.Add(character);
        if (_widths is not null && width is { } wide)
            _widths[character] = wide;
    }

    /// <summary>Makes every cell <paramref name="width"/> wide, each drawing kept at its left.</summary>
    /// <param name="width">The new width in pixels, no less than the old. Only letters each as wide as they are can be widened.</param>
    public void Widen(int width)
    {
        if (width < CellWidth)
            throw new ArgumentOutOfRangeException(nameof(width), $"A lettering's cells are not narrowed, from {CellWidth} to {width}.");
        if (_widths is null)
            throw new InvalidOperationException("A lettering whose letters are a cell wide is not widened.");
        foreach (char character in _characters)
        {
            RgbaPixel[] old = _cells[character];
            int rows = old.Length / CellWidth;
            var wider = new RgbaPixel[width * rows];
            for (int y = 0; y < rows; y++)
                old.AsSpan(y * CellWidth, CellWidth).CopyTo(wider.AsSpan(y * width, CellWidth));
            _cells[character] = wider;
        }

        CellWidth = width;
    }

    /// <summary>
    /// The lettering of the dark edge under this one's words (#5395): each of its characters as every pixel it draws and
    /// those about it, in cells a pixel larger all round, as wide and kerned as its own, so that the same words in both,
    /// this one's a pixel in and down, lie one over the other. The dark is shown part clear, which a font does not hold:
    /// what draws it says how much.
    /// </summary>
    /// <param name="dark">The colour it is drawn in, whole.</param>
    /// <returns>A lettering of its own, of the characters this one has now: one to be completed is, before its edge is made.</returns>
    public Lettering EdgeIn(RgbaPixel dark)
    {
        int width = CellWidth + 2, height = CellHeight + 2;
        var edge = new Lettering(width, height, proportional: true) { Kerning = Kerning };
        foreach (char character in _characters)
        {
            // The rows above its cell that an accent stands in are above the edge's cell too.
            RgbaPixel[] cell = _cells[character];
            int above = cell.Length / CellWidth - CellHeight;
            var drawn = new RgbaPixel[width * (height + above)];
            for (int pixel = 0; pixel < cell.Length; pixel++)
            {
                if (cell[pixel].A == 0)
                    continue;
                for (int y = 0; y < 3; y++)
                    drawn.AsSpan((pixel / CellWidth + y) * width + pixel % CellWidth, 3).Fill(dark);
            }

            edge.Add(character, drawn, WidthOf(character), above);
        }

        // A lettering that draws no space leaves one of its cells for it, which is narrower than one of the edge's.
        if (!Has(' '))
            edge.Add(' ', new RgbaPixel[width * height], CellWidth);
        return edge;
    }

    /// <summary>
    /// Completes it (<see cref="LetteringCompletion"/>), with what <paramref name="family"/>, letterings of the same hand,
    /// draw, and writes it to <paramref name="file"/>, its data file; gives back the file. Its
    /// shapes are kept for the font of its hand, which the tree writes once it has every lettering.
    /// </summary>
    /// <param name="tree">The tree all are written into.</param>
    /// <param name="file">The data file.</param>
    /// <param name="family">The letterings a character it lacks may be taken from, itself passed over; null for none.</param>
    /// <param name="marks">Characters drawn for it, each as rows of pixels with 1 for ink, which it is given where it still lacks them, a pixel wider than drawn; null for none.</param>
    /// <param name="marksTop">The row of a cell the marks' first row lies on.</param>
    /// <exception cref="InvalidDataException">It is given marks and is not drawn in one colour, or a mark does not fit its cell.</exception>
    public string Write(EngineAssetTree tree, string file, IReadOnlyList<Lettering>? family = null, IReadOnlyDictionary<char, string[]>? marks = null, int marksTop = 0)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        LetteringCompletion.Complete(this, family ?? []);
        if (marks is not null)
        {
            RgbaPixel[] inks = [.. _cells.Values.SelectMany(cell => cell).Where(pixel => pixel.A != 0).Distinct()];
            if (inks.Length != 1)
                throw new InvalidDataException($"The lettering {file} is given marks of one colour, and is drawn in {inks.Length}.");
            foreach ((char character, string[] rows) in marks.Where(mark => !Has(mark.Key)))
            {
                if (rows.Any(row => row.Length >= CellWidth) || marksTop + rows.Length > CellHeight)
                    throw new InvalidDataException($"The mark {character} given to {file} does not fit a cell of {CellWidth} by {CellHeight}.");
                var cell = new RgbaPixel[CellWidth * CellHeight];
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int column = 0; column < rows[row].Length; column++)
                    {
                        if (rows[row][column] == '1')
                            cell[(marksTop + row) * CellWidth + column] = inks[0];
                    }
                }

                Add(character, cell, rows[0].Length + 1);
            }
        }

        return WriteAsDrawn(tree, file);
    }

    /// <summary>
    /// Writes it as it stands, with no character added, to <paramref name="file"/>, its data file; gives back the file. Its
    /// shapes are kept for the font of its hand, which the tree writes, with the data, once it has every lettering.
    /// </summary>
    /// <param name="tree">The tree all are written into.</param>
    /// <param name="file">The data file.</param>
    public string WriteAsDrawn(EngineAssetTree tree, string file)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        tree.GiveLettering(new LetteringShapes(file, this, new global::Engine.Values.LetterFontData
        {
            Cell = new global::Engine.Values.CellSizeData { Width = CellWidth, Height = CellHeight },
            LineHeight = LineHeight,
            Proportional = _widths is not null || Kerning is { Count: > 0 } ? true : null,
        }));
        return file;
    }
}
