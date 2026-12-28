using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Game.Objects;

namespace Game.Tests.Glitches;

/// <summary>Checks of the Glass Tunnel's tube: of the one picture it is while it is whole, and of the mouths of the pipe at its ends, whole and torn (#5578), of how it takes hold of Samus and breaks (#4595), of the shards it breaks into (#5513), and of those its crack flies apart in (#5501).</summary>
public sealed class GlassTubeChecks
{
    /// <summary>
    /// A run set off by the press that cracks the tube is held as it was on that update, its picture standing still
    /// until the tube lets her go, as the cartridge's stationary lock animates nothing: she was left running in place
    /// while it burst (#4595).
    /// </summary>
    [Check]
    public void ARunTheTubeTakesHoldOfStandsStillWhileItBursts()
    {
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right);
        BlastTheTube(play);
        Samus samus = play.Samus;
        Expect.False(samus.State is HeldState, "the tube holds her before she acts");

        play.Step(GameAction.Right);
        Expect.True(samus.State is HeldState { Was: RunningState }, $"the press that cracks the tube holds her running (she is in {samus.State.GetType().Name})");

        ActorVisual picture = samus.GetNode<ActorVisual>("Visual/Picture");
        string held = picture.Picture;
        for (int update = 0; update < 400 && samus.State is HeldState; update++)
        {
            play.Step(GameAction.Right);
            if (samus.State is HeldState)
                Expect.Equal(held, picture.Picture);
        }

