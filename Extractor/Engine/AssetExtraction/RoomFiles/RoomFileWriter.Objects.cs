using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

// How each room object the old code places becomes something placed in a Godot room.
//
// The old code places its room objects on blocks. Each becomes a thing placed where its block's top-left corner is; the
// thing's definition says where its parts lie from there. An item is the exception: an item stands on its middle.
//
// A door's cap is not always in the old code's lists. A blue cap is part of the old level's blocks, and the lists name
// only the caps that are something else: coloured, grey, or guarded by an eye. Here every cap is a barrier, so a room
// gets a blue cap for each door that closes behind Samus, unless its list puts another cap on the same block.
internal sealed partial class RoomFileWriter
{
    /// <summary>The size of a block, in pixels.</summary>
    private const int ObjectBlock = 16;

    /// <summary>Every place an item lies, by the name it is remembered taken under: the room files' maker lists them for the game.</summary>
    internal static readonly HashSet<string> ItemLocations = new(StringComparer.Ordinal);

    /// <summary>What an open barrier does, for a switch: it is shut again at once (<c>ComesBackWhen.AtOnce</c>).</summary>
    internal const string ComesBackAtOnce = "at_once";

    /// <summary>How a barrier that was opened and remembered is set up afterwards: as a plain one any hit opens.</summary>
    internal const string RememberedPlain = "plain";

    /// <summary>
    /// Each station the old code's access rules name: its definition's name, and how far to the left and right of its block its
    /// arms are, in blocks. Samus uses it by running against an arm.
    /// </summary>
    internal static readonly IReadOnlyDictionary<StationKind, (string Definition, int Left, int Right)> Stations =
        new Dictionary<StationKind, (string, int, int)>
        {
            [StationKind.Map] = ("map_station", -2, 1),
            [StationKind.Energy] = ("energy_station", -1, 1),
            [StationKind.Missile] = ("missile_station", -1, 1),
        };

    /// <summary>
    /// The rooms whose grey door, shut behind Samus for good on the cartridge, is left a plain door: they lie on the way back
    /// from the last save room, before Mother Brain, to the rest of the planet, and shut for good they lock a game saved
    /// there in Tourian (the owner's, 2026-12-03, #4420).
    /// </summary>
    internal static readonly HashSet<string> OpenWayBack = new(StringComparer.Ordinal) { "BigBoy", "DustTorizo" };

    /// <summary>
    /// The rooms whose grey door, shut behind Samus for good on the cartridge, is a plain door in a randomizer game, as Map
    /// Rando's patches leave it and the randomizer's logic counts on: the Pit Room's while Zebes is asleep (#4954).
    /// </summary>
    internal static readonly HashSet<string> PlainInARandomizerGame = new(StringComparer.Ordinal) { "Pit" };

    /// <summary>The fact no game but a randomizer's records, as it begins (StoryEvents.AllItemsSpawn).</summary>
    internal const string RandomizerGameFact = "all_items_spawn";

    /// <summary>
    /// The rooms whose grey doors stand open in a randomizer game until the fight in them begins, the boss first hurt or an
    /// item of the room taken, as Map Rando's do (its gray_doors.asm and patch.rs's keep_gray_door_room_names, #5007): Samus
    /// may come to a boss by any door, with nothing to beat it by, and walks out again. The cartridge's shut behind her.
    /// </summary>
    internal static readonly HashSet<string> OpenUntilTheFight = new(StringComparer.Ordinal)
    {
        "BombTorizo", "Kraid", "Phantoon", "Draygon", "Ridley", "GoldenTorizo", "Botwoon", "SporeSpawn",
        "Crocomire", "MiniKraid", "Plasma", "MetalPirates", "Pit",
    };

