using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>Immutable ordinary beam colors, as installed (#1596); selection and charge/Hyper animation remain engine-owned.</summary>
public sealed partial class InstalledBeamPalettes
{
    /// <summary>Each selection's installed colours (<see cref="BeamPaletteFile.Selections"/>).</summary>
    private readonly IReadOnlyDictionary<SamusBeamCombination, RgbColor[]> palettes;

    /// <summary>Keeps each selection's colours, as installed.</summary>
    /// <exception cref="ArgumentException">A selection has no colours, or not sixteen.</exception>
    internal InstalledBeamPalettes(IReadOnlyDictionary<SamusBeamCombination, RgbColor[]> palettes)
    {
        Ensure.NotNull(palettes);
        if (palettes.Count != BeamPaletteFile.Selections.Count || BeamPaletteFile.Selections.Any(selection =>
                !palettes.TryGetValue(selection, out RgbColor[]? colours) || colours is null || colours.Length != BeamPaletteDefinitions.ColorCount))
            throw new ArgumentException($"Beam palettes need {BeamPaletteDefinitions.ColorCount} colours for each of {BeamPaletteFile.Selections.Count} selections.", nameof(palettes));
        this.palettes = palettes.ToDictionary(entry => entry.Key, entry => (RgbColor[])[.. entry.Value]);
    }

    /// <summary>One colour of <paramref name="selection"/>'s palette.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The selection has no palette, or the colour lies past the sixteen.</exception>
    public RgbColor ColourOf(SamusBeamCombination selection, int color)
    {
        if (!BeamPaletteFile.Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return Ensure.Listed(palettes, selection)[Ensure.BetweenInclusive(0, BeamPaletteDefinitions.ColorCount - 1, color)];
    }

    /// <summary>All sixteen colours of <paramref name="selection"/>'s palette.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The selection has no palette.</exception>
    public RgbColor[] Colours(SamusBeamCombination selection)
    {
        if (!BeamPaletteFile.Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return [.. Ensure.Listed(palettes, selection)];
    }
}
