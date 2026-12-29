using Engine.Json;
using Engine.Shared;
using Engine.Values;
using Game.Rooms;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>A side of a room's screen, where a door may stand.</summary>
internal enum Side
{
    /// <summary>The wall at its left.</summary>
    Left,

    /// <summary>The wall at its right.</summary>
    Right,

    /// <summary>Its ceiling.</summary>
    Up,

    /// <summary>Its floor.</summary>
    Down,
}

/// <summary>A place a door may stand: the middle of one side of one of a room's screens, where every door of the game's stands.</summary>
/// <param name="Room">The room's file.</param>
/// <param name="Screen">Which of its screens, across and down.</param>
/// <param name="Side">Which side of that screen.</param>
internal readonly record struct DoorPlace(string Room, Vector2I Screen, Side Side);

/// <summary>A door of a room.</summary>
/// <param name="At">Where it stands.</param>
/// <param name="Name">What the room's file calls it.</param>
/// <param name="WayOut">What other doors lead to it by.</param>
/// <param name="ToRoom">The file of the room it leads to; empty for nowhere.</param>
/// <param name="ToExit">The way out of that room it leads to.</param>
/// <param name="Cap">The colour of its cap; null for a door with none.</param>
internal sealed record Door(DoorPlace At, string Name, string WayOut, string ToRoom, string ToExit, DoorCap.Colours? Cap)
{
    /// <summary>The file of the room it is in.</summary>
    public string Room => At.Room;

    /// <summary>Whether it leads somewhere.</summary>
    public bool Leads => ToRoom.Length > 0;
}

/// <summary>
/// The doors of rooms, and what is done to them. A door is made whole: the door itself with its cap, the doorway about it, and the gap in
/// the wall; and a link is made on both sides of it at once.
/// </summary>
internal static class Doors
{
    /// <summary>What a room's file calls the kind of a door the editor makes, moves and caps whole.</summary>
    public const string Kind = "standard_door";

    /// <summary>
    /// The kinds of every door in a wall the game has, the standard door's among them, as Ceres's: each kind whose class is a door
    /// of a room's (<see cref="RoomDoor"/>). Each is shown and linked as a door; only the standard door is made, moved and capped.
    /// </summary>
    private static readonly Lazy<HashSet<string>> InWalls = new(() =>
    {
        var kinds = new HashSet<string>(StringComparer.Ordinal);
        foreach (Engine.World.PlacedKind kind in Engine.Core.GameDefinition.OfProject().AllPlacedKinds)
        {
            Node made = kind.Make();
            if (made is RoomDoor)
                kinds.Add(kind.Name);
            made.Free();
        }

        return kinds;
    });

    /// <summary>Whether a thing of a room is a door in a wall, of any kind (<see cref="InWalls"/>).</summary>
    public static bool IsDoor(JsonObject thing) => InWalls.Value.Contains(thing.Text("kind"));

    /// <summary>How far down, or across, a screen the middle of its side is where a door's doorway begins, in pixels.</summary>
    private const int Middle = 96;

    /// <summary>A tile of a gap in a wall: open, and shown clear.</summary>
    private static readonly Tile Gap = Tile.Of(new TileData { Kind = TileKind.Empty, Picture = "tiles/clear.png" });

    /// <summary>The doors of a room, in the order of its file.</summary>
    public static IReadOnlyList<Door> In(ModProject project, string room) => In(room, project.Room(room));

    /// <summary>The doors a room's file gives.</summary>
    public static IReadOnlyList<Door> In(string room, JsonObject file) =>
        [.. file.ThingsOf().Members.Where(each => each.Value is JsonObject thing && IsDoor(thing)).Select(each => Of(room, each.Key, (JsonObject)each.Value))];

