using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The window's RESOLUTION and FULL SCREEN on the options' Graphics page (#4446).</summary>
public sealed class OptionsWindowChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>Where RESOLUTION stands on the Graphics page: after ENABLE LIGHTS, DARKNESS, 3D EFFECTS and FILTER.</summary>
    private const int ResolutionRow = 4;

    /// <summary>
    /// Over play, RESOLUTION steps the window's size and FULL SCREEN fills the screen, both set in the home layer, as the
    /// machine's, never the game's; RESOLUTION is held while the game fills the screen; the game asks for the window
    /// they name.
    /// </summary>
    [Check]
    public void TheWindowIsSetOnTheGraphicsPageAsTheMachinesAndHeldWhileFullScreen()
    {
        GlitchRoom room = GlitchRoom.Open("options_window", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        Expect.Equal((new Vector2I(1280, 720), false), play.Session.Definition.DisplayWindow(play.Session));

        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, "the pause screen comes into use");
        play.Step(Actions.ItemSelect);
        Expect.True(play.Session.Mode is OptionsMenuMode, "item select opens the options");

        // GRAPHICS is the first page listed; its window rows come after FILTER.
        Press(play, GameAction.Confirm);
        for (int row = 0; row < ResolutionRow; row++)
            Press(play, GameAction.Down);
        Press(play, GameAction.Right);
        Expect.Equal("900", PlayerSettings.Resolution.In(play.Session.Settings));

        Press(play, GameAction.Down);
        Press(play, GameAction.Right);
        Expect.True(PlayerSettings.FullScreen.In(play.Session.Settings), "FULL SCREEN is not on");

        // Filling the screen, the resolution is held.
        Press(play, GameAction.Up);
        Press(play, GameAction.Right);
        Expect.Equal("900", PlayerSettings.Resolution.In(play.Session.Settings));

        Expect.Equal("900", play.Session.Options.Settings[PlayerSettings.Resolution.Name]);
        Expect.Equal("true", play.Session.Options.Settings[PlayerSettings.FullScreen.Name]);
        Expect.False(play.Session.GameLayer.ContainsKey(PlayerSettings.Resolution.Name), "the resolution was set in the game's layer");
        Expect.False(play.Session.GameLayer.ContainsKey(PlayerSettings.FullScreen.Name), "full screen was set in the game's layer");
        Expect.Equal((new Vector2I(1600, 900), true), play.Session.Definition.DisplayWindow(play.Session));
    }

    /// <summary>Every resolution is sixteen wide for every nine high, and the first, the default, is the window the game opens in (#4445).</summary>
    [Check]
    public void EveryResolutionIsWidescreenAndTheDefaultIsTheWindowTheGameOpensIn()
    {
        var layer = new Dictionary<string, string>();
        var settings = new LayeredSettings(layer);
        var opens = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/window_width_override").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/window_height_override").AsInt32());
        Expect.Equal(opens, PlayerSettings.WindowSize(settings));
        Expect.False(PlayerSettings.FullScreen.In(settings), "the game fills the screen by default");

        Vector2I[] sizes = [.. PlayerSettings.Resolution.Choices.Select(choice =>
        {
            PlayerSettings.Resolution.Set(layer, choice);
            return PlayerSettings.WindowSize(settings);
        })];
        Expect.True(sizes.SequenceEqual([new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440), new(3840, 2160)]),
            $"the sizes are {string.Join(", ", sizes)}");
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    private static void Press(GlitchPlay play, GameAction action)
    {
        play.Step();
        play.Step(action);
    }

    /// <summary>Plays updates with nothing held until <paramref name="done"/>.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step();
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