    /// <summary>
    /// The rooms with a door that is grey in a randomizer game where the cartridge's is not, as Map Rando's patches make it,
    /// with the way its cap faces and what opens it (#5007): Spore Spawn's lower one, green on the cartridge, and the Metal
    /// Pirates' to the Wasteland, blue on it. Either of the Metal Pirates' two opened, both are plain from then on.
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, (ColoredDoorOrientation Way, GreyDoorCondition Condition)> GreyInARandomizerGame =
        new Dictionary<string, (ColoredDoorOrientation, GreyDoorCondition)>(StringComparer.Ordinal)
        {
            ["SporeSpawn"] = (ColoredDoorOrientation.Up, GreyDoorCondition.AreaMiniBossDefeated),
            ["MetalPirates"] = (ColoredDoorOrientation.Left, GreyDoorCondition.EnemyDeathQuota),
        };

    /// <summary>The rooms of the pirates a randomizer's objectives ask to have killed (PIRATES, as Map Rando's).</summary>
    internal static readonly HashSet<string> PiratesRooms = new(StringComparer.Ordinal) { "Pit", "MiniKraid", "Plasma", "MetalPirates" };

    /// <summary>
    /// What the old code places that is not a thing here: storage it kept for a room, and platforms that are part of the
    /// room's blocks in the new layouts.
    /// </summary>
    internal static readonly HashSet<Type> NotThings =
    [
        typeof(EscapeRoomHeldPlaceSetup), typeof(WreckedShipAtticHeldPlaceSetup), typeof(ElevatorPlatformSetup), typeof(MotherBrainEscapeRoomGateSetup),
    ];

    /// <summary>The colours of a gate's switch, in the order the gate numbers them.</summary>
    internal static readonly string[] GateColours = ["blue", "red", "green", "yellow"];

    /// <summary>The name the Tourian statue hall's sequence is placed under (sequences.STATUE_HALL).</summary>
    private const string ObjectsStatueHall = "StatueHall";

    /// <summary>
    /// What the room objects of one version of a room place (<see cref="Placed"/>), the blocks of the caps the level's own blocks
    /// hold (<see cref="LevelCaps"/>), what tells what (<see cref="Tells"/>), and the Speed Booster's item whose pickup sets the
    /// room's liquid rising, where the room has one (<see cref="RaisesLiquid"/>).
    /// </summary>
    /// <param name="Placed">What is placed, in order.</param>
    /// <param name="LevelCaps">The blocks of every blue cap the level's blocks hold.</param>
    /// <param name="Tells">Each thing that tells another, with which setting lists whom it tells.</param>
    /// <param name="RaisesLiquid">The item whose pickup sets the room's liquid rising; null where there is none.</param>
    internal sealed record ObjectsPlaced(List<Placed> Placed, HashSet<(int X, int Y)> LevelCaps, List<(Placed Teller, string Name, object Told)> Tells, Placed? RaisesLiquid);

    /// <summary>The patch of the room's terrain a cannon of Draygon's chamber applies as it breaks, as the extractor names it.</summary>
    /// <param name="which">The cannon, by the old code's name (UpperLeft).</param>
    internal static string DraygonCannonBrokenPatch(string which) => $"draygon_cannon_{RoomJson.Snake(which)}_broken";

    /// <summary>The pixel of a block's top-left corner.</summary>
    /// <param name="x">The block's column.</param>
    /// <param name="y">The block's row.</param>
    internal static (int X, int Y) Corner(int x, int y) => (x * ObjectBlock, y * ObjectBlock);

    /// <summary>The room objects of one version of a room.</summary>
    /// <param name="context">What may be asked of the room.</param>
    /// <param name="state">The version, whose object population is placed.</param>
    /// <param name="doorsIn">The doors that lead into the room.</param>
    /// <param name="caps">Every blue cap the version's level holds.</param>
    internal static ObjectsPlaced PlaceObjects(RoomContext context, RoomStateSettings state, IReadOnlyList<DoorDefinition> doorsIn, IReadOnlyList<BlueCapData> caps)
    {
        var objects = new ObjectPlacing(context, state.ObjectPopulation.Placements.ToArray(), doorsIn, caps);
        return new(objects.Things, objects.LevelCaps, objects.Tells, objects.RaisesLiquid);
    }

