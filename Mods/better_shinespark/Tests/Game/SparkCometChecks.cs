using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;
using static Game.Tests.Mods.BetterShinespark.SparkPlays;

namespace Game.Tests.Mods.BetterShinespark;

/// <summary>How the mod shows and sounds a shinespark: as a comet, with a rush of air as it launches, and a stored shine whose glow warns before it is lost.</summary>
public sealed class SparkCometChecks
{
    /// <summary>The mod with the comet on.</summary>
    private static readonly ProjectMod Comet = new("better_shinespark", "hold_to_aim", "comet");

    /// <summary>The comet's look, by its file.</summary>
    private const string Look = "looks/comet/look.json";

    /// <summary>As she waits, the comet's outline shimmers; with FLASHING off, or softened, it is steady.</summary>
    [Check]
    public void ACometsOutlineShimmersOnlyWhereLightMayFlash()
    {
        foreach ((bool flashing, bool soft) in new[] { (true, false), (false, false), (true, true) })
        {
            using GlitchPlay play = WoundUp(Comet);
            play.ShownWith(player => (player.Flashing, player.SoftFlashes) = (flashing, soft));
            play.Frames(2, GameAction.Jump, GameAction.Up);
            var lit = new List<double>();
            for (int update = 0; update < 40; update++)
            {
                play.Frames(1, GameAction.Jump, GameAction.Up);
                lit.Add(Given(play, "lit").AsDouble());
            }

            double range = lit.Max() - lit.Min();
            Expect.True(flashing && !soft ? range > 0.5 : range == 0, $"FLASHING {flashing}, SOFT FLASHES {soft}: how brightly it is lit ranges by {range}");
        }
    }

    /// <summary>Nothing of play hangs on whether a shinespark is shown as a comet: neither where she is nor what chance gives next.</summary>
    [Check]
    public void ACometPlaysAsAnyShinespark()
    {
        Expect.Equal(Played(Aiming), Played(Comet));

        static string Played(ProjectMod mod)
        {
            using GlitchPlay play = WoundUp(mod);
            var places = new List<string>();
            for (int update = 0; update < 150; update++)
            {
                play.Frames(1, update < 30 ? [GameAction.Jump, GameAction.Up, GameAction.Right] : []);
                places.Add($"{play.Samus.Position} {play.Samus.State.GetType().Name} {play.Samus.Inventory.Amount(Amounts.Energy)} {play.Session.Random.Last}");
            }

            return string.Join("\n", places);
        }
    }

    /// <summary>With its option on the launch's sound has the rush of air played with it; the game's own is one sound.</summary>
    [Check]
    public void ALaunchSoundsWithARushOfAir()
    {
        foreach (bool on in new[] { true, false })
        {
            using GlitchPlay play = WoundUp(on ? new ProjectMod("better_shinespark", "hold_to_aim", "launch_sound") : Aiming);
            play.Run(10, GameAction.Jump, GameAction.Right);
            play.Session.Sounds.TakeAccepted();
            play.Run(4);
            Expect.True(play.Session.Sounds.TakeAccepted().Any(sound => sound.Sound == Sounds.Shinespark), $"on {on}: the launch is heard");
            int layers = play.Session.Content.LoadSound($"sounds/{Sounds.Shinespark}.ogg") is AudioStreamSynchronized together ? together.StreamCount : 1;
            Expect.Equal(on ? 2 : 1, layers, $"on {on}: how many sounds it is");
        }
    }

    /// <summary>With its option on a stored shine goes out by turns through its last second, and before that glows as the cartridge's; without it the glow never goes out.</summary>
    [Check]
    public void AStoredShineFadesBeforeItIsLost()
    {
        foreach (bool on in new[] { false, true })
        {
            using GlitchPlay play = InHall(PixelPosition.FromWhole(400, 459), on ? [new("better_shinespark", "fading_glow")] : []);
            play.Run(5);
            play.Samus.StoreShine();
            var lit = new List<bool>();
            while (play.Samus.HasStoredShine)
            {
                play.Step();
                lit.Add(play.Samus.BodyShines);
            }

            int early = LongestDark(lit.SkipLast(66)), late = LongestDark(lit.TakeLast(64));
            Expect.True(lit.SkipLast(66).Any(shining => shining) && early < 8, $"on {on}: before its last second it shines, dark for {early} at most");
            Expect.True(on ? late >= 8 : late < 8, $"on {on}: in its last second it is dark for {late} at most");
        }

        static int LongestDark(IEnumerable<bool> lit)
        {
            int run = 0, most = 0;
            foreach (bool shining in lit)
                most = Math.Max(most, run = shining ? 0 : run + 1);
            return most;
        }
    }

    private static Engine.Looks.LookPen Pen(GlitchPlay play, string name) => play.Look(Look).Pen(name);

    /// <summary>What the outline's shader was last given as <paramref name="name"/>.</summary>
    private static Variant Given(GlitchPlay play, string name) => Pen(play, "about").Given(name);
}
