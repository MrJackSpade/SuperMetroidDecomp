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
using Rebirth.Shared;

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
/// home, and over play that is not the pause screen, its first page lists the others, drawn as lists in the look of the
/// game's own menus (<see cref="ListedOptionsLook"/>), with a picture of the game kept beneath it at home
/// (<see cref="GraphicsPreview"/>), which the Graphics page shows over the whole display, playing and changing as its rows
/// change (#4293, #4453), with blasts going off while 3D EFFECTS is chosen (#4452). As a page of the pause screen it is
/// the CONFIGURATION page, a tab for each kind, the pages a kind opens for its own settings grouped in its tab, drawn as a
/// page of the pause screen (<see cref="PauseOptionsLook"/>, #4692): the cursor moves between the row of tabs and the
/// tab's settings, as L and R still turn the pause screen's pages. Nothing of it is the cartridge's.
/// </summary>
public partial class OptionsMenuMode : GameMode
{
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

    /// <summary>The tab the CONFIGURATION page was last left on in each game played, which it comes back to, the cursor on the row of tabs.</summary>
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<GameSession, System.Runtime.CompilerServices.StrongBox<int>> LastTabs = [];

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

    /// <summary>The picture of the game kept beneath the menu at home; null over play.</summary>
    private readonly GraphicsPreview? _preview;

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

    /// <summary>The look as a page of the pause screen, which shows the row of tabs; null elsewhere.</summary>
    private PauseOptionsLook? _tabsLook;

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

    /// <summary>Whether ALL EQUIPMENT was already on as the menu was come to: only switching it on here gives the equipment as it is left.</summary>
    private bool _grantedAtEntry;

    /// <summary>The screen the row just confirmed opens, laid over the menu, which hands back to it; null for a row that opens none.</summary>
    private GameMode? _opening;


    /// <summary>The menu as it is come to one way or another: <see cref="AtHome"/>, <see cref="Over"/> or <see cref="DebugOver"/>.</summary>
    /// <param name="over">The mode of the game being played it lies over; null at home.</param>
    /// <param name="preview">The picture of the game kept beneath it; null over play.</param>
    /// <param name="room">The name of the room being played, for the debug page; empty for none.</param>
    /// <param name="debugOnly">Whether it is the debug page alone.</param>
    private OptionsMenuMode(GameMode? over, GraphicsPreview? preview, string room, bool debugOnly = false)
    {
        _debugOnly = debugOnly;
        _over = over;
        _preview = preview;
        _room = room;
    }

    /// <summary>
    /// The menu come to from the home screen, setting the home layer, and going back to the home screen; with the
    /// picture of the game its Graphics page shows kept beneath it.
    /// </summary>
    public static OptionsMenuMode AtHome() => new(over: null, new GraphicsPreview(), room: "");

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
        return new OptionsMenuMode(over, preview: null, RoomName(roomScene));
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
        return new OptionsMenuMode(over, preview: null, RoomName(roomScene), debugOnly: true);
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

    /// <summary>What it is laid over: over play, the game; at home, the picture of the game.</summary>
    public override GameMode? Keeps => _over ?? _preview;