    /// <summary>A door's cap: of a colour, facing a way, on a block, with what else it is set up with.</summary>
    /// <param name="block">The block, by column and row.</param>
    /// <param name="colour">Its colour, in lower case.</param>
    /// <param name="way">The way it faces, in lower case.</param>
    /// <param name="settings">What else it is set up with; null for nothing.</param>
    private static Placed CapOf((int X, int Y) block, string colour, string way, RoomFields? settings = null)
    {
        Placed cap = Placed.Of($"objects/door_cap_{colour}_{way.ToLowerInvariant()}.json", char.ToUpperInvariant(colour[0]) + colour[1..].ToLowerInvariant() + "Cap");
        cap.At = Corner(block.X, block.Y);
        cap.Enemy = false;
        if (settings is not null)
        {
            foreach ((string key, object value) in settings.Members)
                cap.Settings[key] = value;
        }

        return cap;
    }

    /// <summary>
    /// What a lock that stays open says of its barrier: the name it is remembered by, and that it is plain from then on. The old
    /// code's lists say which locks stay open, unless <paramref name="staysOpen"/> says this one does whatever they say.
    /// </summary>
    /// <param name="door">The lock.</param>
    /// <param name="staysOpen">Whether it stays open whatever the lists say.</param>
    private static RoomFields RememberedOf(DoorLock door, bool staysOpen = false)
    {
        if (!staysOpen && door.Persistence != DoorOpeningPersistence.Persistent)
            return new();
        return new() { ["remembered_as"] = RoomJson.Snake(door.Door.Name), ["remembered"] = RememberedPlain };
    }

    /// <summary>The room objects of one version of a room, as they are placed.</summary>
    private sealed class ObjectPlacing
    {
        private readonly RoomContext _context;

        /// <summary>
        /// A gate's waits, in updates: from the one it opens on to the one its column has risen out of sight, four blocks at a
        /// pixel an update; and from the one it starts to shut on to the one its column starts down, the open gate's wait.
        /// </summary>
        private const int GateRiseUpdates = 64;
        private const int GateLowerDelay = 16;

        // The caps of the room by their blocks, in the order they were put there; each with what stands with it.
        private readonly OrderedDictionary<(int X, int Y), List<Placed>> _caps = [];

