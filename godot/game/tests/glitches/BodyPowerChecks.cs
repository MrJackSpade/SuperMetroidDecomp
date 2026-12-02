using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// When her body strikes as the cartridge's does, glitches included: Classic's technique verifications, each against
/// the original CPU's records its capture keeps.
/// </summary>
public sealed class BodyPowerChecks
{
    /// <summary>What she is doing as her movement begins, as the capture's pose and animation frame name it.</summary>
    private enum Doing
    {
        /// <summary>A spin jump.</summary>
        Spin,

        /// <summary>The screw attack's spin.</summary>
        ScrewSpin,

        /// <summary>A wall jump's launch, before its spin.</summary>
        WallJumpLaunch,

        /// <summary>A wall jump gone into the plain spin or the space jump's.</summary>
        WallJumpSpin,

        /// <summary>A wall jump gone into the screw attack's spin.</summary>
        WallJumpScrewSpin,

        /// <summary>An ordinary jump.</summary>
        Jump,
    }

    /// <summary>The liquid's surface, a room's pixel row, that each case puts the top of her body about.</summary>
    private const int Surface = 400;

    /// <summary>
    /// A spin, the screw attack's spin, a wall jump's launch, its spin and its screw spin, and an ordinary jump, each
    /// charged for 59, 60 or 120 updates, with and without the Gravity Suit, in air, water, lava or acid whose surface
    /// is a pixel above the top of her body, at it or a pixel below, the water let in or held back: what her body
    /// strikes as on that update's movement matches the original CPU's in every case. A spin strikes as the pseudo
    /// screw, charged, and the screw spin as the Screw Attack, unless she is wholly under a liquid that hinders her; a
    /// wall jump strikes once its spin is shown, whatever the liquid; an ordinary jump never does. Classic's pseudo
    /// screw at a liquid's surface (#421, its native capture <c>pseudo-liquid-421.zip</c>, 5,760 records of one
    /// movement each from a seeded pose and animation frame). The game reaches each pose by play: the charge built by
    /// holding the attack standing, the wall jump's spin by its launch, the screw spin by the Screw Attack switched on. The
    /// probe's option that held water back is the room's liquid held back; for lava and acid that option is their heat
    /// haze, which strikes nothing.
    /// </summary>
    [Check]
    public void APseudoScrewAtALiquidsSurfaceMatchesTheCartridge()
    {
        // pose,anim,charge,gravity,medium,offset,disabled,contact
        string[] lines = Lines("pseudo-liquid-421.zip", "pseudo-liquid-421-v1.csv");
        Expect.Equal("pose,anim,charge,gravity,medium,offset,disabled,contact", lines[0]);
        var records = lines[1..].Select(line => line.Split(',')).ToList();
        Expect.Equal(5760, records.Count);

        var cases = records.GroupBy(fields =>
        {
            int pose = Convert.ToInt32(fields[0], 16), anim = int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture);
            Doing doing = pose switch
            {
                0x19 or 0x1A => Doing.Spin,
                0x81 or 0x82 => Doing.ScrewSpin,
                0x83 or 0x84 => anim < 3 ? Doing.WallJumpLaunch : anim < 23 ? Doing.WallJumpSpin : Doing.WallJumpScrewSpin,
                0x4D or 0x4E => Doing.Jump,
                _ => throw new InvalidOperationException($"The capture's pose {fields[0]} is none the check knows."),
            };
            int medium = int.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture);
            return (Doing: doing, Left: (pose & 1) == 0, Charge: int.Parse(fields[2], System.Globalization.CultureInfo.InvariantCulture),
                Gravity: fields[3] == "1", Medium: medium, Offset: int.Parse(fields[5], System.Globalization.CultureInfo.InvariantCulture),
                HeldBack: medium == 1 && fields[6] == "1");
        }).ToList();

        using var assets = new GlitchAssets();
        foreach (var room in cases.GroupBy(found => (found.Key.Medium, found.Key.HeldBack)))
        {
            // A ledge above the liquid, clear of the column each case is played in, to build the charge on dry.
            GlitchRoom built = GlitchRoom.Open($"pseudo_liquid_{room.Key.Medium}_{room.Key.HeldBack}", 16, 32,
                (column, row) => row == 31 || (row == 12 && column < 5)) with
            {
                Liquid = room.Key.Medium switch
                {
                    0 => null,
                    1 => ("liquids/water.json", Surface),
                    2 => ("liquids/lava.json", Surface),
                    3 => ("liquids/acid.json", Surface),
                    _ => throw new InvalidOperationException($"The capture's medium {room.Key.Medium} is none the check knows."),
                },
                LiquidHeldBack = room.Key.HeldBack,
            };
            using var play = new GlitchPlay(built, PixelPosition.FromWhole(128, 400), Facing.Right, assets: assets);
            Samus samus = play.Samus;
            foreach (string equipment in new[] { Equipment.ChargeBeam, Equipment.GravitySuit, Equipment.ScrewAttack })
                samus.Inventory.Grant(equipment);
            int standing = play.RestingY(40, 0);

            foreach (var found in room)
            {
                var key = found.Key;
                play.Restart(PixelPosition.FromWhole(40, standing), key.Left ? Facing.Left : Facing.Right);
                // Each case starts with her energy full, as each of the probe's did: the harm of the cases before is not hers.
                samus.Inventory.Fill(Amounts.Energy);
                // Her attack let go on an update of its own, so no charge is carried from the case before.
                play.Step();
                Expect.Equal(0, samus.Weapons.ChargedFor);
                samus.Inventory.Switch(Equipment.GravitySuit, key.Gravity);
                samus.Inventory.Switch(Equipment.ScrewAttack, key.Doing is Doing.ScrewSpin or Doing.WallJumpScrewSpin);

                // The charge counts the updates the attack is held standing. A spin and a wall jump leave it standing as
                // it is with the attack let go, as the probe let it go, holding only the jump; in a wall jump the
                // attack held would turn it into a jump with her arm out. An ordinary jump keeps the attack held, and
                // its update counts it before she moves.
                bool counts = key.Doing == Doing.Jump;
                GameAction[] held = counts ? [GameAction.Attack, GameAction.Jump] : [GameAction.Jump];
                for (int update = 0; update < key.Charge - (counts ? 1 : 0); update++)
                    play.Step(GameAction.Attack);
                int charged = samus.Weapons.ChargedFor;
                int launch = key.Doing is Doing.WallJumpSpin or Doing.WallJumpScrewSpin ? samus.WallJumpLaunchUpdates + 1 : 0;

                if (key.Doing is Doing.WallJumpLaunch or Doing.WallJumpSpin or Doing.WallJumpScrewSpin)
                {
                    // Launched in the air above the liquid, the spin it goes into is chosen there.
                    samus.Position = PixelPosition.FromWhole(128, 200);
                    samus.ChangeState(new WallJumpingState());
                    // The jump is held already, as after the press that launched it, and as the probe held it.
                    play.HoldAlready(GameAction.Attack, GameAction.Jump);
                    for (int update = 0; update < launch; update++)
                        play.Step(held);
                    charged = samus.Weapons.ChargedFor;
                    // The launch's case moves on the update the wall jump begins, before any of it has been counted.
                    string? look = key.Doing switch
                    {
                        Doing.WallJumpSpin => "wall_jump_spinning",
                        Doing.WallJumpScrewSpin => "wall_jump_screw",
                        _ => null,
                    };
                    if (samus.WallJumpLook != look)
                        throw new CheckFailedException($"Case {key}: after {launch} updates of the wall jump she is in {samus.State.GetType().Name} at {samus.Position}, looking {samus.WallJumpLook ?? "as no wall jump"}; expected {look ?? "no wall jump yet"}.");
                }
                else
                {
                    samus.ChangeState(key.Doing switch
                    {
                        Doing.Spin or Doing.ScrewSpin => new SpinJumpingState(SpinJumpingState.Start.FromGround),
                        Doing.Jump => new JumpingState(),
                        _ => throw new InvalidOperationException($"No seeding for {key.Doing}."),
                    });
                }

                // The top of her body a pixel below the surface, at it, or a pixel above it.
                samus.Position = PixelPosition.FromWhole(128, Surface - key.Offset + samus.HalfHeight);
                play.HoldAlready(launch > 0 ? held : [GameAction.Attack, GameAction.Jump]);
                play.Step(held);
                if (samus.Weapons.ChargedFor != key.Charge)
                    throw new CheckFailedException($"Case {key}: charged {samus.Weapons.ChargedFor} after its update, {charged} before it, in {samus.State.GetType().Name}; expected {key.Charge}.");
                bool screw = samus.Power(HitKinds.ScrewAttack) is { IsActive: true }, pseudo = samus.Power(HitKinds.ChargedSpin) is { IsActive: true };
                if (screw && pseudo)
                    throw new CheckFailedException($"Case {key}: she struck as the Screw Attack and the pseudo screw at once.");
                string actual = screw ? "0003" : pseudo ? "0004" : "0000";
                foreach (string[] fields in found)
                {
                    if (fields[7] != actual)
                        throw new CheckFailedException($"pseudo-liquid-421.zip record {string.Join(",", fields[..7])} ({key}): contact expected {fields[7]}, got {actual}.");
                }
            }
        }
    }
}
