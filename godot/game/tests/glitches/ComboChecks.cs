using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// When a charged beam lets loose its special attack as the cartridge's does, glitches included: Classic's technique
/// verifications, each against the original CPU's records its capture keeps.
/// </summary>
public sealed class ComboChecks
{
    /// <summary>
    /// Every one of the twelve combinations of the Wave, Ice, Spazer and Plasma beams with the Charge Beam, one or two
    /// Power Bombs selected, and the beam charged to one update short of full; then the attack held, held in a spin
    /// jump for 20 updates, let go and pressed again, or, after the attack, the ball's bombs laid every other update:
    /// her charge and her Power Bombs match the original CPU's on every update of 160, and her bombs out. Just one of
    /// the four beams lets its attack loose, spending a Power Bomb, as the charge comes full and is held; a spin holds
    /// the charge back: Classic's Charge Beam combo admission (#416, its native capture <c>combo-input-416.zip</c>).
    /// The probe's room had no floor and prescribed her pose; the check's has one at her feet, plays her spin from it,
    /// held where she stood as the probe's pose was, and stands her again at update 20 as the probe's script did; the view
    /// stands at the room's top, where the probe's stood; its bombs are compared until the first blast throws
    /// the ball, which the probe's, never moved, was not. Left out: the probe's forced selection of Power Bombs with
    /// none, which play never leaves selected, and its turn held for 20 updates, which no turn of play is.
    /// </summary>
    [Check]
    public void ComboAdmissionsMatchTheCartridge()
    {
        string[] lines = Lines("combo-input-416.zip", "combo-input-416-v3.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int chargeColumn, int pbColumn, int countColumn, int bombsColumn) =
            (Column("frame"), Column("charge"), Column("pb"), Column("count"), Column("bombs"));
        // She stands where the probe stood her, at 128, on a floor at her feet, and the view rests where the probe's
        // stood, at the room's top: an attack's lights turn and fall by the view's top as they did on the cartridge.
        PixelPosition stood = PixelPosition.FromWhole(128, 128);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = StandingFloor(stood);
        var room = new GlitchRoom("combo_input", [.. Enumerable.Range(0, 32).Select(row =>
            string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
        };
        (string Equipment, int Bit)[] beams = [(Equipment.WaveBeam, 1), (Equipment.IceBeam, 2), (Equipment.Spazer, 4), (Equipment.PlasmaBeam, 8)];
        int played = 0;
        using var assets = new GlitchAssets();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Beam: int.Parse(cells[0]), Ammo: int.Parse(cells[1]), Script: int.Parse(cells[2]))))
        {
            (int beam, int ammo, int script) = group.Key;
            if (ammo == 0 || script == 2)
                continue;
            using var play = new GlitchPlay(room, stood, Facing.Right, viewAt: (0, 0), assets: assets);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.ChargeBeam);
            samus.Inventory.Grant(Equipment.MorphBall);
            samus.Inventory.Grant(Equipment.Bombs);
            foreach ((string equipment, int bit) in beams)
            {
                if ((beam & bit) != 0)
                    samus.Inventory.Grant(equipment);
            }

            samus.Inventory.SetCapacity(Amounts.PowerBombs, ammo);
            samus.Inventory.Fill(Amounts.PowerBombs);
            string label = $"case {beam},{ammo},{script}";

            // Power Bombs chosen, then the beam charged to one update short of full.
            play.Step(Actions.ItemSelect);
            play.Step();
            Expect.Equal(Amounts.PowerBombs, samus.Selected, $"{label}: the item chosen");
            for (int update = 0; samus.Weapons.ChargedFor < 119; update++)
            {
                if (update == 200)
                    throw new CheckFailedException($"{label}: the beam did not charge.");
                play.Step(GameAction.Attack);
            }

            Expect.Equal(119, samus.Weapons.ChargedFor, $"{label}: the charge before the first update");
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[frameColumn]);
                if (script == 1 && frame == 0)
                {
                    samus.ChangeState(new SpinJumpingState(SpinJumpingState.Start.FromGround));
                    play.HoldAlready(GameAction.Attack, GameAction.Jump);
                }
                // The probe set the spin's pose and moved her not at all, nor its view: she is held where she stood.
                if (script == 1 && frame < 20)
                {
                    samus.Position = stood;
                    samus.Velocity = PixelVelocity.Zero;
                }

                if (script == 1 && frame == 20)
                {
                    samus.ChangeState(new StandingState());
                    samus.Position = stood;
                    samus.Velocity = PixelVelocity.Zero;
                }

                if (script == 4 && frame == 2)
                {
                    // The probe pressed shoot afresh on update 2 though it had held it through update 1, as no
                    // controller can: nothing counts as held as the update begins.
                    samus.ChangeState(new CrawlingState());
                    play.HoldAlready();
                }
                var held = new List<GameAction>();
                bool attack = script switch
                {
                    3 => frame >= 1,
                    4 => frame < 2 || frame % 2 == 0,
                    _ => true,
                };
                if (attack)
                    held.Add(GameAction.Attack);
                if (script == 4 && frame == 2)
                    held.Add(Actions.ItemCancel);

                // The jump held keeps her in the spin through its 20 updates, as the probe's pose was held.
                if (script == 1 && frame < 20)
                    held.Add(GameAction.Jump);
                play.Step([.. held]);

                // The probe ran none of her movement, so its ball lay still through its bombs' blasts; play's first
                // blast throws the ball, which lays no bombs while it is thrown: the case is compared until then.
                if (script == 4 && frame > 2 && samus.State is not CrawlingState)
                    break;

                // The cartridge's count of the charge stops once it is full; the game's counts every update held.
                int charge = Math.Min(samus.Weapons.ChargedFor, samus.SpecialAttackUpdates);
                // Her shots out besides her bombs, as the cartridge counts its projectiles: an attack's lights, a beam's shot.
                IReadOnlyList<Projectile> bombs = samus.Weapons.LiveOf(Arsenal.Bomb);
                int shots = play.Room.Projectiles.Count(projectile =>
                    projectile.Side == HitSide.Player && !bombs.Contains(projectile) && !play.Room.IsLeaving(projectile));
                string actual = $"{Hex(charge)},{Hex(samus.Inventory.Amount(Amounts.PowerBombs))},{Hex(shots)},{Hex(bombs.Count)}";
                string expected = $"{fields[chargeColumn]},{fields[pbColumn]},{fields[countColumn]},{fields[bombsColumn]}";
                if (actual != expected)
                {
                    throw new CheckFailedException($"{label} frame {frame}: charge,pb,shots,bombs expected {expected}, got {actual}, in {samus.State.GetType().Name} " +
                        $"at {samus.Position.X.Whole},{samus.Position.Y.Whole}, the view at {play.Session.Camera.Left},{play.Session.Camera.Top}.");
                }
            }

            played++;
        }

        Expect.Equal(12 * 2 * 3 + 4, played, "the cases played");
    }
}
