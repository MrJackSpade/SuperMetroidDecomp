using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="RgbaPng"/> only the Godot game's assets use.</summary>
public static partial class RgbaPngRebirthExtensions
{
    /// <summary>Encoding a map of one value a pixel as a PNG file.</summary>
    extension(RgbaPng)
    {
        /// <summary>
        /// Encodes a greyscale map as a PNG file's bytes, one byte a pixel, as <see cref="RgbaPng.Encode"/> encodes a picture: each
        /// row by its best filter, compressed at the smallest size.
        /// </summary>
        /// <param name="size">The map's width and height in pixels.</param>
        /// <param name="greys">Its values row by row, 0 for black.</param>
        /// <param name="buffers">The room the encoding works in, which one thread at a time may use.</param>
        /// <exception cref="ArgumentException">A dimension is zero or the value count does not match.</exception>
        internal static byte[] EncodeGrey(Extent16<ImagePixels> size, ReadOnlySpan<byte> greys, RgbaPngBuffers buffers)
        {
            Ensure.NotNull(buffers);
            if (size.X == 0 || size.Y == 0 || greys.Length != size.X * size.Y)
                throw new ArgumentException($"A {size.X}x{size.Y} map needs {size.X * size.Y} values, not {greys.Length}.", nameof(greys));
            return RgbaPng.EncodeRows(size, greys, 1, RgbaPng.GreyColourType, buffers);
        }
    }
}
