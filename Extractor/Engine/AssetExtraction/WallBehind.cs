using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The room's wall behind a thing whose blocks draw it on a backdrop of its own: a layer of tiles carrying nothing beneath it.</summary>
/// <param name="RowsBelow">How many rows below each of the thing's cells the level shows the wall that goes on behind it, which repeats as the wall does.</param>
/// <param name="Backdrop">The colours of the thing's blocks that are the backdrop and no part of it, compared without their opacity.</param>
internal sealed partial record WallBehind(int RowsBelow, IReadOnlyList<RgbaPixel> Backdrop)
{
    /// <summary>Whether <paramref name="pixel"/> of one of the thing's blocks is the backdrop's.</summary>
    /// <param name="pixel">The pixel.</param>
    internal bool IsBackdrop(RgbaPixel pixel) => Backdrop.Contains(pixel with { A = 255 });
}
