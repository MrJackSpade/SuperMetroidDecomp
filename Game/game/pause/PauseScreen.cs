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
/// The pause screen, laid over play. Play goes on while the screen darkens for it and again while the screen
/// brightens after it: through both this steps play itself, without the pause button, and gives way at once to
/// whatever play hands over to, but for a door or the time up begun on the last update of either, which go on as the
/// cartridge's do. Between them every sound stops, the screen is black for an update, the pause
/// screen brightens, is used, and darkens, and the screen is black for an update more. The strip across the top of
/// play stays over it throughout.
/// It has two pages. The map page shows the map of the area Samus is in, through the opening of the page's frame;
/// the directions move it. The equipment page shows what she owns, each thing lit when it is switched on, with a
/// selector on one of them that the directions move, and confirm switches the thing the selector is on once it has
/// moved, so a press on the update it moves switches what it moved onto. Her reserves are there too: whether they
/// refill by themselves, and, when they do not, a line on which confirm starts them pouring into her energy, which
/// then goes on by itself until she is full or they are empty and leaves them empty either way. Angle up turns from
/// the map to the equipment, angle down back, and pause leaves, each once it has been held a while.
/// The pointer (#4627) marks the thing on the equipment page it moves onto, as the directions move the selector there,
/// and switches the one it presses, as confirm does; and pressed on a side of the bar it turns to the page that side
/// names, as L and R do.
/// </summary>
/// <remarks>
/// Its data gives its "backdrop" colour; the picture behind everything for each area ("backdrops"); the pictures
/// of its "frame"; its three "buttons" ("map", "exit", "samus"), each "lit" or "dim"; the "options_page", the pieces
/// the options page is drawn with as a page of this screen (<see cref="Menus.IPageRing.OptionsDress"/>, #4692): the
/// "frame" and the "title" gap of its name, the colour of its "letters", the equipment page's "box" and the field of
/// its "heading", the "label" "lit" and "dim" (each its "bullet" alone and the colours of its "field" and its
/// "letters"), the "brackets" ("open", "close"), a
/// slider's "knob", and the "selector"; its "fade" (how
/// many "levels" of darkness there are, the updates it waits before each step of a fade ("wait"), and before each step of the
/// fade out of a page ("page_out_wait")); "held_repeat_delay", the updates the buttons held must stay the same
/// before one of them turns the page or leaves, on the update after; its "map", a plane behind the
/// page that the directions move: the size of a "cell" and of the screen ("screen_width", "screen_height"); the
/// "opening" of the frame it shows through ("x", "y", "width", "height", in the backdrop's picture); the edges of the part of the screen its bounds are kept
/// to ("left_edge", "right_edge", "top_edge", "bottom_edge"); how it first lies ("centre_column", across which the
/// middle of what shows is put; "centre_line" and "row_middle_above_centre", down; "here_leftmost",
/// "here_rightmost" and "here_top", which the sign of where Samus is must not lie beyond; "lowest_map_top"); the
/// cells its bounds are taken to be while none of it shows ("unrevealed"); the most pixels an update it moves
/// ("scroll_top_speed") and how often its speed changes ("scroll_speed_every"), as VARIA's smooth map controls
/// move it (#3032); the "highlight" its arrows are coloured by (the "updates" each of its looks lasts, the
/// first of them "first_updates" the first time; it goes round on every update the screen is in use, and sounds
/// each time it comes round); the "arrows" that show which ways it can be moved ("left", "right", "up", "down",
/// each a place and its "pictures", one for each look of the highlight); and "indicator", the timeline of the sign of where Samus is, its pictures placed from
/// the corner of her cell; the "area_folder" of the areas' maps; the "switched_areas" the map page switches between,
/// in order (#4521); its "sounds" ("move", "switch", "mode", "page",
/// "leave", "scroll", "highlight", "pour", and "pour_every", the updates from one pouring sound to the next); and its
/// "equipment" page: the "base" picture, the "hyper" beam's picture, the groups of equipment it keeps "apart" (one
/// of a group switched on from its own column switches the others off), the "controls" (each by the equipment it
/// switches, the "side" of the page it is on, the "group" it is in ("beams", "suits" or "boots", each a column the
/// selector moves along, in the order given), its picture switched "on" and "off" with where that goes, and the
/// place of its "selector"), the "selector" (the "updates" each of its looks lasts, the first of them
/// "first_updates" each time the page is come to, and its "looks" for "reserves", "beams", "suits" and "boots":
/// for each look a picture and where its corner lies from the selector's place), the suit the selector goes to
/// from the beams when it is sent right ("beams_right_enters"), the
/// "wireframes" of her suit by whether she wears the Varia suit and the high jump boots ("plain", "hi_jump", "varia",
/// "varia_hi_jump"), shown in the colouring her colours file gives the suit she is seen in, and her "reserve": the
/// pictures shown with none
/// ("absent", "arrow_none"), and with some the "tank", the "arrow" (dim; "arrow_lit" while the selector is on the
/// pouring line; and "arrow_pulse" while it is on the line of how they refill and they refill by themselves: its
/// place and "pictures", each shown "updates_each" updates of the game's clock in turn), the "bar" (a little tank for each she has:
/// the pictures of a "full" one, of one by how many steps full it is ("fills", from none), and of the "end_cap"
/// after the last; their "places"; the energy a step of a tank is ("energy_per_step");
/// and that a tank fewer than "flicker_below_steps" steps full shows its next step on and off, "flicker_updates"
/// each way), the mode ("auto", "manual"), three "digits"
/// (each a place and ten pictures), the places of the selector on its two lines ("mode_selector",
/// "transfer_selector") and how much pours an update ("pour_per_update"); and the "panels" mods lay on it, whose words, as
/// any of the screen's, may write the figures of the game so far (<see cref="Figures"/>).
/// Every picture is given with where its corner goes.
/// </remarks>
public partial class PauseScreen : GameMode, Menus.IPageRing, IStepsBeneath, IStepsCovered, Engine.Core.ITakes<PauseHeldButtons>, Engine.Core.ITakes<ElevatorJourney>, Engine.Core.ITakes<Assists.TesterAssists>
{
    /// <summary>The session's buttons held from one pause to the next, handed as this is made.</summary>
    private PauseHeldButtons _heldButtons = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<PauseHeldButtons>.Take(PauseHeldButtons service) => _heldButtons = service;

