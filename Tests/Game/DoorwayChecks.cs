using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the doorways, the tubes doors' caps sit in, each one thing with one picture turned the way it faces (#5504).</summary>
public sealed class DoorwayChecks
{
    /// <summary>What the definition of every doorway is called, its folder before it: which way it faces ends it.</summary>
    private static readonly string[] Definitions = ["objects/doorway_", "objects/tunnel_doorway_"];

    /// <summary>
    /// A doorway is one picture for every set of graphics but Crocomire's, whose colours are its own, shown turned the way it
    /// faces, all of it in front of what stands in the room, over eight open cells that show nothing of their own and that the
    /// X-ray scope sees as they are shown; and a door's passage draws it again where it stands.
    /// </summary>
    [Check]
    public void ADoorwayIsOnePictureTurnedTheWayItFaces()
    {
        string[] upright = ["oo", "oo", "oo", "oo"], flat = ["oooo", "oooo"];
        (string Room, string Entry, string Thing, int Column, int Row, string[] Cells, PictureTurn Turn, string Picture)[] doorways =
        [
            ("brinstar/below_spazer", "ToWestTunnel", "Doorway", 30, 6, upright, PictureTurn.None, "doorway/plain/doorway"),
            ("brinstar/below_spazer", "ToWestTunnel", "Doorway3", 0, 22, upright, PictureTurn.FlipX, "doorway/plain/doorway"),
            ("tourian/metroids4", "ToMetroids3", "Doorway2", 6, 30, flat, PictureTurn.SwapAxes, "doorway/plain/doorway"),
            ("tourian/blue_hopper", "ToMetroids4", "Doorway", 22, 2, flat, PictureTurn.SwapAxes | PictureTurn.FlipY, "doorway/plain/doorway"),
            ("norfair/crocomire", "ToPostCrocomireFarming", "Doorway", 0, 6, upright, PictureTurn.FlipX, "doorway/crocomire/doorway"),
            ("maridia/west_tunnel", "ToBelowSpazer", "Doorway", 14, 6, upright, PictureTurn.None, "tunnel_doorway/sandless_maridia/tunnel_doorway"),
            ("maridia/east_tunnel", "ToCrabHole", "Doorway3", 0, 22, upright, PictureTurn.FlipX, "tunnel_doorway/sandless_maridia/tunnel_doorway"),
        ];
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        foreach ((string path, string entry, string thing, int column, int row, string[] cells, PictureTurn turn, string picture) in doorways)
        {
            Room room = play.Enter($"rooms/{path}.room", entry);
            play.Run(1);
            string where = $"{thing} of {path}";
            ActorVisual visual = FixtureChecks.StandsOver(room, thing, column, row, cells, RoomDepth.MidGround, inFront: true, turn);
            Expect.Equal($"objects/{picture}.png", room.Content.Named(visual.Picture), where);
            for (int y = row; y < row + cells.Length; y++)
            {
                for (int x = column; x < column + cells[0].Length; x++)
                    Expect.True(room.Terrain.PictureSeenAt(y, x) is null, $"column {x}, row {y}, of {where} is seen as it is shown");
            }

            LitFixtures.Shown drawn = LitFixtures.ShownIn(room).Single(shown => ReferenceEquals(shown.Picture, visual.ShownPicture)
                && shown.Placed * shown.Corner == new Vector2(column * 16, row * 16));
            Expect.True(drawn.Front is not null, $"{where} shows over the black of the screen left");
        }
    }

    /// <summary>
    /// Every doorway a room places stands over eight open cells a layout of the room leaves to it, and every door's cap whose
    /// cells a layout leaves to a thing stands in a doorway: none is missing, and none stands where its room's tiles draw something.
    /// It stands before the caps in its room, whose pictures are drawn over it, and the way out it names is one of the room's.
    /// </summary>
    [Check]
    public void EveryDoorwayStandsWhereItsRoomsLayoutLeavesIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        GameDefinition game = ProjectDefinition.Loaded;
        var wrong = new List<string>();
        int doorways = 0;
        foreach (string path in game.RoomsIn(content))
        {
            Room room = game.CreateRoom(path, content);
            string[] files = [.. room.Versions.Select(version => version.LayoutFile).Append(room.GetChildren().OfType<Terrain>().Single().LayoutFile).Where(file => file.Length > 0).Distinct()];
            TileDefinition[][][] layouts = [.. files.Select(file => TerrainLayout.Read(content, file).Tiles)];
            var covered = new HashSet<Vector2I>();
            foreach (Fixture doorway in room.GetChildren().OfType<Fixture>().Where(thing => Definitions.Any(called => thing.DataFile.StartsWith(called, StringComparison.Ordinal))))
            {
                doorways++;
                List<Vector2I> cells = CellsOf(doorway);
                covered.UnionWith(cells);
                if (!layouts.Any(tiles => cells.All(cell => IsLeft(tiles, cell))))
                    wrong.Add($"{path} {doorway.Name} stands where no layout leaves it");
                if (doorway.DoorwayOf.Length > 0 && !room.GetChildren().OfType<RoomExit>().Any(exit => exit.Name.ToString() == doorway.DoorwayOf))
                    wrong.Add($"{path} {doorway.Name} is of no way out of the room");
                if (room.GetChildren().OfType<Barrier>().Any(cap => cap.GetIndex() < doorway.GetIndex()))
                    wrong.Add($"{path} {doorway.Name} stands after a cap");
            }

            foreach (Barrier cap in room.GetChildren().OfType<Barrier>().Where(cap => cap.DataFile.StartsWith("objects/door_cap_", StringComparison.Ordinal)))
            {
                Vector2I corner = CellAt(((Node2D)cap).Position);
                if (layouts.Any(tiles => IsLeft(tiles, corner)) && !covered.Contains(corner))
                    wrong.Add($"{path} {cap.Name} stands in no doorway");
            }

            room.Free();
        }

