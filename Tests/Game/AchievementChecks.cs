using System.Text.Json;
using Engine.Shared;
using Engine.Tests;
using Game.Achievements;
using Game.Data;

namespace Game.Tests;

/// <summary>
/// The achievements RecompLauncher keeps (#5971): the channel to the launcher, whose end the check serves in the launcher's
/// place (<see cref="LauncherEnd"/>), and what the game fires over it as Samus collects things, as things are recorded, as a
/// fight is won and as the game is finished.
/// </summary>
public sealed class AchievementChecks
{
    /// <summary>
    /// A channel begins with <c>hello</c> and sends each line as told; once the launcher's end has closed, a line told meanwhile
    /// waits, and goes on the next channel after its own <c>hello</c>.
    /// </summary>
    [Check]
    public void AChannelBeginsWithHelloAndSendsALineLeftWaitingOnTheNextChannel()
    {
        using var launcher = new LauncherEnd();
        var channel = new LauncherChannel();
        const string Hello = """{"t":"hello","sdk":1,"console":"","memory":false,"version":"9.9.9"}""";
        channel.Start(launcher.Address, "9.9.9");
        channel.Event("first_event", earlier: false);
        using (Stream first = launcher.Take())
        {
            using var reader = new StreamReader(first, leaveOpen: true);
            Expect.Equal(Hello, reader.ReadLine(), "the first channel's first line");
            Expect.Equal("""{"t":"event","name":"first_event","frame":0}""", reader.ReadLine(), "the event");
        }

        channel.SaveLoaded();
        channel.Event("had_it", earlier: true);
        using Stream second = launcher.Take();
        using var again = new StreamReader(second);
        Expect.Equal(Hello, again.ReadLine(), "the next channel's first line");
        Expect.Equal("""{"t":"save_loaded","frame":0}""", again.ReadLine(), "the line left waiting");
        Expect.Equal("""{"t":"event","name":"had_it","earlier":true,"frame":0}""", again.ReadLine(), "the event had before");
    }

