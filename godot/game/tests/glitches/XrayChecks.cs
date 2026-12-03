using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>Checks of what the X-ray scope shows of the room's blocks.</summary>
public sealed class XrayChecks
{
    /// <summary>
    /// A hidden block the scope's cone covers shows for what it is, and looks like plain terrain again once the cone
    /// has swung off it, while the scope is still held and the room still held by it, as the cartridge's scope shows
    /// only what its cone covers (#4063).
    /// </summary>
    [Check]
    public void ABlockTheScopeLeavesLooksPlainAgainWhileTheScopeIsHeld()
    {
        var rows = new string[32];
        for (int row = 0; row < 32; row++)
        {
            rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column =>
                row is 0 or 16 || (row < 16 && column is 0 or 15) ? '#'
                : row == 13 && column == 7 ? 'B'
                : '.'));
        }

        var room = new GlitchRoom("xray_reveal", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['B'] = new() { ["kind"] = "block", ["block"] = "blocks/bomb_block_respawning_break1x1.json" } },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(64, 235), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Select(Equipment.XrayScope);
        const int blockX = 7 * 16 + 8, blockY = 13 * 16 + 8;
        Expect.False(play.Room.Terrain.ShowsTileAt(blockX, blockY));

        // Held still, the cone opens until it covers the block ahead of her eyes.
        int steps = 0;
        while (!play.Room.Terrain.ShowsTileAt(blockX, blockY))
        {
            play.Step(Actions.Run);
            if (++steps > 120)
                throw new CheckFailedException("The scope's cone never showed the block ahead of her.");
        }

        // Swung all the way up, the cone leaves the block: it looks plain again with the scope still held.
        for (int update = 0; update < 120; update++)
            play.Step(Actions.Run, GameAction.Up);
        Expect.True(samus.State is XrayState);
        Expect.False(play.Room.Terrain.ShowsTileAt(blockX, blockY));
    }
}
