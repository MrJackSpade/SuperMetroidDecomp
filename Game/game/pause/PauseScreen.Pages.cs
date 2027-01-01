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

/// <content>
/// Turning between the pages: the ring they are turned through, the turn's fade and slide, the objectives page, and the turns to and from the options.
/// </content>
public partial class PauseScreen
{
    /// <summary>The page that lists a randomizer game's objectives.</summary>
    private PauseObjectives Objectives => _objectives ??= new PauseObjectives(Session, ScreenData().Objectives);

    /// <summary>What <see cref="Objectives"/> made; null until it is first asked for.</summary>
    private PauseObjectives? _objectives;

    /// <summary>The page of the scan log.</summary>
    private PauseLog Log => _log ??= new PauseLog(Session, OptionsDress, Sound);

    /// <summary>What <see cref="Log"/> made; null until it is first asked for.</summary>
    private PauseLog? _log;

    /// <summary>Whether the ring has the scan log: for a Samus with the scanner, where the area has a map, whose frame the page is laid in.</summary>
    private bool HasLog => Log.Any && _mapPage is { HasMap: true };

    /// <summary>The slide of a page turned: whether the page showing is held to slide away, which way, and how far the page turned to has slid in.</summary>
    private readonly PauseSlide _slide = new();

    /// <summary>
    /// The turn of a page, or the switch of the map to another area's: how far it has got, and the darkness the pages
    /// turn under; null before the screen is entered.
    /// </summary>
    private PauseTurn? _turn;

    /// <summary>The turn of a page, which the screen has once it is entered.</summary>
    private PauseTurn Turn() => _turn ?? throw NotShown();

    /// <summary>
    /// Begins the switch of the map page to the map of <paramref name="area"/> (#3032), as VARIA's is: the cursor's
    /// sound, the page darkening as for a turn, the other map put in its place, and the page brightening again.
    /// </summary>
    /// <param name="area">The name of the area switched to, one <see cref="PauseMap.NextArea"/> gave.</param>
    private void BeginAreaSwitch(string area)
    {
        Sound(sounds => sounds.Move);
        Turn().BeginAreaSwitch(area);
    }

    /// <summary>The page of this screen whose button is lit: the equipment for any but the map and the objectives.</summary>
    private Page LitPage => _lit switch { Named.Map => Page.Map, Named.Objectives => Page.Objectives, Named.Log => Page.Log, _ => Page.Equipment };

    /// <summary>The page the ring begins with: the map, or the equipment where the area has none.</summary>
    private Named FirstPage => _mapPage is { HasMap: true } ? Named.Map : Named.Equipment;

    /// <inheritdoc/>
    /// <remarks>The pointer pressed on the middle of the options page's bar, its EXIT and START (#4848).</remarks>
    public bool LeavesFromOptions(GameInput input) => PressedOn(input, _optionsSides?.Exit);

    /// <summary>From the options, R turns forward and L back, with the sound of a page turning.</summary>
    /// <param name="input">What the player presses on this update of the options, by button or by pointer.</param>
    /// <returns>True for forward, false for back, null where neither was asked for.</returns>
    public bool? TurnsFromOptions(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        bool forward = input.WasPressed(Actions.MenuPageRight) || PressedOn(input, _optionsSides?.Right);
        if (!forward && !input.WasPressed(Actions.MenuPageLeft) && !PressedOn(input, _optionsSides?.Left))
            return null;
        Sound(sounds => sounds.Page);
        ShowPressed(forward ? _optionsSides?.Right : _optionsSides?.Left);
        return forward;
    }

    /// <summary>
    /// The turn from the options, which have darkened as a page does, goes on as a turn of this screen's pages: the page
    /// turned to is put in place over a black update and brightens. Forward is the objectives where the game has any, else the
    /// map, or the equipment where the area has no map; back is the equipment; with neither, the page the options were turned to from.
    /// </summary>
    /// <param name="forward">Whether they were turned forward from or back; null where they were closed without a turn.</param>
    /// <returns>This screen, which takes the updates again.</returns>
    public GameMode TurnedFromOptions(bool? forward)
    {
        _mosaic?.CoverOptions(0);
        _lit = (forward, _pageShown) switch
        {
            (true, _) => Objectives.Any ? Named.Objectives : FirstPage,
            (false, _) when HasLog => Named.Log,
            (null, Page.Log) => Named.Log,
            (false, _) or (null, Page.Equipment) => Named.Equipment,
            (null, Page.Objectives) => Named.Objectives,
            _ => Named.Map,
        };
        ShowFrame();
        if (_slide.Held)
        {
            // The options held slide away as the page is put in place at once, lit.
            if (_lit == Named.Equipment)
                EquipmentPage().ChooseFirst();
            ShowPage(LitPage);
            Turn().EndLit();
            StartSlide();
            return this;
        }

        Turn().LoadUnderBlack();
        return this;
    }

