using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Game.Filters;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The Godot game's own options menu: a page for each kind of setting (graphics, controls, gameplay, audio, language),
/// listed on its first page, each a row for each setting with what it is now set to. The tester's debug settings are a
/// page of their own, listed nowhere: item select on the pause screen opens it alone (<see cref="DebugOver"/>, #4572). It is
/// come to from the home screen, where what is set is the home layer of the settings that every new game starts from,
/// and over the paused game, where what is set is that game's own layer, which overrides the home layer for it alone
/// and is kept with its save as the menu is left, so that going back to the save keeps it (<see cref="LayeredSettings"/>, #4506). Up and down move between the rows; left, right and
/// confirm change a setting, confirm opens a page; cancel goes back a page, and from the first leaves, as confirm does
/// on its last row. Over the paused game, pause and item select leave at once. It is drawn in the look of the game's own
/// menus (<see cref="OptionsMenuLook"/>), with the options' sounds. At home it keeps a picture of the game beneath it
/// (<see cref="GraphicsPreview"/>), which the Graphics page shows over the whole display, its rows on a shade left of it,
/// playing and changing as they change (#4293, #4453), with blasts going off while 3D EFFECTS is chosen (#4452).
/// Nothing of it is the cartridge's.
/// </summary>
public partial class OptionsMenuMode : GameMode
{
    /// <summary>
    /// One row: its name, what it now shows, what a step one way or the other does to it, whether it is held as it is
    /// for now, the page it opens by its heading, what confirming it does alone, the action whose button it takes, on the
    /// Mapping page, whether it is a sub-item of the row above it, in the small lettering (#4449), and whether the
    /// picture of the game shows blasts going off while it is chosen (#4452).
    /// </summary>
    private sealed record Row(
        string Name, Func<string> Shows, Action<int>? Changes = null, Func<bool>? Locked = null, string? Opens = null,
        Action? OnConfirm = null, GameAction? Binds = null, bool Sub = false, bool Blasts = false);

    /// <summary>
    /// One page: its heading, its rows, the page it is opened from if not the first, where its settings stand across,
    /// and whether it shows the picture of the game beneath its rows where there is one.
    /// </summary>
    private sealed record Page(string Heading, Row[] Rows, string? Within = null, int Values = ValueX, bool Previews = false);

    /// <summary>Where the line naming the room stands on the debug page: between the heading and the rows, centred on the standard screen.</summary>
    private const int RoomY = 31;

    /// <summary>
    /// The warning at the foot of the first page at home (#4646): what is set there is the home layer, which every new
    /// game starts from; and where it stands, beneath the rows.
    /// </summary>
    private const string HomeWarning = "DEFAULTS FOR ALL NEW SAVE FILES";

    /// <summary>The first page's row over play that leaves the game for the title.</summary>
    private const string QuitToTitle = "QUIT TO TITLE";

    private const int HomeWarningY = 200;

    /// <summary>Where the settings of a page's rows stand across.</summary>
    private const int ValueX = 184;

    /// <summary>Where the Mapping page's buttons stand across, clear of its longest row.</summary>
    private const int MappingValueX = 200;

    /// <summary>Where the settings of a page with long names and short settings stand across, clear of its longest row.</summary>
    private const int WideValueX = 216;

    /// <summary>Where the Filter page's settings stand across, clear of its longest row, and how many letters of them fit on the screen.</summary>
    private const int FilterValueX = 112, FilterValueLetters = 17;

    /// <summary>
    /// A page that shows the picture of the game: where its heading and names stand across, where its settings do,
    /// and the line the shade its rows stand on reaches to, clear of its longest name and setting.
    /// </summary>
    private const int PreviewNameX = 24, PreviewValueX = 136, PreviewEdge = 168;

    /// <summary>How many minutes one step of the ending's time is, and the most it can be set to.</summary>
    private const int EndingStep = 60, EndingMost = 99 * 60;

    private readonly GameMode? _over;
    private readonly GraphicsPreview? _preview;
    private readonly string _room;
    private Dictionary<string, string> _writes = [];
    private readonly List<Node> _lines = [];
    private MenuRows? _rows;
    private Page[] _pages = [];
    private DataNode? _data;
    private CinematicSprite? _cursor;
    private ScreenLayer? _layer;
    private Node2D? _backing;
    private ScreenFade? _fade;
    private Func<GameMode?>? _afterFade;

