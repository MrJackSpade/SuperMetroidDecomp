using System.Text;
using Rebirth.Values;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Words the cartridge draws as pictures more than a letter to a character, often on a box of colour (#4829): the pause
/// screen's buttons, headings and names of equipment. Their letters are cut out of the picture, where a column without
/// their ink parts one from the next; the picture keeps its box, each letter's place filled with the colour beside it;
/// and the letters become a lettering of their own, which the game writes the words in where the cartridge drew them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Which of a word's colours its letters are.</summary>
    private enum LetterInk
    {
        /// <summary>The darkest colour, on a lighter box.</summary>
        Darkest,

        /// <summary>Every colour but the darkest, on a dark ground.</summary>
        AllButDarkest,
    }

    /// <summary>
    /// A word a picture draws: the cells it lies in, its text, and which colours its letters are. A word of
    /// <paramref name="Cells"/> has a letter or a space in each cell, the letter the whole of its cell.
    /// </summary>
    /// <param name="Family">
    /// Which of the cartridge's hands the word is drawn in (its buttons', its headings'): words of one family share a
    /// lettering, in each colour they are drawn in, and other families' letters are drawn otherwise.
    /// </param>
    /// <param name="ClearUnder">
    /// Whether each letter's place is left clear, not filled with the colour beside it: for letters in an outline on a
    /// clear ground, which a fade shows through, so that each pixel is drawn once as the cartridge's is.
    /// </param>
    private sealed record WordArt(int Column, int Row, int Columns, int Rows, string Text, LetterInk Ink, string Name, string Family, bool Cells = false,
        bool ClearUnder = false);

    /// <summary>A cut lettering: its letters' pictures and widths by character, its height, and the space between its letters.</summary>
    private sealed class CutLettering(string file, int height)
    {
        public string File { get; } = file;
        public int Height { get; } = height;
        /// <summary>Each letter's pictures, by character, each with how many times the cartridge draws it so.</summary>
        public Dictionary<char, List<(RgbaPixel[] Pixels, int Width, int Times)>> Drawn { get; } = [];

        /// <summary>
        /// Each letter's picture: the one the cartridge draws it as most often. A font has one picture of a letter, so a
        /// letter the cartridge squeezes in one word (GRAVITY's T) is written as it draws it elsewhere.
        /// </summary>
        public Dictionary<char, (RgbaPixel[] Pixels, int Width)> Letters =>
            Drawn.ToDictionary(entry => entry.Key, entry => entry.Value.OrderByDescending(drawn => drawn.Times).Select(drawn => (drawn.Pixels, drawn.Width)).First());
        public StringBuilder Order { get; } = new();
        /// <summary>How many pixels apart each pair of letters is, each way the cartridge spaces it with how often.</summary>
        public Dictionary<string, Dictionary<int, int>> Gaps { get; } = new(StringComparer.Ordinal);

        /// <summary>How many pixels lie across each space, each way the cartridge spaces it with how often.</summary>
        public Dictionary<int, int> Spaces { get; } = [];
    }

    /// <summary>The cut letterings, by their height and their letters' colours.</summary>
    private readonly Dictionary<string, CutLettering> _cutLetterings = new(StringComparer.Ordinal);

    /// <summary>
    /// Writes the picture <paramref name="frame"/> of <paramref name="sheet"/> to <paramref name="path"/> without the
    /// letters of <paramref name="words"/>, and gives back the words, each a run of letters of one colour, placed from the
    /// picture's corner. The letterings are written by <see cref="WriteCutLetterings"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">A word's letters do not part as its text, or a letter is drawn otherwise than before.</exception>
    private (string Picture, List<PlacedWordsData> Words) CutWords(SpriteSheetId sheet, string frame, string path, IReadOnlyList<WordArt> words,
        params string[] shades)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frame, shades);
        var placed = new List<PlacedWordsData>();
        foreach (WordArt word in words)
            placed.AddRange(CutWord(pixels, width, height, word, frame));
        _tree.WritePicture(path, width, height, pixels);
        return (path, placed);
    }

    private IEnumerable<PlacedWordsData> CutWord(RgbaPixel[] pixels, int width, int height, WordArt word, string frame)
    {
        // A word's cells reach no further than its picture does: a sprite need not be whole cells wide.
        int left = word.Column * Cell, top = word.Row * Cell;
        if (left >= width || top >= height)
            throw new InvalidDataException($"The word {word.Text} lies outside the picture {frame}.");
        int across = Math.Min(word.Columns * Cell, width - left), down = Math.Min(word.Rows * Cell, height - top);
        bool Inside(int x, int y) => x >= left && x < left + across && y >= top && y < top + down;
        static int Light(RgbaPixel pixel) => pixel.R * 299 + pixel.G * 587 + pixel.B * 114;
        RgbaPixel[] opaque = [.. Enumerable.Range(top, down).SelectMany(y => Enumerable.Range(left, across).Select(x => pixels[y * width + x])).Where(pixel => pixel.A != 0).Distinct()];
        RgbaPixel darkest = opaque.MinBy(Light);
        bool IsInk(RgbaPixel pixel) => pixel.A != 0 && (word.Ink == LetterInk.Darkest ? pixel == darkest : pixel != darkest);

        // The ink's shapes no wider than a letter are the letters: a box's ring or a bar beside a word is wider.
        var ink = new bool[width * height];
        var seen = new bool[width * height];
        for (int y = top; y < top + down; y++)
        {
            for (int x = left; x < left + across; x++)
            {
                int at = y * width + x;
                if (seen[at] || !IsInk(pixels[at]))
                    continue;
                var shape = new List<int>();
                var next = new Stack<int>([at]);
                seen[at] = true;
                while (next.TryPop(out int pixel))
                {
                    shape.Add(pixel);
                    int px = pixel % width, py = pixel / width;
                    foreach ((int nx, int ny) in new[] { (px - 1, py), (px + 1, py), (px, py - 1), (px, py + 1) })
                    {
                        int n = ny * width + nx;
                        if (Inside(nx, ny) && !seen[n] && IsInk(pixels[n]))
                        {
                            seen[n] = true;
                            next.Push(n);
                        }
                    }
                }

                if (word.Cells || shape.Max(pixel => pixel % width) - shape.Min(pixel => pixel % width) < 2 * Cell - 4)
                    shape.ForEach(pixel => ink[pixel] = true);
            }
        }

        // Each letter is a shape of its ink's pixels joined side to side or corner to corner, in order from the left. Where
        // that finds fewer letters than the word has, two letters meet at a corner (RESERVE TANK's T and A): the widest
        // shape is parted where its columns meet only corner to corner, nearest its middle, until each letter is one.
        var shapes = new List<List<int>>();
        if (word.Cells)
        {
            if (word.Text.Length != word.Columns)
                throw new InvalidDataException($"The word \"{word.Text}\" of {frame} is not a letter or a space to each of its {word.Columns} cells.");
            foreach (int column in Enumerable.Range(0, word.Columns).Where(column => word.Text[column] != ' '))
            {
                shapes.Add([.. Enumerable.Range(top, down).SelectMany(y => Enumerable.Range(left + column * Cell, Cell).Select(x => y * width + x))
                    .Where(pixel => ink[pixel])]);
            }
        }
        else
        {
            var taken = new bool[width * height];
            for (int x = left; x < left + across; x++)
            {
                for (int y = top; y < top + down; y++)
                {
                    int at = y * width + x;
                    if (!ink[at] || taken[at])
                        continue;
                    var shape = new List<int>();
                    var next = new Stack<int>([at]);
                    taken[at] = true;
                    while (next.TryPop(out int pixel))
                    {
                        shape.Add(pixel);
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int nx = pixel % width + dx, ny = pixel / width + dy, n = ny * width + nx;
                                if (Inside(nx, ny) && ink[n] && !taken[n])
                                {
                                    taken[n] = true;
                                    next.Push(n);
                                }
                            }
                        }
                    }

                    shapes.Add(shape);
                }
            }

            int wanted = word.Text.Count(character => character != ' ');
            // A letter of strokes apart (″) is its nearest shapes taken together.
            shapes.Sort((one, other) => one.Min(pixel => pixel % width).CompareTo(other.Min(pixel => pixel % width)));
            while (shapes.Count > wanted)
            {
                int nearest = Enumerable.Range(0, shapes.Count - 1)
                    .MinBy(index => shapes[index + 1].Min(pixel => pixel % width) - shapes[index].Max(pixel => pixel % width));
                shapes[nearest].AddRange(shapes[nearest + 1]);
                shapes.RemoveAt(nearest + 1);
            }

            while (shapes.Count < wanted)
            {
                List<int> widest = shapes.MaxBy(shape => shape.Max(pixel => pixel % width) - shape.Min(pixel => pixel % width))!;
                int from = widest.Min(pixel => pixel % width), to = widest.Max(pixel => pixel % width);
                var inShape = widest.ToHashSet();
                // A boundary between two columns that no pixel crosses side to side.
                int[] cornersOnly = [.. Enumerable.Range(from, to - from).Where(x => !widest.Any(pixel => pixel % width == x && inShape.Contains(pixel + 1)))];
                if (cornersOnly.Length == 0)
                    throw new InvalidDataException($"The word \"{word.Text}\" of {frame} has letters that run into one another: it parts into {shapes.Count} letters, not {wanted}.");
                int middle = (from + to) / 2;
                int parting = cornersOnly.MinBy(x => Math.Abs(x - middle));
                shapes.Remove(widest);
                shapes.Add([.. widest.Where(pixel => pixel % width <= parting)]);
                shapes.Add([.. widest.Where(pixel => pixel % width > parting)]);
            }

            shapes.Sort((one, other) => one.Min(pixel => pixel % width).CompareTo(other.Min(pixel => pixel % width)));
        }

        var runs = shapes.Select(shape => (Left: shape.Count == 0 ? 0 : shape.Min(pixel => pixel % width), Right: shape.Count == 0 ? 0 : shape.Max(pixel => pixel % width), Shape: shape))
            .ToList();
        if (word.Cells)
        {
            int cellIndex = 0;
            runs = [.. Enumerable.Range(0, word.Columns).Where(column => word.Text[column] != ' ')
                .Select(column => (Left: left + column * Cell, Right: left + column * Cell + Cell - 1, Shape: shapes[cellIndex++]))];
        }

        string letters = word.Text.Replace(" ", "", StringComparison.Ordinal);
        if (runs.Count != letters.Length)
            throw new InvalidDataException($"The word \"{word.Text}\" of {frame} parts into {runs.Count} letters, not {letters.Length}.");

        // Each letter is cut out, its colours kept; its place in the box takes the colour beside it.
        var cut = new List<(char Character, int Left, int Width, RgbaPixel[] Pixels, string Inks, bool SpaceBefore)>();
        int index = 0;
        for (int at = 0; at < word.Text.Length; at++)
        {
            if (word.Text[at] == ' ')
                continue;
            (int from, int to, List<int> shape) = runs[index++];
            int letterWidth = to - from + 1;
            var glyph = new RgbaPixel[letterWidth * down];
            var inks = new SortedSet<string>(StringComparer.Ordinal);
            foreach (int pixel in shape)
            {
                glyph[(pixel / width - top) * letterWidth + pixel % width - from] = pixels[pixel];
                inks.Add($"{pixels[pixel].R:x2}{pixels[pixel].G:x2}{pixels[pixel].B:x2}");
            }

            cut.Add((word.Text[at], from, letterWidth, glyph, string.Join('_', inks), at > 0 && word.Text[at - 1] == ' '));
        }

        for (int y = top; y < top + down; y++)
        {
            for (int x = left; x < left + across; x++)
            {
                if (!ink[y * width + x])
                    continue;
                int beside = x - 1;
                while (beside >= left && ink[y * width + beside])
                    beside--;
                if (beside < left)
                {
                    beside = x + 1;
                    while (beside < left + across && ink[y * width + beside])
                        beside++;
                }

                pixels[y * width + x] = !word.ClearUnder && beside < left + across ? pixels[y * width + beside] : default;
            }
        }

        // The letters of one colour side by side are one run of words; each run is written in its colours' lettering.
        int first = 0;
        int part = 0;
        bool parts = cut.Select(letter => letter.Inks).Distinct().Count() > 1;
        while (first < cut.Count)
        {
            int last = first;
            while (last + 1 < cut.Count && cut[last + 1].Inks == cut[first].Inks)
                last++;
            CutLettering lettering = CutLetteringOf($"{word.Family}_{cut[first].Inks}", down);
            var text = new StringBuilder();
            for (int letter = first; letter <= last; letter++)
            {
                (char character, int from, int letterWidth, RgbaPixel[] glyph, _, bool spaceBefore) = cut[letter];
                if (!lettering.Drawn.TryGetValue(character, out var drawings))
                {
                    lettering.Drawn[character] = drawings = [];
                    lettering.Order.Append(character);
                }

                int same = drawings.FindIndex(drawn => drawn.Width == letterWidth && drawn.Pixels.AsSpan().SequenceEqual(glyph));
                if (same >= 0)
                    drawings[same] = drawings[same] with { Times = drawings[same].Times + 1 };
                else
                    drawings.Add((glyph, letterWidth, 1));

                if (letter > first)
                {
                    (_, int before, int beforeWidth, _, _, _) = cut[letter - 1];
                    int gap = from - before - beforeWidth;
                    if (spaceBefore)
                    {
                        lettering.Spaces[gap] = lettering.Spaces.GetValueOrDefault(gap) + 1;
                        text.Append(' ');
                    }
                    else
                    {
                        string pair = $"{cut[letter - 1].Character}{character}";
                        if (!lettering.Gaps.TryGetValue(pair, out Dictionary<int, int>? gaps))
                            lettering.Gaps[pair] = gaps = [];
                        gaps[gap] = gaps.GetValueOrDefault(gap) + 1;
                    }
                }

                text.Append(character);
            }

            string name = parts ? $"{word.Name}_{part++}" : word.Name;
            yield return new PlacedWordsData { Words = Words(name, text.ToString()), Lettering = lettering.File, X = cut[first].Left, Y = top };
            first = last + 1;
        }
    }

    /// <summary>The cut lettering of letters <paramref name="height"/> pixels high in the colours <paramref name="inks"/>.</summary>
    private CutLettering CutLetteringOf(string inks, int height)
    {
        string key = $"{height}_{inks}";
        if (!_cutLetterings.TryGetValue(key, out CutLettering? lettering))
            _cutLetterings[key] = lettering = new CutLettering($"lettering/cut_{_cutLetterings.Count}.json", height);
        return lettering;
    }

    /// <summary>
    /// Writes each cut lettering: its letters at the left of cells as wide as its widest letter, each as wide as it is to
    /// the next letter of a word (its width and the gap between letters), and a space as wide as the cartridge's.
    /// </summary>
    private void WriteCutLetterings()
    {
        foreach (CutLettering lettering in _cutLetterings.Values)
        {
            // The gap between letters is the one the cartridge keeps most; a pair it spaces otherwise is kerned so, as it
            // spaces that pair most. A space is as wide as the gap across it, less the gap the letter before it keeps.
            static int MostOften(Dictionary<int, int> counted) => counted.OrderByDescending(each => each.Value).ThenBy(each => each.Key).First().Key;
            var allGaps = new Dictionary<int, int>();
            foreach (Dictionary<int, int> gaps in lettering.Gaps.Values)
            {
                foreach ((int gapOf, int times) in gaps)
                    allGaps[gapOf] = allGaps.GetValueOrDefault(gapOf) + times;
            }

            int gap = allGaps.Count > 0 ? MostOften(allGaps) : 1;
            var kerning = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach ((string pair, Dictionary<int, int> gaps) in lettering.Gaps)
            {
                if (MostOften(gaps) != gap)
                    kerning[pair] = MostOften(gaps) - gap;
            }

            int? spaceWidth = lettering.Spaces.Count > 0 ? MostOften(lettering.Spaces) - gap : null;
            if (spaceWidth <= 0)
                throw new InvalidDataException($"The space of {lettering.File} is {spaceWidth} pixels wide.");
            string characters = lettering.Order.ToString() + (spaceWidth is not null ? " " : "");
            Dictionary<char, (RgbaPixel[] Pixels, int Width)> letters = lettering.Letters;
            int cell = Math.Max(letters.Values.Max(letter => letter.Width + gap), spaceWidth ?? 0);
            var strip = new RgbaPixel[characters.Length * cell * lettering.Height];
            var widths = new List<int>();
            for (int index = 0; index < characters.Length; index++)
            {
                if (characters[index] == ' ')
                {
                    widths.Add(spaceWidth ?? throw new InvalidOperationException("A space is written with no width."));
                    continue;
                }

                (RgbaPixel[] glyph, int width) = letters[characters[index]];
                for (int y = 0; y < lettering.Height; y++)
                    glyph.AsSpan(y * width, width).CopyTo(strip.AsSpan(y * characters.Length * cell + index * cell, width));
                widths.Add(width + gap);
            }

            string picture = lettering.File.Replace(".json", ".png", StringComparison.Ordinal);
            _tree.WritePicture(picture, characters.Length * cell, lettering.Height, strip);
            _tree.WriteData(lettering.File, new PixelFontData
            {
                Picture = picture,
                Cell = new CellSizeData { Width = cell, Height = lettering.Height },
                Characters = characters,
                Widths = widths,
                Kerning = kerning.Count > 0 ? kerning : null,
            }.Serialize());
        }
    }
}
