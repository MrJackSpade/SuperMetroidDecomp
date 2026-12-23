using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Engine.World.Effects;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the still things that stand in a room as one picture, where the cartridge drew them out of the room's tiles.</summary>
public sealed class FixtureChecks
{
    /// <summary>
    /// The Chozo standing in the Wrecked Ship's energy tank room is one picture, before the power is back and after, and its
    /// ten cells are solid, a slope and open as they were, showing nothing of their own, seen by the X-ray scope as they
    /// are shown, and lit as no rock (#5539).
    /// </summary>
    [Check]
    public void TheStandingChozoIsOnePictureOverCellsThatKeepTheirKinds()
    {
        foreach ((bool powered, string graphics) in new[] { (false, "wrecked_ship_power_off"), (true, "wrecked_ship_power_on") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (powered)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
            Room room = play.Enter("rooms/wrecked_ship/wrecked_ship_energy_tank.room", "ToElectricDeath");
            play.Run(1);

            Fixture chozo = room.GetNode<Fixture>("StandingChozo");
            ActorVisual visual = chozo.GetNode<ActorVisual>("Visual");
            Expect.Equal(PixelPosition.FromWhole(16, 96), chozo.Position, graphics);
            Expect.Equal("objects/standing_chozo/{graphics}/standing_chozo.png", visual.Picture, graphics);
            Expect.Equal($"objects/standing_chozo/{graphics}/standing_chozo.png", room.Content.Named(visual.Picture), graphics);
            Expect.Equal(new Vector2(48, 80), visual.ShownPicture!.GetSize(), graphics);
            Expect.Equal(new Vector2(24, 40), visual.ShownMiddle, graphics);
            Expect.True(visual.HasFront, $"it is drawn in front of what stands in the room, in {graphics}");

            Terrain terrain = room.Terrain;
            TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
            bool[] rock = terrain.SolidPixels();
            string[] kinds = ["##.", "##/", "#o.", "#..", "#o."];
            for (int down = 0; down < kinds.Length; down++)
            {
                for (int across = 0; across < kinds[down].Length; across++)
                {
                    if (kinds[down][across] == '.')
                        continue;
                    (int column, int row) = (1 + across, 6 + down);
                    string cell = $"column {column}, row {row} in {graphics}";
                    Expect.Equal(kinds[down][across] switch { '#' => TileKind.Solid, '/' => TileKind.Slope, _ => TileKind.Empty }, tiles[row][column].Kind, cell);
                    Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), cell);
                    Expect.True(terrain.PictureSeenAt(row, column) is null, $"{cell} is seen as it is shown");
                    for (int pixel = 0; pixel < terrain.TileSize * terrain.TileSize; pixel++)
                    {
                        int at = (row * terrain.TileSize + pixel / terrain.TileSize) * terrain.WidthInPixels + column * terrain.TileSize + pixel % terrain.TileSize;
                        Expect.True(!rock[at], $"{cell} is lit as no rock");
                    }
                }
            }
        }
    }

    /// <summary>
    /// The signs on Ceres's walls are one picture, shown mirrored where the wall's sign faces the other way, before Ridley is
    /// driven off and after, over two open cells each that show nothing of their own (#5585).
    /// </summary>
    [Check]
    public void TheSignsOfCeresAreOnePictureShownMirrored()
    {
        foreach ((bool escaping, string graphics) in new[] { (false, "blue_ceres"), (true, "white_ceres") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (escaping)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
            foreach ((string name, string entry, int mirroredColumn, int mirroredRow) in new[] { ("ceres_ridley_hallway", "ToDeadScientist", 28, 7), ("magnet_stairs", "ToFallingTile", 12, 23) })
            {
                Room room = play.Enter($"rooms/ceres/{name}.room", entry);
                play.Run(1);
                foreach ((string sign, PictureTurn turn, int column, int row) in new[] { ("Sign", PictureTurn.None, 3, 7), ("MirroredSign", PictureTurn.FlipX, mirroredColumn, mirroredRow) })
                {
                    ActorVisual visual = StandsInTheOpen(room, sign, column, row, 1, 2);
                    Expect.Equal($"objects/ceres_sign/{graphics}/ceres_sign.png", room.Content.Named(visual.Picture), $"{sign} of {name}");
                    Expect.Equal(turn, visual.Turned, $"{sign} of {name}");
                }
            }
        }
    }

    /// <summary>
    /// The frames about Ceres's sliding doors are one picture, shown mirrored on the right, before Ridley is driven off and
    /// after, drawn in front of what stands in the room over eight open cells each that show nothing of their own; and a door's
    /// passage draws each again where it stands, in the colours it keeps lit, as it draws the tiles (#5511).
    /// </summary>
    [Check]
    public void TheFramesOfCeresDoorsAreOnePictureThatAPassageKeepsLit()
    {
        (string Room, string Entry, int MirroredColumn, int MirroredRow)[] rooms =
        [
            ("falling_tile", "ToMagnetStairs", 30, 6), ("magnet_stairs", "ToFallingTile", 14, 22),
            ("dead_scientist", "ToMagnetStairs", 30, 6), ("ceres_ridley_hallway", "ToDeadScientist", 30, 6),
        ];
        foreach ((bool escaping, string graphics) in new[] { (false, "blue_ceres"), (true, "white_ceres") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (escaping)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
            foreach ((string name, string entry, int mirroredColumn, int mirroredRow) in rooms)
            {
                Room room = play.Enter($"rooms/ceres/{name}.room", entry);
                play.Run(1);
                Rebirth.Values.Game.DoorLitData kept = room.Content.Data<Rebirth.Values.Game.DoorLitData>(room.Content.Named("tiles/{graphics}/door_lit.json"));
                HashSet<Color> lit = [.. kept.LitBetweenCommonRooms.Select(static colour => new Color(colour.Split('/')[0]))];
                List<LitFixtures.Shown> inPassage = LitFixtures.ShownIn(room);
                foreach ((string frame, PictureTurn turn, int column, int row) in new[] { ("DoorFrame", PictureTurn.None, 0, 6), ("MirroredDoorFrame", PictureTurn.FlipX, mirroredColumn, mirroredRow) })
                {
                    string where = $"{frame} of {name} in {graphics}";
                    ActorVisual visual = StandsInTheOpen(room, frame, column, row, 2, 4);
                    Expect.Equal($"objects/ceres_door_frame/{graphics}/ceres_door_frame.png", room.Content.Named(visual.Picture), where);
                    Expect.Equal(turn, visual.Turned, where);
                    Expect.True(visual.HasFront, $"{where} is drawn in front of what stands in the room");
                    Expect.True(visual.ShownColours.Any(lit.Contains), $"{where} is drawn in colours a passage keeps lit");
                    LitFixtures.Shown drawn = inPassage.Single(shown => ReferenceEquals(shown.Picture, visual.ShownPicture)
                        && shown.Placed.Origin == new Vector2((column + (turn == PictureTurn.FlipX ? 2 : 0)) * 16, row * 16));
                    Expect.Equal(new Vector2((column + 1) * 16, (row + 2) * 16), drawn.Placed * (drawn.Corner + drawn.Picture.GetSize() / 2), where);
                }
            }
        }
    }

    /// <summary>
    /// The glass tunnel of the Crateria Tube is one length of it placed twice, drawn in front of what stands in the room over open
    /// cells that show nothing of their own; and a door's passage draws each again where it stands, in the colours it keeps
    /// lit, as it draws the tiles (#5600).
    /// </summary>
    [Check]
    public void TheTunnelOfTheCrateriaTubeIsOneLengthPlacedTwice()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/crateria_tube.room", "ToLandingSite");
        play.Run(1);
        Rebirth.Values.Game.DoorLitData kept = room.Content.Data<Rebirth.Values.Game.DoorLitData>(room.Content.Named("tiles/{graphics}/door_lit.json"));
        HashSet<Color> lit = [.. kept.LitBetweenCommonRooms.Select(static colour => new Color(colour.Split('/')[0]))];
        List<LitFixtures.Shown> inPassage = LitFixtures.ShownIn(room);
        Expect.Equal(2, inPassage.Count);
        foreach ((string length, int column, int at) in new[] { ("TunnelLength", 0, 0), ("TunnelLength2", 8, 1) })
        {
            ActorVisual visual = StandsOver(room, length, column, 6, ["oooooooo", "oooooooo", "oooooooo", "oooooooo"], RoomDepth.MidGround, inFront: true);
            Expect.Equal("objects/crateria_tunnel_length/upper_crateria/crateria_tunnel_length.png", room.Content.Named(visual.Picture), length);
            Expect.True(visual.ShownColours.Any(lit.Contains), $"{length} is drawn in colours a passage keeps lit");
            Expect.True(ReferenceEquals(inPassage[at].Picture, visual.ShownPicture), $"a passage draws {length}");
            Expect.Equal(new Vector2(column * 16, 96), inPassage[at].Placed.Origin, length);
        }
    }

    /// <summary>The three lamps on the ceiling of the Ki-Hunters' room below Spore Spawn are one picture, over two open cells each that show nothing of their own (#5589).</summary>
    [Check]
    public void TheLampsOfGreenBrinstarAreOnePicture()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/spore_spawn_kihunters.room", "ToBigPink");
        play.Run(1);
        foreach ((string lamp, int column) in new[] { ("Lamp", 48), ("Lamp2", 51), ("Lamp3", 59) })
            Expect.Equal("objects/green_brinstar_lamp/green_blue_brinstar/green_brinstar_lamp.png", room.Content.Named(StandsInTheOpen(room, lamp, column, 4, 2, 1).Picture), lamp);
    }

    /// <summary>
    /// The flower hanging over Spore Spawn is one picture, whether the plant lives or not, over open cells that show the room's
    /// wall as the rows below them do (#5595).
    /// </summary>
    [Check]
    public void TheFlowerOverSporeSpawnIsOnePictureOverTheWall()
    {
        foreach (bool defeated in new[] { false, true })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (defeated)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.SporeSpawn));
            Room room = play.Enter("rooms/brinstar/spore_spawn.room", "ToSporeSpawnKihunters");
            play.Run(1);
            string look = room.Content.Named(StandsInTheOpen(room, "Flower", 5, 32, 6, 6, wallRowsBelow: 6).Picture);
            Expect.Equal("objects/spore_spawn_flower/green_blue_brinstar/spore_spawn_flower.png", look, $"defeated: {defeated}");
        }
    }

    /// <summary>
    /// The demon's heads on the two posts of Bubble Mountain's gateway are one picture, shown mirrored on the left, drawn in
    /// front of what stands in the room, over two solid cells each that show nothing of their own and are lit as no rock (#5584).
    /// </summary>
    [Check]
    public void TheDemonHeadsOfBubbleMountainAreOnePictureShownMirrored()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/bubble_mountain.room", "ToBatCave");
        play.Run(1);
        foreach ((string post, bool mirrored, int column) in new[] { ("DemonHeadPost", false, 18), ("MirroredDemonHeadPost", true, 12) })
        {
            ActorVisual visual = StandsInTheRock(room, post, column, 36, mirrored, ["#", "#"]);
            Expect.Equal("objects/demon_head_post/heated_norfair/demon_head_post.png", room.Content.Named(visual.Picture), post);
            Expect.True(visual.HasFront, $"{post} is drawn in front of what stands in the room");
        }
    }

    /// <summary>
    /// The demon's heads on posts of six hot rooms are that same picture, drawn in front of what stands there, over two solid
    /// cells each, and the heat changes their colours and makes them glow with the room's (#5584).
    /// </summary>
    [Check]
    public void TheDemonHeadsOfHotRoomsGlowWithTheHeat()
    {
        (string Room, string Entry, (int Column, int Row)[] Posts)[] rooms =
        [
            ("lower_norfair_elevator", "ToMainHall", [(5, 10), (10, 10)]),
            ("lower_norfair_spring_ball_maze", "ToThreeMusketeers", [(68, 12), (75, 12)]),
            ("mickey_mouse", "ToFastPillarsSetup", [(37, 27), (41, 27)]),
            ("post_crocomire_power_bombs", "ToPostCrocomireFarming", [(5, 8), (9, 8)]),
            ("three_musketeers", "ToSingleChamber", [(41, 39), (51, 39)]),
            ("upper_norfair_farming", "ToBubbleMountain", [(2, 26), (5, 26), (8, 26), (11, 26), (20, 26), (23, 26), (26, 26), (29, 26)]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, (int Column, int Row)[] posts) in rooms)
        {
            Room room = play.Enter($"rooms/norfair/{name}.room", entry);
            play.Run(1);
            for (int each = 0; each < posts.Length; each++)
            {
                string post = each == 0 ? "DemonHeadPost" : $"DemonHeadPost{each + 1}";
                ActorVisual visual = StandsInTheRock(room, post, posts[each].Column, posts[each].Row, mirrored: false, ["#", "#"]);
                Expect.Equal("objects/demon_head_post/heated_norfair/demon_head_post.png", room.Content.Named(visual.Picture), $"{post} of {name}");
                Expect.True(visual.HasFront, $"{post} of {name} is drawn in front of what stands in the room");
                GlowsWithTheHeat(room, post, visual, region: 1);
            }
        }
    }

    /// <summary>
    /// The claws in the corners of twelve of Lower Norfair's rooms are one picture, shown mirrored on the left, over cells
    /// that are solid and slopes as they were, and the heat changes their colours and makes them glow with the room's (#5584).
    /// </summary>
    [Check]
    public void TheClawsOfNorfairAreOnePictureThatGlowsWithTheHeat()
    {
        // The kinds of each one's upper two cells; its lower two are slopes everywhere.
        (string Room, string Entry, (string Name, int Column, int Row, bool Mirrored, string Upper)[] Claws)[] rooms =
        [
            ("fast_pillars_setup", "ToMainHall", [("Claw", 12, 4, false, "/#"), ("MirroredClaw", 2, 4, true, "#/")]),
            ("golden_torizo", "ToScrewAttack", [("Claw", 12, 11, false, "##"), ("Claw2", 28, 11, false, "/#"), ("MirroredClaw", 2, 11, true, "##"), ("MirroredClaw2", 18, 11, true, "##")]),
            ("lower_norfair_farming", "ToPlowerhouse", [("Claw", 43, 3, false, "/#")]),
            ("metal_pirates", "ToWasteland", [("Claw", 44, 3, false, "/#"), ("MirroredClaw", 2, 3, true, "#/")]),
            ("plowerhouse", "ToMetalPirates", [("Claw", 44, 4, false, "/#"), ("MirroredClaw", 2, 4, true, "#/")]),
            ("red_kihunter_shaft", "ToAmphitheatre", [("Claw", 12, 4, false, "##"), ("MirroredClaw", 2, 4, true, "##")]),
            ("ridley", "ToLowerNorfairFarming", [("Claw", 12, 4, false, "/#"), ("MirroredClaw", 2, 4, true, "#/")]),
            ("ridley_energy_tank", "ToRidley", [("Claw", 12, 4, false, "/#"), ("MirroredClaw", 2, 4, true, "#/")]),
            ("screw_attack", "ToGoldenTorizo", [("Claw", 11, 4, false, "/#"), ("Claw2", 11, 35, false, "/#"), ("MirroredClaw", 3, 4, true, "#/"), ("MirroredClaw2", 3, 35, true, "#/")]),
            ("three_musketeers", "ToSingleChamber", [("Claw", 28, 4, false, "/#"), ("MirroredClaw", 18, 4, true, "#/")]),
            ("wasteland", "ToRedKihunterShaft", [("Claw", 13, 5, false, "/#"), ("MirroredClaw", 1, 5, true, "#/")]),
            ("worst_room_in_the_game", "ToAmphitheatre", [("Claw", 12, 4, false, "/#"), ("Claw2", 12, 60, false, "/#"), ("MirroredClaw", 2, 4, true, "#/"), ("MirroredClaw2", 2, 60, true, "#/")]),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, (string Name, int Column, int Row, bool Mirrored, string Upper)[] claws) in rooms)
        {
            Room room = play.Enter($"rooms/norfair/{name}.room", entry);
            play.Run(1);
            foreach ((string claw, int column, int row, bool mirrored, string upper) in claws)
            {
                ActorVisual visual = StandsInTheRock(room, claw, column, row, mirrored, [upper, "//"]);
                Expect.Equal("objects/norfair_claw/heated_norfair/norfair_claw.png", room.Content.Named(visual.Picture), $"{claw} of {name}");
                Expect.False(visual.HasFront, $"{claw} of {name} is drawn behind what stands in the room");
                GlowsWithTheHeat(room, claw, visual, region: 0);
            }
        }
    }

    /// <summary>
    /// The three openings in the Plowerhouse's floor that enemies come out of are one picture, drawn in front of what stands
    /// there, over two slopes each, and the heat changes the colours of their rims and makes them glow with the room's (#5583).
    /// </summary>
    [Check]
    public void ThePipeOpeningsOfThePlowerhouseAreOnePictureThatGlowsWithTheHeat()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/plowerhouse.room", "ToMetalPirates");
        play.Run(1);
        foreach ((string opening, int column) in new[] { ("PipeOpening", 11), ("PipeOpening2", 23), ("PipeOpening3", 35) })
        {
            ActorVisual visual = StandsInTheRock(room, opening, column, 10, mirrored: false, ["//"]);
            Expect.Equal("objects/norfair_pipe_opening/heated_norfair/norfair_pipe_opening.png", room.Content.Named(visual.Picture), opening);
            Expect.True(visual.HasFront, $"{opening} is drawn in front of what stands in the room");
            Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("ff5a18") && swap.Region == 2), $"the heat changes the rim of {opening}");
            GlowsWithTheHeat(room, opening, visual, region: 2);
        }
    }

    /// <summary>
    /// The three whole idols seated in Wasteland are one picture, drawn in front of what stands there, over fourteen solid cells
    /// each, and the heat changes their colours and makes them glow with the room's (#5581).
    /// </summary>
    [Check]
    public void TheSeatedIdolsOfWastelandAreOnePictureThatGlowsWithTheHeat()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/wasteland.room", "ToRedKihunterShaft");
        play.Run(1);
        foreach ((string idol, int column, int row) in new[] { ("Idol", 18, 8), ("Idol2", 26, 8), ("Idol3", 86, 7) })
        {
            ActorVisual visual = StandsInTheRock(room, idol, column, row, mirrored: false, [".##.", "####", "####", "####"]);
            Expect.Equal("objects/seated_idol/heated_norfair/seated_idol.png", room.Content.Named(visual.Picture), idol);
            Expect.True(visual.HasFront, $"{idol} is drawn in front of what stands in the room");
            GlowsWithTheHeat(room, idol, visual, region: 1);
        }
    }

    /// <summary>
    /// The two idols without heads that sit whole in the Red Ki-Hunter Shaft are a picture each, drawn in front of what stands there,
    /// over twelve solid cells each, and the heat changes their colours and makes them glow with the room's (#5581).
    /// </summary>
    [Check]
    public void TheHeadlessIdolsOfTheRedKihunterShaftAreAPictureEachThatGlowsWithTheHeat()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/red_kihunter_shaft.room", "ToAmphitheatre");
        play.Run(1);
        foreach ((string idol, string shown, int column, int row) in new[] { ("HeadlessIdol", "headless_idol", 1, 72), ("RaggedHeadlessIdol", "ragged_headless_idol", 2, 19) })
        {
            ActorVisual visual = StandsInTheRock(room, idol, column, row, mirrored: false, ["####", "####", "####"]);
            Expect.Equal($"objects/{shown}/heated_norfair/{shown}.png", room.Content.Named(visual.Picture), idol);
            Expect.True(visual.HasFront, $"{idol} is drawn in front of what stands in the room");
            GlowsWithTheHeat(room, idol, visual, region: 1);
        }
    }

    /// <summary>
    /// The idol of the Red Ki-Hunter Shaft whose right half is behind the wall is the whole one's picture, over the seven solid
    /// cells it is seen in. It stands in the room before the room's tiles, so that the wall, which keeps its own pictures, is drawn
    /// over the rest of it; and the heat changes its colours and makes it glow with the room's (#5581).
    /// </summary>
    [Check]
    public void TheIdolBehindTheWallOfTheRedKihunterShaftIsTheWholeOne()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/red_kihunter_shaft.room", "ToAmphitheatre");
        play.Run(1);
        ActorVisual visual = StandsInTheRock(room, "WalledIdol", 13, 59, mirrored: false, [".#..", "##..", "##..", "##.."]);
        Expect.Equal("objects/seated_idol/heated_norfair/seated_idol.png", room.Content.Named(visual.Picture));
        Expect.True(visual.HasFront, "it is drawn in front of what stands in the room");
        Expect.True(room.GetNode("WalledIdol").GetIndex() < room.Terrain.GetIndex(), "the room's tiles are drawn over it");
        for (int row = 59; row < 63; row++)
        {
            Expect.Equal("tiles/heated_norfair/264.png", PictureNames.Unturned(room.Terrain.PictureShownAt(row, 15)), $"the wall at column 15, row {row}");
            Expect.Equal("tiles/heated_norfair/1023.png", PictureNames.Unturned(room.Terrain.PictureShownAt(row, 16)), $"the wall at column 16, row {row}");
        }

        GlowsWithTheHeat(room, "WalledIdol", visual, region: 1);
    }

    /// <summary>
    /// The two idols of the Red Ki-Hunter Shaft that its walls cut off show the piece that is seen of the headless one's picture, the
    /// right half of one and all but the right quarter of the other, over solid cells, beside walls that keep their own pictures; and
    /// the heat changes their colours and makes them glow with the room's (#5581).
    /// </summary>
    [Check]
    public void TheIdolsTheWallsOfTheRedKihunterShaftCutOffShowAPieceOfTheHeadlessOne()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/red_kihunter_shaft.room", "ToAmphitheatre");
        play.Run(1);
        Image whole = room.Content.ReadPicture("objects/headless_idol/heated_norfair/headless_idol.png");
        foreach ((string idol, int column, int row, string cells, int from) in new[] { ("HeadlessIdolCutOnLeft", 1, 50, "##", 32), ("HeadlessIdolCutOnRight", 12, 68, "###", 0) })
        {
            ActorVisual visual = StandsInTheRock(room, idol, column, row, mirrored: false, [cells, cells, cells]);
            Expect.Equal("objects/headless_idol/heated_norfair/headless_idol.png", room.Content.Named(visual.Picture), idol);
            Expect.True(visual.HasFront, $"{idol} is drawn in front of what stands in the room");
            GlowsWithTheHeat(room, idol, visual, region: 1);
            Image shown = room.Content.ReadPicture(visual.ShownName);
            for (int y = 0; y < shown.GetHeight(); y++)
            {
                for (int x = 0; x < shown.GetWidth(); x++)
                    Expect.Equal(whole.GetPixel(from + x, y), shown.GetPixel(x, y), $"the pixel {x}, {y} of {idol}");
            }
        }

        for (int row = 0; row < 3; row++)
        {
            Expect.Equal("tiles/heated_norfair/264.png", PictureNames.Unturned(room.Terrain.PictureShownAt(50 + row, 0)), $"the wall at column 0, row {50 + row}");
            Expect.Equal(row == 1 ? "tiles/heated_norfair/263.png" : "tiles/heated_norfair/262.png", PictureNames.Unturned(room.Terrain.PictureShownAt(68 + row, 15)), $"the wall at column 15, row {68 + row}");
        }
    }

    /// <summary>
    /// The seven pods hanging in the Metal Pirates' room are one picture, the fittings they hang from another and the link of
    /// chain that three of them hang lower by a third, over open cells, and the heat changes the pods' colours and makes them
    /// glow with the room's (#5580).
    /// </summary>
    [Check]
    public void TheHangingPodsAreOnePictureThatGlowsWithTheHeat()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/metal_pirates.room", "ToWasteland");
        play.Run(1);
        (int Column, int Row)[] pods = [(7, 4), (10, 5), (17, 5), (22, 4), (28, 4), (35, 5), (38, 4)];
        int links = 0;
        for (int each = 0; each < pods.Length; each++)
        {
            (int column, int row) = pods[each];
            string number = each == 0 ? "" : $"{each + 1}";
            ActorVisual pod = StandsInTheOpen(room, $"Pod{number}", column, row, 3, 3);
            Expect.Equal("objects/hanging_pod/heated_norfair/hanging_pod.png", room.Content.Named(pod.Picture), $"pod {each + 1}");
            GlowsWithTheHeat(room, $"Pod{number}", pod, region: 0);
            Expect.Equal("objects/hanging_pod_fitting/heated_norfair/hanging_pod_fitting.png",
                room.Content.Named(StandsInTheOpen(room, $"PodFitting{number}", column, 3, 3, 1).Picture), $"the fitting of pod {each + 1}");
            if (row == 4)
                continue;
            links++;
            Expect.Equal("objects/hanging_pod_link/heated_norfair/hanging_pod_link.png",
                room.Content.Named(StandsInTheOpen(room, links == 1 ? "PodLink" : $"PodLink{links}", column + 1, 4, 1, 1).Picture), $"the link of pod {each + 1}");
        }
    }

    /// <summary>
    /// The eight insulators in the Wrecked Ship's attic are one picture, and the chains above and below them one link shown
    /// three times over, before the power is back and after, over open cells; and once it is back its green lights change the
    /// insulators' colours and make them shine with the room's (#5586).
    /// </summary>
    [Check]
    public void TheInsulatorsOfTheAtticAreOnePictureOnChainsOfOneLink()
    {
        foreach ((bool powered, string graphics) in new[] { (false, "wrecked_ship_power_off"), (true, "wrecked_ship_power_on") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (powered)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
            Room room = play.Enter("rooms/wrecked_ship/attic.room", "ToWestOcean");
            // The lights' first ten updates show the pictures' own colours.
            play.Run(12);
            int[] columns = [10, 26, 38, 50, 62, 74, 86, 101];
            for (int each = 0; each < columns.Length; each++)
            {
                string insulator = each == 0 ? "Insulator" : $"Insulator{each + 1}";
                ActorVisual visual = StandsInTheOpen(room, insulator, columns[each], 8, 1, 3);
                Expect.Equal($"objects/attic_insulator/{graphics}/attic_insulator.png", room.Content.Named(visual.Picture), $"{insulator} in {graphics}");
                Expect.Equal(powered, visual.ShownSwaps.Any(swap => swap.Region == 1 && swap.From == new Color("4aad39")), $"the lights change the green of {insulator} in {graphics}");
                if (powered)
                    Expect.True(room.GetNode(insulator).GetIndex() < room.GetNode("ShiningLights").GetIndex(), $"the lights' shine is drawn over {insulator}");
                foreach ((int number, int row) in new[] { (2 * each + 1, 5), (2 * each + 2, 11) })
                {
                    string chain = number == 1 ? "Chain" : $"Chain{number}";
                    ActorVisual links = StandsInTheOpen(room, chain, columns[each], row, 1, 3);
                    Expect.Equal($"objects/attic_chain/{graphics}/attic_chain.png", room.Content.Named(links.Picture), $"{chain} in {graphics}");
                }
            }
        }
    }

    /// <summary>
    /// Holds a thing set in a room's rock to where the cartridge's blocks drew it: its picture lies over exactly the rectangle
    /// of its cells, at the depth of the room's tiles, and each of them keeps its kind, shows nothing of its own, is seen by the
    /// X-ray scope as it is shown, and is lit as no rock.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="column">The first column of its cells.</param>
    /// <param name="row">The first row of them.</param>
    /// <param name="mirrored">Whether it shows its picture mirrored.</param>
    /// <param name="kinds">Its cells, a row of letters each: <c>#</c> solid, <c>/</c> a slope, <c>.</c> none of its own.</param>
    /// <returns>What shows it.</returns>
    private static ActorVisual StandsInTheRock(Room room, string thing, int column, int row, bool mirrored, string[] kinds)
    {
        Fixture fixture = room.GetNode<Fixture>(thing);
        ActorVisual visual = fixture.GetNode<ActorVisual>("Visual");
        Terrain terrain = room.Terrain;
        string where = $"{thing} in {room.Name}";
        int size = terrain.TileSize;
        Expect.Equal(RoomDepth.Tiles, fixture.ZIndex, where);
        Expect.Equal(mirrored ? PictureTurn.FlipX : PictureTurn.None, visual.Turned, where);
        Expect.Equal(new Vector2(kinds[0].Length * size, kinds.Length * size), visual.ShownPicture!.GetSize(), where);
        Expect.Equal(new Vector2((column + kinds[0].Length / 2f) * size, (row + kinds.Length / 2f) * size),
            new Vector2(fixture.Position.X.Whole, fixture.Position.Y.Whole) + visual.ShownMiddle, where);
        TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
        bool[] rock = terrain.SolidPixels();
        for (int down = 0; down < kinds.Length; down++)
        {
            for (int across = 0; across < kinds[down].Length; across++)
            {
                if (kinds[down][across] == '.')
                    continue;
                (int x, int y) = (column + across, row + down);
                string cell = $"column {x}, row {y}, of {where}";
                Expect.Equal(kinds[down][across] == '#' ? TileKind.Solid : TileKind.Slope, tiles[y][x].Kind, cell);
                Expect.Equal("tiles/clear.png", terrain.PictureShownAt(y, x), cell);
                Expect.True(terrain.PictureSeenAt(y, x) is null, $"{cell} is seen as it is shown");
                for (int pixel = 0; pixel < size * size; pixel++)
                    Expect.False(rock[(y * size + pixel / size) * terrain.WidthInPixels + x * size + pixel % size], $"{cell} is lit as no rock");
            }
        }

        return visual;
    }

    /// <summary>
    /// The glass domes that the Wrecked Ship kept its Atomics in are one picture with the Atomic in it and one without, the
    /// second shown upside down where a dome hangs, before the power is back and after, over cells that are slopes, and air that
    /// hurts in the empty ones once it is back. Light passes them and is stopped by the metal they are set in, as it was; and once
    /// the power is back its green lights change the Atomics' colours and make them shine with the room's (#5594).
    /// </summary>
    [Check]
    public void TheDomesOfTheAtomicsAreAPictureWithOneAndAPictureWithout()
    {
        (string Room, string Entry, (int Column, int Row)[] Atomics, (int Column, int Row)[] Standing, (int Column, int Row)[] Hanging)[] rooms =
        [
            ("wrecked_ship_east_super", "ToWreckedShipMainShaft", [(52, 7), (59, 7)], [], [(9, 5), (17, 5), (28, 5), (36, 5)]),
            ("attic", "ToWestOcean", [], [(18, 11), (40, 11), (92, 11), (54, 13)], [(13, 5), (46, 6), (98, 7), (66, 8), (76, 8)]),
            ("wrecked_ship_main_shaft", "ToBasement", [], [(66, 124), (76, 124)], []),
        ];
        foreach ((bool powered, string graphics) in new[] { (false, "wrecked_ship_power_off"), (true, "wrecked_ship_power_on") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (powered)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
            string empty = powered ? "xx" : "//";
            foreach ((string name, string entry, (int Column, int Row)[] atomics, (int Column, int Row)[] standing, (int Column, int Row)[] hanging) in rooms)
            {
                Room room = play.Enter($"rooms/wrecked_ship/{name}.room", entry);
                // The lights' first ten updates show the pictures' own colours.
                play.Run(12);
                for (int each = 0; each < atomics.Length; each++)
                {
                    string dome = Named("AtomicDome", each);
                    ActorVisual visual = Dome(room, dome, atomics[each], "//", inFront: false, PictureTurn.None, $"objects/atomic_dome/{graphics}/atomic_dome.png");
                    Expect.Equal(powered, visual.ShownSwaps.Any(swap => swap.Region == 2 && swap.From == new Color("8cef10")), $"the lights change the green of {dome} in {graphics}");
                    if (powered)
                        Expect.True(room.GetNode(dome).GetIndex() < room.GetNode("ShiningLights").GetIndex(), $"the lights' shine is drawn over {dome}");
                }

                // Broken, an empty dome is all behind what stands in the room.
                string picture = $"objects/empty_atomic_dome/{graphics}/empty_atomic_dome.png";
                for (int each = 0; each < standing.Length; each++)
                    Dome(room, Named("EmptyDome", each), standing[each], empty, inFront: !powered, PictureTurn.None, picture);
                for (int each = 0; each < hanging.Length; each++)
                    Dome(room, Named("HangingEmptyDome", each), hanging[each], empty, inFront: !powered, PictureTurn.FlipY, picture);
            }
        }

        static string Named(string thing, int each) => each == 0 ? thing : $"{thing}{each + 1}";

        static ActorVisual Dome(Room room, string dome, (int Column, int Row) at, string cells, bool inFront, PictureTurn turn, string picture)
        {
            ActorVisual visual = StandsOver(room, dome, at.Column, at.Row, [cells], RoomDepth.Tiles, inFront, turn, "tiles/clear_glass.png");
            Expect.Equal(picture, room.Content.Named(visual.Picture), $"{dome} of {room.Name}");
            int metal = at.Row + (turn == PictureTurn.FlipY ? -1 : 1);
            for (int column = at.Column; column < at.Column + 2; column++)
            {
                Expect.False(room.Terrain.BlocksLight(at.Row, column), $"light passes {dome} of {room.Name}");
                Expect.True(room.Terrain.BlocksLight(metal, column), $"the metal that {dome} of {room.Name} is set in stops light");
            }

            return visual;
        }
    }

    /// <summary>
    /// The metal columns the domes of the Atomics are set in are a ring of lamps, stretches with wires, joints and lengths, each one
    /// picture, before the power is back and after, over cells that are solid and stop light, as they were; and once the power is
    /// back its green lights change the lamps' colours and make them shine with the room's (#5594).
    /// </summary>
    [Check]
    public void TheColumnsOfTheAtomicsHousingsAreAPictureOfEachPart()
    {
        (string Room, string Entry, (int Column, int Row, string Parts)[] Columns)[] rooms =
        [
            ("wrecked_ship_east_super", "ToWreckedShipMainShaft", [(52, 8, "rwjljtjl"), (59, 8, "rwjljtjl"), (9, 2, "jtr"), (17, 2, "jtr"), (28, 2, "jtr"), (36, 2, "jtr")]),
            ("attic", "ToWestOcean", [(18, 12, "rwjl"), (40, 12, "rtjl"), (92, 12, "rtjl"), (54, 14, "rl"), (13, 0, "jlllr"), (46, 0, "jllllr"), (98, 0, "lllljtr"), (66, 0, "lllljtwr"), (76, 0, "lllljtwr")]),
            ("wrecked_ship_main_shaft", "ToBasement", [(66, 125, "rt"), (76, 125, "rw")]),
        ];
        foreach ((bool powered, string graphics) in new[] { (false, "wrecked_ship_power_off"), (true, "wrecked_ship_power_on") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (powered)
                play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
            foreach ((string name, string entry, (int Column, int Row, string Parts)[] columns) in rooms)
            {
                Room room = play.Enter($"rooms/wrecked_ship/{name}.room", entry);
                // The lights' first ten updates show the pictures' own colours.
                play.Run(12);
                var counted = new Dictionary<char, int>();
                foreach ((int column, int row, string parts) in columns)
                {
                    for (int down = 0; down < parts.Length; down++)
                    {
                        (string thing, string picture) = parts[down] switch
                        {
                            'r' => ("HousingRing", "atomic_housing_ring"),
                            'w' => ("HousingWires", "atomic_housing_wires"),
                            't' => ("HousingTangledWires", "atomic_housing_tangled_wires"),
                            'j' => ("HousingJoint", "atomic_housing_joint"),
                            _ => ("HousingLength", "atomic_housing_length"),
                        };
                        int number = counted[parts[down]] = counted.GetValueOrDefault(parts[down]) + 1;
                        if (number > 1)
                            thing += number;
                        ActorVisual visual = StandsOver(room, thing, column, row + down, ["##"], RoomDepth.Tiles, inFront: true);
                        Expect.Equal($"objects/{picture}/{graphics}/{picture}.png", room.Content.Named(visual.Picture), $"{thing} of {name}");
                        for (int across = column; across < column + 2; across++)
                            Expect.True(room.Terrain.BlocksLight(row + down, across), $"{thing} of {name} stops light at column {across}");
                        if (parts[down] != 'r')
                            continue;
                        Expect.Equal(powered, visual.ShownSwaps.Any(swap => swap.Region == 2 && swap.From == new Color("8cef10")), $"the lights change the green of {thing} of {name} in {graphics}");
                        if (powered)
                            Expect.True(room.GetNode(thing).GetIndex() < room.GetNode("ShiningLights").GetIndex(), $"the lights' shine is drawn over {thing} of {name}");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Holds a thing of a hot room to changing its colours with the heat, in the region of its picture the heat changes, and
    /// to lying beneath the room's glow, which is drawn over it as over the tiles.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="visual">What shows it.</param>
    /// <param name="region">The region its red is changed in.</param>
    private static void GlowsWithTheHeat(Room room, string thing, ActorVisual visual, int region)
    {
        string where = $"{thing} in {room.Name}";
        Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("ff2118") && swap.Region == region), $"the heat changes the red of {where}");
        Expect.True(room.GetNode(thing).GetIndex() < room.GetChildren().OfType<HeatGlow>().Single().GetIndex(), $"the heat's glow is drawn over {where}");
    }

    /// <summary>
    /// Holds a thing that hangs on a room's wall to where the cartridge's blocks drew it: its picture lies over exactly
    /// its cells, at the depth of the room's mid-ground, and each of them is open and shows nothing of its own,
    /// seen by the X-ray scope as it is shown, or the wall that goes on behind the thing.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="column">The first column of its cells.</param>
    /// <param name="row">The first row of them.</param>
    /// <param name="columns">How many columns they are.</param>
    /// <param name="rows">How many rows.</param>
    /// <param name="wallRowsBelow">How many rows below each cell the room shows the wall that the cell shows too; nought for cells that show nothing.</param>
    /// <returns>What shows it.</returns>
    private static ActorVisual StandsInTheOpen(Room room, string thing, int column, int row, int columns, int rows, int wallRowsBelow = 0)
    {
        Fixture fixture = room.GetNode<Fixture>(thing);
        ActorVisual visual = fixture.GetNode<ActorVisual>("Visual");
        Terrain terrain = room.Terrain;
        string where = $"{thing} in {room.Name}";
        int size = terrain.TileSize;
        Expect.Equal(RoomDepth.MidGround, fixture.ZIndex, where);
        Expect.Equal(new Vector2(columns * size, rows * size), visual.ShownPicture!.GetSize(), where);
        Expect.Equal(new Vector2((column + columns / 2f) * size, (row + rows / 2f) * size),
            new Vector2(fixture.Position.X.Whole, fixture.Position.Y.Whole) + visual.ShownMiddle, where);
        TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
        for (int y = row; y < row + rows; y++)
        {
            for (int x = column; x < column + columns; x++)
            {
                Expect.Equal(TileKind.Empty, tiles[y][x].Kind, $"column {x}, row {y}, of {where}");
                string shows = wallRowsBelow == 0 ? "tiles/clear.png" : terrain.PictureShownAt(y + wallRowsBelow, x);
                Expect.Equal(shows, terrain.PictureShownAt(y, x), $"column {x}, row {y}, of {where}");
                if (wallRowsBelow == 0)
                    Expect.True(terrain.PictureSeenAt(y, x) is null, $"column {x}, row {y}, of {where} is seen as it is shown");
            }
        }

        return visual;
    }

    /// <summary>
    /// The way out of Mother Brain's room is one picture, shown while the change that opens it is applied and on no other
    /// update; its eight cells are open then and show nothing of their own, lit as no rock; and the escape's red flashes
    /// change its colours with the room's (#5546).
    /// </summary>
    [Check]
    public void MotherBrainsWayOutIsOnePictureShownWhileItsPatchIsApplied()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is PlayingMode);
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);

        Terrain terrain = room.Terrain;
        Fixture door = room.GetNode<Fixture>("EscapeDoor");
        ActorVisual visual = door.GetNode<ActorVisual>("Visual");
        door._Process(0);
        Expect.False(door.Visible, "it is not seen before its patch is applied");
        Expect.Equal(TileKind.Solid, TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles[6][0].Kind, "the wall stands there");

        terrain.ApplyPatch("escape_door");
        door._Process(0);
        Expect.True(door.Visible, "it is seen once its patch is applied");
        Expect.Equal(PixelPosition.FromWhole(0, 96), door.Position);
        Expect.Equal("objects/mother_brain_escape_door/mother_brain/mother_brain_escape_door.png", room.Content.Named(visual.Picture));
        Expect.Equal(new Vector2(32, 64), visual.ShownPicture!.GetSize());
        Expect.True(visual.HasFront, "its torn pipes are drawn in front of what stands in the room");
        bool[] rock = terrain.SolidPixels();
        for (int row = 6; row < 10; row++)
        {
            for (int column = 0; column < 2; column++)
            {
                string cell = $"column {column}, row {row}";
                Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), cell);
                Expect.False(terrain.IsSolidIn(new PixelRect(column * 16, row * 16, 16, 16), Engine.Collision.SlopeTreatment.Ignore), $"{cell} is open");
                for (int pixel = 0; pixel < 256; pixel++)
                    Expect.False(rock[(row * 16 + pixel / 16) * terrain.WidthInPixels + column * 16 + pixel % 16], $"{cell} is lit as no rock");
            }
        }

        foreach (string effect in new[] { "TourianBackgroundRedFlashing", "TourianGeneralLevelRedFlashing" })
            room.GetNode<ColourEffect>(effect).Triggered("start");
        // The second of them shows its first two updates in the pictures' own colours.
        play.Run(3);
        Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("212931")), "the passage's wall flashes red with the room's background");
        Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("424242") && swap.Region == 1), "its pipes flash red with the room's own");

        terrain.RevertPatch("escape_door");
        door._Process(0);
        Expect.False(door.Visible, "it is gone with its patch");
    }

    /// <summary>
    /// The two straight tubes under Mother Brain's tank are one picture each, in front of what stands in the room, over three cells that
    /// are solid and show nothing of their own and the half of a fourth above its floor, which shows the floor alone. The flash of her
    /// false death changes their colours with the room's. Each goes with the change that opens its cells, and what falls shows
    /// the same picture, from one pixel higher (#5547).
    /// </summary>
    [Check]
    public void MotherBrainsStraightTubesAreOnePictureStandingAndFalling()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is PlayingMode);
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);

        Terrain terrain = room.Terrain;
        MotherBrainValues values = room.Content.Data<MotherBrainValues>("bosses/mother_brain.json");
        ColourChangeData flash = values.RoomFlash.Images.First(image => image.Count > 0);
        foreach ((string name, string thing, int column, int floor, string patch) in new[]
                 {
                     ("TubeLeft", "mother_brain_tube_left", 6, 4, "tube_gone_5"), ("TubeRight", "mother_brain_tube_right", 9, 11, "tube_gone_8"),
                 })
        {
            Fixture tube = room.GetNode<Fixture>(name);
            ActorVisual visual = tube.GetNode<ActorVisual>("Visual");
            string picture = $"objects/{thing}/mother_brain/{thing}.png";
            Expect.Equal(PixelPosition.FromWhole(column * 16, 160), tube.Position, name);
            Expect.Equal(picture, room.Content.Named(visual.Picture), name);
            Expect.Equal(new Vector2(16, 64), visual.ShownPicture!.GetSize(), name);
            Expect.Equal(new Vector2(8, 32), visual.ShownMiddle, name);
            Expect.Equal(RoomDepth.TilesInFront, tube.ZIndex, name);
            Expect.False(visual.HasFront, $"no part of {name} is told apart as in front, all of it standing there");

            bool[] rock = terrain.SolidPixels();
            for (int row = 10; row < 13; row++)
            {
                Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), $"{name}, row {row}");
                Expect.True(terrain.IsSolidIn(new PixelRect(column * 16, row * 16, 16, 16), Engine.Collision.SlopeTreatment.Ignore), $"{name}, row {row}, is solid");
                Expect.False(rock[(row * 16 + 8) * terrain.WidthInPixels + column * 16 + 8], $"{name}, row {row}, is lit as no rock");
            }

            Expect.Equal(terrain.PictureShownAt(13, floor), terrain.PictureShownAt(13, column), $"the floor under {name}");
            Image pixels = room.Content.ReadPicture(picture);
            Expect.True(pixels.GetPixel(8, 55).A > 0, $"{name} reaches down to the floor");
            Expect.Equal(0f, pixels.GetPixel(8, 56).A, $"the floor is none of {name}");

            room.Recolour("check", ColourChange.From(flash));
            Expect.Equal(ColourChange.ReadColour(flash["tiles/mother_brain"]["737373/0"]), visual.ShownAs(new Color("737373"), 0), $"{name} flashes with the room");
            Expect.Equal(ColourChange.ReadColour(flash["tiles/mother_brain"]["a5a5a5/1"]), visual.ShownAs(new Color("a5a5a5"), 1), $"{name} flashes with the room");
            room.Recolour("check", ColourChange.None);

            TubeDropData drop = values.TubeDrops.Single(listed => listed.Patch == patch);
            TimelineData falls = room.Content.Data<TimelineData>(drop.Effect!);
            Expect.Equal(picture, falls.Steps.Single().Picture, $"what falls for {name}");
            Expect.Equal(new Vector2I(column * 16, 159), new Vector2I(drop.X + falls.Offset!.X, drop.Y + falls.Offset.Y), $"where {name} falls from");

            tube._Process(0);
            Expect.True(tube.Visible, $"{name} stands");
            terrain.ApplyPatch(patch);
            tube._Process(0);
            Expect.False(tube.Visible, $"{name} is gone with its change");
            Expect.False(terrain.IsSolidIn(new PixelRect(column * 16, 160, 16, 48), Engine.Collision.SlopeTreatment.Ignore), $"where {name} stood is open");
            terrain.RevertPatch(patch);
        }
    }

    /// <summary>
    /// Mother Brain's tank is one picture for each look the breaking of its glass gives it, from the update that look's change to the
    /// room is applied to the one the next is, in front of what stands in the room. Each cell whose glass gives off light has a map of
    /// its own. The tank's cells show nothing of their own; those that each look has solid stop light, and none is lit as rock. What is
    /// left once the glass is gone is a side, the same turned, and a foot, each gone with the pipe that takes it down (#5543).
    /// </summary>
    [Check]
    public void MotherBrainsTankIsOnePictureForEachLookOfItsBreaking()
    {
        (int Column, int Row)[] left = [(6, 5), (6, 6), (7, 6), (6, 7), (7, 7), (6, 8)], emptying = [(6, 5), (7, 6), (7, 7), (6, 8)], corners = [(6, 5), (6, 8)];
        (string Thing, string Look, int Glows, (int Column, int Row)[] Solid)[] looks =
        [
            ("TankIntact", "intact", 12, []),
            ("TankPaneCracked", "pane_cracked", 14, []),
            ("TankPaneCrackedThrough", "pane_cracked_through", 14, []),
            ("TankPaneTransition", "pane_transition", 14, []),
            ("TankPaneShifted", "pane_shifted", 16, left),
            ("TankPaneShiftedCrumbling", "pane_shifted_crumbling", 16, left),
            ("TankPaneShiftedEmptying", "pane_shifted_emptying", 16, emptying),
            ("TankRimBuckling", "rim_buckling", 16, corners),
            ("TankRimBursting", "rim_bursting", 8, corners),
        ];
        (string Thing, string Picture, PixelPosition At, Vector2 Size, string Falls)[] rim =
        [
            ("TankRimLeft", "side", PixelPosition.FromWhole(112, 80), new Vector2(16, 32), "tube_gone_6"),
            ("TankRimRight", "side", PixelPosition.FromWhole(128, 80), new Vector2(16, 32), "tube_gone_7"),
            ("TankRimFoot", "foot", PixelPosition.FromWhole(112, 112), new Vector2(32, 32), "tube_gone_9"),
        ];
        string[] rimThings = [.. rim.Select(part => part.Thing)];

        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is PlayingMode);
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);
        Game.Enemies.MotherBrainGlass glass = room.Enemies.OfType<Game.Enemies.MotherBrainGlass>().Single();
        var seen = new List<string>();
        for (int update = 0; update < 600 && !room.Terrain.IsPatchApplied("glass_rim_gone"); update++)
        {
            (string thing, string look, int glows, (int Column, int Row)[] solid) = looks.Last(shown => room.Terrain.IsPatchApplied($"glass_{shown.Look}"));
            Expect.Equal(thing, string.Join(' ', Shown(room)), $"what is seen of the tank on update {update}");
            if (!seen.Contains(look))
            {
                seen.Add(look);
                ActorVisual visual = Placed(room, thing, $"objects/mother_brain_tank/mother_brain/{look}.png", PixelPosition.FromWhole(96, 80), new Vector2(64, 64));
                int lit = Enumerable.Range(0, 16).Count(cell => room.Content.MapOf(visual.ShownName, $"emission_{cell % 4 + 1}_{cell / 4 + 1}") is not null);
                Expect.Equal(glows, lit, $"the cells of the look {look} that give off light");
                HasCells(room, look, solid);
            }

            glass.CountHeadShot();
            play.Run(1);
        }

        Expect.Equal(string.Join(' ', looks.Select(look => look.Look)), string.Join(' ', seen), "the looks of the tank, in order");
        ShowsRim();

        // Come back to with the glass gone, the room has what is left and none of the looks before; with her dead, nothing of it.
        play.Session.Progress.Record(StoryEvents.MotherBrainGlassDestroyed);
        room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);
        foreach ((string thing, _, _, _) in looks)
            Expect.True(room.GetNodeOrNull(thing) is null, $"{thing} is not in the room once the glass is gone");
        ShowsRim();

        play.Session.Progress.Record("mother_brain_defeated");
        room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);
        Expect.Equal("", string.Join(' ', Shown(room)), "what is seen of the tank with Mother Brain dead");

        // What is left stands until the pipe that each part goes with falls.
        void ShowsRim()
        {
            Expect.Equal(string.Join(' ', rimThings), string.Join(' ', Shown(room)), "what is left of the tank");
            HasCells(room, "rim_gone", []);
            foreach ((string thing, string picture, PixelPosition at, Vector2 size, _) in rim)
                Placed(room, thing, $"objects/mother_brain_tank_rim/mother_brain/{picture}.png", at, size);
            for (int fallen = 0; fallen < rim.Length; fallen++)
            {
                room.Terrain.ApplyPatch(rim[fallen].Falls);
                Expect.Equal(string.Join(' ', rimThings.Skip(fallen + 1)), string.Join(' ', Shown(room)), $"what is left of the tank after {rim[fallen].Falls}");
            }
        }

        string[] Shown(Room of)
        {
            Fixture[] parts = [.. looks.Select(look => look.Thing).Concat(rimThings).Select(named => of.GetNodeOrNull<Fixture>(named)).OfType<Fixture>()];
            foreach (Fixture part in parts)
                part._Process(0);
            return [.. parts.Where(part => part.Visible).Select(part => part.Name.ToString())];
        }

        static ActorVisual Placed(Room of, string named, string picture, PixelPosition at, Vector2 size)
        {
            Fixture part = of.GetNode<Fixture>(named);
            ActorVisual visual = part.GetNode<ActorVisual>("Visual");
            Expect.Equal(at, part.Position, named);
            Expect.Equal(picture, of.Content.Named(visual.Picture), named);
            Expect.Equal(size, visual.ShownPicture!.GetSize(), named);
            Expect.True(visual.HasFront, $"{named} is drawn in front of what stands in the room");
            return visual;
        }

        static void HasCells(Room of, string shown, (int Column, int Row)[] standing)
        {
            Terrain terrain = of.Terrain;
            bool[] rock = terrain.SolidPixels();
            for (int row = 5; row < 9; row++)
            {
                for (int column = 6; column < 10; column++)
                {
                    string cell = $"column {column}, row {row} of the look {shown}";
                    bool stands = standing.Contains((column, row));
                    Expect.Equal(stands ? "tiles/clear.png" : "", terrain.PictureShownAt(row, column), cell);
                    Expect.Equal(stands, terrain.IsSolidIn(new PixelRect(column * 16, row * 16, 16, 16), Engine.Collision.SlopeTreatment.Ignore), $"whether {cell} is solid");
                    Expect.Equal(stands, terrain.BlocksLight(row, column), $"whether {cell} stops light");
                    for (int pixel = 0; pixel < 256; pixel++)
                        Expect.False(rock[(row * 16 + pixel / 16) * terrain.WidthInPixels + column * 16 + pixel % 16], $"{cell} is lit as no rock");
                }
            }
        }
    }

    /// <summary>
    /// The giant mushrooms of two rooms of Crateria are a cap, a stalk and a foot each, the cap one picture for all eight: caps
    /// and feet over cells that are solid and slopes as they were, drawn in front of what stands in the room, and stalks over open
    /// ones behind it (#5582).
    /// </summary>
    [Check]
    public void TheGiantMushroomsAreACapAStalkAndAFootOverCellsThatKeepTheirKinds()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/lower_mushrooms.room", "ToGreenBrinstarElevator");
        play.Run(1);
        foreach ((string number, int column, int row) in new[] { ("", 10, 6), ("2", 25, 7), ("3", 35, 6), ("4", 46, 7) })
            Stands(number, column, row, "giant_mushroom_stalk", ["oo.", ".oo", "oo."], "giant_mushroom_foot", ["///"]);

        room = play.Enter("rooms/crateria/terminator.room", "ToParlor");
        play.Run(1);
        string[] left = ["oo.", ".oo", "oo.", ".o."], right = [".oo", "oo.", ".oo", "oo."];
        foreach ((string number, int column, int row, string side) in new[] { ("", 22, 35, "left"), ("2", 40, 26, "right"), ("3", 54, 19, "left"), ("4", 72, 10, "right") })
            Stands(number, column, row, $"giant_mushroom_tall_stalk_{side}", side == "left" ? left : right, "giant_mushroom_slope_foot", ["//"]);

        void Stands(string number, int column, int row, string stalk, string[] stalkCells, string foot, string[] footCells)
        {
            Shows(StandsOver(room, "MushroomCap" + number, column, row, ["///", "/#/"], RoomDepth.Tiles, inFront: true), "giant_mushroom_cap");
            Shows(StandsOver(room, "MushroomStalk" + number, column, row + 2, stalkCells, RoomDepth.MidGround, inFront: false), stalk);
            Shows(StandsOver(room, "MushroomFoot" + number, column, row + 2 + stalkCells.Length, footCells, RoomDepth.Tiles, inFront: true), foot);
        }

        void Shows(ActorVisual visual, string thing) => Expect.Equal($"objects/{thing}/lower_crateria/{thing}.png", room.Content.Named(visual.Picture), room.Name);
    }

    /// <summary>
    /// The monster built into the Warehouse Entrance's wall is one picture, tail and all, drawn in front of what stands in the
    /// room, over cells that are solid, a slope and, where Samus walks through its jaws, open as they were (#5588).
    /// </summary>
    [Check]
    public void TheMonsterOfTheWarehouseEntranceIsOnePictureOverCellsThatKeepTheirKinds()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/warehouse_entrance.room", "ToEastTunnel");
        play.Run(1);
        string[] cells =
        [
            "####...##...#.",
            "####...######/",
            "######..###...",
            ".ooooo........",
            ".ooo..........",
            ".ooo..........",
        ];
        ActorVisual visual = StandsOver(room, "Monster", 30, 5, cells, RoomDepth.Tiles, inFront: true);
        Expect.Equal("objects/warehouse_monster/red_brinstar_kraid/warehouse_monster.png", room.Content.Named(visual.Picture));

        // The X-ray scope sees nothing in the three open cells of its jaws that the cartridge draws with blocks of its neck, and
        // the rest of it as it is shown.
        for (int down = 0; down < cells.Length; down++)
        {
            for (int across = 0; across < cells[down].Length; across++)
            {
                (int column, int row) = (30 + across, 5 + down);
                if (cells[down][across] != '.')
                    Expect.Equal(row == 8 && column is 33 or 34 or 35 ? "" : null, room.Terrain.PictureSeenAt(row, column), $"column {column}, row {row}, in the scope");
            }
        }
    }

    /// <summary>
    /// The pipes Mother Brain's tank hung from in the Pit Room are one picture, and what lies where it stood is another, both
    /// before Zebes wakes and after, over cells that are solid and open as they were (#5599).
    /// </summary>
    [Check]
    public void TheBrokenTankOfThePitRoomIsAPictureAboveAndABelow()
    {
        foreach ((bool waking, string graphics) in new[] { (false, "old_tourian"), (true, "lower_crateria") })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            if (waking)
            {
                play.Session.Player.Inventory.Grant(Equipment.MorphBall);
                play.Session.Player.Inventory.SetCapacity(Amounts.Missiles, 5);
            }

            Room room = play.Enter("rooms/crateria/pit.room", "ToClimb");
            play.Run(1);
            ActorVisual top = StandsOver(room, "BrokenTankTop", 3, 2, [".###.", ".###.", ".###.", "ooooo"], RoomDepth.Tiles, inFront: true);
            Expect.Equal($"objects/broken_tank_top/{graphics}/broken_tank_top.png", room.Content.Named(top.Picture));
            ActorVisual remains = StandsOver(room, "BrokenTankRemains", 3, 9, ["ooooo"], RoomDepth.MidGround, inFront: true);
            Expect.Equal($"objects/broken_tank_remains/{graphics}/broken_tank_remains.png", room.Content.Named(remains.Picture));
        }
    }

    /// <summary>
    /// The lamps of the hallway to the statues are one picture, five standing and five hanging upside down with the foot of
    /// their column cut off by the room's top edge, over cells that are solid and open as they were; the hallway's flashing
    /// changes their colours with its tiles', and its glow is drawn over them (#5579).
    /// </summary>
    [Check]
    public void TheLampsOfTheStatuesHallwayAreOnePictureStandingAndHanging()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        // Its flashing's first step, of 10 updates, shows the pictures' own colours.
        play.Run(12);
        int glow = room.GetNode("FlashingLights").GetIndex();
        int[] columns = [14, 30, 41, 58, 64];
        for (int at = 0; at < columns.Length; at++)
        {
            string number = at == 0 ? "" : $"{at + 1}";
            Shows("Lamp" + number, StandsOver(room, "Lamp" + number, columns[at], 11, ["oo", "##", "##", "##", "##"], RoomDepth.Tiles, inFront: true));
            Shows("HangingLamp" + number, StandsOver(room, "HangingLamp" + number, columns[at], 0, ["##", "##", "##", "oo"], RoomDepth.Tiles, inFront: true, PictureTurn.FlipY));
        }

        void Shows(string lamp, ActorVisual visual)
        {
            Expect.Equal("objects/statues_hallway_lamp/statues_hall/statues_hallway_lamp.png", room.Content.Named(visual.Picture), lamp);
            Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("ffad00")), $"the glass of {lamp} flashes");
            Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("ffffff") && swap.Region == 2), $"the white of {lamp}'s glass flashes, in its region alone");
            Expect.True(room.GetNode(lamp).GetIndex() < glow, $"the glow is drawn over {lamp}");
        }
    }

    /// <summary>
    /// The three ornaments on the Wasteland's ceiling are one picture, over cells that are solid and slopes as they were, whose
    /// red the room's heat pulses with its tiles' (#5589).
    /// </summary>
    [Check]
    public void TheOrnamentsOfTheWastelandAreOnePictureTheHeatPulses()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/wasteland.room", "ToRedKihunterShaft");
        play.Run(1);
        foreach ((string ornament, int column) in new[] { ("CeilingOrnament", 23), ("CeilingOrnament2", 33), ("CeilingOrnament3", 44) })
        {
            ActorVisual visual = StandsOver(room, ornament, column, 3, ["##", "//"], RoomDepth.Tiles, inFront: false);
            Expect.Equal("objects/norfair_ceiling_ornament/heated_norfair/norfair_ceiling_ornament.png", room.Content.Named(visual.Picture), ornament);
            Expect.True(visual.ShownSwaps.Any(swap => swap.From == new Color("ff5a18")), $"the heat changes the red of {ornament}");
        }
    }

    /// <summary>
    /// The ends of the great pipe in Maridia are one picture, upside down at the foot of the pipe's own room, all of it drawn in
    /// front of Samus as she is carried through, over cells that are solid, slopes and open as they were (#5589).
    /// </summary>
    [Check]
    public void TheEndsOfMaridiasPipeAreOnePictureShownUpsideDownBelow()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/maridia/plasma_spark.room", "ToButterfly");
        play.Run(1);
        Shows(StandsOver(room, "PipeFlare", 6, 52, ["####", "####", "####", "####", ".##."], RoomDepth.Tiles, inFront: true), "sandless_maridia");

        room = play.Enter("rooms/maridia/toilet.room", "ToPlasmaSpark");
        play.Run(1);
        Shows(StandsOver(room, "PipeFlare", 6, 4, ["oooo", "/oo/", "/oo/", "#oo#", ".oo."], RoomDepth.Tiles, inFront: true), "sandy_maridia");
        Shows(StandsOver(room, "HangingPipeFlare", 6, 151, [".oo.", "#oo#", "/oo/", "/oo/", "oooo"], RoomDepth.Tiles, inFront: true, PictureTurn.FlipY), "sandy_maridia");

        void Shows(ActorVisual visual, string graphics) =>
            Expect.Equal($"objects/maridia_pipe_flare/{graphics}/maridia_pipe_flare.png", room.Content.Named(visual.Picture), graphics);
    }

    /// <summary>
    /// The soldier lying dead outside Kraid's room is one picture, behind what stands in the room, over five open cells that show
    /// nothing of their own; and a door's passage draws it again where it lies, for the one point on it that stays lit (#5591).
    /// </summary>
    [Check]
    public void TheDeadSoldierOutsideKraidsRoomIsOnePictureThatAPassageDrawsAgain()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/kraid_eye_door.room", "ToKraid");
        play.Run(1);
        ActorVisual visual = StandsOver(room, "DeadSoldier", 19, 25, ["oo.", "ooo"], RoomDepth.MidGround, inFront: false);
        Expect.Equal("objects/dead_soldier/red_brinstar_kraid/dead_soldier.png", room.Content.Named(visual.Picture));
        Expect.True(visual.ShownColours.Contains(new Color("de3994")), "it is drawn in the colour a passage keeps lit");
        LitFixtures.Shown drawn = LitFixtures.ShownIn(room).Single(shown => ReferenceEquals(shown.Picture, visual.ShownPicture));
        Expect.Equal(new Vector2(19 * 16, 25 * 16), drawn.Placed * drawn.Corner);
        for (int row = 25; row < 27; row++)
        {
            for (int column = 19; column < (row == 25 ? 21 : 22); column++)
                Expect.True(room.Terrain.PictureSeenAt(row, column) is null, $"column {column}, row {row} is seen by the X-ray scope as it is shown");
        }
    }

    /// <summary>
    /// The dragon built into the rock of Lava Dive is one picture, neck, head, throat and lower jaw, drawn in front of what stands
    /// in the room, over cells that are solid and open as they were; the heat changes its colours and makes them glow with the
    /// room's; and the X-ray scope sees nothing where the teeth of its lower jaw are, as it did, and the rest as it is shown (#5593).
    /// </summary>
    [Check]
    public void TheDragonOfLavaDiveIsOnePictureThatGlowsWithTheHeat()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/norfair/lava_dive.room", "ToKronicBoost");
        play.Run(1);
        string[] cells =
        [
            "#######......",
            "#########....",
            "###########..",
            "...##########",
            "....o.......o",
            "....o........",
            "....o........",
            "....ooooooo..",
            "...########..",
        ];
        ActorVisual visual = StandsOver(room, "DragonHead", 7, 3, cells, RoomDepth.Tiles, inFront: true);
        Expect.Equal("objects/dragon_head/heated_norfair/dragon_head.png", room.Content.Named(visual.Picture));
        GlowsWithTheHeat(room, "DragonHead", visual, region: 1);
        for (int down = 0; down < cells.Length; down++)
        {
            for (int across = 0; across < cells[down].Length; across++)
            {
                (int column, int row) = (7 + across, 3 + down);
                if (cells[down][across] != '.')
                    Expect.Equal(row == 10 && column is >= 12 and <= 16 ? "" : null, room.Terrain.PictureSeenAt(row, column), $"column {column}, row {row}, in the scope");
            }
        }
    }

    /// <summary>
    /// Holds a thing to where the cartridge's blocks drew it: its picture lies over exactly its cells, and each of them is
    /// of the kind it was, shows nothing of its own and is lit as no rock.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="column">The first column of the rectangle its cells lie in.</param>
    /// <param name="row">The first row of it.</param>
    /// <param name="cells">The rectangle, a row of letters each: <c>#</c> for a solid cell of it, <c>/</c> for a slope, <c>x</c> for a block with rules of its own, as air that hurts, <c>o</c> for an open one, <c>.</c> for one that is none of it.</param>
    /// <param name="depth">The depth it lies at among the room's.</param>
    /// <param name="inFront">Whether part of it is drawn in front of what stands in the room.</param>
    /// <param name="turn">How its picture is turned about its place, which is the corner of its cells where the picture's own top left corner then lies.</param>
    /// <param name="shows">The clear picture its cells show: that of any thing's, or that of a thing of glass, which light passes.</param>
    /// <returns>What shows it.</returns>
    internal static ActorVisual StandsOver(Room room, string thing, int column, int row, string[] cells, int depth, bool inFront, PictureTurn turn = PictureTurn.None, string shows = "tiles/clear.png")
    {
        Fixture fixture = room.GetNode<Fixture>(thing);
        ActorVisual visual = fixture.GetNode<ActorVisual>("Visual");
        Terrain terrain = room.Terrain;
        string where = $"{thing} in {room.Name}";
        int size = terrain.TileSize;
        Expect.Equal(depth, fixture.ZIndex, where);
        Expect.Equal(inFront, visual.HasFront, where);
        Expect.Equal(turn, visual.Turned, where);
        bool leftwards = turn.HasFlag(PictureTurn.FlipX), upwards = turn.HasFlag(PictureTurn.FlipY);
        Expect.Equal(PixelPosition.FromWhole((column + (leftwards ? cells[0].Length : 0)) * size, (row + (upwards ? cells.Length : 0)) * size), fixture.Position, where);
        Expect.Equal(new Vector2(cells[0].Length * size, cells.Length * size), visual.ShownPicture!.GetSize(), where);
        Expect.Equal(new Vector2(cells[0].Length * size / 2f * (leftwards ? -1 : 1), cells.Length * size / 2f * (upwards ? -1 : 1)), visual.ShownMiddle, where);
        TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
        bool[] rock = terrain.SolidPixels();
        for (int down = 0; down < cells.Length; down++)
        {
            for (int across = 0; across < cells[down].Length; across++)
            {
                if (cells[down][across] == '.')
                    continue;
                (int x, int y) = (column + across, row + down);
                string cell = $"column {x}, row {y}, of {where}";
                Expect.Equal(cells[down][across] switch { '#' => TileKind.Solid, '/' => TileKind.Slope, 'x' => TileKind.Block, _ => TileKind.Empty }, tiles[y][x].Kind, cell);
                Expect.Equal(shows, terrain.PictureShownAt(y, x), cell);
                for (int pixel = 0; pixel < size * size; pixel++)
                    Expect.True(!rock[(y * size + pixel / size) * terrain.WidthInPixels + x * size + pixel % size], $"{cell} is lit as no rock");
            }
        }

        return visual;
    }

    /// <summary>
    /// The machine an elevator's pad comes to rest in is one picture in front of what stands there, over six cells that are solid
    /// and show nothing of their own, in each of the six rooms that have one. It goes round its three looks, four updates each,
    /// the middle one shown on the way there and back, and each lamp of it, two zaps and four on its base, is lit in every one. Both sets of Brinstar
    /// and Tourian show one picture of it. Come in by the two ways where Green Brinstar's main shaft is the way down alone,
    /// and rock stands where it would, it is not in the room (#5538).
    /// </summary>
    [Check]
    public void TheFrameOfAnElevatorIsOnePictureThatGoesRoundItsThreeLooks()
    {
        (string Room, string Entry, string Colouring, int Column, int Row)[] frames =
        [
            ("brinstar/caterpillar", "ToHellway", "brinstar_and_tourian", 6, 44),
            ("brinstar/green_brinstar_main_shaft", "ToEarlySupers", "brinstar_and_tourian", 6, 44),
            ("maridia/maridia_elevator", "ToThreadTheNeedle", "sandless_maridia", 6, 44),
            ("norfair/business_center", "ToNorfairMap", "unheated_norfair", 6, 44),
            ("norfair/main_hall", "ToAcidStatue", "heated_norfair", 70, 42),
            ("tourian/tourian_first", "ToMetroids1", "brinstar_and_tourian", 6, 44),
        ];
        string[] looks = ["dim", "glowing", "bright", "glowing"];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string name, string entry, string colouring, int column, int row) in frames)
        {
            Room room = play.Enter($"rooms/{name}.room", entry);
            for (int update = 1; update <= looks.Length * 4 + 1; update++)
            {
                play.Run(1);
                string where = $"update {update} in {name}";
                ActorVisual visual = room.GetNode<Fixture>("ElevatorFrame").GetNode<ActorVisual>("Visual");
                Expect.Equal($"objects/elevator_frame/{colouring}/{looks[(update - 1) / 4 % looks.Length]}.png", room.Content.Named(visual.Picture), where);
                Expect.True(visual.HasFront, $"it is drawn in front of what stands in the room, on {where}");
                SurfaceEmission[] lamps = [.. visual.GetParent().GetChildren().OfType<SurfaceEmission>()];
                Expect.Equal(6, lamps.Length, where);
                foreach (SurfaceEmission lamp in lamps)
                    Expect.True(visual.ShownMap(lamp.Map) is not null, $"{lamp.Name} is lit, on {where}");
            }

            StandsOver(room, "ElevatorFrame", column, row, ["#..#", "####"], RoomDepth.Tiles, inFront: true);
        }

        foreach (string entry in new[] { "ToItsLeftSide", "ToEtecoonEnergyTank" })
            Expect.True(play.Enter("rooms/brinstar/green_brinstar_main_shaft.room", entry).GetNodeOrNull("ElevatorFrame") is null, $"come in at {entry}, it is not in the room");
    }

    /// <summary>
    /// The gate that shuts the first escape room's way back is one picture in front of what stands there, over four cells
    /// that are solid and show nothing of their own; it is shown the red flashes' colours in the regions the room's tiles
    /// are; and it goes with the change that opens the way (#5551).
    /// </summary>
    [Check]
    public void TheEscapeRoomsGateIsOnePictureThatFlashesWithTheRoomAndGoesAsTheWayOpens()
    {
        const string effect = "TourianGeneralLevelRedFlashing";
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/tourian/tourian_escape1.room", "ToMotherBrain");
        Fixture gate = room.GetNode<Fixture>("EscapeGate");
        ActorVisual visual = gate.GetNode<ActorVisual>("Visual");
        Expect.Equal(PixelPosition.FromWhole(496, 96), gate.Position);
        Expect.Equal("objects/escape_gate/tourian/escape_gate.png", room.Content.Named(visual.Picture));
        Expect.Equal(new Vector2(16, 64), visual.ShownPicture!.GetSize());
        Expect.Equal(new Vector2(8, 32), visual.ShownMiddle);
        Expect.True(visual.HasFront, "it is drawn in front of what stands in the room");

        Terrain terrain = room.Terrain;
        var way = new PixelRect(496, 96, 16, 64);
        bool[] rock = terrain.SolidPixels();
        for (int row = 6; row < 10; row++)
        {
            Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, 31), $"row {row}");
            Expect.True(terrain.IsSolidIn(new PixelRect(496, row * 16, 16, 16), Engine.Collision.SlopeTreatment.Ignore), $"row {row} is solid");
            Expect.False(rock[(row * 16 + 8) * terrain.WidthInPixels + 504], $"row {row} is lit as no rock");
        }

        // The room's greys are changed in its tiles' first region, and their white in the third.
        play.Until(_ => visual.ShowsColours(effect));
        ColourEffect flashing = room.GetNode<ColourEffect>(effect);
        Dictionary<string, string> first = room.Content.Data<ColourStepsData>(flashing.StepsFile).Steps.First(step => step.Colours.Count > 0).Colours["tiles/tourian"];
        foreach ((string colour, int region) in new[] { ("424242", 0), ("a5a5a5", 0), ("ffffff", 2) })
            Expect.Equal(ColourChange.ReadColour(first[$"{colour}/{region}"]), visual.ShownAs(ColourChange.ReadColour(colour), region), $"{colour} in the region {region}");

        gate._Process(0);
        Expect.True(gate.Visible, "the gate stands");
        terrain.ApplyPatch("escape_gate_gone");
        gate._Process(0);
        Expect.False(gate.Visible, "the gate is gone as the way opens");
        Expect.False(terrain.IsSolidIn(way, Engine.Collision.SlopeTreatment.Ignore), "the way is open");
    }

    /// <summary>
    /// The door of Phantoon's room as it is drawn for the fight is one picture, all of it behind what stands in the room,
    /// shown while the fight's change to the room is applied and at no other time; the change leaves its eight cells open
    /// and showing nothing of their own. With Phantoon dead it is not in the room (#5550).
    /// </summary>
    [Check]
    public void PhantoonsFightDoorIsOnePictureShownWhileTheFightHasTheDoorShut()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/wrecked_ship/phantoon.room", "ToBasement");
        Fixture door = room.GetNode<Fixture>("FightDoor");
        ActorVisual visual = door.GetNode<ActorVisual>("Visual");
        Expect.Equal(PixelPosition.FromWhole(0, 96), door.Position);
        Expect.Equal("objects/phantoon_fight_door/wrecked_ship_power_off/phantoon_fight_door.png", room.Content.Named(visual.Picture));
        Expect.Equal(new Vector2(32, 64), visual.ShownPicture!.GetSize());
        Expect.Equal(new Vector2(16, 32), visual.ShownMiddle);
        Expect.False(visual.HasFront, "no part of it is drawn in front of what stands in the room");

        Terrain terrain = room.Terrain;
        door._Process(0);
        Expect.False(door.Visible, "it is not seen before the fight");
        terrain.ApplyPatch("fight_door");
        door._Process(0);
        Expect.True(door.Visible, "it is seen in the fight");
        Expect.False(terrain.IsSolidIn(new PixelRect(0, 96, 32, 64), Engine.Collision.SlopeTreatment.Ignore), "its cells are open");
        for (int row = 6; row < 10; row++)
        {
            for (int column = 0; column < 2; column++)
                Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), $"column {column}, row {row}");
        }

        terrain.RevertPatch("fight_door");
        door._Process(0);
        Expect.False(door.Visible, "it is gone as the fight ends");

        play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
        Expect.True(play.Enter("rooms/wrecked_ship/phantoon.room", "ToBasement").GetNodeOrNull("FightDoor") is null, "with Phantoon dead it is not in the room");
    }

    /// <summary>
    /// The Chozo that sits with an item in its hand is one picture, shown as it is where it faces left and mirrored where it
    /// faces right, in the same three by three cells either way. Its eight cells are solid still, show nothing of their
    /// own, and are lit as no rock; the cell over its hand is none of it. Both sets of Brinstar show one picture of it (#5534).
    /// </summary>
    [Check]
    public void ASeatedChozoIsOnePictureMirroredWhereItFacesRight()
    {
        (string Room, string Entry, string Colouring, int Column, int Row, bool FacesRight)[] seats =
        [
            ("rooms/brinstar/brinstar_reserve_tank.room", "ToEarlySupers", "brinstar", 11, 7, false),
            ("rooms/brinstar/spazer.room", "ToBelowSpazer", "brinstar", 11, 9, false),
            ("rooms/brinstar/first_missile.room", "ToConstructionZone", "brinstar", 2, 7, true),
            ("rooms/norfair/screw_attack.room", "ToFastRipper", "heated_norfair", 11, 40, false),
            ("rooms/crateria/gauntlet_energy_tank.room", "ToGauntletEntrance", "upper_crateria", 81, 8, true),
        ];
        foreach ((string path, string entry, string colouring, int firstColumn, int firstRow, bool facesRight) in seats)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter(path, entry);
            play.Run(1);

            Fixture chozo = room.GetNode<Fixture>("SeatedChozo");
            ActorVisual visual = chozo.GetNode<ActorVisual>("Visual");
            // A mirrored one is placed by its top right corner, three blocks along.
            Expect.Equal(PixelPosition.FromWhole((firstColumn + (facesRight ? 3 : 0)) * 16, firstRow * 16), chozo.Position, path);
            Expect.Equal($"objects/seated_chozo/{colouring}/seated_chozo.png", room.Content.Named(visual.Picture), path);
            Expect.Equal(facesRight ? PictureTurn.FlipX : PictureTurn.None, visual.Turned, path);
            Expect.Equal(!facesRight, visual.ShownName == visual.Picture, $"whether the picture is shown as it is in {path}");
            Expect.Equal(facesRight ? new Vector2I(-48, 0) : Vector2I.Zero, visual.ShownOffset, path);
            Expect.Equal(new Vector2(48, 48), visual.ShownPicture!.GetSize(), path);
            Expect.True(visual.HasFront, $"it is drawn in front of what stands in the room, in {path}");

            Terrain terrain = room.Terrain;
            TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
            (int Column, int Row) hand = (firstColumn + (facesRight ? 2 : 0), firstRow);
            for (int row = firstRow; row < firstRow + 3; row++)
            {
                for (int column = firstColumn; column < firstColumn + 3; column++)
                {
                    string cell = $"column {column}, row {row} of {path}";
                    bool ofTheChozo = (column, row) != hand;
                    Expect.Equal(ofTheChozo, terrain.PictureShownAt(row, column) == "tiles/clear.png", $"whether {cell} is left to the Chozo");
                    if (!ofTheChozo)
                        continue;
                    Expect.Equal(TileKind.Solid, tiles[row][column].Kind, cell);
                    Expect.True(terrain.PictureSeenAt(row, column) is null, $"{cell} is seen as it is shown");
                    Expect.True(terrain.BlocksLight(row, column) && !terrain.CastsShadow(row, column), $"{cell} stops light and is lit as no rock");
                }
            }
        }
    }
}
