using Engine.Configuration;
using Engine.Core;
using Engine.World.Objects;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// VARIA's NO ITEM FANFARE (#3026; Sadiztyk Fish's <c>itemsounds.asm</c>), where it is allowed
/// (<see cref="CartridgePlay.Allows"/>): an item's collection plays one short sound in place of the fanfare, which its
/// type's data gives by the patch's table (<see cref="ItemType.BriefSound"/>), its
/// message can be dismissed after 32 updates in place of 360, the room's music plays on, and no message box cuts off
/// the sounds playing as it opens. Without it every item is announced as its own type has it.
/// </summary>
public static class NoItemFanfare
{
    /// <summary>How many updates an item's message holds with the option: the patch's <c>$85:8491</c>.</summary>
    public const int MessageHoldUpdates = 32;

    /// <summary>Whether the option holds for <paramref name="session"/> now.</summary>
    /// <param name="session">The game, by its player's settings and whether its play is held to the cartridge's.</param>
    private static bool Holds(GameSession session) => CartridgePlay.Allows(session, new PlayerSettings(session.Configuration).NoItemFanfare);

    /// <summary>How <paramref name="type"/>'s collection is announced in <paramref name="session"/>.</summary>
    /// <param name="session">The game, by whether the option holds in it.</param>
    /// <param name="type">The item's type; with the option, its data says the sound it plays in place of the fanfare ("brief_sound"), a mod's item as the game's own.</param>
    public static ItemAnnouncement Announces(GameSession session, ItemType type) =>
        Holds(session) ? ItemAnnouncement.Brief(type, MessageHoldUpdates) : ItemAnnouncement.Of(type);

    /// <summary>Whether a message box cuts off the sounds playing as it opens: not with the option (the patch's <c>$85:8089</c>).</summary>
    /// <param name="session">The game, by whether the option holds in it.</param>
    public static bool MessagesCutSoundsOff(GameSession session) => !Holds(session);
}
