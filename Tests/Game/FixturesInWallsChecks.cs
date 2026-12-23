using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Tests;

/// <summary>
/// Checks of the still things set in rooms' walls and floors, each one picture where the cartridge drew it with wall
/// tiles, turned over where the cartridge's blocks were.
/// </summary>
public sealed class FixturesInWallsChecks
{
    /// <summary>
    /// The crates heaped up in Draygon's room are one picture, placed ten times over open cells that show nothing of their
    /// own, each drawn over those it stands before; the one block seen of the eleventh stays the room's (#5590).
    /// </summary>
    [Check]
    public void TheCratesOfDraygonsRoomAreOnePictureLaidOverEachOther()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/draygon.room", "ToThePrecious");
        play.Run(1);
        (int Column, int Row)[] crates = [(16, 4), (25, 4), (24, 6), (21, 5), (20, 6), (19, 8), (20, 9), (16, 8), (15, 9), (16, 10)];
        for (int at = 0; at < crates.Length; at++)
            Shows(room, Named(at), crates[at].Column, crates[at].Row, ["oo", "oo"], "objects/crate/draygon/crate.png");
        foreach ((int behind, int before) in new[] { (3, 4), (5, 6), (7, 8), (8, 9) })
            Expect.True(room.GetNode(Named(behind)).GetIndex() < room.GetNode(Named(before)).GetIndex(), $"{Named(before)} is drawn over {Named(behind)}");
        Expect.Equal("tiles/draygon/279.png", room.Terrain.PictureShownAt(7, 19));

