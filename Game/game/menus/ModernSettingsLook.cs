using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen a modern menu stands on: its scene, its page and the corner's
/// buttons on a layer of their own, which come up and go away over whatever is behind them, or the page alone over a scene
/// that goes on into the next menu.
/// </summary>
internal sealed class ModernScreen
{
    /// <summary>How many updates a page takes to come up and to go.</summary>
    public const int Updates = 7;

    /// <summary>How many updates it takes to go dark as the game is left.</summary>
    private const int EndUpdates = 32;

    /// <summary>How many it takes to go into a saved game, Zebes coming near.</summary>
    private const int LandUpdates = 50;

    private readonly Node2D _root;
    private ScreenCover? _dark;
    private int _ending, _endUpdates = EndUpdates;
    private bool _lands;
    private readonly ModernScene _scene;

    /// <summary>What is played between the scene and the page, for a row that has something behind it; null on a sheet.</summary>
    private readonly ModernLiveRoom? _room;
    private float _shown, _behind;
    private bool _leaving, _sceneGoes;

    /// <summary>Whether the last screen left its scene for the one that follows, and the list of the menus along its top.</summary>
    private static bool s_sceneStays, s_linksStay;

    /// <summary>Whether the list of the menus is there from the first, and whether it stays as the page goes.</summary>
    private readonly bool _linksCame;
    private bool _linksStay;

    /// <summary>A screen over <paramref name="owner"/>, its scene coming up with it, or there already where it goes on from another menu's.</summary>
    public ModernScreen(Node owner, GameSession session, int depth, bool sheet = false)
    {
        ModernTheme theme = ModernTheme.Now;
        Still = new PlayerSettings(session.Configuration).ReducedMotion;
        Layer = new ScreenLayer { Name = "Screen", Layer = depth };
        owner.AddChild(Layer);
        _root = new Node2D { Name = "Root" };
        Layer.AddChild(_root);
        Node2D holds = _root;
        if (sheet)
        {
            _scrim = new ScreenCover { Name = "Scrim", Color = new Color(0, 0, 0, 0.6f) };
            _root.AddChild(_scrim);
            // What stands on it is cut to its rounded corners.
            _sheet = holds = new Node2D { Name = "Sheet", ClipChildren = CanvasItem.ClipChildrenMode.AndDraw };
            _root.AddChild(_sheet);
            _sheet.Draw += DrawSheet;
        }

        // A sheet's planet stands in its place from the first, to drop with it.
        _scene = new ModernScene(Still) { Section = sheet ? (int)MainMenuItem.Settings : 0 };
        holds.AddChild(_scene);
        // A paused game's own room is behind its sheet.
        if (!sheet)
            _root.AddChild(_room = new ModernLiveRoom(session, behind: true));
        Page = new ModernPage(session, theme);
        holds.AddChild(Page);
        Corner = new CornerButtons(session, goesBack: true) { Modern = theme };
        holds.AddChild(Corner);
        if (_sheet is not null)
        {
            _alone = new Control { Name = "Alone", MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = Colors.Transparent };
            _alone.Draw += () => Page.DrawAlone(_alone, ScreenLayer.WholeDisplayAround(_alone));
            _root.AddChild(_alone);
            _rim = new Node2D { Name = "Rim" };
            _rim.Draw += DrawRim;
            _sheet.AddChild(_rim);
        }

        PlaceSheet();
        (_behind, s_sceneStays) = (s_sceneStays ? 1 : 0, false);
        (_linksCame, s_linksStay) = (s_linksStay, false);
        Fade();
    }

    private bool Still { get; }

    public ScreenLayer Layer { get; }

    public ModernPage Page { get; }

    public CornerButtons Corner { get; }

    /// <summary>Whether all of it has gone dark, once <see cref="End"/> began that.</summary>
    public bool Ended => _ending >= _endUpdates;

    /// <summary>
    /// The menus are done with: the words go, then all of it, to black. Zebes' last light goes as the game is left; into
    /// a saved game, where <paramref name="toPlay"/>, it comes near instead, unless less motion was asked for.
    /// </summary>
    public void End(bool toPlay = false)
    {
        _ending = 1;
        (_lands, _endUpdates) = (toPlay, toPlay && !Still ? LandUpdates : EndUpdates);
        _dark = new ScreenCover { Name = "Dark", Color = new Color(0, 0, 0, 0) };
        _root.AddChild(_dark);
    }

    /// <summary>Whether it has gone, once told to leave.</summary>
    public bool Gone => _leaving && _shown <= 0;

