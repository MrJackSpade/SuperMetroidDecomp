using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// AUTO RUN (#4290, #4825): with it on, Samus runs as she does with the run button held, in every control style,
/// without the run button.
/// </summary>
public sealed class AutoRunChecks
{
    /// <summary>A long flat room to run along.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("auto_run_floor", 64, 16, (_, row) => row >= 14);

    /// <summary>How many updates she is moved right for.</summary>
    private const int Updates = 90;

    /// <summary>Where she is after <see cref="Updates"/> updates moving right, with <paramref name="held"/> held besides.</summary>
    /// <param name="style">The control style she is played with, by the name the setting keeps.</param>
    /// <param name="autoRun">Whether AUTO RUN is on.</param>
    /// <param name="held">What is held besides right, the run button or nothing.</param>
    /// <returns>Her place across the room, in whole pixels; she begins at 64.</returns>
    private static int MovedRight(string style, bool autoRun, params GameAction[] held)
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right);
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        new PlayerChoices(play.Session.Configuration).ControlStyle = style;
        new PlayerChoices(play.Session.Configuration).AutoRun = autoRun;
        play.Steps(4);
        for (int update = 0; update < Updates; update++)
            play.Step([GameAction.Right, .. held]);
        return play.Samus.Position.X.Whole;
    }

    /// <summary>With AUTO RUN on and the run button not held, she goes as far as with it held, and farther than walking.</summary>
    [Check]
    public void AutoRunRunsAsTheRunButtonDoes()
    {
        foreach (string style in new[] { "CLASSIC", "GBA", "MODERN" })
        {
            int walked = MovedRight(style, autoRun: false);
            int ran = MovedRight(style, autoRun: false, Actions.Run);
            int autoRan = MovedRight(style, autoRun: true);
            Expect.True(ran > walked, $"{style}: with the run button held she went no farther ({ran}) than walking ({walked}).");
            Expect.Equal(ran, autoRan, $"{style}: with AUTO RUN on she reached {autoRan}, not {ran} as with the run button held (walking reached {walked}).");
        }
    }

    /// <summary>The run toggled, she runs with nothing held but the way she goes until it is toggled again; and with AUTO RUN on, she walks until then. TAS SYNC sets it aside.</summary>
    [Check]
    public void TheRunIsToggledByAPress()
    {
        int walked = Toggled(autoRun: false, presses: 0), ran = Toggled(autoRun: true, presses: 0);
        Expect.True(ran > walked, $"she runs farther ({ran}) than she walks ({walked})");
        Expect.Equal(ran, Toggled(autoRun: false, presses: 1), "toggled, she runs");
        Expect.Equal(walked, Toggled(autoRun: false, presses: 2), "toggled again, she walks");
        Expect.Equal(walked, Toggled(autoRun: true, presses: 1), "toggled with AUTO RUN on, she walks");
        Expect.Equal(ran, Toggled(autoRun: true, presses: 2), "and again, she runs");
        Expect.Equal(walked, Toggled(autoRun: false, presses: 1, tasSync: true), "under TAS SYNC, she walks");
    }

    /// <summary>Where she is after <see cref="Updates"/> updates moving right in CUSTOM, the run toggled <paramref name="presses"/> times before.</summary>
    private static int Toggled(bool autoRun, int presses, bool tasSync = false)
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right);
        _ = new PlayerChoices(play.Session.Configuration) { TasSync = tasSync, ControlStyle = "CUSTOM", AutoRun = autoRun };
        play.Steps(4);
        // As many updates pass before she sets off however often it is pressed.
        for (int press = 0; press < 2; press++)
        {
            play.Step([.. press < presses ? new[] { Actions.ToggleRun } : []]);
            play.Step();
        }

        for (int update = 0; update < Updates; update++)
            play.Step(GameAction.Right);
        return play.Samus.Position.X.Whole;
    }
}
