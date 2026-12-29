using System.Text.Json;

namespace MapMaker;

/// <summary>What of a room's file a way out of the room is written by.</summary>
internal enum WrittenAs
{
    /// <summary>A way out alone, of the kind "door".</summary>
    WayOut,

    /// <summary>A door, which lays its way out: a "standard_door" or a "ceres_door".</summary>
    Door,

    /// <summary>An elevator, which lays the door of its shaft.</summary>
    Elevator,
}

/// <summary>A door of a room, as its room's file writes it: where it is, how large, where it leads and the way it is passed.</summary>
internal sealed class Exit
{
    /// <summary>The ways a door is passed, in the order of their numbers.</summary>
    private static readonly string[] Ways = ["right", "left", "down", "up"];

    /// <summary>
    /// Reads a door, or the door of an elevator's shaft, which the elevator lays and its room's file does not place: across the
    /// shaft's end its way, as the game's elevator has it (Elevator.Lays). What the file leaves out of a way out alone is one 16
    /// pixels by 64 at the room's corner, passed to the right; and of a door, one that faces right, its doorway as large as every
    /// one that faces its way, and Samus moved as through every one (RoomDoor.Lays).
    /// </summary>
    /// <param name="id">Its number among every exit of the world.</param>
    /// <param name="room">Its room's file, by its path in the world.</param>
    /// <param name="name">What it is called in its room.</param>
    /// <param name="given">What the file gives of it, or of the door or the elevator that lays it.</param>
    /// <param name="writtenAs">Which of these that is.</param>
    /// <exception cref="InvalidDataException">The way it is passed is none of the four.</exception>
    public Exit(int id, string room, string name, JsonElement given, WrittenAs writtenAs)
    {
        Id = id;
        Room = room;
        Name = name;
        (int x, int y) = Scenes.Pair(given, "at", (0, 0));
        (int w, int h) = Scenes.Pair(given, "size", (16, 64));
        To = given.TryGetProperty("leads_to_room", out JsonElement to) ? new ExitRef(to.GetString()!, given.GetProperty("leads_to_exit").GetString()!) : null;
        string way = given.TryGetProperty("travel", out JsonElement travel) ? travel.GetString()! : "right";
        double standardStep = 0;
        if (writtenAs == WrittenAs.Door)
        {
            string facing = given.TryGetProperty("facing", out JsonElement faces) ? faces.GetString()! : "right";
            (way, w, h, standardStep) = facing switch
            {
                "right" => ("left", 16, 64, 0.78125),
                "left" => ("right", 16, 64, 0.78125),
                "down" => ("up", 64, 16, 1.5),
                "up" => ("down", 64, 16, 1.75),
                _ => throw new InvalidDataException($"The door {name} of {room} faces \"{facing}\", which is no way."),
            };
        }

        if (writtenAs == WrittenAs.Elevator)
        {
            bool down = given.TryGetProperty("goes_down", out JsonElement goesDown) && goesDown.GetBoolean();
            way = down ? "down" : "up";
            (w, h) = (32, 16);
            (x, y) = (x - w / 2, given.GetProperty("arrives_at_y").GetInt32() - (down ? 80 : 24));
        }

        Travel = Array.IndexOf(Ways, way) is >= 0 and int number ? number : throw new InvalidDataException($"The door {name} of {room} is passed \"{way}\", which is no way.");
        Step = given.TryGetProperty("samus_step", out JsonElement step) ? step.GetDouble() : standardStep;
        WayIn = w == 0 && h == 0;
        // The cell of the room it is left from, whose side of the doorway the room is on: a doorway may stand in the last
        // column of the cell beside it, as Mt. Everest's lower left one does.
        Cell = (Scenes.FloorDiv(Travel == 1 ? x + w : x - (Travel == 0 ? 1 : 0), Scenes.Cell), Scenes.FloorDiv(Travel == 3 ? y + h : y - (Travel == 2 ? 1 : 0), Scenes.Cell));
    }

    /// <summary>The exit's number among every exit of the world.</summary>
    public int Id { get; }

    /// <summary>The file of the room it is of, by its path in the world.</summary>
    public string Room { get; }

