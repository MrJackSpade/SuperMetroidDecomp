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

/// <summary>
/// The title. It opens with cards of words typed a letter at a time, each followed by a move across its backdrop
/// seen from close to, the last by the backdrop drawing back to its own size; then the title fades in over it and the
/// copyright under that, and it rests. A press during the opening cuts it short. At rest it asks for Start, which goes to
/// the choice of saved game, and offers MODS (#4860) and SETTINGS, each of which comes back to it at rest, and QUIT
/// (#4461), which asks first, in its corner, with UPDATE once a newer full release is known, which opens its page in the web
/// browser (#4586): see <see cref="TitleRest"/> and <see cref="TitleRestLook"/>. It offers them with TAS SYNC on too, which
/// is switched off among the settings (#5099); in a movie (<see cref="CartridgePlay.PlaysMovie"/>) it offers nothing, as
/// the cartridge's does: a press goes to the choice of
/// saved game. Left alone for a while it shows its demos, a set of them at a time, and comes back from
/// its opening once a set has played through, or straight to its rest when a demo is cut short. The larva in its tube
/// on the backdrop pulses throughout, and now and then squirms and cries, once the title is up where its opening is the
/// title's own. Not the cartridge's: the Wrecked Ship's low haze lies over the lab's floor (#4536)
/// and its green screens give off a flickering light (#4537); REBIRTH stands under the logo, faded in by the logo's own
/// steps once the logo is up; and where the lighting is on, the opening is the title's own, lit
/// (<see cref="TitleCloseUps"/>), and it or a press that cuts it short brings the title in by its lit entrance
/// (<see cref="TitleEntrance"/>), not by the cartridge's plain fade. It rests lit as the entrance ended, as it does when
/// it comes back to its rest. Where play is held to the cartridge's, none of these show.
/// </summary>
/// <remarks>
/// Its data names its "music" at rest, asked for when the opening is cut short; its "backdrop" colour; its "floor",
/// the picture behind the title, with the point of the floor its top-left corner lies at ("floor_corner": the room the
/// title shows goes on around it, for a display wider than the standard screen), how much of it there is to each pixel
/// of the screen at rest ("floor_per_pixel"), the point of it that stays put
/// ("floor_centre") and how far it is moved at rest ("floor_scroll"); the "baby" on the floor (where, and its
/// "timeline", which gives the cues "sound:" and a sound's name); how many updates it is left alone before it
/// shows a demo ("demo_after_updates"); its "demo_sets", each a list of the files of its demos, and the
/// "completed_demo_sets" that follow them once the game has been completed; and its "opening":
/// its "music"; how long each letter of a card but the last shows before the next is typed ("letter_updates") and
/// how far the letters typed move as each further one is ("letter_scroll"); its "steps" in turn, each a "card" (the
/// updates before its first letter, "opening_updates"; how long its last shows, "hold_updates"; and its "letters",
/// each a picture and where its corner goes as it is typed, a space having no picture), a "pan" (how much of the
/// floor there is to a pixel, "floor_per_pixel"; where it starts, "x" and "y"; how far it moves each update,
/// "move_x" and "move_y"; and when it "ends": "x_below" or "y_at_least" the number "at") or a "zoom" (the same
/// start, and how much more of the floor there is to a pixel, "grows_by", on every so many updates, "every", until
/// the floor is its own size); the "haze" over the floor (<see cref="Effects.TitleHaze"/>) and the lab's green
/// "screens" (<see cref="TitleScreenLight"/>); the "logo" and the "copyright" as they fade in (each a place, a "picture", which the copyright, all words, has none of
/// (<see cref="TitleCopyright"/>), and a "fade", steps of colours whose
/// first look shows on the update each first shows) and
/// how long each is given ("logo_hold", "copyright_hold"); and how long the fades take when the opening is cut
/// short ("skip_fade_updates") and when the title is left ("leave_fade_updates"), and the levels of brightness the
/// latter goes through ("leave_fade_levels").
/// </remarks>
public partial class TitleMode : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<Compatibility.KeptExploredMaps>, Engine.Core.ITakes<DemoSchedule>, Engine.Core.ITakes<ReleaseCheck>, Engine.Core.ITakes<MenusCarried>
{
    /// <summary>What the session's menus leave one another, handed as this is made: the theme left playing among it.</summary>
    private MenusCarried _carried = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<MenusCarried>.Take(MenusCarried service) => _carried = service;

    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private Compatibility.KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.KeptExploredMaps>.Take(Compatibility.KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The session's schedule of the title's demos, handed as this is made.</summary>
    private DemoSchedule _demos = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<DemoSchedule>.Take(DemoSchedule service) => _demos = service;

    /// <summary>The session's check for a newer release, handed as this is made.</summary>
    private ReleaseCheck _release = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ReleaseCheck>.Take(ReleaseCheck service) => _release = service;

    /// <summary>The name of the larva's timeline's cue; the name of the sound it asks for follows it.</summary>
    private const string SoundCue = "sound";

    /// <summary>How this title was begun; from its opening, afresh, unless it was made otherwise.</summary>
    private readonly Beginning _beginning;

    /// <summary>The title, from its opening, as the game starts or starts again.</summary>
    public TitleMode()
    {
    }

    /// <summary>The title, begun as <paramref name="beginning"/> says.</summary>
    /// <param name="beginning">From its opening, or straight at its rest where the player comes back to it.</param>
    public TitleMode(Beginning beginning) => _beginning = beginning;

    /// <summary>How the title begins.</summary>
    public enum Beginning
    {
        /// <summary>From its opening, as the game starts or starts again: the random numbers start over.</summary>
        Afresh,

        /// <summary>From its opening, once a set of demos has played through: the random numbers run on.</summary>
        AfterDemos,

        /// <summary>Straight at its rest, as a demo comes back cut short and as the settings or the page of mods are left.</summary>
        AtRest,
    }

    /// <summary>The data file of what it shows.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "menus/title.json";

    /// <summary>What the title is doing.</summary>
    private enum Doing
    {
        /// <summary>Typing a card.</summary>
        Card,

        /// <summary>Moving across the floor.</summary>
        Pan,

        /// <summary>Drawing back from the floor.</summary>
        Zoom,

        /// <summary>The title is fading in.</summary>
        Logo,

        /// <summary>The copyright is fading in.</summary>
        Copyright,

        /// <summary>The skip has gone dark, and the title is put at its rest.</summary>
        Rebuilding,

        /// <summary>The lit entrance plays, where the lighting is on and play is not held to the cartridge's.</summary>
        Entering,

        /// <summary>At rest.</summary>
        Resting,

        /// <summary>Going dark on the way to the choice of saved game.</summary>
        ToSavedGames,

        /// <summary>Going dark on the way to the settings.</summary>
        ToSettings,

        /// <summary>Going dark on the way to the page of mods.</summary>
        ToMods,

        /// <summary>Going dark on the way out of the game.</summary>
        ToQuit,

        /// <summary>Going dark on the way to a demo.</summary>
        ToDemo,
    }

    /// <summary>What <see cref="DataFile"/> says of the title; null until it is shown.</summary>
    private TitleData? _data;

    /// <summary>The lab behind the title, which the larva, the haze and the lights lie on; null until the title is shown.</summary>
    private TurningFloor? _floor;

    /// <summary>The larva in its tube, on the floor; null until the title is shown.</summary>
    private CinematicSprite? _baby;

    /// <summary>The larva's looks and cues, begun again where it would cry through the lit opening; null until the title is shown.</summary>
    private FrameTimeline? _babyTimeline;

    /// <summary>The Wrecked Ship's haze over the floor, with 3D effects on; hidden while the lab shows lit.</summary>
    private CanvasItem? _haze;

    /// <summary>The lights of the lab's green screens, with the lighting on (#4537); none with it off.</summary>
    private TitleScreenLight[] _screenLights = [];

    /// <summary>What holds the words of the card being typed; null until the title is shown.</summary>
    private Node2D? _card;

    /// <summary>The title's logo, unseen until its turn; null until the title is shown.</summary>
    private CinematicSprite? _logo;

    /// <summary>The copyright, unseen until its turn; null until the title is shown.</summary>
    private TitleCopyright? _copyright;

    /// <summary>The steps of colours the title comes up by, shown on its one picture; null until the title is shown.</summary>
    private ColourSteps? _logoFade;

    /// <summary>The steps of colours the copyright comes up by; null until the title is shown.</summary>
    private ColourSteps? _copyrightFade;

    /// <summary>REBIRTH under the logo, and the logo's steps of colours it fades in by; none where play is held to the cartridge's.</summary>
    private RebirthLettering? _rebirth;

    /// <summary>Where the logo and REBIRTH lie, unknocked (<see cref="Strike"/>).</summary>
    private Vector2 _logoAt, _rebirthAt;

    /// <summary>The logo's steps of colours, by which REBIRTH fades in; null where there is no REBIRTH.</summary>
    private ColourSteps? _rebirthFade;

    /// <summary>What the screen goes dark by as the opening is cut short and as the title is left; null until it is shown.</summary>
    private ScreenFade? _fade;

    /// <summary>Whether it is at rest, offering to begin, come in from its opening or from wherever it was left for.</summary>
    public bool IsAtRest => _doing == Doing.Resting && _fade is { IsDone: true };

    /// <summary>How the title is staged, as the cartridge's or lit (<see cref="Staging"/>); null until it is shown.</summary>
    private Staging? _staging;

    private Staging Staged => _staging ?? throw NotShown();

    /// <summary>What the title is doing now.</summary>
    private Doing _doing;

    /// <summary>Whether a press has cut the unlit opening short, which goes on beneath the fade until it is black.</summary>
    private bool _skipping;

    /// <summary>Which of the opening's steps is under way, the first being 0; past the last once the title fades in.</summary>
    private int _step;

    /// <summary>How many updates of that step have played.</summary>
    private int _age;

    /// <summary>How many letters of the card have been typed, its spaces counted.</summary>
    private int _typed;

    /// <summary>How many updates are left of the logo's hold, or of the copyright's.</summary>
    private int _hold;

    /// <summary>How much of the floor there is to a pixel of the screen, 1 at its own size.</summary>
    private double _perPixel;

    /// <summary>How far the floor is moved, in the floor's points, of which only whole ones show.</summary>
    private Vector2 _pan;

    /// <summary>How many updates it has been left alone at rest, by which its demos begin.</summary>
    private int _idle;

    /// <summary>Whether the update that starts everything over is still to be played, before the opening's first.</summary>
    private bool _starting;

    /// <summary>
    /// What it shows at rest, but in a movie, and where it stands there; the tap on a button
    /// of it waiting out its flash; and the options' data, whose sounds it makes.
    /// </summary>
    private TitleRestLook? _look;

    /// <summary>Where the title stands at rest: whether it asks whether to quit, and which answer is chosen.</summary>
    private TitleRest _rest;

    /// <summary>The button a tap was last on, taken once its flash has played; null before the first.</summary>
    private TitleSpot? _tapped;

    /// <summary>That tap, waiting out its flash (#4838).</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>The options' data, whose sounds the title makes at rest; null in a movie, and until the title is shown.</summary>
    private OptionsMenuData? _menuData;

    /// <summary>
    /// Whether the title is the game's own, decided as it is shown: REBIRTH under its logo and, with the lighting on, its
    /// lit opening and entrance. Where play is held to the cartridge's, it is the cartridge's.
    /// </summary>
    private bool _remade;

    /// <summary>Stops the entrance's sound or theme as the title is left, which plays on past the entrance's end.</summary>
    public override void _ExitTree()
    {
        _staging?.Leave();
        base._ExitTree();
    }

    /// <inheritdoc/>
    protected override void Enter()
    {
        // The title begun afresh, as the game starts or starts again after a game is left, is no game's: the last
        // game is forgotten, its layer of settings with it, so that the title and the options laid over it go by the
        // player's own settings.
        if (_beginning == Beginning.Afresh)
            Session.BeginAgain();

        // However it is come to, the title shows the looks as the settings have them and lays the mods switched on: it
        // is no recording, so a mod that changes play that a demo played before it set aside is laid again, and the
        // game begun from it has it (the randomizer's page, Redux's physics).
        Game.Settings.ShownSettings.Apply(Session);

        _data = Session.Content.Data<TitleData>(DataFile);
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(_data.Backdrop) };
        layer.AddChild(backdrop);
        _floor = new TurningFloor { Name = "Floor", Repeats = false, Picture = _data.Floor, PictureCorner = (Vector2I)Place(_data.FloorCorner) };
        layer.AddChild(_floor);
        _floor.Setup(Session.Content, new Vector2I(256, 224));
        TitleOpeningData opening = _data.Opening;
        _remade = !CartridgePlay.Holds(Session);
        // Not the cartridge's: the lab lit as the entrance a skip brings in lights it, beneath the larva, which shows
        // itself; where the lighting is on and play is not held to the cartridge's. Its sounds are made as it is. The
        // title come back to at its rest shows the lab lit as the entrance ends, without them.
        TitleLighting lighting = TitleEntrance.LightingOf(_beginning, Session.Light.Shows(Look.Lighting), heldToCartridge: !_remade);
        Staging staging = _staging = lighting == TitleLighting.Unlit ? new Staging() : new LitStaging(this, _floor);

        TitleBabyData baby = _data.Baby;
        FrameTimeline babyTimeline = ContentLibrary.Made(DataFile, () => FrameTimeline.From(baby.Timeline));
        staging.LayRims(babyTimeline, baby);
        _babyTimeline = babyTimeline;
        _baby = CinematicSprite.Of(Session.Content, babyTimeline, PixelPosition.FromWhole(baby.X, baby.Y));
        _baby.Name = "Baby";
        _floor.AddChild(_baby);
        // Not the cartridge's: the Wrecked Ship's low haze over the lab's floor, with 3D effects on (#4536), and the
        // light of its green screens, with the lighting on (#4537).
        if (Session.Light.Shows(Look.InDepth))
        {
            _haze = Effects.TitleHaze.Over(Session.Content, _data.Haze);
            _floor.AddChild(_haze);
        }

        if (Session.Light.Shows(Look.Lighting))
            _screenLights = [.. _data.Screens.Select((screen, index) => TitleScreenLight.Of(screen, index, _floor, Session.Content))];
        foreach (TitleScreenLight light in _screenLights)
            _floor.AddChild(light);
        _card = new Node2D { Name = "Card" };
        layer.AddChild(_card);
        (_logo, _logoFade) = Fading("Logo", opening.Logo);
        staging.LayLogo(layer, _logo);

        // Not the cartridge's: REBIRTH under the logo and over the foot of its depth, in the logo's own colours, faded
        // in by the logo's own steps once the logo is up. Where the title is the cartridge's it has none.
        if (_remade)
        {
            _rebirth = RebirthLettering.Of(Session.Content, opening.Logo.Picture, new Vector2I(opening.Logo.X, opening.Logo.Y));
            _rebirthFade = ContentLibrary.Made(DataFile, () => new ColourSteps(opening.Logo.Fade, FadeName(_rebirth)));
            _rebirthFade.ShowOn(_rebirth);
            layer.AddChild(_rebirth);
            _rebirthAt = _rebirth.Position;
        }

        var copyright = new TitleCopyright(Session.Content, Session.Text, Place(opening.Copyright), outlined: _remade);
        _copyrightFade = ContentLibrary.Made(DataFile, () => new ColourSteps(opening.Copyright.Fade, FadeName(copyright)));
        _copyrightFade.ShowOn(copyright);
        // The modern title says it in its own words (TitleRestLook), and keeps the cartridge's unseen.
        var pictured = new Node2D { Name = "CopyrightPicture", Visible = !_remade };
        pictured.AddChild(copyright);
        layer.AddChild(pictured);
        _copyright = copyright;
        _fade = new ScreenFade { Name = "Fade", Layer = 20 };
        AddChild(_fade);
        if (!CartridgePlay.PlaysMovie(Session))
        {
            _menuData = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
            _look = TitleRestLook.For(this, Session, _menuData);
            layer.AddChild(_look);
        }

        PlaceCopyright();
        // A theme carried into the settings plays on only into the lit title at rest.
        if (_carried.Theme is not null && !(_beginning == Beginning.AtRest && staging.PlaysTheme))
        {
            Session.Sounds.StopMade(LitStaging.EntranceChannel);
            _carried.Theme = null;
        }

        if (_beginning == Beginning.AtRest)
        {
            // Its music at rest, whichever it rested to before: the lights may have been switched on or off since. The
            // cartridge's title, come back to with its music still playing, keeps it on, as the cartridge's does.
            if (staging.PlaysTheme)
                Session.Sounds.RequestMusic("");
            else if (Session.Sounds.Music.Length == 0)
                Session.Sounds.RequestMusic(_data.Music);
            Rest(rebuilt: true);
            staging.ComeBackToRest();
            _carried.Theme = null;

            _fade.FadeIn(opening.SkipFadeUpdates);
            return;
        }

        // The title begun afresh starts on an update of its own; the one it rebuilds after a set of demos asks for its
        // music as it is rebuilt.
        _starting = _beginning == Beginning.Afresh;
        if (!_starting)
            AskForMusic(opening);
        Begin(0);

        staging.OpeningBegun();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        PlaceCopyright();
        foreach (TitleScreenLight light in _screenLights)
            light.Step(Session.Light, Session.PlayedUpdates);
        TitleData data = Data();
        TitleOpeningData opening = data.Opening;
        if (_starting && Session.Options.TakePassedOver() is { Count: > 0 } passedOver)
            return SettingsPassedOverMode.Of(Session, passedOver);

        // A mod that asks to reach a host or keep a store is asked about before play can be held to it (#5922), and not
        // where play is held to the cartridge's, which plays no mod's code.
        if (_starting && !Settings.CartridgePlay.Holds(Session) && ModApprovalMode.Due(Session, static () => new TitleMode(Beginning.Afresh)) is { } asking)
            return asking;
        if (_starting && GbaMovedMode.IsDue(Session))
            return new GbaMovedMode();
        if (_starting)
        {
            // The cartridge's start, as the game starts or starts again, is an update by itself: it starts the random
            // numbers over from its power-on number and draws one, puts its queues of sounds and music back as at
            // power-on, forgets the explored maps it keeps, puts its demos back to the first of the first set and asks
            // for the opening's music. The opening plays from the update after. It is also the one thing that takes
            // from the view the parts of a pixel the last game left it: every game, demo and continued game after it
            // starts from what the one before left.
            _starting = false;
            Session.Camera.Place(0, 0);
            Session.Random.Restart(Compatibility.CartridgeRandom.PowerOn);
            Session.Clock.Restart();
            Session.Random.Next();
            Compatibility.CartridgeSounds.Of(Session).Reset();
            _keptMaps.ClearAll();
            _demos.StartOver(Session.Saves);
            AskForMusic(opening);
            return this;
        }

        // Every update of the old title draws a random number before anything else of it.
        Session.OpenUpdate();
        ScreenFade fade = _fade ?? throw NotShown();
        StepBaby();
        // The haze drifts by the look clock.
        if (_haze is not null)
            Session.GiveLookClock();
        Staged.StepLab();
        // The pointer pressed anywhere, or asking to go back, cuts the opening short as the buttons do (#4627).
        bool pressed = input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || input.AsksBack || input.Pointer.Pressed;
        switch (_doing)
        {
            case Doing.Card:
                StepCard(opening);
                break;
            case Doing.Pan:
                StepPan();
                break;
            case Doing.Zoom:
                StepZoom(opening);
                break;
            case Doing.Logo:
                (_logoFade ?? throw NotShown()).Step();
                StepRebirth();
                if (--_hold <= 0)
                {
                    // The copyright shows its first look on the update its hold begins.
                    _doing = Doing.Copyright;
                    _hold = opening.CopyrightHold;
                    (_copyright ?? throw NotShown()).Visible = true;
                    (_copyrightFade ?? throw NotShown()).Step();
                }

                break;
            case Doing.Copyright:
                (_logoFade ?? throw NotShown()).Step();
                StepRebirth();
                (_copyrightFade ?? throw NotShown()).Step();
                if (--_hold <= 0)
                    Rest(rebuilt: false);
                break;
            case Doing.Rebuilding:
                // The old game rebuilds the title at rest on the update after the skip's fade reaches black.
                Rest(rebuilt: true);
                fade.FadeIn(opening.SkipFadeUpdates);
                return this;
            case Doing.Entering:
                return Staged.StepEntrance(pressed);
            case Doing.Resting:
                if (!fade.IsDone)
                {
                    fade.Step();
                    return this;
                }

                Staged.StepAtRest();
                if (_look is not null)
                    _look.Bars = Staged.Bars;

                // Being left alone long enough wins over a press on the same update; not while it asks whether to quit.
                if (DemoSets(data).Count > 0 && !_rest.Asking && _look is not { AsksOver: true } && ++_idle >= data.DemoAfterUpdates)
                    (_doing, pressed) = (Doing.ToDemo, false);
                else if (_look is not null)
                {
                    if (StepRest(input) is not { } doing)
                        return this;
                    _doing = doing;
                }
                else if (pressed)
                    _doing = Doing.ToSavedGames;
                else
                    return this;

                if (Staged.BeginsLeaving())
                    return this;

                // Leaving, the screen darkens a level every so many updates, the first on the last of them.
                fade.Levels = opening.LeaveFadeLevels;
                fade.FadeOut(opening.LeaveFadeUpdates);
                return this;
            case Doing.ToSavedGames:
                if (Staged.PowersDown(opening))
                    return this;
                fade.Step();
                return fade.IsDone ? MainMenu.SavesOf(Session) : this;
            case Doing.ToSettings:
                if (Staged.PowersDown(opening))
                    return this;
                fade.Step();
                return fade.IsDone ? OptionsMenuMode.AtHome(Session) : this;
            case Doing.ToMods:
                if (Staged.PowersDown(opening))
                    return this;
                fade.Step();
                return fade.IsDone ? ModsMode.For(Session) : this;
            case Doing.ToQuit:
                if (Staged.PowersDown(opening))
                    return this;
                fade.Step();
                if (fade.IsDone)
                    GetTree().Quit();
                return this;
            case Doing.ToDemo:
                if (Staged.PowersDown(opening))
                    return this;
                fade.Step();
                if (!fade.IsDone)
                    return this;
                string demo = _demos.FromTitle(DemoSets(data));
                Session.BeginAgain();
                return AttractDemoMode.Of(Session.Content, demo);
            default:
                throw new InvalidOperationException($"The title has nothing to do called {_doing}.");
        }

        // A press while the cards, the moves or the drawing back are going on cuts the opening short, unless it is
        // already cut short; the step this update ends in decides.
        if (pressed && _doing is Doing.Card or Doing.Pan or Doing.Zoom && Staged.CutsOpening())
            return this;

        if (pressed && !_skipping && _doing is Doing.Card or Doing.Pan or Doing.Zoom)
        {
            _skipping = true;
            fade.FadeOut(opening.SkipFadeUpdates);
        }

        if (!_skipping)
            return this;

        // The opening goes on beneath the skip's fade, which steps after it, the first time on the update of the press.
        fade.Step();
        if (!fade.IsDone)
            return this;

        // Only a skip asks for the music at rest; the opening's own music runs on into it otherwise.
        Session.Sounds.RequestMusic(data.Music);
        _skipping = false;
        _doing = Doing.Rebuilding;
        return this;
    }

