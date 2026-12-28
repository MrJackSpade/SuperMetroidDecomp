using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>What stands at the right end of a <see cref="ModernRow"/>.</summary>
internal enum ModernMark
{
    None,
    Switch,
    Slider,
    Choice,
    Opens,
    Key,
    Back,
}

/// <summary>A row of a modern menu, as it now stands: its name, what it shows, and what it is for.</summary>
internal sealed record ModernRow(
    string Name, ModernMark Mark = ModernMark.None, string Value = "", bool On = false, float Level = 0, string? Group = null,
    bool Sub = false, bool Held = false, string? About = null, bool Warns = false)
{
    /// <summary>What is played where it is told of, in place of its picture, where it can be; none for a row with nothing to show so.</summary>
    public LiveScene? Scene { get; init; }

    /// <summary>The preset of the filter <see cref="Scene"/> is drawn through; none for one shown as it is.</summary>
    public string? Filter { get; init; }

    /// <summary>What the look says the row chosen is, over what it is for; its name where none is given.</summary>
    public string? AboutTitle { get; init; }

    /// <summary>What the row is for at length, said in place of <see cref="About"/> where there is room.</summary>
    public ModernHelp? Help { get; init; }

    /// <summary>Whether the setting is other than a new player has it, which a mark after its name says.</summary>
    public bool Changed { get; init; }

    /// <summary>What is said in place of a <see cref="ModernMark.Key"/>'s button where it has none.</summary>
    public string? Unset { get; init; }

    /// <summary>Whether a switch held still shows what it is set to, being held only for now; any other held is off.</summary>
    public bool HeldAsSet { get; init; }

    /// <summary>Whether it does what the page is for, and so is written heavier than the settings above it.</summary>
    public bool Acts { get; init; }

    /// <summary>A picture shown with what the row is for.</summary>
    public Texture2D? Picture { get; init; }

    /// <summary>Whether a scene of it is still to come, whose room is kept for it.</summary>
    public bool SceneComes { get; init; }

    /// <summary>What a card says of its saved game; null for one that holds none.</summary>
    public ModernSave? Save { get; init; }

    /// <summary>The scene played behind the whole page while the row is chosen; null for none.</summary>
    public LiveScene? Behind { get; init; }

    /// <summary>What is said of it under its name, which is then larger; each line of it on a line of its own.</summary>
    public string? Under { get; init; }
}

/// <summary>What is said of a saved game: the area it was saved in, null where the world has not the room, where it was saved, what kind of game it is where it is not the game as it is, when it was saved, how long it has been played, how much has been found, its energy, and how many tanks there are and how many full.</summary>
internal sealed record ModernSave(
    string? Area, string Place, string Kind, string When, string Played, string Items, int Energy, int Tanks, int Full);

/// <summary>A thing to do at the far end of a page's top: its name, a shorter one where that does not fit, and whether it waits on the player.</summary>
internal sealed record ModernSide(string Name, string Short, bool Lit = false, bool Leaves = false);

/// <summary>A page of a modern menu, as it now stands.</summary>
internal sealed record ModernSheet(string Heading, IReadOnlyList<ModernRow> Rows, int Row)
{
    /// <summary>The kinds the page is one of, as tabs, and which is shown; none for a page without them.</summary>
    public IReadOnlyList<string> Tabs { get; init; } = [];

    public int Tab { get; init; }

    /// <summary>Whether what a row is for begins in one place, level with the top of the list, whichever is chosen; else it ends in one.</summary>
    public bool AboutStays { get; init; }

    /// <summary>Whether the cursor stands on the tabs rather than on a row.</summary>
    public bool OnTabs { get; init; }

    /// <summary>What the tab shown holds, told beside the rows as a row is while the cursor stands on the tabs; null where nothing is said of it.</summary>
    public ModernRow? OfTab { get; init; }

    /// <summary>Whether L and R go from tab to tab, and so stand either side of them: the menus along the top have them otherwise.</summary>
    public bool TabsTurned { get; init; }

    /// <summary>The page this one was opened from, in the tabs' place, where it has one.</summary>
    public string? From { get; init; }

    /// <summary>Words under the heading: a question asked, or how something stands.</summary>
    public string? Notice { get; init; }

    /// <summary>The menus listed along the top in the heading's place, and which of them this page is; none for a page within one.</summary>
    public IReadOnlyList<string> Links { get; init; } = [];

    public int LinkAt { get; init; } = -1;

    /// <summary>What stands at the far end of the menus along the top, apart from them, from the right.</summary>
    public IReadOnlyList<ModernSide> Side { get; init; } = [];

    /// <summary>How many lines are kept under the rows for what the one chosen is for; as many as the longest takes, to three, where 0.</summary>
    public int AboutLines { get; init; }

    /// <summary>Whether the rows are the saved games: listed beside the map of Zebes with the area of the one chosen lit, and what there is to say of it under them.</summary>
    public bool Cards { get; init; }

    /// <summary>Whether it is a question: in the display's middle, on the night of Zebes, its answers side by side.</summary>
    public bool Asks { get; init; }

    /// <summary>Whether its rows, each with words under its name, are the few things there are to choose from, and large.</summary>
    public bool Large { get; init; }

    /// <summary>The scene it stands in (<see cref="ModernScene.Section"/>), where that is not its own menu's.</summary>
    public int? Seen { get; init; }

    /// <summary>A line said over the corner's buttons, wherever the rows are scrolled to: what was just done, or what goes for every row; null for nothing.</summary>
    public string? Told { get; init; }

    /// <summary>Words under the rows, scrolling with them, however long.</summary>
    public string? Words { get; init; }
}

/// <summary>
/// The one page every main menu is drawn as in the modern looks: a heading, tabs
/// or where it was opened from, rows with what each shows at its right end, and what the row chosen is for beside or
/// under them. The menus decide what is on it and what a press does; it draws, and says what stands where the pointer does.
/// All of it is drawn at the display's own resolution, in the standard screen's pixels.
/// </summary>
internal sealed partial class ModernPage : Control
{
    public const int RowSize = 8, SmallSize = 7, HeadingSize = 17, LinkSize = 11, QuestionSize = 21, AnswerSize = 12;

    private const float Pad = 6, SliderWidth = 56;

    /// <summary>How far in from the display's sides L and what stands at the far end of the menus along the top are, and how far L and R stand from the names between them.</summary>
    private const float Edge = 14;

    /// <summary>How far L and R stand from the names between them, and how large a tab's name is: less of both on a narrow display, for every tab to fit between them.</summary>
    private float MarkGap => _display.Size.X < 360 ? 8 : 15;

    private int _tabSize = 10;

    /// <summary>How far across the display the planet begins behind the tabs.</summary>
    private const float PlanetFrom = 0.765f;

    /// <summary>How tall a row is where the game is played by touch: a finger's width on a small device's display.</summary>
    private const float FingerRow = 30;

    /// <summary>The room between two menus' names along the top.</summary>
    private float _linkGap = 20;

    /// <summary>How large the menus' names are: smaller where they would reach what is at the far end.</summary>
    private int _linkSize = LinkSize;

    /// <summary>The first and the last of the tabs shown, where a narrow display has no room for all of them.</summary>
    private (int From, int To) _tabsShown;

    /// <summary>The room an arrow takes beside the tabs, on a side with more of them.</summary>
    private const float MoreTabs = 11;

    /// <summary>Where the tabs end that reach across a narrow display, R after them; null where R follows the last.</summary>
    private float? _tabsEnd;

    private readonly ModernTheme _theme;
    private readonly GameSession _session;
    private readonly Control _map, _face, _pictures, _links, _view, _bar;

    /// <summary>The rows, and what the one chosen is for; and those of the tab turned from, which go as they were last drawn.</summary>
    private Control _plane, _said, _planeGone, _saidGone;

    /// <summary>Where the rows of the tab turned from had their room.</summary>
    private Vector2 _goneAt;

    private ModernSheet? _sheet;
    private ModernSheet? _laidSheet;

    /// <summary>The page a question is asked over, shown again once it is answered; null while none is asked.</summary>
    private ModernSheet? _under;

    /// <summary>The page shown, under any question asked over it.</summary>
    internal ModernSheet? Shown => _under ?? _sheet;

    /// <summary>What the cursor stands on along the top, the menus first and then what is at their far end; null where it is on the page.</summary>
    private int? _topAt;

    private readonly List<string> _sideWords = [];
    private Rect2 _display;

    /// <summary>Where the page is laid instead of on the whole display: the sheet it stands on.</summary>
    public Rect2? Within { get; set; }

    private Rect2 Room => Within ?? ScreenLayer.WholeDisplayAround(this);

    private bool _touch;

    private readonly List<Rect2> _rowPlaces = [];
    private readonly List<(string Words, float Y)> _groups = [];
    private readonly List<Rect2> _tabPlaces = [];
    private readonly List<Rect2> _linkPlaces = [];
    private Rect2 _aboutPlace;
    private float _wordsY, _listedY;
    /// <summary>How far each area of the map is lit.</summary>
    private readonly Dictionary<string, float> _lights = [];
    /// <summary>How far each saved game is open to what is said of it, as it is shown: it goes on from wherever it is as another is chosen.</summary>
    private readonly List<float> _opened = [];
    private Rect2 _mapPlace;
    private float _inset, _headingY, _tabsY, _noticeY, _planeHeight, _left;
    private float _scroll, _scrollTo, _flash;

    /// <summary>How wide the rows are where what the one chosen is for stands beside them, and how wide that is at the most.</summary>
    private const float ListWide = 184, AboutWide = 190;

    /// <summary>The room over the name of a group of rows, and what the name itself takes.</summary>
    private const float GroupGap = 12, GroupNameY = 5, GroupTall = 15;

    private int _flashed = -1;

    /// <summary>How many updates ago a tab was turned to, and which way: 1 on, -1 back.</summary>
    private int _turned = TurnUpdates, _way = 1;

    /// <summary>The way the next tab is turned to, where it is not told by where the two stand: round past an end.</summary>
    private int? _wayNext;

    /// <summary>How many updates the rows of a tab turned from take to go, when those of the one turned to begin to come, and when they are there; and how far each move.</summary>
    private const int GoUpdates = 4, ComeAfter = 3, TurnUpdates = 12;
    private const float GoFar = 6, ComeFar = 12;

    private int? _hoveredTab, _hoveredLink;

    /// <summary>Whether a mouse's pointer moves: the rows then glide to the one chosen, not to run away under it.</summary>
    private bool _pointed;

    private float? _dragFrom;
    private float _dragScroll;
    private bool _dragging;

    public ModernPage(GameSession session, ModernTheme theme)
    {
        _session = session;
        _theme = theme;
        (Name, MouseFilter) = ("Page", MouseFilterEnum.Ignore);
        _face = new Control { Name = "Face", MouseFilter = MouseFilterEnum.Ignore };
        _pictures = new Control { Name = "Pictures", MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.Linear };
        _map = new Control { Name = "Map", MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.Linear };
        _links = new Control { Name = "Links", MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.Linear };
        _view = new Control { Name = "View", MouseFilter = MouseFilterEnum.Ignore };
        Control Turning(string name, Control under, Action draw)
        {
            var turning = new Control { Name = name, MouseFilter = MouseFilterEnum.Ignore };
            under.AddChild(turning);
            // Once turned from it keeps what it last drew.
            turning.Draw += () =>
            {
                if (turning == _plane || turning == _said)
                    draw();
            };
            return turning;
        }

        // Each is cut to the room its own tab has: the next tab's may be taller or shorter.
        Control Cut(string name)
        {
            var cut = new Control { Name = name, MouseFilter = MouseFilterEnum.Ignore, ClipContents = true };
            _view.AddChild(cut);
            return cut;
        }

        (_plane, _planeGone) = (Turning("Plane", Cut("Cut"), DrawRows), Turning("PlaneTurned", Cut("CutTurned"), DrawRows));
        (_said, _saidGone) = (Turning("Said", _face, DrawAbout), Turning("SaidTurned", _face, DrawAbout));
        foreach (Control said in (Control[])[_said, _saidGone])
        {
            said.AddChild(new ModernLiveRoom(session));
        }

        _planeGone.Visible = _saidGone.Visible = false;
        _bar = new Control { Name = "Bar", MouseFilter = MouseFilterEnum.Ignore };
        _plane.AddChild(_pictures);
        AddChild(_map);
        AddChild(_face);
        AddChild(_links);
        AddChild(_view);
        AddChild(_bar);
        _face.Draw += DrawFace;
        _map.Draw += DrawMap;
        _pictures.Draw += DrawPictures;
        _links.Draw += DrawLinks;
        _bar.Draw += DrawBar;
    }