    /// <summary>The session's elevator's journey, handed as this is made.</summary>
    private ElevatorJourney _journey = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ElevatorJourney>.Take(ElevatorJourney service) => _journey = service;

    /// <summary>The session's tester's assists, handed as this is made.</summary>
    private Assists.TesterAssists _assists = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <summary>What the pause is doing.</summary>
    internal enum Phase
    {
        /// <summary>Play goes on, an update at a time, as the screen darkens over it.</summary>
        Darkening,

        /// <summary>The one black update on which every sound is stopped and the screen is built.</summary>
        Preparing,

        /// <summary>The pause screen brightens out of the black; nothing is taken from the player yet.</summary>
        FadingIn,

        /// <summary>The player has the use of it: its pages, its map and its selector.</summary>
        InUse,

        /// <summary>It has been left, and darkens to black.</summary>
        FadingOut,

        /// <summary>The one black update on which the screen is taken away and play is put back as it was.</summary>
        Restoring,

        /// <summary>Play goes on, an update at a time, as the screen brightens over it.</summary>
        Brightening,
    }

    /// <summary>
    /// What an update of the screen in use comes to: it stays, it is left, the options are put in place over the black
    /// update of a turn to them, or it opens the debug page.
    /// </summary>
    private enum InUse
    {
        /// <summary>The screen goes on being used, or its page goes on turning.</summary>
        Stays,

        /// <summary>The player has asked to go back to play, and the screen begins to darken.</summary>
        Leaves,

        /// <summary>A turn has come to the options, which are now to be laid over this screen.</summary>
        TurnsToOptions,

        /// <summary>Item select was pressed: the tester's debug page is to be laid over this screen.</summary>
        OpensDebug,
    }

    /// <summary>This screen's own pages: those of the ring but the options, which are the options menu's.</summary>
    private enum Page
    {
        /// <summary>The map of an area, which the directions move about; there is none in a room of no area.</summary>
        Map,

        /// <summary>What she owns, with the selector that switches it on and off, and her reserves.</summary>
        Equipment,

        /// <summary>The list of a randomizer game's objectives, which nothing can be done on but turn and leave.</summary>
        Objectives,

        /// <summary>The scan log, for a Samus with the scanner.</summary>
        Log,
    }

    /// <summary>
    /// A page of the ring L and R turn through: the page the bar is lit for, and the page a side of the bar names, which
    /// its button turns to. A side of the bar is called by its page's name here.
    /// </summary>
    private enum Named
    {
        /// <summary>The map page, by the button MAP.</summary>
        Map,

        /// <summary>The equipment page, by the button SAMUS.</summary>
        Equipment,

        /// <summary>The options menu, by the button CONFIG.</summary>
        Options,

        /// <summary>The page of a randomizer game's objectives, by the button OBJ.</summary>
        Objectives,

        /// <summary>The scan log, by the button LOG.</summary>
        Log,
    }

    /// <summary>
    /// The options page's button on the bar, lit: CONFIG, as a player drew it (#4746), of the game's own art rather than
    /// the cartridge's, which has no button for the options. It is as wide as the map's and the equipment's. Its plate is
    /// a picture and its word is written over it in the letters the player drew (#4829), a bitmap font of the game's own.
    /// </summary>
    private Texture2D OptionsButton => _optionsButton ??= Session.Content.LoadPicture("pause/options_button_plate.png");

