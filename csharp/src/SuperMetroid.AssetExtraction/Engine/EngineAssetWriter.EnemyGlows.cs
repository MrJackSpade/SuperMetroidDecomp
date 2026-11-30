using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The enemies whose pictures give off light (the experiment of #3999): an emission map beside each of their pictures
/// (<see cref="EngineAssetTree.EmissionPath"/>), which the game's glow of the enemy (a surface emission that glows only
/// by its pictures' maps) shines and lights by. An enemy that is fire all through glows all over; one with a flame or a
/// light on it glows in that part's colours alone, found once by looking at its pictures and kept here, each glowing in
/// its own colour as brightly as it is bright against the part's brightest, squared: a pirate's eye glows full in its
/// middle and dimly at its darker rim, so it keeps its shading and its size.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colours of a space pirate's eye, its rim to its middle. Set before the table that names it, which is made in order.</summary>
    private static readonly int[] PirateEyes = [0x9c4200, 0xb58400, 0xdece00];

    /// <summary>
    /// Each glowing enemy's folder of pictures, and the colours of its pictures that glow; null for all of it. Its
    /// pictures are those in the folder itself, not those of what it throws (a folder within it).
    /// </summary>
    private static readonly (string Folder, int[]? Colours)[] GlowingEnemies =
    [
        // The face balls, red and blue, and the crawler of fire: fire all through.
        ("enemies/multiviola", null), ("enemies/viola", null), ("enemies/sova", null),
        // The hand of lava and the lava horse: lava all through.
        ("enemies/magdollite", null), ("enemies/dragon_crocomire_escape", null), ("enemies/dragon_main_hall", null),
        // The rippers with a jet: the flame of the jet alone, the red one's yellow and the green one's blue (its body's
        // blue eye is the other's colours, so each has its own).
        ("enemies/jet_ripper", [0xffa531, 0xf7ef29, 0xef8400]),
        ("enemies/grapple_ripper", [0x0039ad, 0x007bde, 0x00b5ff, 0xd6d6ff]),
        // The space pirates: their yellow eyes alone, the same colours in every pirate.
        ("enemies/walking_pirate_gold", PirateEyes), ("enemies/walking_pirate_green", PirateEyes), ("enemies/walking_pirate_grey", PirateEyes),
        ("enemies/walking_pirate_magenta", PirateEyes), ("enemies/walking_pirate_red", PirateEyes), ("enemies/walking_pirate_silver", PirateEyes),
        ("enemies/wall_pirate_gold", PirateEyes), ("enemies/wall_pirate_grey", PirateEyes), ("enemies/wall_pirate_magenta", PirateEyes),
        ("enemies/wall_pirate_silver", PirateEyes), ("enemies/ninja_pirate_gold", PirateEyes), ("enemies/ninja_pirate_silver", PirateEyes),
    ];

    /// <summary>Writes the emission map beside every picture of the enemies that glow.</summary>
    /// <exception cref="InvalidDataException">A glowing enemy has no pictures, or none of its pictures has a pixel that glows.</exception>
    private void WriteEnemyGlows()
    {
        string[] written = [.. _tree.WrittenPaths];
        foreach ((string folder, int[]? colours) in GlowingEnemies)
        {
            string[] pictures = [.. written.Where(path => Path.GetDirectoryName(path)?.Replace('\\', '/') == folder
                && path.EndsWith(".png", StringComparison.Ordinal) && Path.GetFileName(path).Count(c => c == '.') == 1)];
            if (pictures.Length == 0)
                throw new InvalidDataException($"The glowing enemy's folder {folder} has no pictures.");
            // Each colour that glows, with how strongly: as bright as it is against the brightest, squared.
            Dictionary<int, float>? glowing = null;
            if (colours is not null)
            {
                static float Brightness(int colour) => (0.2126f * (colour >> 16 & 0xff) + 0.7152f * (colour >> 8 & 0xff) + 0.0722f * (colour & 0xff)) / 255f;
                float brightest = colours.Max(Brightness);
                glowing = colours.ToDictionary(colour => colour, colour => MathF.Pow(Brightness(colour) / brightest, 2));
            }

            bool any = false;
            foreach (string picture in pictures)
            {
                RgbaPixel[] pixels;
                Extent16<ImagePixels> size;
                using (FileStream input = File.OpenRead(Path.Combine(_tree.Root, picture)))
                    pixels = RgbaPng.Read(input, out size);
                var emission = new RgbaPixel[pixels.Length];
                for (int i = 0; i < pixels.Length; i++)
                {
                    RgbaPixel pixel = pixels[i];
                    if (pixel.A == 0)
                        continue;
                    if (glowing is null)
                    {
                        emission[i] = pixel;
                        any = true;
                    }
                    else if (glowing.TryGetValue((pixel.R << 16) | (pixel.G << 8) | pixel.B, out float strength))
                    {
                        static byte Dimmed(byte value, float by) => (byte)MathF.Round(value * by);
                        emission[i] = new RgbaPixel(Dimmed(pixel.R, strength), Dimmed(pixel.G, strength), Dimmed(pixel.B, strength), pixel.A);
                        any = true;
                    }
                }

                _tree.WritePicture(EngineAssetTree.EmissionPath(picture), size.X, size.Y, emission);
            }

            if (!any)
                throw new InvalidDataException($"None of the pictures of the glowing enemy {folder} has a pixel in the colours that glow.");
        }
    }
}
