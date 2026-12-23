using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;

/// <summary>The shape of the Tourian statue's extracted colours (#1415).</summary>
public static partial class TourianStatueColorDefinitions
{
    /// <summary>Each boss statue's eye glow shade, keyed by the statue it belongs to (#1747, #2482, #2565).</summary>
    public static IReadOnlyDictionary<SuperMetroid.Core.Areas.Tourian.TourianStatue, PictureShade> EyeGlows { get; } =
        new Dictionary<SuperMetroid.Core.Areas.Tourian.TourianStatue, PictureShade>
        {
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Phantoon] = TourianStatueShades.PhantoonEyeGlow,
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Ridley] = TourianStatueShades.RidleyEyeGlow,
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Draygon] = TourianStatueShades.DraygonEyeGlow,
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Kraid] = TourianStatueShades.KraidEyeGlow,
        };

    /// <summary>The order the statue sheets list the boss statues' eye-glow shades in (#2567).</summary>
    public static IReadOnlyList<SuperMetroid.Core.Areas.Tourian.TourianStatue> EyeGlowOrder { get; } =
    [
        SuperMetroid.Core.Areas.Tourian.TourianStatue.Phantoon,
        SuperMetroid.Core.Areas.Tourian.TourianStatue.Ridley,
        SuperMetroid.Core.Areas.Tourian.TourianStatue.Draygon,
        SuperMetroid.Core.Areas.Tourian.TourianStatue.Kraid,
    ];

    /// <summary>
    /// The background palette, 0 to 7, that colours each statue drawn in the room's background picture, and nothing else of
    /// it: Kraid's the last, the sixth of the room's tile groups, and Draygon's the one before it. The cartridge greys each by
    /// changing its palette alone, so a tile of the picture is of the statue whose palette it names.
    /// </summary>
    public static IReadOnlyDictionary<SuperMetroid.Core.Areas.Tourian.TourianStatue, int> BackgroundPalettes { get; } =
        new Dictionary<SuperMetroid.Core.Areas.Tourian.TourianStatue, int>
        {
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Kraid] = 7,
            [SuperMetroid.Core.Areas.Tourian.TourianStatue.Draygon] = 6,
        };

    /// <summary>The colours of one eye glow.</summary>
    public const int EyeColorCount = 4;

    /// <summary>The eight grey colours a released statue turns; its animated tiles choose which colours they replace.</summary>
    public const int GreyColorCount = 8;
}
