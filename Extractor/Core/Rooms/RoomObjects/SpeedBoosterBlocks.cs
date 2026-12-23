using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Rooms.LevelData;
using static SuperMetroid.Core.Rooms.RoomObjects.SpeedBoosterBlockObjectDefinitions;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>Which Speed Booster block a behaviour and area select.</summary>
internal static partial class SpeedBoosterBlocks
{
    /// <summary>
    /// Resolves precisely the two common and four Brinstar reactions that select the Speed Booster block setup, giving the
    /// crumble the selected block plays. The extractor resolves the other areas' own reactions to what they are (#1805).
    /// </summary>
    /// <param name="behavior">The block's behaviour, of which only the special-block reaction is read.</param>
    /// <param name="crumble">The change that breaks the block and, if it respawns, restores it; null when the answer is false.</param>
    public static bool TryResolve(RoomBlockBehavior behavior, [MaybeNullWhen(false)] out BlockReactionChange crumble)
    {
        if (behavior.Special is not { } reaction)
        {
            crumble = null;
            return false;
        }
        return CommonBlocks.TryGetValue(reaction, out crumble) || BrinstarBlocks.TryGetValue(reaction, out crumble);
    }
}