    /// <summary><see cref="OptionsButton"/>, once it has been asked for.</summary>
    private Texture2D? _optionsButton;

    /// <summary>The data file of what the pause screen lays out that is the game's own and not the cartridge's.</summary>
    private const string ScreenFile = "pause/screen.json";

    /// <summary>What <see cref="ScreenFile"/> gives.</summary>
    private PauseScreenData ScreenData() => Session.Content.Data<PauseScreenData>(ScreenFile);

    /// <summary>The play this pause is laid over, which it steps as it darkens and brightens and goes back to when done.</summary>
    private readonly PlayingMode _playing;

    /// <summary>The play paused, whose HUD the settings' sheet hides while it is down.</summary>
    public PlayingMode Playing => _playing;

    /// <summary>The screen's data, read as it is entered; null before.</summary>
    private PauseData? _data;

    /// <summary>What moves the screen as a whole: the blocks it opens out of and closes into, and the slide of a page turned.</summary>
    private ScreenMotion? _motion;

    /// <summary>The blocks the screen opens out of and closes into; null before the screen is entered.</summary>
    private PauseMosaic? _mosaic;

    /// <summary>What all of the screen is drawn in, from its preparing to its being taken away; null outside that.</summary>
    private CanvasLayer? _layer;

    /// <summary>The map page: its map, the sign of where Samus is and its arrows; null outside the same.</summary>
    private PauseMap? _mapPage;

    /// <summary>The map page, which the screen has only while it shows.</summary>
    private PauseMap MapPage() => _mapPage ?? throw NotShown();

    /// <summary>The equipment page: its lines, its selector and her reserves; null outside the same.</summary>
    private PauseEquipment? _equipment;

    /// <summary>The equipment page, which the screen has only while it shows.</summary>
    private PauseEquipment EquipmentPage() => _equipment ?? throw NotShown();

    /// <summary>What holds the area's backdrop and the bar with its buttons, filled anew as they change.</summary>
    private Node2D? _frame;

    /// <summary>What holds the page showing, but for the map: the equipment or the objectives.</summary>
    private Node2D? _page;

    /// <summary>The layer play draws its HUD on, put back as the pause ends: it is raised over this screen meanwhile.</summary>
    private int _hudLayer;

    /// <summary>What the pause is doing: play goes on beneath it while it darkens and while it brightens.</summary>
    internal Phase Doing { get; private set; }

    /// <summary>How far the pause has come on or gone, as a look of the HUD is told it (#5311): not at all while the room is shown (<see cref="ShowRoom"/>).</summary>
    internal Engine.Looks.HudPause AsSeen
    {
        get
        {
            if (_layer is { Visible: false })
                return new(0, 0, Going: false);
            double dark = Session.Darkness.Dark / (double)Session.Darkness.Levels;
            return Doing switch
            {
                Phase.Darkening => new(dark, 0, Going: false),
                Phase.Preparing => new(1, 0, Going: false),
                Phase.FadingIn => new(1, 1 - dark, Going: false),
                Phase.InUse => new(1, 1, Going: false),
                Phase.FadingOut => new(1, 1 - dark, Going: true),
                Phase.Restoring => new(1, 0, Going: true),
                Phase.Brightening => new(dark, 0, Going: true),
                _ => throw new InvalidOperationException($"The pause is doing {Doing}, which is nothing it can do."),
            };
        }
    }

    /// <summary>
    /// The page the bar is lit for: the one showing, or as a turn begins the one turned to. As the screen is left the bar
    /// is shown with only the way out lit (<see cref="ShowLeaving()"/>), and this is asked no more.
    /// </summary>
    private Named _lit;

    /// <summary>The held buttons that repeat on this update, which the game keeps from one pause to the next.</summary>
    private IReadOnlySet<GameAction> _repeating => _heldButtons.Repeating;

    /// <summary>The page showing, or last shown before the options were laid over it.</summary>
    private Page _pageShown = Page.Map;

    /// <summary>The figures of the game so far, which the screen's words may write, as they stood as it was built.</summary>
    private IReadOnlyDictionary<string, string>? _figures;

    /// <summary>Who asked for this pause: the player, or something of the room, a map station.</summary>
    private readonly PauseAsker _askedBy;

    /// <summary>Whether the screen opens on the equipment page where it would open on the map, as the HUD's energy asks (#4627).</summary>
    private readonly bool _onEquipment;

