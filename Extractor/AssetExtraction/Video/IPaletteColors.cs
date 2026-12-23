
using SuperMetroid.Core.Assets;
namespace SuperMetroid.AssetExtraction.Video;

/// <summary>
/// The 256 colours the extractor's palette views read and write (#1358, #1422): an import scratch CGRAM, or a
/// frontend screen's own colours viewed by palette position.
/// </summary>
public interface IPaletteColors
{
    /// <summary>The colours, in palette order.</summary>
    ReadOnlySpan<RgbColor> Colors { get; }

    /// <summary>Writes the colour at <paramref name="index"/>.</summary>
    /// <param name="index">The place in the palette, 0 through 255.</param>
    /// <param name="color">What <see cref="Colors"/> holds there from now on.</param>
    void SetColor(int index, RgbColor color);
}