    /// <summary>The page shown: none for the first page, which lists the others.</summary>
    private int? _page;
    private int _row;

    /// <summary>The button mapping the Mapping page binds by, made as the menu is come to.</summary>
    private ButtonMapping? _mapping;

    /// <summary>The folder of presets the Filter page shows, "" for the filters folder itself; null until it is first shown.</summary>
    private string? _filterFolder;
    private bool _grantedAtEntry;

    /// <summary>Whether a setting of the window was changed, which over play keeps the options as they are at home.</summary>
    private bool _windowChanged;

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
    public static OptionsMenuMode DebugOver(GameMode over, string roomScene)
    {
        ArgumentNullException.ThrowIfNull(over);
        ArgumentNullException.ThrowIfNull(roomScene);
        return new OptionsMenuMode(over, preview: null, RoomName(roomScene), debugOnly: true);
    }

    /// <summary>The room a scene makes, named as the debug page names it.</summary>
    private static string RoomName(string roomScene) => System.IO.Path.GetFileNameWithoutExtension(roomScene).Replace('_', ' ');

    /// <summary>The heading of the tester's debug page, which is shown alone or not at all.</summary>
    private const string DebugPage = "DEBUG";

    /// <summary>Whether it is the tester's debug page alone, opened by item select on the pause screen (#4572).</summary>
    private readonly bool _debugOnly;

    /// <summary>
    /// The screen it is a page of, whose bar it shows and whose buttons turn from it to that screen's other pages: the
    /// pause screen it is laid over, but not for the debug page, which is no page of it.
    /// </summary>
    private IPageRing? Ring => _debugOnly ? null : _over as IPageRing;

    /// <summary>Whether the page shown goes back to no other: the first page, or the debug page shown alone.</summary>
    private bool GoesBackToNone => _page is null || _debugOnly;

    /// <summary>What it is laid over: over play, the game; at home, the picture of the game.</summary>
    public override GameMode? Keeps => _over ?? _preview;

    private bool AtHomeScreen => _over is null;

    /// <summary>Whether the page shown shows the picture of the game: one that does, where there is a picture.</summary>
    private bool Previews => _page is { } shown && _pages[shown].Previews && _preview is not null;

    /// <inheritdoc/>
    protected override void Enter()
    {
        _data = Session.Content.ReadData(OptionsMenuLook.DataFile);
        _writes = AtHomeScreen ? Session.Options.Settings : Session.GameLayer;
        _mapping = new ButtonMapping(Session);
        _grantedAtEntry = TesterAssists.Of(Session).Settings.GrantsAllEquipment;
        _pages = Pages();

        // Over the pause screen and its fade, and covering both; at home, a screen of its own.
        (_layer, _cursor, _backing) = OptionsMenuLook.Lay(this, Session, _data, depth: AtHomeScreen ? 10 : 30);

        // The picture of the game is drawn as the looks are set from the first.
        ShownSettings.ShowLooks(Session);
        ShowPage(_debugOnly ? PageNamed(DebugPage) : null);

        // At home it fades in and out as the options do. Over play it shows at once and fades out over itself only as
        // Start leaves it for play (#4571).
        _fade = new ScreenFade { Name = "Fade", Layer = AtHomeScreen ? 20 : 31, Levels = _data.Int("fade_levels") };
        AddChild(_fade);
        if (AtHomeScreen)
            _fade.FadeIn(_fade.Levels);
    }

    /// <summary>The pages that have rows, as the settings now stand.</summary>
    private Page[] Pages() => [.. MakePages().Where(page => page.Rows.Length > 0 && (page.Heading == DebugPage) == _debugOnly)];

