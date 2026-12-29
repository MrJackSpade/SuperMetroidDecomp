using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What each room places: its fixtures, its enemies and objects, its camera, effects and sequences, each once, present in the versions that list it.</summary>
internal sealed partial class RoomFileWriter
{
    // ---- Conditions of versions ----

    /// <summary>The boss each area's "area boss", "mini boss" and "torizo" is, by the name its defeat is recorded under.</summary>
    private static readonly Dictionary<(AreaId Area, DefeatedBosses Which), string> AreaBosses = new()
    {
        [(AreaId.Crateria, DefeatedBosses.AreaTorizo)] = "bomb_torizo",
        [(AreaId.Brinstar, DefeatedBosses.AreaBoss)] = "kraid", [(AreaId.Brinstar, DefeatedBosses.AreaMiniBoss)] = "spore_spawn",
        [(AreaId.Norfair, DefeatedBosses.AreaBoss)] = "ridley", [(AreaId.Norfair, DefeatedBosses.AreaMiniBoss)] = "crocomire",
        [(AreaId.Norfair, DefeatedBosses.AreaTorizo)] = "golden_torizo",
        [(AreaId.WreckedShip, DefeatedBosses.AreaBoss)] = "phantoon",
        [(AreaId.Maridia, DefeatedBosses.AreaBoss)] = "draygon", [(AreaId.Maridia, DefeatedBosses.AreaMiniBoss)] = "botwoon",
        [(AreaId.Tourian, DefeatedBosses.AreaBoss)] = "mother_brain",
        [(AreaId.Ceres, DefeatedBosses.AreaBoss)] = "ceres_ridley",
    };

    /// <summary>The boss a room's area calls its "area boss" (AreaBoss), "area mini boss" (AreaMiniBoss) or "area torizo" (AreaTorizo).</summary>
    internal static string AreaBoss(RoomDefinition room, string which) => AreaBosses[(room.Area, Enum.Parse<DefeatedBosses>(which))];

    /// <summary>The story events whose names changed on the way over.</summary>
    private static readonly Dictionary<StoryEvent, string> EventNames = new()
    {
        [StoryEvent.ZebesTimebombSet] = "escape_started",
        [StoryEvent.BabyMetroidEncounterMusicSkipped] = "baby_metroid_music_skipped",
        [StoryEvent.MaridiaNoobTubeBroken] = "maridia_tube_broken",
        [StoryEvent.CrittersEscaped] = "animals_escaped",
    };

    private static string EventName(StoryEvent storyEvent) => EventNames.GetValueOrDefault(storyEvent) ?? RoomJson.Snake(storyEvent.ToString());

    /// <summary>The condition a room's version is chosen on, as a room's file writes it.</summary>
    private static RoomFields ConditionOf(RoomDefinition room, RoomStateCondition condition) => condition switch
    {
        RoomStateCondition.BossesDead dead => RoomJson.Fact(AreaBosses[(room.Area, dead.Bosses)] + "_defeated"),
        RoomStateCondition.EventSet set => RoomJson.Fact(EventName(set.StoryEvent)),
        RoomStateCondition.PowerBombsCarried => RoomJson.Carries("power_bombs"),
        RoomStateCondition.MorphBallAndMissilesCarried => RoomJson.All([RoomJson.Owns("morph_ball"), RoomJson.Carries("missiles")]),
        _ => throw new InvalidDataException($"The room {room.Name} is chosen on a condition this does not know: {condition}."),
    };

    /// <summary>What a room's file calls the version chosen on one of the old code's conditions: what the condition asks for.</summary>
    private static string VersionName(RoomDefinition room, RoomStateCondition condition) => condition switch
    {
        RoomStateCondition.BossesDead dead => AreaBosses[(room.Area, dead.Bosses)] + "_defeated",
        RoomStateCondition.EventSet set => EventName(set.StoryEvent),
        RoomStateCondition.PowerBombsCarried => "power_bombs",
        RoomStateCondition.MorphBallAndMissilesCarried => "morph_ball_and_missiles",
        _ => throw new InvalidDataException($"No name is known for the version of {room.Name} chosen on {condition}."),
    };