        static string Named(int at) => at == 0 ? "Crate" : $"Crate{at + 1}";
    }

    /// <summary>
    /// The bulbs in Tourian's ceilings are one picture, and its domed posts one more, shown as it stands, mirrored and
    /// hanging, over cells that are solid and slopes as they were, in front of what stands in the room (#5587).
    /// </summary>
    [Check]
    public void TheBulbsAndDomedPostsOfTourianAreOnePictureEach()
    {
        (string Room, string Entry, (string Thing, int Column, int Row, string Cells)[] Things)[] rooms =
        [
            ("big_boy", "ToDustTorizo", [
                ("CeilingBulb", 6, 1, "##|##|//"),
                ("CeilingBulb2", 14, 1, "##|##|//"),
                ("CeilingBulb3", 23, 1, "##|##|//"),
                ("CeilingBulb4", 37, 1, "##|##|//"),
                ("CeilingBulb5", 55, 1, "##|##|//"),
                ("DomedPost", 17, 12, "//|##"),
                ("DomedPost2", 25, 12, "//|##"),
                ("DomedPost3", 36, 12, "//|##"),
                ("DomedPost4", 49, 12, "//|##"),
            ]),
            ("blue_hopper", "ToDustTorizo", [
                ("CeilingBulb", 15, 2, "##|##|//"),
                ("DomedPost", 14, 10, "//|##"),
                ("DomedPost2", 23, 9, "//|##"),
                ("HangingDomedPost", 6, 3, "##|//"),
            ]),
            ("dust_torizo", "ToBigBoy", [
                ("CeilingBulb", 15, 2, "##|##|//"),
                ("HangingDomedPost", 24, 3, "##|//"),
            ]),
            ("tourian_eye_door", "ToRinkaShaft", [
                ("CeilingBulb", 19, 1, "##|##|//"),
                ("CeilingBulb2", 25, 1, "##|##|//"),
                ("CeilingBulb3", 35, 1, "##|##|//"),
                ("DomedPost", 9, 8, "//|##"),
                ("DomedPost2", 14, 7, "//|##"),
                ("DomedPost3", 21, 8, "//|##"),
                ("DomedPost4", 33, 10, "//|##"),
                ("DomedPost5", 53, 9, "//|##"),
                ("MirroredDomedPost", 41, 8, "//|##"),
                ("MirroredDomedPost2", 46, 10, "//|##"),
            ]),
            ("seaweed", "ToBigBoy", [
                ("DomedPost", 9, 26, "//|##"),
                ("DomedPost2", 2, 28, "#/|##"),
            ]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, (string Thing, int Column, int Row, string Cells)[] things) in rooms)
        {
            Room room = play.Enter($"rooms/tourian/{name}.room", entry);
            play.Run(1);
            foreach ((string thing, int column, int row, string cells) in things)
            {
                string shown = thing.StartsWith("CeilingBulb", StringComparison.Ordinal) ? "tourian_bulb" : "tourian_post";
                PictureTurn turn = thing.StartsWith("Mirrored", StringComparison.Ordinal) ? PictureTurn.FlipX
                    : thing.StartsWith("Hanging", StringComparison.Ordinal) ? PictureTurn.FlipY : PictureTurn.None;
                Shows(room, thing, column, row, cells.Split('|'), $"objects/{shown}/tourian/{shown}.png", turn);
            }
        }
    }

    /// <summary>
    /// The pipes in the ceilings of the station rooms are a length, a joint and a mouth, each one picture, and the domed vents in their
    /// floors another, in each room's own set of graphics, over cells that are solid and slopes as they were. A pipe is one length
    /// or two from the ceiling and then a joint over its mouth, or one length alone over a mouth in the second row. The pipes that
    /// end in a cap, some with a flange, and those that stand under the floors, upside down, are the same parts; one that rock or
    /// another pipe covers half of is the whole one, placed before what covers it. Under a vent at column 4 is a collar, a picture of
    /// its own, and the half of a joint beside it is that piece of the joint's picture (#5583).
    /// </summary>
    [Check]
    public void ThePipesAndVentsOfTheStationRoomsAreAPictureOfEachPart()
    {
        (string Room, string Entry, string Mouth, (int Column, int Row)[] Mouths, (int Column, int Row)? Vent, string Pipes)[] rooms =
        [
            ("brinstar/big_pink_save_room", "ToBigPink", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("brinstar/dachora_energy_refill", "ToDachora", "##|//", [(4, 2), (2, 3)], (6, 12), "refill, vent at column 6"),
            ("brinstar/etecoon_save", "ToEtecoonEnergyTank", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("brinstar/green_brinstar_map", "ToBrinstarPreMap", "##|//", [(4, 2)], (6, 12), "map, door on the right"),
            ("brinstar/green_brinstar_missile_refill", "ToGreenBrinstarFirefleas", "##|//", [(4, 2)], (6, 12), "refill, capped pipe on the left"),
            ("brinstar/green_brinstar_save", "ToGreenBrinstarMainShaft", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("brinstar/kraid_refill", "ToKraidEyeDoor", "##|//", [(4, 2), (2, 3)], null, "refill, two stations"),
            ("brinstar/red_brinstar_save", "ToCaterpillar", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("brinstar/red_tower_refill", "ToRedTower", "##|//", [(4, 2), (2, 3)], (6, 12), "refill, vent at column 6"),
            ("brinstar/warehouse_save", "ToWarehouseKihunter", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("crateria/crateria_map", "ToPreMapFlyway", "##|##", [(10, 2)], (8, 12), "map, door on the left"),
            ("crateria/crateria_save", "ToParlor", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("maridia/aqueduct_save", "ToAqueduct", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("maridia/draygon_save", "ToColosseum", "##|//", [(4, 1), (2, 2)], null, "save, two doors"),
            ("maridia/forgotten_highway_save", "ToMaridiaElevator", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("maridia/glass_tunnel_save", "ToGlassTunnel", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("maridia/maridia_energy_refill", "ToDraygonSave", "##|//", [(4, 2), (2, 3)], (4, 12), "refill, vent at column 4"),
            ("maridia/maridia_map", "ToCrabHole", "##|##", [(10, 2)], (8, 12), "map, door on the left"),
            ("maridia/maridia_missile_refill", "ToHalfieClimb", "##|//", [(4, 2), (2, 3)], (4, 12), "refill, vent at column 4"),
            ("norfair/bubble_mountain_save", "ToBubbleMountain", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("norfair/crocomire_save", "ToCrocomireSpeedway", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("norfair/frog_save", "ToBusinessCenter", "##|//", [(4, 1), (2, 2)], null, "save, two doors"),
            ("norfair/golden_torizo_energy_refill", "ToScrewAttack", "##|//", [(4, 2), (2, 3)], (4, 12), "refill, vent at column 4"),
            ("norfair/lower_norfair_elevator_save", "ToLowerNorfairElevator", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("norfair/lower_norfair_save", "ToRedKihunterShaft", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("norfair/norfair_map", "ToBusinessCenter", "##|//", [(4, 2)], (6, 12), "map, door on the right"),
            ("norfair/post_crocomire_save", "ToPostCrocomireFarming", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("norfair/upper_norfair_refill", "ToAcidSnakesTunnel", "##|//", [(4, 2), (2, 3)], (4, 12), "refill, two doors"),
            ("tourian/mother_brain_save", "ToRinkaShaft", "##|//", [(4, 1), (2, 3)], null, "save, door on the right"),
            ("tourian/tourian_recharge", "ToSeaweed", "##|//", [(4, 2), (2, 3)], null, "refill, two stations"),
            ("tourian/upper_tourian_save", "ToTourianFirst", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
            ("wrecked_ship/wrecked_ship_map", "ToBasement", "##|//", [(4, 2)], (6, 12), "map, door on the right"),
            ("wrecked_ship/wrecked_ship_save", "ToWreckedShipMainShaft", "##|//", [(4, 2), (2, 3)], null, "save, door on the left"),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, string mouth, (int Column, int Row)[] mouths, (int Column, int Row)? vent, string others) in rooms)
        {
            Room room = play.Enter($"rooms/{name}.room", entry);
            play.Run(1);
            string graphics = TerrainLayout.Read(room.Content, room.Terrain.LayoutFile).Graphics;
            (int lengths, int joints) = (0, 0);
            for (int at = 0; at < mouths.Length; at++)
            {
                (int column, int row) = mouths[at];
                int joint = row == 1 ? 1 : row - 1;
                for (int length = 0; length < joint; length++)
                    Shows(room, Numbered("PipeLength", ++lengths), column, length, ["##"], $"objects/pipe_length/{graphics}/pipe_length.png");
                if (joint < row)
                    Shows(room, Numbered("PipeJoint", ++joints), column, joint, ["##"], $"objects/pipe_joint/{graphics}/pipe_joint.png");
                Shows(room, Numbered("PipeMouth", at + 1), column, row, mouth.Split('|'), $"objects/pipe_mouth/{graphics}/pipe_mouth.png");
            }

            if (vent is { } floor)
                Shows(room, "FloorVent", floor.Column, floor.Row, ["##"], $"objects/floor_vent/{graphics}/floor_vent.png");
            if (vent is (4, 12))
                ShowsCollarBesideHalfAJoint(room, graphics);
            ShowsPipes(room, graphics, OtherPipes[others], new Dictionary<string, int> { ["PipeLength"] = lengths, ["PipeJoint"] = joints });
        }

        static string Numbered(string thing, int number) => number == 1 ? thing : $"{thing}{number}";
    }

    /// <summary>
    /// Holds the collar under a refill room's vent to its picture and its place, and the joint beside it to being the left half of the
    /// joint's picture, upside down, and no more: the collar is clear at its edges, where the rest of the joint would be seen.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="graphics">The set of graphics it is drawn in.</param>
    private static void ShowsCollarBesideHalfAJoint(Room room, string graphics)
    {
        string collar = $"objects/pipe_collar/{graphics}/pipe_collar.png", joint = $"objects/pipe_joint/{graphics}/pipe_joint.png";
        Shows(room, "PipeCollar", 4, 13, ["##"], collar);
        Expect.Equal(0f, room.Content.ReadPicture(collar).GetPixel(0, 0).A, $"the corner of the collar's picture in {room.Name}");

        const string half = "PipeJointUpsideDownCutOnRight";
        Shows(room, half, 3, 13, ["#"], joint, PictureTurn.FlipY);
        Image whole = room.Content.ReadPicture(joint), shown = room.Content.ReadPicture(room.GetNode(half).GetNode<ActorVisual>("Visual").ShownName);
        for (int y = 0; y < shown.GetHeight(); y++)
        {
            for (int x = 0; x < shown.GetWidth(); x++)
                Expect.Equal(whole.GetPixel(x, whole.GetHeight() - 1 - y), shown.GetPixel(x, y), $"the pixel {x}, {y} of the half joint in {room.Name}");
        }
    }

    /// <summary>
    /// The pipes of the station rooms that do not end in an open mouth, by the rooms they stand in alike: those in the ceiling and those
    /// under the floor, the parts of each a letter from the top (l a length, j a joint, f a flange, c a cap, m the neck of a mouth),
    /// and the cells of a part, + where what stands before it hides it. Those half hidden come in the order they are drawn in.
    /// </summary>
    private static readonly Dictionary<string, (string Parts, int Column, int Row, PictureTurn Turn, string Cells)[]> OtherPipes = new()
    {
        ["save, door on the right"] =
        [
            ("jll", 0, 13, PictureTurn.FlipY, "+#"),
            ("llc", 6, 0, PictureTurn.None, "##"),
            ("mjll", 5, 12, PictureTurn.FlipY, "##"),
        ],
        ["save, door on the left"] =
        [
            ("jlll", 0, 12, PictureTurn.FlipY, "+#"),
            ("jll", 2, 13, PictureTurn.FlipY, "+#"),
            ("jll", 12, 13, PictureTurn.FlipY, "+#"),
            ("ljc", 6, 0, PictureTurn.None, "##"),
            ("mjll", 7, 12, PictureTurn.FlipY, "##"),
        ],
        ["save, two doors"] =
        [
            ("jl", 1, 14, PictureTurn.FlipY, "+#"),
            ("jll", 0, 13, PictureTurn.FlipY, "+#"),
            ("ljc", 11, 0, PictureTurn.None, "##"),
            ("mjll", 7, 12, PictureTurn.FlipY, "##"),
        ],
        ["map, door on the right"] =
        [
            ("lljc", 2, 0, PictureTurn.None, "##"),
            ("lljc", 6, 0, PictureTurn.None, "##"),
            ("cjll", 2, 12, PictureTurn.FlipY, "##"),
            ("fjll", 4, 12, PictureTurn.FlipY, "##"),
            ("jll", 6, 13, PictureTurn.FlipY, "##"),
        ],
        ["map, door on the left"] =
        [
            ("lljc", 8, 0, PictureTurn.FlipX, "##"),
            ("lljc", 12, 0, PictureTurn.FlipX, "##"),
            ("jll", 8, 13, PictureTurn.FlipY, "##"),
            ("fjll", 10, 12, PictureTurn.FlipY, "##"),
            ("cjll", 12, 12, PictureTurn.FlipX | PictureTurn.FlipY, "##"),
        ],
        ["refill, vent at column 6"] =
        [
            ("jll", 0, 13, PictureTurn.FlipY, "+#"),
            ("j", 5, 13, PictureTurn.FlipY, "#+"),
            ("lljc", 6, 0, PictureTurn.None, "##"),
            ("fjl", 6, 13, PictureTurn.FlipY, "##"),
            ("cfjl", 8, 12, PictureTurn.FlipY, "##"),
        ],
        ["refill, capped pipe on the left"] =
        [
            ("fjl", 4, 13, PictureTurn.FlipY, "+#"),
            ("lllc", 2, 0, PictureTurn.None, "##"),
            ("ljfc", 6, 0, PictureTurn.None, "##"),
            ("fjl", 6, 13, PictureTurn.FlipY, "##"),
            ("cfjl", 8, 12, PictureTurn.FlipY, "##"),
        ],
        ["refill, two stations"] =
        [
            ("jlll", 0, 12, PictureTurn.FlipY, "+#"),
            ("j", 3, 13, PictureTurn.FlipY, "#+"),
            ("lljc", 6, 0, PictureTurn.None, "##"),
            ("jl", 4, 14, PictureTurn.FlipY, "##"),
            ("jl", 10, 14, PictureTurn.FlipY, "##"),
        ],
        ["refill, vent at column 4"] =
        [
            ("jlll", 0, 12, PictureTurn.FlipY, "+#"),
            ("lljc", 6, 0, PictureTurn.None, "##"),
            ("jl", 4, 14, PictureTurn.FlipY, "##"),
            ("jll", 13, 13, PictureTurn.FlipY, "##"),
        ],
        ["refill, two doors"] =
        [
            ("jll", 0, 13, PictureTurn.FlipY, "+#"),
            ("j", 11, 14, PictureTurn.FlipY, "#+"),
            ("lljc", 6, 0, PictureTurn.None, "##"),
            ("jl", 4, 14, PictureTurn.FlipY, "##"),
            ("cfjl", 9, 12, PictureTurn.FlipY, "##"),
        ],
    };

    /// <summary>Holds each part of some pipes of a station room to its picture and its place, and each half hidden to being drawn before what hides it.</summary>
    /// <param name="room">The room.</param>
    /// <param name="graphics">The set of graphics it is drawn in.</param>
    /// <param name="pipes">The pipes, as <see cref="OtherPipes"/> has them. A cap alone is turned left for right.</param>
    /// <param name="counted">How many of each thing the room has before them, by its name without a number; the rest have none.</param>
    private static void ShowsPipes(Room room, string graphics, (string Parts, int Column, int Row, PictureTurn Turn, string Cells)[] pipes, Dictionary<string, int> counted)
    {
        int behind = -1;
        foreach ((string parts, int column, int row, PictureTurn turn, string cells) in pipes)
        {
            for (int down = 0; down < parts.Length; down++)
            {
                (string part, string picture) = parts[down] switch
                {
                    'l' => ("PipeLength", "pipe_length"),
                    'j' => ("PipeJoint", "pipe_joint"),
                    'f' => ("PipeFlange", "pipe_flange"),
                    'c' => ("PipeCap", "pipe_cap"),
                    'm' => ("PipeMouth", "pipe_mouth"),
                    _ => throw new ArgumentException($"\"{parts[down]}\" is no part of a pipe.", nameof(pipes)),
                };
                PictureTurn shown = parts[down] == 'c' ? turn : turn & ~PictureTurn.FlipX;
                bool hidden = cells.Contains('+');
                string name = hidden ? $"Walled{part}"
                    : $"{part}{(shown.HasFlag(PictureTurn.FlipY) ? "UpsideDown" : "")}{(shown.HasFlag(PictureTurn.FlipX) ? "Mirrored" : "")}";
                counted[name] = counted.GetValueOrDefault(name) + 1;
                if (counted[name] > 1)
                    name += counted[name];
                Shows(room, name, column, row + down, [cells.Replace('+', '.')], $"objects/{picture}/{graphics}/{picture}.png", shown);
                if (!hidden)
                    continue;
                int at = room.GetNode(name).GetIndex();
                Expect.True(at > behind && at < room.Terrain.GetIndex(), $"{name} in {room.Name} is drawn before what hides half of it");
                behind = at;
            }
        }
    }

    /// <summary>
    /// The openings of the pipes that enemies come out of in green and red Brinstar are one picture, shown upright on a floor and
    /// lying on its side on a wall, over cells of the kind they were; and the two ends of the pipe Samus passes through in
    /// Green Hill Zone, whose cells are open, are nothing to the X-ray scope, as they were (#5583).
    /// </summary>
    [Check]
    public void ThePipeOpeningsOfBrinstarAreOnePictureShownEachWay()
    {
        (string Room, string Entry, (string Thing, int Column, int Row)[] Openings)[] rooms =
        [
            ("brinstar/big_pink", "ToBigPinkSaveRoom", [("PipeOpening", 43, 9), ("PipeOpening2", 42, 34), ("PipeOpening3", 49, 84)]),
            ("brinstar/early_supers", "ToBrinstarReserveTank", [("PipeOpening", 8, 27)]),
            ("brinstar/etecoon_energy_tank", "ToEtecoonSave", [("PipeOpening", 36, 29), ("PipeOpening2", 46, 29), ("PipeOpening3", 66, 29)]),
            ("brinstar/kraid_eye_door", "ToKraid", [("PipeOpening", 8, 28)]),
            ("brinstar/spore_spawn_farming", "ToBigPink", [("PipeOpening", 13, 11), ("PipeOpening2", 16, 11), ("PipeOpening3", 23, 11)]),
            ("brinstar/spore_spawn_super", "ToSporeSpawn", [("PipeOpening", 11, 11)]),
            ("brinstar/green_hill_zone", "ToBigPink", [("PipeOpeningFacingLeft", 22, 17), ("PipeOpeningFacingLeft2", 47, 23), ("PipeOpeningFacingLeft3", 55, 33), ("PipeOpeningFacingLeft4", 85, 45), ("PipeOpeningFacingRight", 35, 29), ("PipeOpeningFacingRight2", 59, 23), ("PipeOpeningFacingRight3", 80, 51)]),
            ("brinstar/red_tower", "ToHellway", [("PipeOpeningFacingLeft", 12, 84), ("PipeOpeningFacingRight", 1, 82)]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, (string Thing, int Column, int Row)[] openings) in rooms)
        {
            Room room = play.Enter($"rooms/{name}.room", entry);
            play.Run(1);
            string picture = $"objects/pipe_opening/{TerrainLayout.Read(room.Content, room.Terrain.LayoutFile).Graphics}/pipe_opening.png";
            foreach ((string thing, int column, int row) in openings)
            {
                bool falseWall = name == "brinstar/green_hill_zone" && row == 23;
                string cell = falseWall ? "o" : "#";
                if (thing.StartsWith("PipeOpeningFacing", StringComparison.Ordinal))
                {
                    PictureTurn flip = thing.StartsWith("PipeOpeningFacingLeft", StringComparison.Ordinal) ? PictureTurn.FlipY : PictureTurn.FlipX;
                    Shows(room, thing, column, row, [cell, cell], picture, PictureTurn.SwapAxes | flip);
                    for (int down = 0; down < 2; down++)
                        Expect.Equal(falseWall ? "" : null, room.Terrain.PictureSeenAt(row + down, column), $"{thing} in {name}, as the X-ray scope sees it");
                }
                else
                {
                    Shows(room, thing, column, row, ["##"], picture);
                }
            }
        }
    }

    /// <summary>
    /// The housings the growing shutters hang from are one picture in each room's set of graphics, over three solid cells, each
    /// shutter in the middle one; and the lamp there glows by its map and lights nothing about it (#5589).
    /// </summary>
    [Check]
    public void TheHousingsOfTheGrowingShuttersAreOnePictureWhoseLampGlows()
    {
        (string Room, string Entry, string Graphics, (int Column, int Row)[] Housings)[] rooms =
        [
            ("brinstar/early_supers", "ToBrinstarReserveTank", "green_blue_brinstar", [(24, 18), (33, 18), (39, 18)]),
            ("norfair/ice_beam_gate", "ToBusinessCenter", "unheated_norfair", [(63, 37), (95, 37)]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, string graphics, (int Column, int Row)[] housings) in rooms)
        {
            Room room = play.Enter($"rooms/{name}.room", entry);
            play.Run(1);
            for (int at = 0; at < housings.Length; at++)
            {
                string housing = at == 0 ? "ShutterHousing" : $"ShutterHousing{at + 1}", where = $"{housing} in {name}";
                (int column, int row) = housings[at];
                Shows(room, housing, column, row, ["###"], $"objects/growing_shutter_housing/{graphics}/growing_shutter_housing.png");
                Texture2D? lamp = room.GetNode<ActorVisual>($"{housing}/Visual").ShownMap(ContentLibrary.EmissionMap);
                Expect.True(lamp is not null, $"{where} has a lamp");
                Expect.Equal(new Rect2I(16 + 5, 9, 6, 4), ContentLibrary.PixelsOf(lamp!).GetUsedRect(), where);
                SurfaceEmission glow = room.GetNode<SurfaceEmission>($"{housing}/Lamp");
                Expect.True(glow.GlowsByMap, $"{where} glows by its map");
                Expect.Equal(0f, glow.Strength, where);
            }
        }
    }

    /// <summary>
    /// A plant that seizes Samus is one thing that steps through its pictures as it waits, hidden while the change of any look it
    /// chews with is applied, and one picture in each of those looks, shown while the change of that look is applied and on no other
    /// update; each turned top for bottom where it hangs from a ceiling, over cells of the kinds they were that show nothing of their
    /// own (#5542). As it waits the X-ray scope sees nothing of the middle of its leaves, which the level has as open air, and the rest
    /// of it as it is shown (#5649). In each look it chews with the scope sees nothing of the middle of its mouth, which is then open
    /// air, and the rest as it is shown; and once it has chewed and waits again it looks and does as it did, and all of it is seen as it
    /// is shown (#5652).
    /// </summary>
    [Check]
    public void APlantThatSeizesSamusIsOneThingAsItWaitsAndOnePictureForEachLookItChewsWith()
    {
        string[] looks = ["teeth_bared", "teeth_peeking", "fangs_out"];
        (string Room, string Entry, (int Column, int Row, bool Hangs)[] Plants)[] rooms =
        [
            ("hellway", "ToRedTower", [(7, 3, true), (11, 3, true), (23, 3, true), (8, 13, false), (12, 13, false), (16, 13, false), (26, 13, false), (30, 13, false), (34, 13, false)]),
            ("alpha_power_bomb", "ToCaterpillar", [(29, 13, false), (35, 13, false), (41, 13, false)]),
            ("beta_power_bomb", "ToCaterpillar", [(15, 14, false), (23, 14, false)]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, (int Column, int Row, bool Hangs)[] plants) in rooms)
        {
            Room room = play.Enter($"rooms/brinstar/{name}.room", entry);
            play.Run(1);
            var counted = new Dictionary<bool, int>();
            foreach ((int column, int row, bool hangs) in plants)
            {
                int number = counted[hangs] = counted.GetValueOrDefault(hangs) + 1;
                Fixture[] things = [.. looks.Prepend("waiting").Select(look => room.GetNode<Fixture>(NameOf(look, hangs, number)))];

                // Its mouth is the row of the plant's block, and its leaves the row toward the room.
                int top = hangs ? row : row - 1;
                string[] cells = hangs ? ["#ox#", "xoox"] : ["xoox", "#ox#"];
                PictureTurn turn = hangs ? PictureTurn.FlipY : PictureTurn.None;
                ShownIs("idle");
                Shows(room, NameOf("waiting", hangs, number), column - 2, top, cells, "objects/samus_eater_plant/red_brinstar_kraid/idle_1.png", turn);
                SeenAsNothingInTheMiddleOf(hangs ? row + 1 : row - 1, "while the plant waits");
                foreach (string look in looks)
                {
                    string patch = $"plant_{column}_{row}_{(hangs ? "ceiling" : "floor")}_{look}";
                    room.Terrain.ApplyPatch(patch);
                    ShownIs(look);
                    Shows(room, NameOf(look, hangs, number), column - 2, top, cells, $"objects/samus_eater_plant/red_brinstar_kraid/{look}.png", turn);
                    SeenAsNothingInTheMiddleOf(row, $"in the look {look}");
                    room.Terrain.RevertPatch(patch);
                    ShownIs("idle");
                }

                string again = $"plant_{column}_{row}_{room.Content.Data<SamusEatersData>("objects/samus_eater.json").WaitingAgain}";
                string[] does = Does();
                room.Terrain.ApplyPatch(again);
                ShownIs("idle");
                Shows(room, NameOf("waiting", hangs, number), column - 2, top, cells, "objects/samus_eater_plant/red_brinstar_kraid/idle_1.png", turn);
                SeenAsNothingInTheMiddleOf(null, "once the plant has chewed and waits again");
                Expect.Equal(string.Join(", ", does), string.Join(", ", Does()), $"what the cells at column {column}, row {row} of {name} do once the plant has chewed");
                room.Terrain.RevertPatch(again);

                // What the blocks of its cells are, each by its data file and place.
                string[] Does() => [.. room.Terrain.BlocksIn(new PixelRect((column - 2) * 16, top * 16, 4 * 16, 2 * 16)).Select(block => $"{block.Type.File} {block.Rect}")];

                // What the X-ray scope sees of its cells: nothing of the two in the middle of a row, and the rest as they are shown.
                void SeenAsNothingInTheMiddleOf(int? open, string when)
                {
                    for (int cell = 0; cell < 8; cell++)
                    {
                        (int x, int y) = (column - 2 + cell % 4, top + cell / 4);
                        Expect.Equal(y == open && cell % 4 is (1 or 2) ? "" : null, room.Terrain.PictureSeenAt(y, x), $"column {x}, row {y} of {name}, as the X-ray scope sees it {when}");
                    }
                }

                // Which of the plant's things is shown, by its look, and no other.
                void ShownIs(string shown)
                {
                    foreach (Fixture thing in things)
                    {
                        thing._Process(0);
                        Expect.Equal(thing.Look == shown, thing.Visible, $"{thing.Name} in {name} in the look {shown}");
                    }
                }
            }
        }

        static string NameOf(string look, bool hangs, int number) =>
            $"{(hangs ? "Hanging" : "")}Plant{string.Concat(look.Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..]))}{(number == 1 ? "" : number)}";
    }

    /// <summary>
    /// A plant that has seized Samus, chewed and stayed shut waits again under the change its data names for that, which the
    /// X-ray scope sees whole, and takes it off as it seizes her once more (#5652).
    /// </summary>
    [Check]
    public void APlantThatHasChewedWaitsAgainSeenWholeByTheScope()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/hellway.room", "ToRedTower");
        play.Run(1);
        Expect.Equal("", room.Terrain.PictureSeenAt(12, 7), "the middle of its leaves before it has chewed");

        // She stands on the floor beneath its mouth, in the column of its block.
        Engine.Actors.Player samus = play.Session.Player;
        samus.Position = PixelPosition.FromWhole(8 * 16, 14 * 16 - samus.HalfHeight);
        Becomes("floor_teeth_bared", mouth: "", leaves: null);
        Becomes("floor_fangs_out", mouth: "", leaves: null);
        Becomes("waiting_again", mouth: null, leaves: null);
        Becomes("floor_teeth_bared", mouth: "", leaves: null);
        Expect.False(room.Terrain.IsPatchApplied("plant_8_13_waiting_again"), "the change is taken off as it chews again");

        // Plays until the plant has a look, and holds the middle of its mouth and of its leaves to what the scope sees of them.
        void Becomes(string look, string? mouth, string? leaves)
        {
            play.Until(_ => room.Terrain.IsPatchApplied($"plant_8_13_{look}"));
            for (int column = 7; column <= 8; column++)
            {
                Expect.Equal(mouth, room.Terrain.PictureSeenAt(13, column), $"its mouth at column {column} in the look {look}");
                Expect.Equal(leaves, room.Terrain.PictureSeenAt(12, column), $"its leaves at column {column} in the look {look}");
            }
        }
    }

    /// <summary>
    /// The plant round the hole in the floor of the Beta Power Bomb room, which seizes no one, is one thing that steps through the
    /// three pictures of a waiting plant, over cells of the kinds they were. Once a door's passage is over it is in step with the
    /// room's moving tiles, which have then been stepped sixteen times and it once (#5542).
    /// </summary>
    [Check]
    public void ThePlantRoundTheHoleOfTheBetaPowerBombRoomIsOneThingInStepWithTheTiles()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/beta_power_bomb.room", "ToCaterpillar");
        play.Run(1);
        Shows(room, "Plant", 6, 13, ["xoox", "#oo#"], "objects/samus_eater_plant/red_brinstar_kraid/idle_1.png");
        // The scope sees nothing of its middle, leaves and mouth, which is the open air of the hole, and its sides as they are shown (#5649).
        for (int row = 13; row <= 14; row++)
        {
            for (int column = 6; column < 10; column++)
                Expect.Equal(column is (7 or 8) ? "" : null, room.Terrain.PictureSeenAt(row, column), $"column {column}, row {row}, as the X-ray scope sees it");
        }

        Fixture plant = room.GetNode<Fixture>("Plant");
        var look = new TimelinePlayer(TimelineSet.From(plant.DataFile, plant.Values.Timelines).Get("idle"));
        const int inPassage = 16, tileUpdates = 16;
        int[] round = [1, 2, 3, 2];
        look.Step();
        Expect.Equal("idle_1", Path.GetFileNameWithoutExtension(look.Shown.Picture), "as the room fades in");
        for (int update = 1; update <= 3 * round.Length * tileUpdates; update++)
        {
            look.Step();
            Expect.Equal($"idle_{round[(inPassage + update) / tileUpdates % round.Length]}", Path.GetFileNameWithoutExtension(look.Shown.Picture), $"update {update} of play");
        }
    }

    /// <summary>
    /// The broken machine of Ceres's laboratory is one picture above and one below, monitors and all, before Ridley is driven off
    /// and after, over cells that are solid in the ceiling and the floor and open between, where the X-ray scope sees
    /// nothing of its shaft, as it did (#5592).
    /// </summary>
    [Check]
    public void TheMachineOfCeresLaboratoryIsAPictureAboveAndABelow()
    {
        foreach ((bool escaping, string graphics) in new[] { (false, "blue_ceres"), (true, "white_ceres") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (escaping)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
            Room room = play.Enter("rooms/ceres/dead_scientist.room", "ToCeresRidleyHallway");
            play.Run(1);
            Shows(room, "MachineTop", 13, 0, [".####.", ".####.", ".oooo.", ".oooo.", "oooooo", "oooooo", ".oooo.", "..oo.."],
                $"objects/laboratory_machine_top/{graphics}/laboratory_machine_top.png");
            Shows(room, "MachineBottom", 11, 8, [".......ooo", "ooo.oo.ooo", "oooooooooo", "oooooooooo", "...oooo...", "...####...", "...####...", "...####..."],
                $"objects/laboratory_machine_bottom/{graphics}/laboratory_machine_bottom.png");
            for (int column = 14; column < 18; column++)
            {
                foreach ((int row, string? seen) in new[] { (2, ""), (3, null), (11, null), (12, "") })
                    Expect.Equal(seen, room.Terrain.PictureSeenAt(row, column), $"column {column}, row {row} in {graphics}, as the X-ray scope sees it");
            }
        }
    }

    /// <summary>
    /// Holds a thing at the depth of the room's wall tiles, part of it in front of what stands in the room, to its picture and to
    /// where the cartridge's blocks drew it (<see cref="FixtureChecks.StandsOver"/>).
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="column">The first column of its cells.</param>
    /// <param name="row">The first row of them.</param>
    /// <param name="cells">Its cells, a row of letters each, as <see cref="FixtureChecks.StandsOver"/> reads them.</param>
    /// <param name="picture">The picture it shows, by its name with the room's set of graphics in it.</param>
    /// <param name="turn">How it shows the picture turned.</param>
    private static void Shows(Room room, string thing, int column, int row, string[] cells, string picture, PictureTurn turn = PictureTurn.None) =>
        Expect.Equal(picture, room.Content.Named(FixtureChecks.StandsOver(room, thing, column, row, cells, RoomDepth.Tiles, inFront: true, turn).Picture), $"{thing} in {room.Name}");
}
