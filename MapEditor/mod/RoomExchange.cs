using Engine.Json;

namespace MapEditor;

/// <summary>
/// Rooms taken from one mod to another, for people who make one together: those chosen are saved as a zip that is a mod by itself, with the
/// tiles, items and enemies they show and the areas they lie in, and another's zip is taken into the mod open. A door that leads to one of
/// the mod's rooms that is not among them leads nowhere in the zip, and where it led is kept beside it: the door leads there again in a mod
/// that has the room, or once it has.
/// </summary>
internal static class RoomExchange
{
    /// <summary>The file in a mod of where the doors led that lead nowhere for want of the room.</summary>
    private const string Ways = "map_editor/ways.json";

    /// <summary>Puts some of a mod's rooms in a mod of their own.</summary>
    /// <param name="from">The mod.</param>
    /// <param name="to">The mod they are put in, which is begun anew.</param>
    /// <param name="rooms">The rooms, each one the mod makes or changes.</param>
    public static void Export(ModProject from, ModProject to, IReadOnlyCollection<string> rooms)
    {
        to.Begin(null);
        to.Describe(said => (said.Name, said.Id, said.Author) = (from.Manifest.Name, from.Manifest.Id, from.Manifest.Author));
        to.Edit(state => Taken(to, state, from, rooms, [.. TilesOf(from, rooms)], [.. ThingsOf(from, rooms)]));
        List<JsonObject> ways = [.. WaysIn(from).Where(way => rooms.Contains(way.Text("room")))];
        to.Edit(state =>
        {
            foreach (Door door in rooms.SelectMany(room => Doors.In(to, room)).Where(door => door.Leads && !to.Rooms.Contains(door.ToRoom)))
            {
                ways.Add(new JsonObject().Add("room", new JsonText(door.Room)).Add("door", new JsonText(door.Name)).Add("to_room", new JsonText(door.ToRoom)).Add("to_exit", new JsonText(door.ToExit)));
                state = Doors.Lead(to, state, door, "", "");
            }

            return WithWays(state, ways);
        });
    }

    /// <summary>Where the doors of a mod led that lead nowhere for want of the room.</summary>
    private static IEnumerable<JsonObject> WaysIn(ModProject project) => (project.State.Own(project, Ways)["ways"] as JsonArray)?.Items.Cast<JsonObject>() ?? [];

    /// <summary>The state with those kept.</summary>
    private static ModState WithWays(ModState state, IReadOnlyList<JsonObject> ways) => state.WithText(Ways, ways.Count == 0 ? null : new JsonObject().Add("ways", new JsonArray(ways)) + "\n");

    /// <summary>The rooms a mod makes or changes.</summary>
    public static IReadOnlyList<string> RoomsOf(ModProject project) => [.. project.Rooms.Where(room => project.IsNew(room) || project.IsChanged(room))];

    /// <summary>What of another mod's the mod open has already, otherwise: its rooms, tiles, items and enemies, by their files.</summary>
    public static IReadOnlyList<string> Clashes(ModProject project, ModProject other)
    {
        IReadOnlyList<string> rooms = RoomsOf(other);
        HashSet<string> ours = [.. RoomsOf(project)];
        return
        [
            .. rooms.Where(room => ours.Contains(room) && !(project.Room(room).Same(other.Room(room)) && ModProject.LayoutsOf(other.Room(room)).All(layout => project.Layout(layout).Write() == other.Layout(layout).Write()))),
            .. TilesOf(other, rooms).Where(tile => project.State.Tiles.TryGetValue(tile, out CustomTile? own) && !own.LooksAs(other.State.Tiles[tile])),
            .. ThingsOf(other, rooms).Where(thing => project.State.TextOf(project, thing) is not null && !MadeThings.AreSame(project, other, thing)),
        ];
    }

