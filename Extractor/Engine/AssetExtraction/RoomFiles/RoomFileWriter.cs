using System.Text.RegularExpressions;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Writes every room's file (<c>rooms/&lt;area&gt;/&lt;name&gt;.room</c>) into the assets, from the cartridge's room definitions in
/// Core and what the extractor has found in the rooms' levels (#5821). A room's file holds:
/// <list type="bullet">
/// <item>its place on the map and its versions (the old code's "states"), each with the condition it is chosen on, its layout
/// and its music;</item>
/// <item>its terrain, which loads the layout of the version in force, and the fixtures its levels draw;</item>
/// <item>an exit for each door, leading to the exit it arrives at in the room beyond, and a marker for each place play can begin
/// at in it;</item>
/// <item>its camera zones and what opens and closes them, its liquid and its room effects, its room sequences and its backdrop;</item>
/// <item>its enemies and its room objects. One placed in some versions of the room and not in others is present only when one
/// of those versions is the one in force.</item>
/// </list>
/// The room is first placed as the things it is made of, then folded as the game lays what it lays (<see cref="Finish"/>).
/// </summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>The size of a block, and of a screen, in pixels.</summary>
    private const int Block = 16, Screen = 256;

    /// <summary>The ways through a door, in the order of the game's Door.Way.</summary>
    private static readonly string[] DoorWays = ["right", "left", "down", "up"];

    /// <summary>How far inside a room, from the door's blocks, someone who arrives through the door is put, and how far above the door's sill their middle is.</summary>
    private const int ArrivalInset = 40, ArrivalAboveSill = 24;

    private readonly EngineAssetTree _tree;
    private readonly EngineLayouts _layouts;
    private readonly IReadOnlyDictionary<string, SortedDictionary<string, string>> _roomLooks;
    private readonly FixtureColoursData _fixtureColours;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<(int Column, int Row)>> _areaCells;

    /// <summary>Each room, in the order Core lists them.</summary>
    private readonly RoomDefinition[] _rooms = RoomDefinitions.All;

    /// <summary>Each room's doors: the name of each, with the rectangle its blocks cover, in pixels.</summary>
    private readonly Dictionary<RoomDefinition, Dictionary<string, (int X, int Y, int Width, int Height)>> _roomDoors = [];

    /// <summary>The blocks an elevator rests on in each room that has one: their rectangle, in pixels.</summary>
    private readonly Dictionary<RoomDefinition, (int X, int Y, int Width, int Height)> _elevatorRests = [];

    /// <summary>
    /// A door whose blocks lie in more than one group apart from each other: the rectangles of the groups other than the one at
    /// the room's edge, which are no door's (no door of the game leads anywhere but where its doorway is).
    /// </summary>
    private readonly Dictionary<RoomDefinition, Dictionary<string, List<(int X, int Y, int Width, int Height)>>> _furtherDoorGroups = [];

    /// <summary>The doors a room's level has no blocks for, which something of the room makes later, by room.</summary>
    private readonly Dictionary<RoomDefinition, HashSet<string>> _doorsMadeLater = [];

    /// <summary>
    /// Doors of the cartridge's lists that no block leads through and whose caps it never shows, each left out of the room it
    /// leads into. The Waterway Energy Tank's second door, into Kraid's refill room, would close a blue cap at (352, 48), on a
    /// second screen the one-screen room does not have, which the wide view drew in the black beside the room (#5973).
    /// </summary>
    private static readonly HashSet<string> DoorsOfNoCap = new(StringComparer.Ordinal) { BrinstarDoorDefinitions.WaterwayEnergyTankToKraidRefill.Name };

    /// <summary>Every door, by its name.</summary>
    private readonly Dictionary<string, DoorDefinition> _doors = DoorDefinitions.Definitions.ToDictionary(door => door.Name, StringComparer.Ordinal);

    /// <summary>
    /// Every door in the order the rooms' files were first made in, which what is placed for each door into a room goes by: the
    /// doors of each area's rooms in turn, by the name of the class that declares them (BrinstarDoorDefinitions, CeresDoorDefinitions,
    /// CrateriaDoorDefinitions, DoorDefinitions, MaridiaDoorDefinitions and on), each class's in the order it declares them, which is
    /// the order the definitions list them in. A door is its room's area's, the room whose blocks lead through it, or failing that
    /// the room whose name it begins with; the demo's way into the Landing Site is the one DoorDefinitions declares itself.
    /// </summary>
    private DoorDefinition[] _doorOrder = [];

    private DoorDefinition[] DoorsInOrder()
    {
        var leftFrom = new Dictionary<string, RoomDefinition>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, Dictionary<string, (int, int, int, int)> doors) in _roomDoors)
        {
            foreach (string door in doors.Keys)
                leftFrom.TryAdd(door, room);
        }

        string DeclaredIn(DoorDefinition door)
        {
            if (ReferenceEquals(door, DoorDefinitions.LandingSiteDemoEntry))
                return "Door";
            RoomDefinition room = leftFrom.GetValueOrDefault(door.Name)
                ?? _rooms.Where(each => door.Name.StartsWith(each.Name, StringComparison.Ordinal)).MaxBy(each => each.Name.Length)
                ?? throw new InvalidDataException($"No room is left by the door {door.Name}.");
            return room.Area.ToString();
        }

        return [.. DoorDefinitions.Definitions.OrderBy(DeclaredIn, StringComparer.Ordinal)];
    }

    /// <summary>The kinds of enemy no rule places, with how many placements of each were passed over.</summary>
    private readonly Dictionary<string, int> _unplaced = new(StringComparer.Ordinal);

    /// <summary>The fixtures of each room each colour effect is shown on, by the effect's name, in the order they are placed.</summary>
    private readonly Dictionary<RoomDefinition, Dictionary<string, List<string>>> _coloured = [];

    /// <summary>A door arriving at each place a passage arrives at, by the room and the place's name there.</summary>
    private Dictionary<(RoomDefinition Room, string Place), DoorDefinition> _arriving = [];

    /// <summary>The ways in alone made in each room: the marker's name, and the door that arrives at it.</summary>
    private readonly Dictionary<RoomDefinition, List<(string Name, DoorDefinition Door)>> _markers = [];

    /// <summary>The things placed in each room, by name, in order.</summary>
    private readonly Dictionary<RoomDefinition, RoomFields> _things = [];

    /// <summary>Each room's cells of its area's map, from its top-left cell.</summary>
    private Dictionary<RoomDefinition, List<(int X, int Y)>> _shapes = [];

    /// <summary>A writer of the rooms' files.</summary>
    /// <param name="tree">The assets tree, which the files are written to and which holds every picture written so far.</param>
    /// <param name="layouts">The rooms' layouts, as built.</param>
    /// <param name="roomLooks">For each enemy population, the look each of its enemies is drawn in where the cartridge draws it in colours of the room's own.</param>
    /// <param name="fixtureColours">The colour effects each fixture of each layout is shown.</param>
    /// <param name="areaCells">The cells of each area's map, by the area's name as the files write it.</param>
    internal RoomFileWriter(EngineAssetTree tree, EngineLayouts layouts, IReadOnlyDictionary<string, SortedDictionary<string, string>> roomLooks,
        FixtureColoursData fixtureColours, IReadOnlyDictionary<string, IReadOnlyList<(int Column, int Row)>> areaCells)
    {
        _tree = tree;
        _layouts = layouts;
        _roomLooks = roomLooks;
        _fixtureColours = fixtureColours;
        _areaCells = areaCells;
        foreach (RoomDefinition room in _rooms)
        {
            Dictionary<string, Dictionary<string, List<Point>>> levels = _layouts.DoorBlocks.Rooms.GetValueOrDefault(room.Name) ?? [];
            string defaultLevel = Choice(room).Default.Level.Name;
            Dictionary<string, List<Point>> blocks = levels.GetValueOrDefault(defaultLevel) ?? levels.Values.FirstOrDefault() ?? [];
            var doors = new Dictionary<string, (int, int, int, int)>(StringComparer.Ordinal);
            foreach ((string door, List<Point> cells) in blocks)
            {
                // The blocks an elevator rests on are marked as a door that leads nowhere; the elevator is an object, which is told where they are.
                if (door == "ElevatorPseudoDoor")
                {
                    (int left, int top, int right, int bottom) = (cells.Min(cell => cell.X), cells.Min(cell => cell.Y), cells.Max(cell => cell.X), cells.Max(cell => cell.Y));
                    if (cells.Count != (right - left + 1) * (bottom - top + 1))
                        throw new InvalidDataException($"The blocks an elevator rests on in {room.Name} are not one rectangle.");
                    _elevatorRests[room] = (left * Block, top * Block, (right - left + 1) * Block, (bottom - top + 1) * Block);
                    continue;
                }

                List<(int X, int Y, int Width, int Height)> groups = DoorBlockGroups(room, door, cells);
                doors[door] = groups[0];
                if (groups.Count > 1)
                {
                    if (!_furtherDoorGroups.TryGetValue(room, out Dictionary<string, List<(int, int, int, int)>>? further))
                        _furtherDoorGroups[room] = further = new(StringComparer.Ordinal);
                    further[door] = groups[1..];
                }
            }

            _roomDoors[room] = doors;
        }

        // Mother Brain's way out is a door her death makes: her room's level has no blocks for it until then. It lies in the wall
        // until the patch of her death opens it.
        (Position16<RoomBlocks> escapeBlock, int escapeBlocks, string escapeDoor) = MotherBrainEscapeDoor();
        _roomDoors[RoomDefinitions.MotherBrain][escapeDoor] = (escapeBlock.X * Block, escapeBlock.Y * Block, Block, escapeBlocks * Block);
        _doorsMadeLater[RoomDefinitions.MotherBrain] = new HashSet<string>(StringComparer.Ordinal) { escapeDoor };
    }

    /// <summary>The choice of a room's states: its default and its branches, each with the condition it is chosen on.</summary>
    private static RoomStateChoice Choice(RoomDefinition room) => RoomStateSelectionDefinitions.Choices[room];

    /// <summary>A room's versions in the order they are tried, the one chosen on no condition last.</summary>
    private static List<(RoomStateCondition? Condition, RoomStateSettings State)> VersionsOf(RoomDefinition room)
    {
        RoomStateChoice choice = Choice(room);
        return [.. choice.Branches.Select(branch => ((RoomStateCondition?)branch.Condition, branch.State)), (null, choice.Default)];
    }

    /// <summary>The room's file, by its path in the assets tree, as rooms name one another.</summary>
    internal static string RoomFile(RoomDefinition room) => $"rooms/{RoomJson.Snake(room.Area.ToString())}/{RoomJson.Snake(room.Name)}.room";

    /// <summary>The room's file under the rooms' folder, without its extension, as the tables of Rebirth's own design name it.</summary>
    private static string RoomPath(RoomDefinition room) => $"{RoomJson.Snake(room.Area.ToString())}/{RoomJson.Snake(room.Name)}";

    /// <summary>The layout of a state: its level as drawn with its set of graphics.</summary>
    internal static string LayoutOf(RoomDefinition room, RoomStateSettings state) =>
        $"rooms/{RoomJson.Snake(room.Area.ToString())}/{RoomJson.Snake(state.Level.Name)}_in_{RoomJson.Snake(state.GraphicsSet.ToString())}.json";

    /// <summary>
    /// Writes every room's file, the ways in alone each needs, and the places play begins at; then folds each as the game lays
    /// what it lays, and writes it.
    /// </summary>
    internal void Write()
    {
        _doorOrder = DoorsInOrder();
        _arriving = Arrivals();
        _shapes = MapShapes();
        var files = new Dictionary<RoomDefinition, RoomFields>();
        // Every room is written, and the rooms that cannot be are all told of at once.
        var failures = new List<Exception>();
        foreach (RoomDefinition room in _rooms)
        {
            try
            {
                files[room] = WriteRoom(room);
            }
            catch (Exception failure)
            {
                failures.Add(new InvalidDataException($"The room {room.Name}'s file could not be written.", failure));
            }
        }

        if (failures.Count > 0)
            throw new AggregateException($"{failures.Count} rooms' files could not be written.", failures);
        foreach ((RoomDefinition room, List<(string Name, DoorDefinition Door)> markers) in _markers)
        {
            foreach ((string name, DoorDefinition door) in markers)
            {
                // The foot of a one-way passage, as of a sand fall: a door with no region that leads nowhere, a way in alone,
                // which says how Samus arrives through it.
                RoomFields marker = new()
                {
                    ["kind"] = "door",
                    ["at"] = RoomJson.Numbers(door.DestinationScreen.X * Screen + Screen / 2, door.DestinationScreen.Y * Screen + Screen / 2),
                    ["size"] = RoomJson.Numbers(0, 0),
                    ["travel"] = DoorWays[Array.IndexOf(DoorWays, Opposite(Way(door)))],
                };
                // A door's step is none unless it says one (Door.SamusStep).
                if (SamusStep(door) != 0)
                    marker["samus_step"] = SamusStep(door);
                if (ShowsOnlyWhatStandsInIt(room))
                    marker["shows_tiles_through"] = false;
                if ((string)marker["travel"]! == "right")
                    marker.Remove("travel");
                _things[room][name] = marker;
            }
        }

        foreach ((LoadStation station, LoadStationPlacement placement) in LoadStationPlacementDefinitions.ByStation)
        {
            // The Ceres elevator sets her down from the top of its shaft.
            int y = station.Name == "CeresElevator" ? 0 : placement.SamusPosition.Y;
            // Play that begins at one of these puts the view where the cartridge's table of them does.
            var point = new RoomFields { ["kind"] = "entry_point", ["at"] = RoomJson.Numbers(placement.SamusPosition.X, y), ["places_view"] = true };
            if ((placement.CameraPosition.X, placement.CameraPosition.Y) != (0, 0))
                point["view_at"] = RoomJson.Numbers(placement.CameraPosition.X, placement.CameraPosition.Y);
            _things[placement.Door.DestinationRoom]["At" + station.Name] = point;
        }

        foreach ((RoomDefinition room, RoomFields file) in files)
        {
            file["things"] = _things[room];
            try
            {
                Finish(file, RoomPath(room));
                WithoutFurtherWaysOut(room, file);
            }
            catch (Exception failure)
            {
                failures.Add(new InvalidDataException($"The room {room.Name}'s file could not be laid as the game lays it.", failure));
                continue;
            }

            _tree.WriteData(RoomFile(room), ((RoomFields)InWritersOrder(file, "room")).ToJson().ToString() + "\n");
        }

        if (failures.Count > 0)
            throw new AggregateException($"{failures.Count} rooms' files could not be laid.", failures);

        if (_unplaced.Count > 0)
            throw new InvalidDataException($"No rule places the old code's {string.Join(", ", _unplaced.Select(each => $"{each.Key} ({each.Value})"))}.");
    }

    // ---- Doors ----

    private static string Way(DoorDefinition door) => door.Orientation.Direction.ToString().ToLowerInvariant();

    private static string Opposite(string way) => way switch
    {
        "left" => "right",
        "right" => "left",
        "up" => "down",
        "down" => "up",
        _ => throw new InvalidDataException($"No way is {way}."),
    };

    /// <summary>Whether a room shows only what stands in it through its doors, and so no tiles through a passage's scroll.</summary>
    private static bool ShowsOnlyWhatStandsInIt(RoomDefinition room) => room.DoorTransition.ToString().Contains("ObjectsOnly", StringComparison.Ordinal);

    /// <summary>How far a door moves Samus on each update of its scroll: its own speed, or the default of its axis.</summary>
    private static double SamusStep(DoorDefinition door) => DoorStep(door.SamusSpeed, Way(door) is "left" or "right");

    /// <summary>The name of a way out in its room: the door's, less the room's name it begins with.</summary>
    private static string ExitName(RoomDefinition room, string door) =>
        door.StartsWith(room.Name, StringComparison.Ordinal) && door.Length > room.Name.Length ? door[room.Name.Length..] : door;

    /// <summary>
    /// The rectangles, in pixels, of a door's blocks: one for each group of blocks that touch each other, the group furthest the
    /// way the door leads first. The cartridge gives a few doors blocks in more than one place (West Ocean, Mt. Everest, the Plasma
    /// Spark room), which are no door's but the first.
    /// </summary>
    private List<(int X, int Y, int Width, int Height)> DoorBlockGroups(RoomDefinition room, string door, List<Point> cells)
    {
        var left = new HashSet<(int X, int Y)>(cells.Select(cell => (cell.X, cell.Y)));
        var groups = new List<HashSet<(int X, int Y)>>();
        while (left.Count > 0)
        {
            (int X, int Y) first = left.First();
            left.Remove(first);
            var stack = new Stack<(int X, int Y)>([first]);
            var group = new HashSet<(int X, int Y)> { first };
            while (stack.Count > 0)
            {
                (int x, int y) = stack.Pop();
                foreach ((int X, int Y) beside in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                {
                    if (left.Remove(beside))
                    {
                        group.Add(beside);
                        stack.Push(beside);
                    }
                }
            }

            groups.Add(group);
        }

        var rectangles = new List<(int X, int Y, int Width, int Height)>();
        foreach (HashSet<(int X, int Y)> group in groups)
        {
            (int minX, int minY, int maxX, int maxY) = (group.Min(cell => cell.X), group.Min(cell => cell.Y), group.Max(cell => cell.X), group.Max(cell => cell.Y));
            if (group.Count != (maxX - minX + 1) * (maxY - minY + 1))
                throw new InvalidDataException($"A group of the blocks of the door {door} in {room.Name} is not a rectangle.");
            rectangles.Add((minX * Block, minY * Block, (maxX - minX + 1) * Block, (maxY - minY + 1) * Block));
        }

        if (rectangles.Count == 1)
            return rectangles;
        DoorDefinition definition = _doors.GetValueOrDefault(door) ?? throw new InvalidDataException($"The extracted door blocks name a door the definitions do not have: {door}.");
        return Way(definition) switch
        {
            "left" => [.. rectangles.OrderBy(r => r.X).ThenBy(r => r.Y)],
            "right" => [.. rectangles.OrderBy(r => -r.X).ThenBy(r => r.Y)],
            "up" => [.. rectangles.OrderBy(r => r.Y).ThenBy(r => r.X)],
            _ => [.. rectangles.OrderBy(r => -r.Y).ThenBy(r => r.X)],
        };
    }

    /// <summary>
    /// The groups of a door's blocks that lie apart from its own doorway, each made a way out of its own as the room is placed and
    /// folded, named for the door's way out and its first block (ToMoatAt80x38), with its rectangle in pixels. No door of the game
    /// leads anywhere but where its doorway is: once the room is folded, each is taken out with its door, its caps and its doorway
    /// (<see cref="WithoutFurtherWaysOut"/>). They are made first so that the room's other things are named and laid as they are
    /// with them.
    /// </summary>
    private IEnumerable<(string Name, (int X, int Y, int Width, int Height) Group)> FurtherWaysOut(RoomDefinition room) =>
        (_furtherDoorGroups.GetValueOrDefault(room) ?? []).SelectMany(door => door.Value.Select(group =>
            ($"{ExitName(room, door.Key)}At{group.X / Block}x{group.Y / Block}", group)));

    /// <summary>
    /// The room's folded things without the ways out of a door's blocks that lie apart from its doorway (<see cref="FurtherWaysOut"/>):
    /// each such way out, the entry that lays it with its caps, and the doorway that stands in it.
    /// </summary>
    private void WithoutFurtherWaysOut(RoomDefinition room, RoomFields file)
    {
        var further = new HashSet<string>(FurtherWaysOut(room).Select(each => each.Name), StringComparer.Ordinal);
        if (further.Count == 0)
            return;
        var things = (RoomFields)file["things"]!;
        foreach (string name in things.Keys.ToList())
        {
            var thing = (RoomFields)things[name]!;
            if (further.Contains(name) || (thing["way_out"] is string wayOut && further.Contains(wayOut))
                || (thing["doorway_of"] is string doorwayOf && further.Contains(doorwayOf)))
                things.Remove(name);
        }
    }

    /// <summary>The exit of the room <paramref name="room"/> that someone coming through <paramref name="door"/> arrives at, if it has one.</summary>
    private string? ArrivalIn(RoomDefinition room, DoorDefinition door)
    {
        (int left, int top) = (door.DestinationScreen.X * Screen, door.DestinationScreen.Y * Screen);
        string? best = null;
        int? bestDistance = null;
        foreach ((string name, (int x, int y, _, _)) in _roomDoors[room])
        {
            if (!_doors.TryGetValue(name, out DoorDefinition? other) || Way(other) != Opposite(Way(door)))
                continue;
            int distance = Math.Abs(x - left) + Math.Abs(y - top);
            if (left <= x && x < left + Screen && top <= y && y < top + Screen)
                return ExitName(room, name);
            if (bestDistance is null || distance < bestDistance)
                (best, bestDistance) = (name, distance);
        }

        // A door with none facing it in the screen it leads to arrives at the nearest one that faces it, if any.
        return best is null ? null : ExitName(room, best);
    }

    /// <summary>A door arriving at each place a passage arrives at, by the room and the place's name there.</summary>
    private Dictionary<(RoomDefinition Room, string Place), DoorDefinition> Arrivals()
    {
        var found = new Dictionary<(RoomDefinition, string), DoorDefinition>();
        foreach (RoomDefinition room in _rooms)
        {
            foreach (string name in _roomDoors[room].Keys)
            {
                if (!_doors.TryGetValue(name, out DoorDefinition? door))
                    continue;
                (RoomDefinition, string) place = (door.DestinationRoom, ArrivalIn(door.DestinationRoom, door) ?? "From" + name);
                if (found.TryGetValue(place, out DoorDefinition? earlier) && SamusStep(earlier) != SamusStep(door))
                    throw new InvalidDataException($"The doors {name} and the one before it arrive at {place} at different paces, which the door there cannot say.");
                found[place] = door;
            }
        }

        return found;
    }

    // ---- Versions ----

    /// <summary>The condition under which one of the room's versions in <paramref name="versions"/> is in force; null when that is every version.</summary>
    private static RoomFields? PresentWhen(RoomDefinition room, ISet<int> versions)
    {
        RoomStateCondition[] conditions = [.. Choice(room).Branches.Select(branch => branch.Condition)];
        if (versions.SetEquals(Enumerable.Range(0, conditions.Length + 1)))
            return null;
        var ways = new List<RoomFields>();
        foreach (int version in versions.Order())
        {
            RoomFields[] earlier = [.. conditions[..version].Select(condition => ConditionOf(room, condition))];
            var parts = new List<RoomFields>();
            if (earlier.Length > 0)
                parts.Add(RoomJson.None(earlier));
            if (version < conditions.Length)
                parts.Insert(0, ConditionOf(room, conditions[version]));
            ways.Add(parts.Count == 1 ? parts[0] : RoomJson.All(parts));
        }

        return ways.Count == 1 ? ways[0] : RoomJson.Any(ways);
    }

    /// <summary>What a room's file calls the version of a room played in a part of its own (<see cref="LayoutParts"/>), and the one chosen otherwise.</summary>
    private const string PartVersion = "entered_by_the_left_or_the_etecoons", Otherwise = "otherwise";

    /// <summary>
    /// Parts of rooms played as rooms of their own, by the room: the name the extractor gives the part's layout, the room's ways
    /// in that lie in it, and the part, in the room's own pixels (#4512).
    /// </summary>
    private static readonly Dictionary<RoomDefinition, (string Layout, string[] WaysIn, (int X, int Y, int Width, int Height) Part)> LayoutParts = new()
    {
        [RoomDefinitions.GreenBrinstarMainShaft] = ("way_down", ["ToItsLeftSide", "ToEtecoonEnergyTank"], (256, 0, 768, 3072)),
    };

    private static string PartLayoutOf(RoomDefinition room, RoomStateSettings state) => LayoutOf(room, state)[..^".json".Length] + "_" + LayoutParts[room].Layout + ".json";

    private static bool InPart(RoomDefinition room, (int X, int Y) at)
    {
        (int x, int y, int width, int height) = LayoutParts[room].Part;
        return x <= at.X && at.X < x + width && y <= at.Y && at.Y < y + height;
    }

    /// <summary>How long something frozen stays frozen in the rooms of an area where that is not as long as a hit says: Norfair's heat thaws it sooner.</summary>
    private static readonly Dictionary<AreaId, int> FrozenUpdates = new() { [AreaId.Norfair] = 300 };

    /// <summary>
    /// The room's file as placed: its place on the map, its versions, and its things up to its enemies and objects, which
    /// <see cref="PlaceThings"/> adds.
    /// </summary>
    private RoomFields WriteRoom(RoomDefinition room)
    {
        List<(RoomStateCondition? Condition, RoomStateSettings State)> versions = VersionsOf(room);
        RoomStateSettings basis = Choice(room).Default;
        var versionsWritten = new RoomFields();
        foreach ((RoomStateCondition? condition, RoomStateSettings state) in versions.Where(version => version.Condition is not null))
        {
            var version = new RoomFields { ["when"] = ConditionOf(room, condition!), ["layout_file"] = LayoutOf(room, state) };
            Add(version, VersionSettings(room, state));
            RoomFields lit = LitOf(room, condition!);
            Add(version, lit);
            List<object> patches = [.. StartPatches(room, condition!, state, basis)];
            if (patches.Count > 0)
                version["patches"] = patches;
            versionsWritten[VersionName(room, condition!)] = version;
        }

        if (LayoutParts.TryGetValue(room, out (string Layout, string[] WaysIn, (int, int, int, int) Part) part))
        {
            if (versions.Count > 1)
                throw new InvalidDataException($"{room.Name} is played in a part of its own and has versions of its own; which comes first is not decided.");
            var version = new RoomFields { ["when"] = RoomJson.Any(part.WaysIn.Select(RoomJson.EnteredAt)), ["layout_file"] = PartLayoutOf(room, basis) };
            Add(version, VersionSettings(room, basis));
            versionsWritten[PartVersion] = version;
        }

        var otherwise = new RoomFields { ["layout_file"] = LayoutOf(room, basis) };
        Add(otherwise, VersionSettings(room, basis));
        versionsWritten[Otherwise] = otherwise;

        var file = new RoomFields
        {
            ["area"] = RoomJson.Snake(room.Area.ToString()),
            ["map_cell"] = RoomJson.Numbers(room.MapPosition.X, room.MapPosition.Y),
        };
        if (_shapes[room].Count > 0)
            file["map_cells"] = _shapes[room].Select(cell => (object)RoomJson.Numbers(cell.X, cell.Y)).ToList();
        file["versions"] = versionsWritten;
        if (FrozenUpdates.TryGetValue(room.Area, out int frozen))
            file["status_updates"] = new RoomFields { ["frozen"] = frozen };
        int lead = HorizontalCameraTargetDefinitions.NormalTrackingLead;
        file["player_in_view"] = RoomJson.Numbers(Screen / 2 - lead, Screen / 2 + lead);
        file["view_above_while_rising"] = room.CameraLead.RisingOffset;
        if (room.CameraLead.FallingOffset != RoomCameraLeads.Standard.FallingOffset)
            file["view_above_otherwise"] = room.CameraLead.FallingOffset;

        var things = new RoomFields();
        _things[room] = things;
        var terrain = new RoomFields { ["kind"] = "terrain", ["layout_file"] = LayoutOf(room, basis) };
        string[] layouts = [.. versions.Select(version => LayoutOf(room, version.State)).Distinct().Order(StringComparer.Ordinal)];
        List<string> statues = LitThrough(layouts);
        // A thing the level draws with its blocks, placed in the room with no wall behind it, leaves its cells the clear picture,
        // which light falls on as on the thing.
        if (layouts.Any(layout => FixturePlacesOf(room, layout).Any(place => place.Kind == "thing" && !place.Walled)))
            statues.Insert(0, ThingsPicture);
        if (statues.Count > 0)
            terrain["lit_through"] = RoomJson.Texts(statues);
        List<string> glass = LightPasses(layouts);
        if (glass.Count > 0)
            terrain["light_passes"] = RoomJson.Texts(glass);
        List<(string Name, RoomFields Thing, bool Hidden)> fixtures = FixturesOf(room);
        foreach ((string name, RoomFields thing, bool hidden) in fixtures.Where(fixture => fixture.Hidden))
            things[name] = thing;
        things["Terrain"] = terrain;
        foreach ((string name, RoomFields thing, bool hidden) in fixtures.Where(fixture => !fixture.Hidden))
            things[name] = thing;

        foreach ((string name, (int x, int y, int width, int height)) in _roomDoors[room])
        {
            DoorDefinition door = _doors.GetValueOrDefault(name) ?? throw new InvalidDataException($"The extracted door blocks name a door the definitions do not have: {name}.");
            RoomDefinition target = door.DestinationRoom;
            string? arrivesAt = ArrivalIn(target, door);
            if (arrivesAt is null)
            {
                // Nothing faces this door where it leads: it arrives at a marker of its own there.
                arrivesAt = "From" + name;
                if (!_markers.TryGetValue(target, out List<(string, DoorDefinition)>? markers))
                    _markers[target] = markers = [];
                markers.Add((arrivesAt, door));
            }

            // A door into another area exchanges the explored maps the cartridge keeps unless it says it does not; a door within an
            // area exchanges nothing, and one the cartridge has exchange there could not be written.
            bool betweenAreas = room.Area != target.Area;
            if (door.ExchangesExploredMaps && !betweenAreas)
                throw new InvalidDataException($"The door {name} exchanges explored maps within the area {room.Area}, which a door of the Godot game cannot say.");
            string way = Way(door);
            bool across = way is "left" or "right";
            // Someone arriving at this exit comes the other way through it, and is put just inside the room.
            (int offsetX, int offsetY) = across
                ? (way == "left" ? ArrivalInset : width - ArrivalInset, height - ArrivalAboveSill)
                : (width / 2, way == "up" ? ArrivalInset : height - ArrivalInset);
            // Each fact is the door's own side's: how Samus arrives through it is the door that arrives here's to say.
            var exit = new RoomFields { ["kind"] = "door", ["at"] = RoomJson.Numbers(x, y) };
            if ((width, height) != (16, 64))
                exit["size"] = RoomJson.Numbers(width, height);
            exit["leads_to_room"] = RoomFile(target);
            exit["leads_to_exit"] = arrivesAt;
            exit["arrival_offset"] = RoomJson.Numbers(offsetX, offsetY);
            if (way != "right")
                exit["travel"] = way;
            if (_arriving.TryGetValue((room, ExitName(room, name)), out DoorDefinition? arriving) && SamusStep(arriving) != 0)
                exit["samus_step"] = SamusStep(arriving);
            if (ShowsOnlyWhatStandsInIt(room))
                exit["shows_tiles_through"] = false;
            if (betweenAreas && !door.ExchangesExploredMaps)
                exit["exchanges_explored_maps"] = false;
            things[ExitName(room, name)] = exit;
            // The door's blocks that lie apart from its own doorway are made ways out of their own to the same place, and taken
            // out once the room is folded (FurtherWaysOut).
            foreach ((string further, (int fx, int fy, int fWidth, int fHeight)) in FurtherWaysOut(room).Where(each => each.Name.StartsWith(ExitName(room, name) + "At", StringComparison.Ordinal)))
            {
                RoomFields apart = exit.Copy();
                apart["at"] = RoomJson.Numbers(fx, fy);
                if ((fWidth, fHeight) != (16, 64))
                    apart["size"] = RoomJson.Numbers(fWidth, fHeight);
                else
                    apart.Remove("size");
                apart["arrival_offset"] = RoomJson.Numbers(fWidth / 2, fHeight / 2);
                things[further] = apart;
            }
        }

        PlaceThings(room);
        return file;
    }

    private static void Add(RoomFields to, RoomFields settings)
    {
        foreach ((string key, object value) in settings.Members)
            to[key] = value;
    }

    /// <summary>
    /// What a version says beyond its layout: how each screen lets the view in and its layout's name, its music, whether the X-ray
    /// scope shows the room's blocks, and whether it is a boss's room.
    /// </summary>
    private RoomFields VersionSettings(RoomDefinition room, RoomStateSettings state)
    {
        var settings = new RoomFields();
        (List<object> screens, string? layout) = ScreensOf(room, state);
        settings["screens"] = screens;
        if (layout is not null)
            settings["scroll_layout"] = layout;
        Add(settings, MusicOf(state, NearbyMusicSet(room)));
        // The scope shows no blocks in a room the old game marks so, nor while one of those bosses is in it.
        if (room.XrayRevealsNoBlocks || state.EnemyPopulation.Placements.ToArray().Any(placement => SightHidingEnemies.Contains(placement.DefinitionId)))
            settings["hides_blocks_from_sight"] = true;
        // A room is a boss's, beaten or not, when its enemies as the old game lists them include a boss's kind.
        if (state.EnemyPopulation.Placements.ToArray().Any(placement => IsBossKind(placement.DefinitionId)))
            settings["has_boss"] = true;
        return settings;
    }

    /// <summary>
    /// The enemies whose fights keep the room's background: while one is in the room the X-ray scope shows none of the room's
    /// blocks (the old AreaBossDefinition.XrayKeepsBackground, by the definitions that name those bosses).
    /// </summary>
    private static readonly HashSet<EnemyDefinitionId> SightHidingEnemies =
    [
        EnemyDefinitionId.Kraid, EnemyDefinitionId.Crocomire, EnemyDefinitionId.CrocomireTongue, EnemyDefinitionId.PhantoonBody,
        EnemyDefinitionId.DraygonBody, EnemyDefinitionId.MotherBrainHead,
    ];

    /// <summary>Inside the Wrecked Ship, once its power is back with Phantoon beaten, the room is lit: no dark over it (#4274).</summary>
    private static RoomFields LitOf(RoomDefinition room, RoomStateCondition condition) =>
        room.Area == AreaId.WreckedShip && IsBossDead(condition) ? new RoomFields { ["lit"] = true } : new RoomFields();

    // ---- Music ----

    /// <summary>The theme of each set of music, which a state may ask for without naming it.</summary>
    private static readonly Dictionary<string, string> AreaThemes = new(StringComparer.Ordinal)
    {
        ["EmptyCrateria"] = "CrateriaArrival", ["LowerCrateria"] = "LowerCrateria", ["UpperCrateria"] = "SamusTheme",
        ["GreenBrinstar"] = "GreenBrinstar", ["RedBrinstar"] = "RedBrinstar", ["UpperNorfair"] = "UpperNorfair",
        ["LowerNorfair"] = "LowerNorfair", ["Maridia"] = "EastMaridia", ["Tourian"] = "Tourian", ["MotherBrain"] = "MotherBrainBattle",
        ["RidleyAndDraygonBattles"] = "RidleyAndDraygonBattle", ["KraidAndPhantoonBattles"] = "KraidAndPhantoonBattle",
        ["MiniBossFight"] = "MiniBossBattle", ["Ceres"] = "CeresFlight", ["WreckedShip"] = "WreckedShipPoweredDown",
        ["BabyMetroidEncounter"] = "KraidAndPhantoonBattle", ["SamusThemeUpperCrateria"] = "SamusTheme",
    };

    /// <summary>
    /// What a version says about music: a name, silence, or that whatever is playing goes on; the set of music it names, if it
    /// names one; and whether it asks for "the theme" of whatever set is loaded, named for the set it names or, where it names
    /// none, the set the rooms about it use.
    /// </summary>
    private static RoomFields MusicOf(RoomStateSettings state, string nearbySet)
    {
        RoomMusic music = state.Music;
        string? named = music.DataSet?.ToString();
        var ofSet = new RoomFields();
        if (named is not null)
            ofSet["music_set"] = RoomJson.Snake(named);
        RoomFields Then(RoomFields first)
        {
            Add(first, ofSet);
            return first;
        }

        return music.Track switch
        {
            RoomMusicTrack.Play play => Then(new RoomFields { ["music"] = RoomJson.Snake(play.Track.ToString()) }),
            RoomMusicTrack.PlayAreaTheme => Then(new RoomFields { ["music"] = RoomJson.Snake(AreaThemes[named ?? nearbySet]) }).Then("music_is_theme", true),
            // Silence is a version's music when it names none (RoomVersion.Music).
            RoomMusicTrack.Silence => Then(new RoomFields()),
            RoomMusicTrack.Inherit => Then(new RoomFields { ["keeps_music"] = true }),
            _ => throw new InvalidDataException($"The state {state.Name} asks for music this does not know."),
        };
    }

    /// <summary>The set of music the nearest room that names one uses, going outward from <paramref name="room"/> through its doors.</summary>
    private string NearbyMusicSet(RoomDefinition room)
    {
        var seen = new HashSet<RoomDefinition> { room };
        var queue = new Queue<RoomDefinition>([room]);
        while (queue.Count > 0)
        {
            RoomDefinition at = queue.Dequeue();
            if (Choice(at).Default.Music.DataSet is { } named && at != room)
                return named.ToString();
            foreach (string door in _roomDoors[at].Keys)
            {
                RoomDefinition beyond = _doors[door].DestinationRoom;
                if (seen.Add(beyond))
                    queue.Enqueue(beyond);
            }
        }

        throw new InvalidDataException($"No room within reach of {room.Name} names a set of music.");
    }

    // ---- The map ----

    /// <summary>
    /// The cells of its area's map that are each room's own, from the room's top-left cell: a cell within the rectangles of
    /// several rooms is the one's whose screen there is the most open, and a cell within none, or open in none, as an elevator's
    /// shaft or a tube between rooms is, is the nearest room's that has a cell beside it, or failing that the room's with the
    /// nearest cell. A room whose every cell another holds as its twin does has none of its own.
    /// </summary>
    private Dictionary<RoomDefinition, List<(int X, int Y)>> MapShapes()
    {
        var openness = new Dictionary<RoomDefinition, Dictionary<(int, int), int>>();
        foreach (RoomDefinition room in _rooms)
            openness[room] = _layouts.OpenTilesByScreen(LayoutOf(room, Choice(room).Default));
        var shapes = _rooms.ToDictionary(room => room, _ => new List<(int X, int Y)>());
        foreach ((string area, IReadOnlyList<(int Column, int Row)> areaCells) in _areaCells.OrderBy(each => each.Key, StringComparer.Ordinal))
        {
            RoomDefinition[] rooms = [.. _rooms.Where(room => RoomJson.Snake(room.Area.ToString()) == area)];
            (int Column, int Row)[] cells = [.. areaCells.OrderBy(cell => cell.Column).ThenBy(cell => cell.Row)];
            var owner = new Dictionary<(int, int), RoomDefinition>();
            foreach ((int column, int row) in cells)
            {
                var scored = new List<(int Open, RoomDefinition Room)>();
                foreach (RoomDefinition room in rooms)
                {
                    (int x, int y, int w, int h) = (room.MapPosition.X, room.MapPosition.Y, room.Size.X, room.Size.Y);
                    if (x <= column && column < x + w && y <= row && row < y + h)
                        scored.Add((openness[room].GetValueOrDefault((column - x, row - y)), room));
                }

                scored = [.. scored.OrderBy(each => -each.Open).ThenBy(each => each.Room.Name, StringComparer.Ordinal)];
                if (scored.Count > 0 && scored[0].Open > 0)
                    owner[(column, row)] = scored[0].Room;
            }

            // The rest go to the nearest room with a cell beside them, a step at a time, up and down first.
            var left = cells.Where(cell => !owner.ContainsKey(cell)).ToList();
            while (left.Count > 0)
            {
                var taken = new List<((int, int) Cell, RoomDefinition Room)>();
                foreach ((int column, int row) in left)
                {
                    foreach ((int dx, int dy) in new[] { (0, -1), (0, 1), (-1, 0), (1, 0) })
                    {
                        if (owner.TryGetValue((column + dx, row + dy), out RoomDefinition? beside))
                        {
                            taken.Add(((column, row), beside));
                            break;
                        }
                    }
                }

                if (taken.Count == 0)
                {
                    // A cell that lies beside no room at all goes to the room with the nearest cell.
                    (int column, int row) = left[0];
                    (int, int) nearest = owner.Keys.OrderBy(other => Math.Abs(other.Item1 - column) + Math.Abs(other.Item2 - row)).ThenBy(other => other).First();
                    taken.Add(((column, row), owner[nearest]));
                }

                foreach (((int, int) cell, RoomDefinition room) in taken)
                    owner[cell] = room;
                left = [.. left.Where(cell => !owner.ContainsKey(cell))];
            }

            foreach (((int column, int row), RoomDefinition room) in owner)
                shapes[room].Add((column - room.MapPosition.X, row - room.MapPosition.Y));
        }

        return shapes.ToDictionary(each => each.Key, each => each.Value.OrderBy(cell => cell.X).ThenBy(cell => cell.Y).ToList());
    }
}
