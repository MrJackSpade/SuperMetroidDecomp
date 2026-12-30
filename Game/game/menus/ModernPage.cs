using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <summary>
/// The one page every main menu is drawn as in the modern looks: a heading, tabs
/// or where it was opened from, rows with what each shows at its right end, and what the row chosen is for beside or
/// under them. The menus decide what is on it and what a press does; it draws, and says what stands where the pointer does.
/// All of it is drawn at the display's own resolution, in the standard screen's pixels.
/// </summary>
/// <remarks>
/// Its words are fitted to their room by <see cref="ModernFit"/>; how far its rows are scrolled is
/// <see cref="ModernScroll"/>'s, and the turn from one tab to another <see cref="ModernTurn"/>'s.
/// </remarks>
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

    /// <summary>The data file of what the modern menus draw that is theirs alone.</summary>
    internal const string DataFile = "menus/modern.json";

    private readonly ModernTheme _theme;
    private readonly GameSession _session;

    /// <summary>The map of Zebes' areas, beside the saved games.</summary>
    private readonly ModernMap _zebes;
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

    /// <summary>Whether a controller is held, as the input of the update last played told (<see cref="GameSession.Devices"/>): the names along the top are drawn anew as it changes.</summary>
    private bool _controllerHeld;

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
    private float _flash;

    /// <summary>How far up the rows are scrolled, where they glide to, and a finger's drag of them.</summary>
    private readonly ModernScroll _scroll = new();

    /// <summary>How wide the rows are where what the one chosen is for stands beside them, and how wide that is at the most.</summary>
    private const float ListWide = 184, AboutWide = 190;

    /// <summary>The room over the name of a group of rows, and what the name itself takes.</summary>
    internal const float GroupGap = 12, GroupNameY = 5, GroupTall = 15;

    private int _flashed = -1;

    /// <summary>The turn from one tab to another, as it is counted and shown.</summary>
    private readonly ModernTurn _turn;

    private int? _hoveredTab, _hoveredLink;

    public ModernPage(GameSession session, ModernTheme theme)
    {
        _session = session;
        _theme = theme;
        ModernMenuData data = session.Content.Data<ModernMenuData>(DataFile);
        _zebes = new ModernMap(data.Map);
        _turn = new ModernTurn(data.Turn);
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
        (ModernSheet? was, int? way) = (_sheet, _turn.TakeTold());
        _sheet = sheet;
        if (!IsInsideTree())
            return;
        if (was is not { Tabs.Count: > 0 } || sheet.Tabs.Count == 0)
            ShowTurned(_turn.Updates);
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
    public void Turns(int way) => _turn.Tell(way);

    /// <summary>Turns from the rows shown to another tab's: they go the way it is turned, and the others come after them.</summary>
    private void Turn(int way)
    {
        (_plane, _planeGone, _said, _saidGone) = (_planeGone, _plane, _saidGone, _said);
        _turn.Begin(way);
        _goneAt = _view.Position + _planeGone.GetParent<Control>().Position;
        _plane.Visible = _said.Visible = _planeGone.Visible = _saidGone.Visible = true;
        ShowTurned(1);
    }

    /// <summary>Shows the turn from one tab to another <paramref name="updates"/> after it began; with motion reduced the rows only fade.</summary>
    private void ShowTurned(int updates) => _turn.Show(updates, this, _plane, _said, _planeGone, _saidGone, _bar, Still);

    /// <summary>Plays one update: the rows glide to where they go, and the map's areas light.</summary>
    public void Step()
    {
        foreach (Control said in (Control[])[_said, _saidGone])
            said.GetChild<ModernLiveRoom>(0).Step();
        if (_sheet is null || !IsInsideTree())
            return;
        if (_controllerHeld != _session.Devices.Held is not null)
        {
            _controllerHeld = _session.Devices.Held is not null;
            _links.QueueRedraw();
        }

        if (!LaidAs(_sheet) || Room != _display || _touchNow != _touch)
        {
            Lay(fresh: false);
            Redraw();
        }

        float was = _scroll.At;
        Glide(0.38f);
        LightAreas();
        OpenRows();
        if (_turn.Turning)
            ShowTurned(_turn.Since + 1);
        if (_flash > 0)
        {
            _flash = Math.Max(0, _flash - 1f / TapFlash.Updates);
            _plane.QueueRedraw();
        }

        if (was != _scroll.At)
            ShowScroll();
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
        Rect2 place = parent.AffineInverse() * _view.GetGlobalTransformWithCanvas() * (_rowPlaces[row] with { Position = _rowPlaces[row].Position - new Vector2(0, _scroll.At) });
        (entry.Position, entry.Size) = (place.Position, place.Size);
    }

    /// <summary>Scrolls the rows by <paramref name="by"/>, on a page with none to choose.</summary>
    public void Nudge(float by) => _scroll.Nudge(by, MostScroll);

    /// <summary>A bar of how far work has come, as the look draws its sliders.</summary>
    public static void Dress(ProgressBar bar)
    {
        ModernTheme theme = ModernTheme.Now;
        bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = theme.Track });
        bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = theme.Accent });
        bar.AddThemeFontSizeOverride("font_size", 1);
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
        AskTouch();
        Engine.Input.Controllers.Changed += AskTouch;
    }

    /// <inheritdoc/>
    public override void _ExitTree() => Engine.Input.Controllers.Changed -= AskTouch;

    private void AskTouch()
    {
        _controllerHeld = _session.Devices.Held is not null;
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
        float up = MathF.Round(_scroll.At * pixel) / pixel;
        (float from, float to) = _scroll.Whole(_sheet, _rowPlaces, _groups, _view.Size.Y, MostScroll);
        from = Math.Max(0, from - up);
        Control cut = _plane.GetParent<Control>();
        (cut.Position, cut.Size) = (new Vector2(0, from), new Vector2(_view.Size.X, Math.Clamp(to - up, from, _view.Size.Y) - from));
        _plane.Position = new Vector2(_plane.Position.X, -up - from);
        _bar.QueueRedraw();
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
