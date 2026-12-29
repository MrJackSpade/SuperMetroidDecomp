using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The cells of a layout whose picture is a thing's: the cartridge draws the thing with the level's blocks, and here it is
/// one thing placed in the room, with one picture of itself. The cell stays what it is, solid, a slope or open, and shows
/// the clear picture (<see cref="ThingsPicture"/>): nothing is drawn twice, and the room's file names that one picture where it
/// says that light falls on such a cell as on a thing standing in the room, not as on rock ("lit_through"). The cell of a thing of
/// glass shows a clear picture of its own (<see cref="GlassPicture"/>), which the room names where it says that light passes
/// ("light_passes"), so that one room can have both. Where the room's wall lies behind the thing
/// (<see cref="ThingInBlocks.Wall"/>), the cell shows that wall, and the thing lies over it; and where
/// its foot is drawn in the floor's own blocks (<see cref="ThingInBlocks.FloorFrom"/>), the cell shows the floor.
/// </summary>
internal sealed partial class EngineLayouts
{
    /// <summary>
    /// The still things drawn with the blocks of a room's level. A line here takes its cells' pictures out of every layout
    /// of the room, or out of the one it names (<see cref="ThingInBlocks.OnlyIn"/>), and writes the thing's own (<c>EngineAssetWriter.WriteFixtures</c>).
    /// </summary>
    internal static IReadOnlyList<ThingInBlocks> ThingsInBlocks { get; } =
    [
        // The Chozo standing in the Wrecked Ship's energy tank room, its hands held out to the tank (#5539).
        new("standing_chozo", RoomDefinitions.WreckedShipEnergyTank, 1, 6, ["##.", "###", "##.", "#..", "##."]),

        // The signs on the walls of two rooms of Ceres, an arrow over writing on a piece of the wall's panel: one picture,
        // mirrored where the cartridge's blocks are, writing and all (#5585).
        new("ceres_sign", RoomDefinitions.CeresRidleyHallway, 3, 7, ["#", "#"]),
        new("ceres_sign_mirrored", RoomDefinitions.CeresRidleyHallway, 28, 7, ["#", "#"], MirrorOf: "ceres_sign"),
        new("ceres_sign", RoomDefinitions.MagnetStairs, 3, 7, ["#", "#"]),
        new("ceres_sign_mirrored", RoomDefinitions.MagnetStairs, 12, 23, ["#", "#"], MirrorOf: "ceres_sign"),

        // The frames of Ceres's sliding doors, one picture, mirrored about the doors on the right (#5511).
        new("ceres_door_frame", RoomDefinitions.FallingTile, 0, 6, ["##", "##", "##", "##"]),
        new("ceres_door_frame_mirrored", RoomDefinitions.FallingTile, 30, 6, ["##", "##", "##", "##"], MirrorOf: "ceres_door_frame"),
        new("ceres_door_frame", RoomDefinitions.MagnetStairs, 0, 6, ["##", "##", "##", "##"]),
        new("ceres_door_frame_mirrored", RoomDefinitions.MagnetStairs, 14, 22, ["##", "##", "##", "##"], MirrorOf: "ceres_door_frame"),
        new("ceres_door_frame", RoomDefinitions.CeresRidleyHallway, 0, 6, ["##", "##", "##", "##"]),
        new("ceres_door_frame_mirrored", RoomDefinitions.CeresRidleyHallway, 30, 6, ["##", "##", "##", "##"], MirrorOf: "ceres_door_frame"),

        // The lamps on the ceiling of the green Ki-Hunters' room below Spore Spawn, three alike (#5589).
        new("green_brinstar_lamp", RoomDefinitions.SporeSpawnKihunters, 48, 4, ["##"]),
        new("green_brinstar_lamp", RoomDefinitions.SporeSpawnKihunters, 51, 4, ["##"]),
        new("green_brinstar_lamp", RoomDefinitions.SporeSpawnKihunters, 59, 4, ["##"]),

        // The flower hanging over Spore Spawn, its leaves and vines on the room's back wall and not on the cartridge's darker
        // squares (#5190), one whole flower though its quarters mirror each other (#5595).
        new("spore_spawn_flower", RoomDefinitions.SporeSpawn, 5, 32, ["######", "######", "######", "######", "######", "######"],
            Wall: new(6, [new(0, 8, 8), new(0, 41, 82), new(8, 74, 90)])),

        // The insulators in the Wrecked Ship's attic, each on a chain from ceiling to floor, three links above it and three below (#5586).

        // The demon's heads on posts, one picture, mirrored on the left of Bubble Mountain's gateway (#5584). The twelve that
        // are blocks that break, in four rooms more, are their rooms' blocks.
        new("demon_head_post", RoomDefinitions.BubbleMountain, 18, 36, ["#", "#"]),
        new("demon_head_post_mirrored", RoomDefinitions.BubbleMountain, 12, 36, ["#", "#"], MirrorOf: "demon_head_post"),

        // The giant mushrooms of two rooms of Crateria, each a cap on a stalk on a foot. The cap is one for all eight. The
        // stalks of the Lower Mushrooms' four are alike; the Terminator's are taller, with the topmost leaf hanging to the left or
        // to the right, and stand on a slope. The ends of the roots below a foot, and beside one on the slope, are drawn in the
        // blocks of the rock they go into, and stay the room's with it (#5582).
        new("attic_insulator", RoomDefinitions.Attic, 10, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 26, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 38, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 50, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 62, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 74, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 86, 8, ["#", "#", "#"]),
        new("attic_insulator", RoomDefinitions.Attic, 101, 8, ["#", "#", "#"]),
        new("attic_chain", RoomDefinitions.Attic, 10, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 10, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 26, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 26, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 38, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 38, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 50, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 50, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 62, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 62, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 74, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 74, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 86, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 86, 11, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 101, 5, ["#", "#", "#"], Links: 3),
        new("attic_chain", RoomDefinitions.Attic, 101, 11, ["#", "#", "#"], Links: 3),
        new("giant_mushroom_cap", RoomDefinitions.LowerMushrooms, 10, 6, ["###", "###"]),
        new("giant_mushroom_stalk", RoomDefinitions.LowerMushrooms, 10, 8, ["##.", ".##", "##."]),
        new("giant_mushroom_foot", RoomDefinitions.LowerMushrooms, 10, 11, ["###"]),
        new("giant_mushroom_cap", RoomDefinitions.LowerMushrooms, 25, 7, ["###", "###"]),
        new("giant_mushroom_stalk", RoomDefinitions.LowerMushrooms, 25, 9, ["##.", ".##", "##."]),
        new("giant_mushroom_foot", RoomDefinitions.LowerMushrooms, 25, 12, ["###"]),
        new("giant_mushroom_cap", RoomDefinitions.LowerMushrooms, 35, 6, ["###", "###"]),
        new("giant_mushroom_stalk", RoomDefinitions.LowerMushrooms, 35, 8, ["##.", ".##", "##."]),
        new("giant_mushroom_foot", RoomDefinitions.LowerMushrooms, 35, 11, ["###"]),
        new("giant_mushroom_cap", RoomDefinitions.LowerMushrooms, 46, 7, ["###", "###"]),
        new("giant_mushroom_stalk", RoomDefinitions.LowerMushrooms, 46, 9, ["##.", ".##", "##."]),
        new("giant_mushroom_foot", RoomDefinitions.LowerMushrooms, 46, 12, ["###"]),
        new("giant_mushroom_cap", RoomDefinitions.Terminator, 22, 35, ["###", "###"]),
        new("giant_mushroom_tall_stalk_left", RoomDefinitions.Terminator, 22, 37, ["##.", ".##", "##.", ".#."]),
        new("giant_mushroom_slope_foot", RoomDefinitions.Terminator, 22, 41, ["##"]),
        new("giant_mushroom_cap", RoomDefinitions.Terminator, 40, 26, ["###", "###"]),
        new("giant_mushroom_tall_stalk_right", RoomDefinitions.Terminator, 40, 28, [".##", "##.", ".##", "##."]),
        new("giant_mushroom_slope_foot", RoomDefinitions.Terminator, 40, 32, ["##"]),
        new("giant_mushroom_cap", RoomDefinitions.Terminator, 54, 19, ["###", "###"]),
        new("giant_mushroom_tall_stalk_left", RoomDefinitions.Terminator, 54, 21, ["##.", ".##", "##.", ".#."]),
        new("giant_mushroom_slope_foot", RoomDefinitions.Terminator, 54, 25, ["##"]),
        new("giant_mushroom_cap", RoomDefinitions.Terminator, 72, 10, ["###", "###"]),
        new("giant_mushroom_tall_stalk_right", RoomDefinitions.Terminator, 72, 12, [".##", "##.", ".##", "##."]),
        new("giant_mushroom_slope_foot", RoomDefinitions.Terminator, 72, 16, ["##"]),

        // The monster built into the Warehouse Entrance's wall, whose jaws Samus walks through: its head and neck, and the hind
        // part and tail that come out of the bricks again behind them. The bricks and machinery between are the room's (#5588).
        new("warehouse_monster", RoomDefinitions.WarehouseEntrance, 30, 5,
        [
            "####...##...#.",
            "####...#######",
            "######..###...",
            ".#####........",
            ".###..........",
            ".###..........",
        ]),

        // What is left of Mother Brain's tank in the Pit Room: the pipes it hung from, torn off, and the wires and broken glass
        // lying where it stood. The pipes under those break where a bomb hits them, and stay the room's blocks (#5599).
        new("broken_tank_top", RoomDefinitions.Pit, 3, 2, [".###.", ".###.", ".###.", "#####"]),
        new("broken_tank_remains", RoomDefinitions.Pit, 3, 9, ["#####"]),

        // The two straight tubes under Mother Brain's tank, one on each side of the main one, which stand until her false death drops
        // them. The ends of them are drawn in the blocks of the floor. Each is the picture that falls, too (ShownAsItStands, #5547).
        new(MotherBrainTubeLeft, RoomDefinitions.MotherBrain, 6, 10, ["#", "#", "#", "#"], FloorFrom: -2, AllInFront: true),
        new(MotherBrainTubeRight, RoomDefinitions.MotherBrain, 9, 10, ["#", "#", "#", "#"], FloorFrom: 2, AllInFront: true),

        // The Chozo sitting with an item in its hand (#5534). The Bowling Alley's is not one of them: each of its eight
        // blocks breaks by itself under a Power Bomb, so it stays blocks.
        SeatedChozo(RoomDefinitions.AlphaPowerBomb, 18, 9, mirrored: true),
        SeatedChozo(RoomDefinitions.BigPink, 35, 118, mirrored: true),
        SeatedChozo(RoomDefinitions.BrinstarReserveTank, 11, 7),
        SeatedChozo(RoomDefinitions.FirstMissile, 2, 7, mirrored: true),
        SeatedChozo(RoomDefinitions.Spazer, 11, 9),
        SeatedChozo(RoomDefinitions.SporeSpawnSuper, 26, 135),
        SeatedChozo(RoomDefinitions.XrayScope, 3, 7, mirrored: true),
        SeatedChozo(RoomDefinitions.FinalMissile, 2, 7, mirrored: true),
        SeatedChozo(RoomDefinitions.GauntletEnergyTank, 81, 8, mirrored: true),
        SeatedChozo(RoomDefinitions.Plasma, 25, 38),
        SeatedChozo(RoomDefinitions.SpaceJump, 2, 8, mirrored: true),
        SeatedChozo(RoomDefinitions.Springball, 24, 22),
        SeatedChozo(RoomDefinitions.GrappleBeam, 2, 39, mirrored: true),
        SeatedChozo(RoomDefinitions.HiJumpBoots, 1, 10, mirrored: true),
        SeatedChozo(RoomDefinitions.IceBeam, 12, 7),
        SeatedChozo(RoomDefinitions.ScrewAttack, 11, 40),
        SeatedChozo(RoomDefinitions.SpeedBooster, 11, 6),
        SeatedChozo(RoomDefinitions.WaveBeam, 11, 6),

        new("demon_head_post", RoomDefinitions.LowerNorfairElevator, 5, 10, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.LowerNorfairElevator, 10, 10, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.LowerNorfairSpringBallMaze, 68, 12, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.LowerNorfairSpringBallMaze, 75, 12, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.MickeyMouse, 37, 27, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.MickeyMouse, 41, 27, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.PostCrocomirePowerBombs, 5, 8, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.PostCrocomirePowerBombs, 9, 8, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.ThreeMusketeers, 41, 39, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.ThreeMusketeers, 51, 39, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 2, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 5, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 8, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 11, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 20, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 23, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 26, 26, ["#", "#"]),
        new("demon_head_post", RoomDefinitions.UpperNorfairFarming, 29, 26, ["#", "#"]),

        // The claws that reach out of the corners of Lower Norfair's rooms, one picture, mirrored on the left (#5584).
        new("norfair_claw", RoomDefinitions.FastPillarsSetup, 12, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.FastPillarsSetup, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.GoldenTorizo, 12, 11, ["##", "##"]),
        new("norfair_claw", RoomDefinitions.GoldenTorizo, 28, 11, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.GoldenTorizo, 2, 11, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw_mirrored", RoomDefinitions.GoldenTorizo, 18, 11, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.LowerNorfairFarming, 43, 3, ["##", "##"]),
        new("norfair_claw", RoomDefinitions.MetalPirates, 44, 3, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.MetalPirates, 2, 3, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.Plowerhouse, 44, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.Plowerhouse, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.RedKihunterShaft, 12, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.RedKihunterShaft, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.Ridley, 12, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.Ridley, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.RidleyEnergyTank, 12, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.RidleyEnergyTank, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.ScrewAttack, 11, 4, ["##", "##"]),
        new("norfair_claw", RoomDefinitions.ScrewAttack, 11, 35, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.ScrewAttack, 3, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw_mirrored", RoomDefinitions.ScrewAttack, 3, 35, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.ThreeMusketeers, 28, 4, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.ThreeMusketeers, 18, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.Wasteland, 13, 5, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.Wasteland, 1, 5, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw", RoomDefinitions.WorstRoomInTheGame, 12, 4, ["##", "##"]),
        new("norfair_claw", RoomDefinitions.WorstRoomInTheGame, 12, 60, ["##", "##"]),
        new("norfair_claw_mirrored", RoomDefinitions.WorstRoomInTheGame, 2, 4, ["##", "##"], MirrorOf: "norfair_claw"),
        new("norfair_claw_mirrored", RoomDefinitions.WorstRoomInTheGame, 2, 60, ["##", "##"], MirrorOf: "norfair_claw"),

        // The idols seated in Wasteland, the three that are whole (#5581). One without a head, which breaks block by block, is the
        // room's blocks. The Red Ki-Hunter Shaft has two more without heads that are whole but for that, the head of one broken off
        // evenly and of the other raggedly, each a drawing of its own. A fifth idol there is the whole one, its right half behind the
        // wall, which the room draws over it: it is placed before the room's terrain. Two more are the evenly broken one, cut off by the
        // wall, and show the piece of its picture that is seen: whole, one would lie past the room's edge, where nothing hides it, and
        // the other would show through the clear pixels at the wall's edge.
        new("seated_idol", RoomDefinitions.Wasteland, 18, 8, [".##.", "####", "####", "####"]),
        new("seated_idol", RoomDefinitions.Wasteland, 26, 8, [".##.", "####", "####", "####"]),
        new("seated_idol", RoomDefinitions.Wasteland, 86, 7, [".##.", "####", "####", "####"]),
        new("seated_idol", RoomDefinitions.RedKihunterShaft, 13, 59, [".#+.", "##++", "##++", "##++"]),
        new("headless_idol", RoomDefinitions.RedKihunterShaft, 1, 72, ["####", "####", "####"]),
        new("headless_idol_cut_on_left", RoomDefinitions.RedKihunterShaft, 1, 50, ["##", "##", "##"], MirrorOf: "headless_idol", Turn: PictureTurn.None, CutLeft: 2),
        new("headless_idol_cut_on_right", RoomDefinitions.RedKihunterShaft, 12, 68, ["###", "###", "###"], MirrorOf: "headless_idol", Turn: PictureTurn.None, CutRight: 1),
        new("ragged_headless_idol", RoomDefinitions.RedKihunterShaft, 2, 19, ["####", "####", "####"]),

        // The pods hanging in the Metal Pirates' room, each from a fitting on the ceiling, three of them a link of chain lower (#5580).
        new("hanging_pod", RoomDefinitions.MetalPirates, 7, 4, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 10, 5, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 17, 5, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 22, 4, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 28, 4, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 35, 5, ["###", "###", "###"]),
        new("hanging_pod", RoomDefinitions.MetalPirates, 38, 4, ["###", "###", "###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 7, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 10, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 17, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 22, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 28, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 35, 3, ["###"]),
        new("hanging_pod_fitting", RoomDefinitions.MetalPirates, 38, 3, ["###"]),
        new("hanging_pod_link", RoomDefinitions.MetalPirates, 11, 4, ["#"]),
        new("hanging_pod_link", RoomDefinitions.MetalPirates, 18, 4, ["#"]),
        new("hanging_pod_link", RoomDefinitions.MetalPirates, 36, 4, ["#"]),

        // The lamps of the hallway to the statues, five standing on its floor and five hanging from its ceiling: one picture,
        // turned upside down where it hangs, the room's top edge cutting off the foot of its column (#5579).
        new("statues_hallway_lamp", RoomDefinitions.StatuesHallway, 14, 11, ["##", "##", "##", "##", "##"]),
        new("statues_hallway_lamp", RoomDefinitions.StatuesHallway, 30, 11, ["##", "##", "##", "##", "##"]),
        new("statues_hallway_lamp", RoomDefinitions.StatuesHallway, 41, 11, ["##", "##", "##", "##", "##"]),
        new("statues_hallway_lamp", RoomDefinitions.StatuesHallway, 58, 11, ["##", "##", "##", "##", "##"]),
        new("statues_hallway_lamp", RoomDefinitions.StatuesHallway, 64, 11, ["##", "##", "##", "##", "##"]),
        new("statues_hallway_lamp_upside_down", RoomDefinitions.StatuesHallway, 14, 0, ["##", "##", "##", "##"], MirrorOf: "statues_hallway_lamp", Turn: PictureTurn.FlipY, CutRows: 1),
        new("statues_hallway_lamp_upside_down", RoomDefinitions.StatuesHallway, 30, 0, ["##", "##", "##", "##"], MirrorOf: "statues_hallway_lamp", Turn: PictureTurn.FlipY, CutRows: 1),
        new("statues_hallway_lamp_upside_down", RoomDefinitions.StatuesHallway, 41, 0, ["##", "##", "##", "##"], MirrorOf: "statues_hallway_lamp", Turn: PictureTurn.FlipY, CutRows: 1),
        new("statues_hallway_lamp_upside_down", RoomDefinitions.StatuesHallway, 58, 0, ["##", "##", "##", "##"], MirrorOf: "statues_hallway_lamp", Turn: PictureTurn.FlipY, CutRows: 1),
        new("statues_hallway_lamp_upside_down", RoomDefinitions.StatuesHallway, 64, 0, ["##", "##", "##", "##"], MirrorOf: "statues_hallway_lamp", Turn: PictureTurn.FlipY, CutRows: 1),

        // The ornament hanging from the ceiling of the Wasteland, three alike, whose red the room's heat pulses (#5589).
        new("norfair_ceiling_ornament", RoomDefinitions.Wasteland, 23, 3, ["##", "##"]),
        new("norfair_ceiling_ornament", RoomDefinitions.Wasteland, 33, 3, ["##", "##"]),
        new("norfair_ceiling_ornament", RoomDefinitions.Wasteland, 44, 3, ["##", "##"]),

        // The housings the growing shutters hang from, each by its middle cell, where its lamp is: green Brinstar's set into the
        // ceiling, Norfair's under the pipes (#5589).
        new("pipe_opening", RoomDefinitions.EarlySupers, 8, 27, ["##"]),
        new(GrowingShutterHousing, RoomDefinitions.EarlySupers, 24, 18, ["###"]),
        new(GrowingShutterHousing, RoomDefinitions.EarlySupers, 33, 18, ["###"]),
        new(GrowingShutterHousing, RoomDefinitions.EarlySupers, 39, 18, ["###"]),
        new(GrowingShutterHousing, RoomDefinitions.IceBeamGate, 63, 37, ["###"]),
        new(GrowingShutterHousing, RoomDefinitions.IceBeamGate, 95, 37, ["###"]),

        // The ends of the great pipe Samus is carried through in Maridia, where it narrows: below Plasma Spark and at the head of
        // the pipe's own room as it stands, and at that room's foot upside down. The pipe's lengths between are the rooms' (#5589).
        new("maridia_pipe_flare", RoomDefinitions.PlasmaSpark, 6, 52, ["####", "####", "####", "####", ".##."]),
        new("maridia_pipe_flare", RoomDefinitions.Toilet, 6, 4, ["####", "####", "####", "####", ".##."]),
        new("maridia_pipe_flare_upside_down", RoomDefinitions.Toilet, 6, 151, [".##.", "####", "####", "####", "####"], MirrorOf: "maridia_pipe_flare", Turn: PictureTurn.FlipY),

        // The crates heaped up in Draygon's room, ten alike. Four stand behind others and show only where those do not cover them.
        // Of an eleventh, at column 19, row 7, one block is seen, and that block stays the room's: whole, it would show through
        // the corner of the crate before it (#5590).
        new("crate", RoomDefinitions.Draygon, 16, 4, ["##", "##"]),
        new("crate", RoomDefinitions.Draygon, 25, 4, ["##", "##"]),
        new("crate", RoomDefinitions.Draygon, 24, 6, ["##", "##"]),
        new("crate", RoomDefinitions.Draygon, 21, 5, ["##", "+#"]),
        new("crate", RoomDefinitions.Draygon, 20, 6, ["##", "##"]),
        new("crate", RoomDefinitions.Draygon, 19, 8, ["##", "#+"]),
        new("crate", RoomDefinitions.Draygon, 20, 9, ["##", "##"]),
        new("crate", RoomDefinitions.Draygon, 16, 8, ["##", "+#"]),
        new("crate", RoomDefinitions.Draygon, 15, 9, ["##", "#+"]),
        new("crate", RoomDefinitions.Draygon, 16, 10, ["##", "##"]),

        // Tourian's bulbs in the ceiling, each with the piece of ceiling its blocks are drawn on, and its domed posts, one picture
        // shown as it stands, mirrored and hanging. The column a post stands on differs from one to the next and is the room's (#5587).
        new("tourian_bulb", RoomDefinitions.BigBoy, 6, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.BigBoy, 14, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.BigBoy, 23, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.BigBoy, 37, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.BigBoy, 55, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.BlueHopper, 15, 2, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.DustTorizo, 15, 2, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.TourianEyeDoor, 19, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.TourianEyeDoor, 25, 1, ["##", "##", "##"]),
        new("tourian_bulb", RoomDefinitions.TourianEyeDoor, 35, 1, ["##", "##", "##"]),
        new("tourian_post", RoomDefinitions.BigBoy, 17, 12, ["##", "##"]),
        new("tourian_post", RoomDefinitions.BigBoy, 25, 12, ["##", "##"]),
        new("tourian_post", RoomDefinitions.BigBoy, 36, 12, ["##", "##"]),
        new("tourian_post", RoomDefinitions.BigBoy, 49, 12, ["##", "##"]),
        new("tourian_post", RoomDefinitions.BlueHopper, 14, 10, ["##", "##"]),
        new("tourian_post", RoomDefinitions.BlueHopper, 23, 9, ["##", "##"]),
        new("tourian_post", RoomDefinitions.Seaweed, 9, 26, ["##", "##"]),
        new("tourian_post", RoomDefinitions.Seaweed, 2, 28, ["##", "##"]),
        new("tourian_post", RoomDefinitions.TourianEyeDoor, 9, 8, ["##", "##"]),
        new("tourian_post", RoomDefinitions.TourianEyeDoor, 14, 7, ["##", "##"]),
        new("tourian_post", RoomDefinitions.TourianEyeDoor, 21, 8, ["##", "##"]),
        new("tourian_post", RoomDefinitions.TourianEyeDoor, 33, 10, ["##", "##"]),
        new("tourian_post", RoomDefinitions.TourianEyeDoor, 53, 9, ["##", "##"]),
        new("tourian_post_mirrored", RoomDefinitions.TourianEyeDoor, 41, 8, ["##", "##"], MirrorOf: "tourian_post"),
        new("tourian_post_mirrored", RoomDefinitions.TourianEyeDoor, 46, 10, ["##", "##"], MirrorOf: "tourian_post"),
        new("tourian_post_upside_down", RoomDefinitions.BlueHopper, 6, 3, ["##", "##"], MirrorOf: "tourian_post", Turn: PictureTurn.FlipY),
        new("tourian_post_upside_down", RoomDefinitions.DustTorizo, 24, 3, ["##", "##"], MirrorOf: "tourian_post", Turn: PictureTurn.FlipY),

        // The pipes of the station rooms and the domed vents in their floors: a length of pipe, a joint, a flange, a cap, a mouth and
        // a vent, each a picture of its own in every set of graphics. First the pipes in the ceilings that end in an open mouth, and
        // the vents (#5583).
        .. Pipe(RoomDefinitions.BigPinkSaveRoom, 4, 1),
        .. Pipe(RoomDefinitions.BigPinkSaveRoom, 2, 3),
        .. Pipe(RoomDefinitions.DachoraEnergyRefill, 4, 2),
        .. Pipe(RoomDefinitions.DachoraEnergyRefill, 2, 3),
        .. Pipe(RoomDefinitions.EtecoonSave, 4, 1),
        .. Pipe(RoomDefinitions.EtecoonSave, 2, 3),
        .. Pipe(RoomDefinitions.GreenBrinstarMap, 4, 2),
        .. Pipe(RoomDefinitions.GreenBrinstarMissileRefill, 4, 2),
        .. Pipe(RoomDefinitions.GreenBrinstarSave, 4, 1),
        .. Pipe(RoomDefinitions.GreenBrinstarSave, 2, 3),
        .. Pipe(RoomDefinitions.KraidRefill, 4, 2),
        .. Pipe(RoomDefinitions.KraidRefill, 2, 3),
        .. Pipe(RoomDefinitions.RedBrinstarSave, 4, 2),
        .. Pipe(RoomDefinitions.RedBrinstarSave, 2, 3),
        .. Pipe(RoomDefinitions.RedTowerRefill, 4, 2),
        .. Pipe(RoomDefinitions.RedTowerRefill, 2, 3),
        .. Pipe(RoomDefinitions.WarehouseSave, 4, 2),
        .. Pipe(RoomDefinitions.WarehouseSave, 2, 3),
        .. Pipe(RoomDefinitions.CrateriaMap, 10, 2),
        .. Pipe(RoomDefinitions.CrateriaSave, 4, 1),
        .. Pipe(RoomDefinitions.CrateriaSave, 2, 3),
        .. Pipe(RoomDefinitions.AqueductSave, 4, 1),
        .. Pipe(RoomDefinitions.AqueductSave, 2, 3),
        .. Pipe(RoomDefinitions.DraygonSave, 4, 1),
        .. Pipe(RoomDefinitions.DraygonSave, 2, 2),
        .. Pipe(RoomDefinitions.ForgottenHighwaySave, 4, 2),
        .. Pipe(RoomDefinitions.ForgottenHighwaySave, 2, 3),
        .. Pipe(RoomDefinitions.GlassTunnelSave, 4, 2),
        .. Pipe(RoomDefinitions.GlassTunnelSave, 2, 3),
        .. Pipe(RoomDefinitions.MaridiaEnergyRefill, 4, 2),
        .. Pipe(RoomDefinitions.MaridiaEnergyRefill, 2, 3),
        .. Pipe(RoomDefinitions.MaridiaMap, 10, 2),
        .. Pipe(RoomDefinitions.MaridiaMissileRefill, 4, 2),
        .. Pipe(RoomDefinitions.MaridiaMissileRefill, 2, 3),
        .. Pipe(RoomDefinitions.BubbleMountainSave, 4, 1),
        .. Pipe(RoomDefinitions.BubbleMountainSave, 2, 3),
        .. Pipe(RoomDefinitions.CrocomireSave, 4, 2),
        .. Pipe(RoomDefinitions.CrocomireSave, 2, 3),
        .. Pipe(RoomDefinitions.FrogSave, 4, 1),
        .. Pipe(RoomDefinitions.FrogSave, 2, 2),
        .. Pipe(RoomDefinitions.GoldenTorizoEnergyRefill, 4, 2),
        .. Pipe(RoomDefinitions.GoldenTorizoEnergyRefill, 2, 3),
        .. Pipe(RoomDefinitions.LowerNorfairElevatorSave, 4, 1),
        .. Pipe(RoomDefinitions.LowerNorfairElevatorSave, 2, 3),
        .. Pipe(RoomDefinitions.LowerNorfairSave, 4, 2),
        .. Pipe(RoomDefinitions.LowerNorfairSave, 2, 3),
        .. Pipe(RoomDefinitions.NorfairMap, 4, 2),
        .. Pipe(RoomDefinitions.PostCrocomireSave, 4, 2),
        .. Pipe(RoomDefinitions.PostCrocomireSave, 2, 3),
        .. Pipe(RoomDefinitions.UpperNorfairRefill, 4, 2),
        .. Pipe(RoomDefinitions.UpperNorfairRefill, 2, 3),
        .. Pipe(RoomDefinitions.MotherBrainSave, 4, 1),
        .. Pipe(RoomDefinitions.MotherBrainSave, 2, 3),
        .. Pipe(RoomDefinitions.TourianRecharge, 4, 2),
        .. Pipe(RoomDefinitions.TourianRecharge, 2, 3),
        .. Pipe(RoomDefinitions.UpperTourianSave, 4, 2),
        .. Pipe(RoomDefinitions.UpperTourianSave, 2, 3),
        .. Pipe(RoomDefinitions.WreckedShipMap, 4, 2),
        .. Pipe(RoomDefinitions.WreckedShipSave, 4, 2),
        .. Pipe(RoomDefinitions.WreckedShipSave, 2, 3),
        new("floor_vent", RoomDefinitions.DachoraEnergyRefill, 6, 12, ["##"]),
        new("floor_vent", RoomDefinitions.GreenBrinstarMap, 6, 12, ["##"]),
        new("floor_vent", RoomDefinitions.GreenBrinstarMissileRefill, 6, 12, ["##"]),
        new("floor_vent", RoomDefinitions.RedTowerRefill, 6, 12, ["##"]),
        new("floor_vent", RoomDefinitions.CrateriaMap, 8, 12, ["##"]),
        new("floor_vent", RoomDefinitions.MaridiaEnergyRefill, 4, 12, ["##"]),
        new("floor_vent", RoomDefinitions.MaridiaMap, 8, 12, ["##"]),
        new("floor_vent", RoomDefinitions.MaridiaMissileRefill, 4, 12, ["##"]),
        new("floor_vent", RoomDefinitions.GoldenTorizoEnergyRefill, 4, 12, ["##"]),
        new("floor_vent", RoomDefinitions.NorfairMap, 6, 12, ["##"]),
        new("floor_vent", RoomDefinitions.UpperNorfairRefill, 4, 12, ["##"]),
        new("floor_vent", RoomDefinitions.WreckedShipMap, 6, 12, ["##"]),

        // The pipes in those ceilings that are closed by a cap, and those that stand under the floors, which are the same parts upside
        // down: a letter for each part, from the top, l a length, j a joint, f a flange, c a cap and m the neck of a mouth that a save
        // station stands on. Where a room's rock, or another pipe, covers one half of a pipe, the whole pipe stands behind it (#5583).
        .. CappedPipe("llc", 6, SaveRoomsWithDoorOnRight),
        .. CappedPipe("ljc", 6, SaveRoomsWithDoorOnLeft),
        .. CappedPipe("ljc", 11, SaveRoomsWithTwoDoors),
        .. CappedPipe("lljc", 2, MapRoomsWithDoorOnRight),
        .. CappedPipe("lljc", 6, MapRoomsWithDoorOnRight),
        .. CappedPipe("lljc", 8, [RoomDefinitions.CrateriaMap, RoomDefinitions.MaridiaMap], mirrored: true),
        .. CappedPipe("lljc", 12, [RoomDefinitions.CrateriaMap, RoomDefinitions.MaridiaMap], mirrored: true),
        .. CappedPipe("lljc", 6, [RoomDefinitions.DachoraEnergyRefill, RoomDefinitions.RedTowerRefill]),
        .. CappedPipe("lllc", 2, [RoomDefinitions.GreenBrinstarMissileRefill]),
        .. CappedPipe("ljfc", 6, [RoomDefinitions.GreenBrinstarMissileRefill]),
        .. CappedPipe("lljc", 6, [RoomDefinitions.KraidRefill, RoomDefinitions.TourianRecharge]),
        .. CappedPipe("lljc", 6, [RoomDefinitions.MaridiaEnergyRefill, RoomDefinitions.MaridiaMissileRefill, RoomDefinitions.GoldenTorizoEnergyRefill]),
        .. CappedPipe("lljc", 6, [RoomDefinitions.UpperNorfairRefill]),
        .. StandingPipe("jll", 0, 13, SaveRoomsWithDoorOnRight, cells: "+#"),
        .. StandingPipe("mjll", 5, 12, SaveRoomsWithDoorOnRight),
        .. StandingPipe("jlll", 0, 12, SaveRoomsWithDoorOnLeft, cells: "+#"),
        .. StandingPipe("jll", 2, 13, SaveRoomsWithDoorOnLeft, cells: "+#"),
        .. StandingPipe("jll", 12, 13, SaveRoomsWithDoorOnLeft, cells: "+#"),
        .. StandingPipe("mjll", 7, 12, SaveRoomsWithDoorOnLeft),
        .. StandingPipe("jl", 1, 14, SaveRoomsWithTwoDoors, cells: "+#"),
        .. StandingPipe("jll", 0, 13, SaveRoomsWithTwoDoors, cells: "+#"),
        .. StandingPipe("mjll", 7, 12, SaveRoomsWithTwoDoors),
        .. StandingPipe("cjll", 2, 12, MapRoomsWithDoorOnRight),
        .. StandingPipe("fjll", 4, 12, MapRoomsWithDoorOnRight),
        .. StandingPipe("jll", 6, 13, MapRoomsWithDoorOnRight),
        .. StandingPipe("jll", 8, 13, [RoomDefinitions.CrateriaMap, RoomDefinitions.MaridiaMap]),
        .. StandingPipe("fjll", 10, 12, [RoomDefinitions.CrateriaMap, RoomDefinitions.MaridiaMap]),
        .. StandingPipe("cjll", 12, 12, [RoomDefinitions.CrateriaMap, RoomDefinitions.MaridiaMap], mirrored: true),
        .. StandingPipe("jll", 0, 13, [RoomDefinitions.DachoraEnergyRefill, RoomDefinitions.RedTowerRefill], cells: "+#"),
        .. StandingPipe("j", 5, 13, [RoomDefinitions.DachoraEnergyRefill, RoomDefinitions.RedTowerRefill], cells: "#+"),
        .. StandingPipe("fjl", 6, 13, [RoomDefinitions.DachoraEnergyRefill, RoomDefinitions.RedTowerRefill]),
        .. StandingPipe("cfjl", 8, 12, [RoomDefinitions.DachoraEnergyRefill, RoomDefinitions.RedTowerRefill]),
        .. StandingPipe("fjl", 4, 13, [RoomDefinitions.GreenBrinstarMissileRefill], cells: "+#"),
        .. StandingPipe("fjl", 6, 13, [RoomDefinitions.GreenBrinstarMissileRefill]),
        .. StandingPipe("cfjl", 8, 12, [RoomDefinitions.GreenBrinstarMissileRefill]),
        .. StandingPipe("jlll", 0, 12, [RoomDefinitions.KraidRefill, RoomDefinitions.TourianRecharge], cells: "+#"),
        .. StandingPipe("j", 3, 13, [RoomDefinitions.KraidRefill, RoomDefinitions.TourianRecharge], cells: "#+"),
        .. StandingPipe("jl", 4, 14, [RoomDefinitions.KraidRefill, RoomDefinitions.TourianRecharge]),
        .. StandingPipe("jl", 10, 14, [RoomDefinitions.KraidRefill, RoomDefinitions.TourianRecharge]),
        .. StandingPipe("jlll", 0, 12, [RoomDefinitions.MaridiaEnergyRefill, RoomDefinitions.MaridiaMissileRefill, RoomDefinitions.GoldenTorizoEnergyRefill], cells: "+#"),
        new("pipe_joint_upside_down_cut_on_right", RoomDefinitions.MaridiaEnergyRefill, 3, 13, ["#"], MirrorOf: "pipe_joint", Turn: PictureTurn.FlipY, CutRight: 1),
        new("pipe_joint_upside_down_cut_on_right", RoomDefinitions.MaridiaMissileRefill, 3, 13, ["#"], MirrorOf: "pipe_joint", Turn: PictureTurn.FlipY, CutRight: 1),
        new("pipe_joint_upside_down_cut_on_right", RoomDefinitions.GoldenTorizoEnergyRefill, 3, 13, ["#"], MirrorOf: "pipe_joint", Turn: PictureTurn.FlipY, CutRight: 1),
        new("pipe_joint_upside_down_cut_on_right", RoomDefinitions.UpperNorfairRefill, 3, 13, ["#"], MirrorOf: "pipe_joint", Turn: PictureTurn.FlipY, CutRight: 1),
        new("pipe_collar", RoomDefinitions.MaridiaEnergyRefill, 4, 13, ["##"]),
        new("pipe_collar", RoomDefinitions.MaridiaMissileRefill, 4, 13, ["##"]),
        new("pipe_collar", RoomDefinitions.GoldenTorizoEnergyRefill, 4, 13, ["##"]),
        new("pipe_collar", RoomDefinitions.UpperNorfairRefill, 4, 13, ["##"]),
        .. StandingPipe("jl", 4, 14, [RoomDefinitions.MaridiaEnergyRefill, RoomDefinitions.MaridiaMissileRefill, RoomDefinitions.GoldenTorizoEnergyRefill]),
        .. StandingPipe("jll", 13, 13, [RoomDefinitions.MaridiaEnergyRefill, RoomDefinitions.MaridiaMissileRefill, RoomDefinitions.GoldenTorizoEnergyRefill]),
        .. StandingPipe("jll", 0, 13, [RoomDefinitions.UpperNorfairRefill], cells: "+#"),
        .. StandingPipe("j", 11, 14, [RoomDefinitions.UpperNorfairRefill], cells: "#+"),
        .. StandingPipe("jl", 4, 14, [RoomDefinitions.UpperNorfairRefill]),
        .. StandingPipe("cfjl", 9, 12, [RoomDefinitions.UpperNorfairRefill]),

        // The collar between the vent in the floor of four refill rooms and the pipe under it, and the half that is seen of a joint
        // beside it. The collar has clear pixels, which the whole joint would show through, so what stands there is the piece of the
        // joint's picture that is seen (#5583).

        // The openings of the pipes that enemies come out of in green and red Brinstar, one picture shown upright on a floor and lying
        // on its side on a wall. Two of Green Hill Zone's are the ends of a pipe that Samus passes through, which the X-ray scope sees
        // as nothing. One in Spore Spawn's super missile room is a block that crumbles, and stays the room's (#5583).
        new("pipe_opening", RoomDefinitions.BigPink, 43, 9, ["##"]),
        new("pipe_opening", RoomDefinitions.BigPink, 42, 34, ["##"]),
        new("pipe_opening", RoomDefinitions.BigPink, 49, 84, ["##"]),
        new("pipe_opening", RoomDefinitions.EtecoonEnergyTank, 36, 29, ["##"]),
        new("pipe_opening", RoomDefinitions.EtecoonEnergyTank, 46, 29, ["##"]),
        new("pipe_opening", RoomDefinitions.EtecoonEnergyTank, 66, 29, ["##"]),
        new("pipe_opening", RoomDefinitions.KraidEyeDoor, 8, 28, ["##"]),
        new("pipe_opening", RoomDefinitions.SporeSpawnFarming, 13, 11, ["##"]),
        new("pipe_opening", RoomDefinitions.SporeSpawnFarming, 16, 11, ["##"]),
        new("pipe_opening", RoomDefinitions.SporeSpawnFarming, 23, 11, ["##"]),
        new("pipe_opening", RoomDefinitions.SporeSpawnSuper, 11, 11, ["##"]),
        new("pipe_opening_facing_left", RoomDefinitions.GreenHillZone, 22, 17, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipY),
        new("pipe_opening_facing_left", RoomDefinitions.GreenHillZone, 47, 23, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipY),
        new("pipe_opening_facing_left", RoomDefinitions.GreenHillZone, 55, 33, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipY),
        new("pipe_opening_facing_left", RoomDefinitions.GreenHillZone, 85, 45, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipY),
        new("pipe_opening_facing_left", RoomDefinitions.RedTower, 12, 84, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipY),
        new("pipe_opening_facing_right", RoomDefinitions.GreenHillZone, 35, 29, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipX),
        new("pipe_opening_facing_right", RoomDefinitions.GreenHillZone, 59, 23, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipX),
        new("pipe_opening_facing_right", RoomDefinitions.GreenHillZone, 80, 51, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipX),
        new("pipe_opening_facing_right", RoomDefinitions.RedTower, 1, 82, ["#", "#"], MirrorOf: "pipe_opening", Turn: PictureTurn.SwapAxes | PictureTurn.FlipX),

        // The openings that enemies come out of in the floor of Lower Norfair's Plowerhouse, another drawing than Brinstar's, whose
        // rim the heat makes glow (#5583).
        new("norfair_pipe_opening", RoomDefinitions.Plowerhouse, 11, 10, ["##"]),
        new("norfair_pipe_opening", RoomDefinitions.Plowerhouse, 23, 10, ["##"]),
        new("norfair_pipe_opening", RoomDefinitions.Plowerhouse, 35, 10, ["##"]),

        // The machine of Ceres's laboratory, broken in two: what hangs from the ceiling on its shaft, and what stands on the shaft
        // from the floor, with its two monitors. Where the shaft runs through open cells, which its blocks in the ceiling and the floor
        // show too, the X-ray scope sees nothing. The scientists lying by it are not of it (#5592).
        new("laboratory_machine_top", RoomDefinitions.DeadScientist, 13, 0,
        [
            ".####.",
            ".####.",
            ".####.",
            ".####.",
            "######",
            "######",
            ".####.",
            "..##..",
        ]),
        new("laboratory_machine_bottom", RoomDefinitions.DeadScientist, 11, 8,
        [
            ".......###",
            "###.##.###",
            "##########",
            "##########",
            "...####...",
            "...####...",
            "...####...",
            "...####...",
        ]),
        new("ceres_door_frame", RoomDefinitions.DeadScientist, 0, 6, ["##", "##", "##", "##"]),
        new("ceres_door_frame_mirrored", RoomDefinitions.DeadScientist, 30, 6, ["##", "##", "##", "##"], MirrorOf: "ceres_door_frame"),

        // The plant round the hole in the floor of the Beta Power Bomb room, which looks as those that seize Samus do and is none: its
        // mouth is open air, which she falls through (#5542).
        new(EngineAssetWriter.PlantThing, RoomDefinitions.BetaPowerBomb, 6, 13, ["####", "####"], Moves: true, AirSeenAsNothing: true),

        // The plants that seize Samus, as they wait for her: those in a floor, and those in Hellway's ceiling, which are the same picture
        // turned top for bottom. Each stands two cells left of its own block; the looks it chews with are its patches' (#5542). The scope
        // sees nothing of the middle of its leaves, which is open air, and sees its mouth, which is not, as it is shown (#5649).
        new(EngineAssetWriter.PlantThing, RoomDefinitions.AlphaPowerBomb, 27, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.AlphaPowerBomb, 33, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.AlphaPowerBomb, 39, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.BetaPowerBomb, 13, 13, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.BetaPowerBomb, 21, 13, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.HangingPlantThing, RoomDefinitions.Hellway, 5, 3, ["####", "####"], MirrorOf: EngineAssetWriter.PlantThing, Turn: PictureTurn.FlipY, Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.HangingPlantThing, RoomDefinitions.Hellway, 9, 3, ["####", "####"], MirrorOf: EngineAssetWriter.PlantThing, Turn: PictureTurn.FlipY, Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.HangingPlantThing, RoomDefinitions.Hellway, 21, 3, ["####", "####"], MirrorOf: EngineAssetWriter.PlantThing, Turn: PictureTurn.FlipY, Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 6, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 10, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 14, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 24, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 28, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),
        new(EngineAssetWriter.PlantThing, RoomDefinitions.Hellway, 32, 12, ["####", "####"], Moves: true, AirSeenAsNothing: true),

        // The soldier lying dead against a pillar outside Kraid's room (#5591).
        new("dead_soldier", RoomDefinitions.KraidEyeDoor, 19, 25, ["##.", "###"]),

        // The dragon built into the rock over Lava Dive: its neck and head to the tip of its beak, its throat, and its lower jaw with
        // the teeth on it. The teeth under its upper jaw are those that hang from the cave's rock everywhere, and stay the room's (#5593).
        new("dragon_head", RoomDefinitions.LavaDive, 7, 3,
        [
            "#######......",
            "#########....",
            "###########..",
            "...##########",
            "....#.......#",
            "....#........",
            "....#........",
            "....#######..",
            "...########..",
        ]),

        // The glass tunnel through the cave of the Crateria Tube, one length of it, which the room is two of. The cave's rock
        // above and below it is the room's (#5600).
        new("crateria_tunnel_length", RoomDefinitions.CrateriaTube, 0, 6, ["########", "########", "########", "########"]),
        new("crateria_tunnel_length", RoomDefinitions.CrateriaTube, 8, 6, ["########", "########", "########", "########"]),

        // The glass domes of the housings that the Wrecked Ship kept its Atomics in: two with the Atomic in them, dark while the
        // power is off and alight once it is back; and those that stand empty, or hang so, whole while it is off and broken once
        // it is back, when the air in them hurts. Light passes the glass (#5594).
        new("atomic_dome", RoomDefinitions.WreckedShipEastSuper, 52, 7, ["##"], LightPasses: true),
        new("atomic_dome", RoomDefinitions.WreckedShipEastSuper, 59, 7, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.Attic, 18, 11, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.Attic, 40, 11, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.Attic, 92, 11, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.Attic, 54, 13, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.WreckedShipMainShaft, 66, 124, ["##"], LightPasses: true),
        new("empty_atomic_dome", RoomDefinitions.WreckedShipMainShaft, 76, 124, ["##"], LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.Attic, 13, 5, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.Attic, 46, 6, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.Attic, 98, 7, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.Attic, 66, 8, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.Attic, 76, 8, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.WreckedShipEastSuper, 9, 5, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.WreckedShipEastSuper, 17, 5, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.WreckedShipEastSuper, 28, 5, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),
        new("empty_atomic_dome_upside_down", RoomDefinitions.WreckedShipEastSuper, 36, 5, ["##"], MirrorOf: "empty_atomic_dome", Turn: PictureTurn.FlipY, LightPasses: true),

        // The metal columns those domes are set in, which stand from the floor or hang from the ceiling and stop light: the ring of lamps
        // next to the dome, and then stretches with wires in them, joints and plain lengths, each one picture, as the columns are not
        // as long and are made up differently. None is turned over where it hangs (#5594).
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 52, 8, "rwjljtjl"),
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 59, 8, "rwjljtjl"),
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 9, 2, "jtr"),
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 17, 2, "jtr"),
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 28, 2, "jtr"),
        .. HousingColumn(RoomDefinitions.WreckedShipEastSuper, 36, 2, "jtr"),
        .. HousingColumn(RoomDefinitions.Attic, 18, 12, "rwjl"),
        .. HousingColumn(RoomDefinitions.Attic, 40, 12, "rtjl"),
        .. HousingColumn(RoomDefinitions.Attic, 92, 12, "rtjl"),
        .. HousingColumn(RoomDefinitions.Attic, 54, 14, "rl"),
        .. HousingColumn(RoomDefinitions.Attic, 13, 0, "jlllr"),
        .. HousingColumn(RoomDefinitions.Attic, 46, 0, "jllllr"),
        .. HousingColumn(RoomDefinitions.Attic, 98, 0, "lllljtr"),
        .. HousingColumn(RoomDefinitions.Attic, 66, 0, "lllljtwr"),
        .. HousingColumn(RoomDefinitions.Attic, 76, 0, "lllljtwr"),
        .. HousingColumn(RoomDefinitions.WreckedShipMainShaft, 66, 125, "rt"),
        .. HousingColumn(RoomDefinitions.WreckedShipMainShaft, 76, 125, "rw"),

        // The Wrecked Ship's map and save stations while the ship has no power: the rooms place no station then, and what their
        // levels draw is only seen. With the power on, the same cells are the stations' (#5510).
        new("unpowered_map_station", RoomDefinitions.WreckedShipMap, 3, 9, [".##.", "####", ".##."], OnlyIn: RoomGraphicsSet.WreckedShipMapPowerOff),
        new("unpowered_save_station", RoomDefinitions.WreckedShipSave, 7, 6, ["##", "##", "##", "##", "##", "##"], OnlyIn: RoomGraphicsSet.WreckedShipMapPowerOff),
    ];

    /// <summary>What the housing a growing shutter hangs from is called, whose lamp glows (<c>EngineAssetWriter.WriteShutterLampGlows</c>).</summary>
    internal const string GrowingShutterHousing = "growing_shutter_housing";
    /// <summary>What the straight tubes under Mother Brain's tank are called, the one on the left of the main tube and the one on its right.</summary>
    internal const string MotherBrainTubeLeft = "mother_brain_tube_left", MotherBrainTubeRight = "mother_brain_tube_right";

    /// <summary>A Chozo sitting in a room with an item in its hand, facing left, or right where it is mirrored. The cell over its hand is the item's, and none of it.</summary>
    /// <param name="room">The room.</param>
    /// <param name="column">The column of the first of the three by three cells it sits in.</param>
    /// <param name="row">The row of that cell.</param>
    /// <param name="mirrored">Whether it faces right.</param>
    private static ThingInBlocks SeatedChozo(RoomDefinition room, int column, int row, bool mirrored = false) => mirrored
        ? new("seated_chozo_mirrored", room, column, row, ["##.", "###", "###"], MirrorOf: "seated_chozo")
        : new("seated_chozo", room, column, row, [".##", "###", "###"]);

    /// <summary>
    /// A pipe that comes down out of a station room's ceiling: one length of it or two, a joint and the mouth, or a length and the
    /// mouth alone where the mouth is in the second row. Its joints are drawn with two of the cartridge's blocks, which are alike.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="column">The first of the two columns it is wide.</param>
    /// <param name="row">The first of the two rows of its mouth.</param>
    private static IEnumerable<ThingInBlocks> Pipe(RoomDefinition room, int column, int row)
    {
        int lengths = row == 1 ? 1 : row - 1;
        for (int length = 0; length < lengths; length++)
            yield return new("pipe_length", room, column, length, ["##"]);
        if (lengths < row)
            yield return new("pipe_joint", room, column, lengths, ["##"]);
        yield return new("pipe_mouth", room, column, row, ["##", "##"]);
    }

    /// <summary>A pipe that comes down out of the ceiling of each of some station rooms and ends in a cap.</summary>
    /// <param name="parts">Its parts, a letter each from the ceiling down (<see cref="PipeParts"/>).</param>
    /// <param name="column">The first of the two columns it is wide.</param>
    /// <param name="rooms">The rooms, which it stands in alike.</param>
    /// <param name="mirrored">Whether its cap, whose two halves differ, is turned left for right.</param>
    private static IEnumerable<ThingInBlocks> CappedPipe(string parts, int column, RoomDefinition[] rooms, bool mirrored = false) =>
        PipeParts(parts, column, 0, rooms, PictureTurn.None, mirrored, "##");

    /// <summary>A pipe that stands under the floor of each of some station rooms, its parts those of the ceilings' upside down.</summary>
    /// <param name="parts">Its parts, a letter each from the top down (<see cref="PipeParts"/>).</param>
    /// <param name="column">The first of the two columns it is wide.</param>
    /// <param name="row">The row of its topmost part.</param>
    /// <param name="rooms">The rooms, which it stands in alike.</param>
    /// <param name="mirrored">Whether its cap, whose two halves differ, is turned left for right.</param>
    /// <param name="cells">Which half of it is seen (<see cref="ThingInBlocks.Cells"/>), where the other is behind rock or another pipe.</param>
    private static IEnumerable<ThingInBlocks> StandingPipe(string parts, int column, int row, RoomDefinition[] rooms, bool mirrored = false, string cells = "##") =>
        PipeParts(parts, column, row, rooms, PictureTurn.FlipY, mirrored, cells);

    /// <summary>
    /// The parts of a pipe in each of some rooms, one row of cells each: l a length, j a joint, f a flange, c a cap, and m the
    /// neck of a mouth, the row of its picture next to the pipe, whose flare the station standing on it leaves no room for.
    /// </summary>
    /// <param name="parts">The parts, a letter each from the top down.</param>
    /// <param name="column">The first of the two columns it is wide.</param>
    /// <param name="row">The row of its topmost part.</param>
    /// <param name="rooms">The rooms.</param>
    /// <param name="turn">How the parts' pictures are turned: not at all in a ceiling, upside down under a floor.</param>
    /// <param name="mirrored">Whether its cap is turned left for right besides.</param>
    /// <param name="cells">The cells of each part.</param>
    /// <exception cref="ArgumentException">A letter is no part, or a neck is asked for in a ceiling, where the mouths are whole.</exception>
    private static IEnumerable<ThingInBlocks> PipeParts(string parts, int column, int row, RoomDefinition[] rooms, PictureTurn turn, bool mirrored, string cells)
    {
        foreach (RoomDefinition room in rooms)
        {
            for (int down = 0; down < parts.Length; down++)
            {
                string part = parts[down] switch
                {
                    'l' => "pipe_length",
                    'j' => "pipe_joint",
                    'f' => "pipe_flange",
                    'c' => "pipe_cap",
                    'm' when turn == PictureTurn.FlipY => "pipe_mouth",
                    _ => throw new ArgumentException($"\"{parts[down]}\" is no part of a pipe turned {turn}.", nameof(parts)),
                };
                bool turnedOver = mirrored && parts[down] == 'c';
                PictureTurn shown = turnedOver ? turn | PictureTurn.FlipX : turn;
                string name = $"{part}{(turn == PictureTurn.FlipY ? "_upside_down" : "")}{(turnedOver ? "_mirrored" : "")}";
                yield return shown == PictureTurn.None ? new(name, room, column, row + down, [cells])
                    : new(name, room, column, row + down, [cells], MirrorOf: part, Turn: shown, CutRows: parts[down] == 'm' ? 1 : 0);
            }
        }
    }

    /// <summary>
    /// The metal column that a dome of an Atomic's housing is set in, two cells wide, its parts a row of cells each: r the ring of
    /// lamps, w a stretch with two wires in it, t one with its wires tangled, j a joint and l a plain length.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="column">The first of its two columns of cells.</param>
    /// <param name="row">The row of its topmost part.</param>
    /// <param name="parts">Its parts, a letter each from the top down.</param>
    /// <exception cref="ArgumentException">A letter is no part.</exception>
    private static IEnumerable<ThingInBlocks> HousingColumn(RoomDefinition room, int column, int row, string parts) =>
        parts.Select((part, down) => new ThingInBlocks(part switch
        {
            'r' => "atomic_housing_ring",
            'w' => "atomic_housing_wires",
            't' => "atomic_housing_tangled_wires",
            'j' => "atomic_housing_joint",
            'l' => "atomic_housing_length",
            _ => throw new ArgumentException($"\"{part}\" is no part of a housing's column.", nameof(parts)),
        }, room, column, row + down, ["##"]));

    /// <summary>The save rooms with one door, on the right. Their pipes stand alike.</summary>
    private static RoomDefinition[] SaveRoomsWithDoorOnRight =>
    [
        RoomDefinitions.BigPinkSaveRoom, RoomDefinitions.EtecoonSave, RoomDefinitions.GreenBrinstarSave, RoomDefinitions.CrateriaSave,
        RoomDefinitions.AqueductSave, RoomDefinitions.BubbleMountainSave, RoomDefinitions.LowerNorfairElevatorSave, RoomDefinitions.MotherBrainSave,
    ];

    /// <summary>The save rooms with one door, on the left. Their pipes stand alike.</summary>
    private static RoomDefinition[] SaveRoomsWithDoorOnLeft =>
    [
        RoomDefinitions.RedBrinstarSave, RoomDefinitions.WarehouseSave, RoomDefinitions.ForgottenHighwaySave, RoomDefinitions.GlassTunnelSave,
        RoomDefinitions.CrocomireSave, RoomDefinitions.LowerNorfairSave, RoomDefinitions.PostCrocomireSave, RoomDefinitions.UpperTourianSave,
        RoomDefinitions.WreckedShipSave,
    ];

    /// <summary>The save rooms with a door on either side. Their pipes stand alike.</summary>
    private static RoomDefinition[] SaveRoomsWithTwoDoors =>
    [
        RoomDefinitions.DraygonSave, RoomDefinitions.FrogSave,
    ];

    /// <summary>The map rooms with their door on the right. Their pipes stand alike.</summary>
    private static RoomDefinition[] MapRoomsWithDoorOnRight =>
    [
        RoomDefinitions.GreenBrinstarMap, RoomDefinitions.NorfairMap, RoomDefinitions.WreckedShipMap,
    ];

    /// <summary>The picture of a cell whose picture is a thing's: a tile with nothing drawn on it, one for every set of graphics.</summary>
    private const string ThingsPicture = "tiles/clear.png";

    /// <summary>
    /// The picture of a cell whose picture is that of a thing light passes (<see cref="ThingInBlocks.LightPasses"/>): as clear as
    /// <see cref="ThingsPicture"/>, under a name of its own, as a room says by a tile's picture whether light passes it.
    /// </summary>
    private const string GlassPicture = "tiles/clear_glass.png";

    /// <summary>
    /// Leaves what <paramref name="tile"/> shows to a thing placed in the room: it keeps its kind and shows the clear picture
    /// (<see cref="ThingsPicture"/>), or glass's (<see cref="GlassPicture"/>).
    /// </summary>
    /// <param name="tile">The tile, solid, a slope, open or a block with no pictures of its own, as a spike, made as one that shows nothing.</param>
    /// <param name="path">Where the layout is written, for the error.</param>
    /// <param name="lightPasses">Whether light passes the thing there.</param>
    /// <exception cref="InvalidDataException">The tile is a block with pictures of its own, whole, breaking or growing back.</exception>
    private void LeaveToAThing(TileData tile, string path, bool lightPasses = false)
    {
        if (tile.Block is { } block && _blockTypes[block] is not { Pictures: null, Breaking: null, Regrowing: null })
            throw new InvalidDataException($"A cell of the layout {path} whose picture is a thing's is the block {block}, which has pictures of its own.");
        (string picture, string source) = lightPasses
            ? (GlassPicture, "a tile with nothing drawn on it, for a cell whose picture is that of a thing of glass placed in the room, which light passes")
            : (ThingsPicture, "a tile with nothing drawn on it, for a cell whose picture is that of a thing placed in the room");
        if (!_tree.Holds(picture))
            _tree.WritePicture(picture, Block, Block, new RgbaPixel[Block * Block], PictureSource.Made(source));
        new TilePicture(picture, PictureTurn.None).ShowOn(tile);
    }

    /// <summary>
    /// Has the X-ray scope see each cell whose picture is a thing's as it sees the block the level draws there
    /// (<see cref="SeenAs"/>). The scope sees open air as nothing, and the game shows it so, black, only where the room shows
    /// the air's picture on something solid too, a false wall (<c>Terrain.PictureSeenAt</c>); any other keeps its picture.
    /// The cell shows the clear picture now, which says nothing of that, so it is told here from the block's own: the jaws of the
    /// Warehouse Entrance's monster are drawn with blocks of its solid neck, and are black in the scope (#5588). A thing that says so
    /// has all its air seen as nothing, whatever pictures it shares (<see cref="ThingInBlocks.AirSeenAsNothing"/>): told by the picture alone,
    /// half the mouth of the plant round the Beta Power Bomb room's hole was black and half was not (#5649).
    /// </summary>
    /// <param name="tiles">The room's tiles, row by row, those of the things showing the clear picture; each is told what the scope sees of it.</param>
    /// <param name="room">The room, whose area decides what its blocks do.</param>
    /// <param name="level">The room's level.</param>
    /// <param name="ofThings">The cells whose pictures are things' (<see cref="CellsOfThings"/>).</param>
    /// <param name="tileset">The set of graphics, by the old game's name for it.</param>
    /// <param name="path">Where the layout is written, for the error.</param>
    /// <exception cref="InvalidDataException">A cell is to be seen as nothing in a room whose things have no solid cell, where the game would show it as it is.</exception>
    private void SeeThingsCellsAsTheirBlocks(
        ReadOnlySpan<TileData> tiles, RoomDefinition room, RoomLevel level, Dictionary<int, CellOfAThing> ofThings, string tileset, string path)
    {
        int[] clear = [.. ofThings.Where(cell => cell.Value.Behind.Shows == RoomBlockShown.Nothing).Select(cell => cell.Key)];
        if (clear.Length == 0)
            return;

        // The pictures the level's blocks show on something solid: a solid tile, a slope, or any cell of a block that reacts.
        var solid = new bool[tiles.Length];
        for (int cell = 0; cell < tiles.Length; cell++)
        {
            solid[cell] |= tiles[cell].Kind != TileKind.Empty;
            for (int part = 0; tiles[cell].Kind == TileKind.Block && part < (tiles[cell].Width ?? 1) * (tiles[cell].Height ?? 1); part++)
            {
                int covered = cell + part / (tiles[cell].Width ?? 1) * level.Size.X + part % (tiles[cell].Width ?? 1);
                if (covered < solid.Length)
                    solid[covered] = true;
            }
        }

        var onSolid = new HashSet<string>(StringComparer.Ordinal);
        for (int cell = 0; cell < tiles.Length; cell++)
        {
            if (!solid[cell])
                continue;
            if ((Array.IndexOf(clear, cell) >= 0 ? Own(cell) : TilePicture.Of(tiles[cell])?.Shown) is { } picture)
                onSolid.Add(picture);
            onSolid.UnionWith(TilePicture.EachOf(tiles[cell]).Select(moving => moving.Shown));
        }

        foreach (int cell in clear)
        {
            // A block that reacts, as a spike, says itself what the scope sees of it.
            if (tiles[cell].Kind == TileKind.Block)
                continue;
            string? own = Own(cell), seen = SeenAs(level.Foreground[cell], level.Behaviors[cell].In(room.Area), tileset, own);
            if (seen is "" && tiles[cell].Kind == TileKind.Empty)
            {
                if (own is null || (!ofThings[cell].AirSeenAsNothing && !onSolid.Contains(own)))
                    seen = null;
                else if (!clear.Any(other => solid[other]))
                    throw new InvalidDataException($"The block {cell % level.Size.X} across and {cell / level.Size.X} down of the layout {path} is a thing's that the X-ray scope sees as nothing, and the room's things have no solid cell to tell it by.");
            }

            tiles[cell].Seen = seen;
        }

        // The name of the picture of the block the level draws in a cell, as it turns it; null where it draws none.
        string? Own(int cell) => level.Foreground[cell].Appearance is { Shows: RoomBlockShown.Block } shown
            ? AsShown(tileset, shown.Block, shown.Mirroring).Shown : null;
    }

    /// <summary>A cell of a room whose picture is a thing's.</summary>
    /// <param name="Behind">What it shows itself: the room's wall behind the thing, or nothing.</param>
    /// <param name="LightPasses">Whether light passes the thing (<see cref="ThingInBlocks.LightPasses"/>).</param>
    /// <param name="AirSeenAsNothing">Whether the X-ray scope sees nothing of it where the cell is open air (<see cref="ThingInBlocks.AirSeenAsNothing"/>).</param>
    private readonly partial record struct CellOfAThing(RoomBlockAppearance Behind, bool LightPasses, bool AirSeenAsNothing = false);

    /// <summary>
    /// The cells of a room whose pictures are things', by their number in the level, row by row: those of the things that
    /// <see cref="ThingsInBlocks"/> names, and those the cannons of Draygon's chamber show as their housings (#5549), those of the stations it places (<see cref="CellsOfStations"/>),
    /// and those of Maridia's glass tube and the pipe's mouths at its ends (<see cref="GlassTube"/>). A cell that holds a thing's foot shows the floor it stands on.
    /// </summary>
    /// <param name="room">The room; one that no thing is listed for has none of the first.</param>
    /// <param name="state">The state of the room whose objects are gone through.</param>
    /// <param name="level">The state's level.</param>
    /// <exception cref="InvalidDataException">A cell with the room's wall behind it is not open, or the level shows no wall for it, or no floor for one that holds a thing's foot.</exception>
    private static Dictionary<int, CellOfAThing> CellsOfThings(RoomDefinition room, RoomStateSettings state, RoomLevel level)
    {
        var cells = new Dictionary<int, CellOfAThing>();
        foreach (ThingInBlocks thing in ThingsInBlocks.Where(thing => thing.IsDrawnIn(room, state)))
        {
            foreach ((int column, int row) in CellsOf(thing, level))
            {
                int cell = row * level.Size.X + column;
                RoomBlockAppearance behind = RoomBlockAppearance.Nothing;
                if (thing.Wall is { } wall)
                {
                    behind = level.Foreground[cell + wall.RowsBelow * level.Size.X].Appearance;
                    if (level.Foreground[cell].Collision != RoomCollisionType.Air || behind.Shows != RoomBlockShown.Block)
                        throw new InvalidDataException($"The cell at column {column}, row {row} of {room.Name} is not open, or the wall {wall.RowsBelow} rows below it, which lies behind {thing.Name}, shows nothing.");
                }

                if (thing.FloorFrom is { } beside && row == thing.Row + thing.Cells.Count - 1)
                    behind = FloorUnder(thing, column, beside, level);
                cells.Add(cell, new CellOfAThing(behind, thing.LightPasses, thing.AirSeenAsNothing));
            }
        }

        // Two refills that stand in one column share the cells between them.
        foreach ((int column, int row) in CellsOfStations(state).Distinct())
            cells.Add(row * level.Size.X + column, new CellOfAThing(RoomBlockAppearance.Nothing, LightPasses: false));
        foreach (RoomObjectPlacement placement in state.ObjectPopulation.Placements.Span)
        {
            foreach (ThingInBlocks part in placement.Setup is NoobTubeSetup ? GlassTube(room, placement, level) : [])
            {
                foreach ((int column, int row) in CellsOf(part, level))
                    cells.Add(row * level.Size.X + column, new CellOfAThing(RoomBlockAppearance.Nothing, part.LightPasses));
            }

            if (placement.Setup is not DraygonWallCannonSetup cannon)
                continue;
            foreach (var cell in EngineAssetWriter.DraygonHousingCells(cannon.Orientation))
                cells.Add((placement.Block.Y + cell.At.Y) * level.Size.X + placement.Block.X + cell.At.X, new CellOfAThing(RoomBlockAppearance.Nothing, LightPasses: false));
        }

        return cells;
    }

    /// <summary>
    /// What the level of a state of its room draws of Maridia's glass tube (#5578). Whole, it is the glass with the collar at each
    /// end of it, ten cells by six from the one beside the block the tube's object is placed at, which that object shows and light
    /// passes; and at either end the mouth of the metal pipe it joins, a column of cells that stop light, one picture, mirrored on
    /// the right. In a state that has it broken already, it is the torn mouths alone (<see cref="TornTubeMouths"/>).
    /// </summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="placement">Where the room places its object.</param>
    /// <param name="level">The level of the state.</param>
    private static IReadOnlyList<ThingInBlocks> GlassTube(RoomDefinition room, RoomObjectPlacement placement, RoomLevel level)
    {
        (int column, int row) = (placement.Block.X, placement.Block.Y);
        var tube = new ThingInBlocks(GlassTubeName, room, column + 1, row,
            ["##########", "##########", "##########", "##########", "##########", "##########"], LightPasses: true);
        return CellsOf(tube, level).All(cell => level.Foreground[cell.Row * level.Size.X + cell.Column].Appearance.Shows == RoomBlockShown.Block)
            ? [tube, .. WholeTubeMouths(room, placement)]
            : TornTubeMouths(room, placement);
    }

    /// <summary>The mouths of the pipe that Maridia's glass tube joins while it is whole: a column of cells at either end of it, one picture, mirrored on the right.</summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="placement">Where the room places the tube's object.</param>
    internal static IReadOnlyList<ThingInBlocks> WholeTubeMouths(RoomDefinition room, RoomObjectPlacement placement)
    {
        string[] mouth = ["#", "#", "#", "#", "#", "#"];
        return
        [
            new(TubeMouthName, room, placement.Block.X, placement.Block.Y, mouth),
            new($"{TubeMouthName}_mirrored", room, placement.Block.X + 11, placement.Block.Y, mouth, MirrorOf: TubeMouthName),
        ];
    }

    /// <summary>
    /// What is left of the mouths of the pipe that Maridia's glass tube joins once it has broken: each torn, with a strip of the
    /// tube's floor hanging on to it, one picture, mirrored on the right (#5578). Their cells stop light as the whole ones' do.
    /// </summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="placement">Where the room places the tube's object.</param>
    internal static IReadOnlyList<ThingInBlocks> TornTubeMouths(RoomDefinition room, RoomObjectPlacement placement) =>
    [
        new(TornTubeMouthName, room, placement.Block.X, placement.Block.Y, ["#.", "#.", "#.", "#.", "#.", "##"]),
        new($"{TornTubeMouthName}_mirrored", room, placement.Block.X + 10, placement.Block.Y, [".#", ".#", ".#", ".#", ".#", "##"], MirrorOf: TornTubeMouthName),
    ];

    /// <summary>What Maridia's glass tube, the mouth of the pipe at either end of it, and that mouth torn are called.</summary>
    internal const string GlassTubeName = "glass_tube", TubeMouthName = "tube_mouth", TornTubeMouthName = "torn_tube_mouth";

    /// <summary>
    /// What the blocks of a state of its room draw of each part of Maridia's glass tube that is there in that state
    /// (<see cref="GlassTube"/>), turned back where it shows another's picture mirrored.
    /// </summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="state">The state, whose level is drawn in its own set of graphics.</param>
    /// <param name="placement">Where the room places the tube's object.</param>
    internal IEnumerable<(ThingInBlocks Part, LaidBlocks Drawn)> DrawnGlassTube(RoomDefinition room, RoomStateSettings state, RoomObjectPlacement placement) =>
        GlassTube(room, placement, _levels.Get(state.Level)).Select(part => (part, Drawn(part, state)));

    /// <summary>The cells <paramref name="thing"/> is drawn in, by column and row of its room; not those where another thing hides it.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="level">A level of its room.</param>
    /// <exception cref="InvalidDataException">Its rows are not all as long, hold a letter that says nothing, or reach outside the level.</exception>
    private static IEnumerable<(int Column, int Row)> CellsOf(ThingInBlocks thing, RoomLevel level)
    {
        for (int down = 0; down < thing.Cells.Count; down++)
        {
            string row = thing.Cells[down];
            if (row.Length != thing.Cells[0].Length)
                throw new InvalidDataException($"The rows of cells of {thing.Name} in {thing.Room.Name} are not all as long.");
            for (int across = 0; across < row.Length; across++)
            {
                if (row[across] is not ('#' or '+' or '.'))
                    throw new InvalidDataException($"The cells of {thing.Name} in {thing.Room.Name} hold \"{row[across]}\", which is neither a cell of it (#), nor one where it is hidden (+), nor another (.).");
                if (row[across] != '#')
                    continue;
                (int column, int at) = (thing.Column + across, thing.Row + down);
                if (column < 0 || at < 0 || column >= level.Size.X || at >= level.Size.Y)
                    throw new InvalidDataException($"The thing {thing.Name} reaches outside the level of {thing.Room.Name}.");
                yield return (column, at);
            }
        }
    }

    /// <summary>The block of the floor alone that a cell of <paramref name="thing"/>'s last row shows, its foot being drawn there (<see cref="ThingInBlocks.FloorFrom"/>).</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="column">The cell's column in the room.</param>
    /// <param name="beside">How many columns right of it the level draws the floor with nothing on it.</param>
    /// <param name="level">A level of its room.</param>
    /// <exception cref="InvalidDataException">The level shows no block there.</exception>
    private static RoomBlockAppearance FloorUnder(ThingInBlocks thing, int column, int beside, RoomLevel level)
    {
        int row = thing.Row + thing.Cells.Count - 1;
        RoomBlockAppearance floor = level.Foreground[row * level.Size.X + column + beside].Appearance;
        return floor.Shows == RoomBlockShown.Block ? floor
            : throw new InvalidDataException($"The floor that {thing.Name} stands on in {thing.Room.Name} is not drawn at column {column + beside}, row {row}.");
    }

    /// <summary>Takes the floor out of what the last row of a thing's cells draws (<see cref="ThingInBlocks.FloorFrom"/>), leaving the thing's foot.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="beside">How many columns right of each of those cells the level draws the floor with nothing on it.</param>
    /// <param name="level">A level of its room.</param>
    /// <param name="tileset">The set of graphics it is drawn in.</param>
    /// <param name="laid">What the thing's blocks draw, whose pixels that are the floor's are made clear.</param>
    /// <exception cref="InvalidDataException">The floor is not drawn, or the thing's blocks do not draw it as it is drawn alone.</exception>
    private void TakeOutFloor(ThingInBlocks thing, int beside, RoomLevel level, string tileset, LaidBlocks laid)
    {
        int last = thing.Cells.Count - 1;
        for (int across = 0; across < thing.Cells[last].Length; across++)
        {
            if (thing.Cells[last][across] != '#')
                continue;
            RoomBlockAppearance shown = FloorUnder(thing, thing.Column + across, beside, level);
            LaidBlocks floor = LaidBlocks.Empty(Block, Block);
            if (!Lay(floor, 0, 0, tileset, shown.Block, shown.Mirroring))
                throw new InvalidDataException($"The floor that {thing.Name} stands on in {thing.Room.Name} draws nothing in {tileset}.");
            for (int pixel = 0; pixel < floor.Pixels.Length; pixel++)
            {
                if (floor.Pixels[pixel].A == 0)
                    continue;
                int at = (last * Block + pixel / Block) * laid.Width + across * Block + pixel % Block;
                if (laid.Pixels[at] != floor.Pixels[pixel] || laid.Regions[at] != floor.Regions[pixel]
                    || laid.Front[at] != floor.Front[pixel] || laid.FrontRegions[at] != floor.FrontRegions[pixel])
                    throw new InvalidDataException($"The blocks {thing.Name} stands on in {thing.Room.Name} do not draw the floor beside it, in {tileset}.");
                (laid.Pixels[at], laid.Regions[at], laid.Front[at], laid.FrontRegions[at]) = (default, 0, default, 0);
            }
        }
    }

    /// <summary>What a thing that stands wholly in front of the room's other things draws (<see cref="ThingInBlocks.AllInFront"/>), with no part in front told apart.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="laid">What its blocks draw.</param>
    /// <exception cref="InvalidDataException">Some of it is not in front.</exception>
    private static LaidBlocks WithNoFrontApart(ThingInBlocks thing, LaidBlocks laid)
    {
        for (int pixel = 0; pixel < laid.Pixels.Length; pixel++)
        {
            if (laid.Pixels[pixel].A != 0 && (laid.Front[pixel] != laid.Pixels[pixel] || laid.FrontRegions[pixel] != laid.Regions[pixel]))
                throw new InvalidDataException($"Not all of {thing.Name} in {thing.Room.Name} is drawn in front of what stands in the room.");
        }

        return laid with { Front = new RgbaPixel[laid.Front.Length], FrontRegions = new int[laid.FrontRegions.Length] };
    }

    /// <summary>
    /// What the blocks of a state of its room draw of <paramref name="thing"/>, laid together as the room lays them: the
    /// whole of it, and the part drawn in front of what stands in the room, each clear where a cell is none of it or
    /// draws the backdrop the thing lies on (<see cref="WallBehind"/>) or the floor it stands on, with the region each pixel lies in. One that shows
    /// another's picture turned (<see cref="ThingInBlocks.MirrorOf"/>) is turned back, to lie as that picture does; and of one that
    /// is a link repeated down (<see cref="ThingInBlocks.Links"/>), only the link is given.
    /// </summary>
    /// <param name="thing">The thing.</param>
    /// <param name="state">A state of its room, whose level is drawn in its own set of graphics.</param>
    /// <exception cref="InvalidDataException">One of its cells draws nothing in that state, its links are not drawn alike, or its floor or its part in front is not what its line says.</exception>
    internal LaidBlocks Drawn(ThingInBlocks thing, RoomStateSettings state)
    {
        RoomLevel level = _levels.Get(state.Level);
        string tileset = state.GraphicsSet.ToString();
        LaidBlocks laid = LaidBlocks.Empty(thing.Cells[0].Length * Block, thing.Cells.Count * Block);
        foreach ((int column, int row) in CellsOf(thing, level))
        {
            RoomBlockAppearance shown = level.Foreground[row * level.Size.X + column].Appearance;
            if (shown.Shows != RoomBlockShown.Block || !Lay(laid, column - thing.Column, row - thing.Row, tileset, shown.Block, shown.Mirroring))
                throw new InvalidDataException($"The block at column {column}, row {row} of {thing.Room.Name} draws nothing of {thing.Name} in {tileset}.");
        }

        if (thing.Wall is { } wall)
        {
            for (int pixel = 0; pixel < laid.Pixels.Length; pixel++)
            {
                if (wall.IsBackdrop(laid.Pixels[pixel]))
                    (laid.Pixels[pixel], laid.Regions[pixel]) = (default, 0);
            }
        }

        if (thing.FloorFrom is { } beside)
            TakeOutFloor(thing, beside, level, tileset, laid);
        if (thing.AllInFront)
            laid = WithNoFrontApart(thing, laid);
        if (thing.MirrorOf is not null)
            laid = laid.Turned(PictureTurns.Undoing(thing.Turn));
        return thing.Links == 1 ? laid
            : laid.OneOf(thing.Links) ?? throw new InvalidDataException($"The {thing.Links} links of {thing.Name} in {thing.Room.Name} are not drawn alike in {tileset}.");
    }
}
