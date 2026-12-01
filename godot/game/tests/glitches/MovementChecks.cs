using System.IO.Compression;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Samus's movement as the cartridge makes it, to its part of a pixel: Classic's technique verifications, each against
/// the original CPU's records.
/// </summary>
public sealed class MovementChecks
{
    /// <summary>A fixture kept beside the checks.</summary>
    private static string Fixture(string name) => ProjectSettings.GlobalizePath($"res://game/tests/glitches/fixtures/{name}");

    /// <summary>
    /// A jump, a wall jump or a bomb's launch, in the air, under water or in lava, with and without the Hi-Jump Boots
    /// and with no dash or two of the Speed Booster's, followed for 320 updates in an empty room; the same launched
    /// under water or in lava through the surface; and a fall begun at whole speed four and a fraction, five, five
    /// and a fraction, and six, which shows the cap a whole-word equality: her height and her speed up or down, to
    /// their parts of a pixel, match the original CPU's every update: Classic's vertical speed, jump height and
    /// medium transitions (#423, its native capture <c>vertical-speed-423.zip</c>, 74 cases). The cartridge's probe ran
    /// its launch routines and its mover alone; here each launch is the game's own speed for it
    /// (<see cref="Player.LaunchSpeed"/>, the medium's bomb jump speed), and the updates are the game's.
    /// </summary>
    [Check]
    public void LaunchesAndFallsMatchTheCartridgesInEveryMedium()
    {
        // kind,family,medium,high,bonus,crossing,frame,y,yspeed,ydir,(yaccel). Kind 0 a launch (family 0 a jump, 1 a
        // wall jump, 2 a bomb's), kind 1 a fall begun at a speed ("high" its index).
        string[] lines;
        using (ZipArchive zip = ZipFile.OpenRead(Fixture("vertical-speed-423.zip")))
        using (var reader = new StreamReader(zip.GetEntry("native.csv")!.Open()))
            lines = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1..];
        var cases = lines.Select(line => line.Split(',')).GroupBy(fields => string.Join(",", fields.Take(6))).ToList();
        Expect.Equal(74, cases.Count);

        Pixels[] fallSpeeds = [Pixels.FromParts(4, 0xFFFF), Pixels.FromWhole(5), Pixels.FromParts(5, 1), Pixels.FromWhole(6)];

