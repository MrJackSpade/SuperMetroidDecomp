using Engine.Ui;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.World.Objects;
using Game.Settings;
using Game.Menus;

namespace Game.Messages;

/// <summary>
/// The stations' and the gunship's messages: their notices on the band of MODERN BANNERS, in place of the cartridge's box; and which
/// that say a station's work is done go unsaid, the look of a mod's style of the HUD telling of it.
/// </summary>
public static class StationMessages
{
    /// <summary>
    /// Whether <paramref name="doneMessage"/>, which says that a station's work is done, goes unsaid: where the look of a mod's
    /// style of the HUD says it tells of it, and the decision <see cref="Data.Decisions.HudTellsWorkDone"/> is yes, unless play is
    /// held to the cartridge's, whose message holds play a while (<see cref="CartridgePlay.Holds"/>).
    /// </summary>
    /// <param name="session">The game: its style of the HUD, its settings and the room in play, with none of which the message is said.</param>
    /// <param name="styles">The styles of the HUD.</param>
    /// <param name="doneMessage">The message's name.</param>
    public static bool HudTells(GameSession session, HudStyles styles, string doneMessage)
    {
        ArgumentNullException.ThrowIfNull(session);
        return styles.LookOf(session)?.TellsDone?.Contains(doneMessage) == true && !CartridgePlay.Holds(session)
            && session.RoomInPlay is { } room && session.Decisions.To(Data.Decisions.HudTellsWorkDone, room);
    }

    /// <summary>
    /// The notice named <paramref name="message"/> for the band, its lines as the game's words break them and, where
    /// it <paramref name="asks"/>, the words of its answers; null for a message that is no station's notice.
    /// </summary>
    /// <param name="session">The game, whose text has the words and whose band's data lists the notices.</param>
    /// <param name="message">The message's name, which its words are under too.</param>
    /// <param name="asks">Whether it waits for a yes or a no.</param>
    public static BandMessage? ForBand(GameSession session, string message, bool asks)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!VisorBand.DataOf(session.Content).Notices.Contains(message))
            return null;
        GameText text = session.Text;
        return new BandMessage("", [.. text.Get(message).Split('\n').Select(line => (IReadOnlyList<BandPiece>)[new BandPiece(line)])], [],
            Answers: asks ? (text.Get("message_yes"), text.Get("message_no")) : null);
    }
}