    /// <summary>Whether a sheet is held up out of the way, the row the cursor is on left alone at the display's foot, for the room to be seen.</summary>
    public bool Lifted { get; set; }

    /// <summary>Whether what the sheet was dropped on is out of the way of the room: from the sheet's being lifted until it is down again.</summary>
    public bool ShowsRoom { get; private set; }

    /// <summary>Whether the room is shown with nothing of the sheet left over it.</summary>
    public bool RoomIsClear => ShowsRoom && _shown <= 0;

    /// <summary>Whether it is on its way out.</summary>
    public bool Leaving => _leaving;

    /// <summary>Goes away: the page alone, the scene staying for the menu that follows, or <paramref name="sceneToo"/>; the list of the menus staying where it goes <paramref name="toLinked"/>.</summary>
    public void Leave(bool sceneToo = false, bool toLinked = false)
    {
        (_leaving, _sceneGoes, s_sceneStays) = (true, sceneToo, !sceneToo);
        _linksStay = s_linksStay = toLinked;
    }

    /// <summary>The page comes up again, on the same screen.</summary>
    public void Return() => _leaving = false;

    /// <summary>Plays one update.</summary>
    public void Step()
    {
        Page.Step();
        PlaceSheet();
        ShowBehind();
        _scene.Section = _dark is not null && !_lands ? ModernScene.Left : Page.Scene;
        _scene.ReadFrom = _lands ? float.MaxValue : Page.ReadFrom;
        if (_dark is { } dark)
        {
            _ending++;
            // A room played in front of it is gone into instead.
            if (_lands && _room is not { Shown: > 0 })
                _scene.Near = Math.Clamp((float)_ending / _endUpdates, 0, 1);
            // Coming near is seen before it goes dark.
            float from = _lands && !Still ? 26 : 12;
            dark.Color = new Color(0, 0, 0, Math.Clamp((_ending - from) / (_endUpdates - 2 - from), 0, 1));
        }

        bool rises = _leaving || Lifted;
        float by = 1f / (_sheet is null ? Updates : rises ? RiseUpdates : DropUpdates);
        _shown = Math.Clamp(_shown + (rises ? -by : by), 0, 1);
        ShowsRoom = Lifted || (ShowsRoom && !_leaving && _shown < 1);
        if (_alone is not null)
        {
            // A filter is tried over the whole of what is shown, and nothing small could be read through one.
            _alone.Visible = ShowsRoom && !Page.OnFilter;
            if (ShowsRoom)
                _alone.QueueRedraw();
        }

        _behind = _leaving && _sceneGoes ? _shown : Math.Min(1, _behind + by);
        Fade();
    }

    /// <summary>Plays what the row chosen has behind it, over the whole display; the darkness the words stand on lifts from it as it is gone into.</summary>
    private void ShowBehind()
    {
        if (_room is null || !_room.IsInsideTree())
            return;
        if (!_leaving && _dark is null)
            _room.Scene = Page.Behind;
        Rect2 display = ScreenLayer.WholeDisplayAround(_room);
        (_room.Position, _room.Size) = (display.Position, display.Size);
        (_room.StandsAt, _room.WordsEnd) = (Page.MapAt, Page.RowsEnd);
        _room.Cleared = _lands && !Still ? Math.Clamp(_ending / 26f, 0, 1) : 0;
        _room.Modulate = new Color(1, 1, 1, _leaving ? _shown : 1);
        _room.Step();
        // The map stands where nothing is played or told.
        Page.MapShown = _room.Tells ? 0 : 1 - _room.Shown;
    }

    /// <summary>How many updates a sheet takes to drop from the display's top edge, and to go back up.</summary>
    private const int DropUpdates = 16, RiseUpdates = 11;

    /// <summary>How far a sheet stands in from the display's sides and foot, no further than the pause screen's own frame and buttons do, and how round its lower corners are.</summary>
    private const float SheetSide = 2, SheetFoot = 8, SheetRadius = 9;

    /// <summary>A sheet dropped over a paused game, its scene, page and buttons on it, and what darkens the game behind it; null at the title.</summary>
    private readonly Node2D? _sheet;
    private readonly ScreenCover? _scrim;

    /// <summary>The row the cursor is on, alone over the room while the sheet is lifted.</summary>
    private readonly Control? _alone;

    /// <summary>The sheet's edge, over all that stands on it.</summary>
    private readonly Node2D? _rim;
    private Rect2 _sheetPlace;

