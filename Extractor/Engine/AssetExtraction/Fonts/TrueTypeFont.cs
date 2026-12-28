using System.Buffers.Binary;
using System.Numerics;
using System.Text;

namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// Writes a TrueType font file of letters drawn in pixels, from nothing.
/// </summary>
/// <remarks>
/// <para>
/// Each character has a glyph, its outline traced along the edges of its pixels (<see cref="PixelOutline"/>), and one more
/// for each other colour the letters are drawn in, which the features of <see cref="LayoutTables"/> put in its place. The
/// glyphs lie in the file in that order: the one for a character the font lacks, which draws nothing; then every
/// character's in the order of the characters, a colour at a time.
/// </para>
/// <para>
/// A font measures in units, <see cref="UnitsPerEm"/> to the size it is written at. At the size its letters were drawn for
/// (<see cref="Size"/>) one of their pixels is one of the game's, so every edge, width and distance between a pair is a
/// whole number of pixels there, and at any whole multiple of it. No letter is half a pixel out, and nothing needs
/// rounding or hinting.
/// </para>
/// <para>
/// A line of it is as high as the letters' cells, so a letter lies as far below the top of its line as it does below the top
/// of its cell. The letters stand on the foot of the capitals.
/// </para>
/// </remarks>
internal sealed class TrueTypeFont
{
    /// <summary>How many units a font's size is. The fonts the game ships with have as many.</summary>
    private const int UnitsPerEm = 1024;

    /// <summary>The number that, less the sum of the whole file, a font keeps in its head, so that the file sums to it.</summary>
    private const uint WholeChecksum = 0xB1B0AFBA;

