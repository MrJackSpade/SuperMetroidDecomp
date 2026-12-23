namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// The font of one set of letter shapes (#5395): a TrueType file that every lettering drawn in those shapes is written in,
/// whatever its colours.
/// </summary>
/// <remarks>
/// <para>
/// The cartridge draws one hand of letters in many colours, and a font has no colours: whoever writes in it says them. So
/// the letterings that agree on every character they share are one font (<see cref="Join"/>), with the characters of them
/// all, and each is that font in colours of its own.
/// </para>
/// <para>
/// Most letterings draw a letter in two colours: the letter, and a shadow or an outline that was drawn by hand and is not
/// the letter moved. The font therefore holds a drawing of each character for each colour. The letter itself is what the
/// character stands for; the shadow or outline takes its place where its feature (<see cref="ColourFeatures"/>) is on, and
/// is as wide and kerned the same, so the same words written twice, once with the feature and once without, lie exactly
/// over each other.
/// </para>
/// </remarks>
internal sealed class LetteringFont
{
    /// <summary>
    /// The OpenType features that put the drawings of the second and the third colour in place of the letters: two of
    /// those kept for a font's other sets of letters.
    /// </summary>
    public static readonly string[] ColourFeatures = ["ss01", "ss02"];

    /// <summary>The letterings it is the font of, all of cells as high.</summary>
    private readonly List<LetteringShapes> _letterings;

    /// <summary>A font of one lettering so far.</summary>
    /// <param name="lettering">The lettering.</param>
    private LetteringFont(LetteringShapes lettering) => _letterings = [lettering];

    /// <summary>
    /// The fonts of <paramref name="letterings"/>, as few as this finds: each lettering joins the first font whose letterings
    /// all agree with it on what they share, one of them sharing a letter with it, or begins a font of its own. The
    /// letterings of the most characters are taken first, and of as many in order of their files, so the fonts are the
    /// same whatever order they are given in.
    /// </summary>
    /// <param name="letterings">Every lettering, each once.</param>
    public static IReadOnlyList<LetteringFont> Join(IEnumerable<LetteringShapes> letterings)
    {
        var fonts = new List<LetteringFont>();
        foreach (LetteringShapes lettering in letterings.OrderByDescending(each => each.Letters.Count).ThenBy(each => each.File, StringComparer.Ordinal))
        {
            LetteringFont? font = fonts.FirstOrDefault(each => each._letterings.All(lettering.AgreesWith) && each._letterings.Any(lettering.SharesALetterWith));
            if (font is null)
                fonts.Add(new LetteringFont(lettering));
            else
                font._letterings.Add(lettering);
        }

        return fonts;
    }

    /// <summary>The letterings it is the font of.</summary>
    public IReadOnlyList<LetteringShapes> Letterings => _letterings;

    /// <summary>The size it is drawn at, at which a pixel of its letters is a pixel of the game's.</summary>
    /// <exception cref="InvalidDataException">The letters are of a height no size is known for.</exception>
    public int Size => _letterings[0].CellHeight switch
    {
        5 or 7 or 8 or 9 or 10 => 8,
        16 => 16,
        int height => throw new InvalidDataException($"The letters of {File} are {height} pixels high, and it is not known what size they are written at."),
    };

    /// <summary>The font's file: beside the first of its letterings by name, and named as that is.</summary>
    public string File => $"{Name}.ttf";

    /// <summary>The path of the first of its letterings by name, without its ending.</summary>
    private string Name
    {
        get
        {
            string first = _letterings.Select(lettering => lettering.File).Min(StringComparer.Ordinal)!;
            return first[..first.LastIndexOf('.')];
        }
    }

    /// <summary>The font's file whole: the same letterings always give the same bytes.</summary>
    /// <exception cref="InvalidDataException">The letters are of a height no size is known for, or stand for a character of no known part of Unicode.</exception>
    public byte[] Write()
    {
        var letters = new SortedDictionary<char, LetterShape>();
        var kerning = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (LetteringShapes lettering in _letterings)
        {
            foreach ((char character, LetterShape letter) in lettering.Letters)
                letters[character] = letter;
            foreach ((string pair, int pixels) in lettering.Kerning)
                kerning[pair] = pixels;
        }

        int height = _letterings[0].CellHeight;
        return new TrueTypeFont
        {
            // The game's own path for it, which no other font has.
            Name = Name.Replace('/', '-'),
            Size = Size,
            Height = height,
            Capitals = CapitalsOf(letters),
            Letters = letters,
            Colours = _letterings.Max(lettering => lettering.ColourCount),
            Kerning = kerning,
            MissingWidth = _letterings.Max(lettering => lettering.CellWidth),
        }.Write();
    }

    /// <summary>The rows its capitals stand on, shadow and all, as its H does: the first, and the one below the last; null for a font with no H.</summary>
    /// <param name="letters">Every character of the font.</param>
    private static (int Top, int Foot)? CapitalsOf(SortedDictionary<char, LetterShape> letters)
    {
        if (!letters.TryGetValue('H', out LetterShape? capital))
            return null;
        int[] rows = [.. Enumerable.Range(0, LetteringShapes.MostColours).SelectMany(colour => capital.Drawing(colour)).Select(pixel => pixel.Y)];
        return (rows.Min(), rows.Max() + 1);
    }
}