    /// <summary>Whether a version is chosen once the escape has begun.</summary>
    private static bool IsEscape(RoomStateCondition? condition) => condition is RoomStateCondition.EventSet { StoryEvent: StoryEvent.ZebesTimebombSet };

    /// <summary>Whether a version is chosen once a boss is beaten.</summary>
    private static bool IsBossDead(RoomStateCondition? condition) => condition is RoomStateCondition.BossesDead;

    /// <summary>The patches a version of a room, in force under <paramref name="condition"/>, applies to its terrain as it begins.</summary>
    private static List<string> StartPatches(RoomDefinition room, RoomStateCondition condition, RoomStateSettings state, RoomStateSettings basis)
    {
        var patches = new List<string>();
        if (Sequences.EscapePatches.TryGetValue(state.SetupBehavior.Name, out string? escape))
            patches.Add(escape);
        // The glass of Mother Brain's tank, once broken, stays broken.
        if (condition is RoomStateCondition.EventSet { StoryEvent: StoryEvent.MotherBrainGlassDestroyed })
            patches.Add("glass_rim_gone");
        if (condition is RoomStateCondition.BossesDead dead)
        {
            string beaten = AreaBosses[(room.Area, dead.Bosses)];
            if (BeatenPatches.TryGetValue(beaten, out string[]? beatenPatches)
                && basis.EnemyPopulation.Placements.ToArray().Any(placement => Bosses.TryGetValue(placement.DefinitionId, out var boss) && boss.Beaten == beaten))
            {
                patches.AddRange(beatenPatches);
            }
        }

        return patches;
    }

    /// <summary>Whether an enemy's definition names a boss: a room that places one counts as that boss's room.</summary>
    private static bool IsBossKind(EnemyDefinitionId id) =>
        RoomEnemyDefinitionCatalog.ById.TryGetValue(id, out RoomEnemyDefinition definition) && definition.Boss is not null;

    /// <summary>Where Mother Brain's way out lies: its first block, how many blocks it is, and its door's name.</summary>
    private static (Position16<RoomBlocks> Block, int Blocks, string Door) MotherBrainEscapeDoor() =>
        (MotherBrainDeathDefinitions.EscapeDoorBlock, MotherBrainEscapeDoorBlocks, TourianDoorDefinitions.MotherBrainToTourianEscape1.Name);

    /// <summary>How far a door's scroll moves Samus each update: its own pace, or the default of its axis.</summary>
    private static double DoorStep(DoorSamusSpeed speed, bool across) =>
        speed.PerStep is not { } perStep ? across ? 25.0 / 32 : 1.5 : perStep.InTwoHundredFiftySixthsOfPixel / 256.0;

    // ---- Tiles light falls through ----

    /// <summary>The picture a cell shows whose picture is a thing's, placed in the room.</summary>
    private const string ThingsPicture = "tiles/clear.png";

    /// <summary>The pictures of a room's layouts that light falls on through and through: its statues' tiles, in the order the layouts list them.</summary>
    private List<string> LitThrough(IEnumerable<string> layouts)
    {
        var pictures = new List<string>();
        foreach (string layout in layouts)
            pictures.AddRange(_layouts.PicturesOf(layout).Where(picture => StatueTile.IsMatch(picture) && !pictures.Contains(picture)).ToList());
        return pictures;
    }

    /// <summary>The pictures of a room's layouts that light passes through though they stop Samus: its glass.</summary>
    private List<string> LightPasses(IEnumerable<string> layouts) =>
        [.. layouts.SelectMany(_layouts.PicturesOf).Where(picture => GlassTile.IsMatch(picture)).Distinct().Order(StringComparer.Ordinal)];

    // ---- Fixtures ----

    /// <summary>The doorways the rooms' files were given after the rest, by the room and the doorway's definition, which come after the room's other doorways.</summary>
    private static readonly HashSet<(RoomDefinition Room, string Definition)> DoorwaysGivenLater = [(RoomDefinitions.Crocomire, "objects/doorway_down.json")];

