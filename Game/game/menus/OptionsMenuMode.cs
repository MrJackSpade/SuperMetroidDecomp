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
/// screen and over the paused game, and what is set is the same either way: one set of settings shared by every game
/// (<see cref="IConfiguration"/>, #4647), kept with the options as the menu is left. Up and down move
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
/// Nothing of it is the cartridge's. In the menus' modern look it is <see cref="ModernSettingsMode"/>, which arranges the
/// same settings its own way.
/// </summary>
public partial class OptionsMenuMode : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<TesterAssists>, Engine.Core.ITakes<SamusSchemes>, Engine.Core.ITakes<ShownSettings>, Engine.Core.ITakes<HudStyles>, Engine.Core.ITakes<ReleaseCheck>, Engine.Core.ITakes<MenusCarried>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private protected HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

    /// <summary>The session's check for a newer release, handed as this is made.</summary>
    private protected ReleaseCheck _release = null!;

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

    /// <summary>The first page as a page of the pause screen, which holds every setting.</summary>
    private protected const string ConfigurationPage = "menu_configuration";

    /// <summary>The tester's debug page, which is shown alone or not at all.</summary>
    private protected const string DebugPage = "menu_debug";

    /// <summary>The pages of the kinds of setting, and the pages they open.</summary>
    private protected const string GraphicsPage = "menu_graphics", ControlsPage = "menu_controls", GameplayPage = "menu_gameplay",
        AudioPage = "menu_audio", TextPage = "menu_text", MappingPage = "menu_mapping", AdvancedPage = "menu_advanced",
        FilterPage = "menu_filter", TouchMappingPage = "menu_touch_mapping",
        PacePage = "menu_pace", SoundTextPage = "menu_audio_text", PresetsPage = "menu_presets", FindPage = "menu_find", ResetAllPage = "menu_reset_all",
        GamepadPage = "menu_gamepad", TouchPage = "menu_touch", LightingPage = "menu_lighting", DisplayPage = "menu_display",
        HudPage = "menu_hud";

    /// <summary>The page TAS SYNC asks on before it is switched on (#4828), headed as the row is.</summary>
    private protected const string TasSyncPage = "menu_tas_sync";

    /// <summary>The page RESTART tells on that the game is about to start again, so that it is not taken for a fault (#4898), headed as the row is.</summary>
    private protected const string RestartPage = "menu_restart";

    /// <summary>The page of the folder the saves, the mods and the options are kept in, on Android (#5091), and the one its row tells on that the game starts again to ask for another.</summary>
    private protected const string FolderPage = "menu_folder", FolderRestartPage = "menu_folder_choose";

    /// <summary>
    /// The pages a kind opens that are groups of its tab as a page of the pause screen, under their headings, rather than
    /// pages of their own: the lighting's, the HUD's and the display's, under GRAPHICS, and the gamepad's, under CONTROLS.
    /// The filter's is a page of its own, as it lists every preset the mods give.
    /// </summary>
    private static readonly string[] GroupedPages = [LightingPage, HudPage, DisplayPage, GamepadPage];

    /// <summary>
    /// Where its pages' lists stand their settings across, where the Filter page stands its names and its search, and the
    /// ending's time's steps, as the data has them (<see cref="OptionsMenuPagesData"/>, of
    /// <see cref="OptionsPieces.DataFile"/>); null until the menu is shown.
    /// </summary>
    private OptionsMenuPagesData? _placed;

    /// <inheritdoc cref="_placed"/>
    private OptionsMenuPagesData Placed => _placed ?? throw NotShown();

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
    private protected Func<GameMode?>? _afterFade;

    /// <summary>Which way the options are turned from on the next update, once the button pressed has been seen lit.</summary>
    private bool? _turning;

    /// <summary>Whether the options are fading out for play, which the screen they are a page of goes into its blocks with.</summary>
    private bool _leavingForPlay;

    /// <summary>
    /// As a page of the pause screen, how many of the pages, from the first, are the CONFIGURATION page's tabs, a kind of
    /// setting each; their headings, which the row of tabs shows; whether the cursor is on that row, rather than on a
    /// setting; and whether it is on QUIT TO TITLE, at the row's end, rather than on the tab shown.
    /// </summary>
    private protected int _tabCount;

    /// <summary>The names of the tabs, in order, as the row of them shows them; none elsewhere than on the pause screen.</summary>
    private protected IReadOnlyList<string> _tabNames = [];

    /// <summary>Whether the cursor is on the row of tabs, rather than on a setting.</summary>
    private protected bool _onTabs;

    /// <summary>Whether it is on QUIT TO TITLE, at the end of that row, rather than on the tab shown.</summary>
    private protected bool _quitChosen;

    /// <summary>The look as a page of the pause screen, which shows the row of tabs; null elsewhere.</summary>
    private ITabbedOptionsLook? _tabsLook;

    /// <summary>The page TAS SYNC was asked for on, by its name, which its own page goes back to: the tab it is on, or the one that finds settings.</summary>
    private string _tasSyncFrom = GameplayPage;

    /// <summary>The button mapping the Mapping page binds by, made as the menu is come to.</summary>
    private CartridgeMapping? _mapping;


    /// <summary>The binding of a button on the Mapping page: the row that waits for one, and what the one last given still gives.</summary>
    private protected readonly ButtonBinding _binding = new();

    /// <summary>The layout being made for a controller from the Advanced page; null while none is.</summary>
    private protected ControllerSetup? _setup;

    /// <summary>The screen the row just confirmed opens, laid over the menu, which hands back to it; null for a row that opens none.</summary>
    private GameMode? _opening;


    /// <summary>The menu as it is come to one way or another: <see cref="AtHome"/>, <see cref="Over"/> or <see cref="DebugOver"/>.</summary>
    /// <param name="over">The mode of the game being played it lies over; null at home.</param>
    /// <param name="room">The name of the room being played, for the debug page; empty for none.</param>
    /// <param name="debugOnly">Whether it is the debug page alone.</param>
    private protected OptionsMenuMode(GameMode? over, string room, bool debugOnly = false)
    {
        _debugOnly = debugOnly;
        _over = over;
        _room = room;
    }

    /// <summary>
    /// The menu come to from the home screen, going back to the home screen, as the menus of <paramref name="session"/> are drawn.
    /// </summary>
    /// <param name="session">The game.</param>
    public static OptionsMenuMode AtHome(GameSession session) => MainMenu.Drawn(session) ? new ModernSettingsMode(null, "") : new OptionsMenuMode(over: null, room: "");

    /// <summary>
    /// The menu laid over <paramref name="over"/>, the screen of the game being played that it is a page of, which it hands
    /// back to. The debug page names under its heading the room being played, by the scene it is made from
    /// (<paramref name="roomScene"/>), so that a tester can report where; a room made from no scene is not named.
    /// </summary>
    /// <typeparam name="TScreen">A mode that is a ring of pages, as the pause screen is.</typeparam>
    /// <param name="session">The game, whose menus are drawn one way or the other.</param>
    /// <param name="over">The screen, kept beneath the menu; the pause screen has the menu as one of its pages.</param>
    /// <param name="roomScene">The path of the room's scene; empty for a room made from none.</param>
    public static OptionsMenuMode Over<TScreen>(GameSession session, TScreen over, string roomScene)
        where TScreen : GameMode, IPageRing
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(roomScene);
        return MainMenu.Drawn(session) ? new ModernSettingsMode(over, RoomName(roomScene)) : new OptionsMenuMode(over, RoomName(roomScene));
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
    private protected IPageRing? Ring => _debugOnly ? null : _over as IPageRing;

    /// <summary>What it is laid over: over play, the game; at home, nothing.</summary>
    public override GameMode? Keeps => _over;

    /// <summary>Whether it was come to from the home screen, and not over a game being played.</summary>
    private protected bool AtHomeScreen => _over is null;

    /// <summary>Whether it is the CONFIGURATION page, with its row of tabs: at home and as a page of the pause screen, but not the debug page alone.</summary>
    private bool Tabbed => !_debugOnly;

    /// <summary>The game's words named <paramref name="name"/>, in the language set.</summary>
    /// <param name="name">What the game's text has them under; words it has not are an error.</param>
    private protected string Words(string name) => Session.Text.Get(name);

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
    private protected OptionsPage Page(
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

    /// <summary>Makes the menu's rows, the ones every game has among them.</summary>
    private protected OptionRows Make => _make ??= new OptionRows(Session);

    /// <summary>What <see cref="Make"/> gives, made once the menu has its game.</summary>
    private OptionRows? _make;

    /// <summary>The pages grouped in a tab now.</summary>
    private protected virtual string[] GroupedNow => GroupedPages;

    /// <summary>Whether the row of tabs has no QUIT TO TITLE at its end: at home.</summary>
    private protected virtual bool TabsAlone => AtHomeScreen;

    /// <summary>Makes what draws the pages, at <paramref name="depth"/>: as a page of the pause screen where the menu has tabs, else as a list.</summary>
    private protected virtual IOptionsLook LayLook(int depth) => Tabbed
        ? new PauseOptionsLook(this, Session, Ring?.OptionsDress ?? PauseScreen.OptionsDressOf(Session.Content), Ring is { } ring ? ring.OptionsBar : null, depth)
        : new ListedOptionsLook(this, Session, _data ?? throw NotShown(), depth);

    /// <summary>Which way a press at <paramref name="at"/>, a pixel of the display, steps the setting it is on; none where the look has no such marks.</summary>
    private protected virtual int? StepAt(Godot.Vector2I at) => null;

    /// <summary>
    /// Brings the menu up. At home it fades in and out as the options do. As a page of a screen it is turned to and from as
    /// that screen's pages are, brightening from the black of the turn, and fades out over itself as Start leaves it for
    /// play (#4571). The tester's debug page shows at once.
    /// </summary>
    private protected virtual void ComeUp()
    {
        OptionsMenuData data = _data ?? throw NotShown();
        if (AtHomeScreen)
            Fade(toBlack: false, data.FadeLevels, data.FadeLevels);
        else if (Ring is { Slides: false } turned)
            Fade(toBlack: false, turned.PageFade.Levels, turned.PageFade.InUpdates);
    }

    /// <summary>The pages the look has beside the tabs and what they open, <paramref name="pages"/>.</summary>
    private protected virtual IEnumerable<OptionsPage> PagesBesideTabs(OptionsPage[] pages) => [];

    /// <summary>The rows of the tab <paramref name="tab"/> that are mods' options.</summary>
    private protected virtual IEnumerable<OptionsRow> ModRows(string tab) => [];

    /// <summary>The words the row of the HUD's style is named by.</summary>
    private protected virtual string HudStyleWords => "menu_style";

    /// <summary>The page the display's is opened from; none where it is a tab of its own.</summary>
    private protected virtual string? DisplayWithin => GraphicsPage;

    /// <summary>The words of the row that begins a controller's layout, and of what its page says until it is chosen, which is the owner's (#4753).</summary>
    private protected virtual (string Row, string About) SetupWords => ("menu_continue", "menu_advanced_notice");

    /// <summary>The sound's settings and the words', each on a page of its own.</summary>
    private protected virtual OptionsPage[] SoundAndText(OptionsRow[] sound, OptionsRow[] text) => [Page(AudioPage, sound), Page(TextPage, text, values: Placed.WideValueX)];

    /// <summary>The presets' pages (<see cref="SettingPreset"/>); none where the look has none.</summary>
    private protected virtual OptionsPage[] PresetPages() => [];

    /// <summary>The row of how wide the diagonals of a stick are.</summary>
    private protected virtual OptionsRow DiagonalRow() => Make.Of("Gamepad:Diagonal");

    /// <summary>The window's size, <paramref name="lines"/>, as its row shows it.</summary>
    private protected virtual string ResolutionWords(string lines) => lines;

    /// <summary>The Mapping page's rows as the look groups them.</summary>
    private protected virtual IEnumerable<OptionsRow> InMappingGroups(IEnumerable<OptionsRow> rows) => rows;

    /// <summary>Whether the page <paramref name="page"/> is left by what stands over its rows, and so has no row to leave by.</summary>
    private protected virtual bool LeavesByItsTop(int page) => false;

    /// <summary>
    /// The corner's buttons as the cursor now stands, B BACK rightmost: on the row of tabs, A OPEN, or A CHOOSE on QUIT TO
    /// TITLE, and B BACK at home only, as cancel there leaves nothing in game (#4752); on a setting, B BACK and what the
    /// row takes: A OPEN on one that opens a page, A CHOOSE on one confirm does something on, ◀▶ CHANGE on one that
    /// changes, nothing more on one held, one that only reports or the row a page is left by. While a button is
    /// being bound every other press is the binding's, and the corner has none.
    /// </summary>
    private protected virtual CornerButtons.Button[] CornerShown()
    {
        if (_binding.Waits)
            return [];
        var back = new CornerButtons.Button(Data.Controls.B, "menu_back");
        if (IsTab(Book.Page) && _onTabs)
        {
            var onRow = new CornerButtons.Button(Data.Controls.A, _quitChosen ? "menu_hint_choose" : "mods_open");
            return TabsAlone ? [back, onRow] : [onRow];
        }

        OptionsRow[] shown = Book.Rows;
        OptionsRow? row = Book.Row < shown.Length ? shown[Book.Row] : null;
        CornerButtons.Button? takes = row is null || row.Reports || row.Leaves || row.Locked?.Invoke() == true ? null
            : row.Opens is not null ? new(Data.Controls.A, "mods_open")
            : row.Binds is not null || row.OnConfirm is not null ? new(Data.Controls.A, "menu_hint_choose")
            : row.Changes is not null ? new(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name)
            : null;
        return [back, .. takes is { } button ? [button] : Array.Empty<CornerButtons.Button>()];
    }

    /// <summary>What the corner says beside its buttons; none.</summary>
    private protected virtual CornerButtons.Notice? CornerNotice() => null;

    /// <summary>Gives <paramref name="input"/> the button <paramref name="pressed"/> (<see cref="ButtonMapping.Bind"/>); whether it was given.</summary>
    private protected virtual bool BindTelling(ButtonMapping mapping, string input, string pressed) => mapping.Bind(input, pressed);

    /// <summary>A row of the Mapping page begins waiting for its button.</summary>
    private protected virtual void BeginsBinding()
    {
    }

    /// <summary>Whether something of the look's own has the corner's buttons, which the menu then leaves alone.</summary>
    private protected virtual bool CornerIsHeld => false;

    /// <summary>Plays one update of what the look alone has before the menu takes its input; what the update gives, or null for the menu to go on.</summary>
    private protected virtual GameMode? StepLook(GameInput input) => null;

    /// <summary>Whether <paramref name="input"/> stops a row of the Mapping page waiting by a button of the look's own.</summary>
    private protected virtual bool StopsBindingBy(GameInput input) => false;

    /// <summary>Takes what the look alone has of the page shown; whether the update is spent.</summary>
    private protected virtual bool StepOwn(GameInput input) => false;

    /// <summary>The sound of the cursor going up to the row of tabs, by cancel where <paramref name="back"/>.</summary>
    private protected virtual string ToTabsSound(bool back) => (_data ?? throw NotShown()).MoveSound;

    /// <summary>What the menu hands over to as <paramref name="input"/> leaves the page shown as the look alone has it; none for the menu's own ways.</summary>
    private protected virtual GameMode? LeftOwnWay(GameInput input) => null;

    /// <summary>Whether the menu, laid over a screen, is one of its pages, turned to and from as they are.</summary>
    private protected virtual bool IsPageOfScreen => true;

    /// <summary>The sound of cancel going back a page, or leaving.</summary>
    private protected virtual string BackSound => (_data ?? throw NotShown()).SelectSound;

    /// <summary>
    /// Keeps what was set and leaves: over play, gives the full inventory if it was switched on here and hands back to
    /// what the menu was laid over, as a page of it turned back to the page beneath; at home, fades out to the home
    /// screen.
    /// </summary>
    private protected virtual GameMode Leave()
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

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _placed = Session.Content.Data<MenuRowsData>(OptionsPieces.DataFile).OptionsMenu;
        _mapping = new CartridgeMapping(Session, () => Session.Schemes.Play, keepsMenuDirections: false);
        _grantedAtEntry = _assists.Settings.GrantsAllEquipment;

        // Over the pause screen and its fade, and covering both; at home, a screen of its own.
        _look = LayLook(AtHomeScreen ? 10 : 30);
        _tabsLook = _look as ITabbedOptionsLook;
        // The picture of the game is drawn as the looks are set from the first.
        ShownSettings.Apply(Session);
        _book = new OptionsBook(_look, Pages)
        {
            LeaveWords = LeaveWords,
            IsFirst = IsFirst,
            // Laid over the pause screen a row that only reports shows as such, and the cursor passes it.
            PassesReports = _tabsLook is not null,
            // At home, pause confirms, as on the cartridge's menus.
            PauseConfirms = AtHomeScreen,
            StepAt = StepAt,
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

        _fade = new ScreenFade { Name = "Fade", Layer = AtHomeScreen ? 20 : 31 };
        AddChild(_fade);
        ComeUp();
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
    /// tab for each kind, with the pages it opens. A page with no rows is left out.
    /// </summary>
    private OptionsPage[] Pages()
    {
        OptionsPage[] made = [.. MakePages().Where(page => page.Rows.Length > 0)];
        if (_debugOnly)
            return [made.Single(page => page.Name == DebugPage), made.Single(page => page.Name == ConfigurationPage)];

        OptionsPage[] kinds = [.. made.Where(page => page.Within is null && page.Name != DebugPage)];
        OptionsPage[] under = [.. made.Where(page => page.Within is not null)];

        // Each kind is a tab of the CONFIGURATION page, in the order of the kinds, and QUIT TO TITLE is at the end
        // of the row of tabs in game. A page grouped in a tab is gone back from to
        // the tab; one a page of those opens, as TOUCH opens TOUCH MAPPING, still goes back to that page (#4863).
        // A tab left with no rows, every page it groups having none, is left out as any page with none is.
        (OptionsPage Kind, OptionsPage Tab)[] kept = [.. kinds.Select(kind => (Kind: kind, Tab: Tab(kind, under))).Where(each => each.Tab.Rows.Length > 0)];
        OptionsPage[] tabs = [.. kept.Select(each => each.Tab)];
        (_tabCount, _tabNames) = (tabs.Length, [.. kept.Select(each => each.Kind.Heading)]);
        OptionsPage[] all = [.. tabs, .. under.Where(page => !GroupedNow.Contains(page.Name)).Select(page =>
            page.Within is { } within && GroupedNow.Contains(within) ? page with { Within = under.Single(each => each.Name == within).Within } : page)];
        return [.. all, .. PagesBesideTabs(all)];
    }


    /// <summary>
    /// The pages of settings, each with its rows: graphics, controls, gameplay, audio, text and debug, and the Mapping
    /// page under controls and the Filter page under graphics.
    /// </summary>
    private OptionsPage[] MakePages()
    {
        AssistSettings assists = _assists.Settings;
        return
        [
            Page(GraphicsPage, GraphicsRows()),
            Page(LightingPage, InRoom(LightingRows()), within: GraphicsPage),
            Page(HudPage, HudRows(), within: GraphicsPage),
            // The window's and the renderer's settings, where they can be set, then the filter laid over the picture.
            Page(DisplayPage,
            [
                .. WindowRows(), .. RendererRows(),
                new(Words(FilterPage), () => Make.OnOff(Filter is not null), Opens: FilterPage),
            ], within: DisplayWithin,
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
            ], values: Placed.ControlsValueX),
            Page(GameplayPage, GameplayRows(), values: Placed.WideValueX),
            Page(PacePage, PaceRows()),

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
            ], within: ControlsPage, values: Placed.ControlsValueX),
            .. TouchPages(),
            Page(MappingPage,
            [
                .. InMappingGroups(Mapping().Rows.Select(row => new OptionsRow(row.Words, () => _binding.Input == row.Input ? Waiting : Mapping().ButtonOf(row.Input), Binds: row.Input))),
                new(Words("menu_reset_to_default"), () => "", OnConfirm: () => Mapping().Reset()),
            ], within: ControlsPage, values: Placed.MappingValueX),

            // What the classic Advanced page says until CONTINUE is chosen is the owner's (#4753).
            Page(AdvancedPage,
            [
                new(Words(SetupWords.Row), () => "", OnConfirm: BeginSetup),
            ], within: GamepadPage, notice: _setup?.Saying(Session.Text) ?? Words(SetupWords.About), leftBy: Words("menu_exit")),
            FilterPageOf(),
        ];
    }


    /// <summary>What the Mapping page binds buttons by; an error before the menu is shown.</summary>
    private CartridgeMapping Mapping() => _mapping ?? throw NotShown();

    /// <summary>Whether play is held to the cartridge's now, TAS SYNC setting aside the options that change it.</summary>
    private bool HeldToCartridge() => CartridgePlay.Holds(Session);

    /// <summary>The controller the player holds (<see cref="Controllers.Held"/>); none with none connected.</summary>
    private static int? HeldController() => Controllers.Held;

    /// <summary>The book of pages; an error before the menu is shown.</summary>
    private protected OptionsBook Book => _book ?? throw NotShown();

    /// <summary>
    /// What the row the page <paramref name="page"/> is left by is called, or null for a page with none: every page has one
    /// but a tab, which leaves by the end of the row of tabs, and the pause screen's bar in game, instead (#4464); BACK on
    /// the pages opened from another and on the debug page shown alone. The modern look has the page it was opened from
    /// over its rows, which is pressed to go back.
    /// </summary>
    /// <param name="page">Its place among the pages.</param>
    private string? LeaveWords(int page) => IsTab(page) || LeavesByItsTop(page) ? null : Words("menu_back");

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

    /// <summary>What leaves a row of the Mapping page with the button it had, while it waits for a new one.</summary>
    private protected static CornerButtons.Button StopsBinding { get; } = new(GameAction.Pause.Name, "mods_cancel");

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
    private protected void SlideTo(OptionsRow row, Action<int> changes, float level)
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
        if (!CornerIsHeld)
            _tabsLook?.Corner.Show(CornerShown(), CornerNotice());
        if (StepLook(input) is { } taken)
            return taken;

        input = WithCornerTaps(input);
        if (StepTurn() is { } turned)
            return turned;

        if (StepFade() is { } faded)
            return faded;

        if (StepTyping(input))
            return this;

        if (StepSetup())
            return this;

        // A Mapping row confirmed takes the next button pressed, the menus' directions too, which can be given to
        // actions of play (#4747); Start stops it waiting.
        CartridgeMapping mapping = Mapping();
        mapping.NoteDevice(input);
        input = _binding.WithoutGiven(input);
        if (StepBinding(input, mapping, look))
            return this;

        if (StepOwn(input))
            return this;

        if (!Book.Pages[Book.Page].OnlyTells && LeftBy(input) is { } left)
            return left;

        return StepBook(input, mapping, look);
    }

    /// <summary>
    /// Turns from the options to another page of the screen it is a page of, the update after the button that asked for it;
    /// none while no turn waits.
    /// </summary>
    private GameMode? StepTurn()
    {
        if (_turning is { } turning && Ring is { } turnedFrom)
        {
            _turning = null;
            return TurnAway(turnedFrom, turning);
        }

        return null;
    }

    /// <summary>
    /// Steps the fade while it runs, which takes the whole update: the menu itself until it is done, then what comes after
    /// it; none while nothing fades.
    /// </summary>
    private GameMode? StepFade()
    {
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

        return null;
    }

    /// <summary>
    /// While the Filter page's search is typed, every key is the typing's (#4927), and the rest of the input only puts the
    /// typing away or brings back the keyboard. Whether it took the update.
    /// </summary>
    /// <param name="input">The update's input.</param>
    private bool StepTyping(GameInput input)
    {
        if (_searchTyping is { } typing)
        {
            typing.Step(input);
            return true;
        }

        return false;
    }

    /// <summary>
    /// A layout being made for a controller takes every update until it is made, and every press is the controller's
    /// (#4753); the page says what it asks for as it goes on. Whether it took the update.
    /// </summary>
    private bool StepSetup()
    {
        if (_setup is { } setup)
        {
            if (setup.Step())
            {
                if (setup.IsDone)
                    _setup = null;
                Book.Show(Book.Page, Book.Row);
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// A row of the Mapping page that waits for a button takes the one pressed, or stops waiting. Whether a row waited,
    /// which takes the update.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    /// <param name="mapping">What the Mapping page binds buttons by.</param>
    /// <param name="look">The menu's look.</param>
    private bool StepBinding(GameInput input, CartridgeMapping mapping, IOptionsLook look)
    {
        if (_binding.Input is { } binding)
        {
            if (input.WasPressed(GameAction.Pause) || StopsBindingBy(input))
                _binding.Stop();
            else if (mapping.Pressed(input) is { } pressed && BindTelling(mapping, binding, pressed))
            {
                _binding.Gave(Session.Schemes.InputsGivenBy(new HashSet<string> { pressed }));
                Sound(menu => menu.SelectSound);
            }

            look.ShowValues();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Steps the page shown, and does what its row asked: a row of the Mapping page begins waiting for a button, the row a
    /// page is left by leaves it, and a row that acted hands over to what it opened.
    /// </summary>
    /// <param name="input">The update's input, less what a button just bound still gives.</param>
    /// <param name="mapping">What the Mapping page binds buttons by.</param>
    /// <param name="look">The menu's look.</param>
    private GameMode StepBook(GameInput input, CartridgeMapping mapping, IOptionsLook look)
    {
        switch (Book.Step(input))
        {
            case OptionsBook.Asked.Binds:
                _binding.Begin(Book.Chosen.Binds);
                BeginsBinding();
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
        if (LeftOwnWay(input) is { } own)
            return own;

        // Laid over a screen it is a page of, Start fades it out and goes on to play, not back to that screen (#4571).
        if (IsPageOfScreen && _over is IPageRing leaving && (input.WasPressed(GameAction.Pause) || leaving.LeavesFromOptions(input)))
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
        // to the map, and with item select mapped to the confirm button, confirming a row did too. The debug page alone
        // is left by it, and by Start.
        if (_debugOnly && (input.WasPressed(GameAction.Pause) || Actions.AsksInMenu(input, Actions.MenuOther)))
            return Leave();

        // Laid over a screen it is a page of, that screen's own buttons turn from it to its other pages.
        if (IsPageOfScreen && Ring is { } ring && ring.TurnsFromOptions(input) is { } forward)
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
        if (input.AsksBack && (!IsFirst(Book.Page) || Ring is null || !IsPageOfScreen))
        {
            Sound(_ => BackSound);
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
    private protected void Keep()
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
    private protected void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    /// <summary>The error of using the menu before it has been entered.</summary>
    private protected static InvalidOperationException NotShown() => new("The options menu has not been shown.");
}
