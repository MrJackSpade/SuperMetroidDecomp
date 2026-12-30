using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <summary>
/// The HUD's small map as it is brought up to date: the map around the cell Samus is in, that cell marked as hers every
/// other while, and nothing of it in a room whose map is hidden. It sets the HUD's map view; it draws nothing itself.
/// </summary>
/// <param name="assists">The session's tester's assists, which say whether the whole map is revealed.</param>
internal sealed class HudMinimap(Assists.TesterAssists assists)
{
    /// <summary>How many updates the map's mark of where Samus is shows for, and then hides for.</summary>
    private const int BlinkUpdates = 8;

    /// <summary>Whether the map marks the cell Samus is in at this update of its blink, which goes by the short count.</summary>
    /// <param name="session">The game, by whose clock it blinks.</param>
    public static bool MarksHere(GameSession session) => session.Clock.ShortUpdates / BlinkUpdates % 2 == 0;

    /// <summary>Shows the map around the cell Samus is in, that cell shown as hers every other while.</summary>
    /// <param name="session">The game, whose progress says what of the map is explored.</param>
    /// <param name="room">The room she is in, whose place on its area's map, and hers in it, say which cell is hers.</param>
    /// <param name="minimap">The HUD's map view, wherever it is laid now; none in a scene without one, where nothing is shown.</param>
    /// <param name="at">Where the map's top left goes, the display's right edge reckoned in.</param>
    /// <param name="areaFolder">The folder the areas' files are in, as the HUD's values give it.</param>
    public void Show(GameSession session, Room room, MapView? minimap, Vector2I at, string areaFolder)
    {
        if (minimap is null)
            return;
        minimap.Position = at;
        // A room whose map is hidden, as a boss's may be, explores none of it, and its every cell shows blank: the
        // backing beneath, which is the cartridge's own picture of a hidden cell.
        RoomPlace place = room.Place;
        minimap.Visible = room.MapShown && place.Area.Length > 0;
        if (!minimap.Visible)
            return;
        minimap.Reveals = assists.Now(session).MapReveal;
        // The map shown is the whole world's where it lies on one map (#4928), Samus's cell where her area lies on it.
        Area area = AreaMaps.Shown(session, areaFolder, place.Area);
        Player samus = room.Player;
        var within = new Vector2I(samus.Position.X.Whole / room.MapCellSize.X, samus.Position.Y.Whole / room.MapCellSize.Y);
        minimap.Centre = AreaMaps.ShownCell(session, place) + within;

        // The mark blinks by the short count, which a door's scroll starts over.
        minimap.Here = MarksHere(session) ? minimap.Centre : null;
        minimap.Present(area, session.Progress, session.Content, session.Text);
    }
}
