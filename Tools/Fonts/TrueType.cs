using System.Buffers.Binary;
using System.Text;

namespace Fonts;

/// <summary>A point of a glyph's outline: where it is, and whether the outline passes through it or is only drawn toward it.</summary>
/// <param name="X">How far right of the glyph's origin it is, in the font's units.</param>
/// <param name="Y">How far over the baseline it is, in the same.</param>
/// <param name="OnCurve">Whether the outline passes through it.</param>
internal readonly record struct OutlinePoint(int X, int Y, bool OnCurve);

/// <summary>One part of a composite glyph: the glyph it is made of, moved by an offset and transformed.</summary>
/// <param name="Glyph">The number of the glyph it is made of.</param>
/// <param name="Dx">How far right it is moved, in the font's units.</param>
/// <param name="Dy">How far up it is moved.</param>
/// <param name="Xx">How much of a point's own X its X becomes: 1 with the other three 0, 0 and 1 leaves it as it is.</param>
/// <param name="Xy">How much of a point's own X is added to its Y.</param>
/// <param name="Yx">How much of a point's own Y is added to its X.</param>
/// <param name="Yy">How much of a point's own Y its Y becomes.</param>
internal sealed record Component(int Glyph, double Dx, double Dy, double Xx, double Xy, double Yx, double Yy);

/// <summary>
/// A glyph of a TrueType font: its outline's contours and its components, and its bytes as the font holds them, which a
/// glyph read from the font is written back as.
/// </summary>
internal sealed class Glyph
{
    /// <summary>Its own closed contours, each its points in order; none for a composite glyph, or one that draws nothing.</summary>
    public List<List<OutlinePoint>> Contours { get; } = [];

    /// <summary>The glyphs a composite one is made of, in the order they are drawn; none for any other.</summary>
    public List<Component> Components { get; } = [];

    /// <summary>The glyph's bytes as the font holds them; none for a glyph made here, which is written from its contours.</summary>
    public byte[]? Data { get; init; }

    /// <summary>Whether it is made of other glyphs.</summary>
    public bool IsComposite => Components.Count > 0;
}

/// <summary>
/// A TrueType font, read and written whole: its glyphs, their advances and side bearings, and the Unicode characters its
/// character maps give them, which the font's tools add to; every other table is kept as it is. It reads the fonts the
/// game's lettering comes from: character maps of formats 4 and 12, and names of glyphs in post format 3, none.
/// </summary>
internal sealed class TrueTypeFont
{
    /// <summary>The font's tables, by their four letters: as they were read, but for those written anew.</summary>
    private readonly SortedDictionary<string, byte[]> _tables = new(StringComparer.Ordinal);

    /// <summary>Its character maps: whose characters each is of, how it is written, and the glyph of each character.</summary>
    private readonly List<(ushort Platform, ushort Encoding, int Format, SortedDictionary<int, int> Map)> _characterMaps = [];

    /// <summary>Its glyphs, each at the place of its number; none of a font of pictures.</summary>
    public List<Glyph> Glyphs { get; } = [];

    /// <summary>Each glyph's advance and left side bearing, in the font's units.</summary>
    public List<(int Advance, int LeftSideBearing)> Metrics { get; } = [];

    /// <summary>How far over the baseline a line of it reaches, in the font's units.</summary>
    public int Ascent => BinaryPrimitives.ReadInt16BigEndian(_tables["hhea"].AsSpan(4));

    /// <summary>How far under the baseline a line of it reaches, in the same, under 0.</summary>
    public int Descent => BinaryPrimitives.ReadInt16BigEndian(_tables["hhea"].AsSpan(6));

