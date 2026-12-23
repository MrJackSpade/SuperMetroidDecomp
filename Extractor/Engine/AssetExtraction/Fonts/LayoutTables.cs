namespace SuperMetroid.AssetExtraction.Engine.Fonts;

/// <summary>
/// The tables of a font that change a line of glyphs as it is laid: which glyphs a feature puts in place of the letters
/// (<c>GSUB</c>), and how much nearer or further apart a pair lies (<c>GPOS</c>).
/// </summary>
/// <remarks>
/// Both count on the order of the font's glyphs (<see cref="TrueTypeFont"/>): after the first, every character's glyph in one
/// colour, then every character's in the next, so that a character's glyph in one colour lies as many glyphs after its
/// letter as the font has characters. Both tables are for every script there is, as the font's letters are of several.
/// </remarks>
internal static class LayoutTables
{
    /// <summary>
    /// The substitutions: for each colour after the first, a feature (<see cref="LetteringFont.ColourFeatures"/>) that puts
    /// every character's glyph of that colour in the letter's place. One that draws nothing in the colour is put there too,
    /// so that with a feature on, nothing of the letters is left.
    /// </summary>
    /// <param name="characters">How many characters the font has.</param>
    /// <param name="colours">How many colours its letters are drawn in, two at least.</param>
    public static byte[] Colours(int characters, int colours)
    {
        var lookups = new List<byte[]>();
        for (int colour = 1; colour < colours; colour++)
        {
            // Every glyph from the first letter's to the last's is changed for the one as far after it.
            var changes = new TableBytes();
            changes.Unsigned16(1);
            changes.Unsigned16(6);
            changes.Signed16(colour * characters);
            changes.Unsigned16(2);
            changes.Unsigned16(1);
            changes.Unsigned16(1);
            changes.Unsigned16(characters);
            changes.Unsigned16(0);
            lookups.Add(changes.ToArray());
        }

        return Table([.. LetteringFont.ColourFeatures.Take(colours - 1)], kind: 1, lookups);
    }

    /// <summary>
    /// The kerning, a feature that is on unless it is turned off: each pair's first glyph takes the second further or nearer,
    /// in every colour alike, so that the colours of a word lie over one another. The whole distance is the first's, and none
    /// of it is shared with the second, so it stays a whole number of pixels.
    /// </summary>
    /// <param name="pairs">Each pair of glyphs, those of the letters themselves, with the distance in the font's units.</param>
    /// <param name="characters">How many characters the font has.</param>
    /// <param name="colours">How many colours its letters are drawn in, one at least.</param>
    public static byte[] Kerning(IReadOnlyList<(int First, int Second, int Distance)> pairs, int characters, int colours)
    {
        (int First, (int Second, int Distance)[] After)[] firsts =
        [
            .. Enumerable.Range(0, colours)
                .SelectMany(colour => pairs.Select(pair => (First: pair.First + colour * characters, Second: pair.Second + colour * characters, pair.Distance)))
                .GroupBy(pair => pair.First).OrderBy(same => same.Key)
                .Select(same => (same.Key, same.Select(pair => (pair.Second, pair.Distance)).OrderBy(after => after.Second).ToArray())),
        ];

        // The list of first glyphs comes after the head, and then what each is followed by, in the same order.
        int listed = 10 + 2 * firsts.Length, place = listed + 4 + 2 * firsts.Length;
        var kerning = new TableBytes();
        kerning.Unsigned16(1);
        kerning.Unsigned16(listed);
        kerning.Unsigned16(0x0004); // Of the first glyph, how far it takes the next is changed,
        kerning.Unsigned16(0);      // and of the second nothing.
        kerning.Unsigned16(firsts.Length);
        foreach ((_, (int, int)[] after) in firsts)
        {
            kerning.Unsigned16(place);
            place += 2 + 4 * after.Length;
        }

        kerning.Unsigned16(1);
        kerning.Unsigned16(firsts.Length);
        foreach ((int first, _) in firsts)
            kerning.Unsigned16(first);
        foreach ((_, (int Second, int Distance)[] after) in firsts)
        {
            kerning.Unsigned16(after.Length);
            foreach ((int second, int distance) in after)
            {
                kerning.Unsigned16(second);
                kerning.Signed16(distance);
            }
        }

        return Table(["kern"], kind: 2, [kerning.ToArray()]);
    }

    /// <summary>
    /// A table of <paramref name="features"/>, each doing the one of <paramref name="lookups"/> in its place, for every
    /// script and language. The two tables are laid out alike: the scripts, the features, and what the features do.
    /// </summary>
    /// <param name="features">The features' names, in the order of the alphabet.</param>
    /// <param name="kind">What the lookups are, as the table numbers its kinds.</param>
    /// <param name="lookups">What each feature does.</param>
    private static byte[] Table(string[] features, int kind, IReadOnlyList<byte[]> lookups)
    {
        const int head = 10;

        // One script, the one for any the font does not name, with one language, the same.
        var scripts = new TableBytes();
        scripts.Unsigned16(1);
        scripts.Tag("DFLT");
        scripts.Unsigned16(8);
        scripts.Unsigned16(4);
        scripts.Unsigned16(0);
        scripts.Unsigned16(0);
        scripts.Unsigned16(0xFFFF); // No feature is always on.
        scripts.Unsigned16(features.Length);
        for (int feature = 0; feature < features.Length; feature++)
            scripts.Unsigned16(feature);

        var named = new TableBytes();
        named.Unsigned16(features.Length);
        for (int feature = 0; feature < features.Length; feature++)
        {
            named.Tag(features[feature]);
            named.Unsigned16(2 + 6 * features.Length + 6 * feature);
        }

        for (int feature = 0; feature < features.Length; feature++)
        {
            named.Unsigned16(0);
            named.Unsigned16(1);
            named.Unsigned16(feature);
        }

        var done = new TableBytes();
        done.Unsigned16(lookups.Count);
        int place = 2 + 2 * lookups.Count;
        foreach (byte[] lookup in lookups)
        {
            done.Unsigned16(place);
            place += 8 + lookup.Length;
        }

        foreach (byte[] lookup in lookups)
        {
            done.Unsigned16(kind);
            done.Unsigned16(0);
            done.Unsigned16(1);
            done.Unsigned16(8);
            done.Bytes(lookup);
        }

        var table = new TableBytes();
        table.Unsigned32(0x00010000);
        table.Unsigned16(head);
        table.Unsigned16(head + scripts.Length);
        table.Unsigned16(head + scripts.Length + named.Length);
        table.Bytes(scripts.ToArray());
        table.Bytes(named.ToArray());
        table.Bytes(done.ToArray());
        return table.ToArray();
    }
}
