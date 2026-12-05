using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>The options' Debug page (#4447).</summary>
public sealed class OptionsDebugPageChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>Where DEBUG is listed on the first page (after GRAPHICS, CONTROLS, GAMEPLAY, AUDIO and LANGUAGE), and where ENDING TIME stands on it: after its seven assists.</summary>
    private const int DebugPage = 5, EndingTimeRow = 7;

    /// <summary>ENDING TIME, a tester's tool, is the Debug page's last setting: a step on from off sets the ending's time to none.</summary>
    [Check]
    public void TheEndingTimeIsSetOnTheDebugPage()
    {
        GlitchRoom room = GlitchRoom.Open("options_debug", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        for (int update = 0; !(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The pause screen did not come into use within {Most} updates.");
            play.Step();
        }

        // The options are turned to as a page, past the map, over several updates (#4553).
        for (int update = 0; !(play.Session.Mode is OptionsMenuMode); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"L held did not turn to the options within {Most} updates.");
            play.Step(Actions.AngleDown);
        }
        for (int row = 0; row < DebugPage; row++)
            Press(play, GameAction.Down);
        Press(play, GameAction.Confirm);
        for (int row = 0; row < EndingTimeRow; row++)
            Press(play, GameAction.Down);

        Expect.True(PlayerSettings.EndingTime.In(play.Session.Settings) is null, "the ending's time is set before it is changed");
        Press(play, GameAction.Right);
        Expect.Equal(0, PlayerSettings.EndingTime.In(play.Session.Settings));
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    private static void Press(GlitchPlay play, GameAction action)
    {
        play.Step();
        play.Step(action);
    }
}
