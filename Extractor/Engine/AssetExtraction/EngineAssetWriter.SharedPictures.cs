using System.Collections.Concurrent;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures that the cartridge draws in several frames, or on several screens, and that are one thing: each is written
/// once, under one name, by whichever asks first, and named by whatever else shows it.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The pictures written so (<see cref="SharedPicture"/>), by their paths, each with the pixels everything else that names it is held to.</summary>
    private readonly ConcurrentDictionary<string, Lazy<(RgbaPixel[] Pixels, int Width, int Height)>> _sharedPictures = new(StringComparer.Ordinal);

    /// <summary>
    /// The picture at <paramref name="path"/>, written the first time it is asked for and named after; whatever asks for it
    /// again must show the same, pixel for pixel. The parts written side by side may ask for one at once.
    /// </summary>
    /// <param name="path">The picture's path in the asset tree.</param>
    /// <param name="pixels">What the asker shows, row by row, kept and not to be changed after.</param>
    /// <param name="width">How many pixels a row has.</param>
    /// <param name="height">How many rows there are.</param>
    /// <param name="source">Where the asker's comes from, told of the picture where it is the first.</param>
    /// <returns>The path.</returns>
    /// <exception cref="InvalidDataException">The picture written under the name shows something else.</exception>
    private string SharedPicture(string path, RgbaPixel[] pixels, int width, int height, PictureSource source)
    {
        (RgbaPixel[] shown, int across, int down) = _sharedPictures.GetOrAdd(path, _ => new Lazy<(RgbaPixel[], int, int)>(() =>
        {
            _tree.WritePicture(path, width, height, pixels, source);
            return (pixels, width, height);
        })).Value;
        return across == width && down == height && shown.AsSpan().SequenceEqual(pixels)
            ? path
            : throw new InvalidDataException($"The picture {path} is asked for by two things that do not show the same: one picture cannot serve both.");
    }

    /// <summary>A frame of a sprite sheet as the picture at <paramref name="path"/>, which other frames that draw the same share (<see cref="SharedPicture"/>).</summary>
    /// <param name="sheet">The sheet, one of the sprites' family.</param>
    /// <param name="frame">The frame's name on it.</param>
    /// <param name="path">The picture's path in the asset tree.</param>
    /// <param name="shades">The shades' names, the first laid down first; none for the sheet's own colours.</param>
    /// <returns>The path.</returns>
    /// <exception cref="InvalidDataException">The frame shows nothing, or something else than the picture written under the name.</exception>
    private string SharedSprite(SpriteSheetId sheet, string frame, string path, params string[] shades) =>
        SharedSprite(sheet, frame, PictureTurn.None, path, shades);

    /// <summary>
    /// A frame of a sprite sheet that draws, another way round, what the picture at <paramref name="path"/> shows: turned as
    /// the picture is and held to it (<see cref="SharedPicture"/>). The game turns the picture back where it shows it.
    /// </summary>
    /// <param name="sheet">The sheet, one of the sprites' family.</param>
    /// <param name="frame">The frame's name on it.</param>
    /// <param name="turn">What turns the frame to lie as the picture does.</param>
    /// <param name="path">The picture's path in the asset tree.</param>
    /// <param name="shades">The shades' names, the first laid down first; none for the sheet's own colours.</param>
    /// <returns>The path.</returns>
    /// <exception cref="InvalidDataException">The frame shows nothing, or something else than the picture written under the name.</exception>
    private string SharedSprite(SpriteSheetId sheet, string frame, PictureTurn turn, string path, params string[] shades)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frame, shades);
        var turned = new RgbaPixel[pixels.Length];
        (int across, int down) = PictureTurns.Turn<RgbaPixel>(pixels, width, height, turn, turned);
        return SharedPicture(path, turned, across, down, EngineSheets.SpriteSource(sheet, frame, shades));
    }
}
