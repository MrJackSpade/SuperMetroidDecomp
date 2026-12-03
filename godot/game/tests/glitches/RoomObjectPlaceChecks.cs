using Engine.Actors;
using Engine.Shared;
using Engine.Tests;

namespace Game.Tests.Glitches;

/// <summary>
/// The places the room's objects share (#4108), which fill under G-Mode: what the speedrun wiki says players see
/// (https://wiki.supermetroid.run/G-Mode) and Classic's G-Mode pool checks (<c>VerifyGModeDefaultBlockCollision</c>).
/// </summary>
public sealed class RoomObjectPlaceChecks
{
    /// <summary>
    /// Samus falls from rest onto a block of one kind laid on row 10 of column 8, a floor along row 14 below it. With
    /// places free she lands on every kind (a crumble then gives way under her). With every place held by something
    /// else, crumble, Speed Booster and bomb blocks are as air, "only if they haven't been stepped on before", and she
    /// falls through to the floor; a shot block "always acts solid" and holds her. Classic's default collision with a
    /// full pool (#4108), and the wiki's.
    /// </summary>
    [Check]
    public void BlocksHeldByRoomObjectsAreAirWithEveryPlaceHeld()
    {
        var kinds = new (string Block, bool AirWhenFull)[]
        {
            ("special_respawning_crumble1x1", true),
            ("special_permanent_speed_block", true),
            ("bomb_block_respawning_break1x1", true),
            ("shot_block_respawning_break1x1", false),
        };
        using var assets = new GlitchAssets();
        var failures = new List<string>();
        foreach ((string block, bool airWhenFull) in kinds)
        {
            var tiles = new Dictionary<char, Dictionary<string, object>> { ['B'] = new() { ["kind"] = "block", ["block"] = $"blocks/{block}.json" } };
            string[] rows = [.. Enumerable.Range(0, 16).Select(row => string.Concat(Enumerable.Range(0, 16).Select(column =>
                row == 10 && column == 8 ? 'B' : row >= 14 || column is 0 or 15 ? '#' : '.')))];
            var room = new GlitchRoom("room_object_places", rows) { Tiles = tiles };
            foreach (bool full in new[] { false, true })
            {
                using var play = new GlitchPlay(room, PixelPosition.FromWhole(136, 96), Facing.Right, assets: assets);
                Samus samus = play.Samus;
                if (full)
                {
                    for (int place = 0; place < play.Room.ObjectPlaces.Count; place++)
                        Expect.True(play.Room.ObjectPlaces.TakeFor(new object()), "a place is free to take");
                }

                // Whether she ever stood on the block: a crumble she stands on gives way under her a moment later.
                bool onBlock = false;
                for (int update = 0; update < 60; update++)
                {
                    play.Step();
                    onBlock |= samus.IsOnGround && samus.Position.Y.Whole < 160;
                }

                bool expected = !(full && airWhenFull);
                if (onBlock != expected)
                    failures.Add($"{block} with the pool {(full ? "full" : "free")}: {(onBlock ? "stood on it" : "fell through")}, at y {samus.Position.Y.Whole} at the end");
            }
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }
}
