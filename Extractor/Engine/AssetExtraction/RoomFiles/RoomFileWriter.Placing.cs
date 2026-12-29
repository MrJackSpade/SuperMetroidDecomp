using System.Globalization;
using System.Text;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The enemies and room objects of every version of a room, each placed once, present in the versions that list it.</summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>
    /// The door setups that start the Wrecked Ship's entrance treadmill, with the way each starts it, as the layouts' treadmill
    /// patches are named for it.
    /// </summary>
    private static readonly Dictionary<string, string> Treadmills = new(StringComparer.Ordinal)
    {
        ["WreckedShipEntranceStartsTreadmillRightwards"] = "rightwards",
        ["WreckedShipEntranceStartsTreadmillLeftwards"] = "leftwards",
    };

    /// <summary>
    /// Each kind of glow a room's colour effects give, by its name and its settings: hot rock, which lights the room about it;
    /// Tourian's throbbing red lights (#4337); the statues' hallway's pillars' flashing red lights (#4337); Mother Brain's red lights,
    /// which light nothing; the escape's red flashes, which shine red while they show red; Spore Spawn's room's glowing holes (#4327).
    /// </summary>
    private static readonly Dictionary<string, (string Name, (string Key, object Value)[] Settings)> GlowKinds = new(StringComparer.Ordinal)
    {
        ["heat"] = ("HeatGlow", []),
        ["lights"] = ("ThrobbingLights", [("throw_strength", 60)]),
        ["shine"] = ("ShiningLights", [("throws", false)]),
        ["red"] = ("RedFlash", [("throws", false), ("glows_red_as_shown", true)]),
        ["holes"] = ("GlowingHoles", [("throw_strength", 12)]),
        ["beacons"] = ("FlashingLights", [("throw_strength", 20)]),
    };

    /// <summary>How fast the Speed Booster's room's lava rises once the item's message has closed, in pixels an update (SpeedBoosterPickupDefinitions.LavaRiseVelocity).</summary>
    private const double SpeedBoosterLavaRise = 0.125;

    /// <summary>
    /// How fast the acid of the Lower Norfair statue's room falls once the statue has it fall, in pixels an update, and after how
    /// long (ChozoStatueFxData.LoweringVelocity, LoweringDelay); the fact the statue records once it has.
    /// </summary>
    private const double ChozoAcidFall = 0.25;
    private const int ChozoAcidDelay = 32;
    private const string ChozoAcidLowered = "lower_norfair_acid_lowered";

    /// <summary>The speed the lavaquake gives its hall's lava as it begins (SpeedBoosterEscapeDefinitions.InitialLavaquakeVelocity).</summary>
    private const double LavaquakeStart = 0.5;

    /// <summary>
    /// The acid of the escape room before the old Tourian shaft: the old setup routine that places what sets it rising, the point
    /// Samus passes to set it off, and how fast and after how long it then rises (EscapeAcidRiseObjectDefinitions).
    /// </summary>
    private const string EscapeAcidSetup = "MediumHorizontalShakingWithRisingAcid";
    private static readonly (int X, int Y) EscapeAcidPoint = (240, 1344);
    private const double EscapeAcidRise = 0.40625;
    private const int EscapeAcidDelay = 16;

    /// <summary>The rooms whose quakes are silent, and those whose boss moves the room's liquid by its own values.</summary>
    private static readonly HashSet<string> SilentQuakes = new(StringComparer.Ordinal) { "Climb", "BombTorizo", "Ridley", "Pillar", "MotherBrain", "TourianEscape4" };
    private static readonly HashSet<string> BossMovedLiquids = new(StringComparer.Ordinal) { "Ridley", "MotherBrain" };

    /// <summary>Rooms with a low haze over their floor (the experiment of #3999; the owner's, 2026-12-01), which the cartridge has not.</summary>
    private static readonly HashSet<string> LowHaze = new(StringComparer.Ordinal) { "BombTorizo" };

    /// <summary>The row of Kraid's room's lower screens, which Samus comes in on.</summary>
    private const int KraidLowerRow = 1;

    /// <summary>
    /// Items there in every version of their room though the cartridge puts them in some alone, as Map Rando and VARIA both put
    /// them (#4931), by the name each is remembered by.
    /// </summary>
    private static readonly HashSet<string> EveryVersionItems = new(StringComparer.Ordinal) { "morph_ball_exposed_morph_ball" };

    /// <summary>
    /// Items the cartridge's room states hold only under a state of the world that a randomizer game holds in every state (#4931),
    /// as Map Rando's All Items Spawn patch does: each is there under its own condition or once the fact of a randomizer game is
    /// recorded. By the name each item is remembered by.
    /// </summary>
    private static readonly HashSet<string> AllItemsSpawn = new(StringComparer.Ordinal)
    {
        "assembly_line_exposed_missile_tank", "bowling_alley_chozo_reserve_tank", "bowling_alley_exposed_missile_tank",
        "gravity_suit_chozo_gravity_suit", "wrecked_ship_east_super_exposed_super_missile_tank",
        "wrecked_ship_energy_tank_exposed_energy_tank", "wrecked_ship_west_super_exposed_super_missile_tank",
        "final_missile_exposed_missile_tank", "morph_ball_exposed_power_bomb_tank", "pit_exposed_missile_tank",
    };

    /// <summary>The things whose own definitions already take their turns among the enemies.</summary>
    private static readonly HashSet<string> TurnsWithEnemiesAlready = new(StringComparer.Ordinal) { "enemies/squeept_flame.json" };

    /// <summary>The colour effect of the rain's room that is its lightning, by its name.</summary>
    private const string RainLightning = "crateria_lightning";

    /// <summary>One thing as merged across the versions: the thing, the versions it is in, and what it names, by each setting's name.</summary>
    private sealed class Merged(Placed placed, Dictionary<string, object> named)
    {
        public Placed Placed { get; } = placed;
        public SortedSet<int> PresentIn { get; } = [];
        public Dictionary<string, object> Named { get; } = named;
    }

    /// <summary>
    /// Places the enemies and room objects of every version of the room, each once, present in the versions that list it, and
    /// writes them after what the room has so far.
    /// </summary>
    private void PlaceThings(RoomDefinition room)
    {
        List<(RoomStateCondition? Condition, RoomStateSettings State)> versions = VersionsOf(room);
        RoomStateSettings basis = Choice(room).Default;
        DoorDefinition[] doorsIn = [.. _doorOrder.Where(door => door.DestinationRoom == room)];
        // Each thing by its signature, which says it and all it names, in the order first placed.
        var merged = new Dictionary<string, Merged>(StringComparer.Ordinal);
        // The default version's things come first, in the order it lists them; the order enemies are listed in is the order they act in.
        for (int version = versions.Count - 1; version >= 0; version--)
        {
            (RoomStateCondition? condition, RoomStateSettings state) = versions[version];
            var things = new List<Placed>();
            // What each thing names: for each such setting, the thing or things it names.
            var links = new Dictionary<Placed, Dictionary<string, object>>(ReferenceEqualityComparer.Instance);
            var context = new RoomContext(room, DeathQuota(state.EnemyPopulation), _unplaced);
            List<(int Index, Placed Placed)> byIndex = PlaceEnemies(state.EnemyPopulation, context);
            Dictionary<int, Placed> placedAt = byIndex.ToDictionary(each => each.Index, each => each.Placed);
            // An enemy the cartridge draws in colours of the room's own is drawn in the look this version's enemies are, as is a
            // room object the cartridge drew as one of its enemies.
            SortedDictionary<string, string> looks = _roomLooks.GetValueOrDefault(state.EnemyPopulation.Name) ?? [];
            RoomEnemyPlacement[] placements = state.EnemyPopulation.Placements.ToArray();
            foreach ((int index, Placed placed) in byIndex)
            {
                if (!looks.TryGetValue(EnemyKey(placements[index].DefinitionId), out string? look))
                    continue;
                if (!placed.Enemy && !placed.TakesLook)
                    throw new InvalidDataException($"{room.Name}: the {placed.Name} is drawn in a look of the room's own, and is placed as no enemy.");
                placed.Settings["look"] = look;
            }

            foreach ((int index, Placed placed) in byIndex)
            {
                // What the old game steps as an enemy and the Godot game places as a room object still takes its turn among the
                // enemies, before Samus moves.
                if (!placed.Enemy && placed.Definition is not null && !placed.Settings.Has("turns_with_enemies") && !TurnsWithEnemiesAlready.Contains(placed.Definition))
                    placed.Settings["turns_with_enemies"] = true;
                things.Add(placed);
                // A place of the list that places nothing in the room is named by nothing.
                links[placed] = placed.Refers.Where(refer => placedAt.ContainsKey(refer.Value))
                    .ToDictionary(refer => refer.Key, refer => (object)placedAt[refer.Value], StringComparer.Ordinal);
                if (placed.UntilBeaten.Length > 0)
                    placed.OnlyWhen = RoomJson.None([RoomJson.Fact(placed.UntilBeaten + "_defeated")]);
                if (placed.Boss.Length > 0)
                    things.AddRange(BossExtras(context, room, placed, links));
                if (placed.Chozo == "WreckedShip")
                    placed.Settings["wakes_when"] = RoomJson.Fact("phantoon_defeated");
                else if (placed.Chozo == "LowerNorfair")
                {
                    placed.Settings["wakes_when"] = RoomJson.Owns("space_jump");
                    placed.Settings["records_fact"] = ChozoAcidLowered;
                }
            }

            List<BlueCapData> caps = [.. _layouts.BlueCaps.Layouts[LayoutOf(room, state)]];
            if (LayoutParts.ContainsKey(room))
            {
                // Each layout holds the caps of its own doors; the room has all of them.
                caps.AddRange(_layouts.BlueCaps.Layouts[PartLayoutOf(room, state)]);
            }

            ObjectsPlaced objects = PlaceObjects(context, state, doorsIn, caps);
            // The cap of the door Samus comes in through stands open and closes behind her: each cap is told the entry point of the
            // door it closes.
            foreach (DoorDefinition door in doorsIn)
            {
                if (door.RoomObjectBlock is not { } block)
                    continue;
                string entered = ArrivalIn(room, door) ?? "From" + door.Name;
                foreach (Placed thing in objects.Placed)
                {
                    if (!IsCap(thing) || thing.At != Corner(block.X, block.Y))
                        continue;
                    if (thing.Settings["closes_behind_entry"] is string closes && closes != entered)
                        throw new InvalidDataException($"{room.Name}: the cap at {block} closes behind two ways in, and a cap names one.");
                    thing.Settings["closes_behind_entry"] = entered;
                    // The cartridge makes a closing door only as Samus comes in by its way in. Where the old door data puts it on
                    // another screen than the one she arrives on, it is no door of the room at all: the cap is there only in a room
                    // entered that way. So too where the room's own blocks hold no door there, one something of the room makes later.
                    // A cap whose shell the level's own blocks hold is there however the room is entered.
                    bool madeLater = _doorsMadeLater.GetValueOrDefault(room)?.Any(name => ExitName(room, name) == entered) == true;
                    bool elsewhere = (block.X * Block / Screen, block.Y * Block / Screen) != (door.DestinationScreen.X, door.DestinationScreen.Y);
                    if (!objects.LevelCaps.Contains((block.X, block.Y)) && (madeLater || elsewhere))
                    {
                        thing.OnlyWhen = RoomJson.EnteredAt(entered);
                        // A randomizer's game opens a way out made later as Samus comes in by it, and leaves it no cap.
                        if (madeLater)
                            thing.OnlyWhen = RoomJson.All([thing.OnlyWhen, RoomJson.None([RoomJson.Fact(RandomizerGameFact)])]);
                    }
                }
            }

            things.AddRange(objects.Placed);
            foreach (Placed boss in things.Where(thing => thing.Boss == "phantoon").ToList())
            {
                // The door of Phantoon's room is drawn shut over its cap while the fight lasts, so the cap is put out of sight: it still
                // stands there, sealed, and takes the shots that meet the door.
                LinksOf(links, boss)["hidden_in_fight"] = objects.Placed.Where(thing => thing.Name.EndsWith("Cap", StringComparison.Ordinal)).ToList();
            }

            foreach ((Placed teller, string name, object told) in objects.Tells)
                LinksOf(links, teller)[name] = Target(told);
            // The camera's zones, and what opens and closes them: blocks Samus touches, and doors she comes in by.
            var entryPoints = _doorOrder.Where(door => door.DestinationRoom == room)
                .Select(door => (ArrivalIn(room, door) ?? "From" + door.Name, door.Setup)).ToList();
            CameraPlaced view = PlaceCamera(room, state, entryPoints);
            things.AddRange(view.Placed);
            foreach ((Placed trigger, Placed zone) in view.Links)
                links[trigger] = new Dictionary<string, object>(StringComparer.Ordinal) { ["target"] = zone };
            // A door whose setup starts a treadmill starts its belt the way that door has it, once the ship has power.
            foreach ((string point, DoorSetup setup) in entryPoints)
            {
                if (!Treadmills.TryGetValue(setup.Name, out string? way))
                    continue;
                Placed belt = Placed.Kinded("relay", "Belt" + RoomJson.Camel(way)).With("rules", new List<object>
                {
                    new RoomFields { ["hears"] = "start", ["applies_patch"] = "treadmill_" + way },
                });
                belt.Enemy = false;
                Placed starts = Placed.Kinded("trigger", "BeltStarts" + RoomJson.Camel(way)).With("at_entry", point).With("what", "start").With("only_when", RoomJson.Fact("phantoon_defeated"));
                starts.Enemy = false;
                starts.At = (0, 0);
                things.Add(belt);
                things.Add(starts);
                links[starts] = new Dictionary<string, object>(StringComparer.Ordinal) { ["target"] = belt };
            }

            // Its liquid and its room effects.
            Placed? booster = objects.RaisesLiquid;
            bool lowersAcid = things.Any(thing => thing.Chozo == "LowerNorfair");
            bool raisesAcid = state.SetupBehavior.ToString() == EscapeAcidSetup;
            double? toldSpeed = booster is not null ? SpeedBoosterLavaRise : lowersAcid ? ChozoAcidFall : raisesAcid ? EscapeAcidRise
                : objects.Placed.Any(thing => thing.Name == "Lavaquake") ? LavaquakeStart : null;
            List<Placed> shown = PlaceEffects(state, context, door => ArrivalIn(room, door) ?? "From" + door.Name, toldSpeed);
            // The Wrecked Ship without its power has the haze too, in every room (the owner's, 2026-12-03, #4407).
            bool unpoweredShip = room.Area == AreaId.WreckedShip && !IsBossDead(condition);
            if (LowHaze.Contains(room.Name) || unpoweredShip)
            {
                Placed haze = Placed.Kinded("real_fog", "LowHaze").With("effect_name", "fog").With("look_file", "effects/fog.json").With("low", true);
                haze.Enemy = false;
                haze.At = (0, 0);
                shown.Add(haze);
            }

            // Water drips where the cartridge drew drips on the ceiling, which the extractor takes out of the layout and lists beside it (#4389).
            string drips = LayoutOf(room, state)[..^".json".Length] + ".drips.json";
            if (_layouts.HasDrips(LayoutOf(room, state)))
            {
                Placed dripping = Placed.Kinded("dripping_water", "DrippingWater").With("drips_file", drips);
                dripping.Enemy = false;
                dripping.At = (0, 0);
                shown.Add(dripping);
            }

            // A hot room's rock glows with the colours its heat colour effects pulse; effects present under different conditions
            // each glow with their own.
            var heat = new List<((string? When, string Kind) Key, List<Placed> Effects)>();
            void Glows(Placed effect, string kind)
            {
                string? when = effect.OnlyWhen?.ToString();
                int at = heat.FindIndex(each => each.Key == (when, kind));
                if (at < 0)
                    heat.Add(((when, kind), [effect]));
                else
                    heat[at].Effects.Add(effect);
            }

            foreach (Placed effect in shown)
            {
                if (!effect.IsKind("colour_effect"))
                    continue;
                if (HeatColours.Any(effect.Name.EndsWith))
                    Glows(effect, "heat");
                else if (effect.Name == TourianLights && room != RoomDefinitions.MotherBrain)
                    Glows(effect, "lights");
                else if (effect.Name == BeaconLights && BeaconRoomsThrowing.Contains(room.Name))
                    Glows(effect, "beacons");
                else if (effect.Name == SporeHoles)
                    Glows(effect, "holes");
                else if (ShiningColours.Contains(effect.Name))
                    Glows(effect, "shine");
                else if (RedFlashColours.Contains(effect.Name.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9')))
                    Glows(effect, "red");
            }

            foreach (((string? _, string kind), List<Placed> effects) in heat)
            {
                (string name, (string Key, object Value)[] settings) = GlowKinds[kind];
                Placed glow = Placed.Kinded("heat_glow", name);
                foreach ((string key, object value) in settings)
                    glow.Settings[key] = value;
                glow.Enemy = false;
                glow.At = (0, 0);
                glow.OnlyWhen = effects[0].OnlyWhen;
                shown.Add(glow);
                links[glow] = new Dictionary<string, object>(StringComparer.Ordinal) { ["glows_with"] = effects };
            }

            Placed? Liquid(Func<Placed, bool> which, string what)
            {
                Placed[] found = [.. shown.Where(thing => thing.Name == "Liquid" && which(thing))];
                return found.Length == 1 ? found[0] : throw new InvalidDataException($"{room.Name}: {what}, and the room has {found.Length}.");
            }

            if (raisesAcid)
            {
                // The acid waits low until Samus passes its point, and then rises after the wait what watched for her gave it.
                Placed liquid = Liquid(thing => thing.Settings.Has("move_speed"), "the escape sets one liquid rising");
                liquid.Settings["move_delay"] = EscapeAcidDelay;
                Placed passed = Sequences.PastPoint("PastAcidPoint", EscapeAcidPoint, room, "rise");
                shown.Add(passed);
                links[passed] = new Dictionary<string, object>(StringComparer.Ordinal) { ["target"] = liquid };
            }

            // Lava and acid that can rise or fall keep their room shaking while they wait and move, and rumble unless the room's
            // quakes are silent.
            if (shown.Any(thing => thing.Name == "Liquid" && (thing.Settings["type_file"] as string)?.StartsWith("liquids/lava", StringComparison.Ordinal) == true
                    || thing.Name == "Liquid" && (thing.Settings["type_file"] as string)?.StartsWith("liquids/acid", StringComparison.Ordinal) == true)
                && shown.Any(thing => thing.Name == "Liquid" && ((thing.Settings["type_file"] as string)?.StartsWith("liquids/lava", StringComparison.Ordinal) == true
                    || (thing.Settings["type_file"] as string)?.StartsWith("liquids/acid", StringComparison.Ordinal) == true)
                    && (thing.Settings.Has("move_speed") || BossMovedLiquids.Contains(room.Name))))
            {
                Placed quake = Placed.Kinded("rising_liquid_quake", "LiquidQuake").With("starts_when", RoomJson.Always()).With("sound", "enemy_lavaquake");
                if (SilentQuakes.Contains(room.Name))
                    quake.Settings["silent"] = true;
                quake.Enemy = false;
                shown.Add(quake);
            }

            // Lava bubbles while its surface is in the room; acid does not (the old RoomFxTypeDefinitions: only lava's BubblesAmbiently).
            if (shown.Any(thing => thing.Name == "Liquid" && thing.Settings["type_file"] as string == "liquids/lava.json" && !thing.Settings.Has("lies_below_room")))
            {
                Placed bubbling = Placed.Kinded("lava_bubbling", "LavaBubbling").With("starts_when", RoomJson.Always())
                    .With("sounds", RoomJson.Texts(["enemy_lava_bubbling_burst", "enemy_lava_bubbling_falling", "enemy_lava_bubbling_rising"]));
                bubbling.Enemy = false;
                shown.Add(bubbling);
            }

            if (lowersAcid)
            {
                // The statue gives the acid its wait as it gives it its speed (ChozoStatueFxData.LoweringDelay).
                foreach (Placed thing in shown.Where(thing => thing.Name == "Liquid" && thing.Settings["move_speed"] is { } speed && Real(speed) == ChozoAcidFall))
                    thing.Settings["move_delay"] = ChozoAcidDelay;
                // The statue has the acid fall, and once it has, the room is entered with the acid already down.
                Placed raised = Liquid(thing => thing.Settings["starts_raised"] is true, "the Chozo statue lowers one liquid that waits raised");
                Placed settled = Placed.Kinded(raised.Kind!, raised.Name);
                foreach ((string key, object value) in raised.Settings.Members.Where(member => member.Key is not ("starts_raised" or "move_speed" or "move_delay")))
                    settled.Settings[key] = value;
                settled.Settings["high_surface"] = raised.Settings["low_surface"]!;
                settled.Enemy = false;
                settled.At = raised.At;
                RoomFields lowered = RoomJson.Fact(ChozoAcidLowered);
                settled.OnlyWhen = raised.OnlyWhen is null ? lowered : RoomJson.All([raised.OnlyWhen, lowered]);
                raised.OnlyWhen = raised.OnlyWhen is null ? RoomJson.None([lowered]) : RoomJson.All([raised.OnlyWhen, RoomJson.None([lowered])]);
                shown.Insert(shown.IndexOf(raised) + 1, settled);
            }

            things.AddRange(shown);
            if (booster is not null)
            {
                // The item tells the room's lava to rise as its pickup ends, and the lava has its speed from that.
                Placed liquid = Liquid(_ => true, "the Speed Booster sets one liquid rising");
                LinksOf(links, booster)["tells"] = liquid;
                booster.Settings["tells_what"] = "rise";
            }

            // Its sequences, what they move, and its backdrop.
            var byName = new Dictionary<string, Placed>(StringComparer.Ordinal);
            foreach (Placed placed in things)
                byName.TryAdd(placed.Name, placed);
            foreach (Placed placed in things.ToList())
            {
                if (placed.Boss == "botwoon")
                {
                    // The old wall, as it begins to fall, opens the screens it kept the view from; a room where Botwoon has been beaten never shuts them.
                    List<Placed> zones = [.. BotwoonOpenedScreens.Where(screen => byName.ContainsKey($"Screen{screen.X}x{screen.Y}")).Select(screen => byName[$"Screen{screen.X}x{screen.Y}"])];
                    foreach (Placed zone in zones)
                        zone.Settings["opens_to"] = "open_aligned_to_top";
                    foreach ((int x, int y) in BotwoonOpenedScreens)
                    {
                        Placed opened = Placed.Kinded("camera_zone", $"BotwoonOpened{x}x{y}").With("told_at_setup", CameraWords[RoomScrollState.OpenAlignedToTop]);
                        opened.Enemy = false;
                        opened.At = (x * Screen, y * Screen);
                        opened.OnlyWhen = RoomJson.Fact("botwoon_defeated");
                        things.Add(opened);
                    }

                    LinksOf(links, placed)["told_when_wall_falls"] = zones;
                }
            }

            foreach (Placed placed in things)
            {
                if (placed.Chozo != "WreckedShip")
                    continue;
                // The old statue opens screens of its room to the view as its hand takes her, and shuts and opens others as it frees her.
                List<Placed> Screens(params (int X, int Y)[][] listed) => [.. listed.SelectMany(screens => screens).Select(screen => byName[$"Screen{screen.X}x{screen.Y}"])];
                LinksOf(links, placed)["opened_as_it_takes_her"] = Screens(ChozoStatueScreens.WakingOpen);
                LinksOf(links, placed)["opened_to_top_as_it_takes_her"] = Screens(ChozoStatueScreens.WakingTopAligned);
                LinksOf(links, placed)["shut_as_it_frees_her"] = Screens(ChozoStatueScreens.ReleaseClosed, ChozoStatueScreens.ReleaseClosedLast);
                LinksOf(links, placed)["opened_to_top_as_it_frees_her"] = Screens(ChozoStatueScreens.ReleaseTopAligned);
            }

            foreach (Placed placed in things.ToList())
            {
                if (placed.Name == "BabyMetroid")
                {
                    // The old one shuts two of its room's screens to the view as it wakes, and opens them once it has fed.
                    var zones = BabyMetroidClosingScreens.Select(screen =>
                    {
                        Placed zone = Placed.Kinded("camera_zone", $"BabyMetroidScreen{screen.X}x{screen.Y}").With("opens_to", "open_aligned_to_top");
                        zone.Enemy = false;
                        zone.At = (screen.X * Screen, screen.Y * Screen);
                        return zone;
                    }).ToList();
                    things.AddRange(zones);
                    // Its arena's walls go up and come down on the same words, after the screens are told.
                    Placed walls = Placed.Kinded("relay", "BabyMetroidWalls").With("rules", new List<object>
                    {
                        new RoomFields { ["hears"] = "close", ["applies_patch"] = EngineAssetWriter.BabyMetroidWallsUp },
                        new RoomFields { ["hears"] = "open", ["applies_patch"] = EngineAssetWriter.BabyMetroidWallsDown },
                    });
                    walls.Enemy = false;
                    things.Add(walls);
                    LinksOf(links, placed)["told_of_room"] = (List<Placed>)[.. zones, walls];
                }

                if (placed.Boss == "mother_brain")
                    PlaceMotherBrainsRoom(context, placed, things, links);
            }

            string chosenOn = condition is null ? "" : VersionName(room, condition);
            var played = new Sequences(room, state, condition, byName, (RoomFile(RoomDefinitions.LandingSite), "AtZebesArrival"), things,
                EngineBackdropNames.Shared, PictureHeld);
            foreach (Placed backdrop in played.Things.Where(thing => thing.Name == "Backdrop" && thing.Settings.Has("picture")))
            {
                // Where the effect lays the background behind the room, the background is not shown itself but taken from the
                // room's colours, as in the cartridge's waterfall rooms.
                if (BackgroundBehind(state))
                    backdrop.Settings["darkens_room"] = true;
                string picture = (string)backdrop.Settings["picture"]!;
                string[] moving = [.. EffectAnimations(state).Select(animation => $"{picture[..^".png".Length]}_{RoomJson.Snake(animation)}.json")
                    .Where(_tree.Holds)];
                if (moving.Length > 1)
                    throw new InvalidDataException($"{room.Name}: its backdrop is moved by {moving.Length} animations, and a backdrop steps through one set of pictures.");
                if (moving.Length == 1)
                    backdrop.Settings["moving_file"] = moving[0];
                // What lies behind a room the escape flashes red shines red in a flash, as its tiles do (#4283).
                if (heat.Any(each => each.Key.Kind == "red"))
                    backdrop.Settings["glows_red_as_shown"] = true;
            }

            things.AddRange(played.Things);
            foreach ((Placed teller, string name, object told) in played.Links)
                LinksOf(links, teller)[name] = Target(told);

            // Two alike in one version are two things; two alike in two versions are one thing in both.
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            var plain = new Dictionary<Placed, string>(ReferenceEqualityComparer.Instance);
            foreach (Placed placed in things)
            {
                string alike = Alike(placed);
                counts[alike] = counts.GetValueOrDefault(alike) + 1;
                plain[placed] = alike + "#" + counts[alike].ToString(CultureInfo.InvariantCulture);
            }

            string Signature(Placed placed)
            {
                var text = new StringBuilder(plain[placed]);
                foreach ((string name, object target) in (links.GetValueOrDefault(placed) ?? []).OrderBy(each => each.Key, StringComparer.Ordinal))
                {
                    text.Append('|').Append(name).Append('=');
                    if (target is IEnumerable<Placed> many)
                        text.Append('[').Append(string.Join(",", many.Select(Signature))).Append(']');
                    else
                        text.Append('(').Append(Signature((Placed)target)).Append(')');
                }

                return text.ToString();
            }

            foreach (Placed placed in things)
            {
                string mine = Signature(placed);
                if (!merged.TryGetValue(mine, out Merged? each))
                {
                    var named = new Dictionary<string, object>(StringComparer.Ordinal);
                    foreach ((string name, object target) in links.GetValueOrDefault(placed) ?? [])
                        named[name] = target is IEnumerable<Placed> many ? many.Select(Signature).ToList() : Signature((Placed)target);
                    merged[mine] = each = new Merged(placed, named);
                }

                each.PresentIn.Add(version);
            }
        }

        WriteMerged(room, versions, merged);
    }

    /// <summary>Whether the effect of a version lays the background behind the room, which the room's colours then give.</summary>
    private static bool BackgroundBehind(RoomStateSettings state) =>
        state.Fx?.Default?.EffectBlend == RoomEffectBlendDefinitions.WaterfallDarkensBehind;

    /// <summary>The animations of blocks the effect of a version sets going, by their names.</summary>
    private static IEnumerable<string> EffectAnimations(RoomStateSettings state) =>
        state.Fx?.Default is { } effect ? effect.BlockAnimations.Select(animation => animation.ToString()) : [];

    /// <summary>The pictures the assets hold, as written so far.</summary>
    private HashSet<string>? _pictures;

    /// <summary>Whether the assets hold the picture <paramref name="path"/>.</summary>
    private bool PictureHeld(string path)
    {
        _pictures ??= new HashSet<string>(_tree.WrittenPaths, StringComparer.Ordinal);
        return _pictures.Contains(path);
    }

    /// <summary>What a link names: one thing, or a list of them.</summary>
    private static object Target(object told) => told switch
    {
        PlacedRef one => one.Target,
        PlacedRefs many => many.Targets.ToList(),
        Placed one => one,
        IEnumerable<Placed> many => many.ToList(),
        _ => throw new InvalidDataException($"A link names {told}, which is no thing placed."),
    };

    private static Dictionary<string, object> LinksOf(Dictionary<Placed, Dictionary<string, object>> links, Placed placed)
    {
        if (!links.TryGetValue(placed, out Dictionary<string, object>? named))
            links[placed] = named = new Dictionary<string, object>(StringComparer.Ordinal);
        return named;
    }

    /// <summary>What says a thing apart from what it names: two alike in this are alike unless what they name differs.</summary>
    private static string Alike(Placed placed)
    {
        var text = new StringBuilder();
        text.Append(placed.Definition ?? "").Append('|').Append(placed.Kind ?? "").Append('|').Append(placed.Name).Append('|')
            .Append(placed.At is { } at ? $"{at.X},{at.Y}" : "-").Append('|').Append(placed.OnlyWhen?.ToString() ?? "-").Append('|');
        foreach ((string key, object value) in placed.Settings.Members.OrderBy(member => member.Key, StringComparer.Ordinal))
            text.Append(key).Append('=').Append(value is PlacedRef or PlacedRefs ? "@" : RoomJson.ToJson(value).ToString()).Append(';');
        text.Append('|').Append(placed.Own);
        return text.ToString();
    }

    private static bool IsCap(Placed thing) => thing.Definition?.StartsWith("objects/door_cap_", StringComparison.Ordinal) == true;

    /// <summary>The kind of a room's death quota: how many of the version's enemies must be killed.</summary>
    private static int DeathQuota(RoomEnemyPopulationDefinition population) => DeathQuotas.GetValueOrDefault(population.Name);

    /// <summary>The name the assets give an old enemy, by which the rooms' looks are listed.</summary>
    private static string EnemyKey(EnemyDefinitionId id) => EnemyDefinitionIdKeys.Written.Of(id);

    /// <summary>
    /// What a boss's room has besides the boss: the encounter that records its defeat, and for some the husk, skeleton or sunk body
    /// it leaves, and what the view does about it. The boss itself is there only until it is beaten.
    /// </summary>
    private List<Placed> BossExtras(RoomContext context, RoomDefinition room, Placed boss, Dictionary<Placed, Dictionary<string, object>> links)
    {
        RoomFields defeated = RoomJson.Fact(boss.Boss + "_defeated");
        boss.OnlyWhen = RoomJson.None([defeated]);
        Placed encounter = Placed.Kinded("boss_encounter", "Encounter").With("size", RoomJson.Numbers(room.Size.X * Screen, room.Size.Y * Screen)).With("remembered_as", boss.Boss + "_defeated");
        encounter.Enemy = false;
        encounter.At = (0, 0);
        links[encounter] = new Dictionary<string, object>(StringComparer.Ordinal) { ["boss"] = boss };
        var extras = new List<Placed> { encounter };
        if (boss.Boss == "spore_spawn")
        {
            Placed husk = Placed.Of(boss.Definition!, "SporeSpawnHusk").With("husk", true);
            husk.At = boss.At;
            husk.OnlyWhen = defeated;
            extras.Add(husk);
            // Until it dies the view is kept from rising above its chamber: the old code's lowest place for the view's top. In a
            // randomizer game Samus may come in by the door above it, and is let be seen there, as Map Rando's camera fixes have it (#5004).
            Placed above = Placed.Kinded("view_floor", "AboveSporeSpawn");
            above.Enemy = false;
            above.At = (0, SporeSpawnLowestCameraY);
            above.OnlyWhen = RoomJson.None([defeated, RoomJson.Fact(RandomizerGameFact)]);
            LinksOf(links, boss)["arena_view"] = above;
            extras.Add(above);
        }

        if (boss.Boss == "crocomire")
        {
            // A room where it has been beaten shows its skeleton where the old code lays it.
            Placed skeleton = Placed.Of(boss.Definition!, "CrocomireSkeleton").With("corpse", true);
            skeleton.At = CrocomireCorpse;
            skeleton.OnlyWhen = defeated;
            extras.Add(skeleton);
        }

        if (boss.Boss == "kraid")
        {
            // A room where it has been beaten places the same as what is left of it: sunk and never seen, it takes its sinking's last
            // steps over each time the room is entered.
            Placed sunk = Placed.Of(boss.Definition!, "KraidSunk").With("sunk", true).With("victory_music", boss.Settings["victory_music"]);
            sunk.At = boss.At;
            sunk.OnlyWhen = defeated;
            extras.Add(sunk);
            // The old Kraid sets its room's screens as it is set up, and again as it has grown. Each screen it changes is a zone, told
            // its first state as the room is set up and opened by Kraid as it grows. In a randomizer game Samus may come in by its right
            // door, and the lower screens are left as the room has them (#5004): what tells those their first state is a zone of its own.
            var told = new List<Placed>();
            var first = new List<Placed>();
            foreach (((int x, int y), string state) in KraidScrolls.Initial)
            {
                string grown = KraidScrolls.Grown[(x, y)];
                if (grown == "Closed")
                    throw new InvalidDataException("Kraid leaves a screen closed once grown, which a zone told to open cannot say.");
                string? atSetup = CameraWords[Enum.Parse<RoomScrollState>(state)];
                if (y == KraidLowerRow)
                {
                    Placed atFirst = Placed.Kinded("camera_zone", $"KraidScreen{x}x{y}AtFirst").With("told_at_setup", atSetup);
                    atFirst.Enemy = false;
                    atFirst.At = (x * Screen, y * Screen);
                    atFirst.OnlyWhen = RoomJson.None([defeated, RoomJson.Fact(RandomizerGameFact)]);
                    first.Add(atFirst);
                    atSetup = null;
                }

                Placed zone = Placed.Kinded("camera_zone", $"KraidScreen{x}x{y}").With("told_at_setup", atSetup).With("opens_to", grown == "Open" ? null : RoomJson.Snake(grown));
                zone.Enemy = false;
                zone.At = (x * Screen, y * Screen);
                zone.OnlyWhen = RoomJson.None([defeated]);
                told.Add(zone);
            }

            LinksOf(links, boss)["told_when_grown"] = told;
            extras.AddRange(told);
            extras.AddRange(first);
        }

        return extras;
    }

    /// <summary>What Mother Brain's room places with her: her turrets, the zone she shuts the view into, the warning of her death and the escape's red flashes.</summary>
    private void PlaceMotherBrainsRoom(RoomContext context, Placed placed, List<Placed> things, Dictionary<Placed, Dictionary<string, object>> links)
    {
        RoomFields alive = RoomJson.None([RoomJson.Fact("mother_brain_defeated")]);
        // The turrets of her room, which the old Mother Brain sets up with herself.
        int number = 0;
        foreach ((int x, int y, string starts, string first, string last) in MotherBrainTurrets)
        {
            number++;
            Placed turret = Placed.Of("bosses/mother_brain_turret.json", $"Turret{number}").With("starts_pointing", Array.IndexOf(TurretWays, starts) == 2 ? null : Array.IndexOf(TurretWays, starts))
                .With("sweep", (Array.IndexOf(TurretWays, first), Array.IndexOf(TurretWays, last)) == (1, 3) ? null : RoomJson.Numbers(Array.IndexOf(TurretWays, first), Array.IndexOf(TurretWays, last)))
                .With("always_active", true).With("group", "mother_brain");
            turret.At = (x, y);
            turret.OnlyWhen = alive;
            things.Add(turret);
        }

        // The view is shut into her end of the room as Samus is held, once the way back is walled off.
        (int shutX, int shutY) = MotherBrainArenaClosedScreen;
        Placed arena = Placed.Kinded("camera_zone", $"MotherBrainScreen{shutX}x{shutY}");
        arena.Enemy = false;
        arena.At = (shutX * Screen, shutY * Screen);
        // The warning of her death is written out, with its second wording; she waits for it.
        Placed warning = Placed.Kinded("typed_warning", "EscapeWarning").With("message", "zebes_time_bomb_warning").With("subtitle", "zebes_time_bomb_subtitle");
        warning.Enemy = false;
        things.Add(arena);
        things.Add(warning);
        // Her death starts the escape's red flashes in her room, as the old one's does those of them that recolour the room's own
        // pictures; each waits for her, and the red they show shines (#4341).
        List<Placed> flashes = [.. MotherBrainEscapeFlashes.Where(RoomColourEffects.ContainsKey).Select(name => ColourEffect(name, context))];
        if (flashes.Count == 0)
            throw new InvalidDataException("Mother Brain's death starts no red flash of the room's own pictures.");
        foreach (Placed flash in flashes)
        {
            flash.Settings["starts_active"] = false;
            flash.OnlyWhen = alive;
        }

        (string name, (string Key, object Value)[] settings) = GlowKinds["red"];
        Placed red = Placed.Kinded("heat_glow", name);
        foreach ((string key, object value) in settings)
            red.Settings[key] = value;
        red.Enemy = false;
        red.At = (0, 0);
        red.OnlyWhen = alive;
        things.AddRange(flashes);
        things.Add(red);
        links[red] = new Dictionary<string, object>(StringComparer.Ordinal) { ["glows_with"] = flashes };
        Dictionary<string, object> hers = LinksOf(links, placed);
        hers["told_when_locked"] = new List<Placed> { arena };
        hers["told_when_escape_begins"] = (List<Placed>)[warning, .. flashes];
        placed.Settings["escape_music"] = "escape";
    }

    /// <summary>
    /// Writes the room's merged things after what it has so far: each named, its settings with what it names by name, and present
    /// under the conditions of the versions it is in.
    /// </summary>
    private void WriteMerged(RoomDefinition room, List<(RoomStateCondition? Condition, RoomStateSettings State)> versions, Dictionary<string, Merged> merged)
    {
        RoomFields things = _things[room];
        // The surface's rain comes and goes with the session's weather (#4331): it is present in every version but the escape's,
        // always falls in the version in force before anything is recorded (the beginning), where the cartridge rains, and
        // otherwise falls as the weather has it; with rain's look switched off it shows the cartridge's pictures in the versions
        // the cartridge rains in.
        int beginning = versions.Count - 1;
        var escape = new HashSet<int>(versions.Select((version, index) => (version, index)).Where(each => IsEscape(each.version.Condition)).Select(each => each.index));
        foreach (Merged each in merged.Values.Where(each => each.Placed.IsKind(RainKind)))
        {
            if (!each.PresentIn.Contains(beginning))
                throw new InvalidDataException($"{room.Name}: it rains, and not in the version in force before anything is recorded.");
            each.Placed.Settings["own_pictures_when"] = PresentWhen(room, each.PresentIn) ?? RoomJson.Always();
            each.Placed.Settings["lightning_effect"] = RainLightning;
            each.Placed.Settings["always_when"] = PresentWhen(room, new SortedSet<int> { beginning }) ?? RoomJson.Always();
            each.PresentIn.Clear();
            foreach (int version in Enumerable.Range(0, versions.Count).Where(version => !escape.Contains(version)))
                each.PresentIn.Add(version);
        }

        // A barrier remembered by one name is one barrier, whatever holds it shut in each version: where the versions differ only in
        // that, it is held shut by each version's condition while that version is in force.
        var sameName = new List<((string?, (int, int)?, string) Key, List<string> Signatures)>();
        foreach ((string signature, Merged each) in merged)
        {
            if (each.Placed.Settings["remembered_as"] is not string remembered || !each.Placed.Settings.Has("held_shut_by"))
                continue;
            (string?, (int, int)?, string) key = (each.Placed.Definition ?? each.Placed.Kind, each.Placed.At, remembered);
            int at = sameName.FindIndex(group => group.Key == key);
            if (at < 0)
                sameName.Add((key, [signature]));
            else
                sameName[at].Signatures.Add(signature);
        }

        foreach ((_, List<string> group) in sameName.Where(group => group.Signatures.Count > 1))
        {
            var ways = new List<RoomFields>();
            var everywhere = new SortedSet<int>();
            foreach (string signature in group)
            {
                Merged each = merged[signature];
                RoomFields? present = PresentWhen(room, each.PresentIn);
                RoomFields held = (RoomFields)each.Placed.Settings["held_shut_by"]!;
                ways.Add(present is null ? held : RoomJson.All([present, held]));
                everywhere.UnionWith(each.PresentIn);
            }

            Merged kept = merged[group[0]];
            kept.Placed.Settings["held_shut_by"] = RoomJson.Any(ways);
            kept.PresentIn.UnionWith(everywhere);
            foreach (string signature in group.Skip(1))
                merged.Remove(signature);
        }

        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        var taken = new HashSet<string>(things.Keys, StringComparer.Ordinal);
        foreach ((string signature, Merged each) in merged)
        {
            string name = Numbered(taken, each.Placed.Name);
            taken.Add(name);
            names[signature] = name;
        }

        // Enemies that belong together, a swooper and its flames, a mother and her young, share a group named for the first.
        foreach (Merged each in merged.Values)
        {
            if (each.Named.Remove("group", out object? leader))
            {
                string leaderName = names[(string)leader];
                each.Placed.Settings["group"] = leaderName;
                merged[(string)leader].Placed.Settings["group"] = leaderName;
            }
        }

        foreach ((string signature, Merged each) in merged)
        {
            Placed placed = each.Placed;
            var thing = new RoomFields();
            if (placed.Definition is not null)
                thing["definition"] = placed.Definition;
            else
                thing["kind"] = placed.Kind!;
            if (placed.At is { } at && at != (0, 0))
                thing["at"] = RoomJson.Numbers(at.X, at.Y);
            foreach ((string key, object value) in placed.Settings.Members)
                thing[key] = value;
            foreach ((string key, object target) in each.Named)
                thing[key] = target is List<string> many ? RoomJson.Texts(many.Select(one => names[one])) : names[(string)target];
            bool everyVersion = placed.EveryVersion || placed.Settings["remembered_as"] is string remembered && EveryVersionItems.Contains(remembered);
            RoomFields? present = everyVersion ? null : PresentWhen(room, each.PresentIn);
            if (present is not null && placed.OnlyWhen is not null)
                present = RoomJson.All([present, placed.OnlyWhen]);
            present ??= placed.OnlyWhen;
            if (LayoutParts.TryGetValue(room, out (string Layout, string[] WaysIn, (int, int, int, int) Part) part) && placed.At is { } place && placed.Definition is not null)
            {
                // What stands in the part played as a room of its own is there only when the room is entered by one of its ways in,
                // and what stands in the rest only otherwise. The camera's zones, what moves them and what is drawn behind the room
                // are the whole room's.
                bool inside = InPart(room, place);
                RoomFields[] waysIn = [.. part.WaysIn.Select(RoomJson.EnteredAt)];
                if (!inside && placed.OnlyWhen is not null && waysIn.Any(way => RoomJson.Alike(way, placed.OnlyWhen)))
                {
                    // Outside the part and there only as the room is entered into it, it is never there.
                    continue;
                }

                RoomFields side = inside ? RoomJson.Any(waysIn) : RoomJson.None(waysIn);
                present = present is null ? side : RoomJson.All([present, side]);
            }

            if (placed.Settings["remembered_as"] is string spawns && AllItemsSpawn.Contains(spawns))
            {
                if (present is null)
                    throw new InvalidDataException($"{room.Name}'s {placed.Name} is listed in AllItemsSpawn and is there in every state already.");
                present = RoomJson.Any([present, RoomJson.Fact(RandomizerGameFact)]);
            }

            if (present is not null)
                thing["present_when"] = present;
            if (placed.IsKind("colour_effect") && placed.Settings["effect_name"] is string effect
                && _coloured.GetValueOrDefault(room)?.GetValueOrDefault(effect) is { } colouredThings)
            {
                // A colour effect of the room is shown on the fixtures whose colours it changes.
                thing["on_things"] = RoomJson.Texts(colouredThings);
            }

            if (placed.Is("objects/elevator.json"))
            {
                if (!_elevatorRests.TryGetValue(room, out (int X, int Y, int Width, int Height) rests))
                    throw new InvalidDataException($"{room.Name} has an elevator and no blocks marked for it to rest on.");
                thing["rests_on"] = RoomJson.Numbers(rests.X, rests.Y, rests.Width, rests.Height);
            }

            if (placed.Children.Count > 0)
            {
                var parts = new RoomFields();
                foreach ((string name, RoomFields child) in placed.Children)
                    parts[name] = child;
                thing["parts"] = parts;
            }

            things[names[signature]] = thing;
        }
    }
}
