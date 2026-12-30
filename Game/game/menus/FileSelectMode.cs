using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <summary>
/// The cartridge's choice of saved game, shown where play is held to the cartridge's (<see cref="MainMenu.SavesOf"/>); the menus'
/// own is <see cref="SavedGamesMode"/>. Its first page shows the three saved games, each with the energy and play time it holds
/// or that it holds nothing, a helmet beside each, and under them copying, clearing and leaving; a missile points at
/// the row chosen, and under them IMPORT, which takes a saved game from a cartridge's kept memory (<see cref="ImportSaveMode"/>,
/// #4944). Choosing a saved game turns its helmet to face out and goes on to the options, from where the game
/// starts. Copying asks which saved game, then over which, then whether; clearing asks which, then whether; each says
/// when it is done. Leaving goes back to the title. The pointer marks the row it moves onto, of those the cursor can be
/// on, and chooses the one it presses; it goes back as cancel does (#4627).
/// </summary>
/// <remarks>
/// Its data names its "backdrop" colour and "background" picture, with how many columns at each side of it show only
/// stars ("background_stars_width", shown again beyond the sides of a wide screen); under "pages" a whole picture for each page
/// ("main_with_data", "main_empty", "copy_source", "copy_destination", "copy_confirm", "copy_completed",
/// "clear_selection", "clear_confirm", "clear_completed"); under "borders" the heading of the main page, of copying
/// and of clearing ("main", "copy", "clear"), each a "picture" and the "x" and "y" of its corner; the pictures laid
/// over a page for a saved game: "energy", "no_data", "time_colon", "tank_filled", "tank_empty", the ten "digits"
/// and the names of the words of each saved game's letter ("slot_names"), which a question writes into its sentence's
/// placeholders {source} and {destination} (#4834); where a saved game's are laid on the main page ("main_slots") and
/// on the others ("data_slots"), each with "energy", "health", "no_data", "time" and the "cursor" beside it, and on
/// the main page its "helmet"; under "places" the cursor beside the other rows ("cursor_copy", "cursor_clear",
/// "cursor_exit", "cursor_import", "cursor_data_exit", "cursor_yes", "cursor_no") and the arrow of each copy ("arrow_" and the two saved games' numbers, as
/// "arrow_1_2"); under "arrows" the timeline of each copy's arrow by the same numbers; how wide a digit is
/// ("glyph_width"), how many digits along the colon of a time stands ("colon_column"), the most a part of a time
/// shows ("largest_time_part"), a tank's "tank_size", the column and
/// row of the first from the word energy ("tank_column", "tank_row") and how many make a row ("tanks_per_row");
/// the updates it stays black, nothing moving, as it is come to before it fades in ("entry_black_updates"); the
/// levels of brightness its fades go through ("fade_levels") and the updates each level lasts ("fade_updates_per_level");
/// the sounds of the cursor moving, of a saved game chosen and of an answer given ("move_sound", "select_sound",
/// "confirm_sound"); and the timelines "cursor", "helmet_away", "helmet_turn" (which ends by staying on its last
/// picture) and the arrows'.
/// </remarks>
public partial class FileSelectMode : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<Compatibility.KeptExploredMaps>
{
    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private Compatibility.KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.KeptExploredMaps>.Take(Compatibility.KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The data file of what it shows.</summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "menus/file_select.json";

    /// <summary>How many saved games its pages show: as many as the game keeps (<see cref="GameDefinition.SaveSlots"/>), which its file must lay.</summary>
    private int SavedGames => Session.Saves.Slots;

    /// <summary>The rows of the main page under the saved games.</summary>
    private int CopyRow => SavedGames;

    /// <inheritdoc cref="CopyRow"/>
    private int ClearRow => SavedGames + 1;

    /// <inheritdoc cref="CopyRow"/>
    private int ExitRow => SavedGames + 2;

    /// <inheritdoc cref="CopyRow"/>
    private int ImportRow => SavedGames + 3;

    /// <summary>The row under the saved games on the other pages.</summary>
    private int DataExitRow => SavedGames;

    /// <summary>What the screen is asking.</summary>
    private enum Asking
    {
        /// <summary>Which saved game to play, or what else to do.</summary>
        Main,

        /// <summary>Nothing: the chosen saved game's helmet is turning.</summary>
        HelmetTurns,

        /// <summary>Which saved game to copy.</summary>
        CopyFrom,

        /// <summary>Which saved game to copy it over.</summary>
        CopyTo,

        /// <summary>Whether to copy.</summary>
        CopyConfirm,

        /// <summary>Nothing: the copy is done.</summary>
        CopyDone,

        /// <summary>Which saved game to clear.</summary>
        ClearWhich,

        /// <summary>Whether to clear it.</summary>
        ClearConfirm,

        /// <summary>Nothing: it is cleared.</summary>
        ClearDone,
    }

    /// <summary>The helmet beside each saved game, in their order, shown on the main page alone.</summary>
    private readonly List<CinematicSprite> _helmets = [];

    /// <summary>What <see cref="DataFile"/> says of the screen; null until it is shown.</summary>
    private FileSelectData? _data;

    /// <summary>The timelines that file gives, of the cursor, the helmets and the arrows; null until it is shown.</summary>
    private TimelineSet? _timelines;

    /// <summary>The picture of the page shown, with its words; null until the screen is shown.</summary>
    private Sprite2D? _page;

    /// <summary>The page's heading; null until the screen is shown.</summary>
    private Sprite2D? _border;

    /// <summary>What holds the pictures and figures of each saved game, made anew for each page; null until the screen is shown.</summary>
    private Node2D? _fields;

    /// <summary>The missile that points at the row chosen, hidden on a page that says a thing is done; null until the screen is shown.</summary>
    private CinematicSprite? _cursor;

    /// <summary>A take a tap asked for, waiting out its flash (#4838).</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>The arrow from the saved game copied to the one copied over, seen only while it asks whether to copy; null until the screen is shown.</summary>
    private ActorVisual? _arrow;

    /// <summary>Where the copy arrow's colours stand in their timeline: kept from one copy asked to the next, and none before the first.</summary>
    private TimelinePlayer? _arrowColours;

    /// <summary>What the screen comes up out of black and goes back into it by; null until it is shown.</summary>
    private ScreenFade? _fade;

    /// <summary>What is done once the screen has faded out: it gives the mode to go to, or null to stay and fade back in. Null while no fade out is on.</summary>
    private Func<GameMode?>? _afterFade;

    /// <summary>What the page shown asks.</summary>
    private Asking _asking;

    /// <summary>The row the cursor is on on the main page: a saved game, from 0, or one of the rows under them.</summary>
    private int _row;

    /// <summary>The row it is on on the pages that ask which saved game: a saved game, from 0, or the way out.</summary>
    private int _dataRow;

    /// <summary>The saved game to copy or to clear, from 0.</summary>
    private int _from;

    /// <summary>The saved game to copy over, from 0.</summary>
    private int _to;

    /// <summary>Whether the cursor is on yes, on a page that asks whether.</summary>
    private bool _yes = true;

    /// <summary>How many updates of the chosen saved game's helmet turning are left.</summary>
    private int _turnLeft;

    /// <summary>How many updates the screen still stays black as it is come to, nothing moving.</summary>
    private int _blackLeft;

    /// <summary>How many updates each fade takes: so many a level of brightness, as the data has it.</summary>
    private int _fadeLength;

    /// <summary>What the sounds are given as the update now taken closes: nothing on one that finishes a wait for a frame of the display.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<FileSelectData>(DataFile);
        if (_data.MainSlots.Count < SavedGames || _data.DataSlots.Count < SavedGames)
            throw new ContentException(DataFile, $"lays {Math.Min(_data.MainSlots.Count, _data.DataSlots.Count)} saved games, and the game keeps {SavedGames}.");
        FileSelectData read = _data;
        _timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, read.Timelines));
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        var backdrop = new ScreenCover { Name = "Backdrop", Color = new Color(_data.Backdrop) };
        layer.AddChild(backdrop);
        layer.AddChild(StarsBackdrop.Of(Session.Content, _data.Background, _data.BackgroundStarsWidth));
        _page = new Sprite2D { Name = "Page", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        layer.AddChild(_page);
        _fields = new Node2D { Name = "Fields" };
        layer.AddChild(_fields);
        _border = new Sprite2D { Name = "Border", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        layer.AddChild(_border);
        for (int game = 0; game < SavedGames; game++)
        {
            CinematicSprite helmet = CinematicSprite.Of(Session.Content, _timelines.Get("helmet_away"), At(Helmet(_data.MainSlots[game])));
            helmet.Name = $"Helmet{game + 1}";
            _helmets.Add(helmet);
            layer.AddChild(helmet);
        }

        _arrow = new ActorVisual { Name = "Arrow", Visible = false };
        layer.AddChild(_arrow);
        _arrow.Bind(Session.Content);
        _cursor = CinematicSprite.Of(Session.Content, _timelines.Get("cursor"), PixelPosition.Origin);
        _cursor.Name = "Cursor";
        layer.AddChild(_cursor);
        _fade = new ScreenFade { Name = "Fade", Layer = 20 };
        AddChild(_fade);
        _row = Math.Clamp(Session.Slot, 1, SavedGames) - 1;
        ShowMain();
        // Its fades go through so many levels of brightness, each lasting so many updates, by the engine's own
        // stepped fade.
        _fade.Levels = _data.FadeLevels;
        _fadeLength = _fade.Levels * _data.FadeUpdatesPerLevel;
        BeginFade(brightening: true);
        _blackLeft = _data.EntryBlackUpdates;
    }

    /// <inheritdoc/>
    public override bool GivesMusicItsTurn => !EntryWaitsOutDisplayFrame;

    /// <inheritdoc/>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // Every update of the old choice of saved game draws a random number first and gives the sounds their turns,
        // but for one that finishes a wait for a frame of the display.
        if (!EntryWaitsOutDisplayFrame)
            Session.OpenUpdate();
        _closing = EntryWaitsOutDisplayFrame ? ClosingSoundWork.None : ClosingSoundWork.Usual;

        // As the old game's screen is made, it stays black a few updates, nothing moving, before it fades in.
        if (_blackLeft > 0)
        {
            _blackLeft--;
            return this;
        }

        (_cursor ?? throw NotShown()).Step();
        foreach (CinematicSprite shown in _helmets)
            shown.Step();
        if (_afterFade is { } then)
        {
            StepFade();
            if (!FadeDone)
                return this;
            _afterFade = null;
            if (then() is { } next)
                return next;
            BeginFade(brightening: true);
            return this;
        }

        if (!FadeDone)
        {
            StepFade();
            return this;
        }

        switch (_asking)
        {
            case Asking.Main:
                StepMain(input);
                break;
            case Asking.HelmetTurns:
                // The turn ends once its last picture has shown its while; confirming again cuts it short. The helmet
                // keeps the picture it has through the fade.
                // The cartridge's options follow: this screen is shown only where play is held to the cartridge's.
                if (--_turnLeft <= 0 || Confirms(input))
                    FadeOutTo(() => new OptionsMode());
                break;
            case Asking.CopyFrom:
            case Asking.ClearWhich:
                StepWhich(input);
                break;
            case Asking.CopyTo:
                StepCopyTo(input);
                break;
            case Asking.CopyConfirm:
                StepArrow();
                StepConfirm(input);
                break;
            case Asking.ClearConfirm:
                StepConfirm(input);
                break;
            case Asking.CopyDone:
            case Asking.ClearDone:
                // Any button newly pressed leaves the page, and the pointer pressed or asking to go back.
                if (input.AnyPressed || input.Pointer.Pressed || input.Pointer.Back)
                {
                    MoveSound();
                    _row = Math.Clamp(Session.Slot, 1, SavedGames) - 1;
                    FadeOutTo(BackToMain);
                }

                break;
            default:
                throw new InvalidOperationException($"The choice of saved game has no question {_asking}.");
        }

        return this;
    }

    /// <summary>
    /// Whether the update finishes a wait for a frame of the display: in the old game the second of the black updates
    /// (after the screen is blanked) and the last (after it is set up).
    /// </summary>
    private bool EntryWaitsOutDisplayFrame => _blackLeft == 1 || _blackLeft == ScreenData().EntryBlackUpdates - 1;

    /// <summary>Whether any saved game holds anything.</summary>
    private bool AnySaved => Enumerable.Range(1, SavedGames).Any(Session.Saves.Has);

    /// <summary>
    /// Gives the explored maps the cartridge keeps what choosing <paramref name="session"/>'s saved game does to them: a saved
    /// game sets the copies from what it saved and loads the live map from the copy of the area it is taken up in; a new one
    /// clears the copies and leaves the live map as it was.
    /// </summary>
    /// <param name="session">The game, whose slot is the one chosen.</param>
    /// <param name="maps">The explored maps the cartridge keeps.</param>
    internal static void TakeSlotMaps(GameSession session, Compatibility.KeptExploredMaps maps)
    {
        if (!session.Saves.Has(session.Slot))
        {
            maps.ClearCopies();
            return;
        }

        maps.LoadFile(session, session.Saves.Read(session.Slot));
        maps.LoadLive(GameLoad.SavedArea(session));
    }

    /// <summary>Asks for the sound of the cursor moving, which choosing and leaving are heard by too.</summary>
    private void MoveSound() => Sound(screen => screen.MoveSound);

    /// <summary>Asks for one of the screen's sounds.</summary>
    /// <param name="sound">Which, picked from the screen's data.</param>
    private void Sound(Func<FileSelectData, string> sound) => Session.Sounds.Request(sound(ScreenData()), channel: "menu");

    /// <summary>Where one of the data's named places is on the standard screen.</summary>
    /// <param name="name">A cursor's or an arrow's place, as the data names it, such as "cursor_copy".</param>
    private PixelPosition Place(string name) => At(ScreenData().Places[name]);

    /// <summary>A place of the data as the sprites are placed by.</summary>
    /// <param name="at">Whole pixels of the standard screen, across and down.</param>
    private static PixelPosition At(PlaceData at) => PixelPosition.FromWhole(at.X, at.Y);

    /// <summary>Where a saved game's helmet stands on the main page.</summary>
    /// <param name="slot">The main page's places for that saved game.</param>
    /// <exception cref="ContentException">The data places no helmet for it.</exception>
    private PlaceData Helmet(FileSlotData slot) => slot.Helmet ?? throw new ContentException(DataFile, "places no helmet for a saved game of the main page.");

    /// <summary>What <see cref="DataFile"/> says of the screen; an error before it is shown.</summary>
    private FileSelectData ScreenData() => _data ?? throw NotShown();

    /// <summary>The timelines of that file; an error before the screen is shown.</summary>
    private TimelineSet Timelines() => _timelines ?? throw NotShown();

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The choice of saved game has not been shown.");
}