    /// <summary>Keeps the sheet to the display as the window changes, its page and buttons laid within it.</summary>
    private void PlaceSheet()
    {
        if (_sheet is null || !_sheet.IsInsideTree())
            return;
        Rect2 display = ScreenLayer.WholeDisplayAround(_sheet);
        var place = new Rect2(display.Position.X + SheetSide, display.Position.Y, display.Size.X - 2 * SheetSide, display.Size.Y - SheetFoot);
        if (place == _sheetPlace)
            return;
        _scene.Within = Page.Within = Corner.Within = _sheetPlace = place;
        _sheet.QueueRedraw();
        _rim?.QueueRedraw();
    }

    private void DrawSheet()
    {
        ModernPage.Round(_sheet!, _sheetPlace, Colors.Black, SheetRadius, 0, 0);
    }

    private void DrawRim()
    {
        // Down one side, round the foot and up the other: none along the display's top edge, which it hangs from.
        const float In = 0.4f, Round = SheetRadius - In;
        Rect2 place = _sheetPlace.GrowIndividual(-In, 0, -In, -In);
        var line = new List<Vector2> { place.Position };
        for (int step = 0; step <= 12; step++)
            line.Add(new Vector2(place.Position.X + Round, place.End.Y - Round) + Vector2.FromAngle(Mathf.Pi - step * Mathf.Pi / 24) * Round);
        for (int step = 0; step <= 12; step++)
            line.Add(place.End - new Vector2(Round, Round) + Vector2.FromAngle(Mathf.Pi / 2 - step * Mathf.Pi / 24) * Round);
        line.Add(new Vector2(place.End.X, place.Position.Y));
        _rim!.DrawPolyline([.. line], ModernTheme.Now.Edge, 0.8f, antialiased: true);
    }

    private void Fade()
    {
        if (_sheet is not null && _scrim is not null)
        {
            // It drops from the top edge, slowing into place, and goes back up gathering speed; at once where nothing is to move.
            float left = 1 - _shown, down = _leaving || Lifted ? 1 - left * left : 1 - left * left * left;
            _sheet.Position = new Vector2(0, Still ? 0 : -(1 - down) * (_sheetPlace.Size.Y + 2));
            _sheet.Modulate = new Color(1, 1, 1, Still ? _shown : 1);
            _scrim.Modulate = new Color(1, 1, 1, _shown);
            _alone!.Modulate = new Color(1, 1, 1, ShowsRoom ? left : 0);
            float told = Math.Clamp(1 - _ending / 10f, 0, 1);
            Corner.Modulate = new Color(1, 1, 1, told);
            Page.Fade(told, 0, linksStay: false);
            return;
        }

        _scene.Modulate = new Color(1, 1, 1, _behind);
        float eased = _shown * _shown * (3 - 2 * _shown) * Math.Clamp(1 - _ending / 10f, 0, 1);
        Corner.Modulate = new Color(1, 1, 1, eased);
        // A question is not said over the room behind the page it is asked on, which goes first.
        if (Page.Questions && _room is { } room)
            eased *= Math.Max(0, 1 - 2 * room.Shown);
        // It comes up a little from below, and goes as it is.
        Page.Fade(eased, Still || _leaving ? 0 : 3 * (1 - eased), linksStay: _ending == 0 && (_leaving ? _linksStay : _linksCame));
    }
}

/// <summary>
/// The settings as a page of the modern looks, the same at the title and on the
/// sheet dropped over a paused game: each kind a tab, each setting a row.
/// </summary>
internal sealed class ModernSettingsLook : ITabbedOptionsLook
{
    private readonly GameSession _session;
    private readonly ModernScreen _screen;
    private readonly bool _paused;
    private OptionsPage? _page;
    private IReadOnlyList<OptionsRow> _rows = [];
    private OptionsTabs? _tabs;
    private int _row;

    /// <summary>The settings over <paramref name="owner"/>: beside Zebes with the title's other menus, or on a sheet over a <paramref name="paused"/> game.</summary>
    public ModernSettingsLook(Node owner, GameSession session, int depth, bool paused)
    {
        (_session, _paused) = (session, paused);
        _screen = new ModernScreen(owner, session, depth, sheet: paused);
    }

    /// <inheritdoc/>
    public CornerButtons Corner => _screen.Corner;

    /// <inheritdoc/>
    public bool Scrolls => _screen.Page.Scrolls;

    public ModernScreen Screen => _screen;

    /// <summary>Asked for the preset of the filter a row of the page shown chooses, by the row's place; null for a row of anything else.</summary>
    public Func<int, string?> FilterOf { get; init; } = static _ => null;