    /// <summary>The pages, each with its rows: graphics, controls, gameplay, audio, language and debug, and the Mapping page under controls.</summary>
    private Page[] MakePages()
    {
        LayeredSettings settings = Session.Settings;
        AssistSettings assists = TesterAssists.Of(Session).Settings;
        var presets = new Lazy<IReadOnlyList<string>>(FilterPresets.All);
        return
        [
            new("GRAPHICS",
            [
                Flag("ENABLE LIGHTS", PlayerSettings.Lights),
                new("DARKNESS", () => LightsOff() ? "0" : $"{PlayerSettings.Darkness.In(settings)}",
                    by => PlayerSettings.Darkness.Set(_writes, PlayerSettings.Darkness.In(settings) + by * PlayerSettings.Darkness.Step), LightsOff),
                // The effects in depth are lit by the lighting: with it off they are off too, held so (#4517).
                Toggle("3D EFFECTS", () => !LightsOff() && PlayerSettings.Effects3D.In(settings), on => PlayerSettings.Effects3D.Set(_writes, on)) with { Locked = LightsOff, Blasts = true },
                new("FILTER", () => PlayerSettings.Filter.In(settings) is null ? "OFF" : "ON", Opens: "FILTER"),
                .. WindowRows(),
            ], Previews: true),
            new("CONTROLS",
            [
                // The Mapping page's rows go by the style, so MAPPING is the style's sub-item (#4454).
                new("STYLE", () => PlayerSettings.ControlStyle.In(settings), by => PlayerSettings.ControlStyle.Step(settings, _writes, by)),
                new("MAPPING", () => "", Opens: "MAPPING", Sub: true),
                Flag("AUTO RUN", PlayerSettings.AutoRun),
            ]),
            new("GAMEPLAY",
            [
                // The cartridge's special settings, which it keeps with each file (#4460).
                Flag("ICON CANCEL", PlayerSettings.IconCancel),
                Flag("MOONWALK", PlayerSettings.Moonwalk),
                Flag("TAS SYNC", PlayerSettings.TasSync),
                Flag("ACCURATE TIME", PlayerSettings.AccurateTime),
                Flag("FAST DOORS", PlayerSettings.FastDoors),
                Flag("FAST ELEVATORS", PlayerSettings.FastElevators),
                Flag("NO ITEM FANFARE", PlayerSettings.NoItemFanfare),
                Flag("RESPIN", PlayerSettings.Respin),
                Flag("SPEEDKEEP", PlayerSettings.Speedkeep),
                Flag("INFINITE SPACE JUMP", PlayerSettings.InfiniteSpaceJump),
                Flag("REDUX PHYSICS", PlayerSettings.ReduxPhysics),
            ], Values: WideValueX),
            new("AUDIO",
            [
                Level("MUSIC", PlayerSettings.MusicVolume),
                Level("SOUND EFFECTS", PlayerSettings.SoundVolume),
            ]),
            new("LANGUAGE",
            [
                // The language of the game's words, the cartridge's ENGLISH TEXT and JAPANESE TEXT (#4460).
                new("TEXT", () => PlayerSettings.Language.In(settings), by => PlayerSettings.Language.Step(settings, _writes, by)),
            ]),
            new(DebugPage,
            [
                Toggle("INVINCIBILITY", () => assists.Invincible, on => assists.Invincible = on),
                Toggle("INFINITE AMMO", () => assists.AmmoNeverRunsOut, on => assists.AmmoNeverRunsOut = on),
                Toggle("ALL EQUIPMENT", () => assists.GrantsAllEquipment, on => assists.GrantsAllEquipment = on),
                Toggle("UNLOCK TOURIAN", () => assists.TourianOpen, on => assists.TourianOpen = on),
                Toggle("RESET BOSSES", () => assists.ResetsBossesOnLoad, on => assists.ResetsBossesOnLoad = on),
                Toggle("HOLD COUNTDOWN", () => assists.CountdownHolds, on => assists.CountdownHolds = on),
                new("REVEAL MAP",
                    () => assists.MapReveal switch { MapReveal.AsPlayed => "OFF", MapReveal.Charted => "PUBLIC", _ => "SECRET" },
                    by => assists.MapReveal = (MapReveal)(((int)assists.MapReveal + by + 3) % 3)),

                // The clear time the ending takes, a tester's tool for reaching each of its endings (#4447).
                new("ENDING TIME", () => PlayerSettings.EndingTime.In(settings) is { } minutes ? $"{minutes / 60}.{minutes % 60:00}" : "OFF", StepEndingTime),

                // The glitch beams, each switched on here, no more than one at a time (#4585).
                .. GlitchBeams.All.Select(glitch => Toggle(glitch.Name, () => GlitchBeams.IsOn(Session.Player.Inventory, glitch.Beams),
                    on => GlitchBeams.Switch(Session.Player.Inventory, glitch.Beams, on))),
            ]),
            new("MAPPING",
            [
                .. ButtonMapping.Rows(PlayerSettings.ControlStyle.In(settings))
                    .Select(row => new Row(row.Name, () => Mapping().ButtonOf(row.Action), Binds: row.Action)),
                new("RESET TO DEFAULT", () => "", OnConfirm: () => Mapping().Reset()),
            ], Within: "CONTROLS", Values: MappingValueX),
            new("FILTER",
            [
                new("FOLDER", () => FolderShown(presets.Value), by => StepFilterFolder(presets.Value, by)),
                new("PRESET", () => Fitted(PlayerSettings.Filter.In(settings) is { } preset ? FilterPresets.NameOf(preset) : "OFF"),
                    by => StepPreset(presets.Value, by)),
                new("STATUS", FilterStatus),
            ], Within: "GRAPHICS", Values: FilterValueX),
        ];
    }