    /// <summary>A door as a room's file says it.</summary>
    public static Door Of(string room, string name, JsonObject thing)
    {
        Vector2I at = RoomEdits.PlaceOf(thing) ?? Vector2I.Zero;
        Side side = thing.Text("facing") switch { "left" => Side.Right, "up" => Side.Down, "down" => Side.Up, _ => Side.Left };
        DoorCap.Colours? cap = (thing["parts"] as JsonObject)?.Members.Select(part => part.Value).OfType<JsonObject>().FirstOrDefault() is { } first
            ? first.Text("colour") is { Length: > 0 } colour ? Enum.Parse<DoorCap.Colours>(colour, ignoreCase: true) : DoorCap.Colours.Blue
            : null;
        return new Door(new DoorPlace(room, at / RoomEdits.Screen, side), name, thing.Text("way_out"), thing.Text("leads_to_room"), thing.Text("leads_to_exit"), cap);
    }

    /// <summary>Every place of a room a door may stand: each side of a screen of it with no other of its screens beyond.</summary>
    public static IEnumerable<DoorPlace> PlacesIn(string room, JsonObject file)
    {
        HashSet<Vector2I> cells = [.. RoomEdits.CellsOf(file)];
        foreach (Vector2I cell in cells)
        {
            foreach (Side side in Enum.GetValues<Side>())
            {
                if (!cells.Contains(cell + Beyond(side)))
                    yield return new DoorPlace(room, cell, side);
            }
        }
    }

    /// <summary>The place a door goes to for a point in a room: the nearest there is.</summary>
    public static DoorPlace? Nearest(string room, JsonObject file, Vector2 at) =>
        PlacesIn(room, file).Cast<DoorPlace?>().MinBy(place => ((Vector2)AreaOf(place!.Value).GetCenter()).DistanceSquaredTo(at));

    /// <summary>One screen the way of a side.</summary>
    public static Vector2I Beyond(Side side) => side switch { Side.Left => Vector2I.Left, Side.Right => Vector2I.Right, Side.Up => Vector2I.Up, _ => Vector2I.Down };

    /// <summary>The side across from one.</summary>
    public static Side Across(Side side) => side switch { Side.Left => Side.Right, Side.Right => Side.Left, Side.Up => Side.Down, _ => Side.Up };

    /// <summary>Whether a side is a wall, and not a floor or a ceiling.</summary>
    public static bool IsWall(Side side) => side is Side.Left or Side.Right;

    /// <summary>The way a door in a side faces, as its room's file says it.</summary>
    private static string Facing(Side side) => side switch { Side.Left => "right", Side.Right => "left", Side.Up => "down", _ => "up" };

    /// <summary>Where a door's own doorway lies, in pixels from the room's top left: what the room's file gives as its place.</summary>
    public static Rect2I AreaOf(DoorPlace place)
    {
        Vector2I corner = place.Screen * RoomEdits.Screen;
        const int last = RoomEdits.Screen - Tile.Size;
        return place.Side switch
        {
            Side.Left => new(corner + new Vector2I(0, Middle), 16, 64),
            Side.Right => new(corner + new Vector2I(last, Middle), 16, 64),
            Side.Up => new(corner + new Vector2I(Middle, 0), 64, 16),
            _ => new(corner + new Vector2I(Middle, last), 64, 16),
        };
    }

    /// <summary>The tiles of the gap a door has in its wall: two deep in a side wall, and three in a floor or a ceiling.</summary>
    public static Rect2I GapOf(DoorPlace place)
    {
        Vector2I corner = place.Screen * RoomEdits.ScreenTiles;
        return place.Side switch
        {
            Side.Left => new(corner + new Vector2I(0, 6), 2, 4),
            Side.Right => new(corner + new Vector2I(14, 6), 2, 4),
            Side.Up => new(corner + new Vector2I(6, 0), 4, 3),
            _ => new(corner + new Vector2I(6, 13), 4, 3),
        };
    }

    /// <summary>The frame of a door: what defines it, and where it stands.</summary>
    private static (string Definition, Vector2I At) FrameOf(DoorPlace place)
    {
        Vector2I at = AreaOf(place).Position;
        return ($"objects/doorway_{Facing(place.Side)}.json", place.Side switch
        {
            Side.Left => at + new Vector2I(32, 0),
            Side.Right => at + new Vector2I(-16, 0),
            Side.Up => at + new Vector2I(0, 48),
            _ => at + new Vector2I(0, -32),
        });
    }

