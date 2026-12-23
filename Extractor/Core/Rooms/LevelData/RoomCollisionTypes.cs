namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>Reads of the collision kinds' definitions (<see cref="RoomCollisionTypeDefinitions"/>).</summary>
internal static partial class RoomCollisionTypes
{
    /// <summary>The definition of <paramref name="kind"/>.</summary>
    /// <param name="kind">How a block collides.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> is undefined.</exception>
    internal static RoomCollisionTypeDefinition Of(RoomCollisionType kind) => RoomCollisionTypeDefinitions.Types[kind];

    /// <summary>Whether <paramref name="kind"/>'s blocks react to shots: the kinds that name a shootable reaction.</summary>
    /// <param name="kind">How a block collides; the block may still have no reaction.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> is undefined.</exception>
    internal static bool ReactsToShots(RoomCollisionType kind) => Of(kind).Reactions == BlockReactionFamily.Shootable;
}
