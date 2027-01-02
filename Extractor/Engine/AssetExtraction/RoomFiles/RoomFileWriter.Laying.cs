using System.Text.RegularExpressions;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The last pass over each room as it is made: what the game lays itself (Game.Rooms.RoomLaying) is folded into what lays it, as
/// the game's rooms say it. A heat's shimmer, burn, pulses and glow are one room_heat; a liquid's waves, quake and bubbling are its
/// settings; an item's Chozo ball, a save station's place play resumes at and an elevator's door and place play begins at are
/// theirs; each way out that is a door is one entry with its caps; and what Rebirth places of its own is given (<see cref="Display"/>,
/// <see cref="RebirthDesign"/>). Each fold takes only what is laid exactly as the game lays it: a thing that differs is an error, as
/// the room would differ.
/// </summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>What a door's cap is made from, by its colour and the way it faces.</summary>
    private static readonly Regex CapDefinition = new(@"^objects/door_cap_(?<colour>[a-z]+)_(?<facing>[a-z]+)\.json$", RegexOptions.Compiled);

    /// <summary>The settings of a cap placed by itself that a door's cap is given as they are.</summary>
    private static readonly string[] CapKept = ["held_shut_by", "held_open_by", "shuts_once_clear", "plain_once", "present_when", "remembered_as", "drawn_nowhere"];

    /// <summary>How far before its doorway a cap stands where it is not told otherwise: in a side wall, and in a floor or a ceiling.</summary>
    private const int SideCap = 16, LevelCap = 32;

    /// <summary>The size of every doorway, in a side wall and in a floor or a ceiling: a way out of another size is no door.</summary>
    private static readonly int[] SideDoorway = [16, 64], LevelDoorway = [64, 16];

    /// <summary>How the name of a way in alone begins, one that no way out of the room it is in leads back through.</summary>
    private const string WayInAlone = "From";

    /// <summary>
    /// A room's file as the room's things were placed, as the game's rooms say it (the room's things folded, and Rebirth's own design
    /// given).
    /// </summary>
    /// <param name="room">The room's file as placed, changed in place.</param>
    /// <param name="path">The room's file under the rooms' folder, without its extension, as "brinstar/big_pink".</param>
    private static void Finish(RoomFields room, string path)
    {
        Heats(room);
        LayLiquids(room);
        Balls(room);
        SavePoints(room);
        Elevators(room);
        CeresDoors(room);
        Doors(room, PlainWays(room), DoorStands.GetValueOrDefault(path), CapsNameTheCapBefore.Contains(path), EveryDoorBeside.Contains(path));
        ShownToDisplay(room, path);
        Rebirths(room, path);
    }

    // ---- What the room's things are ----

    private static RoomFields ThingsOf(RoomFields room) => (RoomFields)room["things"]!;

    private static RoomFields ThingOf(RoomFields things, string name) => (RoomFields)things[name]!;

    private static IEnumerable<(string Name, RoomFields Thing)> Each(RoomFields things) =>
        things.Members.Select(member => (member.Key, (RoomFields)member.Value)).ToList();

    private static string? Text(RoomFields thing, string key) => thing[key] as string;

    private static int Whole(object value) => value switch
    {
        int whole => whole,
        long whole => (int)whole,
        double real => (int)real,
        RoomNumber number => number.Whole,
        _ => throw new InvalidDataException($"{value} is no number."),
    };

    private static double Real(object value) => value switch
    {
        int whole => whole,
        long whole => whole,
        double real => real,
        RoomNumber number => number.Value,
        _ => throw new InvalidDataException($"{value} is no number."),
    };

    private static int[] Place(object value) => [.. ((IReadOnlyList<object>)value).Select(Whole)];

    /// <summary>The number a thing's name ends in, which what it lays has too (RoomLaying.Numbered); empty for none.</summary>
    private static string NumberOf(string name) => name[name.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9').Length..];

    /// <summary>
    /// Takes from the room's things the one named <paramref name="name"/> that <paramref name="owner"/> lays, which it lays as
    /// <paramref name="expected"/>; false where there is no such thing.
    /// </summary>
    /// <exception cref="InvalidDataException">One there by that name is not as it would be laid: the room would differ.</exception>
    private static bool Laid(RoomFields things, string owner, string name, RoomFields expected)
    {
        if (things[name] is not RoomFields found)
            return false;
        if (!Same(found, expected))
            throw new InvalidDataException($"{owner} lays {name} as {expected}, and the room has {found}.");
        things.Remove(name);
        return true;
    }

    /// <summary>Whether two objects hold the same members with the same values, in whatever order.</summary>
    private static bool Same(object? one, object? other)
    {
        if (one is RoomFields a && other is RoomFields b)
            return a.Count == b.Count && a.Members.All(member => b.Has(member.Key) && Same(member.Value, b[member.Key]));
        if (one is IReadOnlyList<object> x && other is IReadOnlyList<object> y)
            return x.Count == y.Count && x.Zip(y).All(pair => Same(pair.First, pair.Second));
        return RoomJson.Alike(one, other);
    }

    /// <summary>The room's things with <paramref name="thing"/>, named <paramref name="name"/>, in the place of the one named <paramref name="at"/>.</summary>
    private static void Replace(RoomFields things, string at, string name, RoomFields thing)
    {
        int place = things.IndexOf(at);
        things.Remove(at);
        things.Insert(place, name, thing);
    }

    /// <summary>A thing's condition as a part is given it, where it has one.</summary>
    private static RoomFields Present(RoomFields thing) => thing["present_when"] is { } when ? new RoomFields { ["present_when"] = when } : new RoomFields();

    private static RoomFields Joined(params RoomFields[] parts)
    {
        var joined = new RoomFields();
        foreach (RoomFields part in parts)
        {
            foreach ((string key, object value) in part.Members)
                joined[key] = value;
        }

        return joined;
    }

    // ---- Heats ----

    /// <summary>The pulses of a room's heat in the order they step, the first three by the setting that names the things they colour (RoomHeat).</summary>
    private static readonly (string Pulse, string Effect, string? Setting)[] HeatPulses =
    [
        ("NorfairForegroundAndHeatPhase", "norfair_foreground_and_heat_phase", "phase_on_things"),
        ("NorfairGreenForegroundHeatGlow", "norfair_green_foreground_heat_glow", "green_on_things"),
        ("NorfairPurpleForegroundHeatGlow", "norfair_purple_foreground_heat_glow", "purple_on_things"),
        ("NorfairDarkForegroundHeatGlow", "norfair_dark_foreground_heat_glow", null),
    ];

    /// <summary>Each heat the room has, its shimmer, its burn, its four pulses and its glow, as one room_heat, which lays them.</summary>
    private static void Heats(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        foreach ((string name, RoomFields thing) in Each(things))
        {
            if (Text(thing, "kind") != "overlay_effect" || Text(thing, "effect_name") != "heat")
                continue;
            string n = NumberOf(name);
            RoomFields when = Present(thing);
            var heat = new RoomFields { ["kind"] = "room_heat" };
            foreach ((string pulse, string effect, string? setting) in HeatPulses)
            {
                object? colours = (things[pulse + n] as RoomFields)?["on_things"];
                if (colours is not null && setting is not null)
                    heat[setting] = colours;
                var expected = new RoomFields { ["kind"] = "colour_effect", ["effect_name"] = effect, ["steps_file"] = $"colours/{{graphics}}/{effect}.json" };
                if (colours is not null && setting is not null)
                    expected["on_things"] = colours;
                if (!Laid(things, name, pulse + n, Joined(expected, when)))
                    throw new InvalidDataException($"The heat {name} has no {pulse + n}.");
            }

            foreach ((string key, object value) in when.Members)
                heat[key] = value;
            if (!Laid(things, name, "Heat" + n, Joined(new RoomFields { ["kind"] = "overlay_effect", ["effect_name"] = "heat", ["damage_hundredths"] = 25, ["among_colours"] = true }, when)))
                throw new InvalidDataException($"The heat {name} has no Heat{n}.");
            if (!Laid(things, name, "HeatGlow" + n, Joined(new RoomFields
                {
                    ["kind"] = "heat_glow", ["glows_with"] = RoomJson.Texts(HeatPulses.Select(each => each.Pulse + n)),
                }, when)))
            {
                throw new InvalidDataException($"The heat {name} has no HeatGlow{n}.");
            }

            string shimmer = "HeatShimmer" + n;
            if (things[shimmer] is not RoomFields found)
                throw new InvalidDataException($"The heat {name} has no {shimmer}.");
            if (!Same(found, Joined(new RoomFields { ["kind"] = "heat_shimmer", ["effect_name"] = "heat_shimmer", ["wave_file"] = "effects/backdrop_wave_heat.json" }, when)))
                throw new InvalidDataException($"The heat {name} lays {shimmer} otherwise than the room has it.");
            Replace(things, shimmer, "RoomHeat" + n, heat);
        }
    }

    // ---- Liquids ----

    /// <summary>
    /// Whether something present under <paramref name="condition"/> is there with what is present under <paramref name="under"/>:
    /// one thing is placed for several versions alike, under the conditions of all of them, or of none where it is in every one.
    /// </summary>
    private static bool HoldsUnder(object? condition, object? under)
    {
        if (condition is null || Same(condition, under))
            return true;
        if (under is RoomFields joined && joined["all"] is IReadOnlyList<object> all && all.Any(part => Same(part, condition)))
            return true;
        return condition is RoomFields any && any["any"] is IReadOnlyList<object> parts && parts.Any(part => HoldsUnder(part, under));
    }

    /// <summary>What a liquid lays: its name, what it is besides its condition, and the setting of the liquid that lays it (RoomLiquid).</summary>
    private static readonly (string Name, Func<RoomFields, RoomFields> Made, Func<RoomFields, (string Key, object Value)> Setting)[] LiquidParts =
    [
        ("BackdropWave", _ => new RoomFields { ["kind"] = "backdrop_wave_effect", ["effect_name"] = "backdrop_wave", ["wave_file"] = "effects/backdrop_wave_water.json" },
            _ => ("waves_backdrop", true)),
        ("LiquidQuake", thing =>
            {
                var quake = new RoomFields { ["kind"] = "rising_liquid_quake", ["starts_when"] = RoomJson.Always(), ["sound"] = "enemy_lavaquake" };
                if (thing["silent"] is true)
                    quake["silent"] = true;
                return quake;
            },
            thing => ("quakes", thing["silent"] is true ? "silent" : "rumbling")),
        ("LavaBubbling", _ => new RoomFields
            {
                ["kind"] = "lava_bubbling", ["starts_when"] = RoomJson.Always(),
                ["sounds"] = RoomJson.Texts(["enemy_lava_bubbling_burst", "enemy_lava_bubbling_falling", "enemy_lava_bubbling_rising"]),
            },
            _ => ("bubbles", true)),
    ];

    /// <summary>
    /// What the liquids lay, the waves of the backdrop, the quake of its rising and the bubbling of lava, as their settings: each
    /// part is the one of every liquid that is there with it.
    /// </summary>
    private static void LayLiquids(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        string[] liquids = [.. Each(things).Where(each => Text(each.Thing, "kind") == "room_liquid").Select(each => each.Name)];
        Dictionary<string, RoomFields> settings = liquids.ToDictionary(name => name, _ => new RoomFields(), StringComparer.Ordinal);
        foreach ((string partName, Func<RoomFields, RoomFields> made, Func<RoomFields, (string Key, object Value)> setting) in LiquidParts)
        {
            foreach ((string name, RoomFields thing) in Each(things))
            {
                if (!name.StartsWith(partName, StringComparison.Ordinal) || NumberOf(name) != name[partName.Length..])
                    continue;
                RoomFields found = thing.Copy();
                object? when = found["present_when"];
                found.Remove("present_when");
                if (!Same(found, made(found)))
                    throw new InvalidDataException($"{name} is not what a liquid lays: {found}.");
                string[] layers = [.. liquids.Where(liquid => HoldsUnder(when, ThingOf(things, liquid)["present_when"]))];
                if (layers.Length == 0)
                    throw new InvalidDataException($"{name} is there with none of the room's liquids.");
                foreach (string liquid in layers)
                {
                    (string key, object value) = setting(found);
                    settings[liquid][key] = value;
                }

                things.Remove(name);
            }
        }

        foreach (string name in liquids)
        {
            RoomFields liquid = ThingOf(things, name);
            var folded = new RoomFields { ["kind"] = liquid["kind"]! };
            foreach (string key in new[] { "water_look", "boiling_look" }.Where(liquid.Has))
                folded[key] = liquid[key]!;
            foreach ((string key, object value) in settings[name].Members)
                folded[key] = value;
            foreach ((string key, object value) in liquid.Members.Where(member => !folded.Has(member.Key)))
                folded[key] = value;
            things[name] = folded;
        }
    }

    // ---- Items' balls ----

    /// <summary>How far the corner of an item's Chozo ball is from the item (PlacedItem.BallCorner).</summary>
    private const int BallCorner = -8;

    /// <summary>The Chozo ball each item lies in, which the item lays at its corner, there while the item has not been taken, as its setting in_ball.</summary>
    private static void Balls(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        foreach ((string name, RoomFields item) in Each(things))
        {
            if (Text(item, "definition")?.StartsWith("items/", StringComparison.Ordinal) != true || !item.Has("remembered_as"))
                continue;
            int[] at = Place(item["at"]!);
            List<object> corner = RoomJson.Numbers(at[0] + BallCorner, at[1] + BallCorner);
            RoomFields notTaken = RoomJson.None([RoomJson.Fact((string)item["remembered_as"]!)]);
            string? shell = Each(things).Where(each => Text(each.Thing, "definition") == "objects/item_shell.json" && Same(each.Thing["at"], corner)
                    && (Same(each.Thing["present_when"], notTaken) || ((each.Thing["present_when"] as RoomFields)?["all"] as IReadOnlyList<object> ?? []).Any(part => Same(part, notTaken))))
                .Select(each => each.Name).FirstOrDefault();
            if (shell is null)
                continue;
            RoomFields found = ThingOf(things, shell);
            object when = found["present_when"]!;
            object? there = item["present_when"];
            List<object> others = Same(when, notTaken) ? [] : [.. (IReadOnlyList<object>)((RoomFields)when)["all"]!];
            if (!Same(when, notTaken) && (others.Count != 2 || !others.Any(part => Same(part, notTaken))))
                throw new InvalidDataException($"The ball {shell} of {name} is there as no ball is: {when}.");
            object? ballWhen = others.FirstOrDefault(part => !Same(part, notTaken));
            if (ballWhen is not null && Same(ballWhen, there))
                ballWhen = null;
            if (!Same(found, new RoomFields { ["definition"] = "objects/item_shell.json", ["at"] = corner, ["present_when"] = when })
                || (ballWhen is null && !Same(when, notTaken) && there is null))
            {
                throw new InvalidDataException($"The ball {shell} of {name} is not what the item lays: {found}.");
            }

            things.Remove(shell);
            var folded = new RoomFields();
            foreach (string key in new[] { "definition", "at" }.Where(item.Has))
                folded[key] = item[key]!;
            folded["in_ball"] = true;
            if (ballWhen is not null)
                folded["ball_when"] = ballWhen;
            foreach ((string key, object value) in item.Members.Where(member => !folded.Has(member.Key)))
                folded[key] = value;
            things[name] = folded;
        }
    }

    // ---- Save stations ----

    /// <summary>The size of a save station, in pixels.</summary>
    private static readonly (int Width, int Height) SaveStationSize = (16, 48);

    /// <summary>The place a game saved at a station resumes at, which the station lays at its middle.</summary>
    private static void SavePoints(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        foreach ((string name, RoomFields station) in Each(things))
        {
            if (Text(station, "resumes_at") is not { } point || Text(station, "definition") != "objects/save_station.json")
                continue;
            int[] at = Place(station["at"]!);
            Laid(things, name, point, new RoomFields
            {
                ["kind"] = "entry_point", ["at"] = RoomJson.Numbers(at[0] + SaveStationSize.Width / 2, at[1] + SaveStationSize.Height / 2), ["places_view"] = true,
            });
        }
    }

    // ---- Elevators ----

    /// <summary>
    /// The door of an elevator's shaft: its size, how far above where rides through it arrive it lies, of one that leads up and of
    /// one that leads down, and where Samus arriving through it is put (Elevator); how far above the blocks it rests on the place
    /// play begins at is.
    /// </summary>
    private const int ElevatorDoorWidth = 32, ElevatorDoorHeight = 16, UpperDoorAboveArrival = 24, LowerDoorAboveArrival = 80, BeginsAboveRest = 24;

    /// <summary>The door of each elevator's shaft and the place play begins at on it, which the elevator lays, as its settings.</summary>
    private static void Elevators(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        foreach ((string name, RoomFields elevator) in Each(things))
        {
            if (Text(elevator, "definition") != "objects/elevator.json")
                continue;
            int x = Place(elevator["at"]!)[0];
            bool down = elevator["goes_down"] is true;
            int arrives = elevator["arrives_at_y"] is { } y ? Whole(y) : 0;
            List<object> doorAt = RoomJson.Numbers(x - ElevatorDoorWidth / 2, arrives - (down ? LowerDoorAboveArrival : UpperDoorAboveArrival));
            var settings = new RoomFields();
            foreach ((string way, RoomFields door) in Each(things))
            {
                if (Text(door, "kind") != "door" || !Same(door["at"], doorAt) || !Same(door["size"], RoomJson.Numbers(ElevatorDoorWidth, ElevatorDoorHeight)))
                    continue;
                Laid(things, name, way, new RoomFields
                {
                    ["kind"] = "door", ["at"] = doorAt, ["size"] = RoomJson.Numbers(ElevatorDoorWidth, ElevatorDoorHeight),
                    ["leads_to_room"] = door["leads_to_room"]!, ["leads_to_exit"] = door["leads_to_exit"]!,
                    ["arrival_offset"] = down ? RoomJson.Numbers(16, -24) : RoomJson.Numbers(16, 40), ["travel"] = down ? "down" : "up",
                });
                settings["way_out"] = way;
                settings["leads_to_room"] = door["leads_to_room"]!;
                settings["leads_to_exit"] = door["leads_to_exit"]!;
                break;
            }

            if (elevator["rests_on"] is { } restsOn)
            {
                int[] rest = Place(restsOn);
                List<object> begins = RoomJson.Numbers(rest[0] + rest[2] / 2, rest[1] - BeginsAboveRest);
                foreach ((string point, RoomFields thing) in Each(things))
                {
                    if (Text(thing, "kind") != "entry_point" || !Same(thing["at"], begins))
                        continue;
                    int[] at = Place(begins);
                    var expected = new RoomFields { ["kind"] = "entry_point", ["at"] = begins, ["places_view"] = true };
                    (int viewX, int viewY) = (at[0] / Screen * Screen, at[1] / Screen * Screen);
                    if ((viewX, viewY) != (0, 0))
                        expected["view_at"] = RoomJson.Numbers(viewX, viewY);
                    Laid(things, name, point, expected);
                    settings["begins_at"] = point;
                    break;
                }
            }

            // Every elevator takes its turn among the enemies, whatever its room says.
            var folded = new RoomFields();
            foreach (string key in new[] { "definition", "at", "goes_down" }.Where(elevator.Has))
                folded[key] = elevator[key]!;
            foreach ((string key, object value) in settings.Members)
                folded[key] = value;
            foreach ((string key, object value) in elevator.Members.Where(member => !folded.Has(member.Key) && member.Key != "turns_with_enemies"))
                folded[key] = value;
            things[name] = folded;
        }
    }

    // ---- Ceres's doors ----

    /// <summary>
    /// Where the sliding door of a door of the Ceres station stands from its way out's corner, by its definition, and the way the
    /// door faces (Game.Rooms.CeresDoor): one facing left, one facing right, and Ridley's, which faces right a tile nearer.
    /// </summary>
    private static readonly Dictionary<string, ((int X, int Y) Offset, string Facing)> SlidingDoors = new(StringComparer.Ordinal)
    {
        ["objects/ceres_door_left.json"] = ((-16, 31), "left"),
        ["objects/ceres_door_right.json"] = ((32, 31), "right"),
        ["objects/ceres_ridley_room_door.json"] = ((16, 31), "right"),
    };

    /// <summary>
    /// Each way out of the Ceres station that a sliding door shuts made one entry of the room with it (Game.Rooms.CeresDoor), which
    /// lays the way out among the ways out by its name and the sliding door where it stood, taking its turn among the enemies.
    /// </summary>
    private static void CeresDoors(RoomFields room)
    {
        RoomFields things = ThingsOf(room);
        string[] order = [.. Each(things).Where(each => Text(each.Thing, "kind") == "door").Select(each => each.Name)];
        var made = new List<(string Way, string Name, RoomFields Entry)>();
        foreach ((string name, RoomFields door) in Each(things))
        {
            if (Text(door, "definition") is not { } definition || !SlidingDoors.TryGetValue(definition, out var slide))
                continue;
            ((int X, int Y) offset, string facing) = slide;
            int[] at = Place(door["at"]!);
            string? way = order.FirstOrDefault(each => things[each] is RoomFields exit && FacingOf(exit) == facing
                && Place(exit["at"]!) is var e && e[0] + offset.X == at[0] && e[1] + offset.Y == at[1]);
            if (way is null)
                continue;
            // One set otherwise than a door lays its sliding door, as the wall of the elevator's room once Ridley is beaten, is a thing of its own.
            string[] settings = [.. door.Keys.Where(key => key is not ("definition" or "at"))];
            if (made.Any(each => each.Way == way) || door["turns_with_enemies"] is not true
                || settings.Any(key => key is not ("turns_with_enemies" or "held_shut_by" or "present_when")))
            {
                continue;
            }

            RoomFields exitOf = ThingOf(things, way);
            var entry = new RoomFields { ["kind"] = "ceres_door", ["at"] = exitOf["at"]!, ["sliding_door"] = name };
            if (door["present_when"] is { } present)
                entry["sliding_door_present_when"] = present;
            if (definition == "objects/ceres_ridley_room_door.json")
                entry["of_ridleys_room"] = true;
            if (door["held_shut_by"] is { } held)
                entry["held_shut_by"] = held;
            if (facing != "right")
                entry["facing"] = facing;
            entry["way_out"] = way;
            entry["leads_to_room"] = exitOf["leads_to_room"]!;
            entry["leads_to_exit"] = exitOf["leads_to_exit"]!;
            CarryExit(exitOf, entry, facing);
            made.Add((way, name, entry));
        }

        if (made.Count == 0)
            return;
        string[] ways = [.. order.Where(way => made.Any(each => each.Way == way))];
        if (!ways.SequenceEqual(ways.Order(StringComparer.Ordinal)))
            throw new InvalidDataException($"The ways out of the Ceres station {string.Join(", ", ways)} are not in the order of their names, which their doors lay them in.");
        foreach ((string way, string name, RoomFields entry) in made)
        {
            things.Remove(way);
            Replace(things, name, "Door" + way, entry);
        }
    }

    /// <summary>What a way out's entry carries of it: how Samus is moved through it where that is not the standard, and its other facts.</summary>
    private static void CarryExit(RoomFields exit, RoomFields entry, string facing)
    {
        foreach (string key in new[] { "samus_step", "shows_tiles_through", "exchanges_explored_maps" })
        {
            if (exit[key] is { } value && !(key == "samus_step" && Real(value) == StandardStep(facing)))
                entry[key] = value;
        }
    }

    /// <summary>How far Samus moves on each update of a door's scroll where the door says nothing of it (Game.Rooms.RoomDoor).</summary>
    private static double StandardStep(string facing) => facing switch
    {
        "down" => 1.5,
        "up" => 1.75,
        _ => 0.78125,
    };

    // ---- Standard doors ----

    /// <summary>The way a way out faces into its room, as a room's file writes it.</summary>
    private static string FacingOf(RoomFields exit) => (Text(exit, "travel") ?? "right") switch
    {
        "left" => "right",
        "right" => "left",
        "up" => "down",
        "down" => "up",
        var other => throw new InvalidDataException($"A way out travels {other}."),
    };

    private static (int Across, int Down) IntoRoom(string facing) => facing switch
    {
        "right" => (1, 0),
        "left" => (-1, 0),
        "down" => (0, 1),
        "up" => (0, -1),
        _ => throw new InvalidDataException($"No way faces {facing}."),
    };

    /// <summary>
    /// The ways out that are no door: those of any other size than a doorway's, as a way in alone, and those that lead to a way in
    /// alone, as a sand fall does.
    /// </summary>
    private static HashSet<string> PlainWays(RoomFields room)
    {
        var plain = new HashSet<string>(StringComparer.Ordinal);
        foreach ((string name, RoomFields thing) in Each(ThingsOf(room)))
        {
            if (Text(thing, "kind") != "door")
                continue;
            int[] size = thing["size"] is { } given ? Place(given) : SideDoorway;
            int[] doorway = FacingOf(thing) is "left" or "right" ? SideDoorway : LevelDoorway;
            if (!size.SequenceEqual(doorway) || (Text(thing, "leads_to_exit") ?? "").StartsWith(WayInAlone, StringComparison.Ordinal))
                plain.Add(name);
        }

        return plain;
    }

    /// <summary>
    /// The caps that shut a way out: those that close behind it, and those that close behind none and stand before its doorway,
    /// facing its way, nearer it than any other door's.
    /// </summary>
    private static List<string> CapsOf(RoomFields things, string name, RoomFields exit, IReadOnlyList<string> exits)
    {
        string facing = FacingOf(exit);
        var found = new List<string>();
        foreach ((string capName, RoomFields cap) in Each(things))
        {
            Match match = CapDefinition.Match(Text(cap, "definition") ?? "");
            if (!match.Success || match.Groups["facing"].Value != facing)
                continue;
            if (Text(cap, "closes_behind_entry") == name)
                found.Add(capName);
            else if (!cap.Has("closes_behind_entry") && NearestDoor(things, cap, exits) == name)
                found.Add(capName);
        }

        return found;
    }

    /// <summary>The way out a cap that closes behind none stands nearest before, in line with its doorway and facing its way.</summary>
    private static string? NearestDoor(RoomFields things, RoomFields cap, IReadOnlyList<string> exits)
    {
        string facing = CapDefinition.Match((string)cap["definition"]!).Groups["facing"].Value;
        (int across, int down) = IntoRoom(facing);
        (int Distance, string Name)? best = null;
        foreach (string name in exits)
        {
            RoomFields exit = ThingOf(things, name);
            if (FacingOf(exit) != facing)
                continue;
            int[] at = Place(cap["at"]!), door = Place(exit["at"]!);
            int distance = (at[0] - door[0]) * across + (at[1] - door[1]) * down;
            if (distance > 0 && (at[0] - door[0]) * down == 0 && (at[1] - door[1]) * across == 0 && (best is null || distance < best.Value.Distance))
                best = (distance, name);
        }

        return best?.Name;
    }

    /// <summary>A cap placed by itself, as a part of its door.</summary>
    private static RoomFields PartOf(RoomFields cap, RoomFields exit)
    {
        Match match = CapDefinition.Match((string)cap["definition"]!);
        var part = new RoomFields { ["kind"] = "door_cap" };
        if (match.Groups["colour"].Value != "blue")
            part["colour"] = match.Groups["colour"].Value;
        string facing = FacingOf(exit);
        (int across, int down) = IntoRoom(facing);
        int[] at = Place(cap["at"]!), door = Place(exit["at"]!);
        int distance = (at[0] - door[0]) * across + (at[1] - door[1]) * down;
        if (distance != (facing is "left" or "right" ? SideCap : LevelCap))
            part["distance"] = distance;
        if (!cap.Has("closes_behind_entry"))
            part["closes_behind"] = false;
        foreach (string key in CapKept.Where(cap.Has))
            part[key] = cap[key]!;
        return part;
    }

    /// <summary>
    /// The ways out of a room in the order the game lays them (Game.Rooms.RoomLaying), as its ways out stand among its things: a
    /// plain way out where it stands; a door's way out laid straight after its entry where it is laid beside it, or else, as an
    /// elevator's, before the first of the ways out then in the room whose name comes after its own, or after the last. With
    /// <paramref name="upto"/>, only the doors up to that entry are laid.
    /// </summary>
    private static List<string> WaysOutLaid(IReadOnlyList<(string Name, RoomFields Thing)> order, ISet<string> beside, string? upto = null)
    {
        var children = order.Select(each => each.Name).ToList();
        var ways = new HashSet<string>(order.Where(each => Text(each.Thing, "kind") == "door").Select(each => each.Name), StringComparer.Ordinal);
        foreach ((string name, RoomFields thing) in order)
        {
            string way;
            if (Text(thing, "kind") == "standard_door")
            {
                way = (string)thing["way_out"]!;
                if (beside.Contains(way) || !thing.Has("parts"))
                {
                    children.Insert(children.IndexOf(name) + 1, way);
                    ways.Add(way);
                    if (name == upto)
                        break;
                    continue;
                }
            }
            else if (Text(thing, "definition") == "objects/elevator.json" && Text(thing, "way_out") is { } elevated)
            {
                way = elevated;
            }
            else
            {
                continue;
            }

            string[] standing = [.. children.Where(ways.Contains)];
            string? later = standing.FirstOrDefault(other => string.CompareOrdinal(way, other) < 0);
            children.Insert(later is not null ? children.IndexOf(later) : standing.Length > 0 ? children.IndexOf(standing[^1]) + 1 : children.Count, way);
            ways.Add(way);
            if (name == upto)
                break;
        }

        return [.. children.Where(ways.Contains)];
    }

    /// <summary>A door's caps that cannot be laid where they stood from where its entry stands.</summary>
    private sealed class CapsApart(string door, string message) : Exception(message)
    {
        public string Door { get; } = door;
    }

    /// <summary>
    /// Each way out that is a door, with its caps, made one entry of the room (Game.Rooms.StandardDoor): it stands where one of its
    /// caps stood, its way out among the room's ways out by its name; or, where that would lay the ways out in another order than
    /// theirs, where its way out stood, its way out beside it, and its caps after what each came after. A way out that is no door,
    /// as a sand fall's, stays as it is.
    /// </summary>
    /// <summary>
    /// Rebirth's own design: doors whose entry stands at a later one of their caps than the first, by the room and the door's way out,
    /// as the rooms' files were folded by hand before they were made (#4531). Where an entry stands among the room's things lays
    /// nothing differently: it does nothing of itself.
    /// </summary>
    private static readonly Dictionary<string, Dictionary<string, string>> DoorStands = new(StringComparer.Ordinal)
    {
        ["crateria/pit"] = new(StringComparer.Ordinal) { ["ToClimb"] = "BlueCap" },
    };

    /// <summary>
    /// Rebirth's own design: rooms whose caps, laid after another door's cap, name that cap and not what it was laid after, as the
    /// rooms' files were first folded by hand (#4531). Either lays the caps in the same place.
    /// </summary>
    private static readonly HashSet<string> CapsNameTheCapBefore = new(StringComparer.Ordinal) { "maridia/plasma_spark" };

    /// <summary>
    /// Rebirth's own design: rooms each of whose doors with caps is laid beside its way out, as the rooms' files were folded by hand
    /// (#4531). It lays the doors' ways out and caps in the same places.
    /// </summary>
    private static readonly HashSet<string> EveryDoorBeside = new(StringComparer.Ordinal) { "crateria/west_ocean" };

    private static void Doors(RoomFields room, HashSet<string> plain, Dictionary<string, string>? standsAt, bool namesCapBefore, bool everyBeside)
    {
        RoomFields things = ThingsOf(room);
        string[] exits = [.. Each(things).Where(each => Text(each.Thing, "kind") == "door" && !plain.Contains(each.Name)).Select(each => each.Name)];
        // The door an elevator lays comes among the ways out where it is laid, which the doors are not laid to keep.
        var elevated = new HashSet<string>(Each(things).Where(each => Text(each.Thing, "definition") == "objects/elevator.json" && each.Thing.Has("way_out"))
            .Select(each => (string)each.Thing["way_out"]!), StringComparer.Ordinal);
        string[] order = [.. Each(things).Where(each => Text(each.Thing, "kind") == "door").Select(each => each.Name)];
        Dictionary<string, List<string>> capped = exits.ToDictionary(name => name, name => CapsOf(things, name, ThingOf(things, name), exits), StringComparer.Ordinal);
        var entries = new Dictionary<string, RoomFields>(StringComparer.Ordinal);
        foreach (string name in exits)
        {
            RoomFields exit = ThingOf(things, name);
            var entry = new RoomFields { ["kind"] = "standard_door", ["at"] = exit["at"]! };
            if (capped[name].Count == 0)
                entry["no_cap"] = true;
            if (FacingOf(exit) != "right")
                entry["facing"] = FacingOf(exit);
            entry["way_out"] = name;
            entry["leads_to_room"] = exit["leads_to_room"]!;
            entry["leads_to_exit"] = exit["leads_to_exit"]!;
            CarryExit(exit, entry, FacingOf(exit));
            if (!exit.Has("samus_step"))
            {
                // A way out no door arrives at says nothing of how Samus is moved through it, and its door moves her not at all.
                entry["samus_step"] = 0;
            }

            entries[name] = entry;
        }

        // Which of its caps' places each door laid where its caps are stands at: the first, unless its caps cannot be laid from there.
        Dictionary<string, int> stands = exits.ToDictionary(name => name, _ => 0, StringComparer.Ordinal);
        foreach ((string door, string cap) in standsAt ?? [])
        {
            int at = capped.TryGetValue(door, out List<string>? caps) ? caps.IndexOf(cap) : -1;
            stands[door] = at >= 0 ? at : throw new InvalidDataException($"The door {door} is to stand at its cap {cap}, and has no cap of that name.");
        }
        var everyPart = new HashSet<string>(capped.Values.SelectMany(caps => caps), StringComparer.Ordinal);

        // The room's things in the order they are to stand once laid: an entry where it stands, each cap where it stood.
        List<string> Target(ISet<string> beside)
        {
            var wanted = new List<string>();
            foreach (string thingName in things.Keys)
            {
                if (entries.ContainsKey(thingName))
                {
                    if (beside.Contains(thingName) || capped[thingName].Count == 0)
                        wanted.Add("Door" + thingName);
                    continue;
                }

                string? door = capped.FirstOrDefault(each => each.Value.Count > 0 && each.Value[stands[each.Key]] == thingName && !beside.Contains(each.Key)).Key;
                if (door is not null)
                    wanted.Add("Door" + door);
                wanted.Add(thingName);
            }

            return wanted;
        }

        // The room's things with each door one entry, its caps parts of it, each told what it comes after where the game would
        // otherwise lay it elsewhere: a part that names nothing comes straight after the entry, or after the last such part before
        // it; one that names a thing comes after the last laid straight after that thing, or after it.
        RoomFields Lay(ISet<string> beside)
        {
            List<string> wanted = Target(beside);
            var made = new RoomFields();
            foreach (string thingName in wanted)
            {
                if (everyPart.Contains(thingName))
                    continue;
                if (thingName.StartsWith("Door", StringComparison.Ordinal) && entries.ContainsKey(thingName["Door".Length..]))
                {
                    string exitName = thingName["Door".Length..];
                    RoomFields entry = entries[exitName].Copy();
                    if (beside.Contains(exitName) && capped[exitName].Count > 0)
                    {
                        var sided = new RoomFields();
                        foreach (string key in new[] { "kind", "at", "facing", "no_cap" }.Where(entry.Has))
                            sided[key] = entry[key]!;
                        sided["way_out"] = exitName;
                        sided["way_out_beside"] = true;
                        foreach ((string key, object value) in entry.Members.Where(member => !sided.Has(member.Key)))
                            sided[key] = value;
                        entry = sided;
                    }

                    made[thingName] = entry;
                    continue;
                }

                RoomFields thing = ThingOf(things, thingName);
                if (CapDefinition.IsMatch(Text(thing, "definition") ?? "") && Text(thing, "closes_behind_entry") is { } behind && !entries.ContainsKey(behind))
                {
                    // A cap of no door of the room closes behind nothing.
                    thing = thing.Copy();
                    thing.Remove("closes_behind_entry");
                }

                made[thingName] = thing;
            }

            // Lays the parts as the game does, each told what it comes after so that it comes where it is wanted.
            var laid = made.Keys.ToList();
            var lastAfter = new Dictionary<string, string>(StringComparer.Ordinal);
            // What each cap laid so far was laid after, by its name; null for one laid straight after its entry or the cap before.
            var anchors = new Dictionary<string, string?>(StringComparer.Ordinal);
            foreach (string entryName in made.Keys.ToList())
            {
                string exitName = entryName.StartsWith("Door", StringComparison.Ordinal) ? entryName["Door".Length..] : "";
                if (!entries.ContainsKey(exitName) || capped[exitName].Count == 0)
                    continue;
                string last = entryName;
                var parts = new RoomFields();
                foreach (string capName in capped[exitName])
                {
                    // What it is to come straight after once all is laid. Where that is not laid yet, a door laid beside its way out
                    // takes the nearest before it that is, what is laid later coming between them as the game lays it; any other
                    // door stands at another of its caps first.
                    string before = wanted[wanted.IndexOf(capName) - 1];
                    if (!laid.Contains(before) && beside.Contains(exitName))
                        before = wanted[..wanted.IndexOf(capName)].Last(thing => laid.Contains(thing));
                    RoomFields part = PartOf(ThingOf(things, capName), ThingOf(things, exitName));
                    string? after;
                    string behind;
                    if (before == last)
                    {
                        after = null;
                        behind = last;
                    }
                    else
                    {
                        // It names the thing it comes after. Where that is a cap laid after something that is no cap, it names that
                        // thing, after the last laid after which it then comes, or failing that the cap itself, where nothing is laid
                        // after it yet; in a room whose caps name the cap before them, the other way round.
                        bool Names(string thing) => laid.Contains(thing) && lastAfter.GetValueOrDefault(thing, thing) == before;
                        string? anchor = anchors.GetValueOrDefault(before) is { } beneath && !everyPart.Contains(beneath) ? beneath : null;
                        string?[] tried = namesCapBefore ? [before, anchor] : [anchor, before];
                        after = tried.FirstOrDefault(thing => thing is not null && Names(thing));
                        if (after is null)
                            throw new CapsApart(exitName, $"The cap {capName} of {exitName} cannot be laid straight after {before}.");
                        behind = before;
                        var told = new RoomFields();
                        foreach (string key in new[] { "kind", "colour", "distance" }.Where(part.Has))
                            told[key] = part[key]!;
                        told["after"] = after;
                        foreach ((string key, object value) in part.Members.Where(member => !told.Has(member.Key)))
                            told[key] = value;
                        part = told;
                    }

                    laid.Insert(laid.IndexOf(behind) + 1, capName);
                    if (after is null)
                        last = capName;
                    string place = after ?? entryName;
                    if (!lastAfter.TryGetValue(place, out string? end) || laid.IndexOf(end) < laid.IndexOf(capName))
                        lastAfter[place] = capName;
                    anchors[capName] = after;
                    parts[capName] = part;
                }

                ((RoomFields)made[entryName]!)["parts"] = parts;
            }

            bool IsEntry(string name) => made[name] is RoomFields thing && Text(thing, "kind") == "standard_door";
            if (!laid.Where(name => !IsEntry(name)).SequenceEqual(wanted.Where(name => !made.Has(name) || !IsEntry(name))))
                throw new InvalidDataException($"The doors' caps would be laid in another order than they stood: {string.Join(", ", laid)} for {string.Join(", ", wanted)}.");
            return made;
        }

        List<string> Ways(RoomFields made, ISet<string> beside, string? upto = null) =>
            [.. WaysOutLaid([.. Each(made)], beside, upto).Where(way => !elevated.Contains(way))];

        // Going through the room's doors in order, a door is laid beside its way out where laying it among the ways out laid so far
        // by its name would put it out of their order.
        var besides = new HashSet<string>(everyBeside ? exits.Where(exit => capped[exit].Count > 0) : [], StringComparer.Ordinal);
        var names = things.Keys.ToList();
        foreach (string name in exits.OrderBy(exit => names.IndexOf(capped[exit].Count > 0 ? capped[exit][0] : exit)))
        {
            if (capped[name].Count == 0)
                continue;
            List<string> laidSoFar;
            while (true)
            {
                try
                {
                    laidSoFar = Ways(Lay(besides), besides, "Door" + name);
                    break;
                }
                catch (CapsApart apart)
                {
                    if (besides.Contains(apart.Door))
                        throw;
                    if (stands[apart.Door] + 1 < capped[apart.Door].Count)
                        stands[apart.Door]++;
                    else
                        besides.Add(apart.Door); // Its caps cannot be laid where they stood from any of their places: it stands where its way out stood.
                }
            }

            if (!laidSoFar.SequenceEqual(order.Where(laidSoFar.Contains)))
                besides.Add(name);
        }

        bool kept;
        while (true)
        {
            try
            {
                kept = Ways(Lay(besides), besides).SequenceEqual(order);
                break;
            }
            catch (CapsApart apart)
            {
                // Its entry stands at the place of its next cap, or where its way out stood.
                if (besides.Contains(apart.Door))
                    throw;
                if (stands[apart.Door] + 1 < capped[apart.Door].Count)
                    stands[apart.Door]++;
                else
                    besides.Add(apart.Door);
            }
        }

        if (!kept)
            throw new InvalidDataException($"No laying of the doors keeps the ways out in their order: {string.Join(", ", order)}.");
        room["things"] = Lay(besides);
    }

    // ---- Rebirth's own design ----

    private static object Read(global::Engine.Json.JsonValue value) => RoomJson.FromJson(value);

    /// <summary>What Rebirth places in the room for a display wider than the cartridge's (<see cref="Display"/>), each after what it comes after.</summary>
    private static void ShownToDisplay(RoomFields room, string path)
    {
        if (Display[path] is not global::Engine.Json.JsonArray entries)
            return;
        var listed = new HashSet<string>(entries.Items.Select(entry => ((global::Engine.Json.JsonText)((global::Engine.Json.JsonArray)entry).Items[1]).Value), StringComparer.Ordinal);
        RoomFields things = ThingsOf(room);
        foreach (global::Engine.Json.JsonValue entry in entries.Items)
        {
            IReadOnlyList<global::Engine.Json.JsonValue> parts = ((global::Engine.Json.JsonArray)entry).Items;
            string? after = parts[0] is global::Engine.Json.JsonText text ? text.Value : null;
            string name = ((global::Engine.Json.JsonText)parts[1]).Value;
            if (things.Has(name))
                throw new InvalidDataException($"{path} has a {name} already.");
            if (after is not null && !things.Has(after))
                throw new InvalidDataException($"{path} has no {after}, which {name} comes after.");
            int at = after is null ? 0 : things.IndexOf(after) + 1;
            // What came after the same thing comes before this, in the order the table lists them.
            var keys = things.Keys.ToList();
            while (at < keys.Count && listed.Contains(keys[at]))
                at++;
            things.Insert(at, name, Read(parts[2]));
        }
    }

    /// <summary>What Rebirth gives the room of its own design (<see cref="RebirthDesign"/>): its settings, its versions', its things' and the things it places.</summary>
    private static void Rebirths(RoomFields room, string path)
    {
        static IEnumerable<IReadOnlyList<global::Engine.Json.JsonValue>> Rows(global::Engine.Json.JsonValue? table) =>
            table is global::Engine.Json.JsonArray rows ? rows.Items.Select(row => ((global::Engine.Json.JsonArray)row).Items) : [];
        static string TextOf(global::Engine.Json.JsonValue value) => ((global::Engine.Json.JsonText)value).Value;

        foreach (IReadOnlyList<global::Engine.Json.JsonValue> row in Rows(((global::Engine.Json.JsonObject)RebirthDesign["rooms"]!)[path]))
        {
            room.Remove(TextOf(row[1]));
            room.Insert(room.IndexOf(TextOf(row[0])) + 1, TextOf(row[1]), Read(row[2]));
        }

        if (((global::Engine.Json.JsonObject)RebirthDesign["versions"]!)[path] is global::Engine.Json.JsonObject versions)
        {
            foreach ((string version, global::Engine.Json.JsonValue settings) in versions.Members)
            {
                RoomFields given = (RoomFields)((RoomFields)room["versions"]!)[version]!;
                foreach ((string key, object value) in ((RoomFields)Read(settings)).Members)
                    given[key] = value;
            }
        }

        RoomFields things = ThingsOf(room);
        if (((global::Engine.Json.JsonObject)RebirthDesign["settings"]!)[path] is global::Engine.Json.JsonObject settingsOf)
        {
            foreach ((string name, global::Engine.Json.JsonValue table) in settingsOf.Members)
            {
                if (things[name] is not RoomFields thing)
                    throw new InvalidDataException($"{path} has no {name} to give its settings.");
                var waiting = Rows(table).ToList();
                while (waiting.Count > 0)
                {
                    // One that comes after another given here waits for it.
                    var ready = waiting.Where(row => thing.Has(TextOf(row[0]))).ToList();
                    if (ready.Count == 0)
                        throw new InvalidDataException($"{path}: {name} has nothing for its settings to come after.");
                    foreach (IReadOnlyList<global::Engine.Json.JsonValue> row in ready)
                    {
                        thing.Remove(TextOf(row[1]));
                        thing.Insert(thing.IndexOf(TextOf(row[0])) + 1, TextOf(row[1]), Read(row[2]));
                        waiting.Remove(row);
                    }
                }
            }
        }

        foreach (IReadOnlyList<global::Engine.Json.JsonValue> row in Rows(((global::Engine.Json.JsonObject)RebirthDesign["things"]!)[path]))
        {
            string after = TextOf(row[0]), name = TextOf(row[1]);
            if (things.Has(name) || !things.Has(after))
                throw new InvalidDataException($"{path} has a {name} already, or no {after} for it to come after.");
            things.Insert(things.IndexOf(after) + 1, name, Read(row[2]));
        }

        foreach (IReadOnlyList<global::Engine.Json.JsonValue> row in Rows(((global::Engine.Json.JsonObject)RebirthDesign["order"]!)[path]))
        {
            string after = TextOf(row[0]);
            string[] names = [.. ((global::Engine.Json.JsonArray)row[1]).Items.Select(TextOf)];
            if (!things.Has(after) || names.Any(name => !things.Has(name)))
                throw new InvalidDataException($"{path} has no {after}, or not all of {string.Join(", ", names)}.");
            var moved = names.Select(name => (name, things[name]!)).ToList();
            foreach (string name in names)
                things.Remove(name);
            int at = things.IndexOf(after) + 1;
            foreach ((string name, object thing) in moved)
                things.Insert(at++, name, thing);
        }
    }
}
