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

/// <content>
/// The map: as the look of a mod's style sees it, where its cells lie, and as the map of a saved game closes onto it.
/// </content>
public partial class Hud
{
    /// <summary>The look's folder of the area maps a look is shown: the pause screen's, whose cells hold nothing but themselves.</summary>
    private const string MapFolder = "areas";

    /// <summary>The map as the look of a mod's style sees it, and the room it was last asked for in: the same one for as long as she is in the room; none before it is asked for, or with the game's own styles.</summary>
    private (Room Room, SeenMap Map)? _map;

    /// <summary>The map of the area of <paramref name="room"/> as a look sees it; none where the room is on no map.</summary>
    private SeenMap? MapSeen(GameSession session, Room room)
    {
        if (room.Place.Area.Length == 0)
            return null;
        if (_map?.Room != room)
            _map = (room, new SeenMap(room, () => AreaMaps.Of(session, MapFolder, room.Place.Area)));
        return _map?.Map;
    }

    /// <summary>Where the map's cells lie on the standard screen, as the HUD was last shown; none while it shows none.</summary>
    public Rect2I? MapWindow => MinimapNode is { Visible: true } minimap
        ? new Rect2I((Vector2I)(minimap.Position + Offset), MinimapCells * DigitWidth) : null;

    /// <summary>The HUD's map as it is now, but as many as <paramref name="cells"/> about the same cell, for the map of a saved game to close onto it as (<see cref="HudPages.SaveMap"/>); none while it shows none.</summary>
    /// <param name="session">The game, whose progress says what of the map is explored.</param>
    /// <param name="room">The room she is in, whose area's map it is.</param>
    /// <param name="cells">How many cells of it are made, across and down, both odd so that hers is in the middle.</param>
    public HudMapPictures? MapOf(GameSession session, Room room, Vector2I cells)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(room);
        if (MinimapNode is not { Visible: true } minimap)
            return null;
        var map = new MapView { Name = "HudCells", Window = cells, Centre = minimap.Centre, Reveals = minimap.Reveals };
        map.Present(AreaMaps.Shown(session, Values.AreaFolder, room.Place.Area), session.Progress, session.Content, session.Text);
        HudStylesData styles = StylesOf(session.Content);
        Texture2D border = session.Content.LoadTexture(styles.MapBorder.Picture);
        return new HudMapPictures(map, MinimapCells * DigitWidth, session.Content.LoadTexture(_minimapBacking), border,
            new Rect2I(new Vector2I(styles.MapBorder.X, styles.MapBorder.Y) - _minimapAt, (Vector2I)border.GetSize()), new Color(styles.Edge));
    }
}
