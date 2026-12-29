using Engine.Shared;
using Engine.Tests;
using Game.Enemies;

namespace Game.Tests.Mods.Redux;

/// <summary>Super Metroid Redux's Ridley aboard Ceres, who takes three times the cartridge's hits, given in his data.</summary>
public sealed class ReduxCeresRidleyChecks
{
    /// <summary>
    /// He takes three times the hits he takes with the game alone (#5394), itself three times the cartridge's; under TAS
    /// SYNC, which sets the mod aside, the cartridge's.
    /// </summary>
    [Check]
    public void HeTakesThreeTimesTheHitsUnderReduxAndTheCartridgesUnderTasSync()
    {
        Expect.Equal(900, Hits(tasSync: false));
        Expect.Equal(100, Hits(tasSync: true));

        static int Hits(bool tasSync)
        {
            using var play = new GlitchPlay("rooms/ceres/ceres_ridley.room", PixelPosition.FromWhole(60, 171), Facing.Right,
                projectMods: [new ProjectMod("redux")], tasSync: tasSync);
            return play.Room.Enemies.OfType<CeresRidley>().Single().HitsToEndFight;
        }
    }
}