    /// <summary>The state with a door made, leading nowhere yet.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="place">Where it is to stand, where no door does.</param>
    /// <param name="cap">Its cap's colour; null for none.</param>
    /// <param name="made">The door made.</param>
    public static ModState Make(ModProject project, ModState state, DoorPlace place, DoorCap.Colours? cap, out Door made)
    {
        JsonObject room = state.Rooms.GetValueOrDefault(place.Room) ?? project.Room(place.Room);
        string wayOut = room.FreeName("WayOut"), name = room.FreeName("Door");
        JsonObject thing = new JsonObject().Add("kind", new JsonText(Kind)).Add("at", ListOf(AreaOf(place).Position)).Add("facing", new JsonText(Facing(place.Side)))
            .Add("way_out", new JsonText(wayOut));
        (string definition, Vector2I at) = FrameOf(place);
        JsonObject frame = new JsonObject().Add("definition", new JsonText(definition)).Add("at", ListOf(at)).Add("doorway_of", new JsonText(wayOut));
        room = room.Within("things", things => things.With(room.FreeName("Doorway"), frame).With(name, thing));
        room = Capped(project, room, place.Room, name, cap);
        state = Cut(project, state with { Rooms = state.Rooms.SetItem(place.Room, room) }, place);
        made = Of(place.Room, name, room.ThingOf(name)!);
        return AreaMap.Redrawn(project, state, place.Room);
    }

    /// <summary>The state with a door's cap changed; null for no cap.</summary>
    public static ModState WithCap(ModProject project, ModState state, Door door, DoorCap.Colours? cap) =>
        state.EditRoom(project, door.Room, room => Capped(project, room, door.Room, door.Name, cap));

    /// <summary>A room with the caps of one of its doors put away for one of the colour given.</summary>
    private static JsonObject Capped(ModProject project, JsonObject room, string path, string door, DoorCap.Colours? cap)
    {
        room = room.EditThing(door, thing => RoomEdits.Unset(project, path, door, thing.Without("parts"), "no_cap", new JsonBoolean(false)));
        if (cap is not { } colour)
            return room.EditThing(door, thing => thing.With("no_cap", new JsonBoolean(true)));
        JsonObject part = new JsonObject().Add("kind", new JsonText("door_cap"));
        if (colour != DoorCap.Colours.Blue)
            part = part.Add("colour", new JsonText(colour.ToString().ToLowerInvariant()));
        // A grey cap is held shut by something, which is every enemy of the room until another is chosen.
        if (colour is DoorCap.Colours.Grey)
            part = part.Add("held_shut_by", new JsonObject().Add("room_has_no_enemies", new JsonBoolean(true)));
        if (colour is not DoorCap.Colours.Blue)
            part = part.Add("remembered_as", new JsonText(RoomEdits.FreeMemory(project, path, $"{colour.ToString().ToLowerInvariant()}_door")));
        string called = room.FreeName($"{colour}Cap");
        return room.EditThing(door, thing => thing.With("parts", new JsonObject().Add(called, part)));
    }

    /// <summary>The state with a door moved to another place of its room, the gap it leaves walled up.</summary>
    public static ModState Move(ModProject project, ModState state, Door door, DoorPlace to)
    {
        if (door.At == to)
            return state;
        state = Walled(project, state, door.At);
        state = state.EditRoom(project, door.Room, room =>
        {
            room = room.EditThing(door.Name, thing => thing.With("at", ListOf(AreaOf(to).Position)).With("facing", new JsonText(Facing(to.Side))));
            (string definition, Vector2I at) = FrameOf(to);
            foreach (string frame in FramesOf(room, door))
                room = room.EditThing(frame, thing => thing.With("definition", new JsonText(definition)).With("at", ListOf(at)));
            return room;
        });
        return AreaMap.Redrawn(project, Cut(project, state, to), door.Room);
    }

