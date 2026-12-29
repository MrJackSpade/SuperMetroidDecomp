using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

// How a room's scrolling in the old code becomes camera zones and the triggers that open and close them.
//
// The old code gives each screen of a room one of three states: closed to the camera; open; or open with the camera
// aligned to the screen's top. A room's version carries the state of every screen, and names its layout when that is
// an explicit table. A screen something can change is also a camera zone, the handle that is told how to let the view
// in.
//
// The old code changes a screen's state from blocks Samus touches, and as she comes in by certain doors. Each of
// those becomes triggers, one for each zone told: a region where the blocks were, or one that fires as the room is
// entered at that door's entry point. A change may name a screen below the room's own rows; that screen is a zone
// too, for the game keeps such a screen's state.
internal sealed partial class RoomFileWriter
{
    /// <summary>The size of a screen, in pixels.</summary>
    private const int CameraScreen = 256;

    /// <summary>The height of the view, in pixels.</summary>
    private const int CameraViewHeight = 224;

    /// <summary>The size of a block, in pixels.</summary>
    private const int CameraBlock = 16;

    /// <summary>The kind of a camera zone, as a room's file names it.</summary>
    internal const string CameraZoneKind = "camera_zone";

    /// <summary>The kind of a trigger, as a room's file names it.</summary>
    internal const string CameraTriggerKind = "trigger";

    /// <summary>The way each run of extension blocks goes on from a trigger's block.</summary>
    private static readonly IReadOnlyDictionary<ScrollExtension, (int X, int Y)> CameraRuns = new Dictionary<ScrollExtension, (int X, int Y)>
    {
        [ScrollExtensionDefinitions.Rightwards] = (1, 0),
        [ScrollExtensionDefinitions.Leftwards] = (-1, 0),
        [ScrollExtensionDefinitions.Downwards] = (0, 1),
        [ScrollExtensionDefinitions.Upwards] = (0, -1),
    };

    /// <summary>The three states, in the order of the engine's ScreenScroll, by which a room's file numbers a screen's.</summary>
    internal static readonly IReadOnlyList<RoomScrollState> CameraStates = [RoomScrollState.Closed, RoomScrollState.Open, RoomScrollState.OpenAlignedToTop];

    /// <summary>The word a zone is told for each state.</summary>
    internal static readonly IReadOnlyDictionary<RoomScrollState, string> CameraWords = new Dictionary<RoomScrollState, string>
    {
        [RoomScrollState.Closed] = "close",
        [RoomScrollState.Open] = "open_fully",
        [RoomScrollState.OpenAlignedToTop] = "open_to_top",
    };

    /// <summary>
    /// The camera zones of one version of a room and the scroll triggers that tell them (<see cref="Placed"/>), with which zone
    /// each trigger tells (<see cref="Links"/>), as its "target".
    /// </summary>
    /// <param name="Placed">What is placed, in order.</param>
    /// <param name="Links">Each trigger, with the zone it tells.</param>
    internal sealed record CameraPlaced(List<Placed> Placed, List<(Placed Trigger, Placed Zone)> Links);

    /// <summary>A state as a room's file writes it: a camera zone's "opens_to".</summary>
    /// <param name="state">The state.</param>
    internal static string CameraStateWritten(RoomScrollState state) => state switch
    {
        RoomScrollState.Closed => "closed",
        RoomScrollState.Open => "open",
        RoomScrollState.OpenAlignedToTop => "open_aligned_to_top",
        _ => throw new InvalidDataException($"A screen is in a state the camera does not know: {state}"),
    };

