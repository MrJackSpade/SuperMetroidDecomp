using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The project's own art, sounds and font files, kept as files with the extractor, which carries them in itself: those that are assets
/// as they stand (<c>Own/</c>, laid out as the assets are, #5129), and the shapes it draws in the cartridge's colours
/// (<c>Shapes/</c>, white on clear, #5135) or makes letterings of (#5395).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>How the names of the files the extractor carries begin: assets as they stand, and the shapes it draws.</summary>
    private const string OwnResource = "Own/", ShapeResource = "Shapes.";

    /// <summary>Writes the project's own pictures, sounds and font files, each at the path it is kept at.</summary>
    /// <exception cref="InvalidDataException">One is neither a picture, a sound nor a font.</exception>
    private void WriteOwn()
    {
        foreach (string resource in typeof(EngineAssetWriter).Assembly.GetManifestResourceNames().Where(name => name.StartsWith(OwnResource, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            string path = resource[OwnResource.Length..];
            byte[] file = Carried(resource);
            if (path.EndsWith(".ogg", StringComparison.Ordinal))
            {
                _tree.WriteSound(path, file);
                continue;
            }

            if (path.EndsWith(".ttf", StringComparison.Ordinal))
            {
                _tree.WriteFont(path, file);
                continue;
            }

            if (!path.EndsWith(".png", StringComparison.Ordinal))
                throw new InvalidDataException($"The project's own file {path} is neither a picture, a sound nor a font.");
            (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(file);
            _tree.WritePicture(path, width, height, pixels, PictureSource.Made("the project's own art"));
            if (path.StartsWith(ReadoutFolder, StringComparison.Ordinal))
            {
                WriteGlow(path, pixels, width, height);
                WriteGlow(path, pixels, width, height, LargeReadout);
            }
        }
    }

    /// <summary>
    /// Writes the project's own letterings (#5395), each drawn as a strip of cells among the shapes it keeps and written as
    /// it is drawn, with no letter added: the small marks of the visor's messages, the letters of the pause screen's
    /// CONFIG and OBJ buttons, and the weapon readout's figures, its AUTO and the percent sign after its figures; and those
    /// drawn here, of the pause screen's SETTINGS button.
    /// </summary>
    private void WriteOwnLetterings()
    {
        WriteOwnLettering("visor_marks", "hud/visor_marks.json", ".,'9", [2, 2, 2, 5], new RgbaPixel(255, 255, 255));
        WriteOwnLettering("config_letters", "pause/config_letters.json", "CONFIGBJ", [6, 6, 7, 6, 3, 7, 6, 6], new RgbaPixel(0, 0, 0));
        WriteDrawnLettering("pause/settings_letters.json", "SETINGOPAJUZ", SettingsLetters, new RgbaPixel(0, 0, 0));
        WriteReadoutFigures();
        WriteReadoutAuto();
        WritePercentSign();
    }

    /// <summary>
    /// The letters of the pause screen's SETTINGS button, as every language's words for it need them, row by row and
    /// parted by a space, in the manner of the cartridge's own on that bar, strokes two pixels wide, and a little narrower, as the word is longer.
    /// </summary>
    private static readonly string[] SettingsLetters =
    [
        ".### #### #### ## ##..# .#### .###. ####. .###. ..## ##.## ####",
        "#### #### #### ## ###.# ##### ##### ##### ##### ..## ##.## ####",
        "##.. ##.. .##. ## ###.# ##... ##.## ##.## ##.## ..## ##.## ..##",
        "###. ###. .##. ## ##### ##.## ##.## ##.## ##.## ..## ##.## .##.",
        ".### ###. .##. ## ##### ##.## ##.## ##### ##### ..## ##.## .##.",
        "..## ##.. .##. ## #.### ##.## ##.## ####. ##### #### ##.## ##..",
        "#### #### .##. ## #.### ##### ##### ##... ##.## #### ##### ####",
        "###. #### .##. ## #..## .#### .###. ##... ##.## .##. .###. ####",
    ];

    /// <summary>The white the weapon readout's figures and AUTO are drawn in, for what writes them to tint, and the black of their dark edge.</summary>
    private static readonly RgbaPixel ReadoutInk = new(255, 255, 255), ReadoutDark = new(0, 0, 0);

    /// <summary>
    /// Writes the weapon readout's ten figures as a lettering and that of their dark edge, a figure a cell; and each figure's
    /// glow maps, made from it with its edge.
    /// </summary>
    private void WriteReadoutFigures()
    {
        Lettering? figures = null;
        for (int figure = 0; figure < 10; figure++)
        {
            (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(Carried($"{ShapeResource}readout_figure_{figure}.png"));
            string path = $"{ReadoutFolder}figure_{figure}.png";
            WriteGlow(path, pixels, width, height);
            WriteGlow(path, pixels, width, height, LargeReadout);
            figures ??= new Lettering(width - 2, height - 2, proportional: false);
            figures.Add((char)('0' + figure), WithinEdge(pixels, width, 1, width - 2, height - 2));
        }

        figures!.WriteAsDrawn(_tree, $"{ReadoutFolder}figures.json");
        figures.EdgeIn(ReadoutDark).WriteAsDrawn(_tree, $"{ReadoutFolder}figures_dark.json");
    }

    /// <summary>
    /// Writes the weapon readout's AUTO as a lettering, completed (<see cref="Lettering.Write"/>), and that of its dark edge;
    /// and the word's glow map. Its letters are three pixels across and one apart.
    /// </summary>
    /// <exception cref="InvalidDataException">The shape is not of those letters and their edge.</exception>
    private void WriteReadoutAuto()
    {
        const string word = "AUTO";
        const int letter = 3, pitch = letter + 1;
        (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(Carried($"{ShapeResource}readout_auto.png"));
        if (width != word.Length * pitch + 1)
            throw new InvalidDataException($"The weapon readout's {word} is {width} pixels wide, which is not {word.Length} letters {letter} across, a pixel apart, and an edge.");
        // The column after a letter, clear or its edge alone, is part of its cell.
        var lettering = new Lettering(pitch, height - 2, proportional: true);
        for (int index = 0; index < word.Length; index++)
            lettering.Add(word[index], WithinEdge(pixels, width, 1 + index * pitch, pitch, height - 2), pitch);
        lettering.Write(_tree, $"{ReadoutFolder}auto.json");
        lettering.EdgeIn(ReadoutDark).WriteAsDrawn(_tree, $"{ReadoutFolder}auto_dark.json");
        WriteGlow($"{ReadoutFolder}auto.png", pixels, width, height);
    }

    /// <summary>What a drawing with a dark edge draws within it, from its second row: its whole pixels, in <see cref="ReadoutInk"/>; its edge, part clear, left out.</summary>
    /// <param name="pixels">The drawing, row by row.</param>
    /// <param name="width">How many pixels a row of it has.</param>
    /// <param name="from">The first column taken.</param>
    /// <param name="across">How many columns are.</param>
    /// <param name="down">How many rows are.</param>
    private static RgbaPixel[] WithinEdge(RgbaPixel[] pixels, int width, int from, int across, int down) =>
        [.. Enumerable.Range(0, across * down).Select(at => pixels[(1 + at / across) * width + from + at % across].A == byte.MaxValue ? ReadoutInk : default)];

    /// <summary>
    /// Writes the weapon readout's percent sign as two letterings of that one character: the sign, white, and the dark it
    /// lies on, black, which is the sign and a pixel about it. The dark is shown part clear, which a font does not hold:
    /// what draws it says how much, and draws the sign over it.
    /// </summary>
    private void WritePercentSign()
    {
        (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(Carried($"{ShapeResource}percent.png"));
        Write("percent", pixel => pixel.A == byte.MaxValue, new RgbaPixel(255, 255, 255));
        Write("percent_dark", pixel => pixel.A != 0, new RgbaPixel(0, 0, 0));

        void Write(string name, Func<RgbaPixel, bool> isDrawn, RgbaPixel colour)
        {
            // The sign lies at the top of a cell, whose last row is clear.
            var cell = new RgbaPixel[width * Cell];
            for (int pixel = 0; pixel < width * height; pixel++)
            {
                if (isDrawn(pixels[pixel]))
                    cell[pixel] = colour;
            }

            Lettering.FromStrip(cell, "%", width, Cell).WriteAsDrawn(_tree, $"{ReadoutFolder}{name}.json");
        }
    }

    /// <summary>Writes one of the project's own letterings from the shape <paramref name="shape"/>, a strip of its cells.</summary>
    /// <param name="shape">The strip's file name among the shapes, without its ending.</param>
    /// <param name="file">The lettering's data file in the assets.</param>
    /// <param name="characters">Its characters, from the strip's left, a cell each.</param>
    /// <param name="widths">How far each takes the next, in the same order.</param>
    /// <param name="colour">The colour its ink is shown in.</param>
    private void WriteOwnLettering(string shape, string file, string characters, int[] widths, RgbaPixel colour)
    {
        (bool[] ink, int width, int height) = Shape(shape);
        if (width % characters.Length != 0)
            throw new InvalidDataException($"The shape {shape} is {width} pixels wide, which is not a cell for each of its {characters.Length} characters.");
        RgbaPixel[] strip = [.. ink.Select(inked => inked ? colour : default)];
        Lettering.FromStrip(strip, characters, width / characters.Length, height, widths).WriteAsDrawn(_tree, file);
    }

    /// <summary>Writes a lettering drawn here in <paramref name="rows"/>, each letter taking the next a pixel after its own width.</summary>
    /// <param name="file">The lettering's data file in the assets.</param>
    /// <param name="characters">Its characters, from the rows' left, a space between each two.</param>
    /// <param name="rows">The rows of its letters, from the top: # where there is ink.</param>
    /// <param name="colour">The colour its ink is shown in.</param>
    private void WriteDrawnLettering(string file, string characters, string[] rows, RgbaPixel colour)
    {
        string[][] letters = [.. rows.Select(row => row.Split(' '))];
        int[] widths = [.. letters[0].Select(letter => letter.Length + 1)];
        int cell = widths.Max();
        RgbaPixel[] strip = [.. letters.SelectMany(row => row.SelectMany(letter => letter.PadRight(cell, '.'))).Select(pixel => pixel == '#' ? colour : default)];
        Lettering.FromStrip(strip, characters, cell, rows.Length, widths).WriteAsDrawn(_tree, file);
    }

    /// <summary>One of the shapes the project keeps: which of its pixels are inked, row by row, and its size.</summary>
    /// <param name="name">The shape's file name without its extension; one the extractor does not carry throws.</param>
    private static (bool[] Ink, int Width, int Height) Shape(string name)
    {
        (RgbaPixel[] pixels, int width, int height) = RgbaPng.Decode(Carried($"{ShapeResource}{name}.png"));
        return ([.. pixels.Select(pixel => pixel.A != 0)], width, height);
    }

    /// <summary>The whole of one of the files the extractor's own assembly carries.</summary>
    /// <param name="resource">The file's name in the assembly, its beginning included.</param>
    /// <exception cref="InvalidOperationException">The assembly carries no file of that name.</exception>
    private static byte[] Carried(string resource)
    {
        using Stream stream = typeof(EngineAssetWriter).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"The extractor carries no file {resource}.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
