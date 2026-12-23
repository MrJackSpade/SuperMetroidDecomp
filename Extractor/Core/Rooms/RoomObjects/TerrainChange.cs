namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The authored timing of a change a room object makes to the terrain at its block (#1554): how many updates pass
/// before its first frame draws, and its frames in order, each staying for its own updates. The change ends on the
/// update after its last frame's updates run out; a change with no frames ends on its first update.
/// </summary>
/// <param name="FirstFrameDelay">The updates from the object's spawn to its first frame, at least one.</param>
/// <param name="Frames">The frames in the order they draw.</param>
internal sealed partial record TerrainChange(int FirstFrameDelay, IReadOnlyList<TerrainChangeFrame> Frames)
{
    /// <summary>A change that draws <paramref name="draw"/> on the object's first update and ends on its second.</summary>
    /// <param name="draw">The only frame, whose blocks stay in the room once the change has ended.</param>
    internal static TerrainChange DrawnOnce(RoomObjectDraw draw) => new(1, [new TerrainChangeFrame(draw, 1)]);

    /// <summary>
    /// A breakup over a breaking block's four looks (#2557): <paramref name="first"/>, <paramref name="second"/> and
    /// <paramref name="third"/> each show for <paramref name="imageUpdates"/>, and the last, <paramref name="cleared"/>, for one
    /// update; <paramref name="sound"/>, when there is one, is requested at <paramref name="soundPriority"/> with the first.
    /// </summary>
    /// <param name="first">The look drawn on the object's first update.</param>
    /// <param name="second">The look after it.</param>
    /// <param name="third">The last look before the blocks are gone.</param>
    /// <param name="cleared">What is left in the blocks' place, which stays.</param>
    /// <param name="imageUpdates">The updates each of the first three looks shows.</param>
    /// <param name="sound">The breakup's sound, or null for a silent one.</param>
    /// <param name="soundPriority">How the sound's request ranks against others; unused when there is no sound.</param>
    internal static TerrainChange Breakup(RoomObjectDraw first, RoomObjectDraw second, RoomObjectDraw third, RoomObjectDraw cleared,
        int imageUpdates, SoundEffectId? sound, SoundRequestPriority soundPriority) => new(1,
    [
        new(first, imageUpdates, SoundBefore: sound) { SoundPriority = soundPriority },
        new(second, imageUpdates),
        new(third, imageUpdates),
        new(cleared, 1),
    ]);
}
