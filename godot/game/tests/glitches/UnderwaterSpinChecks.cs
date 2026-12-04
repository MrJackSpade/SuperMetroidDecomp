using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>Checks of what a spin wholly under a liquid asks to be heard.</summary>
public sealed class UnderwaterSpinChecks
{
    /// <summary>
    /// A spin jump wholly under water without the gravity suit asks for the underwater spin's sound on the updates the
    /// cartridge asks for it, as the spin's frames 0 and 8 end (#3780). The updates are the original CPU's: a room of
    /// water from row 8, Samus standing at 64,235 facing right, right held from update 5 and the jump from update 8,
    /// with nothing equipped and with the space jump and screw attack, which a spin under water does not take up. Both
    /// ask on updates 15, 59 and 103.
    /// </summary>
    [Check]
    public void ASpinUnderWaterAsksForItsSoundWhenTheCartridgesDoes()
    {
        int[] cartridge = [15, 59, 103];
        foreach (bool equipped in new[] { false, true })
        {
            var rows = new string[32];
            for (int row = 0; row < 32; row++)
            {
                rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column =>
                    row is 0 or 16 || (row < 16 && column is 0 or 15) ? '#' : '.'));
            }

            var room = new GlitchRoom("underwater_spin", rows) { Liquid = ("liquids/water.json", 8) };
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(64, 235), Facing.Right);
            if (equipped)
            {
                play.Samus.Inventory.Grant(Equipment.SpaceJump);
                play.Samus.Inventory.Grant(Equipment.ScrewAttack);
            }

            play.Session.Sounds.TakeAccepted();
            var heard = new List<int>();
            for (int update = 0; update < 110; update++)
            {
                var held = new List<GameAction>();
                if (update >= 5)
                    held.Add(GameAction.Right);
                if (update >= 8)
                    held.Add(GameAction.Jump);
                play.Step([.. held]);
                if (play.Session.Sounds.TakeAccepted().Any(sound => sound.Sound == Sounds.UnderwaterSpinJump))
                    heard.Add(update);
            }

            Expect.Equal(string.Join(",", cartridge), string.Join(",", heard), $"equipped {equipped}: the updates the underwater spin's sound is asked on");
        }
    }
}