    private bool Still => new PlayerSettings(_session.Configuration).ReducedMotion;

    /// <summary>Whether the row the cursor is on chooses a filter.</summary>
    public bool OnFilter => _sheet is { } sheet && sheet.Rows.ElementAtOrDefault(sheet.Row)?.Filter is not null;

    /// <summary>The row of the page as it is shown.</summary>
    public int Row => _sheet?.Row ?? 0;

    /// <summary>Which of the menus along the top the page is; null for one within them.</summary>
    public int? Section => _sheet is { LinkAt: >= 0 } sheet ? sheet.LinkAt : null;

    /// <summary>The menu along the top whose scene the page stands in: the saved games' by their map, and any that is of none beside Zebes.</summary>
    public int Scene => _sheet?.Seen ?? (_sheet is { Asks: true, Row: var answer } ? answer == 0 ? ModernScene.Leaving : ModernScene.Asking : _sheet is not { } sheet || sheet.Cards ? 0 : Math.Max(1, Section ?? 1));

    /// <summary>How much of the map shows, which gives way to a scene played behind the page: 1 all of it, 0 none.</summary>
    public float MapShown
    {
        set => _map.SelfModulate = new Color(1, 1, 1, _sheet is { Cards: true } ? value : 1);
    }

    /// <summary>How far across the display the middle of the map is, as a share of its width: where Samus stands in what is played in its place.</summary>
    public float MapAt => _display.Size.X > 0 ? (_mapPlace.GetCenter().X - _display.Position.X) / _display.Size.X : 0.5f;

    /// <summary>Whether there is room beside the rows for a scene, and the player's settings let one be played.</summary>
    public bool PlaysScenes => _display.Size.X >= 360 && _said.GetChild<ModernLiveRoom>(0).Allowed;

    /// <summary>How far across the display the rows reach, as a share of its width: where what is played beside them comes out of the dark.</summary>
    public float RowsEnd => _display.Size.X > 0 && _rowPlaces.Count > 0 ? (_view.Position.X + _rowPlaces[0].End.X - _display.Position.X) / _display.Size.X : 0.5f;

    /// <summary>The scene of the row chosen, to be played behind the page; null for none, as where there is no room beside the rows.</summary>
    public LiveScene? Behind => _display.Size.X >= 360 && _sheet is { Asks: false } sheet && sheet.Row >= 0 && sheet.Row < sheet.Rows.Count ? sheet.Rows[sheet.Row].Behind : null;

    /// <summary>Whether it asks a question in the page's place.</summary>
    public bool Questions => _sheet is { Asks: true };

    public bool Scrolls => _planeHeight > _view.Size.Y + 0.5f;

    /// <summary>Shows <paramref name="sheet"/>, laid out again where its rows or tabs are not those shown; <paramref name="fresh"/> from its top.</summary>
    public void Show(ModernSheet sheet, bool fresh = false)
    {
        if (_under is not null)
        {
            _under = sheet;
            return;
        }

        Put(sheet, fresh);
    }

    /// <summary>Asks <paramref name="question"/> in the page's place, or shows it as the cursor moves; null puts the page back.</summary>
    public void Ask(ModernSheet? question)
    {
        bool fresh = question is null || question.Heading != _sheet?.Heading;
        ModernSheet? under = _under ?? _sheet;
        _under = question is null ? null : under;
        if ((question ?? under) is { } shown)
            Put(shown, fresh);
    }

    /// <summary>Stands the cursor on <paramref name="at"/> along the top, the menus first and then what is at their far end; null puts it back on the page.</summary>
    public void StandOnTop(int? at)
    {
        _topAt = at;
        Redraw();
    }

    /// <summary>How many things the cursor can stand on along the top, and how many of them are menus.</summary>
    public (int All, int Links) Top => (_linkPlaces.Count, _sheet?.Links.Count ?? 0);

    /// <summary>Whether L and R turn the page's tabs, rather than from one of the menus along the top to the next.</summary>
    public bool TurnsTabs => _sheet?.TabsTurned == true;

    private void Put(ModernSheet sheet, bool fresh)
    {
        (ModernSheet? was, int? way) = (_sheet, _wayNext);
        (_sheet, _wayNext) = (sheet, null);
        if (!IsInsideTree())
            return;
        if (was is not { Tabs.Count: > 0 } || sheet.Tabs.Count == 0)
            ShowTurned(TurnUpdates);
        else if (was.Tab != sheet.Tab)
            Turn(way ?? Math.Sign(sheet.Tab - was.Tab));
        if (fresh || !LaidAs(sheet))
            Lay(fresh);
        else
            ScrollToRow();
        if (sheet.Cards)
            Unfold();
        Redraw();
    }

    /// <summary>Lights menu <paramref name="to"/> along the top, as it is gone to.</summary>
    public void Light(int to)
    {
        _sheet = _sheet is { } sheet ? sheet with { LinkAt = to } : null;
        _links.QueueRedraw();
    }

    /// <summary>Shows as much of the page as <paramref name="shown"/>, that far <paramref name="below"/> its place; the menus along the top whole where they stay from one to the next.</summary>
    public void Fade(float shown, float below, bool linksStay)
    {
        Position = new Vector2(0, below);
        _map.Modulate = _face.Modulate = _view.Modulate = _bar.Modulate = new Color(1, 1, 1, shown);
        _links.Modulate = new Color(1, 1, 1, linksStay ? 1 : shown);
        _links.Position = new Vector2(0, linksStay ? -below : 0);
    }

    /// <summary>Tells which way the tab shown next is turned to: <paramref name="way"/> 1 on, -1 back.</summary>
    public void Turns(int way) => _wayNext = way;

    /// <summary>Turns from the rows shown to another tab's: they go the way it is turned, and the others come after them.</summary>
    private void Turn(int way)
    {
        (_plane, _planeGone, _said, _saidGone, _way) = (_planeGone, _plane, _saidGone, _said, way);
        _goneAt = _view.Position + _planeGone.GetParent<Control>().Position;
        _plane.Visible = _said.Visible = _planeGone.Visible = _saidGone.Visible = true;
        ShowTurned(1);
    }

    /// <summary>Shows the turn from one tab to another <paramref name="updates"/> after it began; with motion reduced the rows only fade.</summary>
    private void ShowTurned(int updates)
    {
        _turned = Math.Min(TurnUpdates, updates);
        float gone = Math.Min(1, _turned / (float)GoUpdates), left = 1 - Math.Clamp((_turned - ComeAfter) / (float)(TurnUpdates - ComeAfter), 0, 1);
        float pixel = Math.Max(1, ModernMap.ToPixels(this).X.Length());
        // They come fast and slow into place.
        void Put(Control rows, float along, float shown)
        {
            rows.Position = new Vector2(Still ? 0 : MathF.Round(_way * along * pixel) / pixel, rows.Position.Y);
            rows.Modulate = new Color(1, 1, 1, shown);
        }

        Put(_plane, ComeFar * left * left * left, 1 - left);
        Put(_said, ComeFar * left * left * left, 1 - left);
        Put(_planeGone, -GoFar * gone, 1 - gone);
        Put(_saidGone, -GoFar * gone, 1 - gone);
        _bar.SelfModulate = new Color(1, 1, 1, 1 - left);
        if (gone >= 1)
            _planeGone.Visible = _saidGone.Visible = false;
    }

    /// <summary>Plays one update: the rows glide to where they go, and the map's areas light.</summary>
    public void Step()
    {
        foreach (Control said in (Control[])[_said, _saidGone])
            said.GetChild<ModernLiveRoom>(0).Step();
        if (_sheet is null || !IsInsideTree())
            return;
        if (!LaidAs(_sheet) || Room != _display || _touchNow != _touch)
        {
            Lay(fresh: false);
            Redraw();
        }

        float was = _scroll;
        Glide(0.38f);
        LightAreas();
        OpenRows();
        if (_turned < TurnUpdates)
            ShowTurned(_turned + 1);
        if (_flash > 0)
        {
            _flash = Math.Max(0, _flash - 1f / TapFlash.Updates);
            _plane.QueueRedraw();
        }

        if (was != _scroll)
            ShowScroll();
    }