        Expect.Equal("", string.Join("\n", wrong));
        Expect.Equal(533, doorways);

        static bool IsLeft(TileDefinition[][] tiles, Vector2I cell) =>
            cell.Y < tiles.Length && cell.X < tiles[cell.Y].Length && tiles[cell.Y][cell.X] is { Kind: TileKind.Empty, Picture: "tiles/clear.png" };
    }

    /// <summary>The doorway of Phantoon's room is there until the door drawn for his fight takes its place, and again once that is gone.</summary>
    [Check]
    public void PhantoonsDoorwayGivesWayToTheDoorOfHisFight()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/wrecked_ship/phantoon.room", "ToBasement");
        Fixture doorway = room.GetNode<Fixture>("Doorway"), fight = room.GetNode<Fixture>("FightDoor");
        Shows(true, "before the fight");
        room.Terrain.ApplyPatch("fight_door_held");
        Shows(true, "while its top block is held");
        Expect.Equal("tiles/clear.png", room.Terrain.PictureShownAt(6, 0), "the block held shows nothing of its own");
        room.Terrain.ApplyPatch("fight_door");
        Shows(false, "in the fight");
        room.Terrain.RevertPatch("fight_door");
        Shows(true, "after it");

        void Shows(bool shown, string when)
        {
            doorway._Process(0);
            fight._Process(0);
            Expect.Equal(shown, doorway.Visible, $"the doorway {when}");
            Expect.Equal(!shown, fight.Visible, $"the fight's door {when}");
        }
    }

    /// <summary>
    /// Where the world's layout leads a way out nowhere, the doorway goes with the cap and the exit as the room walls it up. A
    /// way up or down whose exit lies past its tube is walled up there, and its cap and doorway stand on, as they did as tiles.
    /// </summary>
    [Check]
    public void ADoorwayWalledUpGoesWithItsCap()
    {
        using (Glitches.GlitchPlay across = Walled("rooms/brinstar/below_spazer.room", "ToSpazer", 256, 100))
        {
            Terrain terrain = across.Room.Terrain;
            Expect.True(across.Room.GetNodeOrNull("Doorway") is null && across.Room.GetNodeOrNull("GreenCap") is null, "the doorway and its cap are gone");
            Expect.True(across.Room.GetNodeOrNull("Doorway2") is Fixture, "the other doorway stands");
            for (int row = 6; row < 10; row++)
            {
                Expect.Equal("", terrain.PictureShownAt(row, 30), $"row {row} where the cap was");
                Expect.Equal(terrain.PictureShownAt(5, 31), terrain.PictureShownAt(row, 31), $"row {row} of the wall");
            }
        }

        using Glitches.GlitchPlay up = Walled("rooms/tourian/blue_hopper.room", "ToMetroids4", 256, 100);
        Expect.True(up.Room.GetNodeOrNull("ToMetroids4") is null, "the way up is walled up");
        Expect.True(up.Room.GetNodeOrNull("Doorway") is Fixture && up.Room.GetNodeOrNull("BlueCap") is Barrier, "its doorway and cap stand on");

        static Glitches.GlitchPlay Walled(string room, string exit, int x, int y)
        {
            var play = new Glitches.GlitchPlay(room, PixelPosition.FromWhole(x, y), Facing.Right);
            WorldIndex index = play.Session.WorldIndex;
            var walled = new ExitRef(room, exit);
            ExitRef beyond = index.Exit(walled).LeadsTo ?? throw new CheckFailedException($"{walled} leads nowhere as authored.");
            var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads) { [walled] = null, [beyond] = null };
            play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>()));
            play.Restart(PixelPosition.FromWhole(x, y), Facing.Right);
            return play;
        }
    }

    /// <summary>The cells a doorway in no room that is set up covers: two by four of them, turned about its place as its picture is.</summary>
    /// <param name="doorway">The doorway.</param>
    private static List<Vector2I> CellsOf(Fixture doorway)
    {
        Rect2I about = PictureTurns.About(doorway.GetNode<ActorVisual>("Visual").Turned, new Rect2I(0, 0, 32, 64));
        Vector2I first = CellAt(((Node2D)doorway).Position + about.Position);
        return [.. Enumerable.Range(0, about.Size.X / 16 * (about.Size.Y / 16)).Select(cell => first + new Vector2I(cell % (about.Size.X / 16), cell / (about.Size.X / 16)))];
    }

    /// <summary>The column and row of the cell whose corner lies at <paramref name="place"/>, in the room's pixels.</summary>
    /// <param name="place">The place.</param>
    private static Vector2I CellAt(Vector2 place) => new(Mathf.RoundToInt(place.X) / 16, Mathf.RoundToInt(place.Y) / 16);
}
