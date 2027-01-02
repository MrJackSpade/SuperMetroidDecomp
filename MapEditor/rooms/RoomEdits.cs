using Engine.Json;
using Engine.World;
using Godot;

namespace MapEditor;

/// <summary>
/// Changes to a room's file, as each thing the editor does to a room makes them. A setting the game's own file gives is never left out by
/// a mod but given as what it would be without: a file laid over another cannot say that a setting is not there.
/// </summary>
internal static class RoomEdits
{
    /// <summary>The width and height of a room's screen, in pixels and in tiles.</summary>
    public const int Screen = 256, ScreenTiles = Screen / Tile.Size;

    /// <summary>The state with a room's file made what <paramref name="change"/> makes of it.</summary>
    public static ModState EditRoom(this ModState state, ModProject project, string room, Func<JsonObject, JsonObject> change) =>
        state with { Rooms = state.Rooms.SetItem(room, change(state.Rooms.GetValueOrDefault(room) ?? project.Room(room))) };

    /// <summary>The state with a layout made what <paramref name="change"/> makes of it.</summary>
    public static ModState EditLayout(this ModState state, ModProject project, string layout, Func<RoomLayout, RoomLayout> change) =>
        state with { Layouts = state.Layouts.SetItem(layout, change(state.Layouts.GetValueOrDefault(layout) ?? project.Layout(layout))) };

    /// <summary>The things of a room, by their names, in order.</summary>
    public static JsonObject ThingsOf(this JsonObject room) => room["things"] as JsonObject ?? new JsonObject();

    /// <summary>A thing of a room; null where it has none of the name.</summary>
    public static JsonObject? ThingOf(this JsonObject room, string thing) => room.ThingsOf()[thing] as JsonObject;

    /// <summary>A room with one of its things changed.</summary>
    public static JsonObject EditThing(this JsonObject room, string thing, Func<JsonObject, JsonObject> change) =>
        room.Within("things", things => things.Within(thing, change));

    /// <summary>A name for a new thing of a room that nothing in it has, nor any part of a thing, nor any way out.</summary>
    public static string FreeName(this JsonObject room, string wanted)
    {
        var taken = new HashSet<string>(StringComparer.Ordinal);
        foreach ((string name, JsonValue thing) in room.ThingsOf().Members)
        {
            taken.Add(name);
            taken.Add(((JsonObject)thing).Text("way_out"));
            taken.UnionWith(((thing as JsonObject)?["parts"] as JsonObject)?.Members.Select(part => part.Key) ?? []);
        }

        return JsonEdit.Free(wanted, taken.Contains);
    }

    /// <summary>
    /// Where a thing stands, in pixels from the room's top left, which is where one that does not say stands; null for one that has no place,
    /// as a room's heat.
    /// </summary>
    public static Vector2I? PlaceOf(JsonObject thing) => thing.Numbers("at") is { Length: 2 } at ? new Vector2I(at[0], at[1])
        : thing.Text("definition").Length > 0 || thing.Text("kind") is "camera_zone" or "trigger" or "standard_door" or "entry_point" || thing.Text("kind").StartsWith("screen_", StringComparison.Ordinal) ? Vector2I.Zero : null;

    /// <summary>The kinds of thing that are the room's third layer: the effects laid over it, its liquid, heat, colours, fog, rain and the like.</summary>
    public static readonly IReadOnlySet<string> EffectKinds = new HashSet<string>(StringComparer.Ordinal)
    {
        "room_liquid", "liquid", "room_heat", "colour_effect", "real_fog", "particle_rain", "falling_spores", "heat_shimmer", "overlay_effect",
    };

    /// <summary>Whether a thing of a room is one of the effects laid over it (<see cref="EffectKinds"/>).</summary>
    public static bool IsEffect(JsonObject thing) => EffectKinds.Contains(thing.Text("kind"));

    /// <summary>What the thing is: the file that defines it, or else its kind.</summary>
    public static string WhatIs(JsonObject thing) => thing.Text("definition") is { Length: > 0 } definition ? definition : thing.Text("kind");

    /// <summary>What a thing is called in the editor: what it is, in words.</summary>
    public static string CalledFor(JsonObject thing) => Words.Named(WhatIs(thing));

