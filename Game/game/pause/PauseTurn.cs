using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The turn of the pause screen from one page to another, or of its map page to the map of another area: how far it
/// has got, and the darkness the pages turn under. The page showing darkens a level after each wait, the other is put
/// in place over one black update, and that brightens a level after each wait; where the screen slides its pages, the
/// page is put in place at once and slides in. What a page is, and how one is held and slid, are the pause screen's.
/// </summary>
/// <param name="fade">The darkness a page turns under, drawn over the pages alone.</param>
/// <param name="levels">How many levels of darkness a page's fade has, from its data.</param>
/// <param name="pace">The pace of the fade now: the waits before each step out and in, and how many levels a step goes.</param>
/// <param name="slidesIn">Plays an update of a page sliding in, where one is, and says whether one was.</param>
/// <param name="holdForSlide">Holds the screen as it shows, the pressed side lit, to slide away.</param>
/// <param name="putInPlace">Puts the page turned to in place, or the map of the area named where that is not empty, and says how.</param>
internal sealed class PauseTurn(ScreenFade fade, int levels, Func<Menus.PageFade> pace, Func<bool> slidesIn, Action holdForSlide, Func<string, PauseTurn.Put> putInPlace)
{
    /// <summary>How far a turn from one page to the other has got.</summary>
    private enum Stage
    {
        /// <summary>No page is being turned, though one just turned to may still be sliding in.</summary>
        None,

        /// <summary>The side of the bar pressed is drawn lit for an update before the page slides away.</summary>
        Pressed,

        /// <summary>The page showing darkens, a step after each of its waits.</summary>
        FadingOut,

        /// <summary>The page turned to, or the map switched to, is put in place under the black.</summary>
        Loading,

        /// <summary>The page put in place brightens, a step after each of its waits.</summary>
        FadingIn,
    }

    /// <summary>How the pause screen put the page turned to in place.</summary>
    internal enum Put
    {
        /// <summary>It is the options, which take the updates from here.</summary>
        Options,

        /// <summary>The page is in place and slides in, lit.</summary>
        Sliding,

        /// <summary>The page is in place under the black, to brighten.</summary>
        UnderBlack,
    }

    /// <summary>What an update of the turn comes to.</summary>
    internal enum Comes
    {
        /// <summary>No page is being turned, and none is sliding in.</summary>
        ToNothing,

        /// <summary>The page goes on turning, and nothing is taken from the player.</summary>
        ToTurning,

        /// <summary>The turn has come to the options, which are now to be laid over the screen.</summary>
        ToOptions,
    }

    /// <summary>How far the turn of a page, or the switch of the map to another area's, has got.</summary>
    private Stage _stage;

    /// <summary>How dark the page is as it turns, from 0, not at all, to the fade's levels, black.</summary>
    private int _dark;

    /// <summary>How many more updates the page's fade waits before its next step.</summary>
    private int _waitLeft;

    /// <summary>The area whose map a turn of the map page is switching to; empty while none is.</summary>
    private string _switchingTo = "";

    /// <summary>Whether a page is being turned; one only sliding in is not.</summary>
    internal bool IsTurning => _stage != Stage.None;

    /// <summary>How much the darkness the pages turn under takes away of them now: none to all (1).</summary>
    internal float Covering => fade.Covering;

    /// <summary>Shows the page as dark as its turn has it.</summary>
    internal void ShowDarkness() => fade.Cover(_dark, levels);

    /// <summary>Begins a turn that slides: the side of the bar pressed is drawn lit for an update first.</summary>
    internal void Press() => _stage = Stage.Pressed;

    /// <summary>Begins the darkening of the page showing, as a turn of the page begins.</summary>
    internal void BeginFadeOut()
    {
        _stage = Stage.FadingOut;
        (_dark, _waitLeft) = (0, pace().OutWait);
    }

    /// <summary>Begins the switch of the map page to the map of <paramref name="area"/>: the page darkens as for a turn.</summary>
    /// <param name="area">The name of the area switched to.</param>
    internal void BeginAreaSwitch(string area)
    {
        _switchingTo = area;
        BeginFadeOut();
    }

    /// <summary>Forgets any switch of the map page that was begun.</summary>
    internal void ForgetSwitch() => _switchingTo = "";

    /// <summary>Has the page turned to put in place on the next update of the turn, as dark as the screen now is.</summary>
    internal void Load() => _stage = Stage.Loading;

    /// <summary>Has the page turned to put in place on the next update of the turn, under the black.</summary>
    internal void LoadUnderBlack()
    {
        (_stage, _dark) = (Stage.Loading, levels);
        ShowDarkness();
    }

    /// <summary>Ends the turn with the page lit.</summary>
    internal void EndLit()
    {
        (_stage, _dark) = (Stage.None, 0);
        ShowDarkness();
    }

    /// <summary>
    /// Plays one update of a page being turned, and says what it comes to: the page showing darkens a level after each
    /// wait, the other page is put in place over one black update, and that brightens a level after each wait. The
    /// options are a page put in place as the others are, and brighten by themselves.
    /// </summary>
    /// <returns>What the update comes to.</returns>
    internal Comes Step()
    {
        switch (_stage)
        {
            case Stage.None:
                // A page sliding in is still being turned to: nothing is taken from the player until it is in place, or
                // the button that turned it, still held, would turn on round the ring at once.
                return slidesIn() ? Comes.ToTurning : Comes.ToNothing;

            case Stage.Pressed:
                // The screen as drawn last, the pressed side lit, slides away.
                holdForSlide();
                goto case Stage.Loading;

            case Stage.FadingOut:
                if (StepFade(darker: true, pace().OutWait))
                    _stage = Stage.Loading;
                return Comes.ToTurning;

            case Stage.Loading:
                switch (putInPlace(_switchingTo))
                {
                    case Put.Options:
                        // The options take the updates from here, and show at once under the slide.
                        _stage = Stage.None;
                        return Comes.ToOptions;

                    case Put.Sliding:
                        _switchingTo = "";
                        _stage = Stage.None;
                        return Comes.ToTurning;

                    default:
                        _switchingTo = "";
                        _stage = Stage.FadingIn;
                        _waitLeft = pace().Wait;
                        return Comes.ToTurning;
                }

            case Stage.FadingIn:
                if (StepFade(darker: false, pace().Wait))
                    _stage = Stage.None;
                return Comes.ToTurning;

            default:
                throw new InvalidOperationException($"A page of the pause screen is being turned as {_stage}, which is no way to turn one.");
        }
    }

    /// <summary>Plays one update of the fade of a page being turned, and says whether it is done.</summary>
    /// <param name="darker">Whether the page goes toward black, or away from it.</param>
    /// <param name="wait">How many updates are waited after each step before the next.</param>
    /// <returns>True once the page is as dark, or as lit, as the fade goes.</returns>
    private bool StepFade(bool darker, int wait)
    {
        if (_waitLeft > 0)
        {
            _waitLeft--;
        }
        else
        {
            int step = pace().Step;
            _waitLeft = wait;
            _dark = Math.Clamp(_dark + (darker ? step : -step), 0, levels);
            ShowDarkness();
        }

        return _dark == (darker ? levels : 0);
    }
}
