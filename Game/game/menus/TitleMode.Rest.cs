using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;
using Game.Demos;

namespace Game.Menus;

/// <content>
/// The title at rest: coming to it, what the player's presses there take, and where the copyright stands.
/// </content>
public partial class TitleMode
{
    /// <summary>
    /// Plays one update at rest, but in a movie (<see cref="TitleRest"/>): the game's own Y, X,
    /// Select and R are read from the buttons bound to them, so that the corner's marks name what is pressed. Says what
    /// the title goes on to do, if it leaves.
    /// </summary>
    /// <param name="input">The update's input: presses, the buttons behind them and the pointer are read.</param>
    /// <returns>What it is to do from now on; null to stay at rest.</returns>
    private Doing? StepRest(GameInput input)
    {
        TitleRestLook look = _look ?? throw NotShown();
        string? update = _release.NewerRelease?.Version;
        // Where the look has no corner the title offers to begin alone, and what the corner's buttons did is in the menus.
        bool offers = look.OffersCorner, updateOffered = offers && update is not null;
        look.Step(_rest, update);
        if (look.StepOver(input))
        {
            // The title is left alone anew once the look has done asking.
            _idle = 0;
            return null;
        }

        TitleSpot? over = look.SpotOf(input.Pointer);
        (int? marks, bool takes) = input.Pointer.Asks(over is { } spot ? (int)spot : null);
        TitleSpot? taken = takes ? over : null;

        // A tap on a button flashes it, and takes it once the flash has played (#4838); a tap anywhere else begins at once.
        bool button = taken is not null and not TitleSpot.Elsewhere;
        if (button && input.Pointer.Tapped)
            _tapped = taken;
        if (_tapTake.Taken(button, input.Pointer.Tapped, () => look.Flash(taken ?? TitleSpot.Elsewhere)))
            taken = button && !input.Pointer.Tapped ? taken : _tapped;
        else if (button)
            taken = null;

        // A button that confirms or starts as well begins, whatever else of the menus' it gives.
        var press = new TitlePress(
            Start: input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause), Back: input.AsksBack,
            Mods: offers && Actions.AsksInMenu(input, Actions.MenuPageLeft), Settings: offers && Actions.AsksInMenu(input, Actions.MenuThird),
            Quit: offers && Actions.AsksInMenu(input, Actions.MenuOther), Update: offers && Actions.AsksInMenu(input, Actions.MenuFourth),
            Across: input.WasAsked(GameAction.MenuLeft) || input.WasAsked(GameAction.MenuRight),
            Taken: taken, Marked: marks is null ? null : over);
        (TitleRest next, TitleTake take, TitleSound sound) = _rest.After(press, updateOffered);
        // The pointer moved, as a player choosing with it moves it, is not being left alone.
        if (input.Pointer.Moved)
            _idle = 0;
        if (sound != TitleSound.None)
        {
            _idle = 0;
            MenuSound(sound == TitleSound.Move ? menu => menu.MoveSound : menu => menu.SelectSound);
        }

        if (next != _rest)
        {
            _rest = next;
            look.Show(_rest, update);
        }

        switch (take)
        {
            case TitleTake.SavedGames:
                return Doing.ToSavedGames;
            case TitleTake.Mods:
                return Doing.ToMods;
            case TitleTake.Settings:
                return Doing.ToSettings;
            case TitleTake.Quit:
                return Doing.ToQuit;
            case TitleTake.Update:
                // The release's page opens in the web browser; the title stays as it is.
                OS.ShellOpen(_release.NewerRelease?.Page ?? throw new InvalidOperationException("UPDATE is taken with no newer release."));
                return null;
            default:
                return null;
        }
    }

    /// <summary>
    /// Puts the title at its rest: the floor at its own size, and the title and the copyright over it. Come to rest
    /// by itself, the copyright keeps the look its fade had reached; rebuilt after a skip, or as a demo comes back, it
    /// shows its fade's last look at once.
    /// </summary>
    /// <param name="rebuilt">False only where the opening has run out into it.</param>
    private void Rest(bool rebuilt)
    {
        TitleData data = Data();
        _doing = Doing.Resting;
        _idle = 0;
        ClearCard();
        TurningFloor floor = _floor ?? throw NotShown();
        floor.Visible = true;
        floor.Turn(0, data.FloorPerPixel.ToDisplay(), Place(data.FloorCentre), Place(data.FloorScroll));
        // The title rests in the colours its fade ends on.
        CinematicSprite logo = _logo ?? throw NotShown();
        logo.Visible = true;
        ShowFaded(logo, _logoFade, data.Opening.Logo);
        if (_rebirth is { } rebirth)
        {
            rebirth.Visible = true;
            ShowFaded(rebirth, _rebirthFade, data.Opening.Logo);
        }

        TitleCopyright copyright = _copyright ?? throw NotShown();
        copyright.Visible = true;
        if (rebuilt)
            ShowFaded(copyright, _copyrightFade, data.Opening.Copyright);

        // What it offers shows as the title rests.
        _look?.Show(_rest = default, _release.NewerRelease?.Version);
    }

    /// <summary>
    /// Stands the copyright in the display's bottom left corner, wherever its edges lie, where the title offers its own
    /// corner of buttons (<see cref="TitleRestLook"/>), leaving the middle of the screen to PRESS START; in a movie
    /// it stays where the cartridge has it.
    /// </summary>
    private void PlaceCopyright()
    {
        if (_look is not { } look || _copyright is not { } copyright || !copyright.IsInsideTree())
            return;
        copyright.Position = look.BottomLeftOf(ScreenLayer.WholeDisplayAround(copyright), copyright.Ink).ToDisplay();
    }
}
