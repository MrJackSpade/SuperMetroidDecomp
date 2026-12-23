using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests;

/// <summary>Checks of what the stations show: each is one picture of the whole of it, with the arms it reaches out, where the cartridge drew it out of the room's tiles (#5510).</summary>
public sealed class StationPictureChecks
{
    /// <summary>
    /// A station Samus runs against shows its body with its display as one picture, and an arm drawn in on either side, the
    /// right one the left one mirrored; the cells it stands in keep their kinds, show nothing of their own, and are lit as no
    /// rock. The refills that stand side by side in the room before Kraid share the cells between them.
    /// </summary>
    [Check]
    public void AStationRunAgainstIsOnePictureWithAnArmOnEitherSide()
    {
        // The cells by their kinds from the first of them, a row to each row: solid (#), a slope (/), open (o) and none of a station's (.).
        (string Room, string Entry, string Station, string Look, string Arm, Vector2 Size, Vector2I At, int Column, int Row, string[] Cells)[] stations =
        [
            ("rooms/brinstar/green_brinstar_map.room", "ToBrinstarPreMap", "MapStation", "map_dim", "map_arm_retracted", new(32, 48), new(16, -16), 3, 9, [".//.", "/##/", ".##."]),
            ("rooms/crateria/crateria_map.room", "ToPreMapFlyway", "MapStation", "map_dim", "map_arm_retracted", new(32, 48), new(16, -16), 9, 9, [".//.", "####", ".##."]),
            ("rooms/brinstar/kraid_refill.room", "ToKraidEyeDoor", "MissileStation", "missile_dim", "resource_arm_retracted", new(48, 48), new(0, -16), 8, 9, ["o/o", "##/", ".#."]),
            ("rooms/brinstar/kraid_refill.room", "ToKraidEyeDoor", "EnergyStation", "energy_dim", "resource_arm_retracted", new(48, 48), new(0, -16), 6, 9, ["o/o", "/##", ".#."]),
        ];
        foreach ((string path, string entry, string name, string look, string resting, Vector2 size, Vector2I at, int firstColumn, int firstRow, string[] cells) in stations)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter(path, entry);
            play.Run(1);

            string station = $"{name} of {path}";
            ArmedStation shown = room.GetNode<ArmedStation>(name);
            ActorVisual visual = shown.GetNode<ActorVisual>("Visual"), left = shown.GetNode<ActorVisual>("Arms/Left"), right = shown.GetNode<ActorVisual>("Arms/Right");
            Expect.Equal($"objects/station/{look}.png", room.Content.Named(visual.Picture), station);
            Expect.Equal(size, visual.ShownPicture!.GetSize(), station);
            Expect.Equal(at, visual.ShownOffset, station);
            foreach (ActorVisual arm in new[] { left, right })
                Expect.Equal($"objects/station/{resting}.png", room.Content.Named(arm.Picture), station);
            Expect.True(!left.ShownMirrored && right.ShownMirrored, $"the right arm alone is mirrored, of the {station}");
            Expect.Equal(new Vector2(8, 8), left.ShownMiddle, station);
            Expect.Equal(new Vector2(shown.Size.X - 8, 8), right.Position + right.ShownMiddle, station);
            CellsAreItsOwn(room, station, firstColumn, firstRow, cells);
        }
    }

    /// <summary>A save station is one picture, whole, over cells that are solid at its cap and its floor and open between them.</summary>
    [Check]
    public void ASaveStationIsOnePictureOverCellsThatKeepTheirKinds()
    {
        const string path = "rooms/brinstar/big_pink_save_room.room";
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter(path, "ToBigPink");
        play.Run(1);
        ActorVisual visual = room.GetNode<SaveStation>("SaveStation").GetNode<ActorVisual>("Visual");
        Expect.Equal("objects/station/save_idle.png", room.Content.Named(visual.Picture));
        Expect.Equal(new Vector2(32, 96), visual.ShownPicture!.GetSize());
        CellsAreItsOwn(room, path, 5, 6, ["##", "oo", "oo", "oo", "oo", "##"]);
    }

    /// <summary>
    /// The Wrecked Ship's map and save stations without power are a still picture each, in front of what stands there where the
    /// blocks were, over the cells the stations have, and no station; with Phantoon dead the station is there in their place, in the pictures every station of its kind has.
    /// </summary>
    [Check]
    public void AStationWithoutPowerIsAStillPictureUntilPhantoonIsDead()
    {
        (string Room, string Entry, string Thing, string Shown, string Station, string Look, int Column, int Row, string[] Cells)[] stations =
        [
            ("rooms/wrecked_ship/wrecked_ship_map.room", "ToBasement", "UnpoweredMapStation", "unpowered_map_station", "MapStation", "map_dim", 3, 9, [".//.", "/##/", ".##."]),
            ("rooms/wrecked_ship/wrecked_ship_save.room", "ToWreckedShipMainShaft", "UnpoweredSaveStation", "unpowered_save_station", "SaveStation", "save_idle", 7, 6, ["##", "oo", "oo", "oo", "oo", "##"]),
        ];
        foreach ((string path, string entry, string thing, string shown, string station, string look, int column, int row, string[] cells) in stations)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            play.Until(static session => session.Mode is PlayingMode);
            Room room = play.Enter(path, entry);
            play.Run(1);
            ActorVisual visual = FixtureChecks.StandsOver(room, thing, column, row, cells, RoomDepth.Tiles, inFront: true);
            Expect.Equal($"objects/{shown}/wrecked_ship_map_power_off/{shown}.png", room.Content.Named(visual.Picture), path);
            Expect.True(room.GetNodeOrNull(station) is null, $"no station stands in {path} without power");

            play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
            room = play.Enter(path, entry);
            play.Run(1);
            Expect.True(room.GetNodeOrNull(thing) is null, $"nothing but the station stands in {path} with the power on");
            Expect.Equal($"objects/station/{look}.png", room.Content.Named(room.GetNode<ActorVisual>($"{station}/Visual").Picture), path);
            CellsAreItsOwn(room, $"{station} of {path}", column, row, cells);
        }
    }

    /// <summary>
    /// The arm of a missile station Samus runs against from its right is drawn in for 6 updates from the one it takes her on,
    /// and then reaches out until 6 updates after it has sounded; the other arm stays drawn in.
    /// </summary>
    [Check]
    public void TheArmOnTheSideSheUsesReachesOutAndDrawsInAgain()
    {
        const string drawnIn = "objects/station/resource_arm_retracted.png", out_ = "objects/station/resource_arm_extended.png";
        using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room", PixelPosition.FromWhole(130, 150), Facing.Left);
        play.Samus.Inventory.SetCapacity(Data.Amounts.Missiles, 10);
        play.Steps(30);
        ArmedStation station = play.Room.GetNode<ArmedStation>("MissileStation");
        ActorVisual left = station.GetNode<ActorVisual>("Arms/Left"), right = station.GetNode<ActorVisual>("Arms/Right");
        for (int update = 0; play.Samus.State is not UsingStationState; update++)
        {
            if (update == 60)
                throw new CheckFailedException("The station did not take her in 60 updates.");
            play.Step(GameAction.Left);
        }

        for (int update = 1; update <= 102; update++)
        {
            Expect.Equal(update <= 6 ? drawnIn : out_, right.Picture, $"the right arm on update {update} of its work");
            Expect.Equal(drawnIn, left.Picture, $"the left arm on update {update} of its work");
            play.Step();
        }

        // The message that it is done comes up with the end of its work, and is put away, and play goes on. The message looks at
        // the buttons now and then: each press lasts through more than one look.
        Expect.True(play.Session.Mode is MessageBoxMode, "the message that it is done is up as its work ends");
        for (int update = 0; play.Session.Mode is not PlayingMode; update++)
        {
            if (update == 600)
                throw new CheckFailedException("The station's message was not put away in 600 updates.");
            if (update % 20 < 10)
                play.Step(GameAction.Jump);
            else
                play.Step();
        }

        play.Session.Sounds.TakeAccepted();
        int? sounded = null, drawn = null;
        for (int update = 0; update < 30 && drawn is null; update++)
        {
            play.Step();
            if (sounded is null && play.Session.Sounds.TakeAccepted().Any(sound => sound.Sound == "enemy_station_disengaged"))
                sounded = update;
            if (right.Picture == drawnIn)
                drawn = update;
            else
                Expect.Equal(out_, right.Picture, "the right arm until it draws in");
        }

        Expect.True(sounded is not null && drawn is not null, "the arm sounds and draws in again");
        Expect.Equal(6, drawn!.Value - sounded!.Value, "the updates from the arm's sound to its drawing in");
        Expect.Equal(drawnIn, left.Picture, "the left arm to the end");
    }

    /// <summary>The cells of a room that a station stands in are of the kinds given, show the clear picture, are seen by the X-ray scope as they are shown, and are lit as no rock where nothing but the station is drawn.</summary>
    /// <param name="room">The room.</param>
    /// <param name="station">What the station is called in a failure.</param>
    /// <param name="firstColumn">The column of the first letter.</param>
    /// <param name="firstRow">The row of the first letter.</param>
    /// <param name="cells">A letter to each cell: solid (#), a slope (/), open (o), or none of the station's (.).</param>
    private static void CellsAreItsOwn(Room room, string station, int firstColumn, int firstRow, string[] cells)
    {
        Terrain terrain = room.Terrain;
        TileDefinition[][] tiles = TerrainLayout.Read(room.Content, terrain.LayoutFile).Tiles;
        for (int down = 0; down < cells.Length; down++)
        {
            for (int across = 0; across < cells[down].Length; across++)
            {
                if (cells[down][across] == '.')
                    continue;
                (int column, int row) = (firstColumn + across, firstRow + down);
                string cell = $"column {column}, row {row}, of the {station}";
                Expect.Equal(cells[down][across] switch { '#' => TileKind.Solid, 'o' => TileKind.Empty, _ => TileKind.Slope }, tiles[row][column].Kind, cell);
                Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), cell);
                Expect.True(terrain.PictureSeenAt(row, column) is null, $"{cell} is seen as it is shown");
                if (cells[down][across] == '#')
                    Expect.True(terrain.BlocksLight(row, column) && !terrain.CastsShadow(row, column), $"{cell} stops light and is lit as no rock");
            }
        }
    }
}
