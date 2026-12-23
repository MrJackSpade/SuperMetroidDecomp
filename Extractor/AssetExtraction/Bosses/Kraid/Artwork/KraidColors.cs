using SuperMetroid.Core.Bosses.Kraid.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Compatibility;

namespace SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;

/// <summary>Reads Kraid's extracted colour sources: one colour of a named source, and the identity of all five.</summary>
internal static partial class KraidColors
{
    /// <summary>
    /// Selects one of five named editable sources directly. Each source keeps its
    /// own loaded color bounds; unknown sources and out-of-range indices are rejected.
    /// </summary>
    /// <param name="colors">His extracted colours.</param>
    /// <param name="source">Which of the five the colour is read from; one the catalogue does not hold throws.</param>
    /// <param name="index">The colour's place in it, from 0; a health sequence's bands follow one another, sixteen colours each.</param>
    internal static RgbColor Resolve(KraidColorCatalog colors, KraidPaletteSource source, int index)
    {
        if (!colors.sources.TryGetValue(source, out IReadOnlyList<RgbColor>? band))
            throw new ArgumentOutOfRangeException(nameof(source));
        if ((uint)index >= band.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return band[index];
    }

    /// <summary>
    /// The eyes' colours under the hurt flash and under each health band, which gameplay's eye glow reads back (#1512):
    /// the health colours hold the hurt flash's colour group and then each band's, the eyes starting at the same colour
    /// of each.
    /// </summary>
    /// <param name="colors">His extracted colours.</param>
    internal static KraidEyeColours Eyes(KraidColorCatalog colors)
    {
        Dictionary<PictureShade, RgbColor[]> byShade = KraidPalettes.HealthSequence.ToDictionary(band => band.Shade, band => EyeSet(colors, band));
        return new(byShade[KraidShades.HurtFlash],
            KraidHealthBandDefinitions.HighestFirst.ToDictionary(band => band, band => (IReadOnlyList<RgbColor>)byShade[KraidShades.Health(band)]));
    }

    /// <summary>The eyes' colours of the extracted health colours' band <paramref name="band"/>.</summary>
    /// <param name="colors">His extracted colours.</param>
    /// <param name="band">The hurt flash or a health band, which says where its sixteen colours start.</param>
    private static RgbColor[] EyeSet(KraidColorCatalog colors, KraidHealthSequenceBand band) =>
        [.. Enumerable.Range(band.FirstColour + KraidPalettes.FirstEyeColour, KraidEyeGlow.Eyes)
            .Select(colour => Resolve(colors, KraidPaletteSource.Health, colour))];
}