        Expect.False(samus.State is HeldState, "the tube lets her go");
    }

    /// <summary>
    /// The tube's glass is one picture, behind Samus and in front of her, over cells that show nothing of their own, solid above
    /// and below her and open between, and that light passes; the mouths of the pipe at its ends are one picture, mirrored on
    /// the right, over cells that stop it where they are solid. All of it is shown as the crack spreads, and is gone on the update
    /// the room's change opens the tube, when the torn mouths are shown (#5578).
    /// </summary>
    [Check]
    public void TheTubesGlassIsOnePictureUntilTheUpdateItBursts()
    {
        const string glass = "objects/glass_tube/sandless_maridia/glass_tube.png";
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right);
        BlastTheTube(play);
        Terrain terrain = play.Room.Terrain;
        GlassTube tube = play.Room.GetChildren().OfType<GlassTube>().Single();
        ActorVisual visual = tube.GetNode<ActorVisual>("Visual");
        Expect.Equal(glass, play.Room.Content.Named(visual.Picture));
        Expect.Equal(RoomDepth.MidGround, visual.ZIndex);
        Expect.True(visual.GoesOnPastLeft && visual.GoesOnPastRight, "the glass is lit about no outline where the pipe goes on from it");
        Expect.True(visual.HasFront, "part of it is drawn in front of what stands in the room");
        Expect.Equal(PixelPosition.FromWhole(32, 336), tube.Position);
        Expect.Equal(new Godot.Vector2I(16, 0), visual.ShownOffset);
        Expect.Equal(new Godot.Vector2(160, 96), visual.ShownPicture!.GetSize());
        for (int row = 21; row < 27; row++)
        {
            bool solid = row is 21 or 26;
            for (int column = 3; column < 13; column++)
            {
                string cell = $"column {column}, row {row}";
                Expect.Equal("tiles/clear_glass.png", terrain.PictureShownAt(row, column), cell);
                Expect.Equal(solid, terrain.IsSolidIn(new PixelRect(column * 16, row * 16, 16, 16), Engine.Collision.SlopeTreatment.Ignore), cell);
                Expect.False(terrain.BlocksLight(row, column), $"{cell} lets light through");
            }

            foreach (int column in new[] { 2, 13 })
                Expect.Equal(solid, terrain.BlocksLight(row, column), $"column {column}, row {row}, of the pipe's mouth, stops light");
        }

        string[] mouth = ["#", "o", "o", "o", "o", "#"];
        Shows(play.Room, "TubeMouth", 2, mouth, "tube_mouth", PictureTurn.None);
        Shows(play.Room, "TubeMouthMirrored", 13, mouth, "tube_mouth", PictureTurn.FlipX);
        ExpectMouths(play.Room, torn: false);

        play.Step(GameAction.Right);
        for (int update = 0; update < 400 && !terrain.IsPatchApplied("tube_open"); update++)
        {
            Expect.Equal(glass, play.Room.Content.Named(visual.Picture), $"{update} updates into the crack");
            ExpectMouths(play.Room, torn: false);
            play.Step();
        }

        Expect.True(terrain.IsPatchApplied("tube_open"), "the tube is open");
        Expect.Equal("", visual.Picture);
        Expect.Equal("", terrain.PictureShownAt(21, 5));
        ExpectMouths(play.Room, torn: true);
        ExpectTornCells(terrain);
    }

    /// <summary>
    /// In a room entered with the tube broken already, the mouths of the pipe are the torn ones, one picture, mirrored on the
    /// right, over cells that keep their kinds and show nothing of their own (#5578).
    /// </summary>
    [Check]
    public void TheMouthsOfTheTubesPipeAreTornInARoomEnteredWithItBroken()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is PlayingMode);
        play.Session.Progress.Record(StoryEvents.MaridiaTubeBroken);
        Room room = play.Enter(TubeRoom, "ToWestTunnel");
        play.Run(1);
        ExpectMouths(room, torn: true);
        Shows(room, "TornTubeMouth", 2, ["#.", "o.", "o.", "o.", "o.", "##"], "torn_tube_mouth", PictureTurn.None);
        Shows(room, "TornTubeMouthMirrored", 12, [".#", ".o", ".o", ".o", ".o", "##"], "torn_tube_mouth", PictureTurn.FlipX);
        ExpectTornCells(room.Terrain);
    }

    /// <summary>Holds a mouth of the tube's pipe to its picture and to where the cartridge's blocks drew it (<see cref="FixtureChecks.StandsOver"/>).</summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="thing">What the room calls it.</param>
    /// <param name="column">The first column of its cells, from the room's row 21 down.</param>
    /// <param name="cells">Its cells, a row of letters each.</param>
    /// <param name="picture">What its picture is called.</param>
    /// <param name="turn">How it shows the picture turned.</param>
    private static void Shows(Room room, string thing, int column, string[] cells, string picture, PictureTurn turn)
    {
        ActorVisual visual = FixtureChecks.StandsOver(room, thing, column, 21, cells, RoomDepth.MidGround, inFront: true, turn);
        Expect.Equal($"objects/{picture}/sandless_maridia/{picture}.png", room.Content.Named(visual.Picture), thing);
        Expect.False(visual.LitAsOneBody, $"{thing}, drawn in front of Samus, takes the light of her visor from inside the pipe");
        // The pipe goes on from both sides of a whole mouth; a torn one ends in the open on the side the glass stood.
        bool torn = picture.StartsWith("torn", StringComparison.Ordinal), mirrored = turn == PictureTurn.FlipX;
        Expect.Equal(!torn || !mirrored, visual.GoesOnPastLeft, $"{thing} is lit about no outline on its left where the pipe goes on from it");
        Expect.Equal(!torn || mirrored, visual.GoesOnPastRight, $"{thing} is lit about no outline on its right where the pipe goes on from it");
    }

    /// <summary>Holds the mouths of the tube's pipe to being shown whole, or torn, and never both.</summary>
    /// <param name="room">The tube's room.</param>
    /// <param name="torn">Whether the torn ones are to be shown.</param>
    private static void ExpectMouths(Room room, bool torn)
    {
        foreach ((string thing, bool shown) in new[] { ("TubeMouth", !torn), ("TubeMouthMirrored", !torn), ("TornTubeMouth", torn), ("TornTubeMouthMirrored", torn) })
        {
            Fixture mouth = room.GetNode<Fixture>(thing);
            mouth._Process(0);
            Expect.Equal(shown, mouth.Visible, $"whether {thing} is shown");
        }
    }

    /// <summary>
    /// Holds the cells of the torn mouths to showing nothing of their own, to the X-ray scope as well, and to stopping light where
    /// they are solid: at the top and the bottom, and under the strip of the tube's floor left at the bottom.
    /// </summary>
    /// <param name="terrain">The terrain of the tube's room, the tube broken.</param>
    private static void ExpectTornCells(Terrain terrain)
    {
        foreach ((int column, int row) in Enumerable.Range(21, 6).SelectMany(row => new[] { (2, row), (13, row) }).Concat([(3, 26), (12, 26)]))
        {
            string cell = $"column {column}, row {row}";
            Expect.Equal("tiles/clear.png", terrain.PictureShownAt(row, column), cell);
            Expect.True(terrain.PictureSeenAt(row, column) is null, $"{cell} is seen as it is shown");
            Expect.Equal(row is 21 or 26, terrain.BlocksLight(row, column), $"{cell} stops light");
        }
    }

    /// <summary>
    /// On the first update after the burst each of the ten shards shows one picture, and nine of them the same picture again
    /// mirrored, on the pixels the cartridge's own mirror images are drawn on: across the middle of the room's column 128
    /// for eight, and across that column's left edge for the last; the ninth is shown at its own column alone. The sixth shows
    /// the fifth's picture flipped top for bottom, two rows higher from its own place; no other two show one picture (#5513).
    /// </summary>
    [Check]
    public void AShardsMirrorImageIsItsOwnPictureMirroredWhereTheCartridgeDrawsIt()
    {
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right);
        BlastTheTube(play);
        GlassTube tube = play.Room.GetChildren().OfType<GlassTube>().Single();
        play.Step(GameAction.Right);
        for (int update = 0; update < 400 && !tube.ShardVisuals.Any(); update++)
            play.Step();
        play.Step();

        // Each shard's own visual and then its mirror image's; what a pixel's column and its mirror image's come to together.
        ActorVisual[] visuals = [.. tube.ShardVisuals];
        int?[] columns = [256, 256, 256, 256, 256, 256, 256, 256, null, 255];
        Expect.Equal(columns.Length * 2, visuals.Length);
        for (int shard = 0; shard < columns.Length; shard++)
        {
            ActorVisual own = visuals[shard * 2], mirror = visuals[shard * 2 + 1];
            Expect.True(own.Visible, $"shard {shard + 1} is shown");
            Expect.False(own.ShownMirrored, $"shard {shard + 1} is shown as it is drawn");
            Expect.Equal(columns[shard] is not null, mirror.Visible, $"shard {shard + 1}'s mirror image is shown");
            if (columns[shard] is not { } together)
                continue;
            Expect.Equal(own.Picture, mirror.Picture);
            Expect.True(mirror.ShownMirrored, $"shard {shard + 1}'s mirror image is its picture mirrored");
            // The first column of its picture, and the last of its mirror image's, which shows the same pixels.
            int first = tube.Position.X.Whole + (int)own.Position.X + own.ShownOffset.X;
            int last = tube.Position.X.Whole + (int)mirror.Position.X - mirror.ShownOffset.X - 1;
            Expect.Equal(together, first + last);
            Expect.Equal(own.Position.Y, mirror.Position.Y);
            Expect.Equal(own.ShownName, mirror.ShownName);
            Expect.Equal(own.ShownOffset, mirror.ShownOffset);
        }

        ActorVisual fifth = visuals[8], sixth = visuals[10];
        Expect.Equal(9, visuals.Where((_, visual) => visual % 2 == 0).Select(own => own.Picture).Distinct().Count());
        Expect.Equal(fifth.Picture, sixth.Picture);
        Expect.True(fifth.ShownName != sixth.ShownName, "the sixth shard is drawn turned, the fifth as the picture is");
        Expect.Equal(new Godot.Vector2I(-14, -6), fifth.ShownOffset);
        Expect.Equal(new Godot.Vector2I(-14, -8), sixth.ShownOffset);
    }

    /// <summary>
    /// The six shards the crack flies apart in show nothing while it spreads, for 48 updates; then they are shown and hidden by
    /// turns for 33, and fall. Each is one sprite where the cartridge's pictures have it: on the first of those updates, and on
    /// the first of the fall. The three to the right are those to the left mirrored (#5501).
    /// </summary>
    [Check]
    public void TheShardsTheCrackFliesApartInAreSpritesMovedWhereTheCartridgeDrawsThem()
    {
        using var play = new GlitchPlay(TubeRoom, PixelPosition.FromWhole(128, 0), Facing.Right);
        BlastTheTube(play);
        play.Step(GameAction.Right);
        Effect[] shards = [.. play.Room.GetChildren().OfType<Effect>().Where(effect => effect.LookName.StartsWith("flying_shard_", StringComparison.Ordinal))];
        ActorVisual[] visuals = [.. shards.Select(shard => EntityNode.ChildrenOf<ActorVisual>(shard).Single())];
        Expect.Equal("flying_shard_upper_left flying_shard_middle_left flying_shard_lower_left flying_shard_upper_right flying_shard_middle_right flying_shard_lower_right",
            string.Join(" ", shards.Select(shard => shard.LookName)));
        Expect.Equal("False False False True True True", string.Join(" ", visuals.Select(visual => visual.ShownMirrored)));
        for (int update = 1; update < 48; update++)
        {
            Expect.True(visuals.All(visual => visual.Picture.Length == 0), $"update {update}: nothing of them is shown as the crack spreads");
            play.Step();
        }

        // Where the middle of each lies from the crack, which starts at 128, 384 in the room.
        void ExpectShownAt(string when, params (double X, double Y)[] middles)
        {
            for (int shard = 0; shard < shards.Length; shard++)
            {
                Expect.Equal(visuals[shard % 3].Picture, visuals[shard].Picture);
                Expect.True(visuals[shard].Picture.Length > 0, $"{when}: {shards[shard].LookName} is shown");
                (double x, double y) = shards[shard].ShownMiddle;
                Expect.Equal((128 + middles[shard].X, 384 + middles[shard].Y), (x, y), $"{when}: the middle of {shards[shard].LookName}");
            }
        }

        play.Step();
        ExpectShownAt("as they burst out", (-20.5, -17), (-33, 1), (-23.5, 16), (21.5, -17), (34, 1), (24.5, 16));
        for (int update = 1; update < 33; update++)
        {
            play.Step();
            Expect.True(visuals.All(visual => visual.Picture.Length == 0 == (update % 2 == 1)), $"{update} updates on they are shown and hidden by turns");
        }

        play.Step();
        ExpectShownAt("as they start to fall", (-66.5, -36), (-105, 4), (-80.5, 56), (65.5, -38), (106, 8), (74.5, 48));
    }

    /// <summary>The room of the tube.</summary>
    private const string TubeRoom = "rooms/maridia/glass_tunnel.room";

    /// <summary>
    /// Stands Samus in the tube, with no enemy in the room, and has a Power Bomb she laid there go off: the tube cracks at the
    /// next thing she does.
    /// </summary>
    /// <param name="play">The game, begun in <see cref="TubeRoom"/>, which is started again there.</param>
    private static void BlastTheTube(GlitchPlay play)
    {
        play.Restart(PixelPosition.FromWhole(128, play.RestingY(128, 22)), Facing.Right);
        foreach (Enemy enemy in play.Room.Enemies.ToList())
            play.Room.Remove(enemy);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.MorphBall);
        samus.Inventory.SetCapacity(Amounts.PowerBombs, 5);
        samus.Inventory.Fill(Amounts.PowerBombs);
        play.Step();
        PowerBomb bomb = Captures.LayPowerBomb(samus, samus.Position);
        for (int update = 0; update < 400 && play.Room.Projectiles.Contains(bomb); update++)
            play.Step();
        Expect.False(play.Room.Projectiles.Contains(bomb), "the blast is over");
    }
}
