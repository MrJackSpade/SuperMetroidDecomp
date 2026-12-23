using System.Collections.Concurrent;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Which sets of graphics draw a still thing in the same colours, and the writing of its picture once for each colouring (#5504, #5534).</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The colourings of each still thing that several sets of graphics draw alike, by the name of its picture. Any other's
    /// picture is written for each set that shows it.
    /// </summary>
    private static readonly Dictionary<string, ThingColourings> FixtureColourings = new ThingColourings[]
    {
        // The doorway a door's cap stands in, in the colours the caps are in: Crocomire's set alone has colours of its own for it.
        new("doorway",
        [
            ("plain",
            [
                "blue_refill", "draygon", "green_blue_brinstar", "heated_norfair", "kraid", "lower_crateria", "map_statues",
                "mother_brain", "old_tourian", "red_brinstar_kraid", "sandless_maridia", "sandy_maridia", "save_station",
                "statues_hall", "tourian", "unheated_norfair", "upper_crateria", "wrecked_ship_map_power_off",
                "wrecked_ship_power_off", "wrecked_ship_power_on", "yellow_refill",
            ]),
            ("crocomire", ["crocomire"]),
        ]),
        // The Chozo sitting with an item in its hand (#5534): the two sets of Brinstar draw it alike, and every other in colours of its own.
        new("seated_chozo",
        [
            ("brinstar", ["green_blue_brinstar", "red_brinstar_kraid"]),
            ("heated_norfair", ["heated_norfair"]),
            ("lower_crateria", ["lower_crateria"]),
            ("sandless_maridia", ["sandless_maridia"]),
            ("sandy_maridia", ["sandy_maridia"]),
            ("unheated_norfair", ["unheated_norfair"]),
            ("upper_crateria", ["upper_crateria"]),
        ]),
        // The machine an elevator's pad rests in (#5538): the sets of Brinstar and Tourian draw it alike.
        new(ElevatorFrame,
        [
            ("brinstar_and_tourian", ["green_blue_brinstar", "red_brinstar_kraid", "tourian"]),
            ("heated_norfair", ["heated_norfair"]),
            ("sandless_maridia", ["sandless_maridia"]),
            ("unheated_norfair", ["unheated_norfair"]),
        ]),
    }.ToDictionary(colourings => colourings.Thing, StringComparer.Ordinal);

    /// <summary>What was first drawn of each picture of a thing of <see cref="FixtureColourings"/>, by the picture's path: what every set that shows it is held to.</summary>
    private readonly ConcurrentDictionary<string, EngineLayouts.LaidBlocks> _colouredFixtures = new(StringComparer.Ordinal);

    /// <summary>The folder that a still thing's picture is in for one set of graphics: named for the colouring the set shows it in, or else for the set.</summary>
    /// <param name="name">What the thing is called.</param>
    /// <param name="graphics">The set's name as the game's files write it.</param>
    /// <exception cref="InvalidDataException">The thing has colourings, and the set is in none of them.</exception>
    private static string FixturePictureFolder(string name, string graphics) =>
        $"{FixtureFolder(name)}/{(FixtureColourings.TryGetValue(name, out ThingColourings? colourings) ? colourings.In(graphics) : graphics)}";

    /// <summary>The one path that names a still thing's picture in every set of graphics.</summary>
    /// <param name="name">What the thing is called.</param>
    /// <param name="look">The picture's name, for one of several the thing shows by turns; the thing's own when not given.</param>
    private static string FixturePicturePath(string name, string? look = null) =>
        $"{FixtureFolder(name)}/{(FixtureColourings.ContainsKey(name) ? ColouringOf(name) : EngineRoomObjects.GraphicsPlaceholder)}/{look ?? name}.png";

    /// <summary>Whether two drawings of a still thing show the same, pixel for pixel, their parts in front and their regions too; what a clear pixel holds does not count.</summary>
    /// <param name="one">The one.</param>
    /// <param name="other">The other.</param>
    private static bool ShowTheSame(EngineLayouts.LaidBlocks one, EngineLayouts.LaidBlocks other)
    {
        return (one.Width, one.Height) == (other.Width, other.Height) && Alike(one.Pixels, other.Pixels) && Alike(one.Front, other.Front)
            && one.Regions.AsSpan().SequenceEqual(other.Regions) && one.FrontRegions.AsSpan().SequenceEqual(other.FrontRegions);

        static bool Alike(RgbaPixel[] pixels, RgbaPixel[] others) =>
            pixels.Zip(others).All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));
    }
}