        public ObjectPlacing(RoomContext context, IReadOnlyList<RoomObjectPlacement> placements, IReadOnlyList<DoorDefinition> doorsIn, IReadOnlyList<BlueCapData> blueCaps)
        {
            _context = context;

            // Every blue cap the level's blocks hold is shut as the room is set up, whether or not anything comes in
            // through its door: the asset extractor leaves its blocks the open doorway and lists it (#4507).
            LevelCaps = [.. blueCaps.Select(cap => (cap.X, cap.Y))];
            foreach (BlueCapData cap in blueCaps)
            {
                Placed placed = CapOf((cap.X, cap.Y), "blue", cap.Way);
                if (cap.Unseen)
                    placed.Settings["drawn_nowhere"] = true;
                _caps[(cap.X, cap.Y)] = [placed];
            }
            foreach (DoorDefinition door in doorsIn)
            {
                if (door.Orientation.Closing == DoorClosingBehavior.BlueDoorCloses && door.RoomObjectBlock is { } block
                    && !_caps.ContainsKey((block.X, block.Y)))
                {
                    _caps[(block.X, block.Y)] = [CapOf((block.X, block.Y), "blue", door.Orientation.Direction.ToString())];
                }
            }

            var gates = new Dictionary<(int X, int Y), Placed>();
            foreach (RoomObjectPlacement placement in placements)
            {
                if (placement.Setup is DownwardGateSetup)
                {
                    Placed gate = Placed.Of("objects/gate.json", "Gate");
                    gate.At = Corner(placement.Block.X, placement.Block.Y);
                    gate.Enemy = false;
                    gate.Settings["rise_updates"] = GateRiseUpdates;
                    gate.Settings["lower_delay"] = GateLowerDelay;
                    gates[(placement.Block.X, placement.Block.Y)] = gate;
                    Things.Add(gate);
                }
            }

            foreach (RoomObjectPlacement placement in placements)
            {
                // A run of placements a scroll trigger reaches over is the room's scroll triggers, which are placed with its
                // camera zones; the old lists spread them in from elsewhere. Each extension block of a run is a placement of
                // its own in Core, as the old lists' spread placements were, and is passed over with its trigger.
                RoomObjectPlacementSetup setup = placement.Setup;
                if (NotThings.Contains(setup.GetType()) || setup is DownwardGateSetup or ScrollTriggerSetup or ScrollExtensionSetup)
                    continue;
                (int X, int Y) at = (placement.Block.X, placement.Block.Y);
                switch (setup)
                {
                    case ColoredDoorSetup door:
                        ColoredDoor(at, door);
                        break;
                    case GreyDoorSetup door:
                        GreyDoor(at, door);
                        break;
                    case EyeDoorPartSetup:
                        EyeDoorPart();
                        break;
                    case EyeDoorEyeSetup eye:
                        EyeDoorEye(at, eye);
                        break;
                    case CollectibleSetup item:
                        Collectible(at, item);
                        break;
                    case SaveStationSetup station:
                        SaveStation(at, station);
                        break;
                    case AccessStationSetup station:
                        AccessStation(at, station);
                        break;
                    case DownwardGateShotBlockSetup shotBlock:
                        DownwardGateShotBlock(at, shotBlock, gates);
                        break;
                    case BombTorizoHandSetup:
                        BombTorizoHand(at);
                        break;
                    case NoobTubeSetup:
                        NoobTube(at);
                        break;
                    case DraygonWallCannonSetup cannon:
                        DraygonWallCannon(at, cannon);
                        break;
                    case MotherBrainGlassSetup:
                        MotherBrainGlass(at);
                        break;
                    case SpeedBoosterEscapeSetup:
                        SpeedBoosterEscape();
                        break;
                    case MetroidRoomClearanceSetup clearance:
                        MetroidRoomClearance(clearance);
                        break;
                    default:
                        string kind = setup.GetType().Name;
                        context.Unplaced[kind] = context.Unplaced.GetValueOrDefault(kind) + 1;
                        break;
                }
            }

            foreach (List<Placed> placed in _caps.Values)
                Things.AddRange(placed);
            GreyInARandomizerGameDoor();
        }

        /// <summary>What is placed, in order.</summary>
        public List<Placed> Things { get; } = [];

        /// <summary>Each thing that tells another, with which setting lists whom it tells.</summary>
        public List<(Placed Teller, string Name, object Told)> Tells { get; } = [];

        /// <summary>The item whose pickup sets the room's liquid rising, where the room has one.</summary>
        public Placed? RaisesLiquid { get; private set; }

        /// <summary>The blocks of every blue cap the level's blocks hold.</summary>
        public HashSet<(int X, int Y)> LevelCaps { get; }

        /// <summary>Puts up the grey cap a randomizer game has at a door of the room in place of the cartridge's.</summary>
        private void GreyInARandomizerGameDoor()
        {
            if (!GreyInARandomizerGame.TryGetValue(_context.Room.Name, out (ColoredDoorOrientation Way, GreyDoorCondition Condition) door))
                return;
            string way = door.Way.ToString().ToLowerInvariant();
            string name = $"{RoomJson.Snake(_context.Room.Name)}_grey_door_facing_{way}";
            Placed own = Things.Single(placed => placed.Definition is { } definition
                && definition.StartsWith("objects/door_cap_", StringComparison.Ordinal) && definition.EndsWith($"_{way}.json", StringComparison.Ordinal));
            RoomFields opens = OpenedBy(door.Condition);
            (int X, int Y) block = (own.At!.Value.X / ObjectBlock, own.At.Value.Y / ObjectBlock);
            var settings = new RoomFields { ["held_shut_by"] = opens, ["remembered_as"] = name, ["remembered"] = RememberedPlain };
            foreach ((string key, object value) in OpenUntilTheFightOf(door.Condition, opens, door.Way).Members)
                settings[key] = value;
            Placed grey = CapOf(block, "grey", way, settings);
            grey.OnlyWhen = RoomJson.Fact(RandomizerGameFact);
            own.OnlyWhen = RoomJson.None([RoomJson.Fact(RandomizerGameFact)]);
            Things.Insert(Things.IndexOf(own) + 1, grey);
            foreach (Placed other in Things)
            {
                if (other != grey && other.Definition is { } definition && definition.Contains("_grey_", StringComparison.Ordinal) && other.Settings.Has("remembered_as"))
                {
                    grey.Settings["plain_once"] = other.Settings["remembered_as"]!;
                    other.Settings["plain_once"] = grey.Settings["remembered_as"]!;
                }
            }
        }