    /// <summary>Takes another mod's rooms into the mod open, as one change.</summary>
    /// <param name="project">The mod open.</param>
    /// <param name="other">The other.</param>
    /// <param name="kept">What of the mod's own is left as it is, by its file, though the other has it too.</param>
    /// <returns>The rooms taken.</returns>
    public static IReadOnlyList<string> Import(ModProject project, ModProject other, IReadOnlySet<string> kept)
    {
        string[] rooms = [.. RoomsOf(other).Where(room => !kept.Contains(room))];
        project.Edit(state =>
        {
            state = Taken(project, state, other, rooms, [.. TilesOf(other, rooms).Where(tile => !kept.Contains(tile))], [.. ThingsOf(other, rooms).Where(thing => !kept.Contains(thing))]);
            HashSet<string> all = [.. project.Rooms, .. rooms];
            var left = new List<JsonObject>();
            foreach (JsonObject way in WaysIn(project).Where(way => !rooms.Contains(way.Text("room"))).Concat(WaysIn(other).Where(way => rooms.Contains(way.Text("room")))))
            {
                // A door that was since led elsewhere, or deleted, is left as it is.
                JsonObject? door = (state.Rooms.GetValueOrDefault(way.Text("room")) ?? project.Room(way.Text("room"))).ThingOf(way.Text("door"));
                if (door is null || door.Text("leads_to_room").Length > 0)
                    continue;
                if (all.Contains(way.Text("to_room")))
                    state = state.EditRoom(project, way.Text("room"), room => room.EditThing(way.Text("door"), each => each.With("leads_to_room", way["to_room"]!).With("leads_to_exit", way["to_exit"]!)));
                else
                    left.Add(way);
            }

            return WithWays(state, left);
        });
        return rooms;
    }

    /// <summary>The state with another mod's rooms, tiles, items and enemies, and the areas of its rooms that it has not.</summary>
    private static ModState Taken(ModProject project, ModState state, ModProject from, IReadOnlyCollection<string> rooms, string[] tiles, string[] things)
    {
        foreach (string area in rooms.Select(room => from.Room(room).Text("area")).Distinct().Where(area => !project.Areas.Contains(area)))
            state = NewArea.Copied(project, state, from, area);
        foreach (string tile in tiles)
            state = state with { Tiles = state.Tiles.SetItem(tile, from.State.Tiles[tile]) };
        foreach (string thing in things)
            state = MadeThings.Copied(project, state, from, thing);
        foreach (string room in rooms)
        {
            // A room that lay elsewhere on the map is taken off it first.
            if (project.Rooms.Contains(room) && project.IsNew(room))
                state = AreaMap.Lift(project, state, room);
            IReadOnlyList<string> layouts = ModProject.LayoutsOf(from.Room(room));
            state = state with
            {
                Rooms = state.Rooms.SetItem(room, from.Room(room)), Layouts = state.Layouts.SetItems(layouts.Select(layout => KeyValuePair.Create(layout, from.Layout(layout)))),
                Gone = state.Gone.Except(layouts.Append(room)),
            };
            state = AreaMap.Copied(project, state, from, room);
        }

        return state;
    }

    /// <summary>The tiles of the mod's own that rooms are painted with, and those its items in them are seen by.</summary>
    private static IEnumerable<string> TilesOf(ModProject project, IEnumerable<string> rooms)
    {
        HashSet<string> shown = [.. rooms.SelectMany(room => ModProject.LayoutsOf(project.Room(room))).Distinct().SelectMany(path => project.Layout(path).Pictures),
            .. ThingsOf(project, rooms).Where(thing => thing.StartsWith(MadeThings.Items, StringComparison.Ordinal)).Select(item => MadeThings.PictureOf(project, project.State, item))];
        return project.State.Tiles.Values.Where(tile => tile.Pictures.Any(shown.Contains)).Select(tile => tile.Path);
    }

    /// <summary>The items and enemies of the mod's own that rooms have in them.</summary>
    private static IEnumerable<string> ThingsOf(ModProject project, IEnumerable<string> rooms)
    {
        HashSet<string> made = [.. MadeThings.In(project, project.State, MadeThings.Items), .. MadeThings.In(project, project.State, MadeThings.Enemies)];
        return rooms.SelectMany(room => MadeThings.UsedIn(project.Room(room).ThingsOf())).Distinct().Where(made.Contains);
    }
}
