using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Data;
using Godot;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// Shots as the cartridge carries them, glitches included: Classic's technique verifications, each against the
/// original CPU's records its fixture keeps.
/// </summary>
public sealed class ShotChecks
{
    /// <summary>Classic's fixtures of the original CPU's records, from the repository's root.</summary>
    private static string Fixture(string name) =>
        Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "csharp", "test-fixtures", "movement-release", name);

    /// <summary>
    /// A beam fired along a corridor of Landing Site lives only while the view keeps it in sight: standing, the view
    /// stays and the shot goes out of sight and ends before the wall at the corridor's end; walking after it, the view
    /// follows her and keeps the shot in sight until it strikes the wall. Samus, the view and the shot match the
    /// original CPU's every update: Classic's camera-following Hero shots (#411, <c>--hero-shot-runtime</c>,
    /// <c>hero-runtime-603.csv</c>). The corridor is Classic's, cut into a room the size of Landing Site with its
    /// screens; the cartridge's pose numbers and the shot's type word and instruction have no counterpart here. The
    /// shot's place, to its part of a pixel, is compared on every update, which its motion shows exactly: the speed it
    /// keeps is the one it moved by on the cartridge, and the one it will move by here, an update apart.
    /// </summary>
    [Check]
    public void AHeroShotLivesWhileTheViewFollowingHerKeepsItInSight()
    {
        // walking,frame,samusX,samusSubX,samusY,samusSubY,(pose),cameraX,cameraY,shotX,shotSubX,shotY,shotSubY,vx,vy,type,(instruction)
        var native = File.ReadLines(Fixture("hero-runtime-603.csv")).Skip(1).Select(line => line.Split(','))
            .ToDictionary(fields => (fields[0] == "1", int.Parse(fields[1], System.Globalization.CultureInfo.InvariantCulture)), fields => fields);
        GlitchRoom corridor = GlitchRoom.Open("hero_corridor", 144, 80,
            (column, row) => column is >= 16 and < 64 && row is >= 16 and < 36 && (row >= 32 || column == 54)) with
        {
            PlayerInView = new Vector2I(96, 160),
            ViewAboveWhileRising = 160,
            ViewAboveOtherwise = 112,
            Screens =
            [
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                2, 0, 1, 1, 1, 1, 1, 1, 1,
                0, 0, 1, 1, 1, 1, 1, 1, 1,
                2, 2, 2, 2, 2, 2, 2, 2, 2,
            ],
        };

        foreach (bool walking in new[] { false, true })
        {
            using var play = new GlitchPlay(corridor, PixelPosition.FromWhole(512, 490), Facing.Right, (400, 350));
            Samus samus = play.Samus;
            Projectile? shot = null;
            Effect? explosion = null;
            string Record(int frame)
            {
                PixelPosition at = samus.Position;
                string state = string.Join(",", Hex(at.X.Whole), Hex(at.X.Fraction), Hex(at.Y.Whole), Hex(at.Y.Fraction),
                    Hex(play.Session.Camera.Left), Hex(play.Session.Camera.Top));
                if (explosion is not null)
                    return $"{frame}: {state}, explosion {Hex(explosion.Position.X.Whole)},{Hex(explosion.Position.Y.Whole)}";
                if (shot is null || play.Room.IsLeaving(shot) || !play.Room.Projectiles.Contains(shot))
                    return $"{frame}: {state}, no shot";
                return $"{frame}: {state}, shot {string.Join(",", Hex(shot.Position.X.Whole), Hex(shot.Position.X.Fraction), Hex(shot.Position.Y.Whole), Hex(shot.Position.Y.Fraction))}";
            }

            string Expected(int frame)
            {
                string[] fields = native[(walking, frame)];
                string state = string.Join(",", fields[2], fields[3], fields[4], fields[5], fields[7], fields[8]);
                // The cartridge's shot becomes its explosion in its own slot (type $8700); the game's leaves one.
                return fields[15] switch
                {
                    "0000" => $"{frame}: {state}, no shot",
                    "8700" => $"{frame}: {state}, explosion {fields[9]},{fields[11]}",
                    _ => $"{frame}: {state}, shot {string.Join(",", fields[9], fields[10], fields[11], fields[12])}",
                };
            }

            var compared = new List<(string Expected, string Actual)>();
            for (int frame = -64; frame < 0; frame++)
            {
                play.Step();
                compared.Add((Expected(frame), Record(frame)));
            }

            for (int frame = 0; native.ContainsKey((walking, frame)); frame++)
            {
                var before = play.Room.GetChildren().OfType<Effect>().ToHashSet();
                play.Step(frame == 0 ? [GameAction.Attack] : walking ? [GameAction.Right] : []);
                shot ??= play.Room.Projectiles.FirstOrDefault(projectile => projectile.Side == HitSide.Player);
                bool shotGone = shot is not null && (play.Room.IsLeaving(shot) || !play.Room.Projectiles.Contains(shot));
                if (shotGone)
                    explosion = play.Room.GetChildren().OfType<Effect>().FirstOrDefault(effect => !before.Contains(effect));
                compared.Add((Expected(frame), Record(frame)));
            }

            (string expected, string actual) = compared.FirstOrDefault(pair => pair.Expected != pair.Actual);
            if (expected is not null)
                throw new CheckFailedException($"walking {walking}: expected {expected}, got {actual}.");
        }
    }

    /// <summary>
    /// A shot fired diagonally down from beside a room's side edge, of the Power Beam, the Wave Beam, or the Wave Beam
    /// with the Spazer: the shot's place matches the original CPU's every update of 40, and the shot blocks it breaks.
    /// The Wave beam's span reads the room's blocks in their reading order, so past the room's right edge it reaches the
    /// next row's first blocks, and left of the left edge the last column, rows below: it breaks shot blocks along the
    /// far side of the room that its place never comes near: Classic's side wrap-around shots (#409, its native capture
    /// <c>wrap-shot-409.zip</c>, 6 cases). The room is the probe's, 64 blocks by 128, a solid column along the side
    /// she fires from and a column of shot blocks along the other; she stands at 992 aiming down to the right, or at 32
    /// aiming down to the left, at a height of 128, and fires on the first update.
    /// </summary>
    [Check]
    public void WrapAroundShotsMatchTheCartridge()
    {
        string[] lines = Lines("wrap-shot-409.zip", "wrap-shot-409.csv");
        string[] header = lines[0].Split(',');
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Left: cells[0] == "1", Beam: int.Parse(cells[1]))).ToList();
        Expect.Equal(6, cases.Count);
        using var assets = new GlitchAssets();
        foreach (var group in cases)
        {
            (bool left, int beam) = group.Key;
            int targets = left ? 63 : 0;
            PixelPosition stood = PixelPosition.FromWhole(left ? 32 : 992, 128);
            GlitchRoom room = WrapRoom($"wrap_shot_{(left ? "left" : "right")}", 64, 128, left, stood,
                (column, _) => column == targets ? 'S' : null) with
            {
                Tiles = new Dictionary<char, Dictionary<string, object>>
                {
                    ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_respawning_break1x1.json" },
                    ['f'] = FloorTile(stood),
                },
            };

            // The shot blocks broken, as the capture lists the level words changed: each one's place in the room's
            // reading order and the air with the broken block's picture the cartridge writes there.
            PlayWrapShot(room, stood, left, beam == 0 ? [] : beam == 1 ? [Equipment.WaveBeam] : [Equipment.WaveBeam, Equipment.Spazer],
                header, [.. group], $"case {(left ? 1 : 0)},{beam}", assets, ("changed", word => word, play => string.Concat(Enumerable.Range(0, 128)
                    .Where(row => !play.Room.Terrain.IsSolidIn(new PixelRect(targets * 16, row * 16, 16, 16), SlopeTreatment.Ignore))
                    .Select(row => $"{Hex(row * 64 + targets)}:0052;"))));
        }
    }

    /// <summary>
    /// A shot fired diagonally down from beside the side edge of a room as wide and tall as the Landing Site, Crocomire's
    /// room or Green Brinstar's main shaft, from where Classic found a blue door's cap on the far side of the room within
    /// reach of the Wave scan's wrap, and a pixel either side: of the Power Beam, the Wave Beam, or the Wave Beam with
    /// the Plasma Beam (the Spazer in the shaft). The shot's place matches the original CPU's every update of 40, and
    /// whether the cap is open: the wider strip opens it on update 9 from the first two places and the one left of them,
    /// the plain Wave Beam's on update 5 in the shaft, and nothing else opens it: Classic's wrap-around shot widths (#409,
    /// its native capture <c>wrap-width-409.zip</c>, 27 cases). Each room is the probe's: a solid column along the side
    /// she fires from, and the cap, four blocks tall, at the place the probe found it.
    /// </summary>
    [Check]
    public void WrapAroundShotsOpenDoorsAsOnTheCartridge()
    {
        string[] lines = Lines("wrap-width-409.zip", "wrap-width-409.csv");
        string[] header = lines[0].Split(',');
        int[] widths = [144, 128, 64], heights = [80, 16, 192], originsX = [2260, 2004, 38], originsY = [546, 34, 1606], targets = [0x1561, 0x301, 0x2981];
        var cases = lines.Skip(1).Select(line => line.Split(',')).GroupBy(cells => (Room: int.Parse(cells[0]), Beam: int.Parse(cells[1]), Offset: int.Parse(cells[2]))).ToList();
        Expect.Equal(27, cases.Count);
        using var assets = new GlitchAssets();
        foreach (var group in cases)
        {
            (int index, int beam, int offset) = group.Key;
            bool left = index == 2;
            (int width, int target) = (widths[index], targets[index]);
            PixelPosition stood = PixelPosition.FromWhole(originsX[index] + offset, originsY[index]);
            GlitchRoom room = WrapRoom($"wrap_width_{index}_{offset}", width, heights[index], left, stood, (_, _) => null) with
            {
                Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = FloorTile(stood) },
                Furnishing = () =>
                {
                    var cap = ResourceLoader.Load<PackedScene>("res://game/objects/door_cap/door_cap.tscn").Instantiate<Barrier>();
                    cap.Name = "Cap";
                    cap.Set("DataFile", "objects/door_cap_blue_right.json");
                    cap.Position = PixelPosition.FromWhole(target % width * 16, target / width * 16);
                    return [cap];
                },
            };
            string[] beams = beam == 0 ? [] : beam == 1 ? [Equipment.WaveBeam] : [Equipment.WaveBeam, left ? Equipment.Spazer : Equipment.PlasmaBeam];
            PlayWrapShot(room, stood, left, beams, header, [.. group], $"case {index},{beam},{offset}", assets,
                ("target", word => word == "840C" ? "open" : "shut", play => play.Room.Objects.OfType<Barrier>().Single().IsOpen ? "open" : "shut"));
        }
    }

    /// <summary>
    /// A room <paramref name="width"/> blocks by <paramref name="height"/> with a solid column along the side a shot is
    /// fired from (its left with <paramref name="left"/>), a floor under the place she stands at
    /// (<see cref="FloorTile"/>, written "f"), and the tiles <paramref name="tile"/> gives elsewhere.
    /// </summary>
    private static GlitchRoom WrapRoom(string name, int width, int height, bool left, PixelPosition stood, Func<int, int, char?> tile)
    {
        int solid = left ? 0 : width - 1, feet = stood.Y.Whole + StandingHalfHeight;
        int floorRow = feet / 16, firstUnder = (stood.X.Whole - 5) / 16, lastUnder = (stood.X.Whole + 4) / 16;
        return new GlitchRoom(name, [.. Enumerable.Range(0, height).Select(row => string.Concat(Enumerable.Range(0, width).Select(column =>
            column == solid ? '#'
            : tile(column, row) is { } given ? given
            : row == floorRow && column >= firstUnder && column <= lastUnder ? 'f' : '.')))]);
    }

    /// <summary>Samus's half height standing, as the cartridge's standing pose has it.</summary>
    private const int StandingHalfHeight = 21;

    /// <summary>
    /// A block solid below the height of her feet standing at <paramref name="stood"/>, and empty above, so that she
    /// stands where the probe stood her though the probe stood her in the air: the shape of a slope as flat as a floor.
    /// </summary>
    private static Dictionary<string, object> FloorTile(PixelPosition stood) =>
        GlitchRoom.Slope([.. Enumerable.Repeat((stood.Y.Whole + StandingHalfHeight) % 16, 16)], 256, mirrored: false);

    /// <summary>
    /// Plays a shot fired diagonally down from where the probe stood her, in <paramref name="room"/>, with
    /// <paramref name="beams"/> on, comparing the shot's place on every update with the capture's rows, and the column
    /// <paramref name="also"/> names as its reading of the recorded word and the play's answer say. The probe moved her
    /// not at all; the game's play stands her where the probe stood her, through a lead-in past the arrival, in which no
    /// shot is fired, and as she fires on the first update.
    /// </summary>
    private static void PlayWrapShot(GlitchRoom room, PixelPosition stood, bool left, string[] beams, string[] header, string[][] rows,
        string label, GlitchAssets assets, (string Column, Func<string, string> Read, Func<GlitchPlay, string> Actual) also)
    {
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameColumn, int xColumn, int subXColumn, int yColumn, int subYColumn, int typeColumn, int alsoColumn) =
            (Column("frame"), Column("x"), Column("subx"), Column("y"), Column("suby"), Column("type"), Column(also.Column));
        using var play = new GlitchPlay(room, stood, left ? Facing.Left : Facing.Right, assets: assets);
        Samus samus = play.Samus;
        foreach (string beam in beams)
            samus.Inventory.Grant(beam);
        void Stand()
        {
            samus.ChangeState(new StandingState());
            samus.Aim = Aim.DiagonalDown;
            samus.Position = stood;
            samus.Velocity = PixelVelocity.Zero;
        }

        for (int update = 0; update < 64; update++)
        {
            Stand();
            play.Step();
        }

        foreach (string[] fields in rows)
        {
            int frame = int.Parse(fields[frameColumn]);
            if (frame == 0)
                Stand();
            play.Step(frame == 0 ? [GameAction.Attack] : []);
            string at = $"{label} frame {frame}";
            Projectile? shot = play.Room.Projectiles.FirstOrDefault(projectile => projectile.Side == HitSide.Player);
            // The cartridge's shot becomes its explosion in its own slot (type $8700); the game's shot ends.
            bool live = fields[typeColumn] is not ("0000" or "8700");
            Expect.Equal(live, shot is not null, $"{at}: whether the shot is there");
            if (shot is not null)
            {
                Expect.Equal($"{fields[xColumn]}{fields[subXColumn]},{fields[yColumn]}{fields[subYColumn]}",
                    $"{Hex(shot.Position.X.Whole)}{Hex(shot.Position.X.Fraction)},{Hex(shot.Position.Y.Whole)}{Hex(shot.Position.Y.Fraction)}",
                    $"{at}: the shot's place");
            }

            Expect.Equal(also.Read(fields[alsoColumn]), also.Actual(play), $"{at}: {also.Column}");
        }
    }
}