    /// <summary>What each fixture is called in its room where that is not its definition's name.</summary>
    private static readonly Dictionary<string, string> FixtureNames = new(StringComparer.Ordinal)
    {
        ["atomic_housing_joint"] = "HousingJoint", ["atomic_housing_length"] = "HousingLength", ["atomic_housing_ring"] = "HousingRing",
        ["atomic_housing_tangled_wires"] = "HousingTangledWires", ["atomic_housing_wires"] = "HousingWires", ["attic_chain"] = "Chain",
        ["attic_insulator"] = "Insulator", ["ceres_door_frame"] = "DoorFrame", ["ceres_door_frame_mirrored"] = "MirroredDoorFrame", ["ceres_sign"] = "Sign",
        ["ceres_sign_mirrored"] = "MirroredSign", ["crateria_tunnel_length"] = "TunnelLength", ["demon_head_post_mirrored"] = "MirroredDemonHeadPost",
        ["doorway_down"] = "Doorway", ["doorway_left"] = "Doorway", ["doorway_right"] = "Doorway", ["doorway_up"] = "Doorway",
        ["tunnel_doorway_left"] = "Doorway", ["tunnel_doorway_right"] = "Doorway", ["empty_atomic_dome"] = "EmptyDome",
        ["empty_atomic_dome_upside_down"] = "HangingEmptyDome", ["giant_mushroom_cap"] = "MushroomCap", ["giant_mushroom_foot"] = "MushroomFoot",
        ["giant_mushroom_slope_foot"] = "MushroomFoot", ["giant_mushroom_stalk"] = "MushroomStalk", ["giant_mushroom_tall_stalk_left"] = "MushroomStalk",
        ["giant_mushroom_tall_stalk_right"] = "MushroomStalk", ["green_brinstar_lamp"] = "Lamp", ["growing_shutter_housing"] = "ShutterHousing",
        ["hanging_pod"] = "Pod", ["hanging_pod_fitting"] = "PodFitting", ["hanging_pod_link"] = "PodLink", ["laboratory_machine_bottom"] = "MachineBottom",
        ["laboratory_machine_top"] = "MachineTop", ["maridia_pipe_flare"] = "PipeFlare", ["maridia_pipe_flare_upside_down"] = "HangingPipeFlare",
        ["mother_brain_tube_left"] = "TubeLeft", ["mother_brain_tube_right"] = "TubeRight", ["norfair_ceiling_ornament"] = "CeilingOrnament",
        ["norfair_claw"] = "Claw", ["norfair_claw_mirrored"] = "MirroredClaw", ["norfair_pipe_opening"] = "PipeOpening", ["seated_chozo_mirrored"] = "SeatedChozo",
        ["seated_idol"] = "Idol", ["spore_spawn_flower"] = "Flower", ["statues_hallway_lamp"] = "Lamp", ["statues_hallway_lamp_upside_down"] = "HangingLamp",
        ["tourian_bulb"] = "CeilingBulb", ["tourian_post"] = "DomedPost", ["tourian_post_mirrored"] = "MirroredDomedPost",
        ["tourian_post_upside_down"] = "HangingDomedPost", ["warehouse_monster"] = "Monster",
        ["samus_eater_plant"] = "Plant", ["samus_eater_plant_upside_down"] = "HangingPlant",
        ["mother_brain_tank"] = "Tank", ["mother_brain_tank_rim"] = "TankRim", ["mother_brain_escape_door"] = "EscapeDoor", ["phantoon_fight_door"] = "FightDoor",
        ["objective_barrier"] = "Barrier",
    };

    /// <summary>The fixtures the room's rock hides part of where it does, placed before its terrain and named for it.</summary>
    private static readonly HashSet<string> Walled = new(StringComparer.Ordinal) { "pipe_length_upside_down", "pipe_joint_upside_down", "pipe_flange_upside_down", "seated_idol" };

