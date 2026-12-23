using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Pictures of Zebes among the stars: the space behind the menus, and Zebes coming clear as the gunship flies from
/// Ceres. On a wide screen the stars carry on beyond its sides (#4435), a strip of each edge shown again and again; the
/// strip is as wide as the stars that lie beside the planet at the nearer side, so the planet is never shown again
/// (#4551).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The fewest pixels of a column drawn one under another that are taken for the planet: a star is a few pixels
    /// across; the planet, a hundred.
    /// </summary>
    private const int PlanetColumnRun = 16;

    /// <summary>
    /// Whether <paramref name="path"/> is a picture of space read back: the menus', whose stars beside the planet are
    /// counted, or one of the four of the stars about Zebes, which are found in the picture of it all.
    /// </summary>
    /// <param name="path">A path in the tree, of any picture.</param>
    private static bool IsPictureOfSpace(string path) =>
        path == MenuBackground || path.StartsWith(ZebesStarsFolders, StringComparison.Ordinal);

    /// <summary>How the folders of the four pictures of the stars about Zebes begin, as it is seen from Ceres.</summary>
    private const string ZebesStarsFolders = "cinematics/ceres_destruction/stars_";

    /// <summary>The picture of space behind the choice of saved game and the options, one for both (#5558).</summary>
    private const string MenuBackground = "menus/file_select/background.png";

    /// <summary>How many columns at each side of the picture of space written at <paramref name="picture"/> show only stars.</summary>
    /// <param name="picture">The path of one of the pictures kept to be read back (<see cref="IsPictureOfSpace"/>).</param>
    /// <exception cref="InvalidDataException">No column of the picture shows the planet.</exception>
    private int StarsBesidePlanet(string picture)
    {
        RgbaPixel[] pixels = _tree.ReadPicture(picture, out Extent16<ImagePixels> size);
        return StarsBesidePlanet(picture, pixels, size.X, size.Y);
    }

    /// <summary>
    /// How many columns at each side of the picture of space <paramref name="picture"/> show only stars: from the
    /// nearer of its edges to the planet in it. The planet is found where its columns are long, and reaches out from
    /// there through every column its pixels touch: the dark edge of its disc is a few pixels tall, as a star is.
    /// </summary>
    /// <param name="picture">Its path in the tree, which an error names.</param>
    /// <param name="pixels">The picture, row by row.</param>
    /// <param name="width">How many pixels a row has.</param>
    /// <param name="height">How many rows there are.</param>
    /// <exception cref="InvalidDataException">No column of the picture shows the planet.</exception>
    private static int StarsBesidePlanet(string picture, RgbaPixel[] pixels, int width, int height)
    {
        int[] planet = [.. Enumerable.Range(0, width).Where(x => LongestRun(x) >= PlanetColumnRun)];
        if (planet.Length == 0)
            throw new InvalidDataException($"No column of the picture of space {picture} shows the planet.");
        int left = planet[0], right = planet[^1];
        while (left > 0 && Touches(left - 1, left))
            left--;
        while (right < width - 1 && Touches(right + 1, right))
            right++;
        return Math.Min(left, width - 1 - right);

        bool Drawn(int x, int y) => y >= 0 && y < height && pixels[y * width + x].A != 0;

        // Whether a pixel drawn in column x touches, side or corner, one drawn in the planet's column beside it.
        bool Touches(int x, int beside) =>
            Enumerable.Range(0, height).Any(y => Drawn(x, y) && (Drawn(beside, y - 1) || Drawn(beside, y) || Drawn(beside, y + 1)));

        int LongestRun(int x)
        {
            int longest = 0, run = 0;
            for (int y = 0; y < height; y++)
            {
                run = pixels[y * width + x].A == 0 ? 0 : run + 1;
                longest = Math.Max(longest, run);
            }

            return longest;
        }
    }
}
