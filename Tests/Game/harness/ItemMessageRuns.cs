using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Settings;

namespace Game.Tests;

/// <summary>Items' messages shown and closed, for the checks of the game's own and of a mod's.</summary>
internal static class ItemMessageRuns
{
    /// <summary>
    /// Has Samus walk into the Morph Ball and let go of everything as its message shows: it must still be up 1000 updates
    /// later, and a press must then close it.
    /// </summary>
    /// <param name="scheme">The mod whose controls she is played with; null for the game's own.</param>
    /// <param name="laid">The project's mods played with beside it; none for the game alone.</param>
    internal static void StaysUpUntilAPress(string? scheme, params ProjectMod[] laid)
    {
        string named = $"{scheme ?? "the game's controls"}{string.Concat(laid.Select(mod => $" with {mod.Id}'s {string.Join("+", mod.On)}"))}";
        ProjectMod[] mods = [.. scheme is null ? [] : new[] { new ProjectMod(scheme) }, .. laid];
        using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
            projectMods: mods, tasSync: false);
        if (scheme is not null)
            new PlayerChoices(play.Session.Configuration).ControlStyle = scheme;
        Item ball = play.Room.Objects.OfType<Item>().Single(item => item.RememberedAs == "morph_ball_exposed_morph_ball");
        int x = ball.Position.X.Whole - 40;
        play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, ball.Position.Y.Whole / 16 - 2)), Facing.Right);
        play.Steps(2);
        for (int update = 0; update < 300 && play.Session.Mode is not MessageBoxMode; update++)
            play.StepInputs("right");
        Expect.True(play.Session.Mode is MessageBoxMode, $"{named}: the Morph Ball's message shows");

        for (int update = 0; update < 1000; update++)
        {
            play.StepInputs();
            Expect.True(play.Session.Mode is MessageBoxMode, $"{named}: the message is still up {update + 1} updates after it showed, with nothing pressed");
        }

        for (int update = 0; update < 100 && play.Session.Mode is MessageBoxMode; update++)
            play.StepInputs("jump");
        Expect.True(play.Session.Mode is not MessageBoxMode, $"{named}: a press closes the message");
    }
}