    /// <summary>
    /// What Samus is given and what is recorded in progress fires their achievements live, once each, with what holds of them
    /// together: a beam and a boss, and the sequence breaks they make.
    /// </summary>
    [Check]
    public void WhatSheCollectsAndWhatIsRecordedFiresItsAchievements()
    {
        TheLauncher.Heard();
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right, tasSync: false);
        play.Step();
        TheLauncher.Heard();
        play.Give(Equipment.MorphBall, Equipment.SpeedBooster, Equipment.ScrewAttack);
        play.Fill(5, Amounts.SuperMissiles);
        play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
        play.Session.Progress.Record(Bosses.Defeated(Bosses.Ridley));
        play.Step();
        play.Step();
        Expect.Equal(
            string.Join(' ', new[]
            {
                AchievementEvents.MorphBallFound, AchievementEvents.PhantoonDefeated, AchievementEvents.RidleyDefeated,
                AchievementEvents.SpeedBoosterFound, AchievementEvents.PhantoonBeforeKraid, AchievementEvents.RidleyBeforeDraygon,
                AchievementEvents.RidleyWithoutGravity, AchievementEvents.ScrewAttackBeforeSpaceJump,
                AchievementEvents.SpeedBoosterBeforeVaria, AchievementEvents.SuperMissilesBeforeSporeSpawn,
            }.Order(StringComparer.Ordinal)),
            string.Join(' ', TheLauncher.Heard().Select(Live).Order(StringComparer.Ordinal)),
            "the events fired, each live and once");
    }

    /// <summary>Phantoon defeated soon after Samus comes into his room, unprovoked, fires the fight's achievements.</summary>
    [Check]
    public void AFightWonQuicklyAndCalmlyFiresItsAchievements()
    {
        TheLauncher.Heard();
        using var play = new GlitchPlay("rooms/wrecked_ship/phantoon.room", PixelPosition.FromWhole(128, 176), Facing.Right, tasSync: false);
        play.Run(10);
        TheLauncher.Heard();
        play.Session.Progress.Record(Bosses.Defeated(Bosses.Phantoon));
        play.Step();
        IReadOnlyList<string> heard = [.. TheLauncher.Heard().Select(Live)];
        foreach (string expected in new[]
        {
            AchievementEvents.PhantoonDefeated, AchievementEvents.PhantoonCalm, AchievementEvents.PhantoonUnder5Minutes,
            AchievementEvents.PhantoonUnder2Minutes,
        })
        {
            Expect.True(heard.Contains(expected), $"{expected} among {string.Join(' ', heard)}");
        }
    }

    /// <summary>A game finished from Zebes soon, with few items and no reserve tank, fires the ending's achievements.</summary>
    [Check]
    public void AGameFinishedFiresTheEndingsAchievements()
    {
        TheLauncher.Heard();
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right, tasSync: false);
        play.Step();
        TheLauncher.Heard();
        play.Session.Services.All.OfType<AchievementTracker>().Single().Finished(play.Session, fromZebes: true);
        Expect.Equal(
            string.Join(' ', new[]
            {
                AchievementEvents.ZebesEscaped, AchievementEvents.FinishedLowItems, AchievementEvents.FinishedUnder10Hours,
                AchievementEvents.FinishedUnder3Hours, AchievementEvents.FinishedUnder90Minutes, AchievementEvents.FinishedWithoutReserves,
            }.Order(StringComparer.Ordinal)),
            string.Join(' ', TheLauncher.Heard().Select(Live).Order(StringComparer.Ordinal)),
            "the ending's events");
    }

    /// <summary>The name of an event heard live; a failure for one the game held before.</summary>
    /// <param name="heard">The event's name and whether it was had before.</param>
    private static string Live((string Name, bool Earlier) heard) =>
        heard.Earlier ? throw new CheckFailedException($"{heard.Name} was fired as had before, not live.") : heard.Name;

    /// <summary>
    /// The launcher's end of the program's channel (<see cref="LauncherChannel.Program"/>), which the checks serve, begun as first
    /// asked and kept for the rest of the run, since the program has the one channel.
    /// </summary>
    private static class TheLauncher
    {
        /// <summary>What the launcher's end reads, once the program's channel has come to it.</summary>
        private static readonly Lazy<StreamReader> Reader = new(Open);

        /// <summary>How many marks have been sent, each to know where what was heard ends.</summary>
        private static int _marks;

        /// <summary>
        /// The events the game has fired since last asked, each its name and whether it was had before: read up to a mark sent now
        /// after them, so that none still on its way is missed and the reading never waits for what will not come.
        /// </summary>
        public static IReadOnlyList<(string Name, bool Earlier)> Heard()
        {
            StreamReader reader = Reader.Value;
            string mark = $"check_mark_{++_marks}";
            LauncherChannel.Program.Event(mark, earlier: false);
            var heard = new List<(string, bool)>();
            while (reader.ReadLine() is { } line)
            {
                using JsonDocument read = JsonDocument.Parse(line);
                JsonElement root = read.RootElement;
                if (root.GetProperty("t").GetString() != "event")
                    continue;
                string name = root.GetProperty("name").GetString() ?? throw new CheckFailedException($"An event with no name: {line}");
                if (name == mark)
                    return heard;
                if (!name.StartsWith("check_mark_", StringComparison.Ordinal))
                    heard.Add((name, root.TryGetProperty("earlier", out JsonElement earlier) && earlier.GetBoolean()));
            }

            throw new CheckFailedException("The program's channel to the launcher closed.");
        }

        /// <summary>Serves the launcher's end, starts the program's channel to it, and reads what comes; kept open while the process lives.</summary>
        private static StreamReader Open()
        {
            var launcher = new LauncherEnd();
            LauncherChannel.Program.Start(launcher.Address, "checks");
            return new StreamReader(launcher.Take());
        }
    }
}
