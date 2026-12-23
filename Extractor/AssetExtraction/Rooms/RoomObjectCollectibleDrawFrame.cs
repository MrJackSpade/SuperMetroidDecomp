using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>One one-block collectible draw, how the block it writes collides and its artwork identity.</summary>
/// <param name="Draw">Which of the collectibles' frames it is: an item's, its orb's or its shot block's.</param>
/// <param name="Collision">How the block collides once written.</param>
/// <param name="Id">The frame's published name, in lower-case words joined by hyphens.</param>
internal readonly partial record struct RoomObjectCollectibleDrawFrame(
    CollectibleDraw Draw, RoomCollisionType Collision, string Id);
