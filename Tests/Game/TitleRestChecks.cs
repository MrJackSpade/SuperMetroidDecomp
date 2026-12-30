using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>The title at rest: a press to begin, MODS, SETTINGS and QUIT in its corner, and QUIT asking first.</summary>
public sealed class TitleRestChecks
{
    /// <summary>The title as it rests at first, with no box open.</summary>
    private static readonly TitleRest Offering = default;

    /// <summary>When PRESS START shows, as the game's own assets have it.</summary>
    private static readonly TitleRestData Rest = Engine.Content.ContentLibrary.ForProject().Data<TitleRestData>(TitleRestLook.DataFile);

    /// <summary>The title with the box open that asks whether to quit, NO chosen.</summary>
    private static readonly TitleRest Asking = new(Asking: true);

    /// <summary>Start, confirm or the pointer away from the corner goes to the saved games with the sound of a choice; nothing pressed, or left and right, does nothing.</summary>
    [Check]
    public void StartConfirmOrThePointerAnywhereBeginsAndNothingPressedStays()
    {
        Expect.Equal((Offering, TitleTake.SavedGames, TitleSound.Select), Offering.After(new TitlePress(Start: true), updateOffered: false));
        Expect.Equal((Offering, TitleTake.SavedGames, TitleSound.Select), Offering.After(new TitlePress(Taken: TitleSpot.Elsewhere), updateOffered: false));
        Expect.Equal((Offering, TitleTake.None, TitleSound.None), Offering.After(new TitlePress(), updateOffered: false));
        Expect.Equal((Offering, TitleTake.None, TitleSound.None), Offering.After(new TitlePress(Across: true), updateOffered: false));
    }