    /// <summary>Reads a font's file.</summary>
    /// <param name="path">The file's path.</param>
    /// <exception cref="NotSupportedException">It has a character map or a composite glyph of a kind that is not read.</exception>
    public static TrueTypeFont Read(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        var font = new TrueTypeFont();
        int count = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(4));
        for (int at = 0; at < count; at++)
        {
            ReadOnlySpan<byte> entry = data.AsSpan(12 + 16 * at, 16);
            string tag = Encoding.ASCII.GetString(entry[..4]);
            int offset = checked((int)BinaryPrimitives.ReadUInt32BigEndian(entry[8..]));
            int length = checked((int)BinaryPrimitives.ReadUInt32BigEndian(entry[12..]));
            font._tables[tag] = data.AsSpan(offset, length).ToArray();
        }
        // A font of pictures, as one of coloured flags, has no outlines: only its characters are read.
        if (font._tables.ContainsKey("glyf"))
        {
            font.ReadGlyphs();
            font.ReadMetrics();
        }
        font.ReadCharacterMaps();
        return font;
    }

    /// <summary>Reads every glyph, each from where the font's table of offsets says it is; one of no bytes draws nothing.</summary>
    private void ReadGlyphs()
    {
        int glyphs = BinaryPrimitives.ReadUInt16BigEndian(_tables["maxp"].AsSpan(4));
        bool longOffsets = BinaryPrimitives.ReadInt16BigEndian(_tables["head"].AsSpan(50)) == 1;
        byte[] loca = _tables["loca"], glyf = _tables["glyf"];
        int Offset(int index) => longOffsets
            ? checked((int)BinaryPrimitives.ReadUInt32BigEndian(loca.AsSpan(4 * index)))
            : BinaryPrimitives.ReadUInt16BigEndian(loca.AsSpan(2 * index)) * 2;
        for (int index = 0; index < glyphs; index++)
        {
            int start = Offset(index), end = Offset(index + 1);
            byte[] data = glyf.AsSpan(start, end - start).ToArray();
            var glyph = new Glyph { Data = data };
            if (data.Length > 0)
                Decode(data, glyph);
            Glyphs.Add(glyph);
        }
    }

    /// <summary>Reads a glyph's contours, or its components.</summary>
    /// <param name="data">The glyph's bytes, at least its header's ten.</param>
    /// <param name="glyph">What they are added to.</param>
    private static void Decode(byte[] data, Glyph glyph)
    {
        short contours = BinaryPrimitives.ReadInt16BigEndian(data);
        int at = 10;
        if (contours < 0)
        {
            DecodeComposite(data, at, glyph);
            return;
        }
        var ends = new int[contours];
        for (int contour = 0; contour < contours; contour++, at += 2)
            ends[contour] = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(at));
        int points = contours > 0 ? ends[^1] + 1 : 0;
        at += 2 + BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(at));
        var flags = new byte[points];
        for (int point = 0; point < points;)
        {
            byte flag = data[at++];
            flags[point++] = flag;
            if ((flag & 0x08) != 0)
            {
                for (int repeat = data[at++]; repeat > 0; repeat--)
                    flags[point++] = flag;
            }
        }
        int[] xs = Coordinates(data, ref at, flags, 0x02, 0x10);
        int[] ys = Coordinates(data, ref at, flags, 0x04, 0x20);
        int first = 0;
        foreach (int end in ends)
        {
            glyph.Contours.Add([.. Enumerable.Range(first, end - first + 1).Select(point => new OutlinePoint(xs[point], ys[point], (flags[point] & 0x01) != 0))]);
            first = end + 1;
        }
    }

    /// <summary>Reads one coordinate of every point of a glyph, each kept as its change from the point before.</summary>
    /// <param name="data">The glyph's bytes.</param>
    /// <param name="at">Where the coordinates begin, moved to where they end.</param>
    /// <param name="flags">Each point's flags.</param>
    /// <param name="isShort">The flag of a change of one byte, with no sign of its own.</param>
    /// <param name="sameOrPositive">The flag that such a change is to the right or up; and, with no such change, that there is none at all.</param>
    private static int[] Coordinates(byte[] data, ref int at, byte[] flags, byte isShort, byte sameOrPositive)
    {
        var values = new int[flags.Length];
        int value = 0;
        for (int point = 0; point < flags.Length; point++)
        {
            byte flag = flags[point];
            if ((flag & isShort) != 0)
                value += (flag & sameOrPositive) != 0 ? data[at++] : -data[at++];
            else if ((flag & sameOrPositive) == 0)
            {
                value += BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(at));
                at += 2;
            }
            values[point] = value;
        }
        return values;
    }

    /// <summary>Reads the components of a composite glyph.</summary>
    /// <param name="data">The glyph's bytes.</param>
    /// <param name="at">Where the first component begins.</param>
    /// <param name="glyph">What they are added to.</param>
    /// <exception cref="NotSupportedException">One is placed by matching two points, and not by an offset.</exception>
    private static void DecodeComposite(byte[] data, int at, Glyph glyph)
    {
        const int argumentsAreWords = 0x0001, argumentsAreOffsets = 0x0002, haveScale = 0x0008, moreComponents = 0x0020, haveXAndYScale = 0x0040, haveTwoByTwo = 0x0080;
        int flags;
        do
        {
            flags = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(at));
            int component = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(at + 2));
            at += 4;
            if ((flags & argumentsAreOffsets) == 0)
                throw new NotSupportedException("A composite glyph whose parts are placed by matching points is not read.");
            int dx, dy;
            if ((flags & argumentsAreWords) != 0)
            {
                dx = BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(at));
                dy = BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(at + 2));
                at += 4;
            }
            else
            {
                dx = (sbyte)data[at];
                dy = (sbyte)data[at + 1];
                at += 2;
            }
            double F2Dot14(int offset) => BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(offset)) / 16384.0;
            double xx = 1, xy = 0, yx = 0, yy = 1;
            if ((flags & haveScale) != 0)
            {
                xx = yy = F2Dot14(at);
                at += 2;
            }
            else if ((flags & haveXAndYScale) != 0)
            {
                xx = F2Dot14(at);
                yy = F2Dot14(at + 2);
                at += 4;
            }
            else if ((flags & haveTwoByTwo) != 0)
            {
                xx = F2Dot14(at);
                xy = F2Dot14(at + 2);
                yx = F2Dot14(at + 4);
                yy = F2Dot14(at + 6);
                at += 8;
            }
            glyph.Components.Add(new Component(component, dx, dy, xx, xy, yx, yy));
        }
        while ((flags & moreComponents) != 0);
    }

    /// <summary>Reads each glyph's advance and left side bearing; those past the last advance the font gives have that one.</summary>
    private void ReadMetrics()
    {
        int long_ = BinaryPrimitives.ReadUInt16BigEndian(_tables["hhea"].AsSpan(34));
        byte[] hmtx = _tables["hmtx"];
        int advance = 0;
        for (int index = 0; index < Glyphs.Count; index++)
        {
            int leftSideBearing;
            if (index < long_)
            {
                advance = BinaryPrimitives.ReadUInt16BigEndian(hmtx.AsSpan(4 * index));
                leftSideBearing = BinaryPrimitives.ReadInt16BigEndian(hmtx.AsSpan(4 * index + 2));
            }
            else
                leftSideBearing = BinaryPrimitives.ReadInt16BigEndian(hmtx.AsSpan(4 * long_ + 2 * (index - long_)));
            Metrics.Add((advance, leftSideBearing));
        }
    }

    /// <summary>Reads every character map the font has.</summary>
    /// <exception cref="NotSupportedException">One is of another format than 4 or 12.</exception>
    private void ReadCharacterMaps()
    {
        byte[] cmap = _tables["cmap"];
        int count = BinaryPrimitives.ReadUInt16BigEndian(cmap.AsSpan(2));
        for (int at = 0; at < count; at++)
        {
            ushort platform = BinaryPrimitives.ReadUInt16BigEndian(cmap.AsSpan(4 + 8 * at));
            ushort encoding = BinaryPrimitives.ReadUInt16BigEndian(cmap.AsSpan(6 + 8 * at));
            int offset = checked((int)BinaryPrimitives.ReadUInt32BigEndian(cmap.AsSpan(8 + 8 * at)));
            int format = BinaryPrimitives.ReadUInt16BigEndian(cmap.AsSpan(offset));
            SortedDictionary<int, int> map = format switch
            {
                4 => ReadFormat4(cmap.AsSpan(offset)),
                12 => ReadFormat12(cmap.AsSpan(offset)),
                _ => throw new NotSupportedException($"A character map of format {format} is not read: only formats 4 and 12 are."),
            };
            _characterMaps.Add((platform, encoding, format, map));
        }
    }

    /// <summary>The glyph of each character of a map of format 4, one of segments of characters up to 0xFFFE.</summary>
    /// <param name="table">The font's bytes from where the map begins.</param>
    /// <returns>The glyphs by their characters, those with none left out.</returns>
    private static SortedDictionary<int, int> ReadFormat4(ReadOnlySpan<byte> table)
    {
        var map = new SortedDictionary<int, int>();
        int segments = BinaryPrimitives.ReadUInt16BigEndian(table[6..]) / 2;
        int ends = 14, starts = ends + 2 * segments + 2, deltas = starts + 2 * segments, rangeOffsets = deltas + 2 * segments;
        for (int segment = 0; segment < segments; segment++)
        {
            int end = BinaryPrimitives.ReadUInt16BigEndian(table[(ends + 2 * segment)..]);
            int start = BinaryPrimitives.ReadUInt16BigEndian(table[(starts + 2 * segment)..]);
            int delta = BinaryPrimitives.ReadInt16BigEndian(table[(deltas + 2 * segment)..]);
            int rangeOffset = BinaryPrimitives.ReadUInt16BigEndian(table[(rangeOffsets + 2 * segment)..]);
            for (int code = start; code <= end && code != 0xFFFF; code++)
            {
                int glyph;
                if (rangeOffset == 0)
                    glyph = (code + delta) & 0xFFFF;
                else
                {
                    int at = rangeOffsets + 2 * segment + rangeOffset + 2 * (code - start);
                    glyph = BinaryPrimitives.ReadUInt16BigEndian(table[at..]);
                    if (glyph != 0)
                        glyph = (glyph + delta) & 0xFFFF;
                }
                if (glyph != 0)
                    map[code] = glyph;
            }
        }
        return map;
    }

    /// <summary>The glyph of each character of a map of format 12, one of groups of any characters.</summary>
    /// <param name="table">The font's bytes from where the map begins.</param>
    private static SortedDictionary<int, int> ReadFormat12(ReadOnlySpan<byte> table)
    {
        var map = new SortedDictionary<int, int>();
        long groups = BinaryPrimitives.ReadUInt32BigEndian(table[12..]);
        for (int group = 0; group < groups; group++)
        {
            ReadOnlySpan<byte> entry = table[(16 + 12 * group)..];
            long start = BinaryPrimitives.ReadUInt32BigEndian(entry), end = BinaryPrimitives.ReadUInt32BigEndian(entry[4..]);
            long glyph = BinaryPrimitives.ReadUInt32BigEndian(entry[8..]);
            for (long code = start; code <= end; code++)
                map[checked((int)code)] = checked((int)(glyph + code - start));
        }
        return map;
    }

    /// <summary>
    /// The font's characters and their glyphs, as its best character map gives them: the Windows Unicode map, or else the
    /// first Unicode one.
    /// </summary>
    public IReadOnlyDictionary<int, int> Characters =>
        (_characterMaps.FirstOrDefault(map => map.Platform == 3 && map.Encoding == 10).Map
         ?? _characterMaps.FirstOrDefault(map => map.Platform == 3 && map.Encoding == 1).Map
         ?? _characterMaps.First(map => IsUnicode(map.Platform, map.Encoding)).Map);

    /// <summary>Whether a character map's characters are Unicode's.</summary>
    /// <param name="platform">Whose numbers its encoding is of: 0 Unicode's own, 3 Windows'.</param>
    /// <param name="encoding">Which characters it is of, as that platform numbers them.</param>
    private static bool IsUnicode(ushort platform, ushort encoding) => platform == 0 || (platform == 3 && encoding is 1 or 10);

    /// <summary>Adds a glyph, with its advance and left side bearing, for the character <paramref name="character"/> in every Unicode map.</summary>
    /// <param name="character">The character's number, no more than 0xFFFF.</param>
    /// <param name="glyph">The glyph, its contours of points on its outline alone.</param>
    /// <param name="advance">How far it moves the line on, in the font's units.</param>
    /// <param name="leftSideBearing">How far right of its origin it begins, in the same.</param>
    /// <exception cref="NotSupportedException">The character is beyond 0xFFFF.</exception>
    public void Add(int character, Glyph glyph, int advance, int leftSideBearing)
    {
        if (character > 0xFFFF)
            throw new NotSupportedException("A character beyond the Basic Multilingual Plane has no place in a map of format 4.");
        Glyphs.Add(glyph);
        Metrics.Add((advance, leftSideBearing));
        foreach ((ushort platform, ushort encoding, _, SortedDictionary<int, int> map) in _characterMaps)
        {
            if (IsUnicode(platform, encoding))
                map[character] = Glyphs.Count - 1;
        }
    }

    /// <summary>
    /// The font written to <paramref name="path"/>: its glyphs, their offsets and metrics, its character maps, the bounds and
    /// counts that depend on them, its modified time, and every table's checksum. Every other table is written as it was read.
    /// </summary>
    /// <param name="path">The file written, over whatever is there.</param>
    public void Write(string path)
    {
        var glyf = new MemoryStream();
        var offsets = new List<int>();
        var bounds = new List<(int XMin, int YMin, int XMax, int YMax)?>();
        foreach (Glyph glyph in Glyphs)
        {
            offsets.Add((int)glyf.Length);
            byte[] data = glyph.Data ?? Encode(glyph);
            glyf.Write(data);
            while (glyf.Length % 4 != 0)
                glyf.WriteByte(0);
            bounds.Add(data.Length >= 10
                ? (BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(2)), BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(4)),
                   BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(6)), BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(8)))
                : null);
        }
        offsets.Add((int)glyf.Length);
        bool longOffsets = offsets[^1] / 2 > 0xFFFF;
        byte[] loca = new byte[(longOffsets ? 4 : 2) * offsets.Count];
        for (int index = 0; index < offsets.Count; index++)
        {
            if (longOffsets)
                BinaryPrimitives.WriteUInt32BigEndian(loca.AsSpan(4 * index), (uint)offsets[index]);
            else
                BinaryPrimitives.WriteUInt16BigEndian(loca.AsSpan(2 * index), (ushort)(offsets[index] / 2));
        }
        _tables["glyf"] = glyf.ToArray();
        _tables["loca"] = loca;

        byte[] hmtx = new byte[4 * Metrics.Count];
        for (int index = 0; index < Metrics.Count; index++)
        {
            BinaryPrimitives.WriteUInt16BigEndian(hmtx.AsSpan(4 * index), (ushort)Metrics[index].Advance);
            BinaryPrimitives.WriteInt16BigEndian(hmtx.AsSpan(4 * index + 2), (short)Metrics[index].LeftSideBearing);
        }
        _tables["hmtx"] = hmtx;

        List<(int XMin, int YMin, int XMax, int YMax)> drawn = [.. bounds.OfType<(int, int, int, int)>()];
        byte[] head = _tables["head"];
        BinaryPrimitives.WriteUInt32BigEndian(head.AsSpan(8), 0);
        BinaryPrimitives.WriteInt64BigEndian(head.AsSpan(28), (long)(DateTime.UtcNow - new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);
        if (drawn.Count > 0)
        {
            BinaryPrimitives.WriteInt16BigEndian(head.AsSpan(36), (short)drawn.Min(box => box.XMin));
            BinaryPrimitives.WriteInt16BigEndian(head.AsSpan(38), (short)drawn.Min(box => box.YMin));
            BinaryPrimitives.WriteInt16BigEndian(head.AsSpan(40), (short)drawn.Max(box => box.XMax));
            BinaryPrimitives.WriteInt16BigEndian(head.AsSpan(42), (short)drawn.Max(box => box.YMax));
        }
        BinaryPrimitives.WriteInt16BigEndian(head.AsSpan(50), (short)(longOffsets ? 1 : 0));

        byte[] hhea = _tables["hhea"];
        BinaryPrimitives.WriteUInt16BigEndian(hhea.AsSpan(10), (ushort)Metrics.Max(metric => metric.Advance));
        var sides = Enumerable.Range(0, Glyphs.Count).Where(index => bounds[index] is not null)
            .Select(index => (Left: Metrics[index].LeftSideBearing, Right: Metrics[index].Advance - Metrics[index].LeftSideBearing - (bounds[index]!.Value.XMax - bounds[index]!.Value.XMin),
                Extent: Metrics[index].LeftSideBearing + (bounds[index]!.Value.XMax - bounds[index]!.Value.XMin))).ToList();
        if (sides.Count > 0)
        {
            BinaryPrimitives.WriteInt16BigEndian(hhea.AsSpan(12), (short)sides.Min(side => side.Left));
            BinaryPrimitives.WriteInt16BigEndian(hhea.AsSpan(14), (short)sides.Min(side => side.Right));
            BinaryPrimitives.WriteInt16BigEndian(hhea.AsSpan(16), (short)sides.Max(side => side.Extent));
        }
        BinaryPrimitives.WriteUInt16BigEndian(hhea.AsSpan(34), (ushort)Metrics.Count);

        byte[] maxp = _tables["maxp"];
        BinaryPrimitives.WriteUInt16BigEndian(maxp.AsSpan(4), (ushort)Glyphs.Count);
        if (maxp.Length >= 32)
        {
            List<Glyph> simple = [.. Glyphs.Where(glyph => !glyph.IsComposite)];
            BinaryPrimitives.WriteUInt16BigEndian(maxp.AsSpan(6), (ushort)simple.Select(glyph => glyph.Contours.Sum(contour => contour.Count)).DefaultIfEmpty(0).Max());
            BinaryPrimitives.WriteUInt16BigEndian(maxp.AsSpan(8), (ushort)simple.Select(glyph => glyph.Contours.Count).DefaultIfEmpty(0).Max());
        }

        _tables["cmap"] = CharacterMapTable();
        if (_tables.TryGetValue("OS/2", out byte[]? os2) && os2.Length >= 68)
        {
            int[] codes = [.. _characterMaps.SelectMany(map => map.Map.Keys)];
            if (codes.Length > 0)
            {
                BinaryPrimitives.WriteUInt16BigEndian(os2.AsSpan(64), (ushort)Math.Min(codes.Min(), 0xFFFF));
                BinaryPrimitives.WriteUInt16BigEndian(os2.AsSpan(66), (ushort)Math.Min(codes.Max(), 0xFFFF));
            }
        }

        byte[] font = Assemble();
        uint adjustment = 0xB1B0AFBA - Checksum(font);
        int headAt = TableOffset(font, "head");
        BinaryPrimitives.WriteUInt32BigEndian(font.AsSpan(headAt + 8), adjustment);
        File.WriteAllBytes(path, font);
    }

    /// <summary>A glyph made here, its contours of points on its outline alone, as the glyf table holds it.</summary>
    /// <param name="glyph">The glyph, with no bytes of its own.</param>
    /// <exception cref="NotSupportedException">It is made of other glyphs.</exception>
    private static byte[] Encode(Glyph glyph)
    {
        if (glyph.IsComposite)
            throw new NotSupportedException("A composite glyph is written only as it was read.");
        List<OutlinePoint> points = [.. glyph.Contours.SelectMany(contour => contour)];
        var data = new MemoryStream();
        void Short(int value)
        {
            Span<byte> two = stackalloc byte[2];
            BinaryPrimitives.WriteInt16BigEndian(two, checked((short)value));
            data.Write(two);
        }
        Short(glyph.Contours.Count);
        Short(points.Count > 0 ? points.Min(point => point.X) : 0);
        Short(points.Count > 0 ? points.Min(point => point.Y) : 0);
        Short(points.Count > 0 ? points.Max(point => point.X) : 0);
        Short(points.Count > 0 ? points.Max(point => point.Y) : 0);
        int end = -1;
        foreach (List<OutlinePoint> contour in glyph.Contours)
        {
            end += contour.Count;
            Short(end);
        }
        Short(0);
        var xs = new MemoryStream();
        var ys = new MemoryStream();
        int x = 0, y = 0;
        foreach (OutlinePoint point in points)
        {
            byte flag = (byte)(point.OnCurve ? 0x01 : 0);
            flag |= Delta(point.X - x, xs, 0x02, 0x10);
            flag |= Delta(point.Y - y, ys, 0x04, 0x20);
            data.WriteByte(flag);
            (x, y) = (point.X, point.Y);
        }
        data.Write(xs.ToArray());
        data.Write(ys.ToArray());
        return data.ToArray();
    }

    /// <summary>Writes a coordinate's change from the point before, and gives the flags that say how it is written.</summary>
    /// <param name="delta">The change; none is written as a flag alone.</param>
    /// <param name="into">What its byte, or its two, are written to.</param>
    /// <param name="isShort">The flag of a change of one byte.</param>
    /// <param name="sameOrPositive">The flag that such a change is over 0, or that there is none.</param>
    private static byte Delta(int delta, MemoryStream into, byte isShort, byte sameOrPositive)
    {
        if (delta == 0)
            return sameOrPositive;
        if (Math.Abs(delta) <= 255)
        {
            into.WriteByte((byte)Math.Abs(delta));
            return (byte)(isShort | (delta > 0 ? sameOrPositive : 0));
        }
        Span<byte> two = stackalloc byte[2];
        BinaryPrimitives.WriteInt16BigEndian(two, checked((short)delta));
        into.Write(two);
        return 0;
    }

    /// <summary>The table of every character map, each in the format it was read in.</summary>
    private byte[] CharacterMapTable()
    {
        var subtables = _characterMaps.Select(map => map.Format == 12 ? Format12(map.Map) : Format4(map.Map)).ToList();
        var table = new MemoryStream();
        var header = new byte[4 + 8 * _characterMaps.Count];
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(2), (ushort)_characterMaps.Count);
        int offset = header.Length;
        for (int at = 0; at < _characterMaps.Count; at++)
        {
            BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(4 + 8 * at), _characterMaps[at].Platform);
            BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(6 + 8 * at), _characterMaps[at].Encoding);
            BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(8 + 8 * at), (uint)offset);
            offset += subtables[at].Length;
        }
        table.Write(header);
        foreach (byte[] subtable in subtables)
            table.Write(subtable);
        return table.ToArray();
    }

    /// <summary>A character map of format 4: each run of characters whose glyphs run on with them a segment, and the last segment's end 0xFFFF.</summary>
    /// <param name="map">The glyph of each character, none beyond 0xFFFE.</param>
    private static byte[] Format4(SortedDictionary<int, int> map)
    {
        var segments = new List<(int Start, int End, int Delta)>();
        foreach ((int code, int glyph) in map)
        {
            if (segments.Count > 0 && segments[^1].End == code - 1 && segments[^1].Delta == glyph - code)
                segments[^1] = (segments[^1].Start, code, segments[^1].Delta);
            else
                segments.Add((code, code, glyph - code));
        }
        segments.Add((0xFFFF, 0xFFFF, 1));
        int count = segments.Count;
        int searchRange = 2 * (1 << (int)Math.Floor(Math.Log2(count)));
        var table = new byte[16 + 8 * count];
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(0), 4);
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(2), (ushort)table.Length);
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(6), (ushort)(2 * count));
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(8), (ushort)searchRange);
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(10), (ushort)Math.Floor(Math.Log2(count)));
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(12), (ushort)(2 * count - searchRange));
        int ends = 14, starts = ends + 2 * count + 2, deltas = starts + 2 * count, rangeOffsets = deltas + 2 * count;
        for (int at = 0; at < count; at++)
        {
            BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(ends + 2 * at), (ushort)segments[at].End);
            BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(starts + 2 * at), (ushort)segments[at].Start);
            BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(deltas + 2 * at), unchecked((ushort)segments[at].Delta));
            BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(rangeOffsets + 2 * at), 0);
        }
        return table;
    }

    /// <summary>A character map of format 12: each run of characters whose glyphs run on with them a group.</summary>
    /// <param name="map">The glyph of each character.</param>
    private static byte[] Format12(SortedDictionary<int, int> map)
    {
        var groups = new List<(int Start, int End, int Glyph)>();
        foreach ((int code, int glyph) in map)
        {
            if (groups.Count > 0 && groups[^1].End == code - 1 && groups[^1].Glyph + (code - groups[^1].Start) == glyph)
                groups[^1] = (groups[^1].Start, code, groups[^1].Glyph);
            else
                groups.Add((code, code, glyph));
        }
        var table = new byte[16 + 12 * groups.Count];
        BinaryPrimitives.WriteUInt16BigEndian(table.AsSpan(0), 12);
        BinaryPrimitives.WriteUInt32BigEndian(table.AsSpan(4), (uint)table.Length);
        BinaryPrimitives.WriteUInt32BigEndian(table.AsSpan(12), (uint)groups.Count);
        for (int at = 0; at < groups.Count; at++)
        {
            BinaryPrimitives.WriteUInt32BigEndian(table.AsSpan(16 + 12 * at), (uint)groups[at].Start);
            BinaryPrimitives.WriteUInt32BigEndian(table.AsSpan(20 + 12 * at), (uint)groups[at].End);
            BinaryPrimitives.WriteUInt32BigEndian(table.AsSpan(24 + 12 * at), (uint)groups[at].Glyph);
        }
        return table;
    }

    /// <summary>The font file: its tables in the order of their tags, each on a four-byte boundary, with its checksum.</summary>
    private byte[] Assemble()
    {
        int count = _tables.Count;
        int power = 1 << (int)Math.Floor(Math.Log2(count));
        var font = new MemoryStream();
        var header = new byte[12 + 16 * count];
        BinaryPrimitives.WriteUInt32BigEndian(header, 0x00010000);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(4), (ushort)count);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(6), (ushort)(16 * power));
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(8), (ushort)Math.Floor(Math.Log2(count)));
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(10), (ushort)(16 * count - 16 * power));
        int offset = header.Length;
        int at = 0;
        foreach ((string tag, byte[] data) in _tables)
        {
            Span<byte> entry = header.AsSpan(12 + 16 * at++, 16);
            Encoding.ASCII.GetBytes(tag, entry);
            BinaryPrimitives.WriteUInt32BigEndian(entry[4..], Checksum(data));
            BinaryPrimitives.WriteUInt32BigEndian(entry[8..], (uint)offset);
            BinaryPrimitives.WriteUInt32BigEndian(entry[12..], (uint)data.Length);
            offset += (data.Length + 3) & ~3;
        }
        font.Write(header);
        foreach (byte[] data in _tables.Values)
        {
            font.Write(data);
            while (font.Length % 4 != 0)
                font.WriteByte(0);
        }
        return font.ToArray();
    }

    /// <summary>Where a table begins in a font's file.</summary>
    /// <param name="font">The file's bytes.</param>
    /// <param name="tag">The table's four letters.</param>
    /// <exception cref="InvalidDataException">The font has no such table.</exception>
    private static int TableOffset(byte[] font, string tag)
    {
        int count = BinaryPrimitives.ReadUInt16BigEndian(font.AsSpan(4));
        for (int at = 0; at < count; at++)
        {
            if (Encoding.ASCII.GetString(font, 12 + 16 * at, 4) == tag)
                return checked((int)BinaryPrimitives.ReadUInt32BigEndian(font.AsSpan(12 + 16 * at + 8)));
        }
        throw new InvalidDataException($"The font has no {tag} table.");
    }

    /// <summary>The sum a font keeps of each table, and of the whole file: its bytes four at a time as numbers, those past the last taken as 0.</summary>
    /// <param name="data">The table's bytes, or the file's.</param>
    private static uint Checksum(byte[] data)
    {
        uint sum = 0;
        Span<byte> word = stackalloc byte[4];
        for (int at = 0; at < data.Length; at += 4)
        {
            word.Clear();
            data.AsSpan(at, Math.Min(4, data.Length - at)).CopyTo(word);
            sum = unchecked(sum + BinaryPrimitives.ReadUInt32BigEndian(word));
        }
        return sum;
    }

    /// <summary>
    /// The outline of glyph <paramref name="index"/> as a pen draws it: each contour from a point on it, and each segment
    /// handed to <paramref name="pen"/>, its components' moved and transformed into place.
    /// </summary>
    /// <param name="index">The glyph's number.</param>
    /// <param name="pen">What it is drawn into, in the font's units.</param>
    public void Draw(int index, IPen pen) => Draw(index, pen, (1, 0, 0, 1, 0, 0));

    /// <summary>Draws a glyph moved and transformed, as a component of another is.</summary>
    /// <param name="index">The glyph's number.</param>
    /// <param name="pen">What it is drawn into.</param>
    /// <param name="transform">What is done to each of its points, its parts as a <see cref="Component"/>'s.</param>
    private void Draw(int index, IPen pen, (double Xx, double Xy, double Yx, double Yy, double Dx, double Dy) transform)
    {
        Glyph glyph = Glyphs[index];
        (double X, double Y) Place(double x, double y) =>
            (transform.Xx * x + transform.Yx * y + transform.Dx, transform.Xy * x + transform.Yy * y + transform.Dy);
        foreach (Component component in glyph.Components)
        {
            (double dx, double dy) = Place(component.Dx, component.Dy);
            Draw(component.Glyph, pen, (
                transform.Xx * component.Xx + transform.Yx * component.Xy, transform.Xy * component.Xx + transform.Yy * component.Xy,
                transform.Xx * component.Yx + transform.Yx * component.Yy, transform.Xy * component.Yx + transform.Yy * component.Yy,
                dx, dy));
        }
        foreach (List<OutlinePoint> contour in glyph.Contours)
        {
            if (contour.Count == 0)
                continue;
            List<(double X, double Y, bool On)> points = [.. contour.Select(point => { (double x, double y) = Place(point.X, point.Y); return (x, y, point.OnCurve); })];
            int first = points.FindIndex(point => point.On);
            (double X, double Y) start;
            List<(double X, double Y, bool On)> rest;
            if (first < 0)
            {
                // A contour of points off it alone begins at the middle of its last two.
                start = ((points[^1].X + points[0].X) / 2, (points[^1].Y + points[0].Y) / 2);
                rest = points;
            }
            else
            {
                start = (points[first].X, points[first].Y);
                rest = [.. points.Skip(first + 1), .. points.Take(first)];
            }
            pen.MoveTo(start);
            (double X, double Y)? control = null;
            foreach ((double x, double y, bool on) in rest)
            {
                if (on)
                {
                    if (control is { } off)
                        pen.QCurveTo(off, (x, y));
                    else
                        pen.LineTo((x, y));
                    control = null;
                }
                else
                {
                    if (control is { } off)
                        pen.QCurveTo(off, ((off.X + x) / 2, (off.Y + y) / 2));
                    control = (x, y);
                }
            }
            if (control is { } last)
                pen.QCurveTo(last, start);
            pen.ClosePath();
        }
    }
}

/// <summary>What an outline is drawn into, segment by segment.</summary>
internal interface IPen
{
    /// <summary>Begins a contour.</summary>
    /// <param name="point">Where it begins.</param>
    void MoveTo((double X, double Y) point);

    /// <summary>Goes on with a straight line.</summary>
    /// <param name="point">Where it ends.</param>
    void LineTo((double X, double Y) point);

    /// <summary>Goes on with a curve of one control point.</summary>
    /// <param name="control">The point it bends toward.</param>
    /// <param name="end">Where it ends.</param>
    void QCurveTo((double X, double Y) control, (double X, double Y) end);

    /// <summary>Ends the contour, with a straight line to where it began where it is not there.</summary>
    void ClosePath();
}