    /// <inheritdoc/>
    public GameMode Uncovered()
    {
        // The page never went: only the buttons are its own again, in what may be another language.
        _lit = _pageShown switch
        {
            Page.Objectives => Named.Objectives,
            Page.Equipment => Named.Equipment,
            Page.Log => Named.Log,
            _ => Named.Map,
        };
        ShowFrame();
        // The objectives and the log are words, which may be another language's now.
        if (_pageShown is Page.Objectives or Page.Log)
            ShowPage(_pageShown);
        return this;
    }

    /// <inheritdoc/>
    public GameMode ClosedOver()
    {
        ShowRoom(false);
        ShowLeaving();
        BeginLeaving();
        return this;
    }

    /// <inheritdoc/>
    public Menus.PageFade PageFade
    {
        get
        {
            PauseFadeData fade = Data().Fade;
            return new Menus.PageFade(fade.Levels, FadeWait, fade.PageOutWait, FadeStep, Moves ? (float)ScreenData().Mosaic.BlocksDarkness : 1);
        }
    }

    /// <summary>
    /// Start on the options leaves for play: the screen is dark from the options' own fade, so the pause goes straight
    /// to restoring play under the dark, the leave's sound heard, and brightens into it (#4571).
    /// </summary>
    public GameMode ResumesPlayFromOptions()
    {
        Sound(sounds => sounds.Leave);
        BeginFade(dark: Session.Darkness.Levels);
        _mosaic?.LeaveFromOptions();
        Doing = Phase.Restoring;
        return this;
    }

    /// <summary>
    /// Begins the turn to the page after the one showing, or before it, where there is one: the page showing begins to darken, and its button is lit as the other page is put
    /// in place under the black, so that the bar changes with the page and not before it.
    /// </summary>
    /// <param name="forward">Whether it is turned to by R, the page then sliding that way, or by L.</param>
    private void BeginPageTurn(bool forward)
    {
        (Named? left, Named? right) = Sides(_lit);
        if ((forward ? right : left) is not { } page)
            return;
        Sound(sounds => sounds.Page);
        _lit = page;
        ShowPressed(forward ? _sides?.Right : _sides?.Left);

        if (Moves)
        {
            Turn().Press();
            _slide.Toward(forward);
        }
        else
        {
            Turn().BeginFadeOut();
        }
    }

    /// <summary>
    /// Holds the screen as it shows, to slide away to the side the page is turned toward as the page turned to is put in
    /// place, the bar along the bottom changing with it. The strip across the top of play stays put where it is on both
    /// pages: <paramref name="keepsTop"/>.
    /// </summary>
    /// <param name="forward">Whether the page is turned forward, by R, or back.</param>
    /// <param name="keepsTop">Whether the strip across the top is left out of the slide; not where a page without it is turned to or from.</param>
    private void HoldForSlide(bool forward, bool keepsTop)
    {
        ScreenMotion motion = _motion ?? throw NotShown();
        float line = (_sides?.Exit ?? _optionsSides?.Exit) is { } bar ? bar.GetGlobalTransformWithCanvas().Origin.Y : float.MaxValue;
        float top = keepsTop ? StripBottom() : 0;
        motion.Hold(line, top);
        _slide.Hold(forward);
    }

    /// <summary>
    /// Where the strip across the top of play ends, in the picture's pixels from its top: none where play shows none. It
    /// shows on the pause screen as in play, and is kept still as the screen moves.
    /// </summary>
    private float StripBottom() =>
        _playing.Hud is Hud { Visible: true } hud ? (hud.GetFinalTransform() * new Vector2(0, hud.StripHeight)).Y : 0;

    /// <summary>Slides the screen held away, where one is held, and says whether it was.</summary>
    private bool StartSlide()
    {
        if (!_slide.Held)
            return false;
        (_motion ?? throw NotShown()).Slide(_slide.Forward, SlideUpdates);
        _slide.Begin(SlideUpdates);
        return true;
    }

    /// <summary>How many updates a page takes to slide away and the next to slide in.</summary>
    private int SlideUpdates => ScreenData().SlideUpdates;

    /// <inheritdoc/>
    public bool HoldsForSlide(bool forward)
    {
        if (!Moves)
            return false;
        HoldForSlide(forward, keepsTop: false);
        return true;
    }

    /// <inheritdoc/>
    public bool Slides => _slide.Held || (_motion?.Slides ?? false);