        /// <summary>What opens a grey door its room's boss, or its enemies, hold shut.</summary>
        /// <param name="condition">The door's condition.</param>
        private RoomFields OpenedBy(GreyDoorCondition condition)
        {
            if (condition == GreyDoorCondition.EnemyDeathQuota)
                return RoomJson.Killed(_context.Quota);
            return RoomJson.Fact(_context.Boss(BossOf(condition)) + "_defeated");
        }

        /// <summary>The boss a condition names: AreaBossDefeated names the area boss (AreaBoss).</summary>
        /// <param name="condition">The condition.</param>
        private static string BossOf(GreyDoorCondition condition)
        {
            string name = condition.ToString();
            return name[..^"Defeated".Length];
        }

        /// <summary>
        /// What holds a grey cap of the room open in a randomizer game until the fight begins: none of the boss hurt, an item
        /// of the room taken, and what opens it come about. One in a wall then waits for Samus to be clear of it, as Map
        /// Rando's do.
        /// </summary>
        /// <param name="condition">The condition that opens the cap.</param>
        /// <param name="opens">What opens it.</param>
        /// <param name="way">The way the cap faces.</param>
        private RoomFields OpenUntilTheFightOf(GreyDoorCondition condition, RoomFields opens, ColoredDoorOrientation way)
        {
            if (!OpenUntilTheFight.Contains(_context.Room.Name))
                return new();
            List<RoomFields> begun = [RoomJson.ItemTaken(), opens.Copy()];
            if (condition is GreyDoorCondition.AreaBossDefeated or GreyDoorCondition.AreaMiniBossDefeated)
                begun.Add(RoomJson.Hurt(RoomJson.Camel(_context.Boss(BossOf(condition)))));
            else if (condition == GreyDoorCondition.AreaTorizoDefeated && _context.Room.Name == "GoldenTorizo")
                begun.Add(RoomJson.Hurt("GoldenTorizo"));
            var held = new RoomFields { ["held_open_by"] = RoomJson.All([RoomJson.Fact(RandomizerGameFact), RoomJson.None(begun)]) };
            if (way is ColoredDoorOrientation.Left or ColoredDoorOrientation.Right)
                held["shuts_once_clear"] = true;
            return held;
        }

        /// <summary>
        /// Places a cap the room's own list names, with whatever stands with it.
        /// </summary>
        /// <remarks>
        /// It takes its turn where the list has it among the room's objects, as the old room updates them in the order it
        /// places them: a cap listed before an item has had its turn when the item is taken. It stands in place of the blue
        /// cap its door would otherwise close with, which like every such cap comes after the room's own.
        /// </remarks>
        /// <param name="block">The cap's block.</param>
        /// <param name="things">The cap and what stands with it.</param>
        private void PlaceCap((int X, int Y) block, IEnumerable<Placed> things)
        {
            _caps.Remove(block);
            Things.AddRange(things);
        }

        private void ColoredDoor((int X, int Y) block, ColoredDoorSetup setup)
        {
            string colour = setup.Door.Color.ToString().ToLowerInvariant();
            PlaceCap(block, [CapOf(block, colour, setup.Door.Orientation.ToString(), RememberedOf(setup.LockedBy))]);
        }