    /// <summary>
    /// On a computer, the rows of the window (#4446): its RESOLUTION, held while it fills the screen, and FULL SCREEN.
    /// They are the machine's, as the buttons are: set in the home layer, over play too, and kept with the options.
    /// </summary>
    private Row[] WindowRows()
    {
        if (!GameLoop.WindowIsSettable)
            return [];
        LayeredSettings settings = Session.Settings;
        return
        [
            // The shape holds in full screen too (#4645); the size there is the screen's own.
            new("ASPECT RATIO", () => PlayerSettings.AspectRatio.In(settings),
                by => SetWindow(() => PlayerSettings.AspectRatio.Step(settings, Session.Options.Settings, by))),
            new("RESOLUTION", () => PlayerSettings.ResolutionOf(settings).In(settings),
                by => SetWindow(() => PlayerSettings.ResolutionOf(settings).Step(settings, Session.Options.Settings, by)),
                () => PlayerSettings.FullScreen.In(settings)),
            Toggle("FULL SCREEN", () => PlayerSettings.FullScreen.In(settings),
                on => SetWindow(() => PlayerSettings.FullScreen.Set(Session.Options.Settings, on))),
        ];
    }

    /// <summary>Sets a setting of the window, noting that the options are to be kept.</summary>
    private void SetWindow(Action set)
    {
        set();
        _windowChanged = true;
    }

    /// <summary>The folders that hold presets, the filters folder itself first, whether or not it holds any.</summary>
    private static string[] FoldersOf(IReadOnlyList<string> presets) =>
        ["", .. presets.Select(FilterPresets.FolderOf).Where(folder => folder.Length > 0).Distinct()];

    /// <summary>The folder the Filter page shows: at first, the one the preset chosen is in.</summary>
    private string FilterFolder(IReadOnlyList<string> presets)
    {
        _filterFolder ??= PlayerSettings.Filter.In(Session.Settings) is { } preset ? FilterPresets.FolderOf(preset) : "";
        if (!FoldersOf(presets).Contains(_filterFolder))
            _filterFolder = "";
        return _filterFolder;
    }

    /// <summary>The folder shown by its own name, the filters folder by "FILTERS", and "NONE" while there are no presets.</summary>
    private string FolderShown(IReadOnlyList<string> presets)
    {
        if (presets.Count == 0)
            return "NONE";
        string folder = FilterFolder(presets);
        return Fitted(folder.Length == 0 ? "FILTERS" : folder[(folder.LastIndexOf('/') + 1)..]);
    }

    /// <summary>Shows the next or the last folder of presets, round again past either end; the preset chosen stays.</summary>
    private void StepFilterFolder(IReadOnlyList<string> presets, int by)
    {
        string[] folders = FoldersOf(presets);
        int at = Array.IndexOf(folders, FilterFolder(presets));
        _filterFolder = folders[(((at + by) % folders.Length) + folders.Length) % folders.Length];
    }

    /// <summary>Chooses the next or the last of the shown folder's presets, off before the first, round again past either end.</summary>
    private void StepPreset(IReadOnlyList<string> presets, int by)
    {
        string folder = FilterFolder(presets);
        string?[] choices = [null, .. presets.Where(preset => FilterPresets.FolderOf(preset) == folder)];
        int at = Math.Max(0, Array.IndexOf(choices, PlayerSettings.Filter.In(Session.Settings)));
        PlayerSettings.Filter.Set(_writes, choices[(((at + by) % choices.Length) + choices.Length) % choices.Length]);
    }

    /// <summary>Whether the picture is drawn through the preset chosen: OFF with none, ON, or CAN'T USE when it cannot be.</summary>
    private string FilterStatus()
    {
        ShownSettings shown = Session.Service<ShownSettings>();
        if (shown.Filter(Session) is not null)
            return "ON";
        return shown.FilterFailure is null ? "OFF" : "CAN'T USE";
    }