    /// <summary>What it is called in its room, which no other door of the room is called.</summary>
    public string Name { get; }

    /// <summary>The exit it leads to; null for one that leads nowhere.</summary>
    public ExitRef? To { get; }

    /// <summary>The way it is passed (the door's Way): right, left, down, up.</summary>
    public int Travel { get; }

    /// <summary>How far Samus is moved on each update of the scroll as she arrives through it, in pixels; 0 for an elevator's, whose ride carries her.</summary>
    public double Step { get; }

    /// <summary>Whether it is a way in that a fall through sand comes to, with no doorway of its own.</summary>
    public bool WayIn { get; }

    /// <summary>The cell of its room's map it is in.</summary>
    public (int X, int Y) Cell { get; }

    /// <summary>What another exit names it by.</summary>
    public ExitRef Ref => new(Room, Name);

    /// <summary>It as an error names it: its room's file and its own name.</summary>
    public string Written => $"{Room}|{Name}";
}

/// <summary>A room, as its file writes it: its area, its cell on its area's map, its own cells, its size in screens and its doors.</summary>
/// <param name="scene">Its file, by its path in the world.</param>
/// <param name="name">Its name in the old game's definitions.</param>
/// <param name="area">Its area's name.</param>
/// <param name="cell">The cell of its area's map its own are counted from.</param>
/// <param name="shape">The cells it takes on a map laid anew.</param>
/// <param name="screens">How many screens it is across and down.</param>
internal sealed class Room(string scene, string name, string area, (int X, int Y) cell, List<(int X, int Y)> shape, (int X, int Y) screens)
{
    /// <summary>Its file, by its path in the world, as <c>rooms/crateria/landing_site.room</c>.</summary>
    public string Scene { get; } = scene;

    /// <summary>Its name in the old game's definitions, which is its file's with each word begun with a capital: "LandingSite".</summary>
    public string Name { get; } = name;

    /// <summary>Its area's name, as "crateria".</summary>
    public string Area { get; } = area;

    /// <summary>The cell of its area's map its own cells are counted from, on the cartridge's map.</summary>
    public (int X, int Y) Cell { get; } = cell;

    /// <summary>The cells it takes on a map laid anew, from its top-left screen (<see cref="RoomShapes"/>).</summary>
    public List<(int X, int Y)> Shape { get; } = shape;

    /// <summary>How many screens it is across and down, whether it takes a cell for each or not.</summary>
    public (int X, int Y) Screens { get; } = screens;

    /// <summary>Its doors, in the order its file writes them, the door of an elevator's shaft among them by its name.</summary>
    public List<Exit> Exits { get; } = [];
}

/// <summary>The world as its rooms' files write it (<c>Game/assets/rooms</c>, which the asset extractor makes).</summary>
internal sealed class Scenes
{
    /// <summary>A room's pixels to a map cell.</summary>
    public const int Cell = 256;

    /// <summary>The ending of a room's file.</summary>
    private const string Ending = ".room";

    /// <summary>The kinds of thing a room's file writes a door by, which lay its way out.</summary>
    private static readonly string[] DoorKinds = ["standard_door", "ceres_door"];

    /// <summary>The files may hold comments, as the game reads them.</summary>
    private static readonly JsonDocumentOptions Commented = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    /// <summary>Holds what <see cref="Read"/> read.</summary>
    /// <param name="rooms">Every room, by its file's path in the world.</param>
    /// <param name="exits">Every door, each at the place of its number.</param>
    private Scenes(Dictionary<string, Room> rooms, List<Exit> exits)
    {
        (Rooms, Exits) = (rooms, exits);
    }

    /// <summary>Every room, by its file's path in the world, in order of their paths.</summary>
    public Dictionary<string, Room> Rooms { get; }

    /// <summary>Every door of every room, by its number.</summary>
    public List<Exit> Exits { get; }

    /// <summary>The two whole numbers <paramref name="of"/> gives as <paramref name="name"/>, or <paramref name="otherwise"/> where it leaves them as they are.</summary>
    /// <param name="of">The object of a room's file it is looked for in.</param>
    /// <param name="name">What the file calls it.</param>
    /// <param name="otherwise">What it is where the file does not give it.</param>
    public static (int X, int Y) Pair(JsonElement of, string name, (int X, int Y) otherwise) =>
        of.TryGetProperty(name, out JsonElement pair) ? (pair[0].GetInt32(), pair[1].GetInt32()) : otherwise;

