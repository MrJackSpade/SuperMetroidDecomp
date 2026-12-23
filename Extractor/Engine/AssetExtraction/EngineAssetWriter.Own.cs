using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The project's own art and sounds, kept as files with the extractor, which carries them in itself: those that are assets
/// as they stand (<c>Own/</c>, laid out as the assets are, #5129), and the shapes it draws in the cartridge's colours
/// (<c>Shapes/</c>, white on clear, #5135).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>How the names of the files the extractor carries begin: assets as they stand, and the shapes it draws.</summary>
    private const string OwnResource = "Own/", ShapeResource = "Shapes.";

    /// <summary>Writes the project's own pictures and sounds, each at the path it is kept at.</summary>
    /// <exception cref="InvalidDataException">One is neither a picture nor a sound.</exception>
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

            if (!path.EndsWith(".png", StringComparison.Ordinal))
                throw new InvalidDataException($"The project's own file {path} is neither a picture nor a sound.");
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
    /// CONFIG and OBJ buttons, and the percent sign after the weapon readout's figures.
    /// </summary>
    private void WriteOwnLetterings()
    {
        WriteOwnLettering("visor_marks", "hud/visor_marks.json", ".,'9", [2, 2, 2, 5], new RgbaPixel(255, 255, 255));
        WriteOwnLettering("config_letters", "pause/config_letters.json", "CONFIGBJ", [6, 6, 7, 6, 3, 7, 6, 6], new RgbaPixel(0, 0, 0));
        WritePercentSign();
    }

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