    /// <summary>
    /// The pause screen, laid over <paramref name="playing"/>, for a pause <paramref name="askedBy"/> asked for, opening on
    /// the equipment page if <paramref name="onEquipment"/>, and otherwise on the map where the area has one.
    /// </summary>
    /// <param name="playing">The play that is paused, which goes on beneath the fades and is handed back to at the end.</param>
    /// <param name="askedBy">Who asked for it: a pause the player asks for sets the fade's pace, a station's keeps the last one's.</param>
    /// <param name="onEquipment">Whether it opens on the equipment page even where there is a map to show.</param>
    public PauseScreen(PlayingMode playing, PauseAsker askedBy, bool onEquipment = false)
    {
        ArgumentNullException.ThrowIfNull(playing);
        (_playing, _askedBy, _onEquipment) = (playing, askedBy, onEquipment);
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<PauseData>(PauseFile.Name);
        PauseEquipment.CheckApart(_data.Equipment);
        var fade = new ScreenFade { Name = "Fade", Layer = 20 };
        AddChild(fade);
        _turn = new PauseTurn(fade, _data.Fade.Levels, () => PageFade, StepSlideIn, HoldPressedForSlide, PutInPlace);
        _turn.ShowDarkness();
        _motion = new ScreenMotion();
        AddChild(_motion);
        _mosaic = new PauseMosaic(_motion, Session.Darkness, StripBottom, ScreenData().Mosaic);
        ShowMotion();

        // The darkening goes on from however dark the screen was left. A pause the player asks for sets the pause's
        // own pace from here; one a station asks for goes at the pace the screen's last fade left, as the
        // cartridge's map station's does.
        if (_askedBy == PauseAsker.Player)
        {
            int wait = FadeWait;
            Session.Darkness.SetPace(wait, wait);

            BarNow.Opened();
        }

        Doing = Phase.Darkening;
    }

    /// <summary>
    /// The terms play goes on beneath the darkening and the brightening on, as the cartridge has it: the pause is not
    /// asked for again, and Samus with no energy left does not begin to die until play is its own again, though her
    /// reserves may still save her.
    /// </summary>
    private static readonly PlayTerms BeneathThePause = new() { MayPause = false, MayConverse = false, PlayerMayDie = false };