    /// <summary>What the first look of a fixture with several is called, where its data file's first look is not named.</summary>
    private static readonly Dictionary<string, string> FirstLooks = new(StringComparer.Ordinal) { ["mother_brain_tank"] = "intact" };

    /// <summary>The looks of a plant that seizes Samus besides the one it waits in, each shown while its patch is applied.</summary>
    private static readonly string[] PlantLooks = ["teeth_bared", "teeth_peeking", "fangs_out"];

    private static string FixtureName(string definition) => FixtureNames.GetValueOrDefault(definition) ?? RoomJson.Camel(definition);

    /// <summary>Where a fixture is placed: its first cell, or past its far side where its picture is turned that way.</summary>
    private static (int X, int Y) FixtureAt(FixturePlaceData place) =>
        ((place.Column + ((place.Turn & 1) != 0 ? place.Columns : 0)) * Block, (place.Row + ((place.Turn & 2) != 0 ? place.Rows : 0)) * Block);

    private List<FixturePlaceData> FixturePlacesOf(RoomDefinition room, string layout) =>
        _layouts.FixturePlaces.Rooms.GetValueOrDefault(room.Name)?.GetValueOrDefault(layout) ?? [];

    /// <summary>One fixture as placed: what it is called before it is numbered, its entry, and whether part of it is hidden.</summary>
    private sealed record Fixture(string Base, RoomFields Thing, bool Hidden, (int X, int Y, int Width, int Height)? Region, string[] Gone);