    /// <summary>The row the pointer stands on.</summary>
    public int? RowAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || pointer.On(_view) is not { } at || !new Rect2(Vector2.Zero, _view.Size).HasPoint(at))
            return null;
        int found = _rowPlaces.FindIndex(place => place.HasPoint(at + new Vector2(0, _scroll)));
        return found >= 0 ? found : null;
    }

    /// <summary>
    /// A line typed into and not seen, its words shown by the row that asks for them (<see cref="Lay"/>): small enough to
    /// lie within a row.
    /// </summary>
    public static LineEdit Entry(string name, string words)
    {
        var entry = new LineEdit { Name = name, Flat = true, Text = words, CaretColumn = words.Length, Modulate = Colors.Transparent, MouseFilter = MouseFilterEnum.Ignore };
        entry.AddThemeFontSizeOverride("font_size", 1);
        entry.AddThemeStyleboxOverride("normal", new StyleBoxEmpty());
        return entry;
    }

    /// <summary>Lays <paramref name="entry"/> over the row <paramref name="row"/>, so that a tap on the row is one on it.</summary>
    public void Lay(LineEdit entry, int row)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (row < 0 || row >= _rowPlaces.Count)
            return;
        Transform2D parent = entry.GetGlobalTransformWithCanvas() * entry.GetTransform().AffineInverse();
        Rect2 place = parent.AffineInverse() * _view.GetGlobalTransformWithCanvas() * (_rowPlaces[row] with { Position = _rowPlaces[row].Position - new Vector2(0, _scroll) });
        (entry.Position, entry.Size) = (place.Position, place.Size);
    }

    /// <summary>The tab the pointer stands on.</summary>
    public int? TabAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || _sheet is not { } sheet || pointer.On(this) is not { } at)
            return null;
        int found = _tabPlaces.FindIndex(place => place.HasPoint(at));
        return found < 0 ? null : sheet.From is not null ? sheet.Tab : found;
    }

    /// <summary>The menu along the top the pointer stands on, or what is at their far end, after the last.</summary>
    public int? LinkAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || pointer.On(this) is not { } at)
            return null;
        int found = _linkPlaces.FindIndex(place => place.HasPoint(at));
        return found >= 0 ? found : null;
    }

    /// <summary>The row whose slider stands at <paramref name="pixel"/> of the display, and the level there.</summary>
    public (int Row, float Level)? LevelAt(Vector2I pixel)
    {
        if (RowOn(pixel) is not { } on || _sheet is not { } sheet || sheet.Rows[on.Row] is not { Mark: ModernMark.Slider, Held: false })
            return null;
        float start = _rowPlaces[on.Row].Size.X - Pad - Figure - 6 - SliderWidth;
        return on.At.X >= start - 7 && on.At.X <= start + SliderWidth + 4 ? (on.Row, Math.Clamp((on.At.X - start) / SliderWidth, 0, 1)) : null;
    }

    /// <summary>Which way a press at <paramref name="pixel"/> steps the choice there: back on its left mark, on elsewhere.</summary>
    public int? StepAt(Vector2I pixel)
    {
        if (RowOn(pixel) is not { } on || _sheet is not { } sheet || sheet.Rows[on.Row].Mark != ModernMark.Choice)
            return null;
        float right = _rowPlaces[on.Row].Size.X - Pad;
        float wide = Wide(_theme.Regular, sheet.Rows[on.Row].Value, RowSize);
        float split = right - 9 - wide / 2;
        return on.At.X < split && on.At.X > right - wide - 34 ? -1 : 1;
    }

    private (int Row, Vector2 At)? RowOn(Vector2I pixel)
    {
        if (!IsVisibleInTree())
            return null;
        Vector2 at = Pointer.OnItem(_view, pixel);
        if (!new Rect2(Vector2.Zero, _view.Size).HasPoint(at))
            return null;
        at.Y += _scroll;
        int found = _rowPlaces.FindIndex(place => place.HasPoint(at));
        return found >= 0 ? (found, at - _rowPlaces[found].Position) : null;
    }

    /// <summary>Scrolls the rows with a finger held on them; whether the update is the finger's alone.</summary>
    public bool Drags(IReadOnlyList<Touch> touches)
    {
        if (touches.Count == 0 || !IsVisibleInTree())
        {
            bool was = _dragging;
            (_dragFrom, _dragging) = (null, false);
            if (was)
                ShowScroll();
            return was;
        }

        Vector2 at = Pointer.OnItem(_view, touches[0].At);
        if (_dragFrom is not { } from)
        {
            if (!new Rect2(Vector2.Zero, _view.Size).HasPoint(at))
                return false;
            (_dragFrom, _dragScroll) = (at.Y, _scroll);
            return true;
        }

        if (!_dragging && Math.Abs(at.Y - from) < 4)
            return true;
        _dragging = true;
        _scroll = _scrollTo = Math.Clamp(_dragScroll - (at.Y - from), 0, MostScroll);
        ShowScroll();
        return true;
    }

    /// <summary>Scrolls the rows by <paramref name="by"/>, on a page with none to choose.</summary>
    public void Nudge(float by) => _scrollTo = Math.Clamp(_scrollTo + by, 0, MostScroll);

    /// <summary>Whether <paramref name="pixel"/> of the display stands on the switch of the row there.</summary>
    public bool SwitchAt(Vector2I pixel) => RowOn(pixel) is { } on && _sheet is { } sheet && sheet.Rows[on.Row] is { Mark: ModernMark.Switch, Held: false }
        && on.At.X >= _rowPlaces[on.Row].Size.X - Pad - 26;

    /// <summary>A bar of how far work has come, as the look draws its sliders.</summary>
    public static void Dress(ProgressBar bar)
    {
        ModernTheme theme = ModernTheme.Now;
        bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = theme.Track });
        bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = theme.Accent });
        bar.AddThemeFontSizeOverride("font_size", 1);
    }

    /// <summary>Lights the tab or menu a mouse's pointer stands on.</summary>
    public void Hover(Pointer? pointer)
    {
        _pointed = pointer is { Moved: true };
        int? tab = pointer is null ? null : TabAt(pointer), link = pointer is null ? null : LinkAt(pointer);
        if ((tab, link) == (_hoveredTab, _hoveredLink))
            return;
        (_hoveredTab, _hoveredLink) = (tab, link);
        _face.QueueRedraw();
        _links.QueueRedraw();
    }

    /// <summary>How much the bar on <paramref name="row"/> is lit by a tap taken there: 1 as it is, 0 once it has played.</summary>
    private float PressedOf(int row) => row == _flashed ? _flash : 0;

    /// <summary>Lights the bar on <paramref name="row"/> for a moment, a tap taken.</summary>
    public void Flash(int row)
    {
        (_flashed, _flash) = (row, 1);
        _plane.QueueRedraw();
    }

    private float MostScroll => Math.Max(0, _planeHeight - _view.Size.Y);

    private float Figure => Wide(_theme.Regular, "100", RowSize);

    /// <summary>Whether the page is worked by touch now, asked only as it comes into the tree and as a controller comes or goes.</summary>
    private bool _touchNow;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        AskTouch(0, true);
        Input.JoyConnectionChanged += AskTouch;
    }

    /// <inheritdoc/>
    public override void _ExitTree() => Input.JoyConnectionChanged -= AskTouch;

    private void AskTouch(long controller, bool connected)
    {
        _touchNow = CornerButtons.MarkNow() == TitleMark.None;
        _links.QueueRedraw();
    }

    private bool LaidAs(ModernSheet sheet) => _laidSheet is { } laid
        && (laid.Heading, laid.From, laid.Notice, laid.Words, laid.Cards, laid.Tab) == (sheet.Heading, sheet.From, sheet.Notice, sheet.Words, sheet.Cards, sheet.Tab)
        && laid.Tabs.SequenceEqual(sheet.Tabs) && laid.Links.SequenceEqual(sheet.Links) && laid.Side.SequenceEqual(sheet.Side)
        && (laid.Asks, laid.Large) == (sheet.Asks, sheet.Large)
        && laid.Rows.Select(row => (row.Name, row.Group, row.Under)).SequenceEqual(sheet.Rows.Select(row => (row.Name, row.Group, row.Under)))
        && laid.Rows.Any(row => row.About is not null) == sheet.Rows.Any(row => row.About is not null);

    private void Redraw()
    {
        _face.QueueRedraw();
        _said.QueueRedraw();
        _map.QueueRedraw();
        _pictures.QueueRedraw();
        _links.QueueRedraw();
        _plane.QueueRedraw();
        ShowScroll();
    }

    /// <summary>Places the rows as far up as they are scrolled, on the display's own pixels, and the bar beside them.</summary>
    private void ShowScroll()
    {
        float pixel = Math.Max(1, ModernMap.ToPixels(this).Y.Length());
        float up = MathF.Round(_scroll * pixel) / pixel;
        (float from, float to) = Whole();
        from = Math.Max(0, from - up);
        Control cut = _plane.GetParent<Control>();
        (cut.Position, cut.Size) = (new Vector2(0, from), new Vector2(_view.Size.X, Math.Clamp(to - up, from, _view.Size.Y) - from));
        _plane.Position = new Vector2(_plane.Position.X, -up - from);
        _bar.QueueRedraw();
    }

    /// <summary>
    /// From where to where the rows are shown once scrolled to: from the first that is whole in the view, or its group's name,
    /// to the last, never across one. A finger's drag shows them as they pass.
    /// </summary>
    private (float From, float To) Whole()
    {
        float top = _scrollTo, end = top + _view.Size.Y;
        if (_dragging || MostScroll <= 0 || _sheet is not { Cards: false, Words: null })
            return (0, float.MaxValue);
        const float Near = 0.01f;
        float from = _rowPlaces.Select(place => place.Position.Y).Concat(_groups.Select(group => group.Y - GroupNameY)).Where(y => y >= top - Near).DefaultIfEmpty(top).Min();
        float to = _rowPlaces.Select(place => place.End.Y).Where(y => y <= end + Near).DefaultIfEmpty(end).Max();
        return (from, Math.Max(from, to));
    }

    // Where everything stands, from the display's edges.

    private void Lay(bool fresh)
    {
        if (_sheet is not { } sheet)
            return;
        _laidSheet = sheet;
        _display = Room;
        _touch = _touchNow;
        _face.Position = Vector2.Zero;
        _rowPlaces.Clear();
        _opened.Clear();
        _groups.Clear();
        _tabPlaces.Clear();
        _linkPlaces.Clear();
        (float x, float top, float width, float height) = (_display.Position.X, _display.Position.Y, _display.Size.X, _display.Size.Y);
        bool wide = width >= 360;
        float rowHeight = _touch ? FingerRow : 16;

        _left = x + (wide ? Edge + LeftMark : 18);
        float listX = _left - Pad, listWidth = wide ? ListWide : width - 24, listEnd;
        if (sheet.Asks)
        {
            LayQuestion(sheet);
            Reach();
            return;
        }

        _headingY = top + 24;
        _tabsY = top + 50;
        bool crumb = sheet.From is not null || sheet.Tabs.Count > 0;
        float listTop = top + (crumb ? 66 : 46);
        LayLinks(sheet);
        if (crumb)
            LayTabs(sheet, x + width);
        if (sheet.Notice is { } notice)
        {
            _noticeY = listTop + 3;
            listTop += LinesOf(notice, listWidth - 2 * Pad, int.MaxValue) * 9 + (sheet.Large ? 11 : 7);
        }

        // What the row chosen is for: beside the rows where there is room for it, else under them.
        bool about = sheet.AboutLines > 0 || sheet.Rows.Any(row => row.About is not null || row.Help is not null || row.Picture is not null);
        float foot = top + height - 12;
        // As many lines as the longest of the page's take, so that the rows keep their room from one to the next.
        float lines = sheet.AboutLines > 0 ? 9 * sheet.AboutLines : about ? 9 * Math.Max(1, sheet.Rows.Max(row => AboutTall(row, listWidth - 2 * Pad))) : 0;
        if (sheet.Cards)
        {
            _aboutPlace = default;
            listEnd = top + height;
        }
        else if (wide)
        {
            float aboutX = Math.Max(listX + listWidth + 18, x + width - 24 - AboutWide);
            float aboutTop = AboutTop(sheet);
            _aboutPlace = new Rect2(aboutX, aboutTop, x + width - 24 - aboutX, top + height - 36 - aboutTop);
            // Above the corner's buttons, which reach under the rows.
            listEnd = foot - ButtonsTall;
        }
        else
        {
            foot -= 14;
            _aboutPlace = new Rect2(_left, foot - lines, listWidth - 2 * Pad, lines);
            listEnd = about ? _aboutPlace.Position.Y - 7 : foot;
        }

        // The rows can be pressed from the display's own edge on.
        _inset = listX - x;
        float at = 0;
        string? group = null;
        for (int index = 0; index < sheet.Rows.Count; index++)
        {
            ModernRow row = sheet.Rows[index];
            if (row.Group is { Length: > 0 } named && named != group && row.Mark != ModernMark.Back)
            {
                at += at > 0 ? GroupGap : 2;
                _groups.Add((named, at + GroupNameY));
                at += GroupTall;
            }
            else if (row.Group is null && group is not null)
            {
                // What is in no group stands off from the last of one.
                at += GroupGap;
            }

            group = row.Group;
            float tall = row.Under is { } under ? NameTall(sheet) + LinesOf(under, listWidth - 2 * Pad, int.MaxValue, UnderSize(sheet)) * UnderStep(sheet) + (sheet.Large ? 14 : 5) : rowHeight;
            _rowPlaces.Add(new Rect2(0, at, _inset + listWidth, tall));
            at += tall + 1;
        }

        if (sheet.Words is { } words)
        {
            _wordsY = at + (at > 0 ? 8 : 0);
            at = _wordsY + LinesOf(words, listWidth - 2 * Pad, int.MaxValue) * 9.5f + 2;
        }

        _planeHeight = at;
        if (sheet.Cards)
        {
            // Listed from one place, or under what is said over them where that reaches further, the map beside them where there is room.
            float end = wide ? _left - x + 157 : width - 18;
            for (int index = 0; index < _rowPlaces.Count; index++)
                _rowPlaces[index] = new Rect2(0, 0, end, ListedTall);
            _listedY = Math.Max(top + 48 - listTop, 0);
            Unfold();
            float mapX = end + 40, mapWide = width - mapX - 14;
            _mapPlace = wide ? new Rect2(x + mapX, top + 46, mapWide, mapWide * ModernMap.Box.Size.Y / ModernMap.Box.Size.X) : default;
            _planeHeight = 0;
        }

        float room = listEnd - listTop;
        _bar.Position = _view.Position = new Vector2(x, listTop);
        _view.Size = new Vector2(sheet.Cards ? width : _inset + listWidth + 6, room);
        (_dragFrom, _dragging) = (null, false);
        if (fresh)
            _scroll = _scrollTo = 0;
        _scrollTo = Math.Clamp(_scrollTo, 0, MostScroll);
        ScrollToRow();
        Glide(1);
        Reach();
    }

    /// <summary>Makes each part as large as what is drawn on it: one is not drawn while its own box, however small, is off the display, as a sheet's is on its way in.</summary>
    private void Reach()
    {
        Size = _map.Size = _face.Size = _links.Size = _display.End;
        _plane.Size = _pictures.Size = new Vector2(_view.Size.X, Math.Max(_view.Size.Y, _planeHeight));
        _bar.Size = _view.Size;
        ShowScroll();
        _planeGone.GetParent<Control>().Position = _goneAt - _view.Position;
    }

    /// <summary>A question a little over the display's middle, and its answers under it, each with room to be pressed.</summary>
    private void LayQuestion(ModernSheet sheet)
    {
        const float Tall = 30;
        Vector2 middle = _display.GetCenter();
        // What it costs is said between the question and its answers.
        float said = sheet.Notice is { } costs ? 7 + (LinesOf(costs, QuestionWide, int.MaxValue, RowSize) - 1) * 5 : 0;
        (_headingY, _noticeY) = (middle.Y - 17 - said, middle.Y + 6 - said);
        float across = 0;
        foreach (ModernRow row in sheet.Rows)
        {
            float each = AnswerWide(row) + AnswerGap;
            _rowPlaces.Add(new Rect2(across, 0, each, Tall));
            across += each;
        }
        _aboutPlace = default;
        _bar.Position = _view.Position = new Vector2(middle.X - across / 2, middle.Y + 1 + said);
        _view.Size = new Vector2(across, Tall);
        (_planeHeight, _scroll, _scrollTo, _dragFrom, _dragging) = (Tall, 0, 0, null, false);
        Glide(1);
    }

    /// <summary>The room between two answers, shared by the places they are pressed on.</summary>
    private const float AnswerGap = 28;

    /// <summary>How wide the words under a question may be.</summary>
    private float QuestionWide => Math.Min(_display.Size.X - 48, 300);

    /// <summary>How wide the bar is on an answer, its ends aside: with room about a long one, and no less than <see cref="AnswerBar"/>.</summary>
    private float AnswerWide(ModernRow row) => Math.Max(AnswerBar, Wide(_theme.Strong, row.Name, AnswerSize) + 12);

    /// <summary>The middle of an answer's word.</summary>
    private float AnswerAt(int index) => _rowPlaces[index].GetCenter().X;

    /// <summary>The room L takes before the first menu's name.</summary>
    private float LeftMark => ModernCorner.RingWidth(_theme, ModernCorner.Letter(_session, Data.Controls.L)) + MarkGap;

    /// <summary>The room the left trigger takes before the first menu's name, kept whether or not a controller is held.</summary>
    private float TriggerMark => ModernCorner.RingWidth(_theme, ModernCorner.LeftTrigger) + MarkGap;

    private void LayLinks(ModernSheet sheet)
    {
        // On a narrow display the margin has no room for the left mark, which then stands in line with the rows, the names after it.
        float x = _left + (_touch || _display.Size.X >= 360 ? 0 : TriggerMark + 2);
        float end = _display.End.X - Edge, mark = _touch ? 0 : TriggerMark;
        (_linkGap, _linkSize) = (_display.Size.X >= 360 ? 20 : 15, LinkSize);
        // The names draw together, and then are smaller, until they clear the shortest words at the far end.
        float room = end - x - mark - sheet.Side.Sum(side => Wide(_theme.Regular, side.Short, RowSize) + IconRoom(side) + 14);
        while (sheet.Links.Sum(link => Wide(_theme.Light, link, _linkSize) + _linkGap) > room && (_linkGap > 9 || _linkSize > RowSize))
        {
            if (_linkGap > 9)
                _linkGap--;
            else
                _linkSize--;
        }

        foreach (string link in sheet.Links)
        {
            float wide = Wide(_theme.Light, link, _linkSize);
            _linkPlaces.Add(new Rect2(x - _linkGap / 2, _headingY - 13, wide + _linkGap, 26));
            x += wide + _linkGap;
        }

        // Apart from the menus, at the display's far edge.
        _sideWords.Clear();
        float from = x + mark;
        float tall = _touch ? 26 : 16;
        foreach (ModernSide side in sheet.Side)
        {
            string words = end - Wide(_theme.Regular, side.Name, RowSize) - IconRoom(side) >= from ? side.Name : side.Short;
            float wide = Wide(_theme.Regular, words, RowSize) + IconRoom(side);
            _sideWords.Add(words);
            _linkPlaces.Add(new Rect2(end - wide - 6, _headingY - tall / 2, wide + 12, tall));
            end -= wide + 14;
        }
    }

    private void LayTabs(ModernSheet sheet, float displayEnd)
    {
        float tall = _touch ? 28 : 16;
        bool narrow = _display.Size.X < 360;
        _tabSize = narrow ? 9 : 10;
        _tabsShown = (0, sheet.Tabs.Count - 1);
        if (sheet.From is { } from)
        {
            _tabPlaces.Add(new Rect2(_left - 4, _tabsY - tall / 2, Wide(_theme.Regular, from, RowSize) + 18, tall));
        }
        else
        {
            // L and R stand either side of the names, which on a narrow display start in from the rows to leave L its room.
            bool marked = sheet.TabsTurned && !_touch;
            float x = _left + (marked && _display.Size.X < 360 ? LeftMark + 2 : 0);
            // The planet lies at the far end, which the names keep off; longer words are smaller. On a narrow display they reach
            // from L to R, which stands at the far edge whichever of them are shown.
            bool across = narrow && marked;
            _tabsEnd = across ? displayEnd - Edge - ModernCorner.RingWidth(_theme, ModernCorner.Letter(_session, Data.Controls.R)) - MarkGap : null;
            float end = _tabsEnd ?? (narrow ? displayEnd - 26 : _display.Position.X + _display.Size.X * PlanetFrom);
            float room = end - x - (marked && !across ? MarkGap + 6 : 0);
            float[] words = Words();
            if (narrow && Across(0, words.Length - 1) > room)
            {
                // Only some of them, as large as ever: the one chosen, and the one after it to be seen.
                int first = 0;
                while (first < sheet.Tab && !Fits(first, Math.Min(sheet.Tab + 1, words.Length - 1)))
                    first++;
                int last = Math.Clamp(sheet.Tab, first, words.Length - 1);
                while (last < words.Length - 1 && Fits(first, last + 1))
                    last++;
                // At the end of them, as many before as there is room for.
                while (first > 0 && Fits(first - 1, last))
                    first--;
                _tabsShown = (first, last);
                x += first > 0 ? MoreTabs : 0;
                room -= Arrows(first, last);
            }

            while (_tabSize > SmallSize && Across(_tabsShown.From, _tabsShown.To) > room)
            {
                _tabSize--;
                words = Words();
            }

            float Arrows(int first, int last) => (first > 0 ? MoreTabs : 0) + (last < words.Length - 1 ? MoreTabs : 0);
            bool Fits(int first, int last) => Across(first, last) + Arrows(first, last) <= room;
            float Across(int first, int last) => words[first..(last + 1)].Sum() + 9 * (last - first);
            float[] Words() => [.. sheet.Tabs.Select(tab => Wide(_theme.Strong, tab, _tabSize))];
            int gaps = _tabsShown.To - _tabsShown.From;
            float gap = sheet.Tabs.Count < 2 ? 0 : Math.Clamp((room - words[_tabsShown.From..(_tabsShown.To + 1)].Sum()) / Math.Max(gaps, 1), 9, across ? room : marked ? 13 : 17);
            for (int tab = 0; tab < words.Length; tab++)
            {
                // One not shown keeps its place in the list, with nothing to press.
                if (tab < _tabsShown.From || tab > _tabsShown.To)
                {
                    _tabPlaces.Add(default);
                    continue;
                }

                float wide = words[tab];
                // Its place reaches round its name into the gaps, though not all through a wide one, nor over L and R.
                float round = Math.Min(gap, 17);
                _tabPlaces.Add(new Rect2(x - round / 2, _tabsY - tall / 2, wide + round, tall));
                x += wide + gap;
            }
        }
    }

    private void ScrollToRow()
    {
        if (_sheet is not { } sheet || sheet.OnTabs || sheet.Row < 0 || sheet.Row >= _rowPlaces.Count)
            return;
        Rect2 place = _rowPlaces[sheet.Row];
        // A little of the rows either side, so that there is seen to be more; the group's name with its first row.
        float before = sheet.Row == 0 || sheet.Rows[sheet.Row - 1].Group != sheet.Rows[sheet.Row].Group ? GroupGap + GroupTall : place.Size.Y + 1;
        float after = sheet.Row == _rowPlaces.Count - 1 ? 0 : place.Size.Y + 1;
        _scrollTo = Math.Clamp(Math.Clamp(_scrollTo, place.End.Y + after - _view.Size.Y, Math.Max(place.End.Y + after - _view.Size.Y, place.Position.Y - before)), 0, MostScroll);
        // The bar jumps from row to row, and is not carried along by them.
        if (!_pointed)
            _scroll = _scrollTo;
    }

    private void Glide(float share)
    {
        if (Still)
            share = 1;
        _scroll = Math.Abs(_scrollTo - _scroll) < 0.15f ? _scrollTo : Mathf.Lerp(_scroll, _scrollTo, share);
    }

    // A row with words under its name: how large each is, and how far down it the name stands.

    private static int NameSize(ModernSheet sheet) => sheet.Large ? AnswerSize : 10;

    private static int UnderSize(ModernSheet sheet) => sheet.Large ? RowSize : SmallSize;

    private static float UnderStep(ModernSheet sheet) => sheet.Large ? 10.5f : 9;

    private static float NameTall(ModernSheet sheet) => sheet.Large ? 25 : 17;

    /// <summary>Where the middle of a row's name is, down the rows.</summary>
    private float MiddleOf(ModernSheet sheet, int row) => sheet.Rows[row].Under is null ? _rowPlaces[row].GetCenter().Y : _rowPlaces[row].Position.Y + NameTall(sheet) / 2 + 1;

    // The drawing.

    private void DrawFace()
    {
        if (_sheet is not { } sheet)
            return;
        if (sheet.Asks)
        {
            (string asked, int size) = Sized(_theme.Light, sheet.Heading, QuestionSize, _display.Size.X - 32);
            Say(_face, _theme.Light, asked, size, _theme.Ink, _display.GetCenter().X - Wide(_theme.Light, asked, size) / 2, _headingY);
            float down = _noticeY;
            foreach (string warning in Lines(_theme.Regular, sheet.Notice ?? "", RowSize, QuestionWide, int.MaxValue))
            {
                Say(_face, _theme.Regular, warning, RowSize, _theme.Muted, _display.GetCenter().X - Wide(_theme.Regular, warning, RowSize) / 2, down);
                down += 10;
            }

            return;
        }

        if (sheet.Links.Count == 0)
        {
            (string heading, int size) = Sized(_theme.Light, sheet.Heading, HeadingSize, _display.End.X - Edge - _left);
            Say(_face, _theme.Light, heading, size, _theme.Ink, _left, _headingY);
        }

        DrawTabs(sheet);
        if (sheet.Told is { } told)
            Say(_face, _theme.Regular, Fit(_theme.Regular, told, RowSize, _display.End.X - Edge - _left), RowSize, _theme.Ink, _left, _display.End.Y - ToldFoot);
        if (sheet.Notice is { } notice)
            SayLines(_face, _theme.Regular, notice, SmallSize, _theme.Muted, new Rect2(_left, _noticeY, _view.Size.X - _inset - 2 * Pad, 0), int.MaxValue);
    }

    /// <summary>How far over the display's foot what was just done is said: clear of the corner's buttons.</summary>
    private const float ToldFoot = 27;

    /// <summary>The menus along the top, this page's own lit, and the buttons that go from one to the next where there are any.</summary>
    private void DrawLinks()
    {
        if (_sheet is not { } sheet || _linkPlaces.Count != sheet.Links.Count + sheet.Side.Count)
            return;
        int links = sheet.Links.Count;
        for (int index = 0; index < links; index++)
        {
            Rect2 place = _linkPlaces[index];
            bool stood = _topAt == index;
            if (stood)
                Stand(_links, place.Position.X + _linkGap / 2, _headingY, Wide(_theme.Light, sheet.Links[index], _linkSize), LargeBar);
            Say(_links, _theme.Light, sheet.Links[index], _linkSize, stood ? _theme.Key : index == sheet.LinkAt ? _theme.Ink : _hoveredLink == index ? _theme.Muted : _theme.Dim, place.Position.X + _linkGap / 2, _headingY);
        }

        for (int index = 0; index < sheet.Side.Count; index++)
        {
            Rect2 place = _linkPlaces[links + index];
            bool stood = _topAt == links + index;
            if (stood)
                Stand(_links, place.Position.X + 6, _headingY, place.Size.X - 12, RowBar);
            Color colour = stood ? _theme.Key : sheet.Side[index].Lit ? _theme.Accent : _hoveredLink == links + index ? _theme.Ink : _theme.Muted;
            if (sheet.Side[index].Leaves)
                WayOut(_links, new Vector2(place.Position.X + 6, _headingY), colour);
            Say(_links, _theme.Regular, _sideWords[index], RowSize, colour, place.Position.X + 6 + IconRoom(sheet.Side[index]), _headingY);
        }

        if (_touch || links == 0)
            return;
        // The triggers go from any of the menus to the next, but are on a controller alone: with none held, L and R's keys do where they turn no tabs.
        float end = _linkPlaces[links - 1].End.X - _linkGap / 2;
        if (Engine.Input.Controllers.Held is not null)
            DrawMarks(_links, ModernCorner.LeftTrigger, ModernCorner.RightTrigger, _left, end, _headingY);
        else if (!sheet.TabsTurned)
            DrawShoulders(_links, _left, end, _headingY);
    }

    /// <summary>L and R either side of the names from <paramref name="start"/> to <paramref name="end"/>.</summary>
    private void DrawShoulders(Control on, float start, float end, float y) =>
        DrawMarks(on, ModernCorner.Letter(_session, Data.Controls.L), ModernCorner.Letter(_session, Data.Controls.R), start, end, y);

    /// <summary><paramref name="left"/> hung before the first of the names that start at <paramref name="start"/>, and <paramref name="right"/> after the last, which ends at <paramref name="end"/>.</summary>
    private void DrawMarks(Control on, string left, string right, float start, float end, float y)
    {
        ModernCorner.DrawRing(on, _theme, left, start - (_display.Size.X >= 360 ? ModernCorner.RingWidth(_theme, left) + MarkGap : 0), y, quiet: true);
        ModernCorner.DrawRing(on, _theme, right, end + MarkGap, y, quiet: true);
    }

    private void DrawTabs(ModernSheet sheet)
    {
        if (sheet.From is { } from && _tabPlaces.Count > 0)
        {
            Color colour = _hoveredTab is not null ? _theme.Ink : _theme.Muted;
            Chevron(_face, new Vector2(_left + 2, _tabsY), right: false, colour);
            Say(_face, _theme.Regular, from, RowSize, colour, _left + 9, _tabsY);
        }
        else
        {
            if (_tabPlaces.Count == 0)
                return;
            (int first, int last) = _tabsShown;
            float end = _tabPlaces[last].GetCenter().X + Wide(_theme.Strong, sheet.Tabs[last], _tabSize) / 2;
            if (first > 0)
                Chevron(_face, new Vector2(_tabPlaces[first].GetCenter().X - Wide(_theme.Strong, sheet.Tabs[first], _tabSize) / 2 - MoreTabs, _tabsY), right: false, _theme.Muted);
            if (last < _tabPlaces.Count - 1)
            {
                end += MoreTabs;
                Chevron(_face, new Vector2(end, _tabsY), right: true, _theme.Muted);
            }

            for (int tab = first; tab <= last; tab++)
            {
                Rect2 place = _tabPlaces[tab];
                bool shown = tab == sheet.Tab;
                Font font = shown ? _theme.Strong : _theme.Regular;
                float x = place.GetCenter().X - Wide(_theme.Strong, sheet.Tabs[tab], _tabSize) / 2;
                Say(_face, font, sheet.Tabs[tab], _tabSize, shown && sheet.OnTabs && _topAt is null ? _theme.Key : shown || _hoveredTab == tab ? _theme.Ink : _theme.Dim, x, _tabsY);
            }

            if (sheet.TabsTurned && !_touch)
                DrawShoulders(_face, _left, _tabsEnd ?? end, _tabsY);
        }
    }

    /// <summary>What the row chosen is for: beside the rows, under its name and ending over the corner's buttons; or under them.</summary>
    private void DrawAbout()
    {
        ReadFrom = float.MaxValue;
        ModernLiveRoom live = _said.GetChild<ModernLiveRoom>(0);
        live.Visible = false;
        if (_sheet is not { Asks: false } sheet || _topAt is not null || (sheet.OnTabs ? sheet.OfTab : sheet.Row >= 0 && sheet.Row < sheet.Rows.Count ? sheet.Rows[sheet.Row] : null) is not { } row || !_aboutPlace.HasArea())
            return;
        // Its night keeps its place too, whether or not this row has anything said of it.
        if (sheet.AboutStays && _display.Size.X >= 360)
            ReadFrom = AboutFrom(sheet, 0) - 16;
        if (row.Help is { } help && !(row.Held && _display.Size.X < 360))
        {
            // It keeps its place at the foot from one of its rows to the next.
            LiveScene? scene = _display.Size.X >= 360 && live.Plays(help.Scene) ? help.Scene : null;
            float under = DrawHelp(sheet, row, help, scene?.Kept ?? 0) + 1, end = _aboutPlace.End.Y + 5;
            if (scene is null || Math.Min(scene.Tall, end - under) is not (>= LiveScene.Least and var tall))
                return;
            var place = new Rect2(_aboutPlace.Position.X, end - tall, _aboutPlace.Size.X, tall);
            (live.Scene, live.Filter, live.Position, live.Size, live.Visible) = (scene, null, place.Position, place.Size, true);
            return;
        }

        LiveScene? played = sheet.AboutStays && live.Plays(row.Scene) ? row.Scene : null;
        bool comes = played is null && sheet.AboutStays && row.SceneComes && live.Allowed, plays = played is not null || comes;
        bool pictured = plays || row.Picture is not null;
        if (row.About is not { Length: > 0 } && !pictured)
            return;
        string about = row.About ?? "";
        if (_display.Size.X < 360)
        {
            SayLines(_said, _theme.Regular, about, SmallSize, _theme.Muted, _aboutPlace, Math.Max(3, sheet.AboutLines));
            return;
        }

        // The page of one thing has its name as the heading, which is not said again.
        string title = row.AboutTitle ?? row.Name;
        bool titled = title != sheet.Heading;
        // As much is said as there is room for over what is played or shown, and no sentence is broken off.
        float over = _aboutPlace.End.Y - AboutFrom(sheet, 0) + (titled ? 0 : 12) - (plays ? (played?.Kept ?? LiveScene.KeptToCome) + 2 : pictured ? PictureKept : 0);
        int most = sheet.AboutStays ? Math.Max(2, (int)(over / 9.5f)) : pictured ? 5 : 12;
        about = WholeSentences(_theme.Regular, about, SmallSize, _aboutPlace.Size.X, most);
        int lines = LinesOf(about, _aboutPlace.Size.X, most);
        float y = AboutFrom(sheet, lines * 9.5f) - (sheet.AboutStays && !titled ? 12 : 0);
        SayLines(_said, _theme.Regular, about, SmallSize, _theme.Muted, new Rect2(_aboutPlace.Position.X, y, _aboutPlace.Size.X, lines * 9.5f), most, 9.5f);
        if (titled)
            Say(_said, _theme.Strong, Fit(_theme.Strong, title, 11, _aboutPlace.Size.X), 11, _theme.Ink, _aboutPlace.Position.X, y - 9);
        float from = y + lines * 9.5f + 7;
        if (plays && Math.Min(played?.Tall ?? LiveScene.TallToCome, _aboutPlace.End.Y + 5 - from) is >= LiveScene.Least and var tallest)
            (live.Scene, live.Filter, live.Position, live.Size, live.Visible) = (played, row.Filter, new Vector2(_aboutPlace.Position.X, from), new Vector2(_aboutPlace.Size.X, tallest), true);
        else if (row.Picture is { } shown && sheet.AboutStays)
            Picture(shown, new Rect2(_aboutPlace.Position.X, from, _aboutPlace.Size.X, _aboutPlace.End.Y - from), fromTop: true);
        else if (row.Picture is { } picture)
            Picture(picture, new Rect2(_aboutPlace.Position.X, _aboutPlace.Position.Y, _aboutPlace.Size.X, y - (titled ? 22 : 7) - _aboutPlace.Position.Y));
    }

    /// <summary>Where the first line of what is said beside the rows stands, its name over it: level with the top of the list where it stays, further up where <paramref name="tall"/> would run into the corner's buttons.</summary>
    private float AboutFrom(ModernSheet sheet, float tall) => sheet.AboutStays
        ? Math.Min(sheet.From is null ? _view.Position.Y + (_touch ? FingerRow : 16) / 2 + 9 : _aboutPlace.Position.Y + 18, _aboutPlace.End.Y + 8 - tall) : _aboutPlace.End.Y - tall;

    /// <summary>How far down the display the room for what is said beside the rows begins: on a page within another, whose heading is short, over the rows.</summary>
    private float AboutTop(ModernSheet sheet) => _display.Position.Y + (sheet.From is null ? 66 : 46);

    /// <summary>How tall a mod's own picture is shown at the least, under what is said of it.</summary>
    private const float PictureKept = 56;

    /// <summary>How far down what is said beside the rows begins, for the planet behind it to be in its night from there; past the display with nothing said.</summary>
    public float ReadFrom { get; private set; } = float.MaxValue;

    /// <summary>The room between two parts of what a row is for, and how far one line of it is under another.</summary>
    private const float HelpGap = 4.5f, HelpLine = 9.5f;

    /// <summary>
    /// What a row is for, part by part: beside the rows what it does, each of its choices on a line of its own with the one
    /// it is set to lit, and what else there is to know; under them, where there is less room, what it does and its choice.
    /// With a scene of it played under it, <paramref name="kept"/> tall, it is said shorter where it would leave that no room,
    /// and its choices are not drawn as well. Returns how far down it ends.
    /// </summary>
    private float DrawHelp(ModernSheet sheet, ModernRow row, ModernHelp help, float kept = 0)
    {
        bool beside = _display.Size.X >= 360;
        float width = _aboutPlace.Size.X, line = beside ? HelpLine : 9, gap = beside ? HelpGap : 0;
        if (beside && help.Draws is not null && kept == 0)
        {
            return DrawPictured(sheet, row, help, width);
        }

        List<List<List<HelpWord>>> parts = [.. HelpParts(row, help, beside).Select(part => HelpLines(part, width))];
        float tall = parts.Sum(part => part.Count) * line + (parts.Count - 1) * gap;
        if (beside && tall > _aboutPlace.Size.Y - kept)
        {
            // More than there is room for: what the choice it is set to does, the others by name alone.
            (parts, gap) = ([.. HelpParts(row, help, beside, brief: true).Select(part => HelpLines(part, width))], 2);
            tall = parts.Sum(part => part.Count) * line + (parts.Count - 1) * gap;
        }

        float y = beside ? AboutFrom(sheet, tall) : _aboutPlace.Position.Y;
        if (beside)
        {
            Say(_said, _theme.Strong, Fit(_theme.Strong, row.Name, 11, width), 11, _theme.Ink, _aboutPlace.Position.X, y - 9);
            ReadFrom = y - 16;
        }

        foreach (List<List<HelpWord>> part in parts)
        {
            foreach (List<HelpWord> words in part)
            {
                float x = _aboutPlace.Position.X;
                foreach (HelpWord word in words)
                {
                    Say(_said, word.Font, word.Said, SmallSize, word.Colour, x, y + SmallSize * 0.5f);
                    x += Wide(word.Font, word.Said, SmallSize) + HelpSpace;
                }

                y += line;
            }

            y += gap;
        }

        return y;
    }

    /// <summary>What a row is for whose choices are drawn: each choice's drawing with its name and a few words beside it, the one set framed. Returns how far down it ends.</summary>
    private float DrawPictured(ModernSheet sheet, ModernRow row, ModernHelp help, float width)
    {
        const float Between = 5, Beside = 7;
        Vector2 size = ModernHudPicture.Size;
        float left = _aboutPlace.Position.X, words = left + size.X + Beside;
        List<List<HelpWord>> what = HelpLines(HelpWords(help.What, _theme.Muted), width), note = HelpLines(HelpWords(help.Note ?? "", _theme.Muted), width);
        float y = AboutFrom(sheet, (what.Count + note.Count) * HelpLine + help.Choices.Length * (size.Y + Between) + 2);
        Say(_said, _theme.Strong, Fit(_theme.Strong, row.Name, 11, width), 11, _theme.Ink, left, y - 9);
        ReadFrom = y - 16;
        SayHelp(what, left, ref y);
        y += 2;
        for (int choice = 0; choice < help.Choices.Length; choice++)
        {
            (string name, string says) = help.Choices[choice];
            bool now = string.Equals(name, row.Value, StringComparison.OrdinalIgnoreCase);
            help.Draws!(_said, choice, new Vector2(left, y), now ? _theme.Ink : _theme.Muted, now ? _theme.Accent : null);
            List<List<HelpWord>> lines = [.. HelpLines(HelpWords(name, now ? _theme.Accent : _theme.Muted, name: true), width - size.X - Beside),
                .. HelpLines(HelpWords(says, now ? _theme.Ink : _theme.Muted), width - size.X - Beside)];
            float at = y + (size.Y - lines.Count * HelpLine) / 2 + 1;
            SayHelp(lines, words, ref at);
            y += size.Y + Between;
        }

        SayHelp(note, left, ref y);
        return y;
    }

    /// <summary>Says <paramref name="lines"/> from <paramref name="left"/> on, the first <paramref name="y"/> down, which is then where the next would be.</summary>
    private void SayHelp(List<List<HelpWord>> lines, float left, ref float y)
    {
        foreach (List<HelpWord> words in lines)
        {
            float x = left;
            foreach (HelpWord word in words)
            {
                Say(_said, word.Font, word.Said, SmallSize, word.Colour, x, y + SmallSize * 0.5f);
                x += Wide(word.Font, word.Said, SmallSize) + HelpSpace;
            }

            y += HelpLine;
        }
    }

    /// <summary>A word of what a row is for, as it is drawn.</summary>
    private readonly record struct HelpWord(string Said, Font Font, Color Colour);

    private string On => ModernWords.Cased(_session.Text.Get("menu_on"));

    private string Off => ModernWords.Cased(_session.Text.Get("menu_off"));

    private float HelpSpace => Wide(_theme.Regular, "a a", SmallSize) - Wide(_theme.Regular, "aa", SmallSize);

    /// <summary>How many lines what is said under the rows takes at the most, whatever the row is set to.</summary>
    private int AboutTall(ModernRow row, float width) => row.Help is not { } help ? LinesOf(row.About ?? "", width, 3)
        : HelpLines(HelpWords(help.What, _theme.Muted), width).Count
            + (help.Choices.Length > 0 ? help.Choices.Max(choice => HelpLines(HelpWords($"*{choice.Choice}* {choice.Says}", _theme.Muted), width).Count)
                : help.Note is { } note ? HelpLines(HelpWords(note.Split('\n')[0], _theme.Muted), width).Count : 0);

    private IEnumerable<List<HelpWord>> HelpParts(ModernRow row, ModernHelp help, bool beside, bool brief = false)
    {
        if (row.Held && row.About is { } held)
            yield return HelpWords(held, _theme.Warning);
        if (help.What.Length > 0)
            yield return HelpWords(help.What, _theme.Muted);
        string set = row.Mark == ModernMark.Switch ? row.On ? On : Off : row.Value;
        foreach ((string choice, string says) in help.Choices)
        {
            bool now = string.Equals(choice, set, StringComparison.OrdinalIgnoreCase);
            if (now || beside)
                yield return [.. HelpWords(choice, now ? _theme.Accent : _theme.Muted, name: true), .. brief && !now ? [] : HelpWords(says, now ? _theme.Ink : _theme.Muted)];
        }

        // Under the rows, what there is to know of a thing with no choices.
        if ((beside || help.Choices.Length == 0) && help.Note is { } note)
        {
            foreach (string part in note.Split('\n').Take(beside ? int.MaxValue : 1))
                yield return HelpWords(part, _theme.Muted);
        }
    }

    /// <summary>The words of <paramref name="said"/>, those between stars standing out.</summary>
    private List<HelpWord> HelpWords(string said, Color colour, bool name = false)
    {
        bool strong = name;
        var words = new List<HelpWord>();
        foreach (string piece in said.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            bool begins = piece.StartsWith('*'), ends = piece.TrimEnd('.', ',', ':').EndsWith('*');
            strong |= begins;
            words.Add(new HelpWord(piece.Replace("*", ""), strong ? _theme.Strong : _theme.Regular, strong && !name ? _theme.Ink : colour));
            strong &= !ends;
        }

        // A choice's name stands a little off from what is said of it.
        if (name)
            words.Add(new HelpWord("", _theme.Regular, colour));
        return words;
    }

    private List<List<HelpWord>> HelpLines(List<HelpWord> words, float width)
    {
        var lines = new List<List<HelpWord>> { new() };
        float x = 0;
        foreach (HelpWord word in words)
        {
            float wide = Wide(word.Font, word.Said, SmallSize);
            if (x > 0 && x + wide > width)
            {
                lines.Add([]);
                x = 0;
            }

            lines[^1].Add(word);
            x += wide + HelpSpace;
        }

        return lines;
    }

    // The saved games: the map of Zebes, and what is said of it.

    /// <summary>What a saved game goes by: where it was saved, or that nothing is.</summary>
    private static string NameOf(ModernRow row) => row.Save?.Place ?? row.Value;

    /// <summary>How tall a saved game stands in the list, how much taller the one chosen, and how much one closed for what tells it from the others, said under its name.</summary>
    private const float ListedTall = 28, OpenTall = 34, OpenEmpty = 18, ToldTall = 9;

    /// <summary>
    /// Stands the saved games one under another, the one chosen open to what is said of it. A pointer finds them there at
    /// once, wherever they are shown on the way, so that none runs out from under it. A page newly laid is shown so from the start.
    /// </summary>
    private void Unfold()
    {
        float y = _listedY;
        for (int index = 0; index < _rowPlaces.Count; index++)
        {
            float tall = TallOf(index, index == _sheet?.Row ? 1 : 0);
            _rowPlaces[index] = _rowPlaces[index] with { Position = new Vector2(0, y), Size = new Vector2(_rowPlaces[index].Size.X, tall) };
            y += tall;
            if (_opened.Count == index)
                _opened.Add(index == _sheet?.Row ? 1 : 0);
            // With motion reduced nothing moves: what was said goes at once, and what is said now fades in where it stands.
            else if (Still && index != _sheet?.Row)
                _opened[index] = 0;
        }
    }

    /// <summary>How tall saved game <paramref name="index"/> stands, <paramref name="open"/> so far.</summary>
    private float TallOf(int index, float open)
    {
        ModernSave? save = _sheet?.Rows[index].Save;
        bool kind = save is { Kind.Length: > 0 };
        return ListedTall + Mathf.Lerp(save is null ? 0 : ToldTall, save is null ? OpenEmpty : OpenTall + (kind ? KindStep : 0), open);
    }

    /// <summary>How much of the way left a saved game opens or closes each update: most of it at once, and there in a fifth of a second.</summary>
    private const float OpenShare = 0.26f;

    /// <summary>Opens the saved game chosen and closes the one left, both at one pace, so that those past them stand still.</summary>
    private void OpenRows()
    {
        if (_sheet is not { Cards: true } sheet)
            return;
        for (int index = 0; index < _opened.Count; index++)
        {
            float to = index == sheet.Row ? 1 : 0, now = _opened[index];
            if (now == to)
                continue;
            _opened[index] = Math.Abs(to - now) < 0.01f ? to : Mathf.Lerp(now, to, OpenShare);
            _plane.QueueRedraw();
            _pictures.QueueRedraw();
        }
    }

    /// <summary>Where saved game <paramref name="index"/> is shown, on the display's own pixels, as those over it open and close.</summary>
    private Rect2 ShownAt(int index)
    {
        if (Still)
            return _rowPlaces[index];
        float y = _listedY;
        for (int over = 0; over < index; over++)
            y += TallOf(over, _opened[over]);
        float pixel = Math.Max(1, ModernMap.ToPixels(this).Y.Length());
        return new Rect2(0, MathF.Round(y * pixel) / pixel, _rowPlaces[index].Size.X, TallOf(index, _opened[index]));
    }

    /// <summary>How far through the stretch from <paramref name="from"/> to <paramref name="to"/> <paramref name="open"/> is.</summary>
    private static float Part(float open, float from, float to) => Math.Clamp((open - from) / (to - from), 0, 1);

    /// <summary>Lights the area of the saved game chosen, and dims the one left.</summary>
    private void LightAreas()
    {
        if (_sheet is not { Cards: true } sheet)
        {
            _lights.Clear();
            return;
        }

        if (sheet.Rows[sheet.Row].Save?.Area is { } area)
            _lights.TryAdd(area, 0);
        foreach ((string lit, float light) in _lights.ToArray())
        {
            bool on = lit == sheet.Rows[sheet.Row].Save?.Area;
            float now = Math.Clamp(light + (on ? 1f / 22 : -1f / 10), 0, 1);
            if (now == light)
                continue;
            _lights[lit] = now;
            _map.QueueRedraw();
        }
    }

    private void DrawMap()
    {
        if (_sheet is not { } sheet)
            return;
        if (!sheet.Cards)
        {
            if (sheet.OnTabs && _topAt is null && sheet.Tab >= 0 && sheet.Tab < _tabPlaces.Count)
            {
                float wide = Wide(_theme.Strong, sheet.Tabs[sheet.Tab], _tabSize);
                Stand(_map, _tabPlaces[sheet.Tab].GetCenter().X - wide / 2, _tabsY, wide, RowBar);
            }

            return;
        }

        if (_mapPlace.HasArea())
            ModernMap.Draw(_map, _mapPlace, _lights, Still);
    }

    /// <summary>How far down the row a saved game's name stands, and the first line of what is said of it under that; and how far the next is under the kind of game, and under its time.</summary>
    private const float NameY = 14, FirstY = 34, KindStep = 13, LineStep = 14;

    /// <summary>
    /// What is said of a saved game that is open, under its name: how long and when it was played, and its energy. It
    /// comes a line at a time as there is room for it, sinking into its place, and is gone before the room is.
    /// </summary>
    private void DrawSaid(ModernRow row, Rect2 place, float tall)
    {
        float x = _left - _view.Position.X + NameX, y = place.Position.Y;
        // None of it before the row is taller than it stands closed.
        float closed = ListedTall + (row.Save is null ? 0 : ToldTall);
        float ShownOf(float line) => Math.Max(line - y - 1, closed + 1) is var from ? Part(tall, from, from + 12) : 0;
        float At(float line) => line - (Still ? 0 : 4 * (1 - ShownOf(line)));
        Color Faded(Color colour, float line) => colour with { A = colour.A * ShownOf(line) };
        if (ShownOf(y + FirstY) <= 0)
            return;
        if (row.Save is not { } save)
        {
            Say(_plane, _theme.Regular, Fit(_theme.Regular, row.About ?? "", 9, place.End.X - x), 9, Faded(_theme.Muted, y + FirstY), x, At(y + FirstY));
            return;
        }

        float line = y + FirstY, end = place.End.X;
        if (save.Kind.Length > 0)
        {
            line += KindStep;
        }

        Color ink = Faded(_theme.Ink, line);
        Say(_plane, _theme.Regular, save.Played, RowSize, ink, x, At(line));
        Say(_plane, _theme.Regular, Fit(_theme.Regular, save.When, RowSize, end - x), RowSize, Faded(_theme.Muted, line + LineStep), x, At(line + LineStep));

        // Energy as the game shows it, the tanks in two rows filled from the lower, each there is to find in its place, so
        // that it stands as wide in every saved game: one full, one empty, and fainter one not found.
        int across = Math.Max(TanksToFind, save.Tanks + 1) / 2;
        const float box = TankStep - TankGap;
        float from = end - across * TankStep + TankGap;
        for (int tank = 0; tank < 2 * across; tank++)
        {
            Color shade = tank < save.Full ? ink : new Color(ink, ink.A * (tank < save.Tanks ? 0.38f : 0.13f));
            Round(_plane, new Rect2(from + tank % across * TankStep, At(line) + (tank < across ? TankGap / 2 : -TankStep + TankGap / 2), box, box), shade, 0.5f);
        }

        string energy = $"{save.Energy:00}";
        Say(_plane, _theme.Strong, energy, FigureSize, ink, from - 5 - Wide(_theme.Strong, energy, FigureSize), At(line));
    }

    /// <summary>How many energy tanks the game has.</summary>
    private const int TanksToFind = 14;

    /// <summary>How far in a saved game's name stands, after its cell.</summary>
    private const float NameX = 22;

    private const int FigureSize = 9, KindSize = 8;

    /// <summary>How far under a closed saved game's name what tells it from the others stands.</summary>
    private const float ToldY = 15;

    private const float TankStep = 5, TankGap = 1.5f;

    /// <summary>The pictures of the page: each saved game's cell of the map.</summary>
    private void DrawPictures()
    {
        if (_sheet is not { } sheet || sheet.Rows.Count != _rowPlaces.Count)
            return;
        if (!sheet.Cards)
            return;

        for (int index = 0; index < _rowPlaces.Count; index++)
        {
            if (sheet.Rows[index].Save is not { } held)
                continue;
            var place = new Rect2(_left - _view.Position.X, ShownAt(index).Position.Y + NameY - 7, 14, 14);
            if (_opened[index] < 1)
                ModernMap.DrawMark(_pictures, place, held.Area, lit: false, 1);
            if (_opened[index] > 0)
                ModernMap.DrawMark(_pictures, place, held.Area, lit: true, _opened[index]);
        }
    }

    /// <summary>A saved game in the list: where it was saved, how much has been found and, where it is not open to say so, when it was saved.</summary>
    private void DrawListed(ModernRow row, Rect2 place, float open, bool chosen, bool stood)
    {
        float y = place.Position.Y + NameY, x = _left - _view.Position.X, right = place.End.X;
        // The bar and what stands on it change at once; what it leaves settles back. No word changes size.
        Color ink = chosen ? _theme.Ink : _theme.Muted.Lerp(_theme.Ink, open), named = stood ? _theme.Key : ink;
        Font font = chosen ? _theme.Strong : _theme.Regular;
        bool wide = _display.Size.X >= 360;
        int size = wide ? 11 : 10;
        if (row.Save is { } of)
        {
            // Closed, its kind and when it was saved, or how long it was played where that is not known, are said under its
            // name. The kind goes between its two places, from behind the bar and back; the rest gives way to what is said of it open.
            float gone = Still ? chosen ? 1 : 0 : open, under = x + NameX, line = y + Mathf.Lerp(ToldY, FirstY - NameY, gone), closed = 1 - Part(open, 0, 0.14f);
            if (of.Kind.Length > 0)
            {
                string kind = Fit(font, of.Kind, KindSize, right - under);
                Say(_plane, font, kind, KindSize, _theme.Muted.Lerp(_theme.Ink, open), under, line);
                under += Wide(font, kind, KindSize);
            }

            string told = (of.Kind.Length > 0 ? "  ·  " : "") + (of.When.Length > 0 ? of.When : of.Played);
            // Left off where a long kind needs the room: the saved game says it once open.
            if (!chosen && closed > 0 && under + Wide(font, told, KindSize) <= right)
                Say(_plane, font, told, KindSize, _theme.Muted with { A = _theme.Muted.A * closed }, under, line);
        }

        if (stood)
            Stand(_plane, x + NameX, y, right - x - NameX, LargeBar, _flash);
        if (row.Save is { } save)
        {
            Say(_plane, font, save.Items, 9, named, right - Wide(font, save.Items, 9), y);
            right -= Wide(_theme.Strong, "99%", 9) + 6;
        }

        else
        {
            // A new one is a thing to do, not a place left empty.
            Say(_plane, font, "+", size, ink, x + 7 - Wide(font, "+", size) / 2, y);
        }

        Say(_plane, font, Fit(font, NameOf(row), size, right - x - NameX), size, named, x + NameX, y);
    }

    private void Picture(Texture2D picture, Rect2 within, bool fromTop = false)
    {
        Vector2 size = picture.GetSize();
        if (within.Size.X < 20 || within.Size.Y < 20 || size.X <= 0 || size.Y <= 0)
            return;
        float scale = Math.Min(within.Size.X / size.X, within.Size.Y / size.Y);
        Vector2 shown = size * scale;
        _said.DrawTextureRect(picture, new Rect2(within.Position.X, fromTop ? within.Position.Y : within.End.Y - shown.Y, shown), tile: false);
    }

    private void DrawRows()
    {
        if (_sheet is not { } sheet || sheet.Rows.Count != _rowPlaces.Count)
            return;
        if (sheet.Asks)
        {
            float wide = AnswerWide(sheet.Rows[sheet.Row]);
            Stand(_plane, AnswerAt(sheet.Row) - wide / 2, _rowPlaces[sheet.Row].GetCenter().Y, wide, LargeBar, PressedOf(sheet.Row));
            for (int index = 0; index < _rowPlaces.Count; index++)
            {
                (string answer, Font font) = (sheet.Rows[index].Name, index == sheet.Row ? _theme.Strong : _theme.Regular);
                Say(_plane, font, answer, AnswerSize, index == sheet.Row ? _theme.Key : _theme.Dim, AnswerAt(index) - Wide(font, answer, AnswerSize) / 2, _rowPlaces[index].GetCenter().Y);
            }

            return;
        }

        bool onRows = !sheet.OnTabs && _topAt is null;
        if (sheet.Cards)
        {
            for (int index = 0; index < _rowPlaces.Count; index++)
                DrawSaid(sheet.Rows[index], ShownAt(index), TallOf(index, _opened[index]));
            for (int index = 0; index < _rowPlaces.Count; index++)
                DrawListed(sheet.Rows[index], ShownAt(index), _opened[index], index == sheet.Row, onRows && index == sheet.Row);
            return;
        }

        if (sheet.Words is { } said)
            SayLines(_plane, _theme.Regular, said, SmallSize, _theme.Muted, new Rect2(_inset + Pad, _wordsY, _view.Size.X - _inset - 2 * Pad - 6, 0), int.MaxValue, 9.5f);
        float pixel = Math.Max(1, ModernMap.ToPixels(this).Y.Length());
        foreach ((string words, float y) in _groups)
        {
            // Brighter than the rows it heads, with a line on to where they end.
            Say(_plane, _theme.Strong, words, RowSize, _theme.Ink, _inset + Pad, y);
            float from = _inset + Pad + Wide(_theme.Strong, words, RowSize) + 7, end = _rowPlaces[0].End.X - Pad;
            _plane.DrawRect(new Rect2(from, MathF.Round(y * pixel) / pixel, Math.Max(0, end - from), 1 / pixel), _theme.Track);
        }

        for (int index = 0; index < sheet.Rows.Count; index++)
            DrawRow(sheet, index, onRows && index == sheet.Row);
    }

    /// <summary>How much of a wide page's foot the corner's buttons take.</summary>
    private const float ButtonsTall = 14;

    /// <summary>The bar beside rows that overrun their room, saying how far down them it is.</summary>
    private void DrawBar()
    {
        if (!Scrolls)
            return;
        float room = _bar.Size.Y, tall = room * _view.Size.Y / _planeHeight, x = _bar.Size.X - 1.6f;
        Round(_bar, new Rect2(x, 0, 1.2f, room), _theme.Track with { A = _theme.Track.A * 0.5f }, 0.6f);
        Round(_bar, new Rect2(x, (room - tall) * (MostScroll > 0 ? _scroll / MostScroll : 0), 1.2f, tall), _theme.Muted, 0.6f);
    }

    private void DrawRow(ModernSheet sheet, int index, bool chosen)
    {
        (ModernRow row, Rect2 place) = (sheet.Rows[index], _rowPlaces[index]);
        float y = MiddleOf(sheet, index), right = place.End.X - Pad, x = _inset + Pad + (row.Sub ? 9 : 0);
        // On the bar everything is dark, a warning too.
        Color dim = chosen ? _theme.Key : _theme.Muted, ink = !chosen && row.Warns ? _theme.Warning : !chosen && row.Acts ? _theme.Ink : dim, track = chosen ? _theme.Key with { A = 0.28f } : _theme.Track, accent = dim;
        Font font = chosen || row.Acts ? _theme.Strong : _theme.Regular;
        if (chosen)
            Stand(_plane, x, y, sheet.Large ? Math.Min(right - x, Math.Max(ChoiceBar, Wide(font, row.Name, NameSize(sheet)))) : right - x, sheet.Large ? LargeBar : RowBar, PressedOf(index));
        // A line that only tells something is held too, and is read as any other.
        if (row.Held && row.Mark != ModernMark.None)
        {
            float shown = chosen ? 0.7f : 0.5f;
            (ink, dim, track, accent) = (ink with { A = shown }, dim with { A = shown }, track with { A = track.A * 0.6f }, accent with { A = shown });
        }

        if (row.Mark == ModernMark.Back)
        {
            Chevron(_plane, new Vector2(x + 2, y), right: false, dim);
            Say(_plane, _theme.Regular, row.Name, RowSize, dim, x + 9, y);
            return;
        }

        float taken = 0;
        switch (row.Mark)
        {
            case ModernMark.Switch:
            {
                taken = Switch(_plane, font, row.On && (!row.Held || row.HeldAsSet), ink, dim, track, accent, right, y);
                if (row.Value.Length > 0)
                    taken += 7 + Value(row, font, dim, right - taken - 7, y, place.Size.X * 0.4f);
                break;
            }

            case ModernMark.Slider:
            {
                float figure = Figure;
                Say(_plane, font, row.Value, RowSize, ink, right - Wide(font, row.Value, RowSize), y);
                Tanks(_plane, right - figure - 6 - SliderWidth, y, SliderWidth / 10, 10, Math.Clamp(row.Level, 0, 1) * 10, track, accent);
                taken = figure + 6 + SliderWidth;
                break;
            }

            case ModernMark.Key when row.Unset is { } unset:
                taken = Wide(font, unset, RowSize);
                Say(_plane, font, unset, RowSize, chosen ? dim : _theme.Dim, right - taken, y);
                break;
            case ModernMark.Key:
            {
                string key = row.Value;
                float wide = Wide(_theme.Regular, key, SmallSize) + 9;
                Round(_plane, new Rect2(right - wide, y - 5.5f, wide, 11), track, 1);
                Say(_plane, _theme.Regular, key, SmallSize, ink, right - wide + 4.5f, y);
                taken = wide;
                break;
            }

            case ModernMark.Opens:
                Chevron(_plane, new Vector2(right - 1.5f, y), right: true, dim);
                taken = 8;
                if (row.Value.Length > 0)
                    taken += Value(row, font, dim, right - 8, y, place.Size.X * 0.55f);
                break;
            case ModernMark.Choice:
                // The marks either side show where it can be stepped: on the row chosen, and on every row where a finger steps it. A held one can't be.
                bool steps = !row.Held && (chosen || _touch);
                taken = 7 + Value(row, font, chosen ? ink : dim, right - (steps ? 7 : 0), y, place.Size.X * 0.55f);
                if (steps)
                {
                    Chevron(_plane, new Vector2(right - 1.5f, y), right: true, dim);
                    Chevron(_plane, new Vector2(right - taken - 4.5f, y), right: false, dim);
                    taken += 7;
                }

                break;
            default:
                if (row.Value.Length > 0)
                    taken = Value(row, font, dim, right, y, place.Size.X * 0.62f);
                break;
        }

        if (row.Under is not { } under)
        {
            string name = Fit(font, row.Name, RowSize, right - taken - (row.Changed ? 14 : 6) - x);
            Say(_plane, font, name, RowSize, ink, x, y);
            if (row.Changed)
                _plane.DrawCircle(new Vector2(x + Wide(font, name, RowSize) + 5.5f, y), 1.5f, chosen ? _theme.Key : _theme.Accent, antialiased: true);
            return;
        }

        int size = NameSize(sheet);
        Say(_plane, font, Fit(font, row.Name, size, right - taken - 6 - x), size, ink, x, y);
        SayLines(_plane, _theme.Regular, under, UnderSize(sheet), chosen ? _theme.Muted : _theme.Dim, new Rect2(x, place.Position.Y + NameTall(sheet) + 1, right - x, 0), int.MaxValue, UnderStep(sheet));
    }

    private float Value(ModernRow row, Font font, Color colour, float right, float y, float most)
    {
        string shown = Fit(font, row.Value, RowSize, most);
        float wide = Wide(font, shown, RowSize);
        Say(_plane, font, shown, RowSize, colour, right - wide, y);
        return wide;
    }

    // The pieces everything is drawn from.

    private void Say(Control on, Font font, string words, int size, Color colour, float x, float y) => Write(on, _theme, font, words, size, colour, x, y);

    /// <summary>Words with the middle of their capitals on <paramref name="y"/>.</summary>
    internal static void Write(Control on, ModernTheme theme, Font font, string words, int size, Color colour, float x, float y) =>
        on.DrawString(font, new Vector2(x, y + size * theme.Capitals / 2), words, HorizontalAlignment.Left, -1, size, colour);

    /// <summary>A row of energy tanks from <paramref name="x"/> on, <paramref name="full"/> of them filled, the last of those as far as it goes: how the game itself shows how much there is.</summary>
    private void Tanks(Control on, float x, float y, float step, int count, float full, Color track, Color filled)
    {
        const float tall = 5.4f;
        for (int tank = 0; tank < count; tank++, x += step)
        {
            var place = new Rect2(x, y - tall / 2, step - TankGap, tall);
            float held = Math.Clamp(full - tank, 0, 1);
            if (held < 1)
                Round(on, place, track, 0.5f);
            if (held > 0.05f)
                Round(on, place with { Size = new Vector2(place.Size.X * held, tall) }, filled, 0.5f);
        }
    }

    /// <summary>A switch ending at <paramref name="right"/>: one tank, full where it is on, after the word for it. Says how wide it is.</summary>
    private float Switch(Control plane, Font font, bool on, Color ink, Color dim, Color track, Color accent, float right, float y)
    {
        string word = on ? On : Off;
        Tanks(plane, right - 5.4f, y, 6.6f, 1, on ? 1 : 0, track, accent);
        float wide = Wide(font, word, RowSize);
        Say(plane, font, word, RowSize, on ? ink : dim, right - 10 - wide, y);
        return 10 + wide;
    }

    /// <summary>Draws the row the cursor is on alone, in a strip at the foot of <paramref name="display"/>: what is left of the page while the room is seen behind it.</summary>
    internal void DrawAlone(Control on, Rect2 display)
    {
        if (_sheet is not { } sheet || sheet.Row < 0 || sheet.Row >= sheet.Rows.Count)
            return;
        ModernRow row = sheet.Rows[sheet.Row];
        const float across = 190, tall = 22;
        var strip = new Rect2(display.GetCenter().X - across / 2, display.End.Y - 14 - tall, across, tall);
        Round(on, strip.Grow(0.6f), _theme.Edge, 5.6f);
        Round(on, strip, Colors.Black, 5);
        float y = strip.GetCenter().Y, right = strip.End.X - 11;
        Say(on, _theme.Strong, row.Name, RowSize, _theme.Ink, strip.Position.X + 11, y);
        if (row.Mark == ModernMark.Switch)
        {
            Switch(on, _theme.Regular, row.On && !row.Held, _theme.Ink, _theme.Muted, _theme.Track, _theme.Accent, right, y);
            return;
        }

        Say(on, _theme.Regular, row.Value, RowSize, _theme.Ink, right - Wide(_theme.Regular, row.Value, RowSize), y);
        Tanks(on, right - Figure - 6 - SliderWidth, y, SliderWidth / 10, 10, Math.Clamp(row.Level, 0, 1) * 10, _theme.Track, _theme.Accent);
    }

    private void SayLines(Control on, Font font, string words, int size, Color colour, Rect2 place, int most, float line = 9)
    {
        float y = place.Position.Y + size * 0.5f;
        foreach (string said in Lines(font, words, size, place.Size.X, most))
        {
            Say(on, font, said, size, colour, place.Position.X, y);
            y += line;
        }
    }

    private int LinesOf(string words, float width, int most, int size = SmallSize) => Lines(_theme.Regular, words, size, width, most).Count;

    /// <summary><paramref name="words"/> broken into lines no wider than <paramref name="width"/>, cut short past the <paramref name="most"/>.</summary>
    private static List<string> Lines(Font font, string words, int size, float width, int most)
    {
        var lines = new List<string>();
        foreach (string paragraph in words.Split('\n'))
        {
            string line = "";
            foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string longer = line.Length == 0 ? word : $"{line} {word}";
                if (line.Length > 0 && Wide(font, longer, size) > width)
                {
                    lines.Add(line);
                    line = word;
                }
                else
                {
                    line = longer;
                }
            }

            if (line.Length > 0)
                lines.Add(line);
        }

        if (lines.Count > most)
        {
            lines.RemoveRange(most, lines.Count - most);
            lines[^1] = Fit(font, lines[^1] + "…", size, width);
        }

        return lines;
    }

    /// <summary>As many of the sentences of <paramref name="words"/> as take no more than <paramref name="most"/> lines; its first, where that alone takes more.</summary>
    internal static string WholeSentences(Font font, string words, int size, float width, int most)
    {
        if (Lines(font, words, size, width, int.MaxValue).Count <= most)
            return words;
        string kept = "";
        for (int at = 0; at < words.Length; at++)
        {
            bool ends = words[at] is '.' or '!' or '?' && (at + 1 == words.Length || char.IsWhiteSpace(words[at + 1]));
            if (!ends && words[at] != '\n')
                continue;
            string longer = words[..(at + 1)].TrimEnd();
            if (Lines(font, longer, size, width, int.MaxValue).Count > most)
                break;
            kept = longer;
        }

        return kept.Length > 0 ? kept : words;
    }

    internal static float Wide(Font font, string words, int size) => font.GetStringSize(words, HorizontalAlignment.Left, -1, size).X;

    /// <summary>A heading at the largest size, to <paramref name="size"/>, that it is no wider than <paramref name="width"/> at; cut short where it is even at an answer's.</summary>
    private static (string Words, int Size) Sized(Font font, string words, int size, float width)
    {
        while (size > AnswerSize && Wide(font, words, size) > width)
            size--;
        return (Fit(font, words, size, width), size);
    }

    /// <summary><paramref name="words"/>, cut short with an ellipsis where they are wider than <paramref name="width"/>.</summary>
    internal static string Fit(Font font, string words, int size, float width)
    {
        if (Wide(font, words, size) <= width)
            return words;
        string kept = words.TrimEnd('…');
        while (kept.Length > 1 && Wide(font, kept + "…", size) > width)
            kept = kept[..^1].TrimEnd();
        return kept + "…";
    }

    private static readonly Dictionary<(Color Colour, float Radius, float TopLeft, float TopRight), StyleBoxFlat> Rounds = [];

    /// <summary>A rounded box, its edge as sharp as the display's pixels go.</summary>
    internal static void Round(CanvasItem on, Rect2 place, Color colour, float radius, float? topLeft = null, float? topRight = null)
    {
        // A style box's corners are whole pixels: drawn at an eighth, so that small ones are round too.
        const float Fine = 8;
        if (!Rounds.TryGetValue((colour, radius, topLeft ?? radius, topRight ?? radius), out StyleBoxFlat? box))
        {
            box = new StyleBoxFlat { BgColor = colour, AntiAliasing = true, AntiAliasingSize = 0.3f * Fine, CornerDetail = 8 };
            box.SetCornerRadiusAll((int)MathF.Round(radius * Fine));
            box.CornerRadiusTopLeft = (int)MathF.Round((topLeft ?? radius) * Fine);
            box.CornerRadiusTopRight = (int)MathF.Round((topRight ?? radius) * Fine);
            if (Rounds.Count > 200)
                Rounds.Clear();
            Rounds[(colour, radius, topLeft ?? radius, topRight ?? radius)] = box;
        }

        on.DrawSetTransform(place.Position, 0, Vector2.One / Fine);
        on.DrawStyleBox(box, new Rect2(Vector2.Zero, place.Size * Fine));
        on.DrawSetTransform(Vector2.Zero);
    }

    /// <summary>How tall the bar is on a row or a tab, and on what is said large; and how far it stands out past the words.</summary>
    private const float RowBar = 14, LargeBar = 18, BarPad = 4.5f;

    /// <summary>The least room the bar has for words on a choice said large, and on an answer to a question: it is a place to stand, not a mark about the words.</summary>
    private const float ChoiceBar = 120, AnswerBar = 40;

    /// <summary>What marks where the cursor stands, on every page: a gold bar under the words from <paramref name="x"/> on and about <paramref name="y"/>, which are then said in <see cref="ModernTheme.Key"/>.</summary>
    private void Stand(Control on, float x, float y, float wide, float tall, float pressed = 0) =>
        Round(on, new Rect2(x - BarPad, y - tall / 2, wide + 2 * BarPad, tall).Grow(Still ? 0 : -pressed), _theme.Accent.Lerp(_theme.Ink, 0.45f * pressed), 1.5f);

    /// <summary>The room an icon takes before what stands at the far end of the top, where that is a way out.</summary>
    private static float IconRoom(ModernSide side) => side.Leaves ? 11.5f : 0;

    /// <summary>A doorway and an arrow going out of it, from <paramref name="left"/>, its left side's middle.</summary>
    private static void WayOut(CanvasItem on, Vector2 left, Color colour)
    {
        on.DrawPolyline([left + new Vector2(3, -3.2f), left + new Vector2(0.45f, -3.2f), left + new Vector2(0.45f, 3.2f), left + new Vector2(3, 3.2f)], colour, 0.9f, antialiased: true);
        Arrow(on, left + new Vector2(5.3f, 0), right: true, colour);
    }

    /// <summary>An arrow with a shaft, about <paramref name="centre"/>.</summary>
    internal static void Arrow(CanvasItem on, Vector2 centre, bool right, Color colour)
    {
        float way = right ? 1 : -1;
        on.DrawLine(centre + new Vector2(-2.6f * way, 0), centre + new Vector2(2.3f * way, 0), colour, 0.9f, antialiased: true);
        on.DrawPolyline([centre + new Vector2(0.5f * way, -2.1f), centre + new Vector2(2.6f * way, 0), centre + new Vector2(0.5f * way, 2.1f)], colour, 0.9f, antialiased: true);
    }

    internal static void Chevron(CanvasItem on, Vector2 centre, bool right, Color colour)
    {
        float way = right ? 1 : -1;
        on.DrawPolyline([centre + new Vector2(-1.3f * way, -2.6f), centre + new Vector2(1.3f * way, 0), centre + new Vector2(-1.3f * way, 2.6f)], colour, 0.9f, antialiased: true);
    }
}
