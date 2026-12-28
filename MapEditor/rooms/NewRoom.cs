using Engine.Json;
using Engine.Shared;
using Godot;

namespace MapEditor;

/// <summary>What a new room begins as.</summary>
internal enum RoomStart
{
    /// <summary>Open space with a wall about it, two tiles thick.</summary>
    Walled,

    /// <summary>Open space.</summary>
    Empty,

    /// <summary>All another room has but its doors and what is remembered of it.</summary>
    Copy,
}

/// <summary>Making a room the game has not.</summary>
internal static class NewRoom
{
    /// <summary>The state with a room made, on its area's map where there is space for it.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="name">What it is called, from which its files are named.</param>
    /// <param name="area">The area it is of.</param>
    /// <param name="graphics">The set of graphics it is drawn with.</param>
    /// <param name="screens">How many screens it is across and down.</param>
    /// <param name="start">What it begins as.</param>
    /// <param name="copied">The room it is a copy of; empty for none.</param>
    /// <param name="room">The room's file.</param>
    /// <exception cref="InvalidDataException">Its name has no letter or figure, or is another room's.</exception>
    public static ModState Make(ModProject project, ModState state, string name, string area, string graphics, Vector2I screens, RoomStart start, string copied, out string room)
    {
        string file = Words.FileNameOf(name);
        if (file.Length == 0)
            throw new InvalidDataException(Words.Of("room_needs_name"));
        room = $"rooms/{area}/{file}.room";
        if (project.Rooms.Contains(room))
            throw new InvalidDataException(Words.Of("room_exists", Words.Named(room)));
        string layout = $"rooms/{area}/{file}_in_{graphics}.json";
        RoomLayout tiles;
        JsonObject made;
        if (start == RoomStart.Copy)
        {
            JsonObject from = project.Room(copied);
            tiles = project.Layout(ModProject.LayoutsOf(from)[0]).DrawnWith(graphics);
            screens = new Vector2I(tiles.Columns, tiles.Rows) / RoomEdits.ScreenTiles;
            made = CopyOf(project, from, layout, room);
        }
        else
        {
            tiles = RoomLayout.Open(screens.X * RoomEdits.ScreenTiles, screens.Y * RoomEdits.ScreenTiles, graphics);
            if (start == RoomStart.Walled)
            {
                Tile wall = TileSets.Of(project).WallOf(graphics);
                tiles = tiles.With(Stamp.Places(new Rect2I(0, 0, tiles.Columns, tiles.Rows))
                    .Where(at => at.X < 2 || at.Y < 2 || at.X >= tiles.Columns - 2 || at.Y >= tiles.Rows - 2).Select(at => (at, wall)));
            }

            made = Plain(project, area, layout);
        }

        Vector2I[] cells = [.. RoomEdits.CellsOf(made) is { Count: > 0 } own ? own : Stamp.Places(new Rect2I(Vector2I.Zero, screens))];
        Vector2I at = FreeCell(project, area, cells);
        made = made.With("area", new JsonText(area)).With("map_cell", JsonEdit.List(at.X, at.Y))
            .With("map_cells", new JsonArray([.. cells.Select(cell => JsonEdit.List(cell.X, cell.Y))]));
        state = state with { Rooms = state.Rooms.SetItem(room, made), Layouts = state.Layouts.SetItem(layout, tiles), Gone = state.Gone.Except([room, layout]) };
        // The wall of a copy's doors is made up, as none of them is copied.
        if (start == RoomStart.Copy)
        {
            foreach (Door door in Doors.In(copied, project.Room(copied)))
                state = Doors.Walled(project, state, door.At with { Room = room });
        }

        return AreaMap.Place(project, state, room);
    }

    /// <summary>A room with nothing in it but its tiles, which plays what the most rooms of its area play.</summary>
    private static JsonObject Plain(ModProject project, string area, string layout)
    {
        string? music = project.Rooms.Where(room => project.Room(room).Text("area") == area)
            .SelectMany(room => (project.Room(room)["versions"] as JsonObject)?.Members.Select(version => ((JsonObject)version.Value).Text("music")) ?? [])
            .Where(name => name.Length > 0).GroupBy(name => name).OrderByDescending(each => each.Count()).FirstOrDefault()?.Key;
        JsonObject version = new JsonObject().Add("layout_file", new JsonText(layout)).Add("keeps_music", new JsonBoolean(true));
        if (music is not null)
            version = version.With("music", new JsonText(music));
        return new JsonObject().Add("area", new JsonText(area)).Add("map_cell", JsonEdit.List(0, 0)).Add("map_cells", new JsonArray([]))
            .Add("versions", new JsonObject().Add("otherwise", version))
            .Add("player_in_view", JsonEdit.List(96, 160)).Add("view_above_while_rising", new JsonNumber(160))
            .Add("things", new JsonObject().Add("Terrain", new JsonObject().Add("kind", new JsonText("terrain")).Add("layout_file", new JsonText(layout))));
    }

    /// <summary>
    /// A room with what another has: not its doors, which would lead where the other's do, nor its bosses' fights, which are remembered as
    /// one; what else is remembered is so by a name of its own.
    /// </summary>
    private static JsonObject CopyOf(ModProject project, JsonObject from, string layout, string room)
    {
        var used = new HashSet<string>(StringComparer.Ordinal);
        var things = new JsonObject();
        HashSet<string> ways = [.. Doors.In(room, from).Select(door => door.WayOut)];
        foreach ((string name, JsonValue value) in from.ThingsOf().Members)
        {
            var thing = (JsonObject)value;
            if (thing.Text("kind") is Doors.Kind or "door" or "ceres_door" or "boss_encounter" or "entry_point" || thing.Text("definition").StartsWith("bosses/", StringComparison.Ordinal)
                || ways.Contains(thing.Text("doorway_of")) || thing.Text("definition").StartsWith("objects/doorway_", StringComparison.Ordinal))
                continue;
            if (thing.Text("layout_file").Length > 0)
                thing = thing.With("layout_file", new JsonText(layout));
            if (thing.Text("remembered_as").Length > 0)
            {
                string memory = JsonEdit.Free(RoomEdits.FreeMemory(project, room, Words.FileNameOf(Words.Named(RoomEdits.WhatIs(thing)))), used.Contains);
                used.Add(memory);
                thing = thing.With("remembered_as", new JsonText(memory));
            }

            things.Add(name, thing);
        }

        JsonObject? last = (from["versions"] as JsonObject)?.Members.Select(version => version.Value).OfType<JsonObject>().LastOrDefault();
        return from.With("things", things).With("versions", new JsonObject().Add("otherwise",
            (last ?? new JsonObject()).Without("when").Without("patches").With("layout_file", new JsonText(layout))));
    }

    /// <summary>The first cell of an area's map, from the middle of its rooms outward, where cells fit with no other room under them.</summary>
    private static Vector2I FreeCell(ModProject project, string area, Vector2I[] cells)
    {
        HashSet<Vector2I> taken = [.. project.Rooms.Select(project.Room).Where(room => room.Text("area") == area).SelectMany(room => RoomEdits.CellsOf(room).Select(cell => RoomEdits.CellOf(room) + cell))];
        Vector2I middle = taken.Count == 0 ? new Vector2I(8, 8) : new Vector2I((int)taken.Average(cell => cell.X), (int)taken.Average(cell => cell.Y));
        return Stamp.Places(new Rect2I(1, 1, 60, 30)).OrderBy(at => (at - middle).LengthSquared()).First(at => cells.All(cell => !taken.Contains(at + cell)));
    }
}
