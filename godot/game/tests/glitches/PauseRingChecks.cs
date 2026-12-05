using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;

namespace Game.Tests.Glitches;

/// <summary>
/// The pause screen's pages turn in a ring, map, equipment, options (#4438): R forward and L back, the cartridge's
/// own turns kept, so that only the presses the cartridge does nothing with reach the options.
/// </summary>
public sealed class PauseRingChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// Paused on the map: L held opens the options; R from the options turns back to the pause screen; R held there
    /// turns to the equipment as the cartridge does, and on to the options; L from the options turns back to the pause
    /// screen; item select over it opens the options too.
    /// </summary>
    [Check]
    public void RAndLTurnThePauseScreensPagesInARingWithTheOptions()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");

        // L does nothing on the cartridge's map: held, it turns back round the ring to the options.
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.AngleDown], "L held on the map opens the options");

        // R from the options turns forward to the map.
        play.Step();
        play.Step(Actions.AngleUp);
        Expect.True(play.Session.Mode is PauseScreen, "R pressed in the options turns to the pause screen's map");

        // R held turns to the equipment, as on the cartridge, and on to the options, which R does nothing on there.
        int toOptions = StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.AngleUp], "R held from the map turns through the equipment to the options");
        Expect.True(toOptions > 1, "the turn to the equipment came first");

        // L from the options turns back to the equipment.
        play.Step();
        play.Step(Actions.AngleDown);
        Expect.True(play.Session.Mode is PauseScreen, "L pressed in the options turns to the pause screen's equipment");

        // Item select on the pause screen opens the tester's debug page alone, not the settings (#4553, #4572), and item
        // select there hands back to the pause screen.
        play.Step();
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen is in use again");
        play.Step(Actions.ItemSelect);
        Expect.True(play.Session.Mode is OptionsMenuMode, "item select on the pause screen opens the debug page");
        play.Step();
        play.Step(Actions.ItemSelect);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "item select on the debug page hands back to the pause screen");
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/>; returns how many it took.</summary>
    private static int StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step(held);
            if (done())
                return update;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