    /// <summary>
    /// Plays one update of a page being turned (<see cref="PauseTurn.Step"/>), and says what it comes to, or nothing where
    /// no page is being turned.
    /// </summary>
    private InUse? StepPageTurn() => Turn().Step() switch
    {
        PauseTurn.Comes.ToNothing => (InUse?)null,
        PauseTurn.Comes.ToOptions => InUse.TurnsToOptions,
        _ => InUse.Stays,
    };

    /// <summary>Plays an update of a page sliding in, where one still is, and says whether one was.</summary>
    private bool StepSlideIn() => _slide.StepIn();

    /// <summary>Holds the screen as drawn last, the pressed side lit, to slide away the way the page is turned.</summary>
    private void HoldPressedForSlide() => HoldForSlide(_slide.Forward, keepsTop: _lit != Named.Options);

    /// <summary>
    /// Puts the page turned to in place, as a turn comes to it, and says how: the options take the updates themselves;
    /// any other page is shown, to slide in where the screen is held to slide or else to brighten.
    /// </summary>
    /// <param name="switchingTo">The area whose map the map page is switching to; empty where a page is turned.</param>
    private PauseTurn.Put PutInPlace(string switchingTo)
    {
        if (_lit == Named.Options)
        {
            // The options show at once under the slide.
            StartSlide();
            _slide.EndIn();
            return PauseTurn.Put.Options;
        }

        if (switchingTo.Length > 0)
        {
            MapPage().Show(switchingTo);
            ShowFrame();
        }
        else
        {
            ShowFrame();
            if (_lit == Named.Equipment)
                EquipmentPage().ChooseFirst();
        }

        ShowPage(LitPage);
        return StartSlide() ? PauseTurn.Put.Sliding : PauseTurn.Put.UnderBlack;
    }

    /// <summary>
    /// The pages L and R turn through, in order: the map where the area has one, the equipment, the scan log for a Samus with the scanner, the options (#4438), and the
    /// objectives in a game with any (#5068). Where L is the settings' own (<see cref="SettingsBar"/>) the options are not among them.
    /// </summary>
    private List<Named> Ring()
    {
        List<Named> ring = [Named.Equipment];
        if (_mapPage is { HasMap: true })
            ring.Insert(0, Named.Map);
        if (HasLog)
            ring.Add(Named.Log);
        BarNow.AddOptions(ring);
        if (Objectives.Any)
            ring.Add(Named.Objectives);
        return ring;
    }

    /// <summary>
    /// What L and R turn to from the page <paramref name="lit"/>: the pages before and after it round the ring; or,
    /// where L is the settings' own, the settings, and the next page round, none where there is but one.
    /// </summary>
    private (Named? Left, Named? Right) Sides(Named lit)
    {
        List<Named> ring = Ring();
        int at = ring.IndexOf(lit);
        Named next = ring[(at + 1) % ring.Count];
        return BarNow.Sides(ring, at, next);
    }

    /// <summary>Shows the page that lists the game's objectives (<see cref="PauseObjectives"/>, #5068), in the opening the map shows through.</summary>
    private void ShowObjectives()
    {
        Node2D page = _page ?? throw NotShown();
        OpeningData opening = Data().Map.Opening;
        Objectives.Show(page, new Rect2(opening.X, opening.Y, opening.Width, opening.Height), Backdrop);
    }

    /// <summary>Shows the page of the scan log, in the opening the map shows through, as wide as the map's.</summary>
    private void ShowLog()
    {
        OpeningData opening = Data().Map.Opening;
        Box gap = ScreenData().Objectives.NameGap;
        Log.Show(_page ?? throw NotShown(), new Rect2I(gap.Left, gap.Top, gap.Width, gap.Height),
            new Rect2I(opening.X - _wideBy, opening.Y, opening.Width + 2 * _wideBy, opening.Height), Backdrop);
    }

    /// <summary>Shows one of this screen's pages.</summary>
    /// <param name="shown">The page to show, in place of the one showing.</param>
    private void ShowPage(Page shown)
    {
        bool map = shown == Page.Map;
        Node2D page = _page ?? throw NotShown();
        _pageShown = shown;
        foreach (Node child in page.GetChildren())
        {
            page.RemoveChild(child);
            child.QueueFree();
        }

        EquipmentPage().Cleared();
        MapPage().ShowOrHide(map);
        ShowWide();
        if (map)
        {
            MapPage().PlaceIndicator();
            return;
        }

        if (shown == Page.Objectives)
        {
            ShowObjectives();
            return;
        }

        if (shown == Page.Log)
        {
            ShowLog();
            return;
        }

        // The selector begins again on its first look each time the page is come to.
        EquipmentPage().RestartSelector();
        EquipmentPage().Show();
    }
}
