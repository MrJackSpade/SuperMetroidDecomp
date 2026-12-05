using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The pause bar's field for a page's name lettered in, lit as its buttons are (#4552).</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Writes at <paramref name="path"/> the lit button at <paramref name="button"/> with its letters left out: its first
    /// and last characters, the ends of its field, joined. Its letters lie on the characters between them; the field
    /// between its ends is of one colour, and is stretched to the words lettered in it.
    /// </summary>
    /// <exception cref="InvalidDataException">The button is not whole characters wide, or is too narrow to have ends apart.</exception>
    private string LetterlessField(string button, string path)
    {
        RgbaPixel[] pixels;
        Extent16<ImagePixels> size;
        using (FileStream input = File.OpenRead(Path.Combine(_tree.Root, button)))
            pixels = RgbaPng.Read(input, out size);
        const int End = SpriteArtwork.CharacterPixels;
        if (size.X % End != 0 || size.X < 3 * End)
            throw new InvalidDataException($"The pause button {button} is {size.X} pixels wide: not whole characters with letters between its ends.");
        var field = new RgbaPixel[2 * End * size.Y];
        for (int y = 0; y < size.Y; y++)
        {
            for (int x = 0; x < End; x++)
            {
                field[y * 2 * End + x] = pixels[y * size.X + x];
                field[y * 2 * End + End + x] = pixels[y * size.X + size.X - End + x];
            }
        }

        _tree.WritePicture(path, 2 * End, size.Y, field);
        return path;
    }
}
