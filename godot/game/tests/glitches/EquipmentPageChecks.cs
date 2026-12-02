using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// What the pause screen's equipment page switches as the cartridge's does, glitches included: Classic's technique
/// verifications, each against what the cartridge was found to do.
/// </summary>
public sealed class EquipmentPageChecks
{
    /// <summary>
    /// With every beam had and the Spazer alone on, the selector on the boots: left and confirm pressed on one update
    /// take it to the Plasma Beam and switch that on by the boots' rules, leaving the Spazer on with it; left, then
    /// confirm on the next update, switch the Plasma Beam on by the beams' own rules, turning the Spazer off; left alone
    /// switches nothing. From each of the three boots, left and confirm together leave both on: Classic's simultaneous
    /// Spazer and Plasma selection (#395, the cartridge's beam words $C, $8 and $4). The first three cases have
    /// everything, the Hi-Jump Boots alone switched on of the rest; the last three the Bombs and the three boots, all
    /// on, as Classic's fixtures had. The check drives the pause screen as
    /// <see cref="MovementChecks.GravityJumpsMatchTheCartridge"/> does: angle up to the equipment page, right from the
    /// beams into the suits' column, down it into the boots, down the boots, and the case's presses.
    /// </summary>
    [Check]
    public void SpazerAndPlasmaSelectionMatchesTheCartridge()
    {
        GlitchRoom room = GlitchRoom.Open("equipment_page", 16, 16, (_, row) => row == 12);
        using var assets = new GlitchAssets();
        string[] beams = [Equipment.ChargeBeam, Equipment.IceBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam];
        string[] suits = [Equipment.VariaSuit, Equipment.GravitySuit, Equipment.MorphBall, Equipment.Bombs, Equipment.SpringBall, Equipment.ScrewAttack];
        string[] boots = [Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.SpeedBooster];
        for (int boot = 0; boot < 3; boot++)
        {
            // Right enters the suits at the Morph Ball; four presses down pass the Bombs, the Spring Ball and the Screw
            // Attack into the boots.
            var presses = new Dictionary<int, GameAction[]> { [200] = [GameAction.Right] };
            for (int step = 0; step < 4 + boot; step++)
                presses[202 + step * 2] = [GameAction.Down];
            presses[220] = [GameAction.Left, GameAction.Jump, GameAction.Confirm];
            string switched = PlayTheEquipmentPage(room, assets, presses, had: [.. beams, .. suits, .. boots], on: [Equipment.Spazer, Equipment.HiJumpBoots]);
            Expect.Equal("000C", switched, $"the beams switched on, left and confirm from boot {boot}");
        }

        // Right enters the suits at the Morph Ball, not had, and goes on down to the Bombs; one press down passes into
        // the boots.
        string[] items = [Equipment.Bombs, .. boots];
        (string Label, GameAction[] Left, GameAction[] Next, string Beams)[] scenarios =
        [
            ("left and confirm together", [GameAction.Left, GameAction.Jump, GameAction.Confirm], [], "000C"),
            ("left, then confirm", [GameAction.Left], [GameAction.Jump, GameAction.Confirm], "0008"),
            ("left alone", [GameAction.Left], [], "0004"),
        ];
        foreach ((string label, GameAction[] left, GameAction[] next, string expected) in scenarios)
        {
            var presses = new Dictionary<int, GameAction[]> { [200] = [GameAction.Right], [202] = [GameAction.Down], [210] = left, [211] = next };
            string switched = PlayTheEquipmentPage(room, assets, presses, had: [.. beams, .. items], on: [Equipment.Spazer, .. items]);
            Expect.Equal(expected, switched, $"the beams switched on, {label}");
        }
    }

    /// <summary>
    /// Pauses with <paramref name="had"/> had and of them <paramref name="on"/> alone switched on, turns to the equipment
    /// page and plays <paramref name="presses"/>, by the update of the page in use each is pressed on. Returns the beams
    /// switched on, as the cartridge's beam word writes them.
    /// </summary>
    private static string PlayTheEquipmentPage(GlitchRoom room, GlitchAssets assets, Dictionary<int, GameAction[]> presses, string[] had, string[] on)
    {
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, assets: assets);
        Samus samus = play.Samus;
        foreach (string equipment in had)
        {
            samus.Inventory.Grant(equipment);
            samus.Inventory.Switch(equipment, on.Contains(equipment));
        }

        play.Step(GameAction.Pause);
        int inUse = 0;
        for (int update = 0; inUse <= 240; update++)
        {
            if (update == 2000)
                throw new CheckFailedException("The pause screen did not come into use.");
            if (play.Session.Mode is not PauseScreen { Doing: PauseScreen.Phase.InUse })
            {
                play.Step();
                continue;
            }

            inUse++;
            play.Step(inUse <= 40 ? [Actions.AngleUp] : presses.TryGetValue(inUse, out GameAction[]? pressed) ? pressed : []);
        }

        (string Equipment, int Bit)[] bits =
            [(Equipment.WaveBeam, 1), (Equipment.IceBeam, 2), (Equipment.Spazer, 4), (Equipment.PlasmaBeam, 8), (Equipment.ChargeBeam, 0x1000)];
        return Hex(bits.Where(bit => samus.Inventory.IsOn(bit.Equipment)).Sum(bit => bit.Bit));
    }
}