        private void GreyDoor((int X, int Y) block, GreyDoorSetup setup)
        {
            GreyDoorCondition condition = setup.Opening.Condition;
            ColoredDoorOrientation way = setup.Door.Orientation;
            DoorLock door = setup.Opening.Door;
            List<Placed> extra = [];
            bool staysOpen = false;
            RoomFields opens;
            switch (condition)
            {
                case GreyDoorCondition.AreaBossDefeated or GreyDoorCondition.AreaMiniBossDefeated or GreyDoorCondition.AreaTorizoDefeated:
                    opens = OpenedBy(condition);
                    break;
                case GreyDoorCondition.EnemyDeathQuota:
                {
                    opens = OpenedBy(condition);

                    // Killing a room's guard also wakes Zebes; in the rooms of the pirates a randomizer's objectives ask to have
                    // killed, it records the room cleared too.
                    List<string> records = ["zebes_awake"];
                    if (PiratesRooms.Contains(_context.Room.Name))
                        records.Add(RoomJson.Snake(_context.Room.Name) + "_cleared");
                    Placed wakes = Placed.Kinded("room_watch", "ZebesWakes")
                        .With("starts_when", RoomJson.Always())
                        .With("until", opens.Copy())
                        .With("records", RoomJson.Texts(records));
                    wakes.Enemy = false;
                    extra.Add(wakes);
                    break;
                }

                case GreyDoorCondition.Never:
                    if (OpenWayBack.Contains(_context.Room.Name))
                    {
                        // Its door keeps the blue cap it would otherwise close with.
                        return;
                    }

                    opens = RoomJson.Never();
                    if (PlainInARandomizerGame.Contains(_context.Room.Name))
                    {
                        var shut = new RoomFields { ["held_shut_by"] = opens };
                        foreach ((string key, object value) in RememberedOf(door, staysOpen).Members)
                            shut[key] = value;
                        Placed greyCap = CapOf(block, "grey", way.ToString(), shut);
                        Placed plain = CapOf(block, "blue", way.ToString());
                        plain.OnlyWhen = RoomJson.Fact(RandomizerGameFact);
                        greyCap.OnlyWhen = RoomJson.None([RoomJson.Fact(RandomizerGameFact)]);
                        PlaceCap(block, [greyCap, plain]);
                        return;
                    }

                    break;
                case GreyDoorCondition.TourianStatueFinished:
                    // It is let go once the statue's guardians rest, whatever bosses are beaten: the hall's sequence is gone
                    // from the room then, sunk or not. Waiting for Tourian's unlocking shut in a player with bosses left.
                    opens = RoomJson.Gone(ObjectsStatueHall);

                    // The cartridge keeps this door's bit once it has been shot open, as it does a coloured door's, and it is
                    // a blue door on every visit after; the old code's lists shut it again each time the room is set up.
                    staysOpen = true;
                    break;
                case GreyDoorCondition.CrittersEscaped:
                    opens = RoomJson.Fact("animals_escaped");
                    break;
                default:
                    throw new InvalidDataException($"A grey door opens on a condition this does not know: {condition}");
            }

            var held = new RoomFields { ["held_shut_by"] = opens };
            foreach ((string key, object value) in RememberedOf(door, staysOpen).Members)
                held[key] = value;
            if (setup.Door.Closing == GreyDoorClosing.AfterBombs)
            {
                // This one does not shut behind Samus until she has the bombs: it stands open till then, and then shuts
                // and is held shut as any other is.
                // In a randomizer game it is until she has taken what Bomb Torizo holds, whatever that is.
                RoomFields randomized = OpenUntilTheFightOf(condition, opens, way);
                RoomFields own = RoomJson.None([RoomJson.Owns("bombs"), RoomJson.Fact(RandomizerGameFact)]);
                RoomFields heldOpen = (RoomFields)(randomized["held_open_by"]
                    ?? throw new InvalidDataException($"The grey door of {_context.Room.Name} that shuts after the bombs is held open by nothing in a randomizer game."));
                foreach ((string key, object value) in randomized.Members)
                    held[key] = value;
                held["held_open_by"] = RoomJson.Any([own, heldOpen]);
            }
            else if (condition is GreyDoorCondition.AreaBossDefeated or GreyDoorCondition.AreaMiniBossDefeated
                or GreyDoorCondition.AreaTorizoDefeated or GreyDoorCondition.EnemyDeathQuota)
            {
                foreach ((string key, object value) in OpenUntilTheFightOf(condition, opens, way).Members)
                    held[key] = value;
            }

            PlaceCap(block, [CapOf(block, "grey", way.ToString(), held), .. extra]);
        }