    /// <summary>
    /// The fixtures of the room's layouts, each once, present in the versions whose layouts have it: its name, its entry, and
    /// whether part of it is hidden, which places it before the terrain. Partly hidden ones come first, then the doorways, then the
    /// rest, each in the order the extractor found them, the default version's first.
    /// </summary>
    private List<(string Name, RoomFields Thing, bool Hidden)> FixturesOf(RoomDefinition room)
    {
        List<(RoomStateCondition? Condition, RoomStateSettings State)> versions = VersionsOf(room);
        RoomStateSettings basis = Choice(room).Default;
        var exits = _roomDoors[room].ToDictionary(door => ExitName(room, door.Key), door => door.Value, StringComparer.Ordinal);
        foreach ((string name, (int X, int Y, int Width, int Height) group) in FurtherWaysOut(room))
            exits[name] = group;
        var merged = new List<(Fixture Fixture, SortedSet<int> PresentIn)>();
        for (int version = versions.Count - 1; version >= 0; version--)
        {
            (RoomStateCondition? condition, RoomStateSettings state) = versions[version];
            string layout = LayoutOf(room, state);
            List<FixturePlaceData> places = FixturePlacesOf(room, layout);
            List<string> begun = condition is null ? [] : StartPatches(room, condition, state, basis);
            foreach (FixturePlaceData place in places)
            {
                // A version that begins with what leaves none of it applied has none of it.
                if (place.GoneWhileChanged.Intersect(begun).Any())
                    continue;
                foreach (Fixture fixture in FixtureItems(room, place, places, exits))
                {
                    // A doorway of a way out of a door's further blocks that no cap shuts was never made: the old extractor found
                    // none there, and the other doorways are named as they were.
                    if (fixture.Thing["doorway_of"] is string further && FurtherWaysOut(room).FirstOrDefault(each => each.Name == further) is { Name: not null } apart
                        && !_layouts.BlueCaps.Layouts[layout].Any(cap => cap.X * Block >= apart.Group.X - Block && cap.X * Block < apart.Group.X + apart.Group.Width + Block
                            && cap.Y * Block >= apart.Group.Y - Block && cap.Y * Block < apart.Group.Y + apart.Group.Height + Block))
                        continue;
                    string alike = fixture.Base + fixture.Thing;
                    int at = merged.FindIndex(each => each.Fixture.Base + each.Fixture.Thing == alike);
                    if (at < 0)
                        merged.Add((fixture, [version]));
                    else
                        merged[at].PresentIn.Add(version);
                }
            }
        }

        // A doorway the rooms' files were given after the rest, as the one down into Crocomire's room (#5504), comes after them.
        int Order((Fixture Fixture, SortedSet<int> PresentIn) item) => item.Fixture.Hidden ? 0
            : item.Fixture.Base == "Doorway" ? DoorwaysGivenLater.Contains((room, (string)item.Fixture.Thing["definition"]!)) ? 2 : 1 : 3;
        var made = new List<(string Name, RoomFields Thing, bool Hidden)>();
        var coloured = _coloured[room] = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var named = new Dictionary<Fixture, string>();
        var ordered = merged.Select((item, index) => (item, index)).OrderBy(each => Order(each.item))
            .ThenBy(each => each.item.Fixture.Base == "Doorway" ? ((string)each.item.Fixture.Thing["definition"]!)["objects/".Length..].Replace("tunnel_", "", StringComparison.Ordinal) : "", StringComparer.Ordinal)
            .ThenBy(each => each.item.Fixture.Base == "Doorway" ? FixtureAtOf(each.item.Fixture).X : 0)
            .ThenBy(each => each.item.Fixture.Base == "Doorway" ? FixtureAtOf(each.item.Fixture).Y : 0)
            .ThenBy(each => each.index).Select(each => each.item);
        foreach ((Fixture fixture, SortedSet<int> presentIn) in ordered)
        {
            RoomFields thing = fixture.Thing.Copy();
            RoomFields? present = PresentWhen(room, presentIn);
            if (fixture.Gone.Length > 0 && present is not null)
            {
                // One that a version beginning with it gone has none of is there under none of those versions' conditions, in the
                // order of what leaves none of it.
                present = RoomJson.None([.. fixture.Gone.SelectMany(patch => versions.Where(version => version.Condition is not null
                    && StartPatches(room, version.Condition, version.State, basis).Contains(patch)).Select(version => ConditionOf(room, version.Condition!)))]);
            }

            if (LayoutParts.TryGetValue(room, out (string Layout, string[] WaysIn, (int, int, int, int) Part) part))
            {
                // What stands in the part played as a room of its own is there only when the room is entered into it, and what
                // stands in the rest only otherwise.
                RoomFields[] waysIn = [.. part.WaysIn.Select(RoomJson.EnteredAt)];
                RoomFields side = InPart(room, FixtureAtOf(fixture)) ? RoomJson.Any(waysIn) : RoomJson.None(waysIn);
                present = present is null ? side : RoomJson.All([present, side]);
            }

            if (present is not null)
                thing["present_when"] = present;
            string name = Numbered(made.Select(each => each.Name), fixture.Base);
            named[fixture] = name;
            made.Add((name, thing, fixture.Hidden));
        }

        foreach ((Fixture fixture, SortedSet<int> presentIn) in merged.OrderBy(item => item.Fixture.Hidden))
        {
            foreach (int version in presentIn)
            {
                string layout = LayoutOf(room, versions[version].State);
                foreach (string effect in _fixtureColours.Layouts.GetValueOrDefault(layout)?.GetValueOrDefault((string)fixture.Thing["definition"]!.ToString()!.Replace("objects/", "").Replace(".json", "")) ?? [])
                {
                    if (!coloured.TryGetValue(effect, out List<string>? names))
                        coloured[effect] = names = [];
                    if (!names.Contains(named[fixture]))
                        names.Add(named[fixture]);
                }
            }
        }

        return made;
    }

    private static (int X, int Y) FixtureAtOf(Fixture fixture)
    {
        int[] at = [.. ((IReadOnlyList<object>)fixture.Thing["at"]!).Select(value => (int)value)];
        return (at[0], at[1]);
    }

    /// <summary>A name none of <paramref name="taken"/> has: the base, or the base with the first free number after it.</summary>
    private static string Numbered(IEnumerable<string> taken, string name)
    {
        var used = new HashSet<string>(taken, StringComparer.Ordinal);
        string numbered = name;
        for (int number = 2; used.Contains(numbered); number++)
            numbered = name + number.ToString(CultureInfo.InvariantCulture);
        return numbered;
    }