    /// <summary>
    /// When every font says it was made: the day Super Metroid came out in Japan, in seconds from the beginning of 1904, as
    /// a font counts. It is not the time it is written, so that the same letters always give the same file.
    /// </summary>
    private static readonly long Made = (long)(new DateTime(1994, 3, 19, 0, 0, 0, DateTimeKind.Utc) - new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;

    /// <summary>
    /// The parts of Unicode a font says it has letters of, each by its first and last character and its number in the font's
    /// list of them. A program that looks for a font to write a script in goes by them.
    /// </summary>
    private static readonly (char First, char Last, int Part)[] UnicodeParts =
    [
        ('\u0020', '\u007E', 0),  // Plain Latin letters, figures and stops.
        ('\u00A0', '\u00FF', 1),  // Accented Latin letters.
        ('\u0100', '\u017F', 2),  // More of them.
        ('\u2000', '\u206F', 31), // Punctuation.
        ('\u25A0', '\u25FF', 45), // Shapes, as some controllers' buttons have.
        ('\u3000', '\u303F', 48), // Japanese punctuation.
        ('\u3040', '\u309F', 49), // Hiragana.
        ('\u30A0', '\u30FF', 50), // Katakana.
        ('\u4E00', '\u9FFF', 59), // Kanji.
        ('\uFF00', '\uFFEF', 68), // Letters as wide as kanji.
    ];

    /// <summary>The parts of <see cref="UnicodeParts"/> that are Japanese.</summary>
    private static readonly int[] JapaneseParts = [48, 49, 50, 59, 68];

    /// <summary>What the font is called: plain letters, figures, dashes and underscores.</summary>
    public required string Name { get; init; }

    /// <summary>The size it is written at for its pixels to be the game's.</summary>
    public required int Size { get; init; }

    /// <summary>How high the letters' cells are, in pixels.</summary>
    public required int Height { get; init; }

    /// <summary>The first row of a cell that a capital stands on and the row below its last; null for a font with no capitals, whose letters stand on their cells' foot.</summary>
    public required (int Top, int Foot)? Capitals { get; init; }

    /// <summary>Every character, a space among them.</summary>
    public required SortedDictionary<char, LetterShape> Letters { get; init; }

    /// <summary>How many colours the letters are drawn in, one at least.</summary>
    public required int Colours { get; init; }

    /// <summary>How many pixels further apart, or nearer, the second of a pair lies than the first's width keeps it, by the pair.</summary>
    public required IReadOnlyDictionary<string, int> Kerning { get; init; }

    /// <summary>How far a character the font lacks takes the next, in pixels.</summary>
    public required int MissingWidth { get; init; }

    /// <summary>How many units one of the letters' pixels is.</summary>
    private int Pixel => UnitsPerEm / Size;

    /// <summary>The row of a cell the letters stand on, counted down from its top.</summary>
    private int Baseline => Capitals?.Foot ?? Height;

    /// <summary>How far a line reaches above where its letters stand, in units.</summary>
    private int Ascent => Baseline * Pixel;

    /// <summary>How far a line reaches below where its letters stand, in units.</summary>
    private int Descent => (Height - Baseline) * Pixel;

    /// <summary>How many glyphs the font has: that of a character it lacks, and one of each character for each colour.</summary>
    private int GlyphCount => 1 + Letters.Count * Colours;

    /// <summary>One glyph, in units, up from where the letters stand and right from where the letter begins.</summary>
    /// <param name="Advance">How far it takes the next.</param>
    /// <param name="Lines">The closed lines of its outline, by their corners; none for one that draws nothing.</param>
    private sealed record Glyph(int Advance, IReadOnlyList<IReadOnlyList<(int X, int Y)>> Lines)
    {
        /// <summary>The corners of every line.</summary>
        public IEnumerable<(int X, int Y)> Corners => Lines.SelectMany(line => line);

        /// <summary>Whether it draws anything.</summary>
        public bool IsDrawn => Lines.Count > 0;

        /// <summary>Its left edge; 0 where it draws nothing, as the other edges are.</summary>
        public int Left => IsDrawn ? Corners.Min(corner => corner.X) : 0;

        /// <summary>Its right edge.</summary>
        public int Right => IsDrawn ? Corners.Max(corner => corner.X) : 0;

        /// <summary>Its lower edge.</summary>
        public int Bottom => IsDrawn ? Corners.Min(corner => corner.Y) : 0;

        /// <summary>Its upper edge.</summary>
        public int Top => IsDrawn ? Corners.Max(corner => corner.Y) : 0;
    }

    /// <summary>The font's file whole.</summary>
    /// <exception cref="InvalidDataException">A character is of no part of Unicode the writer knows.</exception>
    public byte[] Write()
    {
        Glyph[] glyphs = Glyphs();
        (byte[] outlines, byte[] places) = Outlines(glyphs);
        var tables = new SortedDictionary<string, byte[]>(StringComparer.Ordinal)
        {
            ["OS/2"] = Description(glyphs),
            ["cmap"] = CharacterMap(),
            ["glyf"] = outlines,
            ["head"] = Head(glyphs),
            ["hhea"] = LineMeasures(glyphs),
            ["hmtx"] = Widths(glyphs),
            ["loca"] = places,
            ["maxp"] = Counts(glyphs),
            ["name"] = Names(),
            ["post"] = GlyphNames(glyphs),
        };
        char[] characters = [.. Letters.Keys];
        if (Colours > 1)
            tables["GSUB"] = LayoutTables.Colours(characters.Length, Colours);
        if (Kerning.Count > 0)
        {
            tables["GPOS"] = LayoutTables.Kerning([.. Kerning.Select(pair =>
                (Array.BinarySearch(characters, pair.Key[0]) + 1, Array.BinarySearch(characters, pair.Key[1]) + 1, pair.Value * Pixel))], characters.Length, Colours);
        }

        return Assemble(tables);
    }

    /// <summary>Every glyph, in the order the file has them.</summary>
    private Glyph[] Glyphs()
    {
        var glyphs = new List<Glyph> { new(MissingWidth * Pixel, []) };
        for (int colour = 0; colour < Colours; colour++)
        {
            foreach (LetterShape letter in Letters.Values)
            {
                glyphs.Add(new Glyph(letter.Advance * Pixel, [.. PixelOutline.Of(letter.Drawing(colour))
                    .Select(line => (IReadOnlyList<(int X, int Y)>)[.. line.Select(corner => (corner.X * Pixel, (Baseline - corner.Y) * Pixel))])]));
            }
        }

        return [.. glyphs];
    }

    /// <summary>The glyphs' outlines, and where among them each begins, the last place being where they end (<c>glyf</c>, <c>loca</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private static (byte[] Outlines, byte[] Places) Outlines(Glyph[] glyphs)
    {
        TableBytes outlines = new(), places = new();
        foreach (Glyph glyph in glyphs)
        {
            places.Unsigned32((uint)outlines.Length);
            if (glyph.IsDrawn)
                WriteOutline(outlines, glyph);
            outlines.Align();
        }

        places.Unsigned32((uint)outlines.Length);
        return (outlines.ToArray(), places.ToArray());
    }

    /// <summary>Writes a glyph's outline: how many lines it has, its edges, where each line ends, and its corners, each by how far it lies from the one before.</summary>
    /// <param name="outlines">What it is written to.</param>
    /// <param name="glyph">A glyph that draws something.</param>
    private static void WriteOutline(TableBytes outlines, Glyph glyph)
    {
        // What a corner's flag says: that it is on the outline, as every corner is; that its distance is one byte; and, of
        // such a one, that it is not less than nothing, or of any other, that it is nothing and left out.
        const byte onOutline = 0x01, shortX = 0x02, shortY = 0x04, sameOrMoreX = 0x10, sameOrMoreY = 0x20;

        outlines.Signed16(glyph.Lines.Count);
        outlines.Signed16(glyph.Left);
        outlines.Signed16(glyph.Bottom);
        outlines.Signed16(glyph.Right);
        outlines.Signed16(glyph.Top);
        int last = -1;
        foreach (IReadOnlyList<(int X, int Y)> line in glyph.Lines)
        {
            last += line.Count;
            outlines.Unsigned16(last);
        }

        // It has no instructions: nothing of it needs moving to lie on the pixels.
        outlines.Unsigned16(0);
        TableBytes across = new(), up = new();
        (int X, int Y) before = (0, 0);
        foreach ((int X, int Y) corner in glyph.Corners)
        {
            outlines.Byte((byte)(onOutline | Distance(across, corner.X - before.X, shortX, sameOrMoreX) | Distance(up, corner.Y - before.Y, shortY, sameOrMoreY)));
            before = corner;
        }

        outlines.Bytes(across.ToArray());
        outlines.Bytes(up.ToArray());
    }

    /// <summary>Writes how far a corner lies from the one before, one way, and gives the flags that say how it is written.</summary>
    /// <param name="into">The distances that way.</param>
    /// <param name="distance">The distance in units; none is written for 0.</param>
    /// <param name="isShort">The flag of a distance of one byte.</param>
    /// <param name="sameOrMore">The flag of such a distance that is more than nothing, and of none.</param>
    private static int Distance(TableBytes into, int distance, byte isShort, byte sameOrMore)
    {
        if (distance == 0)
            return sameOrMore;
        if (Math.Abs(distance) <= byte.MaxValue)
        {
            into.Byte((byte)Math.Abs(distance));
            return distance > 0 ? isShort | sameOrMore : isShort;
        }

        into.Signed16(distance);
        return 0;
    }

    /// <summary>What the whole font is measured in, when it was made and the edges of all its glyphs together (<c>head</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private byte[] Head(Glyph[] glyphs)
    {
        var table = new TableBytes();
        table.Unsigned32(0x00010000);
        table.Unsigned32(0x00010000);
        table.Unsigned32(0); // What makes the file sum to its number, put in once the file is whole.
        table.Unsigned32(0x5F0F3CF5);
        table.Unsigned16(0b11); // Letters stand at 0, and each begins at 0.
        table.Unsigned16(UnitsPerEm);
        table.Signed64(Made);
        table.Signed64(Made);
        table.Signed16(glyphs.Min(glyph => glyph.Left));
        table.Signed16(glyphs.Min(glyph => glyph.Bottom));
        table.Signed16(glyphs.Max(glyph => glyph.Right));
        table.Signed16(glyphs.Max(glyph => glyph.Top));
        table.Unsigned16(0);
        table.Unsigned16(Size);
        table.Signed16(2);
        table.Signed16(1); // The outlines' places are numbers of four bytes.
        table.Signed16(0);
        return table.ToArray();
    }

    /// <summary>How high a line is, and how far glyphs reach along it (<c>hhea</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private byte[] LineMeasures(Glyph[] glyphs)
    {
        Glyph[] drawn = [.. glyphs.Where(glyph => glyph.IsDrawn)];
        var table = new TableBytes();
        table.Unsigned32(0x00010000);
        table.Signed16(Ascent);
        table.Signed16(-Descent);
        table.Signed16(0);
        table.Unsigned16(glyphs.Max(glyph => glyph.Advance));
        table.Signed16(drawn.Min(glyph => glyph.Left));
        table.Signed16(drawn.Min(glyph => glyph.Advance - glyph.Right));
        table.Signed16(drawn.Max(glyph => glyph.Right));
        table.Signed16(1); // The cursor stands upright: one up,
        table.Signed16(0); // none across.
        for (int unused = 0; unused < 6; unused++)
            table.Signed16(0);
        table.Unsigned16(glyphs.Length);
        return table.ToArray();
    }

    /// <summary>How far each glyph takes the next, and how far in it begins (<c>hmtx</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private static byte[] Widths(Glyph[] glyphs)
    {
        var table = new TableBytes();
        foreach (Glyph glyph in glyphs)
        {
            table.Unsigned16(glyph.Advance);
            table.Signed16(glyph.Left);
        }

        return table.ToArray();
    }

    /// <summary>How many glyphs there are, and the most lines and corners one has (<c>maxp</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private static byte[] Counts(Glyph[] glyphs)
    {
        var table = new TableBytes();
        table.Unsigned32(0x00010000);
        table.Unsigned16(glyphs.Length);
        table.Unsigned16(glyphs.Max(glyph => glyph.Corners.Count()));
        table.Unsigned16(glyphs.Max(glyph => glyph.Lines.Count));
        table.Unsigned16(0);
        table.Unsigned16(0);
        table.Unsigned16(2); // As every font without instructions says.
        for (int unused = 0; unused < 8; unused++)
            table.Unsigned16(0);
        return table.ToArray();
    }

    /// <summary>What a program choosing or laying a font asks of it: its weight, its scripts, its line again, its capitals (<c>OS/2</c>).</summary>
    /// <param name="glyphs">Every glyph.</param>
    private byte[] Description(Glyph[] glyphs)
    {
        const int regular = 1 << 6, lineAsWritten = 1 << 7;
        var parts = new uint[4];
        bool isJapanese = false;
        foreach (char character in Letters.Keys)
        {
            int at = Array.FindIndex(UnicodeParts, part => character >= part.First && character <= part.Last);
            if (at < 0)
                throw new InvalidDataException($"The font {Name} has the character {character} (U+{(int)character:X4}), of a part of Unicode it has no number for.");
            int part = UnicodeParts[at].Part;
            parts[part / 32] |= 1u << (part % 32);
            isJapanese |= JapaneseParts.Contains(part);
        }

        int[] widths = [.. glyphs.Select(glyph => glyph.Advance).Where(width => width > 0)];
        int capitals = Capitals is { } stand ? (stand.Foot - stand.Top) * Pixel : 0;
        var table = new TableBytes();
        table.Unsigned16(4);
        table.Signed16((int)Math.Round(widths.Average()));
        table.Unsigned16(400); // Neither light nor bold,
        table.Unsigned16(5);   // neither narrow nor wide,
        table.Unsigned16(0);   // and free to be put in a document.
        foreach (int half in (int[])[UnitsPerEm / 2, UnitsPerEm / 2, 0, UnitsPerEm / 8, UnitsPerEm / 2, UnitsPerEm / 2, 0, UnitsPerEm / 2])
            table.Signed16(half); // Letters set below and above the line: half as big.
        table.Signed16(Pixel);        // A line through the letters: a pixel thick,
        table.Signed16(Ascent / 2);   // halfway up.
        table.Signed16(0);
        table.Bytes(new byte[10]);
        foreach (uint part in parts)
            table.Unsigned32(part);
        table.Tag("SMRB");
        table.Unsigned16(regular | lineAsWritten);
        table.Unsigned16(Letters.Keys.First());
        table.Unsigned16(Letters.Keys.Last());
        table.Signed16(Ascent);
        table.Signed16(-Descent);
        table.Signed16(0);
        table.Unsigned16(Ascent);
        table.Unsigned16(Descent);
        table.Unsigned32(isJapanese ? 1u | 1u << 17 : 1u); // The old Windows character sets it is for: western, and Japanese.
        table.Unsigned32(0);
        table.Signed16(0); // It says nothing of small letters.
        table.Signed16(capitals);
        table.Unsigned16(0);
        table.Unsigned16(' ');
        table.Unsigned16(Kerning.Count > 0 ? 2 : 1);
        return table.ToArray();
    }

    /// <summary>
    /// The glyph each character stands for (<c>cmap</c>), once, for the two ways a program may ask for Unicode: each run of
    /// characters that follow one another, whose glyphs do too, by its first and last and how far its glyphs lie from it.
    /// </summary>
    private byte[] CharacterMap()
    {
        var runs = new List<(int First, int Last, int Glyph)>();
        int glyph = 1;
        foreach (char character in Letters.Keys)
        {
            if (runs.Count > 0 && runs[^1].Last == character - 1)
                runs[^1] = runs[^1] with { Last = character };
            else
                runs.Add((character, character, glyph));
            glyph++;
        }

        runs.Add((0xFFFF, 0xFFFF, 0)); // The last run is always of this one, which is no character.
        int power = BitOperations.Log2((uint)runs.Count), searched = 2 << power;
        var table = new TableBytes();
        table.Unsigned16(0);
        table.Unsigned16(2);
        foreach ((int platform, int encoding) in ((int, int)[])[(0, 3), (3, 1)])
        {
            table.Unsigned16(platform);
            table.Unsigned16(encoding);
            table.Unsigned32(4 + 2 * 8);
        }

        table.Unsigned16(4);
        table.Unsigned16(16 + 8 * runs.Count);
        table.Unsigned16(0);
        table.Unsigned16(2 * runs.Count);
        table.Unsigned16(searched);
        table.Unsigned16(power);
        table.Unsigned16(2 * runs.Count - searched);
        foreach ((_, int last, _) in runs)
            table.Unsigned16(last);
        table.Unsigned16(0);
        foreach ((int first, _, _) in runs)
            table.Unsigned16(first);
        foreach ((int first, _, int begins) in runs)
            table.Unsigned16((begins - first) & 0xFFFF);
        foreach (var _ in runs)
            table.Unsigned16(0);
        return table.ToArray();
    }

    /// <summary>What the font is called, in each of the ways a program asks (<c>name</c>).</summary>
    private byte[] Names()
    {
        // By number: the family, its style, what tells it from any other, both together, its version, and its name for a printer.
        (int Number, string Text)[] names = [(1, Name), (2, "Regular"), (3, $"Super Metroid: Rebirth {Name}"), (4, Name), (5, "Version 1.000"), (6, Name)];
        TableBytes table = new(), texts = new();
        table.Unsigned16(0);
        table.Unsigned16(names.Length);
        table.Unsigned16(6 + 12 * names.Length);
        foreach ((int number, string text) in names)
        {
            byte[] written = Encoding.BigEndianUnicode.GetBytes(text);
            table.Unsigned16(3);
            table.Unsigned16(1);
            table.Unsigned16(0x0409); // In English.
            table.Unsigned16(number);
            table.Unsigned16(written.Length);
            table.Unsigned16(texts.Length);
            texts.Bytes(written);
        }

        table.Bytes(texts.ToArray());
        return table.ToArray();
    }

    /// <summary>
    /// What each glyph is called, for whoever opens the font to change it (<c>post</c>): by its character's number, and the
    /// feature that puts it in the letter's place.
    /// </summary>
    /// <param name="glyphs">Every glyph.</param>
    private byte[] GlyphNames(Glyph[] glyphs)
    {
        // Numbers below this are of names every font shares, the first being that of a character the font lacks.
        const int own = 258;
        var table = new TableBytes();
        table.Unsigned32(0x00020000);
        table.Unsigned32(0);
        table.Signed16(-Pixel); // A line under the letters: a pixel below them, and a pixel thick.
        table.Signed16(Pixel);
        table.Unsigned32(Kerning.Count == 0 && glyphs.All(glyph => glyph.Advance == glyphs[0].Advance) ? 1u : 0u);
        for (int unused = 0; unused < 4; unused++)
            table.Unsigned32(0);
        table.Unsigned16(GlyphCount);
        table.Unsigned16(0);
        for (int glyph = 1; glyph < GlyphCount; glyph++)
            table.Unsigned16(own + glyph - 1);
        for (int colour = 0; colour < Colours; colour++)
        {
            foreach (char character in Letters.Keys)
            {
                byte[] name = Encoding.ASCII.GetBytes($"uni{(int)character:X4}{(colour == 0 ? "" : "." + LetteringFont.ColourFeatures[colour - 1])}");
                table.Byte(checked((byte)name.Length));
                table.Bytes(name);
            }
        }

        return table.ToArray();
    }

    /// <summary>The file: a list of its tables in the order of their names, each with its sum, its place and its length, and then the tables.</summary>
    /// <param name="tables">Every table, by its name.</param>
    private static byte[] Assemble(SortedDictionary<string, byte[]> tables)
    {
        int power = BitOperations.Log2((uint)tables.Count), searched = 16 << power;
        var file = new TableBytes();
        file.Unsigned32(0x00010000);
        file.Unsigned16(tables.Count);
        file.Unsigned16(searched);
        file.Unsigned16(power);
        file.Unsigned16(16 * tables.Count - searched);
        int place = 12 + 16 * tables.Count, headPlace = 0;
        foreach ((string name, byte[] table) in tables)
        {
            if (name == "head")
                headPlace = place;
            file.Tag(name);
            file.Unsigned32(Sum(table));
            file.Unsigned32((uint)place);
            file.Unsigned32((uint)table.Length);
            place += (table.Length + 3) / 4 * 4;
        }

        foreach (byte[] table in tables.Values)
        {
            file.Bytes(table);
            file.Align();
        }

        byte[] whole = file.ToArray();
        BinaryPrimitives.WriteUInt32BigEndian(whole.AsSpan(headPlace + 8), unchecked(WholeChecksum - Sum(whole)));
        return whole;
    }

    /// <summary>The sum of <paramref name="bytes"/> taken four at a time as numbers, those past the end as 0, with what four bytes cannot hold let go.</summary>
    /// <param name="bytes">A table, or the whole file.</param>
    private static uint Sum(byte[] bytes)
    {
        uint sum = 0;
        Span<byte> four = stackalloc byte[4];
        for (int at = 0; at < bytes.Length; at += 4)
        {
            four.Clear();
            bytes.AsSpan(at, Math.Min(4, bytes.Length - at)).CopyTo(four);
            sum = unchecked(sum + BinaryPrimitives.ReadUInt32BigEndian(four));
        }

        return sum;
    }
}