        private static void EyeDoorPart()
        {
            // The growth round an eye door is the eye's own; its topmost part lies on the cap's block.
        }

        private void EyeDoorEye((int X, int Y) block, EyeDoorEyeSetup setup)
        {
            EyeDoorOrientation way = setup.Orientation;
            string destroyed = RoomJson.Snake(setup.LockedBy.Door.Name);
            (int X, int Y) top = (block.X, block.Y - 1);

            // The cap is held shut for as long as the eye lives; with the eye gone it is an ordinary door.
            Placed eye = Placed.Of("enemies/eye_door_eye.json", "EyeDoorEye")
                .With("starts_facing", way == EyeDoorOrientation.Left ? null : "right")
                .With("destroyed_fact", destroyed)
                .With("always_active", true);
            eye.At = Corner(block.X, block.Y);
            eye.OnlyWhen = RoomJson.None([RoomJson.Fact(destroyed)]);
            PlaceCap(top, [CapOf(top, "eye", way.ToString(), new RoomFields { ["held_shut_by"] = RoomJson.Fact(destroyed) }), eye]);
        }

        private void Collectible((int X, int Y) block, CollectibleSetup setup)
        {
            string kind = setup.Item.Kind.ToString();
            string name = RoomJson.Snake(setup.Collected.Location.Name);
            bool inOrb = setup.Item.Presentation == CollectiblePresentation.ChozoOrb;
            ItemLocations.Add(name);
            Placed item = Placed.Of($"items/{RoomJson.Snake(kind)}.json", kind).With("remembered_as", name);
            item.At = (block.X * ObjectBlock + ObjectBlock / 2, block.Y * ObjectBlock + ObjectBlock / 2);
            item.Enemy = false;
            Things.Add(item);

            // The Speed Booster in its Chozo orb sets its room's lava rising as its message closes
            // (the old CollectibleObjects.Acquire: LavaRisingPlacements).
            if (setup.Item.Kind == InWorldCollectibleKind.SpeedBooster && inOrb)
                RaisesLiquid = item;

            // One held in a shell has the shell round it for as long as it has not been taken. One hidden in the wall is
            // behind a block of the room's layout.
            if (inOrb)
            {
                Placed shell = Placed.Of("objects/item_shell.json", "ItemShell");
                shell.At = Corner(block.X, block.Y);
                shell.Enemy = false;
                shell.OnlyWhen = RoomJson.None([RoomJson.Fact(name)]);
                Things.Add(shell);
            }
        }

        private void SaveStation((int X, int Y) block, SaveStationSetup setup)
        {
            // Samus stands on its pad, which is two blocks wide, with her middle within half a block of the pad's. The
            // station is that block-wide strip, three blocks up from the pad.
            Placed station = Placed.Of("objects/save_station.json", "SaveStation").With("resumes_at", "At" + setup.SavesAt.Station.Name);
            station.At = (block.X * ObjectBlock + ObjectBlock / 2, (block.Y - 3) * ObjectBlock);
            station.Enemy = false;
            Things.Add(station);
        }

        private void AccessStation((int X, int Y) block, AccessStationSetup setup)
        {
            (string definition, int left, _) = Stations[setup.Station.Kind];

            // The station is the row of blocks from its left arm to its right arm: its definition is that wide.
            Placed station = Placed.Of($"objects/{definition}.json", RoomJson.Camel(definition));
            station.At = ((block.X + left) * ObjectBlock, block.Y * ObjectBlock);
            station.Enemy = false;
            Things.Add(station);
        }