    /// <summary>
    /// Whether her reserves saved Samus on the update of play just played beneath the pause. The refill takes the
    /// update from the pause, as it does from anything else the update began: play is its own again.
    /// </summary>
    private bool SavedBeneath => _playing.Room.EnergySettled == EmptyEnergy.Saved;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        switch (Doing)
        {
            case Phase.Darkening:
            {
                // The darkening takes its step whatever the update of play began, and the screen is left that dark:
                // through the refill that takes the update from the pause, or the door or the time up it is handed to.
                GameMode? next = _playing.PlayBeneath(input, BeneathThePause);
                bool black = StepFade(darker: true);
                if (next is MessageBoxMode message)
                    return Beneath(message, black);
                if (SavedBeneath && next is null)
                    return _playing;
                if (black)
                    Session.Darkness.SetPace(0, 0);
                if (next is not null)
                    return black ? AfterDarkening(next) : next;
                if (black)
                    Doing = Phase.Preparing;
                return this;
            }

            case Phase.Preparing:
                // As in the old game, the liquid and the statues still move before this update's random number is drawn.
                Session.Player.NoteHeld(input);
                _playing.Room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
                Session.Sounds.StopAll();
                Prepare();
                BeginFade(dark: Session.Darkness.Levels);
                Doing = Phase.FadingIn;
                return this;

            case Phase.FadingIn:
                // Each update of the old pause screen, and the one that restores play, draws a random number first.
                // On each of them, from its preparing on, what is held is noted for Samus, who plays none of them.
                Session.Player.NoteHeld(input);
                Session.OpenUpdate();
                StepAnimations(inUse: false);
                if (StepFade(darker: false))
                    Doing = Phase.InUse;
                return this;

            case Phase.InUse:
                Session.Player.NoteHeld(input);
                Session.OpenUpdate();

                // The options are turned to as a page, past the map and the equipment. Item select opens the tester's
                // debug page alone, which the options no longer list (#4572); not the settings ("hitting select on the
                // pause screen should not open the settings anymore", the owner's, #4553).
                switch (StepInUse(input))
                {
                    case InUse.Leaves:
                        BeginLeaving();
                        break;
                    case InUse.TurnsToOptions:
                        return OpenOptions();
                    case InUse.OpensDebug:
                        Sound(sounds => sounds.Page);
                        return Menus.OptionsMenuMode.DebugOver(this, _playing.Room.SceneFilePath);
                }

                return this;

            case Phase.FadingOut:
                Session.Player.NoteHeld(input);
                Session.OpenUpdate();
                StepAnimations(inUse: false);
                if (StepFade(darker: true))
                    Doing = Phase.Restoring;
                return this;

            case Phase.Restoring:
                Session.Player.NoteHeld(input);
                Session.OpenUpdate();
                Restore();

                // The pause cut off every sound as it opened: her sounds are asked for again as play is restored.
                Session.Player.ResumeSoundsAfterSilence();

                // Resuming disarms an elevator's door and leaves its ride as it stands: a ride down that reaches its
                // door disarmed begins the door's passage without the wait.
                _journey.Disarm();
                BeginFade(dark: Session.Darkness.Levels);
                Doing = Phase.Brightening;
                return this;

            case Phase.Brightening:
            {
                // The brightening takes its step too, whatever the update of play began.
                GameMode? next = _playing.PlayBeneath(input, BeneathThePause);
                bool lit = StepFade(darker: false);
                if (next is MessageBoxMode message)
                    return Beneath(message, lit);
                if (lit)
                {
                    Session.Darkness.SetPace(0, 0);
                    return AfterBrightening(next);
                }

                if (next is not null)
                    return next;
                return SavedBeneath ? _playing : this;
            }

            default:
                throw new InvalidOperationException($"The pause is doing {Doing}, which is nothing it can do.");
        }
    }

    /// <summary>
    /// Back from the options menu, the map shows what it is now set to show, and the equipment page what she now
    /// has, the selector where it lies as the page is come to.
    /// </summary>
    protected internal override void Resume()
    {
        _mapPage?.Reveal();
        if (Doing == Phase.InUse && _pageShown == Page.Equipment)
        {
            EquipmentPage().ChooseFirst();
            EquipmentPage().Show();
        }
    }

    /// <summary>Whether the fade a message was opened beneath has run to its end.</summary>
    private bool _fadeDone;

    /// <summary>
    /// A message that play opened beneath the pause's darkening or brightening is laid over the pause, not over play:
    /// the fade goes on by a step on each of the message's updates, as the cartridge's does with the box open, and the
    /// message hands back to the pause, which goes on from where its fade then stands.
    /// </summary>
    /// <param name="message">The message play opened, told to hand back to this screen.</param>
    /// <param name="fadeDone">Whether the fade ran to its end on the update that opened the message.</param>
    /// <returns>The message, which takes the updates from here.</returns>
    private GameMode Beneath(MessageBoxMode message, bool fadeDone)
    {
        message.HandBackTo(this);
        _fadeDone = fadeDone;
        if (fadeDone)
            Session.Darkness.SetPace(0, 0);
        return message;
    }

    /// <summary>The fade goes on beneath a message, a step on each of its updates, until it is done.</summary>
    public void StepCovered()
    {
        if (Doing is not (Phase.Darkening or Phase.Brightening) || _fadeDone)
            return;
        _fadeDone = StepFade(darker: Doing == Phase.Darkening);
        if (_fadeDone)
            Session.Darkness.SetPace(0, 0);
    }

    /// <summary>What goes on of play beneath a message laid over the pause is play's to play.</summary>
    public void StepBeneath() => _playing.StepBeneath();

    /// <summary>
    /// A message laid over the pause's fade hands back: play finishes what its update had left, or opens its next
    /// message, and the pause goes on as its fade's own update does once play has been played, by how far the fade
    /// has got beneath the message.
    /// </summary>
    /// <param name="input">What the player holds and presses on this update, which play finishes its own by.</param>
    /// <returns>What takes the next update: play's next message, whatever play began, play itself, or this screen.</returns>
    public override GameMode TakeBack(GameInput input)
    {
        if (Doing is not (Phase.Darkening or Phase.Brightening))
            return this;
        GameMode back = _playing.TakeBack(input);
        if (back is MessageBoxMode message)
        {
            message.HandBackTo(this);
            return message;
        }

        GameMode? next = ReferenceEquals(back, _playing) ? null : back;
        if (Doing == Phase.Darkening)
        {
            if (SavedBeneath && next is null)
                return _playing;
            if (next is not null)
                return _fadeDone ? AfterDarkening(next) : next;
            if (_fadeDone)
                Doing = Phase.Preparing;
            return this;
        }

        if (_fadeDone)
            return AfterBrightening(next);
        if (next is not null)
            return next;
        return SavedBeneath ? _playing : this;
    }

    /// <summary>
    /// What play began on the update the darkening went black goes on from the black screen, as on the cartridge: a
    /// time up at its fade to black, with no white-out, and a door at the step after its first, so an elevator's door
    /// has no wait. Anything else is handed over as it is.
    /// </summary>
    /// <param name="next">What play handed over to on that update.</param>
    /// <returns>The same, set to begin from the black.</returns>
    private GameMode AfterDarkening(GameMode next)
    {
        if (next is TimeUpMode timeUp)
            timeUp.BeginAtBlackOut();
        else if (next is DoorTransitionMode)
            _journey.Disarm();
        return next;
    }

    /// <summary>
    /// On the update the brightening is done play is its own again over whatever that update began, as on the
    /// cartridge: a door entered stays entered and is gone through at the end of the next update, and a time up is
    /// asked for again on the next update only on Zebes, as the escape does there. Anything else is handed over.
    /// </summary>
    /// <param name="next">What play handed over to on that update; null for nothing. A door or a time up is freed.</param>
    /// <returns>Play, or what it handed over to.</returns>
    private GameMode AfterBrightening(GameMode? next)
    {
        if (next is DoorTransitionMode or TimeUpMode)
        {
            // The mode play made has not taken control, and play names what it stood for again.
            next.Free();
            return _playing;
        }

        return next ?? _playing;
    }

    /// <summary>REDUCED MOTION: what shakes, flickers or slides for show alone holds steady or fades in its place.</summary>
    [Configuration("Graphics:ReducedMotion")]
    private partial bool ReducedMotion { get; }

    /// <summary>Builds the pause screen under the black, on its map page, and puts the strip across the top of play over it.</summary>
    private void Prepare()
    {
        PauseData data = Data();
        _layer = new ScreenLayer { Name = "Screen", Layer = 10 };
        AddChild(_layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(data.Backdrop) };
        _layer.AddChild(backdrop);
        _frame = new Node2D { Name = "Frame" };
        _layer.AddChild(_frame);
        _wide = new Node2D { Name = "Wide" };
        _layer.AddChild(_wide);

        // The map lies in the plane of the backdrop's picture, whose opening it shows through, about where Samus is.
        // A room that is in no area has no map to show, and the screen is then its equipment page alone.
        Room room = _playing.Room;
        bool hasMap = room.Place.Area.Length > 0;
        _mapPage = new PauseMap(Session, data, _layer, room, _assists, Sound);
        Turn().ForgetSwitch();
        if (hasMap)
            _mapPage.ShowOwn();

        _page = new Node2D { Name = "Page" };
        _layer.AddChild(_page);
        _mapPage.AddMarks();
        if (_playing.Hud is { } hud)
        {
            _hudLayer = hud.Layer;
            hud.Layer = _layer.Layer + 1;
            // Shown anew under the black, without what would lie over this screen's buttons.
            hud.Refresh(Session, _playing.Room);
        }

        _mapPage.LayMarks();

        _figures = Figures.Of(Session);
        _equipment = new PauseEquipment(Session, data, _playing, _page, _figures, Sound);

        bool onMap = hasMap && !_onEquipment;
        _lit = onMap ? Named.Map : Named.Equipment;
        ShowFrame();
        _equipment.ChooseFirst();
        ShowPage(onMap ? Page.Map : Page.Equipment);
    }

    /// <summary>Takes the pause screen away under the black, and puts the strip across the top of play back where it was.</summary>
    private void Restore()
    {
        // What the pages switched on or off is put right about her before play shows again.
        (Session.Player as global::Game.Samus)?.ReconcileAfterPause();

        // The pause hushed every sound; an enemy whose sound was to go on through it asks for it again.
        foreach (IGoesOnAfterPause enemy in _playing.Room.Enemies.OfType<IGoesOnAfterPause>().ToArray())
            enemy.GoOnAfterPause();

        // The pause is over: a station that held her through it lets her go. So does any other that has hold of her,
        // as the cartridge's unpause lets go of whoever a station holds, whatever paused the game: the station's work
        // goes on without her.
        Session.EndPause();
        if (Session.Player.IsUsingStation)
            Session.Player.Release();
        if (_playing.Hud is { } hud)
            hud.Layer = _hudLayer;
        CanvasLayer layer = _layer ?? throw NotShown();
        RemoveChild(layer);
        layer.QueueFree();
        (_layer, _frame, _page, _mapPage, _equipment) = (null, null, null, null, null);
        _wide = null;
    }

    /// <summary>Takes the screen out of the way of the room beneath, or puts it back: while the options laid over it show what a setting does there.</summary>
    internal void ShowRoom(bool shown)
    {
        if (_layer is not { } layer || layer.Visible == !shown)
            return;
        layer.Visible = !shown;
        // What the HUD leaves out for this screen's buttons is there with the room.
        _playing.Hud?.Refresh(Session, _playing.Room);
    }

    /// <summary>The options menu, laid over the screen as it stands, the room being played named on its debug page.</summary>
    private Menus.OptionsMenuMode OpenOptions() => Menus.OptionsMenuMode.Over(Session, this, _playing.Room.SceneFilePath);

    /// <summary>
    /// Plays one update of the screen in use, and says what it comes to. A page being turned takes nothing from the
    /// player. The map page looks for the turn to the equipment, then to the options, then for leaving, then moves the
    /// map; the equipment page plays its selector and switches first, then looks for the turn to the map and to the
    /// options, and for leaving. The pages turn in a ring, map, equipment, options (#4438): forward with R and back
    /// with L, the turns the cartridge makes kept as it makes them, so that only presses it does nothing with turn to
    /// the options; where the area has no map the ring is the equipment and the options alone. A randomizer game with
    /// objectives has the page that lists them between the options and the map (#5068), on L from the map as Map Rando has it.
    /// A Samus with the scanner has the scan log after the equipment (<see cref="PauseLog"/>).
    /// With the menus' modern look L drops the settings over whichever page shows, and R alone turns the pages, round (<see cref="Sides"/>).
    /// </summary>
    /// <param name="input">What the player holds, presses and points at on this update.</param>
    private InUse StepInUse(GameInput input)
    {
        StepAnimations(inUse: true);
        StepHeldRepeat(input);
        if (_pageShown == Page.Map && !Turn().IsTurning)
            MapPage().ShowArrows();

        if (StepPageTurn() is { } turning)
            return turning;
        // Item select mapped to the confirm button is confirm here: the equipment page's switch, the map page's A.
        if (Actions.AsksInMenu(input, Actions.MenuOther))
            return InUse.OpensDebug;
        if (AsksForSettings(input))
        {
            DropSettings();
            return InUse.Stays;
        }

        bool forward = _repeating.Contains(Actions.MenuPageRight) || PressedOn(input, _sides?.Right);
        bool back = BarNow.LeftTurnsBack && (_repeating.Contains(Actions.MenuPageLeft) || PressedOn(input, _sides?.Left));
        if (_pageShown == Page.Map)
        {
            if (forward || back)
                BeginPageTurn(forward);
            bool leaving = Leaves(input);

            // VARIA's switch to the map of another area explored (#3032), on confirm, which the map page has no other use
            // for. It
            // takes a turn of the page, through which the cartridge takes no press, so it is set aside where play is
            // held to the cartridge's.
            if (!leaving && !Turn().IsTurning && !CartridgePlay.Holds(Session) && _repeating.Contains(GameAction.Confirm)
                && MapPage().NextArea() is { Length: > 0 } next)
            {
                BeginAreaSwitch(next);
                return InUse.Stays;
            }

            MapPage().StepScroll(input);
            return leaving ? InUse.Leaves : InUse.Stays;
        }

        if (_pageShown == Page.Objectives)
        {
            if (forward || back)
                BeginPageTurn(forward);
            return Leaves(input) ? InUse.Leaves : InUse.Stays;
        }

        if (_pageShown == Page.Log)
        {
            if (forward || back)
                BeginPageTurn(forward);
            else
                Log.Step(input);
            return Leaves(input) ? InUse.Leaves : InUse.Stays;
        }

        EquipmentPage().Step(input);
        if (forward || back)
            BeginPageTurn(forward: !back);
        return Leaves(input) ? InUse.Leaves : InUse.Stays;
    }

    /// <summary>
    /// Works out which of the actions held come to repeat this update: those held, and not newly pressed, once what is
    /// held so has stayed the same for more updates than the delay, on that update alone, as the cartridge's ($80:8146).
    /// </summary>
    /// <param name="input">What the player holds and presses on this update.</param>
    private void StepHeldRepeat(GameInput input) => _heldButtons.Take(input, Data().HeldRepeatDelay);

    /// <summary>
    /// Whether pause, held long enough, or the pointer pressed on the middle of the bar, its EXIT and START (#4848), leaves
    /// the screen; the buttons then show only the way out lit.
    /// </summary>
    /// <param name="input">What was pressed on this update, asked for the pointer alone: pause is taken from what repeats.</param>
    private bool Leaves(GameInput input)
    {
        if (!_repeating.Contains(GameAction.Pause) && !PressedOn(input, _sides?.Exit))
            return false;
        ShowLeaving();
        return true;
    }

    /// <summary>The leave's sound, and only the way out lit.</summary>
    private void ShowLeaving()
    {
        Sound(sounds => sounds.Leave);
        ShowFrame(leaving: true);
    }

    /// <summary>Begins the fade out to play.</summary>
    private void BeginLeaving()
    {
        BeginFade(dark: 0);
        Doing = Phase.FadingOut;
    }

    /// <summary>
    /// Shows the screen as the blocks it opens out of and closes into have it (<see cref="PauseMosaic"/>); none where it
    /// fades (<see cref="Moves"/>), through black.
    /// </summary>
    private void ShowMotion() => _mosaic?.Show(Moves);

    /// <inheritdoc/>
    /// <remarks>The screen's darkness takes all away at its darkest again once the pause is done with.</remarks>
    public override void _ExitTree() => _mosaic?.Done();

    /// <inheritdoc/>
    public void ShowLeaving(float covered) => _mosaic?.CoverOptions(covered);

    /// <summary>
    /// Moves on what the screen shows moving, once an update. The highlight goes round only while the screen is in
    /// use, and sounds as it comes round; the arrows hide, to be shown again by the map page in use; the sign of
    /// where Samus is plays on the map page, the selector on the equipment page.
    /// </summary>
    /// <param name="inUse">Whether the screen is in use, and not brightening or darkening, when the highlight stands still.</param>
    private void StepAnimations(bool inUse)
    {
        _mapPage?.HideArrows();
        if (inUse)
            MapPage().StepHighlight();
        if (_pageShown != Page.Equipment)
        {
            if (_pageShown == Page.Map)
                _mapPage?.StepIndicator();
            return;
        }

        EquipmentPage().StepLooks();
    }

    /// <summary>Shows the backdrop of the area, the page's frame and its buttons, lit as they now are.</summary>
    /// <param name="leaving">Whether the screen is being left: only the way out is then lit, and the buttons at both sides are dim.</param>
    private void ShowFrame(bool leaving = false)
    {
        PauseData data = Data();
        Node2D frame = _frame ?? throw NotShown();
        foreach (Node child in frame.GetChildren())
        {
            frame.RemoveChild(child);
            child.QueueFree();
        }

        if (MapPage() is { ShownArea.Length: > 0 } map)
            Show(map.Backdrop, parent: frame);

        // As the screen is left only the way out is lit; until then each side names the page its button turns to.
        _sides = null;
        if (leaving)
        {
            foreach (PlacedPictureData picture in data.Frame)
                Show(picture, parent: frame);
            foreach ((string name, PauseButtonData button) in data.Buttons)
            {
                Show(button, name == "exit" ? button.Lit : button.Dim, frame);
                if (name == "exit")
                    ShowWords(frame, PauseDrawing.At(button), button.LitWords);
            }
            return;
        }

        (Named? left, Named? right) = Sides(_lit);
        _sides = ShowBar(frame, Vector2.Zero, left, right);
    }

    /// <summary>The colour behind the pages.</summary>
    private Color Backdrop => new(Data().Backdrop);

    /// <summary>
    /// What the options menu's CONFIGURATION page is drawn with away from the pause screen, at home, read from its data:
    /// the same as on it, so the page looks the same from the title as in game.
    /// </summary>
    public static Menus.OptionsDress OptionsDressOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return DressOf(PauseFile.Read(content));
    }

    /// <summary>
    /// The options page's dress from <paramref name="data"/>: its own pieces, its rows in the equipment page's labels'
    /// lettering and its headings in its boxes', and the screen's backdrop.
    /// </summary>
    private static Menus.OptionsDress DressOf(PauseData data) =>
        new(data.OptionsPage, data.Equipment.Controls.Values.First().OnWords[0].Lettering, data.Equipment.Base.Words[0].Lettering, new Color(data.Backdrop));

    /// <summary>Puts <paramref name="picture"/> in <paramref name="parent"/> with its corner at <paramref name="at"/>.</summary>
    /// <param name="parent">What it is drawn in, over what is there already.</param>
    /// <param name="picture">The picture's path in the assets.</param>
    /// <param name="at">Its corner, in the pixels of <paramref name="parent"/>.</param>
    private void Place(Node2D parent, string picture, Vector2 at) => PauseDrawing.Place(parent, Session.Content.LoadTexture(picture), at);

    /// <summary>Shows a picture the data places; an empty picture shows nothing.</summary>
    /// <param name="placed">The picture, its corner, and any words written over it, which show even without a picture.</param>
    /// <param name="parent">What it is drawn in; null for the page showing.</param>
    private void Show(PlacedPictureData placed, Node2D? parent = null) =>
        PauseDrawing.Show(Session, placed, parent ?? _page ?? throw NotShown(), _figures);

    /// <summary>
    /// Writes <paramref name="words"/> in <paramref name="parent"/>, each placed from <paramref name="at"/> (#4829), the figures
    /// they name written in them.
    /// </summary>
    /// <param name="parent">What they are drawn in.</param>
    /// <param name="at">The corner of the picture they are written over, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="words">The words, each with its place from there; none adds nothing.</param>
    private void ShowWords(Node2D parent, Vector2 at, List<PlacedWordsData> words) =>
        PauseDrawing.ShowWords(Session, parent, at, words, _figures);

    /// <summary>Shows <paramref name="picture"/> at a place the data gives; an empty picture shows nothing.</summary>
    /// <param name="placed">Where its corner goes, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="picture">The picture's path in the assets; empty for none.</param>
    /// <param name="parent">What it is drawn in.</param>
    private void Show(PlaceData placed, string picture, Node2D parent) => PauseDrawing.Show(Session, placed, picture, parent);

    /// <summary>Asks for one of the screen's sounds, on the menus' channel.</summary>
    /// <param name="sound">Picks the sound's name out of those the data gives.</param>
    private void Sound(Func<PauseSoundsData, string> sound) => Session.Sounds.Request(sound(Data().Sounds), channel: "menu");

    /// <summary>The screen's data, which must have been read: it is as the screen is entered.</summary>
    private PauseData Data() => _data ?? throw NotShown();

    /// <summary>The error thrown where something is asked of the screen that it has only while it shows.</summary>
    private static InvalidOperationException NotShown() => new("The pause screen has not been shown.");
}