    /// <summary>The state without a door: its frame gone with it, its gap walled up, and every door that led to it leading nowhere.</summary>
    public static ModState Remove(ModProject project, ModState state, Door door)
    {
        state = LetGoOf(project, state, door);
        state = state.EditRoom(project, door.Room, room =>
        {
            string[] frames = [.. FramesOf(room, door)];
            return room.Within("things", things => frames.Append(door.Name).Aggregate(things, static (all, gone) => all.Without(gone)));
        });
        return AreaMap.Redrawn(project, Walled(project, state, door.At), door.Room);
    }

    /// <summary>The state with every door that leads to one leading nowhere.</summary>
    public static ModState LetGoOf(ModProject project, ModState state, Door door)
    {
        foreach (Door other in To(project, door))
            state = Lead(project, state, other, "", "");
        return state;
    }

    /// <summary>The doors of the world that lead to one.</summary>
    public static IEnumerable<Door> To(ModProject project, Door door) =>
        project.Rooms.SelectMany(room => In(project, room)).Where(other => other.ToRoom == door.Room && other.ToExit == door.WayOut);

    /// <summary>The door one leads to; null for one that leads nowhere, or to a way out that is no door of this kind.</summary>
    public static Door? From(ModProject project, Door door) =>
        door.Leads && project.Rooms.Contains(door.ToRoom) ? In(project, door.ToRoom).FirstOrDefault(other => other.WayOut == door.ToExit) : null;

    /// <summary>The state with a door leading to another; and where <paramref name="bothWays"/>, that one leading back.</summary>
    public static ModState Link(ModProject project, ModState state, Door from, Door to, bool bothWays)
    {
        state = Lead(project, state, from, to.Room, to.WayOut);
        return bothWays ? Lead(project, state, to, from.Room, from.WayOut) : state;
    }

    /// <summary>The state with a door leading to a way out of a room; empty for nowhere.</summary>
    public static ModState Lead(ModProject project, ModState state, Door door, string room, string exit) =>
        state.EditRoom(project, door.Room, file => file.EditThing(door.Name, thing => thing.With("leads_to_room", new JsonText(room)).With("leads_to_exit", new JsonText(exit))));

    /// <summary>The names of the frames about a door: what says it is its doorway, and where none does, what stands where its frame would.</summary>
    private static IEnumerable<string> FramesOf(JsonObject room, Door door)
    {
        (string definition, Vector2I at) = FrameOf(door.At);
        return [.. room.ThingsOf().Members.Where(each => each.Value is JsonObject thing
            && (thing.Text("doorway_of") == door.WayOut || (thing.Text("doorway_of").Length == 0 && thing.Text("definition") == definition && RoomEdits.PlaceOf(thing) == at))).Select(each => each.Key)];
    }

    /// <summary>The state with a door's gap cut in every layout of its room.</summary>
    private static ModState Cut(ModProject project, ModState state, DoorPlace place) =>
        EachLayout(project, state, place.Room, layout => layout.With(Stamp.Places(GapOf(place)).Select(at => (at, Gap))));

    /// <summary>The state with the gap a door had walled up: each of its tiles as the nearest beside the gap along the wall is.</summary>
    public static ModState Walled(ModProject project, ModState state, DoorPlace place) => EachLayout(project, state, place.Room, layout =>
    {
        Rect2I gap = GapOf(place);
        return layout.With(Stamp.Places(gap).Select(at =>
        {
            Vector2I beside = IsWall(place.Side) ? new(at.X, gap.Position.Y - 1) : new(gap.Position.X - 1, at.Y);
            Tile wall = layout[beside.X, beside.Y];
            return (at, wall.IsSolid && wall.Part is null ? wall : CustomTile.Solid);
        }));
    });

    /// <summary>The state with every layout a room is drawn with changed alike.</summary>
    private static ModState EachLayout(ModProject project, ModState state, string room, Func<RoomLayout, RoomLayout> change)
    {
        foreach (string layout in ModProject.LayoutsOf(state.Rooms.GetValueOrDefault(room) ?? project.Room(room)))
            state = state.EditLayout(project, layout, change);
        return state;
    }

    /// <summary>A place as a room's file writes it.</summary>
    private static JsonArray ListOf(Vector2I at) => JsonEdit.List(at.X, at.Y);
}
