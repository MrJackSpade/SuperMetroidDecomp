using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Hud.Artwork;
using Rebirth.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The figures and words of the HUD's strip (#5395), which the cartridge draws as pictures: her energy's and what she
/// carries' figures, the smaller ones of the most she can carry, ENERGY, and AUTO between the arrows of the reserves'
/// sign. Each is a lettering, which the game writes over the strip in the CLASSIC style, and no picture of the strip's
/// keeps them. The strip's ground is black, which none of them is drawn in. Beside each is the lettering of its dark edge
/// (<see cref="Lettering.EdgeIn"/>), under it where the styles other than CLASSIC write it over the room.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The letterings of the strip, each by its data file, which the game's own <c>StripWords</c> names too.</summary>
    private const string StripFigures = "hud/strip_figures.json", StripMostFigures = "hud/strip_most_figures.json",
        StripMostFiguresSelected = "hud/strip_most_figures_selected.json", StripEnergy = "hud/strip_energy.json",
        StripAutoFull = "hud/strip_auto_full.json", StripAutoEmpty = "hud/strip_auto_empty.json";

    /// <summary>
    /// The letterings of their dark edges, each by its data file, which the styles' own data names too: the most she can
    /// carry has one for both its shades, and AUTO one for both its colours, as each is of the same shapes in both.
    /// </summary>
    private const string StripFiguresDark = "hud/strip_figures_dark.json", StripMostFiguresDark = "hud/strip_most_figures_dark.json",
        StripEnergyDark = "hud/strip_energy_dark.json", StripAutoDark = "hud/strip_auto_dark.json";

    /// <summary>The column ENERGY begins at on the strip, its outline and all.</summary>
    private const int StripEnergyColumn = 8;

    /// <summary>The strip's ground.</summary>
    private static readonly RgbaPixel StripGround = new(0, 0, 0, 255);

    /// <summary>
    /// Writes the strip's background without what is written over it: ENERGY, which becomes a lettering, and the nought
    /// the cartridge draws where the first figure of her energy always lies.
    /// </summary>
    /// <param name="path">Where the picture is written.</param>
    /// <param name="template">The strip as the cartridge draws it, row by row, which is not changed.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="energyAt">Where the first figure of her energy lies on it.</param>
    /// <exception cref="InvalidDataException">The strip draws something else in either place.</exception>
    private void WriteStrip(string path, RgbaPixel[] template, int width, Point energyAt)
    {
        var strip = (RgbaPixel[])template.Clone();
        // The word's outline begins a cell across; each letter's reaches a pixel past it on both sides, into the next one's.
        const string word = "ENERGY";
        Words("hud_energy", word);
        WriteStripWord(StripEnergy, StripEnergyDark, strip, width, energyAt.Y, 7, word, [(StripEnergyColumn, 5), (13, 5), (18, 5), (23, 5), (28, 5), (33, 6)]);
        RgbaPixel[] nought = StripPixels(new HudEnergyDigitImage(0));
        for (int y = 0; y < Cell; y++)
        {
            Span<RgbaPixel> row = strip.AsSpan((energyAt.Y + y) * width + energyAt.X, Cell);
            if (!row.SequenceEqual(nought.AsSpan(y * Cell, Cell)))
                throw new InvalidDataException("The HUD's strip does not draw a nought where the first figure of her energy lies.");
            row.Fill(StripGround);
        }

        _tree.WritePicture(path, width, strip.Length / width, strip,
            PictureSource.Made("the HUD's template: the pause HUD sheet's top row over the rows under it, without ENERGY and the nought beside it"));
    }

    /// <summary>
    /// Writes the letterings of the strip's figures: one for her energy and for what she carries, which the cartridge
    /// draws alike, and one for the most she can carry in each of its shades.
    /// </summary>
    /// <exception cref="InvalidDataException">Her energy's figures are not those of what she carries.</exception>
    private void WriteStripFigures()
    {
        for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
        {
            if (!StripPixels(new HudEnergyDigitImage(numeral)).AsSpan().SequenceEqual(StripPixels(new HudAmmoDigitImage(numeral))))
                throw new InvalidDataException($"The HUD draws the {numeral} of her energy otherwise than that of what she carries, and they are one lettering.");
        }

        Write(StripFigures, StripFiguresDark, numeral => new HudEnergyDigitImage(numeral));
        Write(StripMostFigures, StripMostFiguresDark, numeral => new HudMaxAmmoDigitImage(numeral, HudIconShade.Deselected));
        Write(StripMostFiguresSelected, StripMostFiguresDark, numeral => new HudMaxAmmoDigitImage(numeral, HudIconShade.Selected));

        void Write(string file, string dark, Func<int, HudImage> figure)
        {
            var lettering = new Lettering(Cell, Cell, proportional: false);
            for (int numeral = 0; numeral < GameplayHudDefinitions.Numerals; numeral++)
                lettering.Add((char)('0' + numeral), [.. StripPixels(figure(numeral)).Select(pixel => pixel == StripGround ? default : pixel)]);
            lettering.WriteAsDrawn(_tree, file);
            lettering.EdgeIn(StripGround).WriteAsDrawn(_tree, dark);
        }
    }

    /// <summary>Writes the reserves' sign <paramref name="image"/> without AUTO, its arrows alone, and AUTO as the lettering <paramref name="lettering"/>; gives back the picture's path and its pixels, row by row.</summary>
    /// <param name="image">The sign, two cells across and three down, the word on its middle one.</param>
    /// <param name="lettering">The data file of the word's lettering, in the colour of this sign.</param>
    private (string Path, RgbaPixel[] Arrows) WriteReserveSign(HudImage image, string lettering)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, image.FrameName);
        const string word = "AUTO";
        Words("hud_auto", word);
        WriteStripWord(lettering, StripAutoDark, pixels, width, Cell, 4, word, [(1, 4), (5, 4), (8, 4), (11, 4)]);
        return (SharedPicture(HudPicturePath(image), pixels, width, height, PictureSource.Made($"{EngineSheets.FileName(image.FrameName)} of the HUD's strip without AUTO, its arrows alone")), pixels);
    }

    /// <summary>
    /// Takes a word out of a picture of the strip's, its place left the strip's ground, and writes its letters as a
    /// lettering, completed (<see cref="Lettering.Write"/>), and their dark edge as another. A letter is its pixels in the brightest colour there, and
    /// its outline, where it has one, those of another colour beside them: one that lies between two letters is both's.
    /// </summary>
    /// <param name="file">The lettering's data file.</param>
    /// <param name="dark">The data file of the lettering of its dark edge.</param>
    /// <param name="pixels">The picture, row by row, which is changed.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="top">The first of the word's rows, of which there are a cell's.</param>
    /// <param name="cellWidth">How wide the widest letter is, its outline and all.</param>
    /// <param name="word">What the picture spells there.</param>
    /// <param name="letters">
    /// The column each letter begins at, its outline and all, and how far it takes the next. Where the picture has the next
    /// one nearer, the pair is kerned so.
    /// </param>
    /// <exception cref="InvalidDataException">The place shows more than those letters, or one letter in two ways.</exception>
    private void WriteStripWord(string file, string dark, RgbaPixel[] pixels, int width, int top, int cellWidth, string word, (int Column, int Width)[] letters)
    {
        if (word.Length != letters.Length)
            throw new InvalidDataException($"The word {word} of the HUD's strip is not of {letters.Length} letters.");
        int from = letters[0].Column, to = letters[^1].Column + cellWidth;
        bool IsDrawn(int x, int y) => pixels[(top + y) * width + x] is var pixel && pixel.A != 0 && pixel != StripGround;
        (int X, int Y)[] drawn = [.. Enumerable.Range(0, Cell).SelectMany(y => Enumerable.Range(from, to - from).Select(x => (X: x, Y: y))).Where(at => IsDrawn(at.X, at.Y))];
        if (drawn.Length == 0)
            throw new InvalidDataException($"The HUD's strip draws nothing where its word {word} lies.");
        RgbaPixel ink = drawn.Select(at => pixels[(top + at.Y) * width + at.X]).MaxBy(pixel => 299 * pixel.R + 587 * pixel.G + 114 * pixel.B);

        var taken = new HashSet<(int X, int Y)>();
        var lettering = new Lettering(cellWidth, Cell, proportional: true);
        var kerning = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int index = 0; index < letters.Length; index++)
        {
            (int column, int advance) = letters[index];
            int next = index + 1 < letters.Length ? letters[index + 1].Column : to;
            var cell = new RgbaPixel[cellWidth * Cell];
            void Take(int x, int y)
            {
                if (x < column || x >= column + cellWidth)
                    throw new InvalidDataException($"The {word[index]} of the HUD's word {word} is wider than its cell.");
                cell[y * cellWidth + x - column] = pixels[(top + y) * width + x];
                taken.Add((x, y));
            }

            foreach ((int x, int y) in drawn.Where(at => at.X >= column && at.X < next && pixels[(top + at.Y) * width + at.X] == ink))
            {
                Take(x, y);
                foreach ((int besideX, int besideY) in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
                {
                    if (besideX >= from && besideX < to && besideY is >= 0 and < Cell && IsDrawn(besideX, besideY) && pixels[(top + besideY) * width + besideX] != ink)
                        Take(besideX, besideY);
                }
            }

            if (!lettering.Has(word[index]))
                lettering.Add(word[index], cell, advance);
            else if (!lettering.CellOf(word[index]).AsSpan().SequenceEqual(cell) || lettering.WidthOf(word[index]) != advance)
                throw new InvalidDataException($"The HUD's word {word} draws its {word[index]} in two ways.");
            if (index + 1 < letters.Length && next - column != advance)
                kerning[word.Substring(index, 2)] = next - column - advance;
        }

        if (taken.Count != drawn.Length)
            throw new InvalidDataException($"The HUD's strip draws more than its word {word} where that lies.");
        foreach ((int x, int y) in taken)
            pixels[(top + y) * width + x] = StripGround;
        if (kerning.Count > 0)
            lettering.Kerning = kerning;
        lettering.Write(_tree, file);
        lettering.EdgeIn(StripGround).WriteAsDrawn(_tree, dark);
    }

    /// <summary>The pixels of a figure of the strip's, a cell, row by row.</summary>
    /// <param name="image">The figure.</param>
    /// <exception cref="InvalidDataException">It is not a cell.</exception>
    private RgbaPixel[] StripPixels(HudImage image)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PauseHud, image.FrameName);
        return width == Cell && height == Cell ? pixels
            : throw new InvalidDataException($"The figure {image.FrameName} of the HUD's strip is {width} by {height}, not a cell.");
    }
}