    /// <summary>
    /// A thing without a setting: as its class has it, which is what <paramref name="without"/> says, where the game's own file gives it another.
    /// </summary>
    public static JsonObject Unset(ModProject project, string room, string thing, JsonObject of, string setting, JsonValue without) =>
        project.Beneath(room)?.ThingOf(thing)?[setting] is not null ? of.With(setting, without) : of.Without(setting);

    /// <summary>The name a new item or door of a room is remembered by, which none of the world is.</summary>
    public static string FreeMemory(ModProject project, string room, string what)
    {
        HashSet<string> taken = [.. project.Rooms.SelectMany(each => Memories(project.Room(each).ThingsOf()))];
        return JsonEdit.Free($"{Words.FileNameOf(Path.GetFileNameWithoutExtension(room))}_{what}", taken.Contains);

        static IEnumerable<string> Memories(JsonObject things)
        {
            foreach (JsonObject thing in things.Members.Select(each => each.Value).OfType<JsonObject>())
            {
                foreach (string name in new[] { "remembered_as", "resumes_at" })
                {
                    if (thing.Text(name) is { Length: > 0 } known)
                        yield return known;
                }

                foreach (string within in thing["parts"] is JsonObject parts ? Memories(parts) : [])
                    yield return within;
            }
        }
    }

    /// <summary>The cells of its map a room takes, from its first.</summary>
    public static IReadOnlyList<Vector2I> CellsOf(JsonObject room) =>
        [.. (room["map_cells"] as JsonArray)?.Items.OfType<JsonArray>().Select(cell => new Vector2I((int)((JsonNumber)cell.Items[0]).Value, (int)((JsonNumber)cell.Items[1]).Value)) ?? []];

    /// <summary>The cell of its map a room's top left is.</summary>
    public static Vector2I CellOf(JsonObject room) => room.Numbers("map_cell") is { Length: 2 } at ? new Vector2I(at[0], at[1]) : Vector2I.Zero;

    /// <summary>A room at another size in screens: its layouts, the cells it takes, and how each of its screens lets the view in.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="screens">How many screens it is to be across and down.</param>
    public static ModState Resized(ModProject project, ModState state, string room, Vector2I screens)
    {
        JsonObject file = project.Room(room);
        RoomLayout first = project.Layout(ModProject.LayoutsOf(file)[0]);
        var before = new Vector2I(first.Columns, first.Rows) / ScreenTiles;
        foreach (string layout in ModProject.LayoutsOf(file))
            state = state.EditLayout(project, layout, tiles => tiles.Resized(screens.X * ScreenTiles, screens.Y * ScreenTiles));
        state = AreaMap.Lift(project, state, room);
        state = state.EditRoom(project, room, json =>
        {
            Vector2I[] cells = [.. CellsOf(json).Where(cell => cell.X < screens.X && cell.Y < screens.Y)
                .Union(Stamp.Places(new Rect2I(Vector2I.Zero, screens)).Where(cell => cell.X >= before.X || cell.Y >= before.Y))];
            json = json.With("map_cells", new JsonArray([.. cells.Select(cell => JsonEdit.List(cell.X, cell.Y))]));
            return json["versions"] is not JsonObject versions ? json : json.With("versions", versions.Members.Aggregate(versions, (all, state) =>
                state.Value is JsonObject said && said.Numbers("screens") is { Length: > 0 } scrolls ? all.With(state.Key, said.With("screens", Scrolls(scrolls))) : all));
        });
        return AreaMap.Place(project, state, room);

        // A screen there was before lets the view in as it did; a new one lets it in whole.
        JsonArray Scrolls(int[] scrolls) => JsonEdit.List([.. Stamp.Places(new Rect2I(Vector2I.Zero, screens))
            .Select(at => at.X < before.X && at.Y < before.Y ? scrolls[at.Y * before.X + at.X] : (int)ScreenScroll.Open)]);
    }

    /// <summary>The state without one of the mod's own rooms: its file, its layouts, its place on the map, and every door that led to it.</summary>
    public static ModState Deleted(ModProject project, ModState state, string room)
    {
        IReadOnlyList<string> layouts = ModProject.LayoutsOf(project.Room(room));
        foreach (Door door in Doors.In(project, room))
            state = Doors.LetGoOf(project, state, door);
        state = AreaMap.Lift(project, state, room);
        return state with { Rooms = state.Rooms.Remove(room), Layouts = state.Layouts.RemoveRange(layouts), Gone = state.Gone.Add(room).Union(layouts) };
    }
}
