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

    /// <summary>The colours of what a comet throws off her: a stored shine's as it waits, and a comet's own once launched, darkest first.</summary>
    private static readonly string[] Stored = ["2929ce", "4294e7", "73bdff", "94deff", "ffffff"], Gold = ["883808", "d88010", "f8c838", "f8f098", "f8f8f8"];

    /// <summary>
    /// She keeps her suit's colours through a shinespark shown as a comet: aimed, sparks in the stored shine's colours alone fly off
    /// the side of her away from the way aimed; launched, a tail grows behind her and gold is thrown off her.
    /// </summary>
    [Check]
    public void ACometAimsInBlueAndFliesInGold()
    {
        foreach ((GameAction[] way, int across, int down) in new (GameAction[], int, int)[] { ([GameAction.Up], 0, -1), ([GameAction.Left], -1, 0), ([GameAction.Up, GameAction.Right], 1, -1) })
        {
            using GlitchPlay play = WoundUp(Comet);
            string named = string.Join("+", way), suit = play.Samus.Colours.SuitOf(play.Samus.SuitWorn);
            Vector2 ahead = new Vector2(across, down).Normalized();
            var suits = new HashSet<string>();
            int behind = 0, before = 0;
            play.Frames(4, [GameAction.Jump, .. way]);
            for (int update = 0; update < 40; update++)
            {
                play.Frames(1, [GameAction.Jump, .. way]);
                suits.Add(play.Samus.Colours.Suit);
                foreach ((Vector2 at, string colour) in Thrown(play))
                {
                    Expect.True(Stored.Contains(colour), $"{named}: aimed, a spark shows {colour}");
                    behind += at.Dot(ahead) < -32 ? 1 : 0;
                    before += at.Dot(ahead) > 32 ? 1 : 0;
                }
            }

            for (int update = 0; update < 14; update++)
            {
                play.Frames(1);
                suits.Add(play.Samus.Colours.Suit);
            }

            Expect.True(Flies(play), $"{named}: she flies, and is {Doing(play)}");
            Expect.Equal(suit, string.Join(" ", suits), $"{named}: she keeps her suit's colours");
            Expect.True(behind > 40 && behind > before * 4, $"{named}: the sparks fly away from the way aimed, {behind} pixels behind her and {before} before");
            Expect.True((Given(play, "way").AsVector2() - ahead).Length() < 1e-4f, $"{named}: she flies {Given(play, "way")}");
            Expect.True(Given(play, "reach").AsDouble() > 40 && Given(play, "launched").AsDouble() == 1, $"{named}: her tail grows, {Given(play, "reach")} long");
            Expect.True(Thrown(play).Any(each => Gold.Contains(each.Colour)), $"{named}: and gold is thrown off her");
        }
    }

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

    /// <summary>With REDUCED MOTION on a comet throws nothing about her from its first update to its last, and its outline and tail show all the same.</summary>
    [Check]
    public void ACometThrowsNothingWithReducedMotion()
    {
        using GlitchPlay play = WoundUp(Comet);
        play.ShownWith(player => player.ReducedMotion = true);
        bool tailed = false, crashed = false;
        for (int update = 0; update < 140; update++)
        {
            play.Frames(1, update < 20 ? [GameAction.Jump, GameAction.Right] : []);
            Expect.Equal(0, Thrown(play).Count(), $"what is thrown at update {update}");
            if (update == 15)
                Expect.True(Pen(play, "about").Drawn().Any(), "the outline shows");
            tailed |= Pen(play, "about").Drawn().Any() && Given(play, "reach").AsDouble() > 50;
            crashed |= Crashes(play);
        }

        Expect.True(tailed && crashed, $"the tail shows ({tailed}) and she strikes the wall ({crashed})");
    }

    /// <summary>Called off as it is aimed, a shinespark shown as a comet goes out with nothing of the flying comet seen.</summary>
    [Check]
    public void ACometCalledOffShowsNoGold()
    {
        using GlitchPlay play = WoundUp(Comet);
        play.Frames(20, GameAction.Jump);
        for (int update = 0; update < 80; update++)
        {
            play.Frames(1, GameAction.Jump, GameAction.Down);
            Expect.False(Thrown(play).Any(each => Gold.Contains(each.Colour)), $"gold at {update}");
            Expect.Equal(0.0, Given(play, "launched").AsDouble(), $"whether it is launched at {update}");
        }

        Expect.False(IsSeen(play), "it is over");
    }

    /// <summary>A comet that strikes the room throws sparks back that outlast it, and one that runs out of energy in the open throws none.</summary>
    [Check]
    public void ACometThrowsSparksOffWhatItStrikesAlone()
    {
        foreach (bool strikes in new[] { true, false })
        {
            using GlitchPlay play = strikes ? WoundUp(Comet) : WoundUpAt(PixelPosition.FromWhole(100, 280), Comet);
            play.Frames(10, GameAction.Jump, GameAction.Right);
            if (!strikes)
                play.Samus.Inventory.Restore(Amounts.Energy, 60);
            play.Frames(1);
            for (int flown = 0; flown < 200 && Flies(play); flown++)
                play.Frames(1);
            Expect.True(Crashes(play), $"strikes {strikes}: the shinespark is over, and she is {Doing(play)}");
            Expect.Equal(strikes, play.Samus.Position.X.Whole > 940, $"whether she reached the wall, at {play.Samus.Position.X.Whole}");
            play.Frames(30);
            Expect.Equal(strikes, IsSeen(play), $"strikes {strikes}: whether sparks are left");
            play.Frames(60);
            Expect.False(IsSeen(play), $"strikes {strikes}: and they go out");
        }
    }

    /// <summary>Nor does one that runs out a little short of a wall throw any off it.</summary>
    [Check]
    public void ACometThatRunsOutShortOfAWallThrowsNothingOffIt()
    {
        using GlitchPlay play = WoundUpAt(PixelPosition.FromWhole(700, 280), Comet);
        play.Frames(10, GameAction.Jump, GameAction.Right);
        play.Frames(1);
        while (Flies(play) && play.Samus.Position.X.Whole < 960)
            play.Frames(1);
        Expect.True(Flies(play), $"she flies still, and is {Doing(play)}");
        play.Samus.Inventory.Lose(Amounts.Energy, play.Samus.Inventory.Amount(Amounts.Energy) - 29);
        for (int update = 0; update < 5 && Flies(play); update++)
            play.Frames(1);
        Expect.True(Crashes(play) && play.Samus.Position.X.Whole is > 960 and < 996, $"she runs out short of the wall, at {play.Samus.Position.X.Whole}, {Doing(play)}");
        play.Frames(30);
        Expect.False(IsSeen(play), "no sparks are left");
    }

    /// <summary>A comet left waiting or flying is no part of the game begun after it.</summary>
    [Check]
    public void ACometEndsWithItsGame()
    {
        foreach (bool flying in new[] { false, true })
        {
            using GlitchPlay play = WoundUp(Comet);
            play.Frames(20, GameAction.Jump, GameAction.Right);
            if (flying)
                play.Frames(6);
            Expect.True(IsSeen(play), $"flying {flying}: the comet shows");
            play.Restart(Aloft, Facing.Right);
            play.Run(3);
            play.Frames(1);
            Expect.False(IsSeen(play), $"flying {flying}: nothing of it shows in the next game");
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

    /// <summary>Each pixel of what the comet throws about her in the frame drawn last, from where she is.</summary>
    private static IEnumerable<(Vector2 At, string Colour)> Thrown(GlitchPlay play) => new[] { "behind", "front" }.SelectMany(pen => Pen(play, pen).Drawn())
        .Select(drawn => (drawn.To.Position - new Vector2(play.Samus.Position.X.Whole, play.Samus.Position.Y.Whole), drawn.Colour.ToHtml(false)));

    /// <summary>Whether anything of the comet was drawn in the frame drawn last.</summary>
    private static bool IsSeen(GlitchPlay play) => new[] { "about", "behind", "body", "front" }.Any(pen => Pen(play, pen).Drawn().Any());
}