    /// <inheritdoc/>
    public void ShowTabs(OptionsTabs tabs, bool lay = true)
    {
        _tabs = tabs;
        if (lay)
            Draw();
    }

    /// <inheritdoc/>
    public int? TabAt(Pointer pointer) => _screen.Page.TabAt(pointer);

    /// <inheritdoc/>
    public void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row)
    {
        bool fresh = page.Name != _page?.Name;
        (_page, _rows, _row) = (page, rows, row);
        Draw(fresh);
    }

    /// <inheritdoc/>
    public void ShowValues() => Draw();

    /// <inheritdoc/>
    public void Choose(int row)
    {
        _row = row;
        Draw();
    }

    /// <inheritdoc/>
    public void Step(int row) => _screen.Step();

    /// <inheritdoc/>
    public int? RowAt(Pointer pointer) => _screen.Page.RowAt(pointer);

    /// <inheritdoc/>
    public void Flash(int row) => _screen.Page.Flash(row);

    public (int Row, float Level)? LevelAt(Vector2I pixel) => _screen.Page.LevelAt(pixel);

    public int? StepAt(Vector2I pixel) => _screen.Page.StepAt(pixel);

    public bool Drags(IReadOnlyList<Touch> touches) => _screen.Page.Drags(touches);

    public void Turns(int way) => _screen.Page.Turns(way);

    public void Hover(Pointer? pointer) => _screen.Page.Hover(pointer);

    private void Draw(bool fresh = false)
    {
        if (_page is not { } page || _tabs is not { } tabs)
            return;
        bool within = !tabs.Turns;
        var sheet = new ModernSheet(within ? ModernWords.Cased(page.Heading) : MainMenu.Named(_session, MainMenuItem.Settings), [.. _rows.Select((row, at) => Row(row) with { Help = FilterOf(at) is null ? ModernHelp.For(_session, row.Name) : null, Filter = FilterOf(at), Scene = FilterOf(at) is null ? null : LiveScenes.Filtered })], _row)
        {
            AboutStays = true,
            Tabs = [.. tabs.Names.Select(ModernWords.Cased)], Tab = tabs.Shown, OnTabs = tabs.OnRow, TabsTurned = !within, OfTab = within ? null : OfTab(tabs.Names[tabs.Shown]),
            From = within && page.Within is { } above && _session.Text.Has(above) ? ModernWords.Cased(_session.Text.Get(above)) : within && tabs.Shown < tabs.Names.Count ? ModernWords.Cased(tabs.Names[tabs.Shown]) : null,
            Notice = (page.Notice ?? page.Subheading) is { Length: > 0 } notice ? ModernWords.Cased(notice) : null,
        };
        _screen.Page.Show(within ? sheet : _paused ? sheet with { Side = [MainMenu.QuitToTitle(_session)] } : sheet.Linked(_session, MainMenuItem.Settings), fresh);
    }

    /// <summary>What the tab named <paramref name="name"/> holds, told as a setting of it is; null for one nothing is said of.</summary>
    private ModernRow? OfTab(string name) => ModernHelp.For(_session, name) is { } help ? new ModernRow(ModernWords.Cased(name)) { Help = help } : null;

    private ModernRow Row(OptionsRow row)
    {
        bool held = row.Locked?.Invoke() == true;
        string shows = row.Shows();
        ModernMark mark = row.Leaves ? ModernMark.Back
            : row.Level is not null ? ModernMark.Slider
            : row.IsOn is not null ? ModernMark.Switch
            : row.Binds is not null ? ModernMark.Key
            : row.Opens is not null || row.OnConfirm is not null ? ModernMark.Opens
            : row.Steps ? ModernMark.Choice : ModernMark.None;
        string? about = held && row.HeldWhy is { } why ? why : row.About;
        return new ModernRow(ModernWords.Cased(row.Name), mark, mark == ModernMark.Switch ? "" : mark == ModernMark.Key ? shows : ModernWords.Cased(shows), row.IsOn?.Invoke() == true, row.Level?.Invoke() ?? 0,
            row.Group is { } group ? ModernWords.Cased(group) : null, row.Sub, held, about is { Length: > 0 } ? ModernWords.Cased(about) : null)
        {
            Changed = !held && row.Differs?.Invoke() == true,
            Unset = mark == ModernMark.Key && shows == _session.Text.Get("mapping_none") ? ModernMapping.Unset(_session) : null,
        };
    }
}