        // The cartridge's probe kept her standing radius, 21, through the air, which play never gives her there; her
        // medium turns as her lowest pixel crosses the surface. The surface is put lower by as much as her jumping
        // body is shorter, so that it is crossed at the height the probe's was.
        int jumpingHalf;
        using (var measure = new GlitchPlay(GlitchRoom.Open("vertical_measure", 16, 16, (_, _) => false), PixelPosition.FromWhole(128, 128), Facing.Right))
            jumpingHalf = measure.Samus.HalfHeightOf(Player.Jumping);
        const int probeHalf = 21;
        foreach (var group in cases)
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (int kind, int family, int medium, int high, int bonus, int crossing) = (key[0], key[1], key[2], key[3], key[4], key[5]);
            int surface = crossing == 1 ? 2020 + jumpingHalf - probeHalf : 8;
            GlitchRoom room = GlitchRoom.Open($"vertical_{group.Key.Replace(',', '_')}", 16, 255, (_, _) => false) with
            {
                Liquid = medium switch { 1 => ("liquids/water.json", surface), 2 => ("liquids/lava.json", surface), _ => null },
            };

            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 2048), Facing.Right);
            Samus samus = play.Samus;
            // She is given the energy to last the trace in lava, whose burn the cartridge's mover alone never took.
            samus.Inventory.SetCapacity(Amounts.Energy, 1499);
            samus.Inventory.Fill(Amounts.Energy);
            GameAction[] held = [];
            if (kind == 0)
            {
                if (high == 1)
                    samus.Inventory.Grant(Equipment.HiJumpBoots);
                if (bonus > 0)
                {
                    samus.Inventory.Grant(Equipment.SpeedBooster);
                    samus.BeGivenDash(bonus == 1 ? Pixels.FromParts(3, 0x9000) : Pixels.FromParts(5, 0xF000));
                }

                Pixels launch = family switch
                {
                    0 => samus.LaunchSpeed(offWall: false, Player.Jumping),
                    1 => samus.LaunchSpeed(offWall: true, Player.Jumping),
                    _ => samus.Medium.Speed(BombJumpingState.Speed),
                };
                samus.ChangeState(new JumpingState(keepsSpeed: true));
                Expect.Equal(jumpingHalf, samus.HalfHeight);
                samus.Rise(launch);
                held = [GameAction.Jump];
            }
            else
            {
                samus.ChangeState(new FallingState());
                samus.Velocity = new PixelVelocity(Pixels.Zero, fallSpeeds[high]);
            }

            // Her speed down, in 65536ths of a pixel, up being less than nought. The cartridge keeps a size and a
            // way; a rising size run below nought is a speed down until its falling check turns the way, which is
            // the same speed.
            string Record(int frame)
            {
                Pixels y = samus.Position.Y, speed = samus.Velocity.Y;
                long down = (long)speed.Whole * Pixels.FractionsPerPixel + speed.Fraction;
                return $"{frame}: y {Hex(y.Whole)}{Hex(y.Fraction)}, speed down {down}";
            }

            string Expected(string[] fields)
            {
                long size = unchecked((int)Convert.ToUInt32(fields[8], 16));
                long down = fields[9] == "0001" ? -size : size;
                return $"{fields[6]}: y {fields[7]}, speed down {down}";
            }

            string[][] frames = [.. group];
            string first = Record(0);
            if (first != Expected(frames[0]))
                throw new CheckFailedException($"{group.Key}: expected {Expected(frames[0])}, got {first}.");
            for (int frame = 1; frame < frames.Length; frame++)
            {
                play.Step(held);
                string actual = Record(frame);
                if (actual != Expected(frames[frame]))
                    throw new CheckFailedException($"{group.Key}: expected {Expected(frames[frame])}, got {actual}.");
            }
        }
    }

    /// <summary>
    /// Running, with the dash held or not, on flat ground dry, under water and under water with the Gravity Suit,
    /// either way, then letting go and stopping as eight patterns of up and the aiming buttons have her: her place, to
    /// its parts of a pixel, matches the original CPU's every update of 160: Classic's Stop on a Dime (#453, its
    /// native capture <c>stop-on-dime-453.zip</c>, 96 cases). The room is the probe's, 144 blocks by 80 with a floor
    /// along row 16.
    /// </summary>
    [Check]
    public void StoppingOnADimeMatchesTheCartridge()
    {
        // left,dash,medium,pattern,frame,input,x,y,(pose,movement,anim,timer,base,extra,accel,facing,yspeed,ydir,charge)
        string[] lines;
        using (ZipArchive zip = ZipFile.OpenRead(Fixture("stop-on-dime-453.zip")))
        using (var reader = new StreamReader(zip.GetEntry("stop-on-dime-453-v1.csv")!.Open()))
            lines = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1..];
        var cases = lines.Select(line => line.Split(',')).GroupBy(fields => string.Join(",", fields.Take(4))).ToList();
        Expect.Equal(96, cases.Count);

        foreach (var group in cases)
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (bool left, bool dash, int medium, int pattern) = (key[0] == 1, key[1] == 1, key[2], key[3]);
            GlitchRoom room = GlitchRoom.Open($"dime_{medium}", 144, 80, (_, row) => row == 16) with
            {
                Liquid = medium > 0 ? ("liquids/water.json", 8) : null,
            };

            using var play = new GlitchPlay(room, PixelPosition.FromWhole(1024, 235), left ? Facing.Left : Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.MorphBall);
            if (medium == 2)
                samus.Inventory.Grant(Equipment.GravitySuit);

            GameAction way = left ? GameAction.Left : GameAction.Right;
            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture);
                var held = new List<GameAction>();
                if (dash && frame < 80)
                    held.Add(Actions.Run);
                if (frame < 80 || pattern == 5)
                    held.Add(way);
                if (frame >= 80 && pattern is >= 1 and <= 5)
                {
                    switch (pattern)
                    {
                        case 1: held.Add(GameAction.Up); break;
                        case 2 or 5: held.Add(Actions.AngleUp); break;
                        case 3: held.Add(Actions.AngleDown); break;
                        default: held.AddRange([Actions.AngleUp, Actions.AngleDown]); break;
                    }
                }

                if ((pattern == 6 && frame >= 81) || (pattern == 7 && frame >= 79))
                    held.Add(Actions.AngleUp);
                play.Step([.. held]);

                PixelPosition at = samus.Position;
                string actual = $"{Hex(at.X.Whole)}{Hex(at.X.Fraction)},{Hex(at.Y.Whole)}{Hex(at.Y.Fraction)}";
                string expected = $"{fields[6]},{fields[7]}";
                if (actual != expected)
                    throw new CheckFailedException($"{group.Key} frame {frame}: x,y expected {expected}, got {actual}.");
            }
        }
    }

    /// <summary>
    /// Standing, then walking, with the Charge Beam's shot held or not, the aiming buttons and the shot pumped in five
    /// patterns from update 60: on flat ground, jumping on update 55, up a slope rising a pixel a column and one rising
    /// two, and against a wall. Her place, to its parts of a pixel, matches the original CPU's every update of 120:
    /// Classic's Arm Pumping (#452, its native capture <c>arm-pump-452.zip</c>, 120 cases). The room is the probe's,
    /// 144 blocks by 80 with a floor along row 16, its slopes the cartridge's shapes $12 and $1B.
    /// </summary>
    [Check]
    public void ArmPumpingMatchesTheCartridge()
    {
        // left,charge,terrain,pattern,frame,input,x,y,(pose,movement,anim,timer,base,extra,accel,facing,yspeed,ydir,charge)
        string[] lines;
        using (ZipArchive zip = ZipFile.OpenRead(Fixture("arm-pump-452.zip")))
        using (var reader = new StreamReader(zip.GetEntry("arm-pump-452-v2.csv")!.Open()))
            lines = reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[1..];
        var cases = lines.Select(line => line.Split(',')).GroupBy(fields => string.Join(",", fields.Take(4))).ToList();
        Expect.Equal(120, cases.Count);

        // The cartridge's slope shapes $12 (a pixel a column) and $1B (two, its lower block), from its catalog.
        int[] unitRise = [16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
        int[] doubleRiseLower = [20, 20, 20, 20, 20, 20, 20, 20, 16, 14, 12, 10, 8, 6, 4, 2];
        foreach (var group in cases)
        {
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            (bool left, bool charge, int terrain, int pattern) = (key[0] == 1, key[1] == 1, key[2], key[3]);
            bool Slope(int column) => terrain is 2 or 3 && (left ? column < 61 : column > 66);
            GlitchRoom room = new GlitchRoom($"arm_{left}_{terrain}", Enumerable.Range(0, 80).Select(row => string.Concat(Enumerable.Range(0, 144).Select(column =>
                row == 16 ? (Slope(column) ? 's' : '#')
                : terrain == 4 && row < 16 && column == (left ? 57 : 70) ? '#'
                : '.'))).ToList())
            {
                Tiles = new Dictionary<char, Dictionary<string, object>>
                {
                    ['s'] = GlitchRoom.Slope(terrain == 2 ? unitRise : doubleRiseLower, terrain == 2 ? 192 : 128, mirrored: left),
                },
            };

            using var play = new GlitchPlay(room, PixelPosition.FromWhole(1024, 235), left ? Facing.Left : Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.MorphBall);
            samus.Inventory.Grant(Equipment.ChargeBeam);

            foreach (string[] fields in group)
            {
                int frame = int.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture);
                var held = new HashSet<GameAction>();
                if (charge)
                    held.Add(GameAction.Attack);
                if (frame >= 40)
                    held.Add(left ? GameAction.Left : GameAction.Right);
                if (terrain == 1 && frame >= 55)
                    held.Add(GameAction.Jump);
                if (frame >= 60)
                {
                    bool firstHalf = (frame - 60) % 8 < 4;
                    switch (pattern)
                    {
                        case 1 when firstHalf: held.Add(Actions.AngleUp); break;
                        case 2 when firstHalf: held.Add(Actions.AngleDown); break;
                        case 3: held.Add(firstHalf ? Actions.AngleUp : Actions.AngleDown); break;
                        case 4 when firstHalf: held.Add(GameAction.Attack); break;
                        case 5 when firstHalf: held.UnionWith([Actions.AngleUp, Actions.AngleDown]); break;
                    }
                }

                play.Step([.. held]);
                PixelPosition at = samus.Position;
                string actual = $"{Hex(at.X.Whole)}{Hex(at.X.Fraction)},{Hex(at.Y.Whole)}{Hex(at.Y.Fraction)}";
                string expected = $"{fields[6]},{fields[7]}";
                if (actual != expected)
                    throw new CheckFailedException($"{group.Key} frame {frame}: x,y expected {expected}, got {actual}.");
            }
        }
    }

    /// <summary>A word as the trace writes it.</summary>
    private static string Hex(int word) => (word & 0xFFFF).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
}