    /// <summary>A division rounded down, so that a place left of a room's first cell or over it is in the cell before.</summary>
    /// <param name="value">What is divided, which may be under 0.</param>
    /// <param name="by">What it is divided by.</param>
    public static int FloorDiv(int value, int by) => (int)Math.Floor(value / (double)by);

    /// <summary>The rooms of the world at <paramref name="world"/>, their sizes in screens from <paramref name="legacy"/>.</summary>
    /// <param name="world">The folder that holds the world's <c>rooms</c>.</param>
    /// <param name="legacy">The path of the old game's definitions as JSON.</param>
    public static Scenes Read(string world, string legacy)
    {
        using JsonDocument legacyRooms = JsonDocument.Parse(File.ReadAllText(legacy));
        JsonElement screensOf = legacyRooms.RootElement.GetProperty("rooms");
        var rooms = new Dictionary<string, Room>(StringComparer.Ordinal);
        var exits = new List<Exit>();
        string[] files = [.. Directory.EnumerateFiles(Path.Combine(world, "rooms"), "*" + Ending, SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(world, file).Replace('\\', '/')).Order(StringComparer.Ordinal)];
        foreach (string scene in files)
        {
            using JsonDocument file = JsonDocument.Parse(File.ReadAllText(Path.Combine(world, scene)), Commented);
            JsonElement given = file.RootElement;
            string name = string.Concat(Path.GetFileNameWithoutExtension(scene).Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));
            JsonElement screens = screensOf.GetProperty(name).GetProperty("screens").GetProperty("$tuple");
            List<(int, int)> shape = given.TryGetProperty("map_cells", out JsonElement cells) ? [.. cells.EnumerateArray().Select(cell => (cell[0].GetInt32(), cell[1].GetInt32()))] : [];
            var room = new Room(scene, name, given.GetProperty("area").GetString()!, Pair(given, "map_cell", (0, 0)), [.. RoomShapes.Of(scene, shape)], (screens[0].GetInt32(), screens[1].GetInt32()));
            // The room's things in order, each with the name of the way out it is, if it is one, among which those laid go in.
            JsonProperty[] things = [.. given.GetProperty("things").EnumerateObject()];
            List<(string Thing, string? Name, JsonElement Given, WrittenAs WrittenAs)> standing =
                [.. things.Select(thing => (thing.Name, KindOf(thing.Value) == "door" ? thing.Name : null, thing.Value, WrittenAs.WayOut))];
            foreach (JsonProperty thing in things)
            {
                if (!thing.Value.TryGetProperty("way_out", out JsonElement wayOut))
                    continue;
                string laid = wayOut.GetString()!;
                WrittenAs written = DoorKinds.Contains(KindOf(thing.Value)) ? WrittenAs.Door : WrittenAs.Elevator;

                // A door that nothing shuts lays its way out where it stands. Any other's, and an elevator's, comes before the first of the
                // room's whose name comes after its own, as in the game (RoomLaying).
                int at = thing.Value.TryGetProperty("no_cap", out JsonElement noCap) && noCap.GetBoolean() ? standing.FindIndex(each => each.Thing == thing.Name)
                    : standing.FindIndex(each => each.Name is { } way && string.CompareOrdinal(way, laid) > 0) is >= 0 and int before ? before
                    : standing.FindLastIndex(each => each.Name is not null) is >= 0 and int last ? last + 1
                    : standing.Count;
                standing.Insert(at, (laid, laid, thing.Value, written));
            }

            foreach ((_, string? doorName, JsonElement door, WrittenAs writtenAs) in standing)
            {
                if (doorName is null)
                    continue;
                var exit = new Exit(exits.Count, scene, doorName, door, writtenAs);
                exits.Add(exit);
                room.Exits.Add(exit);
            }

            rooms[scene] = room;
        }

        return new Scenes(rooms, exits);

        static string KindOf(JsonElement thing) => thing.TryGetProperty("kind", out JsonElement kind) ? kind.GetString()! : "";
    }
}
