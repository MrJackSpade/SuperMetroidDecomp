using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Game.Tools;

namespace Game.Tests.Glitches;

/// <summary>Checks of what the title offers at rest.</summary>
public sealed class TitleMenuChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed: the lit entrance, and room to spare.</summary>
    private const int Most = TitleEntrance.Updates + 400;

    /// <summary>With TAS SYNC on, the title offers MODS and SETTINGS by the game's own X and L, and a press begins (#5099).</summary>
    [Check]
    public void TheTitleOffersModsAndSettingsWithTasSyncOn()
    {
        Expect.Equal(typeof(OptionsMenuMode), LeftFor(ProjectDefinition.Loaded, tasSync: true, asked: Actions.MenuThird).GetType());
        Expect.True(LeftFor(ProjectDefinition.Loaded, tasSync: true, asked: Actions.MenuPageLeft) is ModsMode, "L leads to the mods");
        Expect.Equal(typeof(FileSelectMode), LeftFor(ProjectDefinition.Loaded, tasSync: true, asked: null).GetType());
    }

    /// <summary>With TAS SYNC off the title only begins: the menus' third button and their page button do nothing, and the menus it leads to hold the settings and the mods.</summary>
    [Check]
    public void TheTitleOnlyBeginsWithTasSyncOff()
    {
        foreach (GameAction? asked in (GameAction?[])[Actions.MenuThird, Actions.MenuPageLeft, null])
            Expect.Equal(typeof(SavedGamesMode), LeftFor(ProjectDefinition.Loaded, tasSync: false, asked, thenConfirm: true).GetType());
    }

    /// <summary>In a movie the title offers nothing, the player's TAS SYNC off: the game's own X does nothing, and a press goes to the choice of saved game, as on the cartridge (#5102).</summary>
    [Check]
    public void TheTitleOffersNothingInAMovie()
    {
        using AttractMovieGame movie = AttractMovieGame.Of(ProjectDefinition.Loaded, int.MaxValue, playersTitle: false);
        Expect.Equal(typeof(FileSelectMode), LeftFor(movie, tasSync: false, asked: Actions.MenuThird, thenConfirm: true).GetType());
    }

    /// <summary>A saved game chosen is gone into through black, Zebes coming near first; with less motion asked for, sooner, by the black alone.</summary>
    [Check]
    public void AChosenGameIsGoneIntoThroughBlack()
    {
        int moving = UpdatesInto(reduced: false), still = UpdatesInto(reduced: true);
        Expect.True(moving is > 40 and < 90, $"it takes {moving} updates");
        Expect.True(still < moving, $"it takes {still} updates with less motion, {moving} without");
    }

    /// <summary>How many updates pass from choosing a saved game until its load begins.</summary>
    private static int UpdatesInto(bool reduced)
    {
        using var play = new ModPlaying(static () => new TitleMode(TitleMode.Beginning.AtRest), static _ => { });
        new PlayerChoices(play.Session.Configuration).ReducedMotion = reduced;
        play.Session.Saves.Write(play.Session.Slot, SaveData.Capture(play.Session, "rooms/crateria/landing_site.room", "AtGunship"));
        play.Run(60);
        play.Press(GameAction.Confirm);
        play.Until(static session => session.Mode is SavedGamesMode);
        play.Run(60);
        play.Press(GameAction.Confirm);
        for (int update = 1; update < 200; update++)
        {
            if (play.Session.Mode is not SavedGamesMode)
                return update;
            play.Run(1);
        }

        throw new CheckFailedException("the saved game was never gone into");
    }

    /// <summary>
    /// What <paramref name="definition"/>'s title, its opening cut short, is left for at its rest by the menus' own
    /// input for <paramref name="asked"/>, or by confirm where there is none or <paramref name="thenConfirm"/>; the player's
    /// TAS SYNC as <paramref name="tasSync"/> has it.
    /// </summary>
    /// <param name="definition">The game, the project's own or one played as a movie.</param>
    /// <param name="tasSync">Whether the player's TAS SYNC is on.</param>
    /// <param name="asked">The menus' own intent whose input is pressed; null for none.</param>
    /// <param name="thenConfirm">Whether confirm is pressed after it, the title being still at rest.</param>
    /// <returns>The mode the title gives way to, as it was when the title gave way to it.</returns>
    private static GameMode LeftFor(GameDefinition definition, bool tasSync, GameAction? asked, bool thenConfirm = false)
    {
        string saves = Path.Combine(Path.GetTempPath(), "title-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        new PlayerChoices(options.ConfigurationOf(Game.Settings.SettingNames.Now)).TasSync = tasSync;
        var loop = new GameLoop { Name = "TitleLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        GameSession session = loop.Session;

        session.Step(new GameInput([], []));
        Press(session, GameAction.Confirm);
        StepUntil(session, () => session.Mode is TitleMode { IsAtRest: true }, "the title comes to rest");
        if (asked is { } menus)
        {
            HashSet<string> given = [menus.Name];
            session.Step(InputSample.None with { Down = given, Pressed = given });
            session.Step(new GameInput([], []));
        }

        if (asked is null || thenConfirm)
        {
            Expect.True(session.Mode is TitleMode { IsAtRest: true }, "the title is still at rest");
            Press(session, GameAction.Confirm);
        }

        StepUntil(session, () => session.Mode is not TitleMode, "the title is left");
        GameMode left = session.Mode;

        TestRunner.Stage.RemoveChild(loop);
        loop.Free();
        Directory.Delete(saves, recursive: true);
        return left;
    }

    /// <summary>Presses <paramref name="action"/> for one update, and lets go of it for one.</summary>
    /// <param name="session">The session stepped, on its title.</param>
    /// <param name="action">One of the menus' actions.</param>
    private static void Press(GameSession session, GameAction action)
    {
        session.Step(new GameInput([action], [action]));
        session.Step(new GameInput([], []));
    }

    /// <summary>Plays updates with nothing held until <paramref name="done"/>.</summary>
    /// <param name="session">The session stepped, not at all where it is so already.</param>
    /// <param name="done">What is waited for, asked before each update.</param>
    /// <param name="what">What must be so in the end, for a failure's words.</param>
    private static void StepUntil(GameSession session, Func<bool> done, string what)
    {
        for (int update = 0; update < Most && !done(); update++)
            session.Step(new GameInput([], []));
        Expect.True(done(), what);
    }
}