    /// <summary>Whether it was come to from the home screen, and not over a game being played.</summary>
    private bool AtHomeScreen => _over is null;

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
        string name, OptionsRow[] rows, string? within = null, int? values = null, bool previews = false, string? subheading = null,
        string? notice = null, string? leftBy = null, bool valuesFollowNames = false, Func<int>? opensAt = null) =>
        new(name, Words(name), rows, within, values, previews, subheading, Notice: notice, LeftBy: leftBy, ValuesFollowNames: valuesFollowNames, OpensAt: opensAt);

    /// <summary>
    /// The languages the game offers, by their files' names, each shown by its own name and its country's flag after
    /// it, as its words give them (#4870): English
    /// first, the others after it in the order of their names.
    /// </summary>
    private IReadOnlyList<(string Name, string Shown)> Languages() => _languages ??= [.. Session.Languages.OrderBy(language => language != Game.Settings.TextSettings.DefaultLanguage).Select(language =>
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
        int at = Math.Max(0, languages.ToList().FindIndex(language => language.Name == Session.Configuration.Get<TextSettings>().LanguageNow));
        string chosen = languages[Choices.SteppedAt(at, by, languages.Count)].Name;
        Session.Configuration.Update<TextSettings>(group => group with { Language = chosen });
        ShownSettings.Apply(Session);
        Book.Show(Book.Page, Book.Row);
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
        _grantedAtEntry = Session.Service<TesterAssists>().Settings.GrantsAllEquipment;

        // Over the pause screen and its fade, and covering both; at home, a screen of its own.
        int depth = AtHomeScreen ? 10 : 30;
        _look = Ring is { } ring ? _tabsLook = new PauseOptionsLook(this, Session, ring, depth) : new ListedOptionsLook(this, Session, data, depth, _preview);

        // The picture of the game is drawn as the looks are set from the first. As a page of the pause screen it opens
        // on the tab it was last left on, the cursor on the row of tabs.
        ShownSettings.Apply(Session);
        _book = new OptionsBook(_look, Pages)
        {
            // Every page has a row it is left by but the first over play, which leaves by the pause screen's bar or its own
            // QUIT TO TITLE instead (#4464): EXIT on the first page at home, BACK on the others and on the debug page shown alone.
            LeaveWords = page => !AtHomeScreen && IsFirst(page) && !_debugOnly ? null : Words(page == 0 && !_debugOnly ? "menu_exit" : "menu_back"),
            IsFirst = IsFirst,
            // Laid over the pause screen a row that only reports shows as such, and the cursor passes it.
            PassesReports = _tabsLook is not null,
            // At home, pause confirms, as on the cartridge's menus.
            PauseConfirms = AtHomeScreen,
            Shown = PageShown,
            // A look changed shows changed at once, over the paused game too.
            Changed = () => ShownSettings.Apply(Session),
            Moved = () => Sound(menu => menu.MoveSound),
            Taken = () => Sound(menu => menu.SelectSound),
        };
        _book.Make();
        _onTabs = Ring is not null;
        Book.Show(Ring is null ? 0 : Math.Min(LastTab.Value, _tabCount - 1));

        // At home it fades in and out as the options do. As a page of a screen it is turned to and from as that
        // screen's pages are, brightening from the black of the turn, and fades out over itself as Start leaves
        // it for play (#4571). The tester's debug page shows at once.
        _fade = new ScreenFade { Name = "Fade", Layer = AtHomeScreen ? 20 : 31 };
        AddChild(_fade);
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
    /// The pages as the settings now stand, the first page first: the debug page alone; or as a page of the pause screen,
    /// every setting on the first page, a group for each kind, with the pages it opens; or the first page listing the
    /// others. A page with no rows is left out.
    /// </summary>
    private OptionsPage[] Pages()
    {
        OptionsPage[] made = [.. MakePages().Where(page => page.Rows.Length > 0)];
        if (_debugOnly)
            return [made.Single(page => page.Name == DebugPage)];

        OptionsPage[] kinds = [.. made.Where(page => page.Within is null && page.Name != DebugPage)];
        OptionsPage[] under = [.. made.Where(page => page.Within is not null)];
        OptionsRow[] quit = AtHomeScreen ? [] : [new OptionsRow(Words("menu_quit_to_title"), () => "", OnConfirm: LeaveForTitle)];
        if (Ring is not null)
        {
            // As a page of the pause screen, each kind is a tab of the CONFIGURATION page, in the order they are listed
            // at home, and QUIT TO TITLE is at the end of the row of tabs. A page grouped in a tab is gone back from to
            // the tab; one a page of those opens, as TOUCH opens TOUCH MAPPING, still goes back to that page (#4863).
            // A tab left with no rows, every page it groups having none, is left out as any page with none is.
            (OptionsPage Kind, OptionsPage Tab)[] kept = [.. kinds.Select(kind => (Kind: kind, Tab: Tab(kind, under))).Where(each => each.Tab.Rows.Length > 0)];
            OptionsPage[] tabs = [.. kept.Select(each => each.Tab)];
            (_tabCount, _tabNames) = (tabs.Length, [.. kept.Select(each => each.Kind.Heading)]);
            return [.. tabs, .. under.Where(page => !GroupedPages.Contains(page.Name)).Select(page =>
                page.Within is { } within && GroupedPages.Contains(within) ? page with { Within = under.Single(each => each.Name == within).Within } : page)];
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
    /// place of the row that opens it; with what those pages say.
    /// </summary>
    /// <param name="kind">The page of a kind of setting, as it stands at home.</param>
    /// <param name="under">Every page another opens, among which its own are found.</param>
    private OptionsPage Tab(OptionsPage kind, OptionsPage[] under)
    {
        OptionsPage[] grouped = [.. kind.Rows.Select(row => under.FirstOrDefault(page => page.Name == row.Opens && GroupedPages.Contains(page.Name))).OfType<OptionsPage>()];
        OptionsRow[] own = [.. kind.Rows.Where(row => row.Opens is not { } opens || !GroupedPages.Contains(opens))];
        string said = string.Join(" ", grouped.Select(page => page.Notice).OfType<string>());
        return kind with
        {
            Heading = Words(ConfigurationPage), Within = null, Notice = said.Length > 0 ? said : kind.Notice,
            Rows = [.. own, .. grouped.SelectMany(page => page.Rows.Select(row => row with { Group = page.Heading }))],
        };
    }

    /// <summary>
    /// The pages of settings, each with its rows: graphics, controls, gameplay, audio, text and debug, and the Mapping
    /// page under controls and the Filter page under graphics.
    /// </summary>
    private OptionsPage[] MakePages()
    {
        IConfiguration settings = Session.Configuration;
        AssistSettings assists = Session.Service<TesterAssists>().Settings;
        return
        [
            // The graphics' settings are kept on pages of their own, each opened from GRAPHICS: the lighting's, the
            // filter's, the HUD's (#5324), and the display's, where it has anything to set.
            Page(GraphicsPage,
            [
                new(Words(LightingPage), () => Make.OnOff(!Make.LightsOff()), Opens: LightingPage),
                new(Words(FilterPage), () => Make.OnOff(settings.Get<DisplaySettings>().Filter is not null), Opens: FilterPage),
                new(Words(HudPage), () => HudStyles.Of(Session).All(Session).First(style => style.Name == HudStyles.Of(Session).Chosen(Session)).Words.ToUpperInvariant(), Opens: HudPage),
                // The item messages and the stations' notices on a band in place of the cartridge's boxes, whatever the HUD (#5306).
                Make.Flag<DisplaySettings>("menu_modern_banners", group => group.ModernBanners, (group, on) => group with { ModernBanners = on }),
                .. (OptionsRow[])(GameLoop.WindowIsSettable || Renderer.AreChosen ? [Make.Opener(DisplayPage)] : []),
                Make.ReducedMotion(),
                Make.Flashing(),
            ]),
            Page(LightingPage,
            [
                Make.Lights(),
                // The darkness, the visor's light and the effects in depth are the lighting's sub-items: with it off they
                // are held, the darkness at none and the effects off, the effects being lit by the lighting (#4517).
                Make.Darkness(),
                Make.Level<DisplaySettings>("menu_visor_light", group => group.VisorLight, (group, level) => group with { VisorLight = level }, DisplaySettings.VisorLightStep, DisplaySettings.FullLevel) with { Locked = Make.LightsOff, Sub = true, HeldWhy = Make.WordsIfHad("menu_held_lights") },
                Make.Effects3D() with { Blasts = true },
                // SOFT FLASHES is never held, and is drawn small as the lighting's other rows are.
                Make.SoftFlashes(),
            ], within: GraphicsPage, previews: true),
            // The HUD's page (#5324): its style, how what Samus carries is shown on the styles that are not the cartridge's,
            // and the readout's size. CLASSIC shows the strip whatever the other two are set to, so they are held while it
            // is set, and the size while WEAPON SELECT is CLASSIC too.
            Page(HudPage,
            [
                new(Words("menu_style"), () => HudStyles.Of(Session).All(Session).First(style => style.Name == HudStyles.Of(Session).Chosen(Session)).Words.ToUpperInvariant(),
                    by => HudStyles.Of(Session).Step(Session, by), About: Make.About("menu_hud_style")),
                new(Words("menu_weapon_select"), () => Make.ChoiceWords("weapon_select", settings.Get<DisplaySettings>().WeaponSelect.ToString()),
                    by => settings.Update<DisplaySettings>(group => group with { WeaponSelect = Choices.Stepped(group.WeaponSelect, Enum.GetValues<WeaponSelectStyle>(), by) }),
                    () => settings.Get<DisplaySettings>().HudStyle == HudStyles.Classic, HeldWhy: Make.WordsIfHad("menu_held_hud_classic")),
                new(Words("menu_weapon_readout"), () => Make.ChoiceWords("weapon_readout", settings.Get<DisplaySettings>().WeaponReadout.ToString()),
                    by => settings.Update<DisplaySettings>(group => group with { WeaponReadout = Choices.Stepped(group.WeaponReadout, Enum.GetValues<ReadoutSize>(), by) }),
                    () => settings.Get<DisplaySettings>() is { HudStyle: HudStyles.Classic } or { WeaponSelect: WeaponSelectStyle.Classic },
                    HeldWhy: Make.WordsIfHad(settings.Get<DisplaySettings>().HudStyle == HudStyles.Classic ? "menu_held_hud_classic" : "menu_held_weapon_select"), About: Make.About("menu_weapon_readout")),
            ], within: GraphicsPage),
            Page(DisplayPage, [.. WindowRows(), .. RendererRows()], within: GraphicsPage,
                notice: RendererAwaitsStart() ? Words("menu_renderer_next_start") : null),
            Page(RestartPage, [new(Words("menu_ok"), () => "", OnConfirm: StartAgain)], within: DisplayPage, notice: Words("menu_restart_notice")) with { OnlyTells = true },
            Page(ControlsPage,
            [
                // The Mapping page's rows go by the style, so MAPPING is the style's sub-item (#4454).
                // Under TAS SYNC the style is the cartridge's, CLASSIC, whatever is set (#4825).
                SchemeRow("menu_style", SchemeFor.Physical, () => Session.Schemes.Play.Name) with
                {
                    Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync"), About = Make.About("menu_style"),
                },
                Make.Opener(MappingPage, sub: true),
                PlayFlag<ControlSettings>("menu_auto_run", group => group.AutoRun, (group, on) => group with { AutoRun = on }),
                Make.Haptics(),

                // The gamepad's own settings, and the touch screen's on Android, have pages of their own, so that every
                // page shows all its rows and its BACK (#4841).
                Make.Opener(GamepadPage),
                .. (OptionsRow[])(Godot.OS.HasFeature("android") ? [Make.Opener(TouchPage)] : []),
            ], values: ControlsValueX),
            Page(GameplayPage,
            [
                // The cartridge's special settings, which it keeps with each file (#4460), and play kept as the cartridge's;
                // then the options that change play, which TAS SYNC sets aside. A look of groups shows them as two.
                .. Make.InGroup("menu_group_cartridge",
                [
                    Make.Flag<PlaySettings>("menu_icon_cancel", group => group.IconCancel, (group, on) => group with { IconCancel = on }),
                    Make.Flag<ControlSettings>("menu_moonwalk", group => group.Moonwalk, (group, on) => group with { Moonwalk = on }),
                    TasSyncRow(),
                    Make.Flag<PlaySettings>("menu_accurate_time", group => group.AccurateTime, (group, on) => group with { AccurateTime = on }),
                ]),
                .. Make.InGroup("menu_group_quality_of_life",
                [
                    PlayFlag<PlaySettings>("menu_fast_doors", group => group.FastDoors, (group, on) => group with { FastDoors = on }),
                    PlayFlag<PlaySettings>("menu_fast_elevators", group => group.FastElevators, (group, on) => group with { FastElevators = on }),
                    PlayFlag<PlaySettings>("menu_no_item_fanfare", group => group.NoItemFanfare, (group, on) => group with { NoItemFanfare = on }),
                    PlayFlag<PlaySettings>("menu_respin", group => group.Respin, (group, on) => group with { Respin = on }),
                    PlayFlag<PlaySettings>("menu_speedkeep", group => group.Speedkeep, (group, on) => group with { Speedkeep = on }),
                    PlayFlag<PlaySettings>("menu_infinite_space_jump", group => group.InfiniteSpaceJump, (group, on) => group with { InfiniteSpaceJump = on }),
                    PlayFlag<PlaySettings>("menu_turn_aiming_down", group => group.TurnAimingDown, (group, on) => group with { TurnAimingDown = on }),
                    PlayFlag<PlaySettings>("menu_charge_saw", group => group.ChargeSaw, (group, on) => group with { ChargeSaw = on }),
                    PlayFlag<PlaySettings>("menu_fast_saves", group => group.FastSaves, (group, on) => group with { FastSaves = on }),
                    PlayFlag<PlaySettings>("menu_no_save_prompt", group => group.NoSavePrompt, (group, on) => group with { NoSavePrompt = on }),
                    PlayFlag<PlaySettings>("menu_no_save_pause", group => group.NoSavePause, (group, on) => group with { NoSavePause = on }),
                ]),
            ], values: WideValueX),

            // Switching TAS SYNC on first says what it does and why, and asks (#4828).
            Page(TasSyncPage,
            [
                new(Words("menu_turn_on"), () => "", OnConfirm: TurnTasSyncOn),
            ], within: GameplayPage, notice: Words("menu_tas_sync_notice"), leftBy: Words("menu_back")),
            Page(AudioPage,
            [
                // The music and the sound effects (SFX), named short to leave a slider room (#4692).
                .. Make.Audio(),
            ]),
            Page(TextPage,
            [
                // The language of the game's words, the cartridge's ENGLISH TEXT and JAPANESE TEXT (#4460), shown by its
                // own name; left and right step through the languages.
                new(Words("menu_language"), () => $"{Words("language")} {Words("language_flag")}", StepLanguage, About: Make.About("menu_language")),
                // The item messages' descriptions, or the cartridge's words (#4787).
                Make.Flag<TextSettings>("menu_item_descriptions", group => group.ItemDescriptions, (group, on) => group with { ItemDescriptions = on }),
            ], values: WideValueX),
            .. FolderPages(),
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
                new(Words("menu_ending_time"), () => settings.Get<PlaySettings>().EndingTime is { } minutes ? $"{minutes / 60}.{minutes % 60:00}" : Words("menu_off"), StepEndingTime),

                // The glitch beams, each switched on here, no more than one at a time (#4585).
                .. GlitchBeams.All.Select(glitch => Make.Toggle(glitch.Words, () => GlitchBeams.IsOn(Session.Player.Inventory, glitch.Beams),
                    on => GlitchBeams.Switch(Session.Player.Inventory, glitch.Beams, on))),
            ], subheading: _room.Length > 0 ? _room : null),
            Page(GamepadPage,
            [
                .. Make.Gamepad(),

                // A layout of the player's own for a controller Godot reads wrongly, made on Windows alone (#4753).
                .. (OptionsRow[])(Godot.OS.GetName() == "Windows" ? [Make.Opener(AdvancedPage)] : []),

                // What the face buttons of the controller held are labelled, which the glyphs show and the menus confirm
                // by; shown while a controller is connected, last, its glyphs in a line under it.
                .. (OptionsRow[])(HeldController() is { } held ? [FaceLabelsRow(held)] : []),
            ], within: ControlsPage, values: ControlsValueX),
            .. TouchPages(),
            Page(MappingPage,
            [
                .. Mapping().Rows.Select(row => new OptionsRow(row.Words, () => _binding == row.Input ? Waiting : Mapping().ButtonOf(row.Input), Binds: row.Input)),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => Mapping().Reset()),
            ], within: ControlsPage, values: MappingValueX),

            // What the Advanced page says until CONTINUE is chosen is the owner's (#4753).
            Page(AdvancedPage,
            [
                new(Words("menu_continue"), () => "", OnConfirm: BeginSetup),
            ], within: GamepadPage, notice: _setup?.Saying(Session.Text) ?? Words("menu_advanced_notice"), leftBy: Words("menu_exit")),
            FilterPageOf(),
        ];
    }

    /// <summary>
    /// On a computer, the rows of the window (#4446): its RESOLUTION, held while it fills the screen, and FULL SCREEN.
    /// They are the machine's, as the buttons are: set in the home layer, over play too, and kept with the options.
    /// </summary>
    private OptionsRow[] WindowRows()
    {
        if (!GameLoop.WindowIsSettable)
            return [];
        IConfiguration settings = Session.Configuration;
        return
        [
            // The shape holds in full screen too (#4645); the size there is the screen's own.
            new(Words("menu_aspect_ratio"), () => settings.Get<DisplaySettings>().AspectRatio,
                by => settings.Update<DisplaySettings>(group => group with { AspectRatio = Choices.Stepped(group.AspectRatio, DisplaySettings.AspectRatios, by) }), About: Make.About("menu_aspect_ratio")),
            new(Words("menu_resolution"), () => $"{settings.Get<DisplaySettings>().ResolutionNow}",
                by => settings.Update<DisplaySettings>(group => group.WithResolution(Choices.Stepped(group.ResolutionNow, group.CartridgeShaped ? DisplaySettings.CartridgeResolutions : DisplaySettings.Resolutions, by))),
                () => settings.Get<DisplaySettings>().FullScreen, HeldWhy: Make.WordsIfHad("menu_held_full_screen"), About: Make.About("menu_resolution")),
            Make.FullScreen(),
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
        IConfiguration settings = Session.Configuration;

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
    private bool RendererAwaitsStart() => Renderer.AreChosen && Renderer.AwaitsStart(Session.Configuration.Get<DisplaySettings>().ChosenRenderer);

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
        IConfiguration settings = Session.Configuration;
        return
        [
            Page(TouchPage,
            [
                Make.Toggle("menu_touch_controls", () => settings.Get<ControlSettings>().TouchControlsShown,
                    on => Session.Configuration.Update<ControlSettings>(group => group with { TouchControls = on })),
                SchemeRow("menu_scheme", SchemeFor.Touch, () => Session.Service<SamusSchemes>().Touch(Session).Name) with { About = Make.About("menu_scheme") },
                new(Words("menu_touch_layout"), () => "", OnConfirm: () => _opening = new TouchLayoutMode(this), About: Make.About("menu_touch_layout")),
                Make.Level<ControlSettings>("menu_touch_opacity", group => group.TouchOpacity, (group, level) => group with { TouchOpacity = level }, ControlSettings.LevelStep, ControlSettings.FullLevel),
                Make.Opener(TouchMappingPage, MappingPage) with
                {
                    Locked = () => !Session.Service<SamusSchemes>().Touch(Session).IsMapped, HeldWhy = Make.WordsIfHad("menu_held_unmapped"),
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
        IConfiguration settings = Session.Configuration;
        SchemeInput[] choices = [.. ClassicScheme.AllInputs.Where(input => !GameAction.Directions.Any(direction => direction.Name == input.Name))];
        int At(string control) => Array.FindIndex(choices, choice => choice.Name == settings.Get<ControlSettings>().TouchActionOf(Session.Options, control));
        return
        [
            Page(TouchMappingPage,
            [
                .. TouchButtons.Select(button => new OptionsRow(Words(button.Words), () => Words(At(button.Control) is var at and >= 0 ? choices[at].Words : "menu_none"),
                    by => settings.Update<Engine.Settings.ControlSettings>(group => group.WithTouchMapping(button.Control,
                        choices[Choices.SteppedAt(Math.Max(0, At(button.Control)), by, choices.Length)].Name)))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => {
                    settings.Update<ControlSettings>(group => group with { TouchMappings = new Dictionary<string, string>() });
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
        OptionsRow[] presets = [.. Presets.Where(preset => preset.Contains(_presetSearch, StringComparison.OrdinalIgnoreCase))
            .Select(preset => PresetRow(preset, shared.Contains(FilterPresets.NameOf(preset))))];
        OptionsRow[] rows =
        [
            new(Words("menu_search"), () => Fitted(_presetSearch.ToUpperInvariant()), OnConfirm: AskPresetSearch),
            .. presets.Length > 0 ? presets : [new OptionsRow(Words("menu_none"), () => "")],
        ];
        return Page(FilterPage, rows, within: GraphicsPage, valuesFollowNames: true,
            opensAt: () => Math.Max(0, Array.FindIndex(rows, row => row.IsOn?.Invoke() == true))) with { Names = FilterNameX };
    }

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
        bool Chosen() => Session.Configuration.Get<DisplaySettings>().Filter == preset;
        string folder = FilterPresets.FolderOf(preset);
        string name = !nameShared || folder.Length == 0 ? FilterPresets.NameOf(preset) : $"{folder[(folder.LastIndexOf('/') + 1)..]}/{FilterPresets.NameOf(preset)}";
        return new(Fitted(name), () => Chosen() ? FilterStatus() : "", _ => Session.Configuration.Update<DisplaySettings>(group => group with { Filter = Chosen() ? null : preset }), IsOn: Chosen);
    }

    /// <summary>Whether the picture is drawn through the preset chosen: ON, or CAN'T USE when it cannot be.</summary>
    private string FilterStatus() => Words(Session.Service<ShownSettings>().Filter(Session) is not null ? "menu_on" : "menu_cant_use");

    /// <summary>As much of a name as fits on the Filter page.</summary>
    /// <param name="name">A preset's name, or what is searched for, cut at <see cref="FilterNameLetters"/> characters.</param>
    private static string Fitted(string name) => name.Length <= FilterNameLetters ? name : name[..FilterNameLetters];

    /// <summary>
    /// Asks for what the Filter page's list is narrowed to, typed in a strip at the screen's foot: the list narrows as it
    /// is typed; enter keeps it, cancel puts back what it was. While it is asked for, the menu takes no presses.
    /// </summary>
    private void AskPresetSearch()
    {
        string before = _presetSearch;
        var layer = _searchLayer = new ScreenLayer { Name = "Search", Layer = 40 };
        AddChild(layer);
        layer.AddChild(new Godot.ColorRect
        {
            Name = "Strip", Color = Godot.Colors.Black, Position = new Godot.Vector2(0, SearchY), Size = new Godot.Vector2(OptionsMenuLook.ScreenWidth, SearchHeight),
            MouseFilter = Godot.Control.MouseFilterEnum.Ignore,
        });
        Godot.LineEdit entry = OptionsMenuLook.Entry("Entry", OptionsMenuLook.NameX / 2, SearchY + 2, OptionsMenuLook.ScreenWidth - OptionsMenuLook.NameX);
        entry.Text = _presetSearch.ToUpperInvariant();
        entry.CaretColumn = entry.Text.Length;
        entry.TextChanged += typed => Narrow(typed);
        entry.TextSubmitted += typed =>
        {
            PutSearchAway();
            Narrow(typed);
        };
        entry.GuiInput += pressed =>
        {
            if (!pressed.IsActionPressed("ui_cancel"))
                return;
            PutSearchAway();
            Narrow(before);
        };
        layer.AddChild(entry);
        entry.GrabFocus();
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
        _searchLayer = null;
    }

    /// <summary>What the Mapping page binds buttons by; an error before the menu is shown.</summary>
    private CartridgeMapping Mapping() => _mapping ?? throw NotShown();

    /// <summary>
    /// TAS SYNC, ON or OFF: switched off at once; switched on only once the player has read on its own page what it does
    /// and why, and confirmed there (#4828). A player once switched it on unknowing and found AUTO RUN doing nothing (#4825).
    /// </summary>
    private OptionsRow TasSyncRow() => Make.Toggle("menu_tas_sync", () => Session.Configuration.Get<PlaySettings>().TasSync, on =>
    {
        if (!on)
        {
            Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
            return;
        }

        Book.Ask(Book.Named(TasSyncPage));
    });

    /// <summary>TAS SYNC confirmed: switched on, and back to its row.</summary>
    private void TurnTasSyncOn()
    {
        Session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
        ShownSettings.Apply(Session);
        Book.Back();
    }

    /// <summary>
    /// A row, named by the words named <paramref name="name"/>, for an option that changes play, which TAS SYNC sets aside (<see cref="CartridgePlay"/>): while play is held
    /// to the cartridge's it is held, and shows OFF, as it does nothing then whatever it is set to (#4825).
    /// </summary>
    /// <typeparam name="TGroup">The group of the configuration the option is kept in.</typeparam>
    /// <param name="name">What the game's text has the option's words under.</param>
    /// <param name="read">Whether the option is set on in a group, held or not.</param>
    /// <param name="written">The group with the option on or off, all else of it the same.</param>
    private OptionsRow PlayFlag<[DynamicallyAccessedMembers(ConfigurationBinder.Bindable)] TGroup>(string name, Func<TGroup, bool> read, Func<TGroup, bool, TGroup> written)
        where TGroup : class, new() =>
        Make.Toggle(name, () => CartridgePlay.Allows(Session, read(Session.Configuration.Get<TGroup>())), on => Session.Configuration.Update<TGroup>(group => written(group, on))) with { Locked = HeldToCartridge, HeldWhy = Make.WordsIfHad("menu_held_tas_sync") };

    /// <summary>The row, named by the words named <paramref name="name"/>, that steps through the control schemes for <paramref name="what"/>, showing the one played with, whose name is <paramref name="played"/>.</summary>
    /// <param name="name">What the game's text has the row's words under.</param>
    /// <param name="what">Whether they are the schemes of keys and controllers, or of the touch screen.</param>
    /// <param name="played">Asked for the scheme's name each time the row is shown.</param>
    private OptionsRow SchemeRow(string name, SchemeFor what, Func<string> played) =>
        new(Words(name), () => Session.Service<SamusSchemes>().For(Session, what).First(scheme => scheme.Name == played()).Words.ToUpperInvariant(),
            by => Session.Service<SamusSchemes>().Step(Session, what, by));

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
        int at = Session.Configuration.Get<PlaySettings>().EndingTime is { } minutes ? minutes / EndingStep + 1 : 0;
        at = (at + by + steps) % steps;
        Session.Configuration.Update<PlaySettings>(group => group with { EndingTime = at == 0 ? null : (at - 1) * EndingStep });
    }

    /// <summary>The book of pages; an error before the menu is shown.</summary>
    private OptionsBook Book => _book ?? throw NotShown();

    /// <summary>As a page is shown: a page of buttons begins taking them, a tab is remembered, and the row of tabs shows where the menu is.</summary>
    /// <param name="page">Its place among the pages, which were made again first: the Mapping page's rows go by the control style.</param>
    private void PageShown(int page)
    {
        if (Book.Pages[page].Rows.Any(each => each.Binds is not null))
            Mapping().BeginTaking();
        if (IsTab(page))
            LastTab.Value = page;
        _tabsLook?.ShowTabs(TabsShown(), lay: false);
    }

    /// <summary>The tab the CONFIGURATION page was last on in this game, kept in the box it gives; the first before it was ever on one.</summary>
    private System.Runtime.CompilerServices.StrongBox<int> LastTab => LastTabs.GetOrCreateValue(Session);

    /// <summary>Whether <paramref name="page"/> is one of the CONFIGURATION page's tabs, as a page of the pause screen.</summary>
    /// <param name="page">A place among the pages, the tabs being the first of them there.</param>
    private bool IsTab(int page) => Ring is not null && page < _tabCount;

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

    /// <summary>
    /// The row of tabs as it now stands, and the line at the foot saying what the buttons do, where the game's words
    /// have it: on the row, turning and going down to the settings; on a setting, changing it, choosing it and going
    /// back up to the row, or on a page a tab opens, back to it.
    /// </summary>
    private OptionsTabs TabsShown()
    {
        bool onRow = IsTab(Book.Page) && _onTabs;
        string[] hint = onRow ? ["menu_hint_tab", "menu_hint_settings"] : ["menu_hint_change", "menu_hint_choose", IsTab(Book.Page) ? "menu_hint_tabs" : "menu_back"];
        // The buttons are named as on the cartridge's controller, as the touch controls and the messages name them:
        // confirm is A's and cancel B's, whatever key or controller button the player has them on.
        string[] buttons = ["", "A", "B"];
        return new OptionsTabs(_tabNames, Words("menu_quit_to_title"), TabOf(Book.Page), _quitChosen, onRow, IsTab(Book.Page),
            hint.All(Session.Text.Has) ? [.. hint.Select((name, part) => (buttons[part], Words(name)))] : null);
    }

    /// <summary>Shows the row of tabs again, the page laid out again with it.</summary>
    private void ShowTabs() => (_tabsLook ?? throw NotShown()).ShowTabs(TabsShown());

    /// <summary>Turns to the tab <paramref name="tab"/>, the cursor on the row of tabs.</summary>
    /// <param name="tab">Which tab, the first being 0; not QUIT TO TITLE.</param>
    private void TurnToTab(int tab)
    {
        (_quitChosen, _onTabs) = (false, true);
        Book.Show(tab);
    }

    /// <summary>
    /// The CONFIGURATION page's row of tabs, as a page of the pause screen: a press on a tab turns to it, and on QUIT TO
    /// TITLE quits. On the row, left and right turn from tab to tab, the page showing each, and on to QUIT TO TITLE at
    /// the row's end; down or confirm go down to the settings, or on QUIT TO TITLE quit; and cancel does nothing, as it
    /// leaves no menu while the game is paused (#4752). On a setting, cancel and up from the first go back up to the row.
    /// What it does not take (null) the page takes as any other.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    private GameMode? StepTabs(GameInput input)
    {
        PauseOptionsLook look = _tabsLook ?? throw NotShown();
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
            Sound(menu => menu.MoveSound);
            _onTabs = true;
            ShowTabs();
            return this;
        }

        int stop = _quitChosen ? _tabCount : Book.Page;
        int by = input.WasAsked(GameAction.MenuRight) ? 1 : input.WasAsked(GameAction.MenuLeft) ? -1 : 0;
        if (by != 0)
        {
            int to = Math.Clamp(stop + by, 0, _tabCount);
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
        // While the Filter page's search is typed, every press is the typing's (#4927).
        if (_searchLayer is not null)
            return this;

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
            if (input.WasPressed(GameAction.Pause))
                _binding = null;
            else if (mapping.Pressed(input) is { } pressed && mapping.Bind(binding, pressed))
            {
                _binding = null;
                _givenAsBound = [.. Session.Schemes.InputsGivenBy(new HashSet<string> { pressed }).Select(given => new GameAction(given))];
                Sound(menu => menu.SelectSound);
            }

            look.ShowValues();
            return this;
        }

        if (!Book.Pages[Book.Page].OnlyTells && LeftBy(input) is { } left)
            return left;

        switch (Book.Step(input))
        {
            case OptionsBook.Asked.Binds:
                _binding = Book.Chosen.Binds;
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

    /// <summary>
    /// What the menu hands over to as <paramref name="input"/> leaves the page shown, by Start, by the buttons of the screen
    /// it is a page of, or by cancel: itself where it goes on, a page back or fading out; none for a press that leaves nothing.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    private GameMode? LeftBy(GameInput input)
    {
        // Laid over a screen it is a page of, Start fades it out and goes on to play, not back to that screen (#4571).
        if (_over is IPageRing leaving && (input.WasPressed(GameAction.Pause) || leaving.LeavesFromOptions(input)))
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
        if (!AtHomeScreen && Ring is null && (input.WasPressed(GameAction.Pause) || Actions.AsksOtherInMenu(input)))
            return Leave();

        // Laid over a screen it is a page of, that screen's own buttons turn from it to its other pages.
        if (Ring is { } ring && ring.TurnsFromOptions(input) is { } forward)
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
        if (input.AsksBack && (!IsFirst(Book.Page) || Ring is null))
        {
            Sound(menu => menu.SelectSound);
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
        TesterAssists assists = Session.Service<TesterAssists>();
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