    /// <summary>The camera zones and scroll triggers of one version of a room.</summary>
    /// <param name="room">The room.</param>
    /// <param name="state">The version, whose scroll layout and object population are read.</param>
    /// <param name="entryPoints">Each entry point of the room, with the old door setup applied on coming in by it.</param>
    internal static CameraPlaced PlaceCamera(RoomDefinition room, RoomStateSettings state, IReadOnlyList<(string EntryPoint, DoorSetup Setup)> entryPoints)
    {
        var placed = new List<Placed>();
        var links = new List<(Placed Trigger, Placed Zone)>();
        int width = room.Size.X;
        Dictionary<(int X, int Y), RoomScrollState> initial = InitialScreens(room, state);

        // Every change this version can make: (where it is made from, the screens it sets).
        var regions = new List<((int Left, int Top, int Across, int Down) Area, IReadOnlyList<ScreenScrollChange> Change)>();
        RoomObjectPlacement[] placements = state.ObjectPopulation.Placements.ToArray();
        for (int index = 0; index < placements.Length; index++)
        {
            if (placements[index].Setup is not ScrollTriggerSetup trigger)
                continue;
            IReadOnlyList<ScreenScrollChange> change = ScreensChangedBy(trigger.Change);

            // The old lists spread in a trigger that reaches over runs of extension blocks (ScrollTriggerPlacements.Reaching):
            // in Core it is the trigger's placement followed by one placement for each extension block, a run's blocks
            // together. A trigger followed by none is a trigger alone.
            var runs = new List<(ScrollExtension Extension, int Count)>();
            for (int next = index + 1; next < placements.Length && placements[next].Setup is ScrollExtensionSetup extension; next++)
            {
                if (runs.Count > 0 && runs[^1].Extension == extension.Extension)
                    runs[^1] = (extension.Extension, runs[^1].Count + 1);
                else
                    runs.Add((extension.Extension, 1));
            }

            // The trigger's own block, joined to its first run where that is straight on from it; then each further run,
            // which may turn a corner, as a region of its own.
            (int X, int Y) at = (placements[index].Block.X, placements[index].Block.Y);
            bool first = true;
            foreach ((ScrollExtension extension, int count) in runs)
            {
                (int X, int Y) way = CameraRuns[extension];
                (int X, int Y) start = first ? at : (at.X + way.X, at.Y + way.Y);
                (int X, int Y) end = (at.X + way.X * count, at.Y + way.Y * count);
                regions.Add(((Math.Min(start.X, end.X), Math.Min(start.Y, end.Y),
                    Math.Abs(end.X - start.X) + 1, Math.Abs(end.Y - start.Y) + 1), change));
                (at, first) = (end, false);
            }

            if (first)
                regions.Add(((at.X, at.Y, 1, 1), change));
        }

        List<(string Point, IReadOnlyList<ScreenScrollChange> Change)> arrivals =
            [.. entryPoints.Select(entry => (entry.EntryPoint, entry.Setup.ScreenChanges))];
        List<IReadOnlyList<ScreenScrollChange>> changesMade = [.. regions.Select(region => region.Change), .. arrivals.Select(arrival => arrival.Change)];

        // A zone is made for each screen something can tell: one closed to begin with, which something must open, and one a
        // change names, within the room's columns.
        RoomScrollState FirstOpen((int X, int Y) screen)
        {
            IEnumerable<RoomScrollState> states = [initial.GetValueOrDefault(screen, RoomScrollState.Closed),
                .. changesMade.SelectMany(change => change).Where(made => (made.Screen.X, made.Screen.Y) == screen).Select(made => made.State)];
            foreach (RoomScrollState found in states)
            {
                if (found != RoomScrollState.Closed)
                    return found;
            }

            return RoomScrollState.Open;
        }

        var named = new HashSet<(int X, int Y)>(initial.Where(screen => screen.Value == RoomScrollState.Closed).Select(screen => screen.Key));
        foreach (IReadOnlyList<ScreenScrollChange> change in changesMade)
        {
            foreach (ScreenScrollChange made in change)
            {
                if (made.Screen.X < width)
                    named.Add((made.Screen.X, made.Screen.Y));
            }
        }

        var zones = new Dictionary<(int X, int Y), Placed>();
        foreach ((int x, int y) in named.OrderBy(screen => screen.Y).ThenBy(screen => screen.X))
        {
            RoomScrollState opensTo = FirstOpen((x, y));
            Placed zone = Placed.Kinded(CameraZoneKind, $"Screen{x}x{y}").With("opens_to", opensTo == RoomScrollState.Open ? null : CameraStateWritten(opensTo));
            zone.At = (x * CameraScreen, y * CameraScreen);
            zone.Enemy = false;
            zones[(x, y)] = zone;
            placed.Add(zone);
        }

        void Tell(IReadOnlyList<ScreenScrollChange> change, Func<string, Placed> make)
        {
            foreach (ScreenScrollChange made in change)
            {
                // A change may name a screen outside the room's columns, which the old code refuses too.
                if (!zones.TryGetValue((made.Screen.X, made.Screen.Y), out Placed? zone))
                    continue;
                Placed told = make(CameraWords[made.State]);
                placed.Add(told);
                links.Add((told, zone));
            }
        }

        foreach (((int left, int top, int across, int down), IReadOnlyList<ScreenScrollChange> change) in regions)
        {
            Tell(change, what =>
            {
                // A trigger a block wide and tall is the trigger's own size, which is not written.
                bool oneBlock = across == 1 && down == 1;
                Placed scroll = Placed.Kinded(CameraTriggerKind, "Scroll")
                    .With("size", oneBlock ? null : RoomJson.Numbers(across * CameraBlock, down * CameraBlock))
                    .With("what", what)
                    .With("while_touched", true)
                    .With("acts_by_room_object", true);
                scroll.At = (left * CameraBlock, top * CameraBlock);
                scroll.Enemy = false;
                return scroll;
            });
        }

        foreach ((string point, IReadOnlyList<ScreenScrollChange> change) in arrivals)
        {
            Tell(change, what =>
            {
                Placed arriving = Placed.Kinded(CameraTriggerKind, "Arriving").With("at_entry", point).With("what", what);
                arriving.At = (0, 0);
                arriving.Enemy = false;
                return arriving;
            });
        }

        return new(placed, links);
    }

