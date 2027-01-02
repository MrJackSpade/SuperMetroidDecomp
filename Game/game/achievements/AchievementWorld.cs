using Engine.Core;
using Engine.World;
using Engine.World.Objects;
using Game.Data;

namespace Game.Achievements;

/// <summary>
/// The world's places and rooms the achievements count (#5971): the item places of each area, the rooms of Zebes to visit, and
/// the map cells of each room; worked out from the world's index and layout once, as first asked.
/// </summary>
internal sealed class AchievementWorld
{
    /// <summary>The areas of Zebes, whose rooms are the planet's.</summary>
    public static readonly IReadOnlySet<string> ZebesAreas = new HashSet<string>(StringComparer.Ordinal)
    {
        Areas.Crateria, Areas.Brinstar, Areas.Norfair, Areas.WreckedShip, Areas.Maridia, Areas.Tourian,
    };

    /// <summary>The session whose world it is.</summary>
    private readonly GameSession _session;

    /// <summary>The counted item places of each area, by the names the places are remembered by; made as first asked.</summary>
    private Dictionary<string, List<string>>? _itemPlaces;

    /// <summary>The map cells of each room asked for, by its scene.</summary>
    private readonly Dictionary<string, IReadOnlyList<(string Area, int Column, int Row)>> _cells = new(StringComparer.Ordinal);

    /// <summary>The rooms of Zebes to visit; made as first asked.</summary>
    private IReadOnlyList<string>? _roomsToVisit;

    /// <summary>A world of <paramref name="session"/>'s.</summary>
    /// <param name="session">The session whose world it is.</param>
    private AchievementWorld(GameSession session) => _session = session;

    /// <summary>The world of <paramref name="session"/>'s game.</summary>
    /// <param name="session">The session whose world it is.</param>
    public static AchievementWorld Of(GameSession session) => new(session ?? throw new ArgumentNullException(nameof(session)));

    /// <summary>The counted item places of <paramref name="area"/>, by the names the places are remembered by.</summary>
    /// <param name="area">The area's name.</param>
    /// <exception cref="InvalidOperationException">An item place lies in no room of the world.</exception>
    public IReadOnlyList<string> ItemPlacesIn(string area)
    {
        if (_itemPlaces is null)
        {
            _itemPlaces = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            foreach ((string place, string type) in _session.Layout.Items)
            {
                if (!ItemType.Read(_session.Content, type).IsCounted)
                    continue;
                if (!_session.WorldIndex.ItemRooms.TryGetValue(place, out string? room))
                    throw new InvalidOperationException($"The item place \"{place}\" lies in no room of the world.");
                string of = _session.Layout.PlaceOf(room).Area;
                if (!_itemPlaces.TryGetValue(of, out List<string>? places))
                    _itemPlaces[of] = places = [];
                places.Add(place);
            }
        }

        return _itemPlaces.TryGetValue(area, out List<string>? found) ? found : [];
    }

    /// <summary>
    /// The rooms of Zebes to visit: each room of its areas that has map cells of its own and shows its map, where its cells are
    /// marked as she explores it (<see cref="ZebesPlaces.HidesMap"/>).
    /// </summary>
    public IReadOnlyList<string> RoomsToVisit => _roomsToVisit ??=
    [
        .. _session.WorldIndex.Rooms.Where(room =>
            ZebesAreas.Contains(_session.Layout.PlaceOf(room).Area) && !ZebesPlaces.HidesMap.Contains(room) && CellsOf(room).Count > 0),
    ];

    /// <summary>The map cells the room of <paramref name="room"/> takes, each its area, its column and its row.</summary>
    /// <param name="room">The room's scene.</param>
    public IReadOnlyList<(string Area, int Column, int Row)> CellsOf(string room)
    {
        if (_cells.TryGetValue(room, out IReadOnlyList<(string, int, int)>? cells))
            return cells;
        RoomPlace place = _session.Layout.PlaceOf(room);
        cells = place.Area.Length == 0
            ? []
            : [.. _session.WorldIndex.ShapeOf(room, _session.Layout.Shapes).Select(cell => (place.Area, place.MapCell.X + cell.X, place.MapCell.Y + cell.Y))];
        _cells[room] = cells;
        return cells;
    }
}