    /// <summary>The settings open by their button or by the pointer on them, and still do where the same key asks to go back in that update.</summary>
    [Check]
    public void TheSettingsButtonOpensTheSettingsAndWinsOverGoingBackOnTheKeyTheyShare()
    {
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Settings: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Settings: true, Back: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Taken: TitleSpot.Settings), updateOffered: false).Take);
    }

    /// <summary>MODS opens by its button or by the pointer on it, and its button does nothing with the box open.</summary>
    [Check]
    public void ModsIsOpenedByItsButtonOrThePointerButNotWhileTheBoxAsks()
    {
        Expect.Equal((Offering, TitleTake.Mods, TitleSound.Select), Offering.After(new TitlePress(Mods: true), updateOffered: false));
        Expect.Equal(TitleTake.Mods, Offering.After(new TitlePress(Taken: TitleSpot.Mods), updateOffered: false).Take);
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Mods: true), updateOffered: false));
    }

    /// <summary>QUIT's button, asking to go back, and the pointer on QUIT each open the box with NO chosen, and none leaves the game by itself.</summary>
    [Check]
    public void QuitOrGoingBackAsksFirstWithNoChosen()
    {
        foreach (TitlePress press in new[] { new TitlePress(Quit: true), new TitlePress(Back: true), new TitlePress(Taken: TitleSpot.Quit) })
            Expect.Equal((Asking, TitleTake.None, TitleSound.Select), Offering.After(press, updateOffered: false));
    }

    /// <summary>Confirming in the box as it opens takes NO, and the title rests as before.</summary>
    [Check]
    public void AStrayConfirmInTheBoxClosesItWithoutQuitting()
    {
        Expect.Equal((Offering, TitleTake.None, TitleSound.Select), Asking.After(new TitlePress(Start: true), updateOffered: false));
    }

    /// <summary>Left or right in the box moves to YES with the sound of moving, again moves back to NO, and confirming on YES leaves the game.</summary>
    [Check]
    public void AcrossChoosesYesAndConfirmThenQuits()
    {
        (TitleRest yes, TitleTake take, TitleSound sound) = Asking.After(new TitlePress(Across: true), updateOffered: false);
        Expect.True(yes.YesChosen);
        Expect.Equal(TitleTake.None, take);
        Expect.Equal(TitleSound.Move, sound);
        Expect.Equal(TitleTake.Quit, yes.After(new TitlePress(Start: true), updateOffered: false).Take);
        Expect.False(yes.After(new TitlePress(Across: true), updateOffered: false).Next.YesChosen);
    }

    /// <summary>With YES chosen, going back or QUIT's button closes the box and does not leave the game.</summary>
    [Check]
    public void GoingBackOrQuitAgainClosesTheBoxEvenWithYesChosen()
    {
        var yes = new TitleRest(Asking: true, YesChosen: true);
        Expect.Equal(Offering, yes.After(new TitlePress(Back: true), updateOffered: false).Next);
        Expect.Equal(Offering, yes.After(new TitlePress(Quit: true), updateOffered: false).Next);
        Expect.Equal(TitleTake.None, yes.After(new TitlePress(Back: true), updateOffered: false).Take);
    }

    /// <summary>In the box the pointer pressed on YES leaves the game and on NO closes the box, moved onto YES chooses it, and pressed anywhere else does nothing.</summary>
    [Check]
    public void ThePointerMarksAndTakesTheBoxsChoicesAndElsewhereDoesNothing()
    {
        Expect.Equal(TitleTake.Quit, Asking.After(new TitlePress(Taken: TitleSpot.Yes), updateOffered: false).Take);
        Expect.Equal((Offering, TitleTake.None, TitleSound.Select), Asking.After(new TitlePress(Taken: TitleSpot.No), updateOffered: false));
        Expect.True(Asking.After(new TitlePress(Marked: TitleSpot.Yes), updateOffered: false).Next.YesChosen);
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Marked: TitleSpot.No), updateOffered: false));
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Taken: TitleSpot.Elsewhere), updateOffered: false));
    }

    /// <summary>UPDATE is taken by its button or the pointer while a newer release is offered, and its button does nothing while none is, or with the box open.</summary>
    [Check]
    public void UpdateIsTakenOnlyWhileANewerReleaseIsOffered()
    {
        Expect.Equal(TitleTake.Update, Offering.After(new TitlePress(Update: true), updateOffered: true).Take);
        Expect.Equal(TitleTake.Update, Offering.After(new TitlePress(Taken: TitleSpot.Update), updateOffered: true).Take);
        Expect.Equal(TitleTake.None, Offering.After(new TitlePress(Update: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.None, Asking.After(new TitlePress(Update: true), updateOffered: true).Take);
    }

    /// <summary>With the box open the settings' button changes nothing and makes no sound.</summary>
    [Check]
    public void TheSettingsButtonDoesNothingWhileTheBoxAsks()
    {
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Settings: true), updateOffered: false));
    }

    /// <summary>The corner's words have their buttons' glyphs beside them with a controller connected or on a computer, and none on a phone with no controller.</summary>
    [Check]
    public void TheCornerIsMarkedByTheGamesOwnGlyphsExceptByTouchAlone()
    {
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: true, mobile: true));
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: true, mobile: false));
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: false, mobile: false));
        Expect.Equal(TitleMark.None, TitleRest.MarkOf(controllerConnected: false, mobile: true));
    }

    /// <summary>PRESS START is unseen for its wait, half seen half way through its fade, whole at the fade's end, and from then on shown and hidden by turns.</summary>
    [Check]
    public void PressStartIsUnseenAtFirstThenFadesInThenBlinks()
    {
        Expect.Equal(0f, TitleRestLook.PromptAlpha(Rest, 0));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(Rest, Rest.PromptWait));
        float half = TitleRestLook.PromptAlpha(Rest, Rest.PromptWait + Rest.PromptFadeIn / 2);
        Expect.True(half > 0.4f && half < 0.6f);
        int blinking = Rest.PromptWait + Rest.PromptFadeIn;
        Expect.Equal(1f, TitleRestLook.PromptAlpha(Rest, blinking));
        Expect.Equal(1f, TitleRestLook.PromptAlpha(Rest, blinking + Rest.PromptShown - 1));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(Rest, blinking + Rest.PromptShown));
        Expect.Equal(1f, TitleRestLook.PromptAlpha(Rest, blinking + Rest.PromptShown + Rest.PromptHidden));
    }

    /// <summary>The corner is as much seen as PRESS START until both are whole, and is still whole when PRESS START is first hidden.</summary>
    [Check]
    public void TheCornerFadesInWithPressStartAndThenStaysWithoutBlinking()
    {
        int blinking = Rest.PromptWait + Rest.PromptFadeIn;
        foreach (int age in new[] { 0, Rest.PromptWait, Rest.PromptWait + Rest.PromptFadeIn / 2, blinking })
            Expect.Equal(TitleRestLook.PromptAlpha(Rest, age), TitleRestLook.CornerAlpha(Rest, age));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(Rest, blinking + Rest.PromptShown));
        Expect.Equal(1f, TitleRestLook.CornerAlpha(Rest, blinking + Rest.PromptShown));
    }
}