    /// <summary>
    /// What one place of a layout places: a thing, with each look of a plant that seizes Samus a thing of its own; a doorway, naming
    /// the way out it stands in; nothing for a plant's own place, which its thing is told by.
    /// </summary>
    private static List<Fixture> FixtureItems(RoomDefinition room, FixturePlaceData place, List<FixturePlaceData> places, Dictionary<string, (int X, int Y, int Width, int Height)> exits)
    {
        if (place.Kind == "plant")
            return [];
        (int x, int y) = FixtureAt(place);
        string name = place.Name;
        RoomFields Entry() => new() { ["definition"] = $"objects/{name}.json", ["at"] = RoomJson.Numbers(x, y) };
        void Shown(RoomFields thing)
        {
            if (place.Look.Length > 0)
                thing["look"] = place.Look;
            if (place.ShownWhileChanged.Length > 0)
                thing["shown_while_changed"] = place.ShownWhileChanged;
            if (place.HiddenWhileChanged.Count > 0)
                thing["hidden_while_changed"] = RoomJson.Texts(place.HiddenWhileChanged);
        }

        if (place.Kind == "doorway")
        {
            (int dx, int dy, int width, int height) = (place.Column * Block, place.Row * Block, place.Columns * Block, place.Rows * Block);
            string[] ways = [.. exits.Where(exit => exit.Value.X < dx + width && dx < exit.Value.X + exit.Value.Width && exit.Value.Y < dy + height && dy < exit.Value.Y + exit.Value.Height).Select(exit => exit.Key)];
            if (ways.Length > 1)
                throw new InvalidDataException($"{room.Name}: the doorway at ({x}, {y}) stands in {ways.Length} ways out: {string.Join(", ", ways)}.");
            RoomFields doorway = Entry();
            if (ways.Length == 1)
                doorway["doorway_of"] = ways[0];
            Shown(doorway);
            return [new(FixtureName(name), doorway, false, (dx, dy, width, height), [])];
        }

        if (place.PartlyHidden && Walled.Contains(name))
        {
            // The pipes and the idol the room's rock hides half of are placed before the terrain, and named for it.
            return [new("Walled" + FixtureName(place.Pictured), Entry(), true, null, [])];
        }

        FixturePlaceData[] plants = [.. places.Where(plant => plant.Kind == "plant"
            && place.Column <= plant.Column && plant.Column < place.Column + place.Columns && place.Row <= plant.Row && plant.Row < place.Row + place.Rows)];
        if (!place.Moves || plants.Length == 0)
        {
            // One of several looks of one thing is named for its look; one of a row shown in turn, for its number in the row.
            string called = FixtureName(name) + RoomJson.Camel(place.Look.Length > 0 ? place.Look : FirstLooks.GetValueOrDefault(name) ?? "");
            Match row = Regex.Match(place.ShownWhileChanged, @"^.*_(\d+)$");
            if (row.Success)
                called += row.Groups[1].Value;
            RoomFields thing = Entry();
            Shown(thing);
            return [new(called, thing, false, null, [.. place.GoneWhileChanged])];
        }

        if (plants.Length > 1)
            throw new InvalidDataException($"{room.Name}: the plant at ({x}, {y}) holds {plants.Length} plants' places.");
        FixturePlaceData plantPlace = plants[0];
        string patch = $"plant_{plantPlace.Column}_{plantPlace.Row}_{plantPlace.Name.Replace("_plant", "", StringComparison.Ordinal)}";
        RoomFields waiting = Entry();
        waiting["hidden_while_changed"] = RoomJson.Texts(PlantLooks.Select(look => $"{patch}_{look}"));
        var looks = new List<Fixture> { new(FixtureName(name) + "Waiting", waiting, false, null, []) };
        foreach (string look in PlantLooks)
        {
            RoomFields shown = Entry();
            shown["look"] = look;
            shown["shown_while_changed"] = $"{patch}_{look}";
            looks.Add(new(FixtureName(name) + RoomJson.Camel(look), shown, false, null, []));
        }

        return looks;
    }
}
