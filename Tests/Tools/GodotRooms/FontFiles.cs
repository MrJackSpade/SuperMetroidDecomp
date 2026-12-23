using System.Buffers.Binary;
using System.Text;

namespace GodotRooms;

/// <summary>
/// Reads which characters the font files the asset extractor writes have, and how wide each is (#5395).
/// </summary>
/// <remarks>
/// A TrueType file is a list of tables, each with its name and its place in the file, and then the tables. Four of them are
/// read: the glyph each character stands for (<c>cmap</c>), how far each glyph takes the next (<c>hmtx</c>), how many glyphs
/// that says it of (<c>hhea</c>), and how many units the font's size is (<c>head</c>). Of the forms a <c>cmap</c> may have,
/// the one the extractor writes is read, format 4: runs of characters that follow one another. Any other is an error, as is
/// a table that is missing or cut short.
/// </remarks>
internal static class FontFiles
{
    /// <summary>What a TrueType file begins with.</summary>
    private const uint TrueType = 0x00010000;

    /// <summary>A part of a font file, whose numbers are written their highest byte first.</summary>
    /// <param name="File">The font file's path, for what is wrong with it.</param>
    /// <param name="Name">What the part is called, for the same.</param>
    /// <param name="Bytes">The part's bytes.</param>
    private sealed record Part(string File, string Name, ReadOnlyMemory<byte> Bytes)
    {
        /// <summary>The number of two bytes at a place.</summary>
        /// <param name="at">How many bytes into the part it is.</param>
        public int Unsigned16(int at) => BinaryPrimitives.ReadUInt16BigEndian(Slice(at, 2).Span);

        /// <summary>The number of four bytes at a place.</summary>
        /// <param name="at">How many bytes into the part it is.</param>
        public uint Unsigned32(int at) => BinaryPrimitives.ReadUInt32BigEndian(Slice(at, 4).Span);

        /// <summary>The four letters at a place, as a table's name is written.</summary>
        /// <param name="at">How many bytes into the part they are.</param>
        public string Tag(int at) => Encoding.ASCII.GetString(Slice(at, 4).Span);

        /// <summary>Some of the part's bytes.</summary>
        /// <param name="at">How many bytes into the part they begin.</param>
        /// <param name="length">How many they are.</param>
        /// <exception cref="InvalidDataException">The part does not reach so far.</exception>
        public ReadOnlyMemory<byte> Slice(long at, long length) => at >= 0 && length >= 0 && at + length <= Bytes.Length
            ? Bytes.Slice((int)at, (int)length)
            : throw new InvalidDataException($"{File}: {Name} is {Bytes.Length} bytes long, and {length} bytes at {at} are asked of it.");
    }

    /// <summary>Every character a font has, with how far it takes the next, in pixels.</summary>
    /// <param name="path">The TrueType file's path on the disk.</param>
    /// <param name="size">The size the font is drawn at, in pixels.</param>
    /// <exception cref="InvalidDataException">The file is not a TrueType file, or not one of the form this reads.</exception>
    public static Dictionary<string, double> Widths(string path, int size)
    {
        Dictionary<string, Part> tables = Tables(path);
        Part Table(string name) => tables.TryGetValue(name, out Part? table) ? table : throw new InvalidDataException($"{path} has no {name} table.");
        Part widths = Table("hmtx");
        int unitsPerEm = Table("head").Unsigned16(18), widthCount = Table("hhea").Unsigned16(34);
        if (unitsPerEm == 0 || widthCount == 0)
            throw new InvalidDataException($"{path} says its size is {unitsPerEm} units and that it has the widths of {widthCount} glyphs; neither can be 0.");

        var found = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach ((char character, int glyph) in Glyphs(Table("cmap")))
        {
            // Every glyph past the last with a width of its own is as wide as that one.
            int advance = widths.Unsigned16(4 * Math.Min(glyph, widthCount - 1));
            found[character.ToString()] = (double)advance * size / unitsPerEm;
        }
        return found;
    }

    /// <summary>A font file's tables, by their names.</summary>
    /// <param name="path">The file's path on the disk.</param>
    private static Dictionary<string, Part> Tables(string path)
    {
        var file = new Part(path, "the file", File.ReadAllBytes(path));
        if (file.Bytes.Length < 4 || file.Unsigned32(0) != TrueType)
            throw new InvalidDataException($"{path} is not a TrueType file.");
        var tables = new Dictionary<string, Part>(StringComparer.Ordinal);
        for (int index = 0; index < file.Unsigned16(4); index++)
        {
            // Each is told of by its name, its sum, its place and its length.
            int entry = 12 + 16 * index;
            string name = file.Tag(entry);
            tables[name] = new Part(path, $"its {name} table", file.Slice(file.Unsigned32(entry + 8), file.Unsigned32(entry + 12)));
        }
        return tables;
    }

    /// <summary>Every character a font has a glyph for, with the glyph's number, by each of the ways its map is given.</summary>
    /// <param name="map">The font's <c>cmap</c> table.</param>
    private static IEnumerable<(char Character, int Glyph)> Glyphs(Part map)
    {
        // The ways a program may ask share one list of runs where they say the same, which is then read once.
        var places = new HashSet<uint>();
        for (int index = 0; index < map.Unsigned16(2); index++)
        {
            int entry = 4 + 8 * index, platform = map.Unsigned16(entry), encoding = map.Unsigned16(entry + 2);
            if ((platform, encoding) is not ((0, _) or (3, 1)))
                throw new InvalidDataException($"{map.File}: {map.Name} is for platform {platform}, encoding {encoding}, which is not Unicode as this reads it.");
            places.Add(map.Unsigned32(entry + 4));
        }
        return places.SelectMany(place => Runs(map with { Bytes = map.Slice(place, map.Bytes.Length - place) }));
    }

    /// <summary>Every character of a map in format 4 that has a glyph, with the glyph's number.</summary>
    /// <param name="map">The <c>cmap</c> table from where the map begins.</param>
    private static IEnumerable<(char Character, int Glyph)> Runs(Part map)
    {
        int format = map.Unsigned16(0);
        if (format != 4)
            throw new InvalidDataException($"{map.File}: {map.Name} is in format {format}, and only format 4 is read.");

        // Four lists, a number of two bytes for each run in each: its last character, its first, how far its glyphs lie from
        // its characters, and where its glyphs are listed. Two bytes of nothing follow the first list.
        int listLength = map.Unsigned16(6);
        int lasts = 14, firsts = lasts + listLength + 2, distances = firsts + listLength, lists = distances + listLength;
        for (int run = 0; run < listLength; run += 2)
        {
            int first = map.Unsigned16(firsts + run), last = map.Unsigned16(lasts + run);
            int distance = map.Unsigned16(distances + run), list = map.Unsigned16(lists + run);
            for (int character = first; character <= last; character++)
            {
                // A run with no list has its glyphs in the characters' own order; a list's place is counted from where it is given.
                int glyph = list == 0 ? character : map.Unsigned16(lists + run + list + 2 * (character - first));
                if (list == 0 || glyph != 0)
                    glyph = (glyph + distance) & 0xFFFF;
                // Glyph 0 is that of a character the font has not.
                if (glyph != 0)
                    yield return ((char)character, glyph);
            }
        }
    }
}
