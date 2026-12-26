using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using static Game.Tests.Mods.BetterShinespark.SparkPlays;

namespace Game.Tests.Mods.BetterShinespark;

/// <summary>What the mod changes of a shinespark's end: the crash she is let out of at once, thrown back off a wall or falling, and the run she goes on in from a slope.</summary>
public sealed class SparkCrashChecks
{
    /// <summary>The mod with the option that cuts a crash short on.</summary>
    private static readonly ProjectMod Rebound = new("better_shinespark", "hold_to_aim", "quick_rebound");

    /// <summary>With the option on a crash against a wall frees her within a few updates, thrown back off it and clear of the room; without it, it holds her far longer.</summary>
    [Check]
    public void ACrashOnAWallThrowsHerBackAtOnce()
    {
        foreach ((GameAction way, int across) in new[] { (GameAction.Right, 1), (GameAction.Left, -1) })
        {
            using GlitchPlay play = Struck(Aloft, [way], Rebound);
            PixelPosition struck = play.Samus.Position;
            int held = HeldFor(play);
            Expect.True(held <= 5, $"{way}: held for {held}");
            play.Run(12);
            ExpectFree(play, $"{way}");
            int back = (struck.X.Whole - play.Samus.Position.X.Whole) * across;
            Expect.True(back is >= 8 and <= 48, $"{way}: she is thrown back, by {back}");
        }

        using GlitchPlay plain = Struck(Aloft, [GameAction.Right], Aiming);
        Expect.True(HeldFor(plain) > 30, "without the option the crash holds her its whole time");
    }

    /// <summary>Against a ceiling she hangs a moment longer, falls slowly at first and then as she always does.</summary>
    [Check]
    public void ACrashOnACeilingLetsHerFallSoftly()
    {
        foreach (GameAction[] way in new GameAction[][] { [GameAction.Up], [GameAction.Up, GameAction.Right] })
        {
            string named = string.Join("+", way);
            using GlitchPlay play = Struck(Aloft, way, Rebound);
            PixelPosition struck = play.Samus.Position;
            int held = HeldFor(play);
            Expect.True(held is >= 10 and <= 14, $"{named}: held for {held}");
            play.Run(30);
            int soft = (play.Samus.Position.Y - struck.Y).Whole;
            Expect.True(soft is >= 6 and <= 16, $"{named}: she falls softly at first, by {soft}");
            play.Run(12);
            int after = (play.Samus.Position.Y - struck.Y).Whole - soft;
            Expect.True(after >= 12, $"{named}: then as she always does, by {after}");
            ExpectFree(play, named);
        }
    }

    /// <summary>Launched straight up right beneath the ceiling, against a wall she faces, she hangs and falls as off any ceiling: not thrown off the wall.</summary>
    [Check]
    public void AShinesparkStoppedAsItLaunchesIsTakenForTheWayItFlew()
    {
        using GlitchPlay first = Struck(Aloft, [GameAction.Up, GameAction.Right], Rebound);
        int ceiling = first.Samus.Position.Y.Whole;
        using GlitchPlay along = Struck(Aloft, [GameAction.Right], Rebound);
        using GlitchPlay play = Struck(PixelPosition.FromWhole(along.Samus.Position.X.Whole, ceiling), [GameAction.Up], Rebound);
        int held = HeldFor(play);
        Expect.True(held is >= 10 and <= 14, $"held for {held}, at {play.Samus.Position}");
        Expect.Equal(along.Samus.Position.X.Whole, play.Samus.Position.X.Whole, "she is not thrown across");
    }

    /// <summary>A rebound off a wall is no hit: she cries out as the crash has her, and not again as she is thrown, and loses nothing by it.</summary>
    [Check]
    public void AReboundOffAWallHurtsNoFurther()
    {
        using GlitchPlay play = Struck(Aloft, [GameAction.Right], Rebound);
        play.Session.Sounds.TakeAccepted();
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        play.Run(40);
        Expect.False(play.Samus.State is ShinesparkState, "she is thrown off");
        Expect.False(play.Session.Sounds.TakeAccepted().Any(sound => sound.Sound == Sounds.SamusHurt), "she cries out no more");
        Expect.True(energy - play.Samus.Inventory.Amount(Amounts.Energy) <= 1, "and the throw takes no energy");
    }

    /// <summary>Let fall drained as a crash holds her, she falls drained: the rebound does not take her out of it.</summary>
    [Check]
    public void ADrainedFallIsNotLostToARebound()
    {
        using GlitchPlay play = Struck(Aloft, [GameAction.Right], Rebound);
        play.Samus.LetFallDrained(canStand: false);
        for (int update = 0; update < 60 && play.Samus.State is ShinesparkState; update++)
            play.Step();
        Expect.True(play.Samus.State is DrainedState, $"she falls drained, and is {Doing(play)}");
    }

    /// <summary>With its option on a shinespark flown across onto a slope with its direction held runs on up it at full boost, and stores another shine; without it, it flies on.</summary>
    [Check]
    public void ASparkRunsOnFromASlopeAndStoresAnother()
    {
        foreach (bool on in new[] { false, true })
        {
            using GlitchPlay play = WoundUpBeforeASlope(on ? new ProjectMod("better_shinespark", "hold_to_aim", "slope_running") : Aiming);
            play.Run(10, GameAction.Jump, GameAction.Right);
            play.Step(GameAction.Right);
            Expect.True(Flies(play), $"on {on}: she is launched");
            for (int update = 0; update < 60 && Flies(play); update++)
                play.Step(GameAction.Right);
            Expect.Equal(on, play.Samus.State is not ShinesparkState, $"on {on}: whether she runs on, {Doing(play)}");
            if (!on)
                continue;
            play.Run(4, GameAction.Right, Actions.Run);
            Expect.True(play.Samus.IsBoosting, "at full boost");
            play.Run(2, GameAction.Down);
            Expect.True(play.Samus.HasStoredShine, "and stores another");
        }
    }

    /// <summary>How many updates more the crash she is in holds her.</summary>
    private static int HeldFor(GlitchPlay play)
    {
        int held = 0;
        for (; held < 200 && play.Samus.State is ShinesparkState; held++)
            play.Step();
        return held;
    }

    /// <summary>Fails unless she is in control of herself and nowhere in the room's terrain.</summary>
    private static void ExpectFree(GlitchPlay play, string named)
    {
        Expect.False(play.Samus.State is ShinesparkState or ScriptedState, $"{named}: she is free, and is {Doing(play)}");
        Expect.False(play.Room.Terrain.IsSolidIn(play.Samus.BodyRect, play.Samus.BodyMoves.Slopes), $"{named}: she is clear of the room, at {play.Samus.Position}");
    }
}
