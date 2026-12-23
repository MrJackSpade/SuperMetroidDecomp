using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The sets of graphics in which a thing drawn with a room's own blocks can be asked for (#5514, #5515), read from the
/// rooms: every set a room that places it is drawn with, in any of the room's states, or for a station in the states that
/// place it alone (<see cref="SetsWhilePlacing"/>). Its pictures are written for those alone, so a room that comes to place
/// one has its pictures written with it.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The grey caps that the project's own rooms hold and the cartridge's do not: a randomizer game makes these doors
    /// grey (#5007). The first has no other of its colour facing its way in its set of graphics.
    /// </summary>
    private static readonly (RoomDefinition Room, ColoredDoorOrientation Way)[] GreyInRandomizerGames =
        [(RoomDefinitions.SporeSpawn, ColoredDoorOrientation.Up), (RoomDefinitions.MetalPirates, ColoredDoorOrientation.Left)];

    /// <summary>What <see cref="SetsWithCap"/> has found, by whether it is of the grey caps alone and by the way they face.</summary>
    private readonly Dictionary<(bool Grey, ColoredDoorOrientation Way), PlacedSets> _capSets = [];

    /// <summary>
    /// The sets of graphics of the rooms with a door's cap that faces <paramref name="way"/>: one the room places, one its
    /// level holds, or one that closes behind Samus as she comes in. A cap of any colour comes back blue once opened, and a
    /// randomizer game deals any capped door any of the colours but grey (#4956), so each of those is needed wherever any
    /// cap stands. A grey one is needed only where a grey one stands: a randomizer game deals none, and keeps those.
    /// </summary>
    /// <param name="way">The way the cap faces.</param>
    /// <param name="grey">Whether only the grey caps count.</param>
    private PlacedSets SetsWithCap(ColoredDoorOrientation way, bool grey = false)
    {
        if (_capSets.TryGetValue((grey, way), out PlacedSets? found))
            return found;
        HashSet<RoomDefinition> closing = [.. DoorDefinitions.Definitions
            .Where(door => door.Orientation.Closing == DoorClosingBehavior.BlueDoorCloses && door.Orientation.Direction.ToString() == way.ToString())
            .Select(door => door.DestinationRoom)];
        PlacedSets sets = grey
            ? SetsOfRooms($"a grey door's cap facing {way}", (room, state) => GreyInRandomizerGames.Contains((room, way))
                || Places(state, setup => setup is GreyDoorSetup { Door.Orientation: var facing } && facing == way))
            : SetsOfRooms($"a door's cap facing {way}", (room, state) => closing.Contains(room)
                || GreyInRandomizerGames.Contains((room, way))
                || Layouts.BlueCapsOf(room, state).Any(cap => cap.Way == way)
                || Places(state, setup => setup switch
                {
                    GreyDoorSetup door => door.Door.Orientation == way,
                    ColoredDoorSetup door => door.Door.Orientation == way,
                    EyeDoorEyeSetup eye => EyeDoorDraws.BlueCapFacing(eye.Orientation) == way,
                    _ => false,
                }));
        return _capSets[(grey, way)] = sets;
    }

    /// <summary>The sets of graphics of the rooms that place <paramref name="thing"/>.</summary>
    /// <param name="thing">What it is, for the errors, as "a gate".</param>
    /// <param name="isOne">Told what a room places; true for the thing.</param>
    /// <exception cref="InvalidDataException">No room places it.</exception>
    private static PlacedSets SetsPlacing(string thing, Func<RoomObjectPlacementSetup, bool> isOne) =>
        SetsOfRooms(thing, (_, state) => Places(state, isOne));

    /// <summary>
    /// The sets of graphics that rooms are drawn with in the states that place <paramref name="thing"/>, and not in their
    /// others: for a thing the room's file too places in those states alone, as the Wrecked Ship's stations, which are there
    /// only once Phantoon is dead, when the rooms are drawn with other graphics than before (#5515).
    /// </summary>
    /// <param name="thing">What it is, for the errors, as "a save station".</param>
    /// <param name="isOne">Told what a state places; true for the thing.</param>
    /// <exception cref="InvalidDataException">No room places it.</exception>
    private static PlacedSets SetsWhilePlacing(string thing, Func<RoomObjectPlacementSetup, bool> isOne) =>
        SetsOfStates(thing, EngineLayouts.States().Where(placed => Places(placed.State, isOne)));

    /// <summary>Whether a state of a room places what <paramref name="isOne"/> picks.</summary>
    /// <param name="state">The state, whose room objects are gone through.</param>
    /// <param name="isOne">Told what each placement places.</param>
    private static bool Places(RoomStateSettings state, Func<RoomObjectPlacementSetup, bool> isOne) =>
        state.ObjectPopulation.Placements.ToArray().Any(placement => isOne(placement.Setup));

    /// <summary>
    /// The sets of graphics that every room with a state <paramref name="holds"/> picks is drawn with, in any of its
    /// states: what a room holds in one state its file may hold in another.
    /// </summary>
    /// <param name="thing">What the rooms hold, for the errors.</param>
    /// <param name="holds">Told each room and state; true for one that holds it.</param>
    /// <exception cref="InvalidDataException">No room holds it.</exception>
    private static PlacedSets SetsOfRooms(string thing, Func<RoomDefinition, RoomStateSettings, bool> holds)
    {
        (RoomDefinition Room, RoomStateSettings State)[] states = [.. EngineLayouts.States()];
        HashSet<RoomDefinition> rooms = [.. states.Where(placed => holds(placed.Room, placed.State)).Select(placed => placed.Room)];
        return SetsOfStates(thing, states.Where(placed => rooms.Contains(placed.Room)));
    }

    /// <summary>The sets of graphics that <paramref name="states"/> are drawn with, each with the first room of them that is drawn with it.</summary>
    /// <param name="thing">What the rooms hold, for the errors.</param>
    /// <param name="states">The states, each with its room.</param>
    /// <exception cref="InvalidDataException">There is no state.</exception>
    private static PlacedSets SetsOfStates(string thing, IEnumerable<(RoomDefinition Room, RoomStateSettings State)> states)
    {
        var sets = new Dictionary<string, RoomDefinition>(StringComparer.Ordinal);
        foreach ((RoomDefinition room, RoomStateSettings state) in states)
            sets.TryAdd(state.GraphicsSet.ToString(), room);
        return sets.Count > 0 ? new PlacedSets(thing, sets)
            : throw new InvalidDataException($"No room has {thing}, so there is no set of graphics to write its pictures for.");
    }
}
