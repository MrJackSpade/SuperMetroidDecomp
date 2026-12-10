using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// An extracted image's pixels and maps with its size (#1635): a converted sheet, a picture-store page, or a sheet's image
/// assembled from the store. The one place a picture's rectangle is copied from one image to another, its colours alone or
/// its colours, recolour regions and blending together.
/// </summary>
/// <param name="Planes">The pixels, row by row from the top, with the recolour-region and blend maps where the image has them.</param>
/// <param name="Size">The image's width and height.</param>
internal readonly partial record struct ImagePlanes(SpriteImagePixels Planes, Extent16<ImagePixels> Size)
{
    /// <summary>Whether every pixel of <paramref name="rectangle"/> of this image is clear black, whatever its maps hold.</summary>
    internal bool ShowsNoPixel(FrameRectangle rectangle) => AllDefault(Planes.Pixels, rectangle);

    /// <summary>Whether every entry of <paramref name="plane"/> in <paramref name="rectangle"/> is the default; a missing plane is.</summary>
    internal bool AllDefault<T>(T[]? plane, FrameRectangle rectangle)
        where T : unmanaged
    {
        if (plane is null)
            return true;
        for (int row = 0; row < rectangle.Size.Y; row++)
        {
            if (PlaneBits.AnyHeld<T>(plane.AsSpan(((rectangle.Corner.Y + row) * Size.X) + rectangle.Corner.X, rectangle.Size.X)))
                return false;
        }
        return true;
    }
}
