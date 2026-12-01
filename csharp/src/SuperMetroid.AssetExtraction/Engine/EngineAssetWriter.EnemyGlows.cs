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

    /// <summary>A mellow's eyes: its three reds, glowing as a space pirate's eyes do (the owner's, 2026-11-30).</summary>
    private static readonly int[] MellowEyes = [0x520010, 0xa50021, 0xff0831];

    /// <summary>
    /// A glowing enemy: its folder of pictures, and the colours of its pictures that glow (null for all of it). Its
    /// pictures are those in the folder itself, not those of what it throws (a folder within it); or, for one drawn in
    /// the room's graphics (<paramref name="InSets"/>), those in each set's folder within it. Where its glowing colours
    /// are also those of a part that does not glow, <paramref name="Only"/> names the pictures that glow and where in
    /// each its glowing part lies, its left, top, right and bottom pixels: Kraid's eyes are the red of his maw. A map
    /// is graded (each colour as bright as it is against the brightest, squared) unless <paramref name="Graded"/> is
    /// false, when it keeps the picture's own colours for the game to colour as the enemy's are shown: Kraid's eyes,
    /// whose colours his fight changes.
    /// </summary>
    /// <param name="InRegions">Colours that glow only in one region of a picture, as its map of regions numbers it: the
    /// gunship's band of lights is pictured black in its own region, the hull's outline black in another.</param>
    /// <param name="Map">The map written (<see cref="EngineAssetTree.MapPath"/>): the emission map, or one of its own for
    /// a part glowing apart from another, as a jet ripper's eye, which lights nothing, beside its flame, which does.</param>
    /// <param name="AlsoColours">More colours that glow, graded against the brightest of their own rather than of
    /// <paramref name="Colours"/>: a part shown in one set of colours or another, as a beetom's gem, green as it hops and
    /// red as it drains, each as bright in its own colours.</param>
    /// <param name="Below">Whether its pictures are any beneath its folder, however deep, rather than those in the folder
    /// itself: a power bomb, pictured in the folder of every set of beams.</param>
    /// <param name="Named">How the names of its pictures begin, where its folder holds others' pictures too; null for any.</param>
    private sealed partial record GlowingEnemy(
        string Folder, int[]? Colours, bool InSets = false, (string Picture, int Left, int Top, int Right, int Bottom)[]? Only = null, bool Graded = true,
        (int Colour, int Region)[]? InRegions = null, string Map = "emission", int[]? AlsoColours = null, bool Below = false, string? Named = null);

    /// <summary>The colours of an eye door's eye, the same in every set that draws it.</summary>
    private static readonly int[] EyeDoorEye = [0x632900, 0xbd7300, 0xffb500, 0xffffff];

    /// <summary>The colours of a fireflea's light, the glowing ball of its body, dim to bright.</summary>
    private static readonly int[] FirefleaLight = [0x8c0000, 0xd62900, 0xde4200, 0xff6b00, 0xffbd00, 0xd6d6ff];

    /// <summary>
    /// The colours of the red ripper's jet of flame, its yellow heart to its dark red edge: its shell's highlight and its
    /// body share them, so where the flame lies in each picture is kept (<see cref="JetRipperFlameAt"/>).
    /// </summary>
    private static readonly int[] JetRipperFlame = [0xf7ef29, 0xffa531, 0x9c1018, 0x5a1010];

    /// <summary>Where the red ripper's flame lies in each picture of it flying, found once by looking at them; frozen, it has none.</summary>
    private static readonly (string Picture, int Left, int Top, int Right, int Bottom)[] JetRipperFlameAt =
    [
        ("grapple_ripper_flying_left_flame_long", 43, 7, 55, 14), ("grapple_ripper_flying_left_flame_medium", 40, 8, 50, 13),
        ("grapple_ripper_flying_left_flame_short", 40, 9, 47, 11), ("grapple_ripper_flying_right_flame_long", 0, 7, 12, 14),
        ("grapple_ripper_flying_right_flame_medium", 5, 8, 15, 13), ("grapple_ripper_flying_right_flame_short", 8, 9, 15, 11),
    ];

    /// <summary>
    /// The red ripper's blue eye, dark to bright: no other part of it is in these colours. It glows as a space pirate's
    /// eyes do, by a map of its own that lights nothing about it (the owner's, 2026-11-30), beside its flame's.
    /// </summary>
    private static readonly int[] JetRipperEye = [0x0039ad, 0x007bde];

    /// <summary>
    /// A beetom's gem, its eye, dark to bright: green as it hops and crawls, red while it holds Samus and drains her. No
    /// other part of it is in these colours. Each glows lighting nothing, kept as pictured for its glow to show in the
    /// colours the beetom shows them in, his own (the owner's, 2026-11-30).
    /// </summary>
    private static readonly int[] BeetomGemGreen = [0x008c52, 0x00ce73, 0x00ff9c], BeetomGemRed = [0x730808, 0xbd2121, 0xff3139];

    /// <summary>
    /// A power bomb's purple, pulsing bright, dimming and dark, one in each picture: no other part of it is in these
    /// colours. It glows as pictured, lighting nothing (the owner's, 2026-11-30).
    /// </summary>
    private static readonly int[] PowerBombPurple = [0xef00ff, 0xa500b5, 0x520063];

    /// <summary>The colours of Kraid's eyes, which are those of his maw too, and the white of the glints in them.</summary>
    private static readonly int[] KraidEyeColours = [0x6b0021, 0xb50031, 0xef63ad, 0xffffff];

    /// <summary>Where Kraid's eyes lie in each picture of his head, found once by looking at them.</summary>
    private static readonly (string Picture, int Left, int Top, int Right, int Bottom)[] KraidEyesAt =
    [
        ("resting_head", 72, 45, 84, 55), ("head_mouth_closed", 72, 45, 84, 55), ("head_mouth_opening", 74, 39, 86, 49),
        ("head_mouth_open", 88, 30, 97, 43), ("head_mouth_wider", 80, 32, 90, 44),
    ];

    /// <summary>The glowing enemies. Set after the colours it names, as it is made in order.</summary>
    private static readonly GlowingEnemy[] GlowingEnemies =
    [
        // The face balls, red and blue, and the crawler of fire: fire all through.
        new("enemies/multiviola", null), new("enemies/viola", null), new("enemies/sova", null),
        // The hand of lava and the lava horse: lava all through.
        new("enemies/magdollite", null), new("enemies/dragon_crocomire_escape", null), new("enemies/dragon_main_hall", null),
        // The rippers with a jet: the flame of the jet alone, the red one's where its flame lies, to its dark edge, and the
        // green one's blue (its body's blue eye is the other's colours, so each has its own).
        new("enemies/jet_ripper", JetRipperFlame, Only: JetRipperFlameAt, Graded: false),
        new("enemies/jet_ripper", JetRipperEye, Map: "eye"),
        // A beetom's gem, in both its colours.
        new("enemies/beetom", BeetomGemGreen, Graded: false, AlsoColours: BeetomGemRed),
        // Samus's power bomb, in the pictures of each set of beams: its purple.
        new("samus/shots", PowerBombPurple, Graded: false, Below: true, Named: "power_bomb_"),
        new("enemies/grapple_ripper", [0x0039ad, 0x007bde, 0x00b5ff, 0xd6d6ff]),
        // The space pirates: their yellow eyes alone, the same colours in every pirate.
        new("enemies/mellow", MellowEyes),
        new("enemies/walking_pirate_gold", PirateEyes), new("enemies/walking_pirate_green", PirateEyes), new("enemies/walking_pirate_grey", PirateEyes),
        new("enemies/walking_pirate_magenta", PirateEyes), new("enemies/walking_pirate_red", PirateEyes), new("enemies/walking_pirate_silver", PirateEyes),
        new("enemies/wall_pirate_gold", PirateEyes), new("enemies/wall_pirate_grey", PirateEyes), new("enemies/wall_pirate_magenta", PirateEyes),
        new("enemies/wall_pirate_silver", PirateEyes), new("enemies/ninja_pirate_gold", PirateEyes), new("enemies/ninja_pirate_silver", PirateEyes),
        // An eye door's eye, in each set that draws it; a fireflea's glowing body; Kraid's eyes.
        new("enemies/eye_door_eye", EyeDoorEye, InSets: true), new("enemies/fireflea", FirefleaLight),
        new("bosses/kraid/body", KraidEyeColours, Only: KraidEyesAt, Graded: false),
        // The gunship: its visor's greens, and its band of lights, pictured black in their own region, which its glow
        // turns red; kept as pictured, for the game to show each as its visual's colours have it.
        new("objects/gunship", [0x00ff73, 0x00a54a, 0x006329], Graded: false, InRegions: [(0x000000, 1)]),
    ];

    /// <summary>Writes the emission map beside every picture of the enemies that glow.</summary>
    /// <exception cref="InvalidDataException">A glowing enemy has no pictures, or none of its pictures has a pixel that glows.</exception>
    private void WriteEnemyGlows()
    {
        string[] written = [.. _tree.WrittenPaths];
        foreach ((string folder, int[]? colours, bool inSets, var only, bool graded, var inRegions, string map, int[]? alsoColours, bool below, string? named) in GlowingEnemies)
        {
            static string? Folder(string? path) => Path.GetDirectoryName(path)?.Replace('\\', '/');
            string[] pictures = [.. written.Where(path => (below ? path.Replace('\\', '/').StartsWith(folder + "/", StringComparison.Ordinal)
                    : (inSets ? Folder(Folder(path)) : Folder(path)) == folder)
                && (named is null || Path.GetFileName(path).StartsWith(named, StringComparison.Ordinal))
                && path.EndsWith(".png", StringComparison.Ordinal) && Path.GetFileName(path).Count(c => c == '.') == 1
                && (only is null || only.Any(part => part.Picture == Path.GetFileNameWithoutExtension(path))))];
            if (pictures.Length == 0)
                throw new InvalidDataException($"The glowing enemy's folder {folder} has no pictures.");
            if (only?.FirstOrDefault(part => !pictures.Any(path => Path.GetFileNameWithoutExtension(path) == part.Picture)) is { Picture: { } missing })
                throw new InvalidDataException($"The glowing enemy's folder {folder} has no picture {missing}.");
            // Each colour that glows, with how strongly: as bright as it is against the brightest of its set, squared.
            Dictionary<int, float>? glowing = null;
            if (colours is not null)
            {
                static float Brightness(int colour) => (0.2126f * (colour >> 16 & 0xff) + 0.7152f * (colour >> 8 & 0xff) + 0.0722f * (colour & 0xff)) / 255f;
                glowing = [];
                foreach (int[] set in alsoColours is null ? [colours] : new[] { colours, alsoColours })
                {
                    float brightest = set.Max(Brightness);
                    foreach (int colour in set)
                        glowing.Add(colour, graded ? MathF.Pow(Brightness(colour) / brightest, 2) : 1f);
                }
            }

            bool any = false;
            foreach (string picture in pictures)
            {
                RgbaPixel[] pixels;
                Extent16<ImagePixels> size;
                using (FileStream input = File.OpenRead(Path.Combine(_tree.Root, picture)))
                    pixels = RgbaPng.Read(input, out size);
                var emission = new RgbaPixel[pixels.Length];
                var part = only?.Single(each => each.Picture == Path.GetFileNameWithoutExtension(picture));
                // The region each pixel lies in, by the picture's map of regions; the first for a picture with none.
                int[]? regions = null;
                string regionMap = EngineAssetTree.RegionMapPath(picture);
                if (inRegions is not null && File.Exists(Path.Combine(_tree.Root, regionMap)))
                {
                    using FileStream regionPixels = File.OpenRead(Path.Combine(_tree.Root, regionMap));
                    regions = [.. RgbaPng.Read(regionPixels, out _).Select(grey => EngineAssetTree.MostRegions - 1 - grey.R)];
                }
                for (int i = 0; i < pixels.Length; i++)
                {
                    RgbaPixel pixel = pixels[i];
                    if (pixel.A == 0)
                        continue;
                    if (part is { } within && (i % size.X < within.Left || i % size.X > within.Right || i / size.X < within.Top || i / size.X > within.Bottom))
                        continue;
                    int colourOf = (pixel.R << 16) | (pixel.G << 8) | pixel.B;
                    if (inRegions is not null && inRegions.Contains((colourOf, regions?[i] ?? 0)))
                    {
                        emission[i] = pixel;
                        any = true;
                    }
                    else if (glowing is null)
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

                _tree.WritePicture(EngineAssetTree.MapPath(picture, map), size.X, size.Y, emission);
            }

            if (!any)
                throw new InvalidDataException($"None of the pictures of the glowing enemy {folder} has a pixel in the colours that glow.");
        }
    }
}
