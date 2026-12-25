using Engine.Configuration;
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

    /// <summary>Where ENDING TIME stands on the Debug page: after its seven assists.</summary>
    private const int EndingTimeRow = 7;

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

        // Item select on the pause screen opens the Debug page alone: the options list it nowhere (#4572).
        Press(play, Actions.MenuOther);
        Expect.True(play.Session.Mode is OptionsMenuMode, "item select on the pause screen opens the Debug page");
        for (int row = 0; row < EndingTimeRow; row++)
            Press(play, GameAction.MenuDown);

        Expect.True(new PlayerChoices(play.Session.Configuration).EndingTime is null, "the ending's time is set before it is changed");
        Press(play, GameAction.MenuRight);
        Expect.Equal(0, new PlayerChoices(play.Session.Configuration).EndingTime);
    }

    /// <summary>
    /// The glitch beams follow ENDING TIME on the Debug page, and no more than one is on at a time: the Chainsaw switched
    /// on, then the Spacetime Beam, leaves the Spacetime Beam's beams alone switched on (#4585). They change only what her
    /// weapon fires: nothing she owns or has switched herself changes, so nothing of them is in a save, and switched off
    /// her beams are as they were (#5327).
    /// </summary>
    [Check]
    public void OneGlitchBeamIsOnAtATime()
    {
        GlitchRoom room = GlitchRoom.Open("options_glitch_beams", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        for (int update = 0; !(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The pause screen did not come into use within {Most} updates.");
            play.Step();
        }

        Press(play, Actions.MenuOther);
        Engine.Actors.Inventory inventory = play.Session.Player.Inventory;
        string[] beams = [Equipment.WaveBeam, Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam];
        string On() => string.Join(",", beams.Where(inventory.IsOn));
        string Hers() => $"{string.Join(",", inventory.Owned.Order())} | {string.Join(",", inventory.SwitchedOn.Order())}";
        (string onBefore, string hersBefore) = (On(), Hers());

        // CHAINSAW, two rows past ENDING TIME.
        for (int row = 0; row < EndingTimeRow + 2; row++)
            Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        Expect.Equal($"{Equipment.WaveBeam},{Equipment.Spazer},{Equipment.PlasmaBeam}", On());

        // SPACETIME BEAM, the next row.
        Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        Expect.Equal($"{Equipment.IceBeam},{Equipment.Spazer},{Equipment.PlasmaBeam}", On());
        Expect.False(Assists.GlitchBeams.IsOn(inventory, Assists.GlitchBeams.All[1].Beams), "the Chainsaw is off once the Spacetime Beam is on");
        Expect.Equal(hersBefore, Hers());

        Press(play, GameAction.MenuRight);
        Expect.Equal(onBefore, On());
        Expect.Equal(hersBefore, Hers());
    }

    /// <summary>HYPER BEAM, the row after the glitch beams, makes her beam the hyper beam and back, and changes nothing she owns or has switched herself.</summary>
    [Check]
    public void TheHyperBeamIsSwitchedOnAndOff()
    {
        using GlitchPlay play = OnTheDebugPage("options_hyper_beam");
        Engine.Actors.Inventory inventory = play.Session.Player.Inventory;
        string Hers() => $"{string.Join(",", inventory.Owned.Order())} | {string.Join(",", inventory.SwitchedOn.Order())}";
        string hers = Hers();
        Expect.False(inventory.Can(Abilities.HyperShots), "she begins without it");
        for (int row = 0; row < EndingTimeRow + 1 + Assists.GlitchBeams.All.Count; row++)
            Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        Expect.True(inventory.Can(Abilities.HyperShots) && inventory.Can(Abilities.PlasmaShots), "her beam is the hyper beam");
        Expect.Equal(hers, Hers());
        Press(play, GameAction.MenuRight);
        Expect.False(inventory.Can(Abilities.HyperShots), "and is her own again");
        Expect.Equal(hers, Hers());

        // Given her as the last fight gives it, it is switched off and on all the same.
        DrainedState.GiveHyperBeam(play.Session.Player);
        Press(play, GameAction.MenuRight);
        Expect.False(inventory.Can(Abilities.HyperShots), "the game's gift is held off");
        Press(play, GameAction.MenuRight);
        Expect.True(inventory.Can(Abilities.HyperShots), "and on again");
    }

    /// <summary>A play paused, with the Debug page open over it and the cursor on its first row.</summary>
    /// <param name="room">A name for the room she stands in.</param>
    private static GlitchPlay OnTheDebugPage(string room)
    {
        var play = new GlitchPlay(GlitchRoom.Open(room, 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        for (int update = 0; !(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The pause screen did not come into use within {Most} updates.");
            play.Step();
        }

        Press(play, Actions.MenuOther);
        return play;
    }

    /// <summary>
    /// The Debug page's last row opens the page made of the settings <see cref="ConfigurationAttribute"/>s made, whose rows set
    /// what the player's file keeps by the keys it had: GRAPHICS' first, by their names, FLASHING the first of them, then the lighting's and play's.
    /// </summary>
    [Check]
    public void TheDebugPageOpensThePageMadeOfTheSettings()
    {
        GlitchRoom room = GlitchRoom.Open("options_made", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        for (int update = 0; !(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The pause screen did not come into use within {Most} updates.");
            play.Step();
        }

        Press(play, Actions.MenuOther);
        for (int row = 0; row < EndingTimeRow + 2 + Assists.GlitchBeams.All.Count; row++)
            Press(play, GameAction.MenuDown);
        Press(play, GameAction.Confirm);

        IConfiguration kept = play.Session.Configuration;
        string[] names = [.. new[] { "Graphics", "Lighting", "Gameplay" }.SelectMany(page => ConfiguredSettings.All.Where(setting => setting.Page == page)).Select(setting => setting.Name)];
        int at = 0;
        void Right(string name)
        {
            for (; names[at] != name; at++)
                Press(play, GameAction.MenuDown);
            Press(play, GameAction.MenuRight);
        }

        Right("Flashing");
        Expect.Equal("false", kept["DisplaySettings:Flashing"]);
        Right("VisorLight");
        Expect.Equal("75", kept["DisplaySettings:VisorLight"]);
        Right("FastElevators");
        Expect.Equal("true", kept["PlaySettings:FastElevators"]);
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    /// <param name="play">The play, with the options open.</param>
    /// <param name="action">One of the menus' actions.</param>
    private static void Press(GlitchPlay play, GameAction action)
    {
        play.Step();
        play.Step(action);
    }
}
