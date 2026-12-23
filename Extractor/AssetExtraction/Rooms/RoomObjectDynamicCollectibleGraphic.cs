using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The eight palette selector bytes and 256 raw 4bpp character bytes consumed by
/// bank-$84 instruction <c>$8764</c> for one permanent-item kind.
/// </summary>
/// <param name="Kind">The item the characters picture, one that is not a tank.</param>
/// <param name="PaletteOffsets">The background palette of each tile, 0 through 7: four of the first frame, then four of the second.</param>
/// <param name="Tiles">The eight characters, 32 bytes each, in the same order.</param>
public sealed partial record RoomObjectDynamicCollectibleGraphic(
    InWorldCollectibleKind Kind,
    ReadOnlyMemory<byte> PaletteOffsets,
    ReadOnlyMemory<byte> Tiles);