    /// <summary>As much of a name as fits on the Filter page.</summary>
    private static string Fitted(string name) => name.Length <= FilterValueLetters ? name : name[..FilterValueLetters];

    private ButtonMapping Mapping() => _mapping ?? throw NotShown();

    /// <summary>Where the page headed <paramref name="heading"/> lies among the pages.</summary>
    private int PageNamed(string heading)
    {
        int at = Array.FindIndex(_pages, page => page.Heading == heading);
        return at >= 0 ? at : throw new InvalidOperationException($"The options menu has no page \"{heading}\".");
    }

    /// <summary>The pages the first page lists: those opened from no other.</summary>
    private Page[] Listed => [.. _pages.Where(page => page.Within is null)];

    /// <summary>Goes back from the page shown to the one it was opened from, the cursor on the row that opened it.</summary>
    private void Back()
    {
        Page shown = _pages[_page ?? throw new InvalidOperationException("The first page has no page to go back to.")];
        if (shown.Within is { } within)
        {
            int parent = PageNamed(within);
            ShowPage(parent, Array.FindIndex(_pages[parent].Rows, row => row.Opens == shown.Heading));
            return;
        }

        ShowPage(null, Array.IndexOf(Listed, shown));
    }

    /// <summary>Whether the lights are off, which holds the darkness at none and the 3D effects off (#4517).</summary>
    private bool LightsOff() => !PlayerSettings.Lights.In(Session.Settings);

    /// <summary>A row for one of the settings that is on or off: any step changes it to the other, in the layer this menu sets.</summary>
    private Row Flag(string name, FlagSetting setting) => Toggle(name, () => setting.In(Session.Settings), on => setting.Set(_writes, on));

    /// <summary>A row for one of the settings that is a level: each step moves it a step up or down, in the layer this menu sets.</summary>
    private Row Level(string name, LevelSetting setting) =>
        new(name, () => $"{setting.In(Session.Settings)}", by => setting.Set(_writes, setting.In(Session.Settings) + by * setting.Step));

    /// <summary>A row that is on or off: any step changes it to the other.</summary>
    private static Row Toggle(string name, Func<bool> isOn, Action<bool> set) =>
        new(name, () => isOn() ? "ON" : "OFF", _ => set(!isOn()));

    /// <summary>The ending's time one step on or back: off, then from nothing up by the hour, and round again.</summary>
    private void StepEndingTime(int by)
    {
        int steps = EndingMost / EndingStep + 2;
        int at = PlayerSettings.EndingTime.In(Session.Settings) is { } minutes ? minutes / EndingStep + 1 : 0;
        at = (at + by + steps) % steps;
        PlayerSettings.EndingTime.Set(_writes, at == 0 ? null : (at - 1) * EndingStep);
    }

    /// <summary>
    /// The rows of the page shown: on the first page, a row for each page it lists, and over play one to quit to the
    /// title under them.
    /// </summary>
    private Row[] Rows => _page is { } page
        ? _pages[page].Rows
        : [.. Listed.Select(each => new Row(each.Heading, () => "", Opens: each.Heading)), .. AtHomeScreen ? Array.Empty<Row>() : [new Row(QuitToTitle, () => "", OnConfirm: LeaveForTitle)]];

    /// <summary>
    /// Whether the page has a row to leave by, below its settings: every page but the first over play, which the pause
    /// screen's bar leaves and turns from instead (#4464).
    /// </summary>
    private bool HasLeaveRow => AtHomeScreen || _page is not null;

    /// <summary>The row to leave the page by, below its settings, where it has one.</summary>
    private int LeaveRow => Rows.Length;

    /// <summary>How many rows the cursor moves among: the settings, and the row to leave by where there is one.</summary>
    private int RowCount => Rows.Length + (HasLeaveRow ? 1 : 0);

    /// <summary>
    /// Lays out <paramref name="page"/>, or the first page: its heading in its frame, and its rows and their settings with
    /// the row to leave by under them, the cursor on <paramref name="row"/>.
    /// </summary>
    private void ShowPage(int? page, int row = 0)
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        Node2D backing = _backing ?? throw NotShown();
        DataNode data = _data ?? throw NotShown();