        private static void DownwardGateShotBlock((int X, int Y) block, DownwardGateShotBlockSetup setup, Dictionary<(int X, int Y), Placed> gates)
        {
            string colour = setup.Trigger.Trigger.Color.ToString().ToLowerInvariant();

            // The gate lays its switch, of the colour and on the side its block gives. A blue switch on the left is the
            // gate's own, and is not written.
            Placed gate = gates[block];
            int index = Array.IndexOf(GateColours, colour);
            if (index < 0)
                throw new InvalidDataException($"A gate's switch is of a colour the gate does not number: {colour}");
            gate.With("switch_colour", index == 0 ? null : GateColours[index]);
            gate.With("switch_side", setup.Trigger.Trigger.Side == HorizontalDirection.Left ? null : "right");
        }

        private void BombTorizoHand((int X, int Y) block)
        {
            RoomFields Randomized() => RoomJson.Fact(RandomizerGameFact);
            Placed hand = Placed.Of("bosses/bomb_torizo_hand.json", "BombTorizoHand").With("crumbles_when", RoomJson.Any([
                RoomJson.All([RoomJson.None([Randomized()]), RoomJson.Owns("bombs")]), RoomJson.All([Randomized(), RoomJson.ItemTaken()])]));
            hand.At = Corner(block.X, block.Y);
            hand.Enemy = false;
            Things.Add(hand);
        }

        private void NoobTube((int X, int Y) block)
        {
            Placed tube = Placed.Of("objects/glass_tube.json", "GlassTube");
            tube.At = Corner(block.X, block.Y);
            tube.Enemy = false;
            Things.Add(tube);
        }

        private void DraygonWallCannon((int X, int Y) block, DraygonWallCannonSetup setup)
        {
            string which = setup.Cannon.ToString();
            Placed cannon = Placed.Of("bosses/draygon_cannon.json", which + "Cannon")
                .With("which", which)
                .With("starts_facing", setup.Orientation == DraygonCannonOrientation.Left ? null : "right")
                .With("starts_broken", setup.Start == DraygonCannonStart.Destroyed ? true : null)
                .With("always_active", true)

                // The patch of the room's terrain that makes its two blocks spikes once it is broken.
                .With("broken_patch", DraygonCannonBrokenPatch(which))

                // Draygon finds its cannons by the group they share.
                .With("group", "draygon");
            cannon.At = Corner(block.X, block.Y);
            Things.Add(cannon);
        }

        private void MotherBrainGlass((int X, int Y) block)
        {
            // A room where the glass has been broken, or Mother Brain beaten, begins without it: the room's version has the
            // patch that shows the tank so.
            Placed glass = Placed.Of("bosses/mother_brain_glass.json", "MotherBrainGlass")
                .With("always_active", true)

                // Mother Brain finds her glass and turrets by the group they share.
                .With("group", "mother_brain");
            glass.At = Corner(block.X, block.Y);
            glass.OnlyWhen = RoomJson.None([RoomJson.Fact(MotherBrainGlassGone), RoomJson.Fact("mother_brain_defeated")]);
            Things.Add(glass);
        }

        private void SpeedBoosterEscape()
        {
            // The lava's chase begins as the hall is entered from the Speed Booster's room, until it has been outrun once.
            Placed quake = Placed.Kinded("speed_booster_lavaquake", "Lavaquake")
                .With("starts_at_entry", "ToSpeedBooster")
                .With("remembered_as", "outran_lava_quake");
            quake.Enemy = false;
            quake.OnlyWhen = RoomJson.None([RoomJson.Fact("outran_lava_quake")]);
            Things.Add(quake);
        }

        private void MetroidRoomClearance(MetroidRoomClearanceSetup setup)
        {
            Placed cleared = Placed.Kinded("room_watch", "Cleared")
                .With("starts_when", RoomJson.Always())
                .With("until", RoomJson.Killed(_context.Quota))
                .With("records", RoomJson.Texts([RoomJson.Snake(setup.Watches.Cleared.ToString())]));
            cleared.Enemy = false;
            Things.Add(cleared);
        }
    }
}
