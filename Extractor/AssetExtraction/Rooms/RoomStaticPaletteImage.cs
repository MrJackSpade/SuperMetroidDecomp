using SuperMetroid.Core;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// A room palette's colours in the cartridge's order (#1464): what the extractor composers colour room sheets from. Core
/// never holds the palette, and no host loads it (#1544).
/// </summary>
internal static partial class RoomStaticPaletteImage
{
    /// <summary>The 128 background colours <paramref name="palette"/> loads, in the cartridge's order.</summary>
    /// <param name="palette">The room palette.</param>
    /// <returns>A new array, the caller's own to change.</returns>
    internal static RgbColor[] Colours(RoomStaticPalette palette) => Ensure.NotNull(palette).Colours.ToArray();
}
