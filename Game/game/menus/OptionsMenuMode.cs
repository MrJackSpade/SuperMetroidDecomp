using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The Godot game's own options menu: a page for each kind of setting (graphics, controls, gameplay, audio, text),
/// each a row for each setting with what it is now set to. The tester's debug settings are a page of their own, listed
/// nowhere: item select on the pause screen opens it alone (<see cref="DebugOver"/>, #4572). It is come to from the home
/// screen, where what is set is the home layer of the settings that every new game starts from, and over the paused
/// game, where what is set is that game's own layer, which overrides the home layer for it alone and is kept with its save
/// as the menu is left, so that going back to the save keeps it (<see cref="IConfiguration"/>, #4506). Up and down move
/// between the rows; left, right and confirm change a setting, confirm opens a page; cancel goes back a page, and from the
/// first leaves, as confirm does on the row a page is left by. The pointer marks the row it moves onto and confirms the
/// one it presses; its wheel steps the setting it is over, as left and right do, and elsewhere moves through a page with
/// more rows than show, as up and down do; and it goes back as cancel does (#4627). Over the paused game, pause and item
/// select leave at once.
/// What a page holds and what the presses do are the menu's; how it shows is its look's (<see cref="IOptionsLook"/>). At
/// home and as a page of the pause screen it is the CONFIGURATION page, a tab for each kind, the pages a kind opens for
/// its own settings grouped in its tab, drawn as a page of the pause screen (<see cref="PauseOptionsLook"/>, #4692) in the
/// pause screen's dress (<see cref="OptionsDress"/>), the same screen in both places: the cursor moves between the row of
/// tabs and the tab's settings, and the display's bottom right corner says what the buttons do on the row chosen
/// (<see cref="CornerButtons"/>), a tap there pressing its button. On the pause screen L and R still turn its pages, its
/// bar stands at the foot and QUIT TO TITLE ends the row of tabs; at home there is no bar, and cancel on the row leaves. The
/// tester's debug page, shown alone, is drawn as a list in the look of the game's own menus (<see cref="ListedOptionsLook"/>).
/// Nothing of it is the cartridge's.
/// </summary>
public partial class OptionsMenuMode : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<TesterAssists>, Engine.Core.ITakes<SamusSchemes>, Engine.Core.ITakes<ShownSettings>, Engine.Core.ITakes<HudStyles>, Engine.Core.ITakes<ReleaseCheck>, Engine.Core.ITakes<MenusCarried>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

    /// <summary>The session's check for a newer release, handed as this is made.</summary>
    private ReleaseCheck _release = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ReleaseCheck>.Take(ReleaseCheck service) => _release = service;

    /// <summary>The session's tester's assists, handed as this is made.</summary>
    private TesterAssists _assists = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<TesterAssists>.Take(TesterAssists service) => _assists = service;

    /// <summary>The session's control schemes, handed as this is made.</summary>
    private SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<SamusSchemes>.Take(SamusSchemes service) => _schemes = service;

    /// <summary>The session's looks shown as the player's settings have them, handed as this is made.</summary>
    private ShownSettings _shownSettings = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ShownSettings>.Take(ShownSettings service) => _shownSettings = service;

    // Every word the menu shows is the game's, in its text, asked for by name (#4834); a page is known by the name of
    // its heading's words, which is the same in every language.

    /// <summary>The first page where it lists the others.</summary>
    private const string ListingPage = "menu_options";

    /// <summary>The first page as a page of the pause screen, which holds every setting.</summary>
    private const string ConfigurationPage = "menu_configuration";

    /// <summary>The tester's debug page, which is shown alone or not at all.</summary>
    private const string DebugPage = "menu_debug";

    /// <summary>The pages of the kinds of setting, and the pages they open.</summary>
    private const string GraphicsPage = "menu_graphics", ControlsPage = "menu_controls", GameplayPage = "menu_gameplay",
        AudioPage = "menu_audio", TextPage = "menu_text", MappingPage = "menu_mapping", AdvancedPage = "menu_advanced",
        FilterPage = "menu_filter", TouchMappingPage = "menu_touch_mapping",
        PacePage = "menu_pace", SoundTextPage = "menu_audio_text", PresetsPage = "menu_presets", FindPage = "menu_find", ResetAllPage = "menu_reset_all",
        GamepadPage = "menu_gamepad", TouchPage = "menu_touch", LightingPage = "menu_lighting", DisplayPage = "menu_display",
        HudPage = "menu_hud";

    /// <summary>The page TAS SYNC asks on before it is switched on (#4828), headed as the row is.</summary>
    private const string TasSyncPage = "menu_tas_sync";

    /// <summary>The page RESTART tells on that the game is about to start again, so that it is not taken for a fault (#4898), headed as the row is.</summary>
    private const string RestartPage = "menu_restart";

    /// <summary>The page of the folder the saves, the mods and the options are kept in, on Android (#5091), and the one its row tells on that the game starts again to ask for another.</summary>
    private const string FolderPage = "menu_folder", FolderRestartPage = "menu_folder_choose";

    /// <summary>
    /// The pages a kind opens that are groups of its tab as a page of the pause screen, under their headings, rather than
    /// pages of their own: the lighting's, the HUD's and the display's, under GRAPHICS, and the gamepad's, under CONTROLS.
    /// The filter's is a page of its own, as it lists every preset the mods give.
    /// </summary>
    private static readonly string[] GroupedPages = [LightingPage, HudPage, DisplayPage, GamepadPage];

    /// <summary>The pages grouped in a tab now: in the modern look the display's is a tab of its own, so that GRAPHICS has less to scroll.</summary>
    private string[] GroupedNow => Drawn ? [LightingPage, HudPage, GamepadPage] : GroupedPages;

    /// <summary>Where a list of the Mapping page's rows stands its buttons across, clear of its longest row.</summary>
    private const int MappingValueX = 200;

    /// <summary>Where a list of a page with long names and short settings stands its settings across, clear of its longest row.</summary>
    private const int WideValueX = 216;

    /// <summary>
    /// Where the Controls page's list stands its settings across: clear of BACKGROUND INPUT, which ends where the other
    /// pages' settings begin, with its longest setting, CLASSIC, ending at the screen's edge.
    /// </summary>
    private const int ControlsValueX = 200;

    /// <summary>
    /// Where the Filter page's rows stand their names across, nearer the screen's left than other pages' for the presets'
    /// long names, and how many letters of a name, or of what is searched for, it shows (#4927): the screen's from there
    /// on, less the room for ON after it.
    /// </summary>
    private const int FilterNameX = 24, FilterNameLetters = (OptionsMenuLook.ScreenWidth - FilterNameX) / OptionsMenuLook.CellWidth - 3;

    /// <summary>Where the Filter page's search is typed: the screen's foot, and how tall its strip is.</summary>
    private const int SearchY = OptionsMenuLook.ScreenHeight - 24, SearchHeight = 16;

    /// <summary>How many minutes one step of the ending's time is, and the most it can be set to.</summary>
    private const int EndingStep = 60, EndingMost = 99 * 60;

    /// <summary>The mode of the game being played that the menu lies over and hands back to; null at home.</summary>
    private readonly GameMode? _over;

    /// <summary>The name of the room being played, which the debug page shows; empty at home, and for a room made from no scene.</summary>
    private readonly string _room;

    /// <summary>The pages of settings, and how the player works the one shown; null until the menu is shown.</summary>
    private OptionsBook? _book;

    /// <summary>The look, the fades and the sounds of the options, as their data gives them; null until the menu is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>What draws the pages: as lists, or as a page of the pause screen; null until the menu is shown.</summary>
    private IOptionsLook? _look;

    /// <summary>What the menu comes up out of black and goes back into it by; null until it is shown.</summary>
    private ScreenFade? _fade;

    /// <summary>Gives what follows once the menu has faded out, null to stay in it; null itself while it is not leaving.</summary>
    private Func<GameMode?>? _afterFade;

    /// <summary>Which way the options are turned from on the next update, once the button pressed has been seen lit.</summary>
    private bool? _turning;

    /// <summary>Whether the options are fading out for play, which the screen they are a page of goes into its blocks with.</summary>
    private bool _leavingForPlay;

    /// <summary>
    /// As a page of the pause screen, how many of the pages, from the first, are the CONFIGURATION page's tabs, a kind of
    /// setting each; their headings, which the row of tabs shows; whether the cursor is on that row, rather than on a
    /// setting; and whether it is on QUIT TO TITLE, at the row's end, rather than on the tab shown.
    /// </summary>
    private int _tabCount;

    /// <summary>The names of the tabs, in order, as the row of them shows them; none elsewhere than on the pause screen.</summary>
    private IReadOnlyList<string> _tabNames = [];

    /// <summary>Whether the cursor is on the row of tabs, rather than on a setting.</summary>
    private bool _onTabs;

    /// <summary>Whether it is on QUIT TO TITLE, at the end of that row, rather than on the tab shown.</summary>
    private bool _quitChosen;

    /// <summary>The top of the page in the modern look, where the title's menus are listed.</summary>
    private MenuTop? _top;

    /// <summary>The look as a page of the pause screen, which shows the row of tabs; null elsewhere.</summary>
    private ITabbedOptionsLook? _tabsLook;

    /// <summary>
    /// Whether the settings are a page of the modern looks every main menu shares, at the title or on the paused game's sheet:
    /// as it was when they were opened, since TAS SYNC, which has the menus as the cartridge's, can be switched on them.
    /// </summary>
    private bool Drawn { get; set; }

    /// <summary>The HUD hidden while the sheet is down, which it would be drawn over, as it is over the game's whole picture; shown while it is lifted from the room, and again as it goes.</summary>
    private Engine.Ui.GameHud? _hiddenHud;

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (_hiddenHud is { } hud && IsInstanceValid(hud))
            hud.Visible = true;
        _hiddenHud = null;
        base._ExitTree();
    }

    /// <summary>Whether they are on a sheet dropped over the pause screen, as it was when they were opened.</summary>
    private bool _sheeted;

    /// <summary>Whether the row of tabs has no QUIT TO TITLE at its end: at home, and on the sheet, which has it at the top's far end.</summary>
    private bool TabsAlone => AtHomeScreen || _sheeted;

    /// <summary>The page TAS SYNC was asked for on, by its name, which its own page goes back to: the tab it is on, or the one that finds settings.</summary>
    private string _tasSyncFrom = GameplayPage;

    /// <summary>The button mapping the Mapping page binds by, made as the menu is come to.</summary>
    private CartridgeMapping? _mapping;


    /// <summary>
    /// What the button a Mapping row was last given gives, while it is held yet from being given: the press was the row's,
    /// and gives the menu none of it until it is let go (#5048).
    /// </summary>
    private GameAction[] _givenAsBound = [];

    /// <summary>The input of the Mapping row confirmed, whose button is the next pressed; null while no row waits for one.</summary>
    private string? _binding;

    /// <summary>The layout being made for a controller from the Advanced page; null while none is.</summary>
    private ControllerSetup? _setup;

    /// <summary>The presets the mods give, read once as the Filter page first needs them; null until then.</summary>
    private IReadOnlyList<string>? _presets;

    /// <summary>What the Filter page's list is narrowed to: the presets whose place holds it, in any case (#4927); empty for all.</summary>
    private string _presetSearch = "";

    /// <summary>The layer the Filter page's search is typed on while it is asked for; null while it is not.</summary>
    private ScreenLayer? _searchLayer;

    /// <summary>The Filter page's search as it is typed, while it is asked for; null while it is not.</summary>
    private Typing? _searchTyping;
    /// <summary>Whether ALL EQUIPMENT was already on as the menu was come to: only switching it on here gives the equipment as it is left.</summary>
    private bool _grantedAtEntry;

    /// <summary>The screen the row just confirmed opens, laid over the menu, which hands back to it; null for a row that opens none.</summary>
    private GameMode? _opening;


    /// <summary>The menu as it is come to one way or another: <see cref="AtHome"/>, <see cref="Over"/> or <see cref="DebugOver"/>.</summary>
    /// <param name="over">The mode of the game being played it lies over; null at home.</param>
    /// <param name="room">The name of the room being played, for the debug page; empty for none.</param>
    /// <param name="debugOnly">Whether it is the debug page alone.</param>
    private OptionsMenuMode(GameMode? over, string room, bool debugOnly = false)
    {
        _debugOnly = debugOnly;
        _over = over;
        _room = room;
    }

    /// <summary>
    /// The menu come to from the home screen, setting the home layer, and going back to the home screen.
    /// </summary>
    public static OptionsMenuMode AtHome() => new(over: null, room: "");

    /// <summary>
    /// The menu laid over <paramref name="over"/>, a mode of the game being played, which it hands back to, setting that
    /// game's layer. The debug page names under its heading the room being played, by the scene it is made from
    /// (<paramref name="roomScene"/>), so that a tester can report where; a room made from no scene is not named.
    /// </summary>
    /// <param name="over">The mode, kept beneath the menu; the pause screen has the menu as one of its pages.</param>
    /// <param name="roomScene">The path of the room's scene; empty for a room made from none.</param>
    public static OptionsMenuMode Over(GameMode over, string roomScene)
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(roomScene);
        return new OptionsMenuMode(over, RoomName(roomScene));
    }

    /// <summary>
    /// The tester's debug page alone, laid over the pause screen (<paramref name="over"/>), which item select opens and
    /// leaving hands back to; Start goes on to play, as from the options. The room being played is named under its
    /// heading, as <see cref="Over"/> names it (#4572).
    /// </summary>
    /// <param name="over">The pause screen, kept beneath the page.</param>
    /// <param name="roomScene">The path of the room's scene; empty for a room made from none.</param>
    public static OptionsMenuMode DebugOver(GameMode over, string roomScene)
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(roomScene);
        return new OptionsMenuMode(over, RoomName(roomScene), debugOnly: true);
    }

    /// <summary>The room a scene makes, named as the debug page names it.</summary>
    /// <param name="roomScene">The scene's path, of which the file's name without its ending is taken, its underscores as spaces.</param>
    private static string RoomName(string roomScene) => System.IO.Path.GetFileNameWithoutExtension(roomScene).Replace('_', ' ');

    /// <summary>Whether it is the tester's debug page alone, opened by item select on the pause screen (#4572).</summary>
    private readonly bool _debugOnly;

    /// <summary>
    /// The screen it is a page of, whose bar it shows and whose buttons turn from it to that screen's other pages: the
    /// pause screen it is laid over, but not for the debug page, which is no page of it.
    /// </summary>
    private IPageRing? Ring => _debugOnly ? null : _over as IPageRing;

    /// <summary>What it is laid over: over play, the game; at home, nothing.</summary>
    public override GameMode? Keeps => _over;

    /// <summary>Whether it was come to from the home screen, and not over a game being played.</summary>
    private bool AtHomeScreen => _over is null;

    /// <summary>Whether it is the CONFIGURATION page, with its row of tabs: at home and as a page of the pause screen, but not the debug page alone.</summary>
    private bool Tabbed => !_debugOnly && (AtHomeScreen || Ring is not null);

    /// <summary>The game's words named <paramref name="name"/>, in the language set.</summary>
    /// <param name="name">What the game's text has them under; words it has not are an error.</param>
    private string Words(string name) => Session.Text.Get(name);

    /// <summary>What a Mapping row shows while it waits for its button.</summary>
    private string Waiting => Words("menu_waiting");

    /// <summary>A page of the menu, headed by the words named <paramref name="name"/>.</summary>
    /// <param name="name">The name the page is known by, too.</param>
    /// <param name="rows">Its settings, top to bottom, without the row it is left by.</param>
    /// <param name="within">The page it is opened from, by its name; null for a kind's own page.</param>
    /// <param name="values">Where a list of its rows stands their settings across; null for the look's own place.</param>
    /// <param name="previews">Whether it shows the picture of the game beneath its rows, where there is one.</param>
    /// <param name="subheading">The line under its heading; null for none.</param>
    /// <param name="notice">The words above its rows; null for none.</param>
    /// <param name="leftBy">What the row it is left by is called; null for the usual BACK or EXIT.</param>
    /// <param name="valuesFollowNames">Whether each setting stands a letter after its own row's name.</param>
    /// <param name="opensAt">Gives the row the cursor is on as it is opened; null for the first.</param>
    private OptionsPage Page(
        string name, OptionsRow[] rows, string? within = null, int? values = null, string? subheading = null,
        string? notice = null, string? leftBy = null, bool valuesFollowNames = false, Func<int>? opensAt = null, int? backTo = null) =>
        new(name, Words(name), rows, within, values, Subheading: subheading, Notice: notice, LeftBy: leftBy, ValuesFollowNames: valuesFollowNames, OpensAt: opensAt, BackTo: backTo);

    /// <summary>
    /// The languages the game offers, by their files' names, each shown by its own name and its country's flag after
    /// it, as its words give them (#4870): English
    /// first, the others after it in the order of their names.
    /// </summary>
    private IReadOnlyList<(string Name, string Shown)> Languages() => _languages ??= [.. Session.Languages.OrderBy(language => language != Game.Settings.CartridgeLanguage.Default).Select(language =>
    {
        GameText words = GameText.Read(Session.Content, $"{Session.Definition.LanguagesFolder}/{language}.json");
        return (language, $"{words.Get("language")} {words.Get("language_flag")}");
    })];

    /// <summary>What <see cref="Languages"/> gives, read once; null until it is first wanted.</summary>
    private IReadOnlyList<(string Name, string Shown)>? _languages;

    /// <summary>
    /// Sets the game's words in the language <paramref name="by"/> on from the one set, round again past either end, and
    /// shows the page again in it.
    /// </summary>
    /// <param name="by">1 to step on, -1 to step back.</param>
    private void StepLanguage(int by)
    {
        IReadOnlyList<(string Name, string Shown)> languages = Languages();
        if (languages.Count == 0)
            return;
        int at = Math.Max(0, languages.ToList().FindIndex(language => language.Name == new PlayerSettings(Configuration).LanguageNow));
        string chosen = languages[Choices.SteppedAt(at, by, languages.Count)].Name;
        Language = chosen;
        ShownSettings.Apply(Session);
        Book.Show(Book.Page, Book.Row);
    }

    /// <summary>TAS SYNC: play held to the cartridge's (<see cref="CartridgePlay"/>).</summary>
    [Configuration("Gameplay:TasSync")]
    private partial bool TasSync { get; set; }

    /// <summary>The time, in minutes, the ending takes the game to have been cleared in; none for the time played.</summary>
    [Configuration("Debug:EndingTime")]
    private partial int? EndingTime { get; set; }

    /// <summary>The LANGUAGE chosen, by the name of its file of words; none while none is.</summary>
    [Configuration("Text:Language")]
    private partial string? Language { get; set; }

    /// <summary>The filter the picture is drawn through, by its preset; none for none.</summary>
    [Configuration("Filter:Preset")]
    private partial string? Filter { get; set; }

    /// <summary>TOUCH CONTROLS as the player has set it, or none (<see cref="TouchOverlay.ShownWith"/>).</summary>
    [Configuration("Touch:TouchControls")]
    private partial bool? TouchControls { get; set; }

    /// <summary>What the touch screen's buttons are mapped to, by the control each is for.</summary>
    [Configuration("Touch:Mappings")]
    private partial IReadOnlyDictionary<string, string> TouchMappings { get; set; }

    /// <summary>FULL SCREEN, which holds the window's size.</summary>
    [Configuration("Display:FullScreen")]
    private partial bool FullScreen { get; }

    /// <summary>WEAPON SELECT, whose CLASSIC holds the readout's size.</summary>
    [Configuration("Hud:WeaponSelect")]
    private partial WeaponSelectStyle WeaponSelect { get; }

    /// <summary>The control style set, by its scheme's name.</summary>
    [Configuration("Controls:Style")]
    private partial string ControlStyle { get; set; }

    /// <summary>The style of the HUD set, whose CLASSIC holds what it is shown by.</summary>
    private string HudStyleSet
    {
        get => new PlayerSettings(Configuration).HudStyle;
        set
        {
            var settings = new PlayerSettings(Configuration);
            settings.HudStyle = value;
        }
    }

    /// <summary>Makes the menu's rows, the ones every game has among them.</summary>
    private OptionRows Make => _make ??= new OptionRows(Session);

    /// <summary>What <see cref="Make"/> gives, made once the menu has its game.</summary>
    private OptionRows? _make;

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _mapping = new CartridgeMapping(Session, () => Session.Schemes.Play, keepsMenuDirections: false);
        _grantedAtEntry = _assists.Settings.GrantsAllEquipment;

        // Over the pause screen and its fade, and covering both; at home, a screen of its own.
        int depth = AtHomeScreen ? 10 : 30;
        Drawn = Tabbed && MainMenu.Drawn(Session);
        _sheeted = Drawn && Ring is not null;
        if (_sheeted && _over is PauseScreen { Playing.Hud: { Visible: true } hud })
        {
            hud.Visible = false;
            _hiddenHud = hud;
        }

        _look = Drawn
            ? _tabsLook = new ModernSettingsLook(this, Session, _hudStyles, _release, depth, paused: _sheeted) { FilterOf = PresetAt }
            : Tabbed
            ? _tabsLook = new PauseOptionsLook(this, Session, Ring?.OptionsDress ?? PauseScreen.OptionsDressOf(Session.Content), Ring is { } ring ? ring.OptionsBar : null, depth)
            : new ListedOptionsLook(this, Session, data, depth);
        // The picture of the game is drawn as the looks are set from the first. The CONFIGURATION page opens on the tab
        // it was last left on, the cursor on the row of tabs.
        ShownSettings.Apply(Session);
        _book = new OptionsBook(_look, Pages)
        {
            LeaveWords = LeaveWords,
            IsFirst = IsFirst,
            // Laid over the pause screen a row that only reports shows as such, and the cursor passes it.
            PassesReports = _tabsLook is not null,
            // At home, pause confirms, as on the cartridge's menus.
            PauseConfirms = AtHomeScreen,
            StepAt = at => (_look as ModernSettingsLook)?.StepAt(at),
            Shown = PageShown,
            // A look changed shows changed at once, over the paused game too.
            Changed = () => ShownSettings.Apply(Session),
            Moved = () => Sound(menu => menu.MoveSound),
            Taken = () => Sound(menu => menu.SelectSound),
        };
        _book.Make();
        // The CONFIGURATION page opens on the tab it was last left on, the cursor on the row of tabs.
        _onTabs = Tabbed;
        Book.Show(Tabbed ? Math.Min(_carried.LastTab, _tabCount - 1) : 0);
        if (IsInsideTree())
            _tabsLook?.Corner.Show(CornerShown());

        // At home it fades in and out as the options do. As a page of a screen it is turned to and from as that
        // screen's pages are, brightening from the black of the turn, and fades out over itself as Start leaves
        // it for play (#4571). The tester's debug page shows at once.
        _fade = new ScreenFade { Name = "Fade", Layer = AtHomeScreen ? 20 : 31 };
        AddChild(_fade);
        if (Drawn)
            return;
        if (AtHomeScreen)
            Fade(toBlack: false, data.FadeLevels, data.FadeLevels);
        else if (Ring is { Slides: false } turned)
            Fade(toBlack: false, turned.PageFade.Levels, turned.PageFade.InUpdates);
    }

    /// <summary>Begins the fade of the menu's own screen, in <paramref name="levels"/> levels over <paramref name="updates"/> updates.</summary>
    /// <param name="toBlack">True to go into black, false to come up out of it.</param>
    /// <param name="levels">How many steps of darkness it goes through.</param>
    /// <param name="updates">How long the whole of it takes.</param>
    private void Fade(bool toBlack, int levels, int updates)
    {
        ScreenFade fade = _fade ?? throw NotShown();
        fade.Levels = levels;
        if (toBlack)
            fade.FadeOut(updates);
        else
            fade.FadeIn(updates);
    }

    /// <summary>The options' own fade out, as Start leaves for play and as the menu goes home or to the title.</summary>
    private void FadeOutAsOptions()
    {
        int levels = (_data ?? throw NotShown()).FadeLevels;
        Fade(toBlack: true, levels, levels);
    }

    /// <summary>
    /// Turns from the menu as a page of <paramref name="ring"/>: it darkens as that screen's pages do, then hands over to
    /// the screen, turning on to the page <paramref name="forward"/> or back of it, or (null) to the one beneath.
    /// </summary>
    /// <param name="ring">The pause screen, which may hold the options as they show and slide them away in place of darkening.</param>
    /// <param name="forward">True for the page after the options, false for the one before; null for the one they were turned to from.</param>
    private GameMode TurnAway(IPageRing ring, bool? forward)
    {
        if (forward is { } way && ring.HoldsForSlide(way))
            return ring.TurnedFromOptions(forward);
        Fade(toBlack: true, ring.PageFade.Levels, ring.PageFade.OutUpdates);
        _afterFade = () => ring.TurnedFromOptions(forward);
        return this;
    }

    /// <summary>
    /// The pages as the settings now stand, the first page first: the debug page alone; or as the CONFIGURATION page, a
    /// tab for each kind, with the pages it opens; or the first page listing the others. A page with no rows is left out.
    /// </summary>
    private OptionsPage[] Pages()
    {
        OptionsPage[] made = [.. MakePages().Where(page => page.Rows.Length > 0)];
        if (_debugOnly)
            return [made.Single(page => page.Name == DebugPage), made.Single(page => page.Name == ConfigurationPage)];

        OptionsPage[] kinds = [.. made.Where(page => page.Within is null && page.Name != DebugPage)];
        OptionsPage[] under = [.. made.Where(page => page.Within is not null)];
        OptionsRow[] quit = AtHomeScreen ? [] : [new OptionsRow(Words("menu_quit_to_title"), () => "", OnConfirm: LeaveForTitle)];
        if (Tabbed)
        {
            // Each kind is a tab of the CONFIGURATION page, in the order of the kinds, and QUIT TO TITLE is at the end
            // of the row of tabs in game. A page grouped in a tab is gone back from to
            // the tab; one a page of those opens, as TOUCH opens TOUCH MAPPING, still goes back to that page (#4863).
            // A tab left with no rows, every page it groups having none, is left out as any page with none is.
            (OptionsPage Kind, OptionsPage Tab)[] kept = [.. kinds.Select(kind => (Kind: kind, Tab: Tab(kind, under))).Where(each => each.Tab.Rows.Length > 0)];
            OptionsPage[] tabs = [.. kept.Select(each => each.Tab)];
            (_tabCount, _tabNames) = (tabs.Length, [.. kept.Select(each => each.Kind.Heading)]);
            OptionsPage[] all = [.. tabs, .. under.Where(page => !GroupedNow.Contains(page.Name)).Select(page =>
                page.Within is { } within && GroupedNow.Contains(within) ? page with { Within = under.Single(each => each.Name == within).Within } : page)];
            return Drawn ? [.. all, .. FindPages(all)] : all;
        }

        OptionsRow[] listing = [.. kinds.Select(kind => new OptionsRow(kind.Heading, () => "", Opens: kind.Name))];
        return
        [
            Page(ListingPage, [.. listing, .. quit]),
            .. kinds.Select(kind => kind with { Within = ListingPage }),
            .. under,
        ];
    }

    /// <summary>
    /// <paramref name="kind"/> as a tab of the CONFIGURATION page, headed with its name: its own rows, then each page among
    /// <paramref name="under"/> it opens that is grouped in its tab, as a group of rows under that page's heading, in
    /// place of the row that opens it; then the mods' options shown there; with what those pages say.
    /// </summary>
    /// <param name="kind">The page of a kind of setting, as it stands at home.</param>
    /// <param name="under">Every page another opens, among which its own are found.</param>
    private OptionsPage Tab(OptionsPage kind, OptionsPage[] under)
    {
        OptionsPage[] grouped = [.. kind.Rows.Select(row => under.FirstOrDefault(page => page.Name == row.Opens && GroupedNow.Contains(page.Name))).OfType<OptionsPage>()];
        OptionsRow[] own = [.. kind.Rows.Where(row => row.Opens is not { } opens || !GroupedNow.Contains(opens))];
        string said = string.Join(" ", grouped.Select(page => page.Notice).OfType<string>());
        return kind with
        {
            Heading = Words(ConfigurationPage), Within = null, Notice = said.Length > 0 ? said : kind.Notice,
            Rows = [.. own, .. grouped.SelectMany(page => page.Rows.Select(row => row with { Group = page.Heading })), .. ModRows(kind.Name)],
        };
    }

    /// <summary>The style of the HUD shown now, by what the player knows it by.</summary>
    private string HudStyleNow()
    {
        HudStyles styles = _hudStyles;
        string chosen = styles.Chosen(Session);
        return styles.All(Session).First(style => style.Name == chosen).Words.ToUpperInvariant();
    }

    /// <summary>MODERN BANNERS: the item messages and the stations' notices on a band in place of the cartridge's boxes, whatever the HUD (#5306).</summary>
    private OptionsRow Banners() => Make.Of("Graphics:ModernBanners");


    /// <summary>
    /// The pages of settings, each with its rows: graphics, controls, gameplay, audio, text and debug, and the Mapping
    /// page under controls and the Filter page under graphics.
    /// </summary>
    private OptionsPage[] MakePages()
    {
        AssistSettings assists = _assists.Settings;
        return
        [
            // The graphics' settings are kept on pages of their own, each opened from GRAPHICS: the lighting's, the HUD's
            // (#5324), and the display's, where the filter is chosen.
            Page(GraphicsPage,
            [
                .. (OptionsRow[])(Drawn ? [Make.Opener(PresetsPage)] : []),
                new(Words(LightingPage), () => Make.OnOff(!Make.LightsOff()), Opens: LightingPage),
                new(Words(HudPage), HudStyleNow, Opens: HudPage),
                .. (OptionsRow[])(Drawn ? [] : [Banners(), Make.Opener(DisplayPage)]),
                Make.Of("Graphics:ReducedMotion"),
                Make.Of("Graphics:Flashing"),
                // The modern look has it by FLASHING, as both are for whom flashes bother, and none of the lighting's holds it.
                .. (OptionsRow[])(Drawn ? [Make.Of("Lighting:SoftFlashes")] : []),
            ]),
            Page(LightingPage, InRoom(
            [
                Make.Of("Lighting:EnableLights"),
                // The darkness, the visor's light and the effects in depth are the lighting's sub-items: with it off they
                // are held, the darkness at none and the effects off, the effects being lit by the lighting (#4517).
                Make.Darkness(),
                Make.Of("Lighting:VisorLight") with { Locked = Make.LightsOff, Sub = true, HeldWhy = Make.WordsIfHad("menu_held_lights") },
                Make.Effects3D(),
                // SOFT FLASHES is never held, and is drawn small as the lighting's other rows are.
                .. (OptionsRow[])(Drawn ? [] : [Make.Of("Lighting:SoftFlashes") with { Sub = true }]),
            ]), within: GraphicsPage),
            // The HUD's page (#5324): its style, how what Samus carries is shown on the styles that are not the cartridge's,
            // and the readout's size. CLASSIC shows the strip whatever the other two are set to, so they are held while it
            // is set, and the size while WEAPON SELECT is CLASSIC too. The modern look has the banners here too.
            Page(HudPage,
            [
                HudStyleRow(),
                Make.Of("Hud:WeaponSelect") with
                {
                    Name = Words(Drawn ? "menu_weapon_display" : "menu_weapon_select"), Locked = () => HudStyleSet == HudStyles.Classic, Sub = Drawn,
                    HeldWhy = Make.WordsIfHad("menu_held_hud_classic"),
                },
                Make.Of("Hud:WeaponReadout") with
                {
                    Name = Words(Drawn ? "menu_weapon_switcher" : "menu_weapon_readout"), Locked = () => HudStyleSet == HudStyles.Classic || WeaponSelect == WeaponSelectStyle.Classic, Sub = Drawn,
                    HeldWhy = Make.WordsIfHad(HudStyleSet == HudStyles.Classic ? "menu_held_hud_classic" : Drawn ? "menu_held_weapon_display" : "menu_held_weapon_select"),
                },
                .. (OptionsRow[])(Drawn ? [Banners()] : []),
            ], within: GraphicsPage),
            // The window's and the renderer's settings, where they can be set, then the filter laid over the picture.
            Page(DisplayPage,
            [
                .. WindowRows(), .. RendererRows(),
                new(Words(FilterPage), () => Make.OnOff(Filter is not null), Opens: FilterPage),
            ], within: Drawn ? null : GraphicsPage,
                notice: RendererAwaitsStart() ? Words("menu_renderer_next_start") : null),
            Page(RestartPage, [new(Words("menu_ok"), () => "", OnConfirm: StartAgain)], within: DisplayPage, notice: Words("menu_restart_notice")) with { OnlyTells = true },
            Page(ControlsPage,
            [
                // How Samus is played, in a group of its own over the gamepad's.
                .. Make.InGroup("menu_group_play",
                [
                    // The Mapping page's rows go by the style, so MAPPING is the style's sub-item (#4454).
                    // Under TAS SYNC the style is the cartridge's, CLASSIC, whatever is set (#4825).
                    StyleRow(),
                    Make.Opener(MappingPage, sub: true),
                    PlayFlag("Controls:AutoRun"),

                    // The touch screen's settings, on Android, have a page of their own, so that every page shows all its
                    // rows and its BACK (#4841).
                    .. (OptionsRow[])(Godot.OS.HasFeature("android") ? [Make.Opener(TouchPage)] : []),
                ]),

                // The gamepad's own settings, the rumble first, grouped under GAMEPAD.
                Make.Opener(GamepadPage),
            ], values: ControlsValueX),
            Page(GameplayPage,
            [
                // TAS SYNC alone at the top, as it holds what follows; then the cartridge's special settings, which it
                // keeps with each file (#4460); then the options that change play, which TAS SYNC sets aside.
                TasSyncRow(),
                .. Make.InGroup("menu_group_cartridge",
                [
                    Make.Of("Gameplay:IconCancel"),
                    Make.Of("Gameplay:Moonwalk"),
                    Make.Of("Gameplay:AccurateTime"),
                ]),
                .. Drawn ? [] : Make.InGroup("menu_group_quality_of_life", Waits()),
                .. Make.InGroup(Drawn ? "menu_group_movement" : "menu_group_quality_of_life",
                [
                    PlayFlag("Gameplay:Respin"),
                    PlayFlag("Gameplay:Speedkeep"),
                    PlayFlag("Gameplay:InfiniteSpaceJump"),
                    PlayFlag("Gameplay:TurnAimingDown"),
                    PlayFlag("Gameplay:ChargeSaw"),
                ]),
                .. Drawn ? [] : Make.InGroup("menu_group_quality_of_life", Saving()),
            ], values: WideValueX),

            // The modern look has what makes the game wait on a tab of its own.
            Page(PacePage, Drawn ? [.. Make.InGroup("menu_group_rooms", Waits()), .. Make.InGroup("menu_group_saving", Saving())] : []),

            // Switching TAS SYNC on first says what it does and why, and asks (#4828).
            Page(TasSyncPage,
            [
                new(Words("menu_turn_on"), () => "", OnConfirm: TurnTasSyncOn),
            ], within: _tasSyncFrom, notice: Words("menu_tas_sync_notice"), leftBy: Words("menu_back")),
            .. SoundAndText(
            [
                // The music and the sound effects (SFX), named short to leave a slider room (#4692).
                Make.Of("Audio:Bgm"), Make.Of("Audio:Sfx"), Make.Of("Audio:Stereo"),
            ],
            [
                // The language of the game's words, the cartridge's ENGLISH TEXT and JAPANESE TEXT (#4460), shown by its
                // own name; left and right step through the languages.
                new(Words("menu_language"), () => $"{Words("language")} {Words("language_flag")}", StepLanguage, About: Make.About("menu_language")),
                // The item messages' descriptions, or the cartridge's words (#4787).
                Make.Of("Text:ItemDescriptions"),
            ]),
            .. PresetPages(),
            .. FolderPages(),
            // Every setting a [Configuration] property reads, on a page made of them alone, which the debug page opens.
            .. (OptionsPage[])(_debugOnly ? [Make.SettingsPage(ConfigurationPage, ["Graphics", "Lighting", "Gameplay"], within: DebugPage)] : []),
            Page(DebugPage,
            [
                Make.Toggle("menu_invincibility", () => assists.Invincible, on => assists.Invincible = on),
                Make.Toggle("menu_infinite_ammo", () => assists.AmmoNeverRunsOut, on => assists.AmmoNeverRunsOut = on),
                Make.Toggle("menu_all_equipment", () => assists.GrantsAllEquipment, on => assists.GrantsAllEquipment = on),
                Make.Toggle("menu_unlock_tourian", () => assists.TourianOpen, on => assists.TourianOpen = on),
                Make.Toggle("menu_reset_bosses", () => assists.ResetsBossesOnLoad, on => assists.ResetsBossesOnLoad = on),
                Make.Toggle("menu_hold_countdown", () => assists.CountdownHolds, on => assists.CountdownHolds = on),
                new(Words("menu_reveal_map"),
                    () => Words(assists.MapReveal switch { MapReveal.AsPlayed => "menu_off", MapReveal.Charted => "menu_reveal_public", _ => "menu_reveal_secret" }),
                    by => assists.MapReveal = (MapReveal)(((int)assists.MapReveal + by + 3) % 3)),

                // The clear time the ending takes, a tester's tool for reaching each of its endings (#4447).
                new(Words("menu_ending_time"), () => EndingTime is { } minutes ? $"{minutes / 60}.{minutes % 60:00}" : Words("menu_off"), StepEndingTime),

                // The glitch beams, each switched on here, no more than one at a time (#4585).
                .. GlitchBeams.All.Select(glitch => Make.Toggle(glitch.Words, () => GlitchBeams.IsOn(Session.Player.Inventory, glitch.Beams),
                    on => GlitchBeams.Switch(Session.Player.Inventory, glitch.Beams, on))),
                Make.Toggle("menu_hyper_beam", () => HyperBeamAssist.IsOn(Session.Player.Inventory), on => HyperBeamAssist.Switch(Session.Player.Inventory, on)),
                Make.Opener(ConfigurationPage),
            ], subheading: _room.Length > 0 ? _room : null),
            Page(GamepadPage,
            [
                Make.Of("Controls:Haptics"),
                Make.Of("Gamepad:Deadzone"),
                DiagonalRow(),
                Make.Of("Gamepad:BackgroundInput"),

                // A layout of the player's own for a controller Godot reads wrongly, made on Windows alone (#4753).
                .. (OptionsRow[])(Godot.OS.GetName() == "Windows" ? [Make.Opener(AdvancedPage)] : []),

                // What the face buttons of the controller held are labelled, which the glyphs show and the menus confirm
                // by; shown while a controller is connected, last, its glyphs in a line under it.
                .. (OptionsRow[])(HeldController() is { } held ? [FaceLabelsRow(held)] : []),
            ], within: ControlsPage, values: ControlsValueX),
            .. TouchPages(),
            Page(MappingPage,
            [
                .. InMappingGroups(Mapping().Rows.Select(row => new OptionsRow(row.Words, () => _binding == row.Input ? Waiting : Mapping().ButtonOf(row.Input), Binds: row.Input))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => Mapping().Reset()),
            ], within: ControlsPage, values: MappingValueX),

            // What the classic Advanced page says until CONTINUE is chosen is the owner's (#4753).
            Page(AdvancedPage,
            [
                new(Words(Drawn ? "menus_controller_setup" : "menu_continue"), () => "", OnConfirm: BeginSetup),
            ], within: GamepadPage, notice: _setup?.Saying(Session.Text) ?? Words(Drawn ? "menus_controller_setup_about" : "menu_advanced_notice"), leftBy: Words("menu_exit")),
            FilterPageOf(),
        ];
    }

    /// <summary>The settings of what the game waits for between rooms and at an item.</summary>
    private OptionsRow[] Waits() =>
    [
        PlayFlag("Gameplay:FastDoors"),
        PlayFlag("Gameplay:FastElevators"),
        // The settings are kept as what they leave out, and shown as what there is: none has to be read twice over.
        Without("Gameplay:NoItemFanfare", "menu_item_fanfare"),
    ];

    /// <summary>The settings of a save station.</summary>
    private OptionsRow[] Saving() =>
    [
        PlayFlag("Gameplay:FastSaves"),
        Without("Gameplay:NoSavePrompt", "menu_save_prompt"),
        Without("Gameplay:NoSavePause", "menu_save_pause"),
    ];

    /// <summary>The sound's settings and the words', each on a page of its own, or in the modern look together, as neither fills one.</summary>
    private OptionsPage[] SoundAndText(OptionsRow[] sound, OptionsRow[] text) => Drawn
        ? [Page(SoundTextPage, [.. Make.InGroup(AudioPage, sound), .. Make.InGroup(TextPage, text)])]
        : [Page(AudioPage, sound), Page(TextPage, text, values: WideValueX)];

    /// <summary>
    /// The presets (<see cref="SettingPreset"/>), of the modern look alone: a page listing them, the one the settings now
    /// stand as marked, and a page for each saying what it sets before it is put on.
    /// </summary>
    private OptionsPage[] PresetPages()
    {
        if (!Drawn)
            return [];
        bool shaped = GameLoop.WindowIsSettable;
        return
        [
            Page(PresetsPage, [.. SettingPreset.All.Select(preset => Make.Opener(preset.Name) with { Shows = () => preset.IsOn(Session.Configuration, shaped) ? Words("menu_preset_on") : "" })], within: GraphicsPage),
            .. SettingPreset.All.Select(preset => Page(preset.Name,
            [
                new(Words("menu_preset_use"), () => "", OnConfirm: () =>
                {
                    preset.PutOn(Session.Configuration, shaped);
                    ShownSettings.Apply(Session);
                    Book.Back();
                }),
            ], within: PresetsPage, notice: Words($"{preset.Name}_notice"))),
        ];
    }

    /// <summary>What the Find page looks for in the settings' names; empty where it lists those changed.</summary>
    private string _find = "";

    /// <summary>The tab the Find page was opened from, which it goes back to.</summary>
    private string? _findFrom;

    /// <summary>
    /// The page that finds a setting, of the modern look alone, and the one that puts back all: under what is looked for,
    /// the settings of <paramref name="pages"/> with it in their names, or with nothing looked for those that are other than
    /// a new player has them; each is set there as on its own page, in a group named as its tab.
    /// </summary>
    private IEnumerable<OptionsPage> FindPages(OptionsPage[] pages)
    {
        (OptionsPage Page, string Tab)[] looked = [.. pages.Take(_tabCount).Zip(_tabNames), .. pages.Where(page => page.Name == TouchPage).Select(page => (page, page.Heading))];
        OptionsRow[] all = [.. looked.SelectMany(each => each.Page.Rows.Where(row => row.Binds is null && !row.Leaves && !row.Reports).Select(row => row with { Group = each.Tab, Sub = false }))];
        OptionsRow[] changed = [.. all.Where(CanRestore)];
        bool finds = _find.Length > 0;
        OptionsRow[] found = finds ? [.. all.Where(row => row.Name.Contains(_find, StringComparison.CurrentCultureIgnoreCase))]
            : changed.Length > 0 ? [.. changed, Make.Opener(ResetAllPage)] : [];
        string within = _findFrom ?? pages[0].Name;
        yield return Page(FindPage,
            [new(Words("menu_search"), () => _searchTyping?.Entry is { } entry ? $"{entry.Text}|" : finds ? _find : Words("menu_search_any"), OnConfirm: () => AskSearch(_find, Find)), .. found],
            within: within, backTo: 0, notice: found.Length > 0 ? finds ? null : Words("menu_find_changed") : Words(finds ? "menu_find_nothing" : "menu_find_unchanged"));
        if (changed.Length > 0)
        {
            yield return Page(ResetAllPage,
            [
                new(Words("menu_reset_all"), () => "", OnConfirm: () =>
                {
                    foreach (OptionsRow row in changed)
                        row.Restores!();
                    ShownSettings.Apply(Session);
                    Book.Show(Book.Named(FindPage));
                }),
            ], within: FindPage, notice: Session.Text.Get("menu_reset_all_notice", ("settings", string.Join(", ", changed.Select(row => ModernWords.Cased(row.Name))))));
        }
    }

    /// <summary>Shows the settings whose names hold <paramref name="typed"/>.</summary>
    private void Find(string typed)
    {
        _find = typed.Trim();
        Book.Show(Book.Named(FindPage));
    }

    /// <summary>
    /// On a computer, the rows of the window (#4446): its RESOLUTION, held while it fills the screen, and FULL SCREEN.
    /// They are the machine's, as the buttons are: set in the home layer, over play too, and kept with the options.
    /// </summary>
    private OptionsRow[] WindowRows()
    {
        if (!GameLoop.WindowIsSettable)
            return [];
        return
        [
            // The shape holds in full screen too (#4645); the size there is the screen's own.
            Make.Of("Display:AspectRatio") with { Shows = () => new WindowShape(Configuration).AspectRatio.Replace('X', ':') },
            ResolutionRow(),
            Make.Of("Display:FullScreen"),
        ];
    }

    /// <summary>
    /// Where the renderer is chosen in the game (<see cref="Renderer.AreChosen"/>), its rows: RENDERER, what the game is drawn with from its
    /// next start, and under it IN USE, what it is drawn with now, Godot's own fallbacks taken. The machine's, as the
    /// window's rows are.
    /// </summary>
    private OptionsRow[] RendererRows()
    {
        if (!Renderer.AreChosen)
            return [];

        // A renderer chosen other than the one the game started with is drawn with from its next start: while one is,
        // the page says so, and RESTART tells that the game starts again, and then starts it with it.
        OptionsRow[] restart = RendererAwaitsStart() ? [new(Words(RestartPage), () => "", OnConfirm: () => Book.Show(Book.Named(RestartPage)), Sub: true, About: Make.About(RestartPage))] : [];
        return
        [
            // The rows go by the renderer chosen, RESTART among them, so the page is laid out again as it is stepped.
            .. Make.Renderer(() => Book.Show(Book.Page, Book.Row)),
            .. restart,
        ];
    }

    /// <summary>Whether the renderer chosen is other than the one the game started with, and so is drawn with from its next start.</summary>
    private bool RendererAwaitsStart() => Renderer.AreChosen && Renderer.AwaitsStart(new Engine.Settings.StandardSettings(Configuration).ChosenRenderer);

    /// <summary>Keeps what was set, the options saved, and starts the game again.</summary>
    private void StartAgain()
    {
        Keep();
        Session.Options.Save();
        Renderer.StartAgain();
    }

    /// <summary>
    /// At home on Android, the page of the folder the saves, the mods and the options are kept in (#5091): where it is, and a row to
    /// choose another, which starts the game again, as it asks for one before anything in it is opened
    /// (<see cref="ChosenFolderScreen"/>).
    /// </summary>
    private OptionsPage[] FolderPages()
    {
        if (!AtHomeScreen || PlayerFiles.Choice is not { } choice)
            return [];
        // Its steps are set apart, so that a long one is wrapped between them.
        string notice = choice.Folder is { } folder
            ? Session.Text.Get("menu_folder_notice", ("folder", SharedStorage.NameOf(folder).Replace("/", " / ", StringComparison.Ordinal).ToUpperInvariant()))
            : Words("menu_folder_own");
        return
        [
            Page(FolderPage, [new(Words(FolderRestartPage), () => "", OnConfirm: () => Book.Show(Book.Named(FolderRestartPage)))], notice: notice),
            Page(FolderRestartPage, [new(Words("menu_ok"), () => "", OnConfirm: () =>
            {
                choice.AskAgain();
                StartAgain();
            })], within: FolderPage, notice: Words("menu_restart_notice")) with { OnlyTells = true },
        ];
    }

    /// <summary>
    /// On Android, the Touch page (#4814, #4841): the controls laid over play on a touch screen, TOUCH CONTROLS, on or off
    /// as they are now, their SCHEME, the LAYOUT the player gives that scheme's controls (#5084), their OPACITY (#5196), and the MAPPING of CLASSIC's
    /// buttons, held while the scheme is another, which has none to map (#4840); and the page that maps them. They are the machine's, as the window's rows are.
    /// </summary>
    private OptionsPage[] TouchPages()
    {
        if (!Godot.OS.HasFeature("android"))
            return [];
        return
        [
            Page(TouchPage,
            [
                Make.Toggle("menu_touch_controls", () => TouchOverlay.ShownWith(TouchControls),
                    on => TouchControls = on),
                SchemeRow("menu_scheme", SchemeFor.Touch, () => _schemes.Touch(Session).Name) with { About = Make.About("menu_scheme") },
                new(Words("menu_touch_layout"), () => "", OnConfirm: () => _opening = new TouchLayoutMode(this), About: Make.About("menu_touch_layout")),
                Make.Of("Touch:TouchOpacity"),
                Make.Opener(TouchMappingPage, MappingPage) with
                {
                    Locked = () => !_schemes.Touch(Session).IsMapped, HeldWhy = Make.WordsIfHad("menu_held_unmapped"),
                },
            ], within: ControlsPage, values: ControlsValueX),
            .. TouchMappingPages(),
        ];
    }

    /// <summary>CLASSIC's buttons laid over play that may be mapped, each by the name of its words and the cartridge's control it stands for.</summary>
    private static readonly (string Words, string Control)[] TouchButtons =
    [
        (ClassicTouchScheme.WordsOf(Controls.A), Controls.A), (ClassicTouchScheme.WordsOf(Controls.B), Controls.B),
        (ClassicTouchScheme.WordsOf(Controls.X), Controls.X), (ClassicTouchScheme.WordsOf(Controls.Y), Controls.Y),
        (ClassicTouchScheme.WordsOf(Controls.L), Controls.L), (ClassicTouchScheme.WordsOf(Controls.R), Controls.R),
        (ClassicTouchScheme.WordsOf(Controls.Select), Controls.Select),
    ];

    /// <summary>
    /// On Android, the page that maps CLASSIC's buttons laid over play (#4814): each button's row steps through the inputs
    /// the Mapping page offers of CLASSIC but the directions, and RESET TO DEFAULT puts each back on what the player has on its
    /// control. The machine's, as the buttons are.
    /// </summary>
    private OptionsPage[] TouchMappingPages()
    {
        if (!Godot.OS.HasFeature("android"))
            return [];
        SchemeInput[] choices = [.. ClassicScheme.AllInputs.Where(input => !GameAction.Directions.Any(direction => direction.Name == input.Name))];
        int At(string control) => Array.FindIndex(choices, choice => choice.Name == new PlayerSettings(Configuration).TouchActionOf(Session.Options, control));
        return
        [
            Page(TouchMappingPage,
            [
                .. TouchButtons.Select(button => new OptionsRow(Words(button.Words), () => Words(At(button.Control) is var at and >= 0 ? choices[at].Words : "menu_none"),
                    by => new PlayerSettings(Configuration).MapTouch(button.Control,
                        choices[Choices.SteppedAt(Math.Max(0, At(button.Control)), by, choices.Length)].Name))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => {
                    TouchMappings = new Dictionary<string, string>();
                }),
            ], within: TouchPage, values: TouchMappingValueX),
        ];
    }

    /// <summary>Where the Touch Mapping page's list stands its actions across: clear of SELECT, the longest of them, SELECT SUPER, ending within the screen.</summary>
    private const int TouchMappingValueX = 120;


    /// <summary>
    /// The Filter page (#4927): SEARCH, what the list is narrowed to, which confirm asks for; then a row for each preset
    /// the mods give whose place holds it, in the order they are listed, or NONE where there is none. Pressing a preset
    /// chooses it, and pressing the one chosen again turns the filter off; the one chosen shows ON after its name, or
    /// CAN'T USE where it cannot be drawn. The page opens on the one chosen.
    /// </summary>
    private OptionsPage FilterPageOf()
    {
        HashSet<string> shared = [.. Presets.GroupBy(FilterPresets.NameOf, StringComparer.OrdinalIgnoreCase).Where(alike => alike.Count() > 1).Select(alike => alike.Key)];
        OptionsRow[] presets = [.. PresetsShown
            .Select(preset => PresetRow(preset, shared.Contains(FilterPresets.NameOf(preset))))];
        OptionsRow[] rows =
        [
            new(Words("menu_search"), () => Fitted(_presetSearch.ToUpperInvariant()), OnConfirm: () => AskSearch(_presetSearch, Narrow)),
            .. presets.Length > 0 ? presets : [new OptionsRow(Words("menu_none"), () => "")],
        ];
        return Page(FilterPage, rows, within: DisplayPage, valuesFollowNames: true,
            opensAt: () => Math.Max(0, Array.FindIndex(rows, row => row.IsOn?.Invoke() == true))) with { Names = FilterNameX };
    }

    /// <summary>The presets on the Filter page: those the mods give that what is searched for is in.</summary>
    private IEnumerable<string> PresetsShown => Presets.Where(preset => preset.Contains(_presetSearch, StringComparison.OrdinalIgnoreCase));

    /// <summary>The preset the row at <paramref name="row"/> of the page shown chooses: on the Filter page, one of those under its search.</summary>
    private string? PresetAt(int row) => Book.Pages[Book.Page].Name == FilterPage && row > 0 ? PresetsShown.ElementAtOrDefault(row - 1) : null;

    /// <summary>With the room shown alone, the filter the cursor is on, over all of it.</summary>
    /// <inheritdoc/>
    string? Settings.IShownUnfiltered.FilterTried => _look is ModernSettingsLook { Screen.RoomIsClear: true } ? PresetAt(Book.Row) : null;

    /// <summary>The presets the mods give, read once.</summary>
    private IReadOnlyList<string> Presets => _presets ??= FilterPresets.All(Session.Content);

    /// <summary>
    /// The Filter page's row of <paramref name="preset"/>: named by its own name, and where another preset has the same
    /// one (<paramref name="nameShared"/>), by its folder's own name before it (<c>crt/crt-royale</c>); any press chooses
    /// it, or turns the filter off where it is the one chosen.
    /// </summary>
    /// <param name="preset">Where the preset lies among those the mods give, which is what is kept as the filter chosen.</param>
    /// <param name="nameShared">Whether another preset would be called the same without its folder.</param>
    private OptionsRow PresetRow(string preset, bool nameShared)
    {
        bool Chosen() => Filter == preset;
        string folder = FilterPresets.FolderOf(preset);
        string name = !nameShared || folder.Length == 0 ? FilterPresets.NameOf(preset) : $"{folder[(folder.LastIndexOf('/') + 1)..]}/{FilterPresets.NameOf(preset)}";
        return new(Fitted(name), () => Chosen() ? FilterStatus() : "", _ => Filter = Chosen() ? null : preset, IsOn: Chosen) { ShowsInRoom = true };
    }

    /// <summary>Whether the picture is drawn through the preset chosen: ON, or CAN'T USE when it cannot be.</summary>
    private string FilterStatus() => Words(_shownSettings.Chosen(Session) is not null ? "menu_on" : "menu_cant_use");

    /// <summary>As much of a name as fits on the Filter page.</summary>
    /// <param name="name">A preset's name, or what is searched for, cut at <see cref="FilterNameLetters"/> characters.</param>
    private static string Fitted(string name) => name.Length <= FilterNameLetters ? name : name[..FilterNameLetters];

    /// <summary>
    /// Asks for what a list is narrowed to by <paramref name="narrow"/>, from <paramref name="before"/>, typed in a strip at the screen's foot, or in the
    /// modern look on its own row: the list narrows as it is typed; enter keeps it, cancel puts back what it was (<see cref="Typing"/>). While it is asked for, the menu takes no presses.
    /// </summary>
    private void AskSearch(string before, Action<string> narrow)
    {
        var layer = _searchLayer = new ScreenLayer { Name = "Search", Layer = 40 };
        AddChild(layer);
        Godot.LineEdit entry;
        if (_look is ModernSettingsLook)
        {
            entry = ModernPage.Entry("Entry", before);
        }
        else
        {
            layer.AddChild(new Godot.ColorRect
            {
                Name = "Strip", Color = Godot.Colors.Black, Position = new Godot.Vector2(0, SearchY), Size = new Godot.Vector2(OptionsMenuLook.ScreenWidth, SearchHeight),
                MouseFilter = Godot.Control.MouseFilterEnum.Ignore,
            });
            entry = OptionsMenuLook.Entry("Entry", OptionsMenuLook.NameX / 2, SearchY + 2, OptionsMenuLook.ScreenWidth - OptionsMenuLook.NameX);
            entry.Text = before.ToUpperInvariant();
            entry.CaretColumn = entry.Text.Length;
        }

        entry.TextChanged += typed =>
        {
            narrow(typed);
            LaySearch();
        };
        _searchTyping = new Typing(entry, typed =>
        {
            PutSearchAway();
            narrow(typed);
        }, () =>
        {
            PutSearchAway();
            narrow(before);
        });
        layer.AddChild(entry);
        entry.GrabFocus();
        _look?.ShowValues();
        LaySearch();
    }

    /// <summary>Lays what is typed into over its row, where the row shows it, so that a tap on the row brings back a touch screen's keyboard.</summary>
    private void LaySearch()
    {
        if (_look is ModernSettingsLook modern && _searchTyping?.Entry is { } entry)
            modern.Screen.Page.Lay(entry, Book.Row);
    }

    /// <summary>Narrows the Filter page's list to the presets whose place holds <paramref name="typed"/>, the cursor on SEARCH.</summary>
    /// <param name="typed">In any case, the spaces about it dropped; empty for every preset.</param>
    private void Narrow(string typed)
    {
        _presetSearch = typed.Trim();
        Book.Show(Book.Page, 0);
    }

    /// <summary>Takes the strip the search is typed in away, so that the menu takes presses again.</summary>
    private void PutSearchAway()
    {
        _searchLayer?.QueueFree();
        (_searchLayer, _searchTyping) = (null, null);
    }

    /// <summary>What the Mapping page binds buttons by; an error before the menu is shown.</summary>
    private CartridgeMapping Mapping() => _mapping ?? throw NotShown();

    /// <summary>
    /// TAS SYNC, ON or OFF: switched off at once; switched on only once the player has read on its own page what it does
    /// and why, and confirmed there (#4828). A player once switched it on unknowing and found AUTO RUN doing nothing (#4825).
    /// </summary>
    private OptionsRow TasSyncRow() => Make.Toggle("menu_tas_sync", () => TasSync, on =>
    {
        if (!on)
        {
            TasSync = false;
            return;
        }

        _tasSyncFrom = Book.Pages[Book.Page].Name;
        Book.Ask(Book.Named(TasSyncPage));
    });

    /// <summary>TAS SYNC confirmed: switched on, and back to its row.</summary>
    private void TurnTasSyncOn()
    {
        TasSync = true;
        ShownSettings.Apply(Session);
        Book.Back();
    }

    /// <summary>
    /// The row of the setting at <paramref name="path"/>, on or off, for an option that changes play, which TAS SYNC sets
    /// aside (<see cref="CartridgePlay"/>): while play is held to the cartridge's it is held, and shows what the cartridge
    /// has, as it does nothing then whatever it is set to (#4825).
    /// </summary>
    /// <param name="path">The setting's page and its name, parted by ':'.</param>
    private OptionsRow PlayFlag(string path)
    {
        OptionsRow row = Make.Of(path);
        Func<bool> isOn = row.IsOn ?? throw new ArgumentException($"\"{path}\" is not on or off.", nameof(path));
        bool Allowed() => CartridgePlay.Allows(Session, isOn());
        return row with { Shows = () => Make.OnOff(Allowed()), IsOn = Allowed, Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync") };
    }

    /// <summary>
    /// The row of a setting kept as what it leaves out, NO ITEM FANFARE, shown as what there is, ITEM FANFARE: on where the
    /// setting is off, so that none has to be read twice over.
    /// </summary>
    /// <param name="path">The setting's page and its name, parted by ':'.</param>
    /// <param name="name">The name of the words of what there is.</param>
    private OptionsRow Without(string path, string name)
    {
        OptionsRow row = PlayFlag(path);
        bool IsOn() => !row.IsOn!();
        return row with { Name = Words(name), About = Make.About(name), Shows = () => Make.OnOff(IsOn()), IsOn = IsOn };
    }

    /// <summary>The row of the HUD's style, which steps through the game's own and the mods'.</summary>
    private OptionsRow HudStyleRow() => new(Words(Drawn ? "menu_hud_style" : "menu_style"), HudStyleNow, by => _hudStyles.Step(Session, by), About: Make.About("menu_hud_style"))
    {
        Differs = () => HudStyleSet != HudStyles.Floating,
        Restores = () => HudStyleSet = HudStyles.Floating,
    };

    /// <summary>The row of the control style, Samus's scheme of keys and controllers: under TAS SYNC the cartridge's, CLASSIC, whatever is set (#4825).</summary>
    private OptionsRow StyleRow() => SchemeRow("menu_style", SchemeFor.Physical, () => Session.Schemes.Play.Name) with
    {
        Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync"), About = Make.About("menu_style"),
        Differs = () => ControlStyle != ClassicScheme.Called,
        Restores = () => ControlStyle = ClassicScheme.Called,
    };

    /// <summary>The row of how wide the diagonals of a stick are, in degrees.</summary>
    private OptionsRow DiagonalRow()
    {
        OptionsRow row = Make.Of("Gamepad:Diagonal");
        return Drawn ? row with { Shows = () => Session.Text.Get("menus_degrees", ("degrees", row.Shows())) } : row;
    }

    /// <summary>The row of the window's size, the one its shape has of its own: held while the window fills the screen.</summary>
    private OptionsRow ResolutionRow() => Make.Of(WindowShape.ResolutionPath) with
    {
        Shows = () => Drawn ? Session.Text.Get("menus_lines", ("lines", $"{new WindowShape(Configuration).ResolutionNow}")) : $"{new WindowShape(Configuration).ResolutionNow}", Changes = by => new WindowShape(Configuration).StepResolution(by),
        Locked = () => FullScreen, HeldWhy = Make.WordsIfHad("menu_held_full_screen"), Differs = () => new WindowShape(Configuration).ResolutionDiffers, Restores = () => new WindowShape(Configuration).RestoreResolution(),
    };

    /// <summary>The Mapping page's rows in the modern look, those of a kind together under its name; as they come elsewhere.</summary>
    private IEnumerable<OptionsRow> InMappingGroups(IEnumerable<OptionsRow> rows) => Drawn ? ModernMapping.Grouped(Session, rows) : rows;

    /// <summary>The row, named by the words named <paramref name="name"/>, that steps through the control schemes for <paramref name="what"/>, showing the one played with, whose name is <paramref name="played"/>.</summary>
    /// <param name="name">What the game's text has the row's words under.</param>
    /// <param name="what">Whether they are the schemes of keys and controllers, or of the touch screen.</param>
    /// <param name="played">Asked for the scheme's name each time the row is shown.</param>
    private OptionsRow SchemeRow(string name, SchemeFor what, Func<string> played) =>
        new(Words(name), () => _schemes.For(Session, what).First(scheme => scheme.Name == played()).Words.ToUpperInvariant(),
            by => _schemes.Step(Session, what, by));

    /// <summary>Whether play is held to the cartridge's now, TAS SYNC setting aside the options that change it.</summary>
    private bool HeldToCartridge() => CartridgePlay.Holds(Session);

    /// <summary>The controller the player holds (<see cref="Controllers.Held"/>); none with none connected.</summary>
    private static int? HeldController() => Controllers.Held;

    /// <summary>
    /// The row of what the face buttons of the kind of controller held are labelled, kept as it is stepped: the one held
    /// as it is shown or stepped, or <paramref name="controller"/>, held as the page was made, once none is.
    /// </summary>
    /// <param name="controller">Godot's number for that controller.</param>
    private OptionsRow FaceLabelsRow(int controller)
    {
        int Now() => Controllers.Held ?? controller;
        string Id() => ControllerInput.IdOf(Now());
        return new(Words("menu_face_buttons"), () => Words($"menu_face_buttons_{Session.Options.ChosenLabels(Id()).ToString().ToLowerInvariant()}"), by =>
        {
            Session.Options.Label(Id(), FaceButtons.Step(Session.Options.ChosenLabels(Id()), by));
            Session.Options.Save();
        }, Glyphs: () => FaceButtons.GlyphsOf(ControllerInput.LabelsOf(Session.Options, Now())));
    }

    /// <summary>Begins making a layout for a controller, the Advanced page saying what it asks for.</summary>
    private void BeginSetup()
    {
        // With no controller to ask there is nothing to lay out, and the page stays as it is.
        var setup = new ControllerSetup(Session.Options);
        _setup = setup.IsDone ? null : setup;
        Book.Show(Book.Page, Book.Row);
    }

    /// <summary>The ending's time one step on or back: off, then from nothing up by the hour, and round again.</summary>
    /// <param name="by">1 for an hour on, -1 for one back.</param>
    private void StepEndingTime(int by)
    {
        int steps = EndingMost / EndingStep + 2;
        int at = EndingTime is { } minutes ? minutes / EndingStep + 1 : 0;
        at = (at + by + steps) % steps;
        EndingTime = at == 0 ? null : (at - 1) * EndingStep;
    }

    /// <summary>The book of pages; an error before the menu is shown.</summary>
    private OptionsBook Book => _book ?? throw NotShown();

    /// <summary>
    /// What the row the page <paramref name="page"/> is left by is called, or null for a page with none: every page has one
    /// but a tab, which leaves by the end of the row of tabs, and the pause screen's bar in game, instead (#4464), and the
    /// first over other play; BACK on the pages opened from another and on the debug page shown alone. The modern look has
    /// the page it was opened from over its rows, which is pressed to go back.
    /// </summary>
    /// <param name="page">Its place among the pages.</param>
    private string? LeaveWords(int page) =>
        IsTab(page) || (Drawn && Book.Pages[page].Rows.Length > 0) || (!AtHomeScreen && IsFirst(page) && !_debugOnly) ? null
        : Words(page == 0 && !_debugOnly ? "menu_exit" : "menu_back");

    /// <summary>The rows of a page whose settings show in the room played, which the paused game's sheet is lifted to see.</summary>
    /// <param name="rows">The page's rows.</param>
    private static OptionsRow[] InRoom(OptionsRow[] rows) => [.. rows.Select(row => row with { ShowsInRoom = true })];

    /// <summary>As a page is shown: a page of buttons begins taking them, a tab is remembered, and the row of tabs shows where the menu is.</summary>
    /// <param name="page">Its place among the pages, which were made again first: the Mapping page's rows go by the control style.</param>
    private void PageShown(int page)
    {
        if (Book.Pages[page].Rows.Any(each => each.Binds is not null))
            Mapping().BeginTaking();
        if (IsTab(page))
            _carried.LastTab = page;
        _tabsLook?.ShowTabs(TabsShown(), lay: false);
    }

    /// <summary>What the session's menus leave one another, handed as this is made: the tab the CONFIGURATION page was last on among it.</summary>
    private MenusCarried _carried = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<MenusCarried>.Take(MenusCarried service) => _carried = service;

    /// <summary>Whether <paramref name="page"/> is one of the CONFIGURATION page's tabs.</summary>
    /// <param name="page">A place among the pages, the tabs being the first of them there.</param>
    private bool IsTab(int page) => Tabbed && page < _tabCount;

    /// <summary>Whether <paramref name="page"/> is a first page, which no other opened: the first, or a tab.</summary>
    /// <param name="page">A place among the pages.</param>
    private bool IsFirst(int page) => page == 0 || IsTab(page);

    /// <summary>The tab <paramref name="page"/> is, or is opened from.</summary>
    /// <param name="page">A place among the pages; one no tab leads to is an error.</param>
    private int TabOf(int page)
    {
        while (!IsTab(page))
            page = Book.Named(Book.Pages[page].Within ?? throw new InvalidOperationException($"The page \"{Book.Pages[page].Name}\" is opened from no tab."));
        return page;
    }

    /// <summary>The row of tabs as it now stands: QUIT TO TITLE at its end in game; at home none, B BACK leaving.</summary>
    private OptionsTabs TabsShown() =>
        new(_tabNames, TabsAlone ? null : Words("menu_quit_to_title"), TabOf(Book.Page), _quitChosen, IsTab(Book.Page) && _onTabs, IsTab(Book.Page));

    /// <summary>
    /// The corner's buttons as the cursor now stands, B BACK rightmost: on the row of tabs, A OPEN, or A CHOOSE on QUIT TO
    /// TITLE, and B BACK at home only, as cancel there leaves nothing in game (#4752); on a setting, B BACK and what the
    /// row takes: A OPEN on one that opens a page, A CHOOSE on one confirm does something on, ◀▶ CHANGE on one that
    /// changes, nothing more on one held, one that only reports or the row a page is left by. While a button is
    /// being bound every other press is the binding's: START CANCEL alone in the modern look, and none in the others.
    /// </summary>
    private CornerButtons.Button[] CornerShown()
    {
        if (_binding is not null)
            return Drawn ? [StopsBinding] : [];
        var back = new CornerButtons.Button(Data.Controls.B, "menu_back");
        var find = new CornerButtons.Button(Data.Controls.Select, FindPage);
        if (IsTab(Book.Page) && _onTabs)
        {
            var onRow = new CornerButtons.Button(Data.Controls.A, _quitChosen ? "menu_hint_choose" : "mods_open");
            return Drawn ? [back, find, onRow] : TabsAlone ? [back, onRow] : [onRow];
        }

        OptionsRow[] shown = Book.Rows;
        OptionsRow? row = Book.Row < shown.Length ? shown[Book.Row] : null;
        CornerButtons.Button? takes = row is null || row.Reports || row.Leaves || row.Locked?.Invoke() == true ? null
            : row.Opens is not null ? new(Data.Controls.A, "mods_open")
            : row.Binds is not null || row.OnConfirm is not null ? Drawn ? MenuTop.Select : new(Data.Controls.A, "menu_hint_choose")
            : Drawn && row.IsOn is not null ? MenuTop.Change
            : row.Changes is not null ? new(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name)
            : null;
        return [back, .. Drawn && IsTab(Book.Page) && !(row is not null && CanSeeRoom(row)) ? [find] : Array.Empty<CornerButtons.Button>(), .. row is not null && CanSeeRoom(row) ? [MenuTop.SeeRoom] : Array.Empty<CornerButtons.Button>(),
            .. row is not null && CanRestore(row) ? [MenuTop.Reset] : Array.Empty<CornerButtons.Button>(), .. takes is { } button ? [button] : Array.Empty<CornerButtons.Button>()];
    }

    /// <summary>What a button given on the Mapping page took from other actions, and the page and the row it was given on, which it is said on until the cursor goes.</summary>
    private (string Words, int Page, int Row)? _moved;

    /// <summary>What leaves a row of the Mapping page with the button it had, while it waits for a new one.</summary>
    private static CornerButtons.Button StopsBinding { get; } = new(GameAction.Pause.Name, "mods_cancel");

    /// <summary>
    /// What the corner says of the button being given, that the new one is waited for, or of the one last given, while the
    /// cursor stands where it was; none in the other looks.
    /// </summary>
    private CornerButtons.Notice? Moved()
    {
        if (Drawn && _binding is not null)
            return new(Words("menus_mapping_press"), ModernTheme.Now.Ink);
        if (_moved is { } moved && (moved.Page, moved.Row) != (Book.Page, Book.Row))
            _moved = null;
        return _moved is { } said ? new(said.Words, ModernTheme.Now.Ink) : null;
    }

    /// <summary><see cref="ButtonMapping.Bind"/>, taking note in the modern look of the other actions whose buttons it changed.</summary>
    private bool BindTelling(ButtonMapping mapping, string input, string pressed)
    {
        (string Words, string Input, string Button)[] before = [.. mapping.Rows.Where(row => row.Input != input).Select(row => (row.Words, row.Input, mapping.ButtonOf(row.Input)))];
        if (!mapping.Bind(input, pressed))
            return false;
        if (Drawn && ModernMapping.Moved(Session, before.Select(row => (row.Words, row.Button, mapping.ButtonOf(row.Input)))) is { } moved)
            _moved = (moved, Book.Page, Book.Row);
        return true;
    }

    /// <summary>Whether the paused game's sheet can be lifted to see the room from <paramref name="row"/>: one whose setting shows there.</summary>
    private bool CanSeeRoom(OptionsRow row) => _sheeted && row.ShowsInRoom && row.Locked?.Invoke() != true;

    /// <summary>Whether the sheet was lifted by a click or a tap on its button, and stays so until the next.</summary>
    private bool _liftedByTap;

    /// <summary>Whether the room is to be seen now: while its button is held, or from a tap on it to the next tap anywhere.</summary>
    private bool SeesRoom(GameInput input, ModernScreen screen)
    {
        OptionsRow[] shown = Book.Rows;
        bool can = !screen.Leaving && !(IsTab(Book.Page) && _onTabs) && Book.Row < shown.Length && CanSeeRoom(shown[Book.Row]);
        if (input.Pointer.Pressed)
            _liftedByTap = !_liftedByTap && screen.Corner.Pressed(input, MenuTop.SeeRoom.Control);
        _liftedByTap &= can;
        return can && (_liftedByTap || screen.Corner.Held(input, MenuTop.SeeRoom.Control));
    }

    /// <summary>Whether the modern look offers to put <paramref name="row"/>'s setting back: one that can be set, and is other than a new player has it.</summary>
    private bool CanRestore(OptionsRow row) => Drawn && row.Restores is not null && row.Differs?.Invoke() == true && row.Locked?.Invoke() != true;

    /// <summary>
    /// <paramref name="input"/> with a click or a tap on a button of the corner pressing what it names: B BACK cancel, A confirm, and
    /// ◀▶ CHANGE right, as confirm steps a setting.
    /// </summary>
    private GameInput WithCornerTaps(GameInput input)
    {
        if (_tabsLook is not { } look || !input.Pointer.Pressed)
            return input;
        (string Control, GameAction Pressed)[] buttons = [(Data.Controls.B, GameAction.Cancel), (Data.Controls.A, GameAction.Confirm), (GameAction.Left.Name, GameAction.MenuRight)];
        GameAction[] tapped = [.. buttons.Where(button => look.Corner.Pressed(input, button.Control)).Select(button => button.Pressed)];
        return tapped.Length == 0 ? input : input.With([], tapped);
    }

    /// <summary>
    /// Steps <paramref name="row"/>'s level by <paramref name="changes"/> as near <paramref name="level"/> as its steps
    /// come, shown and sounded once if it moved.
    /// </summary>
    private void SlideTo(OptionsRow row, Action<int> changes, float level)
    {
        if (row.Level is not { } now)
            return;
        bool moved = false;
        for (int step = 0; step < 200; step++)
        {
            float was = now(), off = Math.Abs(was - level);
            int way = level > was ? 1 : -1;
            if (off < 0.001f)
                break;
            changes(way);
            if (Math.Abs(now() - level) >= off)
            {
                // A step that came no nearer, past the level, wrapping round or held at an end, is taken back where it moved.
                if (now() != was)
                    changes(-way);
                break;
            }

            moved = true;
        }

        if (!moved)
            return;
        ShownSettings.Apply(Session);
        Sound(menu => menu.MoveSound);
        (_look ?? throw NotShown()).ShowValues();
    }

    /// <summary>Shows the row of tabs again, the page laid out again with it.</summary>
    private void ShowTabs() => (_tabsLook ?? throw NotShown()).ShowTabs(TabsShown());

    /// <summary>Turns to the tab <paramref name="tab"/>, the cursor on the row of tabs, or on the tab's first row where not <paramref name="onTabs"/>.</summary>
    /// <param name="tab">Which tab, the first being 0; not QUIT TO TITLE.</param>
    /// <param name="onTabs">Whether the cursor goes to the row of tabs.</param>
    private void TurnToTab(int tab, bool onTabs = true)
    {
        (_quitChosen, _onTabs) = (false, onTabs);
        Book.Show(tab);
    }

    /// <summary>
    /// The CONFIGURATION page's row of tabs: a press on a tab turns to it, and on QUIT TO TITLE, in game, leaves.
    /// On the row, left and right turn from tab to tab, the page showing each, and on to QUIT TO TITLE in game; down or
    /// confirm go down to the settings, or on QUIT TO TITLE leave; and cancel leaves at home, but in game does nothing, as it
    /// leaves no menu while the game is paused (#4752). On a setting, cancel and up from the first go back up to the row.
    /// What it does not take (null) the page takes as any other.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    private GameMode? StepTabs(GameInput input)
    {
        ITabbedOptionsLook look = _tabsLook ?? throw NotShown();
        if (input.Pointer.Pressed && look.TabAt(input.Pointer) is { } pressed)
        {
            if (pressed == _tabCount)
                return Quit();
            Sound(menu => menu.MoveSound);
            TurnToTab(pressed);
            return this;
        }

        if (!_onTabs)
        {
            if (!input.AsksBack && !(input.WasAsked(GameAction.MenuUp) && Book.Row == 0))
                return null;
            Sound(menu => Drawn && input.AsksBack ? Data.Sounds.MenuBack : menu.MoveSound);
            _onTabs = true;
            ShowTabs();
            return this;
        }

        // At home, cancel on the row leaves, as on any first page there.
        if (TabsAlone && input.AsksBack)
            return null;

        int stop = _quitChosen ? _tabCount : Book.Page;
        int by = input.WasAsked(GameAction.MenuRight) ? 1 : input.WasAsked(GameAction.MenuLeft) ? -1 : 0;
        if (by != 0)
        {
            // At home the row ends at its last tab: there is no QUIT TO TITLE after it.
            int to = Math.Clamp(stop + by, 0, TabsAlone ? _tabCount - 1 : _tabCount);
            if (to == stop)
                return this;
            Sound(menu => menu.MoveSound);
            if (to < _tabCount)
                TurnToTab(to);
            else
            {
                _quitChosen = true;
                ShowTabs();
            }

            return this;
        }

        bool confirm = input.WasPressed(GameAction.Confirm);
        if (_quitChosen)
            return confirm ? Quit() : this;
        if (confirm || input.WasAsked(GameAction.MenuDown))
        {
            Sound(menu => menu.MoveSound);
            // The look is shown the first row too, not only told the cursor left the tabs: it keeps the row it last
            // showed, which a page left from further down would still band.
            _onTabs = false;
            Book.Show(Book.Page);
            return this;
        }

        // A pointer moving onto a setting goes down to it, as the page takes it.
        if (look.RowAt(input.Pointer) is not null && (input.Pointer.Moved || input.Pointer.Pressed))
        {
            _onTabs = false;
            ShowTabs();
            return null;
        }

        return this;
    }

    /// <summary>QUIT TO TITLE: keeps what was set and fades out to the title.</summary>
    private OptionsMenuMode Quit()
    {
        Sound(menu => menu.SelectSound);
        LeaveForTitle();
        return this;
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // What is held is noted for Samus, who plays none of these updates, as on the pause screen.
        if (!AtHomeScreen)
            Session.Player.NoteHeld(input);
        IOptionsLook look = _look ?? throw NotShown();
        look.Step(Book.Row);
        if (_top is not { HasCorner: true })
            _tabsLook?.Corner.Show(CornerShown(), Moved());
        if (look is ModernSettingsLook { Screen: var screen } drawn)
        {
            drawn.Hover(input.Touches.Count == 0 ? input.Pointer : null);
            screen.Lifted = SeesRoom(input, screen);
            // The room is shown with its HUD, which many a setting changes, once the sheet it would be drawn over is up.
            if (_hiddenHud is { } hud)
                hud.Visible = screen.RoomIsClear;
            (_over as PauseScreen)?.ShowRoom(screen.ShowsRoom);
            if (screen.Leaving)
            {
                if (!screen.Gone || _afterFade is not { } after)
                    return this;
                _afterFade = null;
                return after() ?? this;
            }

            if (_afterFade is null && IsTab(Book.Page) && _binding is null && _setup is null
                && (_top ??= new MenuTop(Session, _release, screen, _sheeted ? null : MainMenuItem.Settings, () => Sound(menu => menu.MoveSound), () => Sound(menu => menu.SelectSound))).Step(input, first: _onTabs))
            {
                if (_top.Goes is not { } goes)
                    return this;
                if (AtHomeScreen)
                    Session.Options.Save();
                return LeaveDrawn(goes.Then, toLinked: goes.ToLinked);
            }
        }

        input = WithCornerTaps(input);
        if (_turning is { } turning && Ring is { } turnedFrom)
        {
            _turning = null;
            return TurnAway(turnedFrom, turning);
        }

        if (_fade is { } fade && !fade.IsDone)
        {
            fade.Step();
            if (_leavingForPlay && _over is IPageRing covered)
                covered.ShowLeaving((float)fade.Covered / fade.Steps);
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then() ?? this;
        }

        // A layout being made for a controller takes every update until it is made, and every press is the controller's
        // (#4753); the page says what it asks for as it goes on.
        // While the Filter page's search is typed, every key is the typing's (#4927), and the rest of the input only puts the
        // typing away or brings back the keyboard.
        if (_searchTyping is { } typing)
        {
            typing.Step(input);
            return this;
        }

        if (_setup is { } setup)
        {
            if (setup.Step())
            {
                if (setup.IsDone)
                    _setup = null;
                Book.Show(Book.Page, Book.Row);
            }

            return this;
        }

        // A Mapping row confirmed takes the next button pressed, the menus' directions too, which can be given to
        // actions of play (#4747); Start stops it waiting.
        CartridgeMapping mapping = Mapping();
        mapping.NoteDevice(input);
        _givenAsBound = [.. _givenAsBound.Where(input.IsHeld)];
        input = _givenAsBound.Aggregate(input, (left, given) => left.Without(given));
        if (_binding is { } binding)
        {
            if (input.WasPressed(GameAction.Pause) || Drawn && _tabsLook?.Corner.Pressed(input, StopsBinding.Control) == true)
                _binding = null;
            else if (mapping.Pressed(input) is { } pressed && BindTelling(mapping, binding, pressed))
            {
                _binding = null;
                _givenAsBound = [.. Session.Schemes.InputsGivenBy(new HashSet<string> { pressed }).Select(given => new GameAction(given))];
                Sound(menu => menu.SelectSound);
            }

            look.ShowValues();
            return this;
        }

        // The new look: a setting put back as a new player has it.
        OptionsRow[] shown = Book.Rows;
        if (Book.Row < shown.Length && CanRestore(shown[Book.Row]) && _tabsLook?.Corner.Pressed(input, MenuTop.Reset.Control) == true)
        {
            shown[Book.Row].Restores!();
            ShownSettings.Apply(Session);
            Sound(menu => menu.SelectSound);
            // The page is made again: put back, a setting is no longer among those changed, which end in the row that puts
            // back all, and the renderer no longer asks for a restart.
            Book.Make();
            OptionsRow[] kept = Book.Pages[Book.Page].Rows;
            Book.Show(Book.Page, Math.Min(Book.Row, kept.Length - (kept.Length > 1 && kept[^1].Opens == ResetAllPage ? 2 : 1)));
            return this;
        }

        if (Drawn && IsTab(Book.Page) && _tabsLook?.Corner.Pressed(input, Data.Controls.Select) == true)
        {
            Sound(menu => menu.SelectSound);
            (_find, _findFrom) = ("", Book.Pages[Book.Page].Name);
            Book.Show(Book.Named(FindPage));
            // It is made again, as opened from this tab.
            return this;
        }

        // The new look: a finger held on a slider's track, or a click on it, sets it to where it stands; a finger
        // dragged up or down the rows scrolls them, the update being the drag's alone: before the
        // tabs, so that a finger swiped up from the first row scrolls rather than going up to them.
        if (look is ModernSettingsLook modern)
        {
            Godot.Vector2I? holding = input.Touches.Count > 0 ? input.Touches[0].At : input.Pointer.Pressed ? input.Pointer.At : null;
            if (holding is { } pixel && modern.LevelAt(pixel) is { } slid && shown[slid.Row].Changes is { } slide)
            {
                if (slid.Row != Book.Row)
                    Book.MoveTo(slid.Row);
                SlideTo(shown[slid.Row], slide, slid.Level);
                return this;
            }

            if (modern.Drags(input.Touches))
                return this;
        }

        if (!Book.Pages[Book.Page].OnlyTells && LeftBy(input) is { } left)
            return left;

        switch (Book.Step(input))
        {
            case OptionsBook.Asked.Binds:
                (_binding, _moved) = (Book.Chosen.Binds, null);
                mapping.BeginTaking();
                look.ShowValues();
                return this;
            case OptionsBook.Asked.Leaves:
                return Leave();
            case OptionsBook.Asked.Acted:
                GameMode opened = _opening ?? this;
                _opening = null;
                return opened;
            default:
                return this;
        }
    }

    /// <summary>Keeps what was set and has the modern look go away, its scene and the list along its top staying where it goes to another of those listed, then hands over to what <paramref name="then"/> gives.</summary>
    private GameMode LeaveDrawn(Func<GameMode?> then, bool toLinked)
    {
        Keep();
        // With TAS SYNC switched on meanwhile, the menu it goes to has not the scene.
        toLinked &= MainMenu.Drawn(Session);
        ((ModernSettingsLook)(_look ?? throw NotShown())).Screen.Leave(sceneToo: !toLinked, toLinked);
        _afterFade = then;
        return this;
    }

    /// <summary>
    /// What the menu hands over to as <paramref name="input"/> leaves the page shown, by Start, by the buttons of the screen
    /// it is a page of, or by cancel: itself where it goes on, a page back or fading out; none for a press that leaves nothing.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    private GameMode? LeftBy(GameInput input)
    {
        // The sheet goes back up over the page it was dropped on, from Start for play.
        if (_sheeted && _over is IPageRing beneath)
        {
            if (input.WasPressed(GameAction.Pause))
            {
                Sound(_ => Data.Sounds.SheetLift);
                return LeaveDrawn(() => beneath.ClosedOver(), toLinked: false);
            }
        }

        // In the modern look L and R go from tab to tab, round past either end, the cursor staying among the rows where it is there.
        int by = input.WasPressed(Data.Actions.MenuPageLeft) ? -1 : input.WasPressed(Data.Actions.MenuPageRight) ? 1 : 0;
        if (by != 0 && Drawn && IsTab(Book.Page))
        {
            Sound(menu => menu.MoveSound);
            (_look as ModernSettingsLook)?.Turns(by);
            TurnToTab((Book.Page + by + _tabCount) % _tabCount, _onTabs);
            return this;
        }

        // Laid over a screen it is a page of, Start fades it out and goes on to play, not back to that screen (#4571).
        if (!_sheeted && _over is IPageRing leaving && (input.WasPressed(GameAction.Pause) || leaving.LeavesFromOptions(input)))
        {
            Keep();
            // It darkens at the pace that screen's pages do, which the play it goes back to brightens at too.
            Fade(toBlack: true, leaving.PageFade.Levels, leaving.PageFade.OutUpdates);
            (_fade ?? throw NotShown()).Strength = leaving.PageFade.Darkest;
            _leavingForPlay = true;
            _afterFade = leaving.ResumesPlayFromOptions;
            return this;
        }
        // As a page of the pause screen, item select leaves nothing, as it turns no other page of the ring. It turned back
        // to the map, and with item select mapped to the confirm button, confirming a row did too.
        if (!AtHomeScreen && Ring is null && (input.WasPressed(GameAction.Pause) || Actions.AsksInMenu(input, Actions.MenuOther)))
            return Leave();

        // Laid over a screen it is a page of, that screen's own buttons turn from it to its other pages.
        if (!_sheeted && Ring is { } ring && ring.TurnsFromOptions(input) is { } forward)
        {
            // The turn waits an update, so that the button pressed is seen lit on the bar before the page moves.
            Keep();
            _turning = forward;
            return this;
        }
        if (IsTab(Book.Page) && StepTabs(input) is { } tabbed)
            return tabbed;

        // Cancel goes back a page; on the first, it leaves, but for a page of the pause screen, which cancel does not
        // leave while the game is paused (the owner's, 2026-12-08: "B doesn't leave menus when in the pause state", #4752).
        if (input.AsksBack && (!IsFirst(Book.Page) || Ring is null || _sheeted))
        {
            Sound(menu => !Drawn ? menu.SelectSound : _sheeted && IsFirst(Book.Page) ? Data.Sounds.SheetLift : Data.Sounds.MenuBack);
            if (!IsFirst(Book.Page))
            {
                Book.Back();
                return this;
            }

            return Leave();
        }

        return null;
    }

    /// <summary>
    /// Keeps what was set and leaves: over play, gives the full inventory if it was switched on here and hands back to
    /// what the menu was laid over, as a page of it turned back to the page beneath; at home, fades out to the home
    /// screen.
    /// </summary>
    private GameMode Leave()
    {
        // From a paused game's settings it is back to the page they were dropped over; Start goes on to play.
        if (_sheeted && _over is IPageRing beneath)
            return LeaveDrawn(() => beneath.Uncovered(), toLinked: false);
        if (Drawn)
        {
            Session.Options.Save();
            return LeaveDrawn(static () => new TitleMode(TitleMode.Beginning.AtRest), toLinked: false);
        }

        Keep();
        if (AtHomeScreen)
        {
            Session.Options.Save();
            FadeOutAsOptions();
            _afterFade = static () => new TitleMode(TitleMode.Beginning.AtRest);
            return this;
        }

        if (Ring is { } ring)
            return TurnAway(ring, forward: null);
        return _over ?? throw NotShown();
    }

    /// <summary>
    /// Keeps what was set, as leaving does, and fades out to the title, as a game over that is not continued goes to it.
    /// </summary>
    private void LeaveForTitle()
    {
        Keep();
        FadeOutAsOptions();
        _afterFade = static () => new TitleMode();
    }

    /// <summary>
    /// Keeps what was set: the tester's settings saved, and over play, the game's settings kept with its save and the
    /// full inventory given if it was switched on here.
    /// </summary>
    private void Keep()
    {
        TesterAssists assists = _assists;
        assists.Save();

        // What is set over play is the options', one set shared by every game (#4647), kept as the menu is left.
        if (!AtHomeScreen)
            Session.Options.Save();
        if (!AtHomeScreen && assists.Settings.GrantsAllEquipment && !_grantedAtEntry)
            TesterAssists.GrantEquipment(Session);
    }

    /// <summary>Asks for one of the menus' sounds.</summary>
    /// <param name="sound">Which, picked from the options' look.</param>
    private void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    /// <summary>The error of using the menu before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The options menu has not been shown.");
}