    /// <summary>Every screen's state for a room's version, row by row, and the layout's name when it is an explicit table.</summary>
    /// <param name="room">The room.</param>
    /// <param name="state">The version, whose scroll layout is read.</param>
    /// <returns>Each screen's state, by the engine's number for it (<see cref="CameraStates"/>); and the layout's name, or null for an implicit one.</returns>
    internal static (List<object> Screens, string? Layout) ScreensOf(RoomDefinition room, RoomStateSettings state)
    {
        (List<object> screens, string? layout) = LaidScreensOf(room, state);
        if (state.SetupBehavior.Name == "SpawnShaktoolController")
        {
            // Shaktool's room, until its path is cleared, is set up with its first screen open, held to its top, and every other
            // screen of the room closed (ShaktoolObjects.SpawnShaktoolRoomController).
            screens = [CameraStateNumber(RoomScrollState.OpenAlignedToTop), .. Enumerable.Repeat((object)CameraStateNumber(RoomScrollState.Closed), screens.Count - 1)];
        }

        return (screens, layout);
    }

    private static (List<object> Screens, string? Layout) LaidScreensOf(RoomDefinition room, RoomStateSettings state)
    {
        int width = room.Size.X, height = room.Size.Y;
        switch (state.Scroll)
        {
            case RoomScrollDefinition.ImplicitLayout layout:
            {
                var screens = new List<object>();
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                        screens.Add(CameraStateNumber(y == height - 1 ? layout.BottomRow : RoomScrollState.Open));
                }

                return (screens, null);
            }

            case RoomScrollDefinition.ExplicitLayout layout:
                if (layout.Cells.Count != width * height)
                    throw new InvalidDataException($"The scroll layout {layout.Name} has {layout.Cells.Count} screens; the room {room.Name} has {width * height}.");
                return ([.. layout.Cells.Select(cell => (object)CameraStateNumber(cell))], layout.Name);
            default:
                throw new InvalidDataException($"The scroll layout {state.Scroll.Name} of {room.Name} is of a kind the camera does not know.");
        }
    }

    /// <summary>A state by the engine's number for it (<see cref="CameraStates"/>).</summary>
    /// <param name="state">The state.</param>
    private static int CameraStateNumber(RoomScrollState state)
    {
        for (int number = 0; number < CameraStates.Count; number++)
        {
            if (CameraStates[number] == state)
                return number;
        }

        throw new InvalidDataException($"A screen is in a state the camera does not know: {state}");
    }

    /// <summary>The state each screen of a room's version has as the room is set up, by its column and row.</summary>
    /// <param name="room">The room.</param>
    /// <param name="state">The version, whose scroll layout is read.</param>
    private static Dictionary<(int X, int Y), RoomScrollState> InitialScreens(RoomDefinition room, RoomStateSettings state)
    {
        int width = room.Size.X, height = room.Size.Y;
        var initial = new Dictionary<(int X, int Y), RoomScrollState>();
        switch (state.Scroll)
        {
            case RoomScrollDefinition.ImplicitLayout layout:
                // An implicit layout: every screen open, the bottom row perhaps kept from its bottom rows.
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                        initial[(x, y)] = y == height - 1 ? layout.BottomRow : RoomScrollState.Open;
                }

                return initial;
            case RoomScrollDefinition.ExplicitLayout layout:
                if (layout.Cells.Count != width * height)
                    throw new InvalidDataException($"The scroll layout {layout.Name} has {layout.Cells.Count} screens; the room {room.Name} has {width * height}.");
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                        initial[(x, y)] = layout.Cells[y * width + x];
                }

                return initial;
            default:
                throw new InvalidDataException($"The scroll layout {state.Scroll.Name} of {room.Name} is of a kind the camera does not know.");
        }
    }

    /// <summary>The screens a change a scroll trigger makes sets, and the state it gives each.</summary>
    /// <param name="change">The change.</param>
    private static IReadOnlyList<ScreenScrollChange> ScreensChangedBy(RoomScrollChange change) =>
        RoomObjectScrollChangeDefinitions.Changes[change];
}
