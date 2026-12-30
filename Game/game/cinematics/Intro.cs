using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// The opening. A card comes up, "the last Metroid is in captivity, the galaxy is at peace". Then Samus tells what
/// has happened, a page at a time, typed out beside her watching eye; between pages what she tells is shown: her
/// fight with Mother Brain, the hatching of the larva, its delivery to the scientists and their study of it. After
/// the last page her gunship is seen flying to the space colony, and play begins there.
/// </summary>
/// <remarks>
/// It is written across several files: this one is its order of events and its pages; the others are the scenes
/// between pages and the flight to the colony. Its data names its pictures ("first_card", "portrait", "final_line"),
/// the "font" its pages are typed in and their "typing_sound", the timelines of what it shows ("eye", "eye_closing",
/// "caret", "caret_blinking", "next_page_arrow", "next_page_arrow_delayed"), where things are ("places", among them
/// "words", the corner of a page's first letter), its "pages", and what each scene needs. A page gives the name of
/// its words ("text"), the "scene" it turns to if it turns to one, and whether, in the "subtitled_languages", a
/// second press is waited for before it may be turned ("awaits_second_press"). The words of a page are its lines,
/// with a line feed for every row down from one line to the next. How it is staged is in a data file of its own
/// (<see cref="IntroStagingData"/>): how long its fades, its holds and its crossfades last, and how its pages are typed
/// and skipped.
/// </remarks>
public partial class Intro : Cinematic, Engine.Filters.IShownOnCrt, Engine.Core.ITakes<Schemes.SamusSchemes>
{
    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <summary>The facts the game the opening begins records as it begins: the difficulty chosen for it (#3038).</summary>
    private readonly string[] _newGameFacts;

    /// <summary>
    /// The opening of a new game that begins with <paramref name="newGameFacts"/> recorded, played in the world as the
    /// rooms' scenes give it.
    /// </summary>
    /// <param name="newGameFacts">The names of the facts; none for a game that begins with nothing recorded.</param>
    public Intro(IReadOnlyList<string> newGameFacts)
    {
        ArgumentNullException.ThrowIfNull(newGameFacts);
        _newGameFacts = [.. newGameFacts];
    }

    /// <summary>The data file of what it shows.</summary>
    public string DataFile { get; set; } = "cinematics/intro.json";

    /// <summary>
    /// Whether it is shown on a tube of old (#4546): its green words and black-and-white pictures, from once the card's
    /// lines are gone until the last page has faded out; not the card, and not the flight to Zebes.
    /// </summary>
    public bool ShownOnCrt => _phase is Phase.SettingUpFirstPage or Phase.WaitingForPageMusic or Phase.FadingInFirstPage or Phase.PageText
        or Phase.PageAwaitingInput or Phase.StartingLastPage or Phase.CrossfadingToScene or Phase.Scene or Phase.CrossfadingToPage or Phase.FadingOut;

    /// <summary>
    /// Samus reflected on the terminal while its pages show (#4679): at the corner of the standard screen the pages are
    /// laid out on, as strongly as the pages show through the crossfade to and from a scene and as the fade and the
    /// screen's darkness over them leave her.
    /// </summary>
    public Engine.Filters.GlassReflection? Reflection
    {
        get
        {
            if (_reflection is not { } reflection || _narration is not { Visible: true } narration)
                return null;
            ScreenFade fade = _fade ?? throw NotEntered();
            float strength = narration.Modulate.A * (1 - fade.Covering) * (1 - Session.Darkness.Covering);
            return new Engine.Filters.GlassReflection(reflection.GetTexture(), new Rect2(narration.GetGlobalTransformWithCanvas().Origin, reflection.Size), strength);
        }
    }

    /// <summary>The parts of the opening, in order, the pages and scenes going round until the last page.</summary>
    private enum Phase
    {
        /// <summary>The card's music is asked for.</summary>
        Initial,

        /// <summary>The screen is black until it has come.</summary>
        WaitingForCardMusic,

        /// <summary>The card fades in.</summary>
        FadingInCard,

        /// <summary>The card is held before its first piece of music plays.</summary>
        CaptivityLine,

        /// <summary>The card is held through that piece, and the second is asked for.</summary>
        PeaceLine,

        /// <summary>The second piece is waited for.</summary>
        WaitingForPeaceMusic,

        /// <summary>The card is held through it.</summary>
        HoldingCard,

        /// <summary>The card fades out.</summary>
        FadingOutCard,

        /// <summary>The pages take the card's place behind the black, and their music is asked for.</summary>
        SettingUpFirstPage,

        /// <summary>The pages' music is waited for.</summary>
        WaitingForPageMusic,

        /// <summary>The first page fades in as it begins to be typed.</summary>
        FadingInFirstPage,

        /// <summary>A page is typed out.</summary>
        PageText,

        /// <summary>A page is typed, and waits to be turned.</summary>
        PageAwaitingInput,

        /// <summary>The last page is started, an update after the press where there are subtitles.</summary>
        StartingLastPage,

        /// <summary>The page gives way to a scene.</summary>
        CrossfadingToScene,

        /// <summary>A scene is shown until it has run its course.</summary>
        Scene,

        /// <summary>The scene gives way to the next page.</summary>
        CrossfadingToPage,

        /// <summary>The last page fades out.</summary>
        FadingOut,

        /// <summary>The gunship flies to the colony.</summary>
        Flight,

        /// <summary>The opening is over.</summary>
        Finished,
    }

    /// <summary>The data file of how it is staged: how long its fades, its holds and its crossfades last, and how its pages are typed and skipped.</summary>
    private const string StagingFile = "cinematics/intro_staging.json";

    /// <summary>How many updates a fade of the whole screen takes.</summary>
    private int FadeUpdates => Staging().FadeUpdates;

    /// <summary>How many steps a fade of the whole screen goes in.</summary>
    private int FadeLevels => Staging().FadeLevels;

    /// <summary>How many turns of the music's queue a scene's piece of music waits once at its front.</summary>
    private int SceneMusicWait => Staging().SceneMusicWait;

    /// <summary>How long the card is held before its first piece of music.</summary>
    private int FirstLineUpdates => Staging().FirstLineUpdates;

    /// <summary>How long the card is held before its second piece of music.</summary>
    private int CaptivityUpdates => Staging().CaptivityUpdates;

    /// <summary>How long the card is held after its second piece of music has come.</summary>
    private int PeaceUpdates => Staging().PeaceUpdates;

    /// <summary>How long a crossfade lasts.</summary>
    private int CrossfadeUpdates => Staging().CrossfadeUpdates;

    /// <summary>How many steps a crossfade goes in.</summary>
    private int CrossfadeLevels => Staging().CrossfadeLevels;

    /// <summary>How many updates each step of a crossfade lasts.</summary>
    private int CrossfadeStepUpdates => Staging().CrossfadeStepUpdates;

    /// <summary>The brightest of the cartridge's steps of a colour's red, green or blue.</summary>
    private const int BrightestColourStep = 31;

    /// <summary>How many updates pass between one letter and the next.</summary>
    private int LetterUpdates => Staging().LetterUpdates;

    /// <summary>How long the last page is held.</summary>
    private int FinalPageUpdates => Staging().FinalPageUpdates;

    /// <summary>How long the page must wait, once the second press has come, before it may be turned.</summary>
    private int SecondPressHoldUpdates => Staging().SecondPressHoldUpdates;

    /// <summary>What its data file gives it; null until it begins.</summary>
    private IntroData? _data;

    /// <summary>How it is staged, as the data file of that says; null until it begins.</summary>
    private IntroStagingData? _staging;

    /// <summary>The timelines of what it shows, by the names its data gives them.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <summary>The part of the opening it is in.</summary>
    private Phase _phase;

    /// <summary>How many more updates the card is held.</summary>
    private int _wait;

    /// <summary>The number of the page being typed or last typed, the first being none.</summary>
    private int _page;

    /// <summary>The name of the scene that is up; empty with none.</summary>
    private string _scene = "";

    /// <summary>How many updates the crossfade under way has played.</summary>
    private int _crossfade;

    /// <summary>The fade of the whole screen; null until the opening begins.</summary>
    private ScreenFade? _fade;

    /// <summary>What the scenes between pages are shown in, whose colours can be changed as one; null until the opening begins.</summary>
    private GradedView? _sceneRoot;

    /// <summary>The frame of a flashback: black beside the cartridge's shot while one is up, and nowhere else.</summary>
    private ScreenFrame? _flashbackFrame;

    /// <summary>What holds the pages' words, their caret and their arrow; null until the opening begins.</summary>
    private Node2D? _narration;

    /// <summary>Samus's reflection on the terminal: her portrait and her eye, in a picture of their own (#4679).</summary>
    private SubViewport? _reflection;

    /// <summary>The card the opening begins with; null until it begins.</summary>
    private Sprite2D? _card;

    /// <summary>The words of the page, typed out a letter at a time; null until the opening begins.</summary>
    private PixelText? _words;

    /// <summary>The fonts of a typed letter's glow, brightest first, and how many updates each shows for.</summary>
    private readonly List<LetterFont> _glowFonts = [];

    /// <summary>How many updates each colouring of a letter's glow shows for.</summary>
    private int _glowStepUpdates;

    /// <summary>The letters still glowing, each laid over its place in the page's words, with how many updates it has glowed.</summary>
    private readonly List<(PixelText Letter, int Age)> _glowing = [];

    /// <summary>Where the corner of a page's first letter is on the standard screen.</summary>
    private PixelPosition _wordsAt;

    /// <summary>How wide and tall the cell of a letter is, in pixels.</summary>
    private int _cell;

    /// <summary>Samus's eye, over her portrait; null until the opening begins.</summary>
    private CinematicSprite? _eye;

    /// <summary>The caret that stands where the next letter comes; null until the opening begins.</summary>
    private CinematicSprite? _caret;

    /// <summary>The arrow that says the page may be turned, in the languages with subtitles; null while there is none.</summary>
    private CinematicSprite? _arrow;

    /// <summary>The words of the page being typed.</summary>
    private string _text = "";

    /// <summary>The typing of them: how many of their characters are shown, and how many more updates until the next letter.</summary>
    private readonly TypedLetters _letters = new();

    /// <summary>Whether the letter last typed is one that is heard, as every second one is.</summary>
    private bool _click;

    /// <summary>Whether the page is typed out, and the last page's hold over.</summary>
    private bool _pageFinished;

    /// <summary>How many updates the last page has been held once typed.</summary>
    private int _finalHold;

    /// <summary>Whether a press is waited for before the page may be turned by another.</summary>
    private bool _awaitingSecondSubtitle;

    /// <summary>How many more updates the page is held once that press has come.</summary>
    private int _subtitleHold;

    /// <summary>Whether a flashback's room has opened this update, and with it drawn the update's random number.</summary>
    private bool _roomOpenedUpdate;

    /// <summary>The circle that fills as shoot or start is held to skip the opening.</summary>
    private HoldToSkip? _skip;

    /// <summary>How many updates in a row shoot or start is held to skip the opening: three seconds (#5176).</summary>
    private int SkipHeldUpdates => Staging().SkipHeldUpdates;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<IntroData>(DataFile);
        _staging = Session.Content.Data<IntroStagingData>(StagingFile);
        IntroData read = _data;
        _timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, read.Timelines));

        // A flashback is framed as the cartridge frames it, while it is up; the rest of the opening fills the display.
        _flashbackFrame = new ScreenFrame { Name = "FlashbackFrame", Visible = false };
        AddChild(_flashbackFrame);

        // The colour behind the scenes lies on a layer of its own beneath them. A room shown in a scene draws its
        // tiles and what lies behind it at depths below everything else of its layer, and a colour laid in the same
        // layer would hide them.
        var behind = new ScreenLayer { Name = "Backdrop", Layer = 0 };
        AddChild(behind);
        var black = new ScreenCover { Name = "Black", Color = new Color(_data.Backdrop) };
        behind.AddChild(black);
        var scenes = new ScreenLayer { Name = "Scenes", Layer = 1 };
        AddChild(scenes);
        _sceneRoot = new GradedView { Name = "Scene", Modulate = new Color(1, 1, 1, 0) };
        scenes.AddChild(_sceneRoot);

        var pages = new ScreenLayer { Name = "Pages", Layer = 2 };
        AddChild(pages);
        _card = new Sprite2D { Name = "Card", Centered = false, Texture = Session.Content.LoadTexture(_data.FirstCard) };
        // Its words are written over it (#4829).
        PlacedWords.Lay(_card, _data.FirstCardWords, Session.Content, Session.Text);
        pages.AddChild(_card);
        _narration = new Node2D { Name = "Narration", Visible = false };
        pages.AddChild(_narration);

        // Her portrait, her eye over it, is her reflection on the terminal she types at: drawn in a picture of its own and
        // laid over the tube the pages are shown on, not drawn by it (#4679).
        _reflection = new SubViewport
        {
            Name = "Reflection", Size = GameSession.StandardScreen, TransparentBg = true, Disable3D = true,
            CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest, RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        AddChild(_reflection);
        _reflection.AddChild(Picture("Portrait", _data.Portrait, "portrait"));
        _eye = Sprite("eye", "eye");
        _reflection.AddChild(_eye);
        _narration.AddChild(Picture("FinalLine", _data.FinalLine, "final_line"));
        LetterFont font = LetterFont.Read(Session.Content, _data.Font);
        PlaceData wordsAt = Place("words");
        (_wordsAt, _cell) = (PixelPosition.FromWhole(wordsAt.X, wordsAt.Y), font.Cell.X);
        _words = new PixelText { Name = "Words", Font = font, Position = new Vector2(wordsAt.X, wordsAt.Y), VisibleCharacters = 0 };
        _narration.AddChild(_words);
        _letters.Begin(_words);
        _glowFonts.Clear();
        _glowFonts.AddRange(_data.GlowFonts.Select(glow => LetterFont.Read(Session.Content, glow)));
        _glowStepUpdates = _data.GlowStepUpdates;
        _caret = CinematicSprite.Of(Session.Content, _timelines.Get("caret"), _wordsAt);
        _caret.Name = "Caret";
        _narration.AddChild(_caret);

        _fade = new ScreenFade { Name = "Fade", Layer = 5, Levels = FadeLevels };
        AddChild(_fade);
        _fade.FadeOut(1);
        _fade.Step();

        // The hold to skip's circle lies over everything, the fade's black included.
        var skipLayer = new ScreenLayer { Name = "Skip", Layer = 6 };
        AddChild(skipLayer);
        _skip = new HoldToSkip { Name = "HoldToSkip", Visible = false, HeldUpdates = SkipHeldUpdates };
        skipLayer.AddChild(_skip);
        _phase = Phase.Initial;

        // No page is under way until the first is started.
        _pageFinished = true;
    }

    /// <inheritdoc/>
    protected override bool Play(int elapsed)
    {
        // Shoot or start held for three seconds skips the opening (#3034, #5176), and the new game begins, and so does a finger
        // held on a touch screen, a long press (#4842); under TAS SYNC and in a movie the hold does nothing, and the
        // opening plays through as on the cartridge.
        bool holding = !Settings.CartridgePlay.HoldsThroughout(Session) &&
            (_schemes.Armed(Session).HoldsShot(Input) || Input.IsHeld(Engine.Input.GameAction.Pause) || Input.Touches.Count > 0);
        if ((_skip ?? throw NotEntered()).Step(holding))
            return true;

        _roomOpenedUpdate = false;
        ScreenFade fade = _fade ?? throw NotEntered();
        switch (_phase)
        {
            case Phase.Initial:
                Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.LastMetroidInCaptivity);
                _phase = Phase.WaitingForCardMusic;
                break;

            case Phase.WaitingForCardMusic:
                // The card comes up once the music asked for has all been carried out.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInCard;
                break;

            case Phase.FadingInCard:
                fade.Step();
                if (fade.IsDone)
                    (_phase, _wait) = (Phase.CaptivityLine, FirstLineUpdates);
                break;

            case Phase.CaptivityLine:
                if (--_wait > 0)
                    break;
                Session.Sounds.RequestMusic(Music.LastMetroidInCaptivity);
                (_phase, _wait) = (Phase.PeaceLine, CaptivityUpdates);
                break;

            case Phase.PeaceLine:
                if (--_wait > 0)
                    break;
                Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.GalaxyAtPeace);
                Session.Sounds.RequestMusic(Music.GalaxyAtPeace, SceneMusicWait);
                _phase = Phase.WaitingForPeaceMusic;
                break;

            case Phase.WaitingForPeaceMusic:
                // The card is held from when the music asked for has all been carried out.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                (_phase, _wait) = (Phase.HoldingCard, PeaceUpdates);
                break;

            case Phase.HoldingCard:
                if (--_wait > 0)
                    break;
                fade.FadeOut(FadeUpdates);
                _phase = Phase.FadingOutCard;
                break;

            case Phase.FadingOutCard:
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.SettingUpFirstPage;
                break;

            case Phase.SettingUpFirstPage:
                (_card ?? throw NotEntered()).Visible = false;
                (_narration ?? throw NotEntered()).Visible = true;
                Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.Intro);
                Session.Sounds.RequestMusic(Music.Introduction, SceneMusicWait);
                _phase = Phase.WaitingForPageMusic;
                break;

            case Phase.WaitingForPageMusic:
                // The first page comes up once the music asked for has all been carried out.
                if (Session.Sounds.HasQueuedMusic)
                    break;
                StartPage(0, restoresCaret: false);
                fade.FadeIn(FadeUpdates);
                _phase = Phase.FadingInFirstPage;
                break;

            case Phase.FadingInFirstPage:
                fade.Step();
                if (fade.IsDone)
                    _phase = Phase.PageText;
                break;

            case Phase.PageText:
                // The page is typed below, and what follows its last letter is settled after it.
                break;

            case Phase.PageAwaitingInput:
                // Any button pressed turns the page, and a tap, or the mouse's click (#4843).
                if (_subtitleHold > 0)
                    _subtitleHold--;
                else if (Input.AnyPressed || Input.Pointer.Pressed)
                    TurnPage();
                break;

            case Phase.StartingLastPage:
                StartLastPage();
                break;

            case Phase.CrossfadingToScene:
                if (!StepCrossfade(toScene: true))
                    break;
                ClearWords();

                // A flashback's lights come on once it has come in.
                foreach (Engine.World.ColourEffect lights in _room?.GetChildren().OfType<Engine.World.ColourEffect>() ?? [])
                    lights.Triggered("start");
                _phase = Phase.Scene;
                break;

            case Phase.Scene:
                if (!SceneWantsNextPage())
                    break;
                StartPage(_page + 1, restoresCaret: true);
                (_phase, _crossfade) = (Phase.CrossfadingToPage, 0);
                break;

            case Phase.CrossfadingToPage:
                // A flashback's lights go out as the page comes back, their last colours shown until then.
                if (_crossfade == 0)
                {
                    foreach (Engine.World.ColourEffect lights in _room?.GetChildren().OfType<Engine.World.ColourEffect>() ?? [])
                        lights.Triggered("stop");
                }

                if (!StepCrossfade(toScene: false))
                {
                    // The scene's characters are gone from the crossfade's update before its last, as the cartridge
                    // takes them away then: its last step shows the scene's picture alone.
                    if (_crossfade == CrossfadeUpdates - 1)
                        SceneCharactersLeave();
                    break;
                }

                EndScene();
                _phase = Phase.PageText;
                break;

            case Phase.FadingOut:
                fade.Step();
                if (!fade.IsDone)
                    break;
                (_narration ?? throw NotEntered()).Visible = false;
                BeginFlight();
                _phase = Phase.Flight;
                break;

            case Phase.Flight:
                if (StepFlight())
                    _phase = Phase.Finished;
                break;

            case Phase.Finished:
                break;

            default:
                throw new InvalidOperationException($"The opening has no phase {_phase}.");
        }

        // The pages' eye and caret run from the update the first page is set up, while the screen is still black.
        if (_phase is >= Phase.WaitingForPageMusic and <= Phase.FadingOut)
            StepNarration();

        // A page typed out on this update waits from this update to be turned, and the last, held, fades from it.
        if (_phase == Phase.PageText && _pageFinished && !_awaitingSecondSubtitle)
        {
            if (_page == LastPage)
            {
                fade.FadeOut(FadeUpdates);
                _phase = Phase.FadingOut;
            }
            else
            {
                _phase = Phase.PageAwaitingInput;
            }
        }

        if (_scene.Length > 0)
            StepScene(_phase == Phase.CrossfadingToScene);

        // Every update of the old introduction draws one random number. A flashback's room draws it as it opens its
        // update, as play does; on any other update the opening draws it itself. Nothing of the opening outside a
        // room reads the number, so it is drawn here, once the update has settled whether a room was played.
        if (!_roomOpenedUpdate)
            Session.OpenUpdate();
        return _phase == Phase.Finished;
    }

    /// <inheritdoc/>
    protected override GameMode Next()
    {
        // The new game is loaded on the update after the opening's last: whatever the opening did with Samus is
        // forgotten there, and the game begins with her as she starts. A flashback skipped part way lets go of the
        // cartridge's look it was shown in.
        Session.Light.HoldsLooksOff = false;
        return Loading.GameLoad.OfNewGame(_newGameFacts);
    }

    /// <summary>Starts a page: its words begin to be typed from the top.</summary>
    /// <param name="page">The page's number, the first being none.</param>
    /// <param name="restoresCaret">Whether the caret, put away as the page before turned to a scene, is put back at the top.</param>
    private void StartPage(int page, bool restoresCaret)
    {
        IntroPageData entry = Data().Pages[page];
        _page = page;
        _text = Session.Text.Get(entry.Text);
        (_pageFinished, _finalHold, _awaitingSecondSubtitle, _subtitleHold) = (false, 0, false, 0);
        ClearGlows();
        PixelText words = _words ?? throw NotEntered();
        words.Text = _text;
        words.VisibleCharacters = 0;
        _letters.Begin(words);
        _letters.Wait = 2;
        _arrow?.QueueFree();
        _arrow = null;
        CinematicSprite caret = _caret ?? throw NotEntered();
        if (restoresCaret || page == LastPage)
        {
            caret.Visible = true;
            caret.Place = _wordsAt;
            caret.Play(_timelines.Get("caret"));
        }

        // The last page takes the place of everything before it, and her eye closes on it.
        if (page == LastPage)
            (_eye ?? throw NotEntered()).Play(_timelines.Get("eye_closing"));
    }

    /// <summary>Plays one update of the page: her eye, the caret, the next letter when it is due, and the glow of the letters lately typed.</summary>
    private void StepNarration()
    {
        TypeNarration();
        StepGlows();
    }

    /// <summary>
    /// A typed letter glows before it settles: it shows each of its glow's colourings for a while, brightest first,
    /// from the update it is typed on, and then the colour the page's words are in.
    /// </summary>
    private void StepGlows()
    {
        for (int index = _glowing.Count - 1; index >= 0; index--)
        {
            (PixelText letter, int age) = _glowing[index];
            int step = age / _glowStepUpdates;
            if (step >= _glowFonts.Count)
            {
                letter.QueueFree();
                _glowing.RemoveAt(index);
                continue;
            }

            letter.Font = _glowFonts[step];
            _glowing[index] = (letter, age + 1);
        }
    }

    /// <summary>Takes away every letter's glow, as a page's words go.</summary>
    private void ClearGlows()
    {
        foreach ((PixelText letter, _) in _glowing)
            letter.QueueFree();
        _glowing.Clear();
    }

    /// <summary>Her eye, the caret, and the next letter when it is due.</summary>
    private void TypeNarration()
    {
        (_eye ?? throw NotEntered()).Step();
        CinematicSprite caret = _caret ?? throw NotEntered();
        caret.Step();
        _arrow?.Step();
        if (_awaitingSecondSubtitle && (Input.AnyPressed || Input.Pointer.Pressed))
        {
            // The second press has come: the page is held a moment before it may be turned, its arrow gone meanwhile.
            _awaitingSecondSubtitle = false;
            _subtitleHold = SecondPressHoldUpdates;
            _arrow?.Play(_timelines.Get("next_page_arrow_delayed"));
            return;
        }

        if (_pageFinished)
            return;

        // Each letter is shown for its time before the next comes, the last as well: what follows the last waits for it.
        if (_letters.Waits())
            return;
        if (_letters.IsWhole)
        {
            FinishTyping(caret);
            return;
        }

        _letters.Wait = LetterUpdates;
        char letter = _text[_letters.Shown];
        if (!char.IsWhiteSpace(letter) && _glowFonts.Count > 0)
        {
            // The letter is laid over its place in the page's words, in its glow's colourings, until it settles.
            PixelPosition cell = CellOf(_letters.Shown);
            var glowing = new PixelText { Name = "Glow", Font = _glowFonts[0], Text = letter.ToString(), Position = new Vector2(cell.X.Whole, cell.Y.Whole) };
            (_narration ?? throw NotEntered()).AddChild(glowing);
            _glowing.Add((glowing, 0));
        }

        // Going on to the next line takes no time of its own.
        _letters.TypeNext(TypedLetters.Along.LineEndsAfter);
        int typed = _letters.Shown;
        caret.Place = typed < _text.Length ? CellOf(typed) : PixelPosition.FromWhole(_wordsAt.X.Whole, CellOf(typed - 1).Y.Whole + 2 * _cell);
        caret.ShowPlace();
        _click = !_click;
        if (!char.IsWhiteSpace(letter) && _click)
            Session.Sounds.Request(Data().TypingSound, channel: "text");
    }

    /// <summary>What follows the last letter of a page: the last page is held a while; any other shows it may be turned.</summary>
    /// <param name="caret">The caret, which blinks from now on.</param>
    private void FinishTyping(CinematicSprite caret)
    {
        if (_page == LastPage)
        {
            if (_finalHold == 0)
                caret.Play(_timelines.Get("caret_blinking"));
            if (++_finalHold <= FinalPageUpdates)
                return;
            _pageFinished = true;
            return;
        }

        _pageFinished = true;
        caret.Play(_timelines.Get("caret_blinking"));
        if (IsSubtitled)
        {
            PlaceData at = Place("next_page_arrow");
            _arrow = CinematicSprite.Of(Session.Content, _timelines.Get("next_page_arrow"), PixelPosition.FromWhole(at.X, at.Y));
            (_narration ?? throw NotEntered()).AddChild(_arrow);
            _awaitingSecondSubtitle = Data().Pages[_page].AwaitsSecondPress ?? false;
        }
    }

    /// <summary>Turns from a page to what it leads to: a scene, or the last page.</summary>
    private void TurnPage()
    {
        _arrow?.QueueFree();
        _arrow = null;
        string scene = Data().Pages[_page].Scene ?? "";
        if (scene.Length == 0)
        {
            // With subtitles the last page starts on the update after the press; without, on the same update.
            if (IsSubtitled)
                _phase = Phase.StartingLastPage;
            else
                StartLastPage();
            return;
        }

        (_caret ?? throw NotEntered()).Visible = false;
        BeginScene(scene);
        (_phase, _crossfade) = (Phase.CrossfadingToScene, 0);
    }

    /// <summary>The last page takes the place of the words before it and begins to be typed.</summary>
    private void StartLastPage()
    {
        ClearWords();
        StartPage(LastPage, restoresCaret: true);
        _phase = Phase.PageText;
    }

    /// <summary>
    /// Plays one update of a crossfade between the page and the scene, and returns whether it has ended. One gives
    /// way to the other a step at a time.
    /// </summary>
    /// <param name="toScene">Whether the scene comes in, or the page.</param>
    private bool StepCrossfade(bool toScene)
    {
        _crossfade++;
        int scene = _crossfade / CrossfadeStepUpdates;
        if (!toScene)
            scene = CrossfadeLevels - scene;
        (_sceneRoot ?? throw NotEntered()).Modulate = new Color(1, 1, 1, CrossfadeShown(scene));
        (_narration ?? throw NotEntered()).Modulate = new Color(1, 1, 1, CrossfadeShown(CrossfadeLevels - scene));
        return _crossfade >= CrossfadeUpdates;
    }

    /// <summary>
    /// How much of a side of a crossfade shows at a level of it. The cartridge scales each of a colour's 31 steps by
    /// the level and rounds down, so a level at which even the brightest rounds to nothing shows only black.
    /// </summary>
    /// <param name="level">The level, from 0, nothing of it, to <see cref="CrossfadeLevels"/>, the whole.</param>
    private float CrossfadeShown(int level) => level * BrightestColourStep / CrossfadeLevels == 0 ? 0 : (float)level / CrossfadeLevels;

    /// <summary>Takes away the page's words, and the glow of its letters with them.</summary>
    private void ClearWords()
    {
        PixelText words = _words ?? throw NotEntered();
        (_text, words.Text, words.VisibleCharacters) = ("", "", 0);
        _letters.Begin(words);
        ClearGlows();
    }

    /// <summary>Where the cell of the letter at an index of the page's words is on the screen.</summary>
    /// <param name="index">The letter's number among the words' characters, line feeds counted.</param>
    private PixelPosition CellOf(int index)
    {
        int column = 0, row = 0;
        for (int at = 0; at < index; at++)
        {
            if (_text[at] == (char)10)
                (column, row) = (0, row + 1);
            else if (!char.IsControl(_text[at]))
                column++;
        }

        return PixelPosition.FromWhole(_wordsAt.X.Whole + column * _cell, _wordsAt.Y.Whole + row * _cell);
    }

    /// <summary>The number of the last page.</summary>
    private int LastPage => Data().Pages.Count - 1;

    /// <summary>Whether the language set is one of those the opening has subtitles in, by the cartridge's language it is built on.</summary>
    private bool IsSubtitled => Data().SubtitledLanguages?.Contains(Game.Settings.CartridgeLanguage.Of(Session)) ?? false;

    /// <summary>A sprite playing one of the opening's timelines at the place the data gives a name.</summary>
    /// <param name="timeline">The name of its timeline.</param>
    /// <param name="place">The name of its place, which it is also named for.</param>
    /// <returns>The sprite, drawn by nothing yet.</returns>
    private CinematicSprite Sprite(string timeline, string place)
    {
        PlaceData at = Place(place);
        CinematicSprite sprite = CinematicSprite.Of(Session.Content, _timelines.Get(timeline), PixelPosition.FromWhole(at.X, at.Y));
        sprite.Name = place;
        return sprite;
    }

    /// <summary>One of the opening's still pictures, with its corner at the place the data gives a name.</summary>
    /// <param name="name">What the node is named.</param>
    /// <param name="picture">The picture's path in the assets tree.</param>
    /// <param name="place">The name of the place in the data.</param>
    /// <returns>The picture, drawn by nothing yet.</returns>
    private Sprite2D Picture(string name, string picture, string place)
    {
        PlaceData at = Place(place);
        return new Sprite2D
        {
            Name = name, Centered = false, Position = new Vector2(at.X, at.Y), Texture = Session.Content.LoadTexture(picture),
        };
    }

    /// <summary>The place the opening's data gives the name <paramref name="name"/>.</summary>
    /// <param name="name">The place's name.</param>
    /// <exception cref="ContentException">The data gives no place that name.</exception>
    private PlaceData Place(string name) =>
        Data().Places.TryGetValue(name, out PlaceData? at) ? at : throw new ContentException(DataFile, $"gives no place \"{name}\".");

    /// <summary>What its data file gives it, once it has begun.</summary>
    private IntroData Data() => _data ?? throw NotEntered();

    /// <summary>How it is staged, once it has begun.</summary>
    private IntroStagingData Staging() => _staging ?? throw NotEntered();

    /// <summary>The error of asking for any part of it before it has begun, or before that part is set up.</summary>
    private static InvalidOperationException NotEntered() => new("The opening has not begun.");
}
