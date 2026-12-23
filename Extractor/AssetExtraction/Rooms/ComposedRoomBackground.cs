using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// A composed library background image (#1392, #1466): its sheet, the cells whose pictures change with the room's
/// appearance inputs, and which of the room's palettes colours each part of it.
/// </summary>
/// <param name="Sheet">The image's sheet, one frame of what it shows.</param>
/// <param name="Cells">The cells the block sheet pictures for their inputs' values.</param>
/// <param name="TilePalettes">The background palette, 0 to 7, that colours each 8x8 tile of the image, row by row.</param>
internal sealed partial record ComposedRoomBackground(ComposedSpriteSheet Sheet, IReadOnlyList<RoomBackgroundCell> Cells, IReadOnlyList<int> TilePalettes);