        // The pages are made again as the settings now stand: the Mapping page's rows go by the control style.
        _pages = Pages();
        _page = page;
        if (page is { } opened && _pages[opened].Rows.Any(each => each.Binds is not null))
            Mapping().BeginTaking();
        foreach (Node line in _lines)
            line.QueueFree();
        _lines.Clear();

        // A page that shows the picture of the game, where there is one, shows it over the whole display in place of
        // the backdrop, its rows and heading standing on a shade at its left, beneath the cursor.
        bool previews = Previews;
        backing.Visible = !previews;
        if (previews)
            layer.MoveChild(Add(layer, new RowsShade { Name = "Shade", RightEdge = PreviewEdge }), backing.GetIndex() + 1);
        Add(layer, OptionsMenuLook.Heading(Session, data, page is { } shown ? _pages[shown].Heading : "OPTIONS", 0, previews ? PreviewEdge : OptionsMenuLook.ScreenWidth));
        if (page is { } open && _pages[open].Heading == DebugPage && _room.Length > 0)
        {
            int roomWidth = _room.Length * OptionsMenuLook.CellWidth;
            Add(layer, OptionsMenuLook.Words("Room", _room, OptionsMenuLook.Lettering.Small, Math.Max(0, (OptionsMenuLook.ScreenWidth - roomWidth) / 2), RoomY));
        }

        if (AtHomeScreen && page is null)
        {
            int warningWidth = HomeWarning.Length * OptionsMenuLook.CellWidth;
            Add(layer, OptionsMenuLook.Words("Warning", HomeWarning, OptionsMenuLook.Lettering.Small, (OptionsMenuLook.ScreenWidth - warningWidth) / 2, HomeWarningY));
        }

        // Over a screen it is a page of, that screen's bar stands at the foot, and the rows above it.
        int bottom = OptionsMenuLook.ScreenHeight;
        if (Ring is { } ring)
            bottom = (int)Add(layer, ring.OptionsBar()).Position.Y;
        int values = previews ? PreviewValueX : page is { } at ? _pages[at].Values : ValueX;
        MenuRows.Row[] leave = HasLeaveRow ? [new(page is null ? "EXIT" : "BACK")] : [];
        _rows = Add(layer, new MenuRows([.. Rows.Select(each => new MenuRows.Row(each.Name, each.Sub)), .. leave],
            previews ? PreviewNameX : OptionsMenuLook.NameX, values, bottom: bottom));
        _row = row;
        ShowValues();
        PlaceCursor();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // What is held is noted for Samus, who plays none of these updates, as on the pause screen.
        if (!AtHomeScreen)
            Session.Player.NoteHeld(input);
        (_cursor ?? throw NotShown()).Step();
        if (Previews && _preview is { } preview)
            preview.Play(blasts: _row < Rows.Length && Rows[_row].Blasts);
        if (_fade is { } fade && !fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then() ?? this;
        }

        // On the Mapping page a row that takes a button takes whatever is pressed but the directions and Start, which
        // go on to move about and leave as on every page.
        ButtonMapping mapping = Mapping();
        mapping.NoteDevice(input);
        Row[] shown = Rows;
        if (_row < shown.Length && shown[_row].Binds is { } action && mapping.Pressed(input) is { } pressed && mapping.Bind(action, pressed))
        {
            Sound("select_sound");
            ShowValues();
            return this;
        }

        // Laid over a screen it is a page of, Start fades it out and goes on to play, not back to that screen (#4571).
        if (_over is IPageRing leaving && input.WasPressed(GameAction.Pause))
        {
            Keep();
            (_fade ?? throw NotShown()).FadeOut((_fade ?? throw NotShown()).Levels);
            _afterFade = leaving.ResumesPlayFromOptions;
            return this;
        }
        if (!AtHomeScreen && (input.WasPressed(GameAction.Pause) || input.WasPressed(Actions.ItemSelect)))
            return Leave();

        // Laid over a screen it is a page of, that screen's own buttons turn from it to its other pages.
        if (Ring is { } ring && ring.TurnsFromOptions(input) is { } turned)
        {
            Keep();
            return turned;
        }
        if (input.WasPressed(GameAction.Cancel))
        {
            Sound("select_sound");
            if (!GoesBackToNone)
            {
                Back();
                return this;
            }

            return Leave();
        }

        // Up wins when both are pressed, as in the options.
        int rows = RowCount;
        int move = input.WasPressed(GameAction.Up) ? rows - 1 : input.WasPressed(GameAction.Down) ? 1 : 0;
        if (move != 0)
        {
            _row = (_row + move) % rows;
            Sound("move_sound");
            PlaceCursor();
            return this;
        }

