using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Where the fixtures the extractor takes out of each layout stand, for the rooms' files (<see cref="RoomFileWriter"/>), which place
/// each one in its room: the things drawn with the level's blocks, the doorways the doors stand in, and the plants that seize Samus.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>The doorways found in each layout, by its path, each by its name and the column and row of its first cell, in the order found.</summary>
    private readonly Dictionary<string, List<(string Name, int Column, int Row)>> _doorwaysAt = new(StringComparer.Ordinal);

    /// <summary>The plants found in each layout, by its path, each by its kind and its cell, in the order found.</summary>
    private readonly Dictionary<string, List<(string Kind, int Column, int Row)>> _plantsAt = new(StringComparer.Ordinal);

    /// <summary>The fixtures that changes to each layout show or hide, by its path, in the order placed (<see cref="PlaceFixture"/>).</summary>
    private readonly Dictionary<string, List<FixturePlaceData>> _ofChanges = new(StringComparer.Ordinal);

    /// <summary>The patches of each layout, by its path, that hide the fixtures of some names whose cells they change (<see cref="HideFixturesUnder"/>).</summary>
    private readonly Dictionary<string, List<(string Patch, IReadOnlyCollection<string> Names)>> _hiding = new(StringComparer.Ordinal);

    /// <summary>
    /// Places in a layout a fixture that a change to its room shows or hides, as the extractor draws it for that change: the room's
    /// file places it there, shown and hidden as it says.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="state">The state whose layout it stands in.</param>
    /// <param name="place">Where it stands and what shows and hides it; the same place given again, by another state of the layout, is placed once.</param>
    internal void PlaceFixture(RoomDefinition room, RoomStateSettings state, FixturePlaceData place)
    {
        string path = PathOf(room, state);
        if (!_ofChanges.TryGetValue(path, out List<FixturePlaceData>? placed))
            _ofChanges[path] = placed = [];
        // States that share a layout place it there once.
        if (!placed.Any(other => other.Same(place)))
            placed.Add(place);
    }

    /// <summary>Has each fixture of the names given that a patch of a layout changes a cell of hidden while the patch is applied.</summary>
    /// <param name="room">The room.</param>
    /// <param name="state">The state whose layout has the patch.</param>
    /// <param name="patch">The patch, given already.</param>
    /// <param name="names">The fixtures' names; a patch given again, by another state of the layout, hides them once.</param>
    internal void HideFixturesUnder(RoomDefinition room, RoomStateSettings state, string patch, IReadOnlyCollection<string> names)
    {
        string path = PathOf(room, state);
        if (!_hiding.TryGetValue(path, out List<(string Patch, IReadOnlyCollection<string> Names)>? hiding))
            _hiding[path] = hiding = [];
        if (!hiding.Any(other => other.Patch == patch))
            hiding.Add((patch, names));
    }

    /// <summary>The cells each patch of a layout changes, by the patch's name, each by its column and row.</summary>
    private sealed partial class Layout
    {
        internal Dictionary<string, HashSet<(int Column, int Row)>> Patched { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>
    /// Keeps where each fixture of every layout stands (<see cref="FixturePlaces"/>): by the room's and the layout's names, each
    /// thing drawn with the level's blocks that is drawn in it, by its name, its first cell, its size in cells, how its picture is
    /// turned from the one it shows and which that is, and what lies behind it or hides part of it; then its doorways and its plants.
    /// </summary>
    private void KeepFixturePlaces()
    {
        var rooms = new SortedDictionary<string, SortedDictionary<string, List<FixturePlaceData>>>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state) in States())
        {
            string path = PathOf(room, state);
            if (!rooms.TryGetValue(room.Name, out SortedDictionary<string, List<FixturePlaceData>>? layouts))
                rooms[room.Name] = layouts = new SortedDictionary<string, List<FixturePlaceData>>(StringComparer.Ordinal);
            if (layouts.ContainsKey(path))
                continue;
            var places = new List<FixturePlaceData>();
            foreach (ThingInBlocks thing in ThingsInBlocks.Where(thing => thing.IsDrawnIn(room, state)))
            {
                places.Add(new FixturePlaceData
                {
                    Kind = "thing", Name = thing.Name, Column = thing.Column, Row = thing.Row, Columns = thing.Cells.Max(row => row.Length), Rows = thing.Cells.Count,
                    Turn = thing.MirrorOf is null ? 0 : (int)thing.Turn, Pictured = thing.Pictured, Walled = thing.Wall is not null, PartlyHidden = thing.PartlyHidden,
                    Links = thing.Links, Moves = thing.Moves,
                });
            }

            foreach ((string name, int column, int row) in _doorwaysAt.GetValueOrDefault(path) ?? [])
            {
                DoorwayInBlocks doorway = Doorways.Single(doorway => doorway.Name == name);
                places.Add(new FixturePlaceData
                {
                    Kind = "doorway", Name = name, Column = column, Row = row, Columns = doorway.Rows.Max(cells => cells.Count), Rows = doorway.Rows.Count,
                    Turn = (int)doorway.Turn, Pictured = doorway.Pictured, Links = 1,
                });
            }
            foreach ((string kind, int column, int row) in _plantsAt.GetValueOrDefault(path) ?? [])
                places.Add(new FixturePlaceData { Kind = "plant", Name = kind, Column = column, Row = row });
            places.AddRange(_ofChanges.GetValueOrDefault(path) ?? []);
            foreach ((string patch, IReadOnlyCollection<string> names) in _hiding.GetValueOrDefault(path) ?? [])
            {
                HashSet<(int Column, int Row)> changed = _layouts[path].Patched[patch];
                foreach (FixturePlaceData place in places.Where(place => names.Contains(place.Name) && place.ShownWhileChanged != patch))
                {
                    if (Enumerable.Range(place.Column, place.Columns).Any(column => Enumerable.Range(place.Row, place.Rows).Any(row => changed.Contains((column, row)))))
                        place.HiddenWhileChanged.Add(patch);
                }
            }
            layouts[path] = places;
        }

        var written = new FixturePlacesData();
        foreach ((string room, SortedDictionary<string, List<FixturePlaceData>> layouts) in rooms)
            written.Rooms[room] = new Dictionary<string, List<FixturePlaceData>>(layouts, StringComparer.Ordinal);
        FixturePlaces = written;
    }
}
