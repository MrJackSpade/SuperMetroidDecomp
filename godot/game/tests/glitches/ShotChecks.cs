using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Godot;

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

    /// <summary>A word as the trace writes it.</summary>
    private static string Hex(int word) => (word & 0xFFFF).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
}