        // At home, pause confirms, as on the cartridge's menus.
        bool confirm = input.WasPressed(GameAction.Confirm) || (AtHomeScreen && input.WasPressed(GameAction.Pause));
        int by = confirm || input.WasPressed(GameAction.Right) ? 1 : input.WasPressed(GameAction.Left) ? -1 : 0;
        if (by == 0)
            return this;
        if (HasLeaveRow && _row == LeaveRow)
        {
            if (!confirm)
                return this;
            Sound("select_sound");
            if (!GoesBackToNone)
            {
                Back();
                return this;
            }

            return Leave();
        }

        Row row = Rows[_row];
        if (row.Opens is { } page)
        {
            if (!confirm)
                return this;
            Sound("select_sound");
            ShowPage(PageNamed(page));
            return this;
        }

        if (row.OnConfirm is { } act)
        {
            if (!confirm)
                return this;
            Sound("select_sound");
            act();
            ShowValues();
            return this;
        }

        if (row.Locked?.Invoke() == true || row.Changes is not { } changes)
            return this;
        changes(by);

        // A look changed shows changed at once, over the paused game too.
        ShownSettings.ShowLooks(Session);
        Sound("select_sound");
        ShowValues();
        return this;
    }

    /// <summary>
    /// Keeps what was set and leaves: over play, gives the full inventory if it was switched on here and hands back to
    /// what the menu was laid over; at home, fades out to the home screen.
    /// </summary>
    private GameMode Leave()
    {
        Keep();
        if (AtHomeScreen)
        {
            Session.Options.Save();
            (_fade ?? throw NotShown()).FadeOut((_fade ?? throw NotShown()).Levels);
            _afterFade = static () => new TitleMode(TitleMode.Beginning.FromOptions);
            return this;
        }

        return _over ?? throw NotShown();
    }

    /// <summary>
    /// Keeps what was set, as leaving does, and fades out to the title, as a game over that is not continued goes to it.
    /// </summary>
    private void LeaveForTitle()
    {
        Keep();
        ScreenFade fade = _fade ?? throw NotShown();
        fade.FadeOut(fade.Levels);
        _afterFade = static () => new TitleMode();
    }

    /// <summary>
    /// Keeps what was set: the tester's settings saved, and over play, the game's settings kept with its save and the
    /// full inventory given if it was switched on here.
    /// </summary>
    private void Keep()
    {
        TesterAssists assists = TesterAssists.Of(Session);
        assists.Save();

        // Buttons bound and the window set over play are kept as they are at home: they are the machine's, not the game's.
        if (!AtHomeScreen && (_mapping is { Changed: true } || _windowChanged))
            Session.Options.Save();

        // The game's settings set over play are kept with its save as the menu is left, and only then: going back to
        // the save, as a death does, keeps them (#4506). A game not saved yet has no save to keep them with; its first
        // save writes them with the rest of it (#4561).
        if (!AtHomeScreen && Session.Saves.Has(Session.Slot))
            Session.Saves.KeepSettings(Session.Slot, Session.GameLayer);
        if (!AtHomeScreen && assists.Settings.GrantsAllEquipment && !_grantedAtEntry)
            TesterAssists.GrantEquipment(Session);
    }

    /// <summary>Shows each row's setting as it now stands.</summary>
    private void ShowValues()
    {
        MenuRows shown = _rows ?? throw NotShown();
        Row[] rows = Rows;
        for (int row = 0; row < rows.Length; row++)
        {
            shown.Show(row, rows[row].Shows());
            // A row held as it is, for now, is greyed out (#4517).
            shown.Grey(row, rows[row].Locked?.Invoke() == true);
        }
    }

    /// <summary>Puts the cursor beside the row it points at.</summary>
    private void PlaceCursor()
    {
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_rows ?? throw NotShown()).Choose(_row);
        cursor.ShowPlace();
    }

    /// <summary>Adds a part of the page shown, which goes as another page is shown.</summary>
    private T Add<T>(ScreenLayer layer, T part)
        where T : Node
    {
        layer.AddChild(part);
        _lines.Add(part);
        return part;
    }

    private void Sound(string name) => Session.Sounds.Request((_data ?? throw NotShown()).Text(name), channel: "menu");

    private static InvalidOperationException NotShown() => new("The options menu has not been shown.");
}