    /// <summary>
    /// Plays one update of the larva and its rim; its cries are heard as its timeline reaches them. Through the title's own
    /// opening and lit entrance, which have a cry of their own, it only pulses: its timeline begins again where it would cry.
    /// </summary>
    private void StepBaby()
    {
        CinematicSprite baby = _baby ?? throw NotShown();
        IReadOnlyList<string> cues = baby.Step();
        Staged.StepRims();
        if (cues.Count > 0 && Staged.QuietsBaby(baby))
            return;

        foreach (string cue in cues)
        {
            if (Engine.Actors.Cue.Of(cue) is not { Name: SoundCue } sound)
                throw new InvalidOperationException($"The larva's timeline gives the cue \"{cue}\", which the title does not know.");
            Session.Sounds.Request(sound[1], channel: "menu");
        }
    }

    /// <summary>REDUCED MOTION: what shakes, flickers or slides for show alone holds steady or fades in its place.</summary>
    [Configuration("Graphics:ReducedMotion")]
    private partial bool ReducedMotion { get; }

    /// <summary>Whether the player asked for less motion (<see cref="ReducedMotion"/>): the lights hold steady and nothing shakes.</summary>
    private bool Still => ReducedMotion;

    /// <summary>Asks for one of the menus' sounds.</summary>
    /// <param name="sound">Which, picked from the options' data.</param>
    private void MenuSound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_menuData ?? throw NotShown()), channel: "menu");

    /// <summary>A place of the data as the floor is laid by.</summary>
    /// <param name="at">Whole points of the floor, across and down.</param>
    private static Vector2 Place(PlaceData at) => new(at.X, at.Y);

    /// <summary>What <see cref="DataFile"/> says of the title; an error before it is shown.</summary>
    private TitleData Data() => _data ?? throw NotShown();

    /// <summary>The error of using the title before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The title has not been shown.");

    /// <summary>
    /// The sets of demos the title goes through now, each the files of its demos: its own, and after them those of a
    /// completed game where the schedule has them shown.
    /// </summary>
    /// <param name="data">The title's data, which lists both kinds of set.</param>
    private IReadOnlyList<IReadOnlyList<string>> DemoSets(TitleData data)
    {
        IEnumerable<List<string>> sets = data.DemoSets;
        if (_demos.ShowsCompletionSets)
            sets = sets.Concat(data.CompletedDemoSets);
        return [.. sets];
    }
}
