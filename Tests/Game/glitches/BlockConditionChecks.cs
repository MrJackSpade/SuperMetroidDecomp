using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>Checks of the condition on a broken block (#5355).</summary>
public sealed class BlockConditionChecks
{
    /// <summary>
    /// A condition on the block at a place is false while the block stands and true once it is broken: the Early Supers
    /// Room's top is revealed as the block that opens the way to it breaks (#5355).
    /// </summary>
    [Check]
    public void ABlockBrokenIsTrueOnceTheBlockIsBroken()
    {
        var room = new GlitchRoom("block_condition", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            < 12 => new string('.', 32),
            12 => new string('r', 10) + "SSS" + new string('r', 19),
            _ => new string('r', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = "tiles/shared/black_behind.png" },
                ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_permanent_break1x1.json" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        var broken = new Condition { Kind = ConditionKind.BlockBroken, About = "168,196" };
        var rock = new Condition { Kind = ConditionKind.BlockBroken, About = "40,196" };
        Expect.True(!broken.IsTrue(play.Room), "the block is broken before it is shot");

        play.Room.Terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("beam")), new PixelRect(10 * 16, 12 * 16, 48, 16));
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.True(broken.IsTrue(play.Room), "the block shot is not broken");
        Expect.True(!rock.IsTrue(play.Room), "the rock beside it is broken");
    }

    /// <summary>
    /// Bat Cave's way up is hidden as Samus comes in below it, until either of the shot blocks across it breaks, and not at all as
    /// she comes in above by the Speed Booster's hall.
    /// </summary>
    [Check]
    public void BatCavesWayUpIsHiddenUntilEitherBlockAcrossItBreaks()
    {
        foreach ((string entry, PixelRect? shot, bool hidden, bool after) in new (string, PixelRect?, bool, bool)[]
        {
            ("ToBubbleMountain", null, true, true), ("ToBubbleMountain", new PixelRect(144, 300, 16, 8), true, false),
            ("ToBubbleMountain", new PixelRect(160, 160, 16, 8), true, false), ("ToSpeedBoosterHall", null, false, false),
        })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = play.Enter("rooms/norfair/bat_cave.room", entry);
            bool Hidden(string name) => !room.Session.Progress.Has($"bat_cave_hidden_{name}");
            play.Run(2);
            Expect.True(Hidden("top") == hidden && Hidden("shaft") == hidden, $"come in {entry}, hidden: {hidden}");
            if (shot is { } at)
                room.Terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("beam")), at);
            play.Run(30);
            Expect.True(Hidden("top") == after && Hidden("shaft") == after, $"come in {entry}, shot at {shot}, hidden after: {after}");
        }
    }
}
