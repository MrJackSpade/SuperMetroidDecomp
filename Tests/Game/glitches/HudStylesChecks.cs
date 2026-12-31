using Engine.Configuration;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The game's own styles of the HUD, entries of the list a mod's styles stand in (#5311), are drawn as they were before there was
/// one: the nodes each has, and each picture, rectangle and word it is given, where, how large and in what colour, with the weapon
/// readout and without it, and an escape's countdown. FLOATING has the name of the station she is at beside them (<see cref="HudNames"/>), hidden while
/// the countdown shows with the readout.
/// </summary>
public sealed class HudStylesChecks
{
    /// <summary>With no mod on, asking which style is shown and what its look says, as the HUD does each time it shows itself, and drawing the looks of a frame, make nothing but what the room's own looks do.</summary>
    [Check]
    public void WithNoModTheStyleIsAskedAndTheLooksDrawnWithNothingMade()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("styles_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Engine.Shared.Facing.Right);
        play.Steps(4);
        HudStyles styles = play.Session.Service<HudStyles>();
        string style = new PlayerSettings(play.Session.Configuration).HudStyle;
        Expect.Equal(0L, Made(() => styles.ShownBy(play.Session, style)), "the style shown, and what its look says");

        // The two are measured turn about and the least of each compared: measured one after the other, the second
        // once came out less than the first, the whole less than its part, as the runtime made the same work of less.
        long rooms = long.MaxValue, whole = long.MaxValue;
        for (int round = 0; round < 5; round++)
            (rooms, whole) = (Math.Min(rooms, Made(play.Room.Looks!.DrawFrame)), Math.Min(whole, Made(play.Session.DrawLooks)));
        Expect.Equal(rooms, whole, "a frame's looks, beyond what the room's own make");
    }

    /// <summary>With a mod's style chosen and the mod not installed, FLOATING is the style shown while the setting still holds the mod's.</summary>
    [Check]
    public void AStyleWhoseModIsNotThereIsKeptAndFloatingShownMeanwhile()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("hud_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Engine.Shared.Facing.Right);
        new PlayerChoices(play.Session.Configuration).HudStyle = MadeHud.Style;
        play.Steps(2);
        Expect.Equal(HudStyles.Floating, play.Session.Service<HudStyles>().Chosen(play.Session));
        Expect.Equal(MadeHud.Style, new Game.Settings.PlayerSettings(play.Session.Configuration).HudStyle);
    }

    /// <summary>The bytes <paramref name="act"/> allocates each time, once it has been done before.</summary>
    /// <param name="act">What is done, a hundred times uncounted and then a hundred counted.</param>
    private static long Made(Action act)
    {
        for (int warm = 0; warm < 100; warm++)
            act();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int time = 0; time < 100; time++)
            act();
        return (GC.GetAllocatedBytesForCurrentThread() - before) / 100;
    }
}
