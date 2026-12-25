using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// A lettering as a font may hold it (#5395): the shape of each of its characters in each of its colours, how far each
/// takes the next, and how its pairs are kerned. Which colours it is drawn in is left out, as a font has none: letterings
/// that differ in nothing else have the same shapes.
/// </summary>
internal sealed class LetteringShapes
{
    /// <summary>The most colours a lettering is drawn in: the letters' own, that of their shadow or outline, and one more.</summary>
    public const int MostColours = 3;

    /// <summary>The shapes of <paramref name="lettering"/>, read from it as it is now.</summary>
    /// <param name="file">Its data file's path within the tree.</param>
    /// <param name="lettering">The lettering, completed.</param>
    /// <exception cref="InvalidDataException">It draws nothing, a pixel of it is half clear, it kerns a pair it has not, or its colours cannot be told apart as <see cref="ColoursOf"/> says.</exception>
    /// <param name="data">The lettering's data, which the tree writes once it knows the lettering's font.</param>
    public LetteringShapes(string file, Lettering lettering, global::Engine.Values.LetterFontData data)
    {
        File = file;
        Data = data;
        CellWidth = lettering.CellWidth;
        CellHeight = lettering.CellHeight;
        Kerning = new Dictionary<string, int>(lettering.Kerning ?? [], StringComparer.Ordinal);
        RgbaPixel[] colours = ColoursOf(file, lettering);
        ColourCount = colours.Length;
        Colours = [.. colours.Select(colour => $"{colour.R:x2}{colour.G:x2}{colour.B:x2}")];
        var letters = new Dictionary<char, LetterShape>();
        foreach (char character in lettering.Characters)
        {
            RgbaPixel[] drawing = lettering.DrawingOf(character);
            letters[character] = new LetterShape(lettering.WidthOf(character), [.. colours.Select(colour => Drawn(drawing, colour))]);
        }

        // A lettering that draws no space leaves a cell for one, as the game lays its words.
        if (!letters.ContainsKey(' '))
            letters[' '] = new LetterShape(CellWidth, []);
        Letters = letters;
        if (Kerning.Keys.FirstOrDefault(pair => pair.Length != 2 || !CanWrite(pair)) is { } unknown)
            throw new InvalidDataException($"The lettering {file} kerns \"{unknown}\", which is not a pair of its characters.");
    }

    /// <summary>The lettering's data file, by its path within the tree.</summary>
    public string File { get; }

    /// <summary>How wide its cells are, in pixels.</summary>
    public int CellWidth { get; }

    /// <summary>How high its cells are, in pixels.</summary>
    public int CellHeight { get; }

    /// <summary>The lettering's data, to be written with its font's file, size and colours once the fonts are joined.</summary>
    public global::Engine.Values.LetterFontData Data { get; }

    /// <summary>The colours it is drawn in, as "rrggbb": its letters' own first, then the one each of the font's features draws.</summary>
    public IReadOnlyList<string> Colours { get; }

    /// <summary>How many colours it is drawn in, one at least.</summary>
    public int ColourCount { get; }

    /// <summary>Each of its characters, with a space whether the lettering has one or not.</summary>
    public IReadOnlyDictionary<char, LetterShape> Letters { get; }

    /// <summary>How many pixels further apart, or nearer, the second of a pair lies than the first's width keeps it, by the pair.</summary>
    public IReadOnlyDictionary<string, int> Kerning { get; }

    /// <summary>
    /// Whether <paramref name="other"/>'s characters and these can be one font: their cells are as high, and every
    /// character both have, and every pair both can write, is the same in both.
    /// </summary>
    /// <param name="other">Another lettering.</param>
    public bool AgreesWith(LetteringShapes other) => CellHeight == other.CellHeight
        && Letters.All(letter => !other.Letters.TryGetValue(letter.Key, out LetterShape? theirs) || letter.Value.SameAs(theirs))
        && Kerning.Keys.Concat(other.Kerning.Keys).All(pair => !CanWrite(pair) || !other.CanWrite(pair)
            || Kerning.GetValueOrDefault(pair) == other.Kerning.GetValueOrDefault(pair));

    /// <summary>Whether a character that draws something is in this lettering and in <paramref name="other"/>.</summary>
    /// <param name="other">Another lettering, which this agrees with (<see cref="AgreesWith"/>).</param>
    public bool SharesALetterWith(LetteringShapes other) => Letters.Any(letter => letter.Value.IsDrawn && other.Letters.ContainsKey(letter.Key));

    /// <summary>Whether it has both characters of <paramref name="pair"/>.</summary>
    /// <param name="pair">Two characters.</param>
    private bool CanWrite(string pair) => pair.All(Letters.ContainsKey);

    /// <summary>
    /// The colours <paramref name="lettering"/> is drawn in, in the order a font holds them: the letters' own, the
    /// brightest, as every shadow and outline the cartridge draws is darker than its letters; then that of the shadow or
    /// outline, the darkest; then a colour between, which some of the letters have in place of the first.
    /// </summary>
    /// <param name="file">Its data file, named in a failure.</param>
    /// <param name="lettering">The lettering.</param>
    private static RgbaPixel[] ColoursOf(string file, Lettering lettering)
    {
        RgbaPixel[] colours = [.. lettering.Characters.SelectMany(lettering.DrawingOf).Where(pixel => pixel.A != 0).Distinct().OrderByDescending(Brightness)];
        if (colours.FirstOrDefault(colour => colour.A != byte.MaxValue) is { A: not 0 } half)
            throw new InvalidDataException($"The lettering {file} has a pixel that is half clear ({half}), which a font does not hold.");
        if (colours.Length is 0 or > MostColours)
            throw new InvalidDataException($"The lettering {file} is drawn in {colours.Length} colours; a font holds one to {MostColours}.");
        if (colours.Select(Brightness).Distinct().Count() != colours.Length)
            throw new InvalidDataException($"The lettering {file} is drawn in two colours as bright as each other, so its letters are not told from their shadow.");
        return colours.Length < MostColours ? colours : [colours[0], colours[2], colours[1]];
    }

    /// <summary>How bright a colour looks, by the usual share of each of its parts.</summary>
    /// <param name="colour">The colour, whole.</param>
    private static int Brightness(RgbaPixel colour) => 299 * colour.R + 587 * colour.G + 114 * colour.B;

    /// <summary>The pixels of <paramref name="drawing"/> that are of <paramref name="colour"/>, row by row from the cell's first, those above it negative.</summary>
    /// <param name="drawing">All a character draws, row by row (<see cref="Lettering.DrawingOf"/>).</param>
    /// <param name="colour">The colour looked for.</param>
    private List<(int X, int Y)> Drawn(RgbaPixel[] drawing, RgbaPixel colour) =>
        [.. Enumerable.Range(0, drawing.Length).Where(pixel => drawing[pixel] == colour).Select(pixel => (pixel % CellWidth, pixel / CellWidth - (drawing.Length / CellWidth - CellHeight)))];
}
