using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;

namespace Game.Menus;

/// <summary>
/// The menu of mods (<see cref="ModsMode"/>) in the look of the Godot game's own menus (<see cref="OptionsMenuLook"/>):
/// INSTALLED, BROWSE and REPOSITORIES on a first page, each with how many it holds at the right of their block in the
/// small lettering, and under a rule beneath them what the row the cursor is on holds. The pages under it stand in the
/// pause screen's options frame (<see cref="OptionsPieces"/>), the path to each at its top, their rows in the small
/// lettering, what the row chosen does under a rule beneath them, and their buttons in the corner; where the frame is
/// wide, the picture of the mod the page is of, or the cursor is on, stands at the right of the rows with what its
/// manifest says, and where it is narrow, under a mod's name on its own pages.
/// </summary>
public partial class PlainModsMode : ModsMode
{
    /// <summary>How far apart the first page's lines stand.</summary>
    private const int LineStep = 10;

    /// <summary>
    /// The frame of the pages under the first: where its middle stands across, as the pause screen's options frame's does;
    /// how far above the corner's words its foot stands; and how wide it must be for a mod's picture to stand at the
    /// right of the rows.
    /// </summary>
    private const int Middle = OptionsMenuLook.ScreenWidth / 2, FootRoom = 3, WideFrom = 320;

    /// <summary>
    /// Within the frame: where the path stands in from its left and down from its top, and the rule under it; where the
    /// rows begin across and end in from the right, and down; the room a row takes, a rule before one, a group's heading,
    /// and a line of words.
    /// </summary>
    private const int PathX = 14, PathY = 10, RuleY = 20, RowsX = 10, RowsEnd = 12, RowsY = 28, RowStep = 11, RuleRoom = 6,
        GroupRoom = 12, GroupGap = 4, WordsStep = 9;

    /// <summary>How tall the bar of a download's progress is, under the words beneath the rows.</summary>
    private const int MeasureHeight = 6;

    /// <summary>A mod's picture at the right of the rows, and as it stands under its name where the frame is narrow.</summary>
    private const int PictureWidth = 144, PictureHeight = 81, SmallPictureWidth = 96, SmallPictureHeight = 54;

    /// <summary>How tall the strip over a picture's foot stands, that says which of a mod's pictures it is.</summary>
    private const int StripHeight = 11;

    /// <summary>What the frame's inside is filled with, so its words stand clear of the backdrop, which shows dimly through.</summary>
    private static readonly Color Ground = new(0, 0, 0, 0.8f);

    /// <summary>What the pages are laid on; null until they are shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>What points at the row it is on, hidden over a preview; null until the pages are shown.</summary>
    private CinematicSprite? _cursor;

    /// <summary>The rows of the page shown, as laid out; null until the first is.</summary>
    private MenuRows? _rows;

    /// <summary>The heading of the page shown; null over a preview.</summary>
    private Control? _heading;

    private readonly List<Control> _lines = [];

    /// <summary>
    /// The pieces of the pause screen's options page: its lettering of its rows and its colours, which the first page's
    /// counts and words are written in, and its frame, which the pages under it are drawn in.
    /// </summary>
    private OptionsPieces? _pieces;

    /// <summary>A page under the first as it is drawn, in the frame; null on the first page and the pictures'.</summary>
    private Control? _framed;

    /// <summary>Where each row of a page in the frame stands, by its place among the rows, of those shown.</summary>
    private readonly Dictionary<int, Rect2> _places = [];

    /// <summary>The lettering of the game's messages, whose glyphs of L and R mark the strip over a mod's picture.</summary>
    private MessageLettering? _lettering;

    /// <summary>The preview picture shown; null while none is.</summary>
    private TextureRect? _picture;

    /// <summary>The buttons in the corner.</summary>
    private CornerButtons? _corner;

    /// <summary>The first line of a mod's description its DETAILS page shows, and whether that page was the one shown last.</summary>
    private int _detailsAt;
    private bool _onDetails;

    /// <summary>The menu, opening on the page of the mod <paramref name="opens"/> where it is installed, <paramref name="back"/> what going back from it leads to.</summary>
    internal PlainModsMode(string? opens = null, Func<GameMode>? back = null) : base(opens, back) { }

    /// <inheritdoc/>
    private protected override bool InCapitals => true;

    /// <inheritdoc/>
    private protected override Color LitColour => (_pieces ?? throw NotShown()).Lit;

    /// <inheritdoc/>
    private protected override Color MutedColour => (_pieces ?? throw NotShown()).Dim;

    /// <inheritdoc/>
    private protected override CornerButtons Corner => _corner ?? throw NotShown();

    /// <inheritdoc/>
    private protected override string OptionName(string name) => name.ToUpperInvariant();

    /// <inheritdoc/>
    private protected override string Cased(string name, ReadOnlySpan<(string Placeholder, string Words)> fills) => Session.Text.Get(name, fills);

    /// <inheritdoc/>
    private protected override void Lay()
    {
        _pieces = new OptionsPieces(Session, PauseScreen.OptionsDressOf(Session.Content));
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, _data ?? throw NotShown(), depth: 10);
        (_layer, _cursor) = (layer, cursor);
        layer.AddChild(_measure);
        _corner = new CornerButtons(Session, goesBack: true);
        _lettering = CornerButtons.LetteringOf(Session);
        layer.AddChild(_corner);
    }

    /// <inheritdoc/>
    private protected override void Animate() => (_cursor ?? throw NotShown()).Step();

    /// <inheritdoc/>
    private protected override void ScrollDetails(int by)
    {
        _detailsAt = Math.Max(0, _detailsAt + by);
        ShowFramed();
    }

    /// <inheritdoc/>
    private protected override LineEdit AddEntry(string name, string typed)
    {
        LineEdit entry = OptionsMenuLook.Entry(Session.Content, name, 0, 0, 0);
        (entry.Modulate, entry.MouseFilter) = (Colors.Transparent, Control.MouseFilterEnum.Ignore);
        entry.Text = typed.Capitals(InCapitals);
        entry.CaretColumn = entry.Text.Length;
        (_layer ?? throw NotShown()).AddChild(entry);
        return entry;
    }

    /// <inheritdoc/>
    private protected override void Redraw() => ShowFramed();

    /// <inheritdoc/>
    private protected override void ShowChoice() => PlaceCursor();

    /// <inheritdoc/>
    private protected override void ShowSaid() => ShowLines();

    /// <summary>The first page under its heading in the menus' look; the pictures over the whole screen; any other in the frame.</summary>
    /// <inheritdoc/>
    private protected override void ShowPage()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        _picture?.QueueFree();
        _picture = null;
        _heading?.QueueFree();
        _heading = null;
        _rows?.QueueFree();
        _rows = null;
        _framed?.QueueFree();
        _framed = null;
        _places.Clear();
        foreach (Control line in _lines)
            line.QueueFree();
        _lines.Clear();
        (_cursor ?? throw NotShown()).Visible = _page == Page.Top;
        if (_page == Page.Details && !_onDetails)
            _detailsAt = 0;
        _onDetails = _page == Page.Details;
        if (_page != Page.Top)
        {
            if (_page == Page.Preview)
                ShowPreview();
            else
                ShowFramed();
            return;
        }

        ShowCorner();
        _heading = OptionsMenuLook.Heading(Session, _data ?? throw NotShown(), HeadingOf(Page.Top), 0, OptionsMenuLook.ScreenWidth);
        layer.AddChild(_heading);
        _rows = OptionsMenuLook.Rows(Session.Content, [.. _shown.Select(each => new MenuRows.Row(RowWords(each)))], OptionsMenuLook.NameX, null);
        layer.AddChild(_rows);
        PlaceCursor();
    }

    /// <summary>
    /// Draws the page shown in the pause screen's options frame (<see cref="OptionsPieces"/>), as wide as the display lets
    /// it be, from its top down to the corner's words: the path to the page at its top, over a rule; on a mod's page its
    /// name large; a mod's first picture and what its manifest says, at the right of the rows where the frame is wide, and
    /// under the name where it is not, a list showing the mod the cursor is on; the rows in the small lettering, the row
    /// chosen on a band, values at the right; and under a rule, what was said or what the row chosen does, and the entry
    /// while words are asked for and the bar while a download runs. Rows the frame has no room for scroll, marked above
    /// and below; on DETAILS, its description scrolls.
    /// </summary>
    private void ShowFramed()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        OptionsPieces pieces = _pieces ?? throw NotShown();
        _framed?.QueueFree();
        _places.Clear();
        var root = _framed = new Control { Name = "Framed", MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.AddChild(root);
        layer.MoveChild(root, _measure.GetIndex());
        ShowCorner();

        const int Cell = OptionsPieces.Cell;
        Rect2 display = ScreenLayer.WholeDisplayAround(root);
        int reach = Math.Max(Middle, (int)((Middle - display.Position.X) / Cell) * Cell);
        int left = Middle - reach, width = 2 * reach, top = (int)Math.Floor(Math.Min(0, display.Position.Y));
        int height = (CornerButtons.FootWordsY(display) - FootRoom - top) / Cell * Cell, bottom = top + height - Cell - 2;
        root.AddChild(OptionsPieces.Rect("Ground", new Rect2I(left + 4, top + 4, width - 8, height - 8), Ground));
        // Its edges only: the grid the pause frame's middle holds would show through behind every row.
        NinePatchRect frame = pieces.Frame(new Rect2I(left, top, width, height));
        frame.DrawCenter = false;
        root.AddChild(frame);

        // The path, losing its start where it is too long; a mod's own pages have their name large under it instead.
        bool modPage = PageOfMod() is Page.InstalledMod or Page.Offered;
        List<string> path = [.. PathOf(_page)];
        if (modPage)
            path.RemoveAt(path.Count - 1);
        const string Between = "  >  ";
        int pathRoom = width - 2 * PathX - 2 * RowsX - 8;
        while (path.Count > 1 && OptionsPieces.WidthOf(pieces.Headings, string.Join(Between, path)) > pathRoom)
            path.RemoveAt(0);
        root.AddChild(pieces.Written("Path", OptionsPieces.Squeezed(pieces.Headings, string.Join(Between, path), pathRoom), pieces.Headings, pieces.White, left + PathX, top + PathY));
        root.AddChild(OptionsPieces.Rect("PathRule", new Rect2I(left + 8, top + RuleY, width - 16, 1), pieces.GroupWords));

        int x0 = left + RowsX, x1 = left + width - RowsEnd, y = top + RowsY;
        // The mod's picture and facts only where they are drawn: a mod offered's pictures are downloaded to be shown.
        string? heading = modPage ? HeadingOf(_page) : null;
        bool wide = width >= WideFrom && PageOfMod() != Page.Repositories;
        ModLook? mod = wide || heading is not null ? ModShown() : null;
        if (wide && (mod is not null || modPage))
        {
            int px = x1 - PictureWidth;
            AddPicture(root, mod, px, y, PictureWidth, PictureHeight);
            if (mod is not null && _page != Page.Details)
                AddFacts(root, mod, px, y + PictureHeight + 8, PictureWidth, bottom, described: modPage);
            x1 = px - RowsX;
            if (heading is not null)
            {
                AddHeading(root, heading, x0 + 4, y, x1);
                y += 24;
            }
        }
        else if (heading is not null)
        {
            AddHeading(root, heading, x0 + 4, y, x1);
            y += 20;
            int px = x0 + 4, fx = px + SmallPictureWidth + 8;
            AddPicture(root, mod, px, y, SmallPictureWidth, SmallPictureHeight);
            int factsEnd = mod is null ? y : AddFacts(root, mod, fx, y, x1 - fx, bottom, described: false);
            y = Math.Max(y + SmallPictureHeight, factsEnd) + 8;
        }

        // The rows that fit above the words under them, the one chosen as near their middle as the rows let it be.
        bool details = _page == Page.Details;
        IReadOnlyList<RowLook> looks = details ? DetailLooks() : [.. _shown.Select((each, at) => LookOf(each, at))];
        int chosen = details ? -1 : _row;
        string words = details ? (ManifestShown()?.Description ?? "").Capitals(InCapitals) : _said ?? RowAbout(_shown[_row]) ?? "";
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(pieces.Rows, words, x1 - x0 - 12);
        int asked = _measure.Visible ? 1 : 0;
        int wordsRoom = details ? 2 * WordsStep + 10 : lines.Count + asked > 0 ? (lines.Count + asked) * WordsStep + 10 : 0;
        int fit = looks.Count, first;
        while (true)
        {
            first = Math.Clamp(chosen - fit / 2, 0, looks.Count - fit);
            if (fit <= 1 || HeightOf(looks, first, fit) <= bottom - y - wordsRoom)
                break;
            fit--;
        }

        int at = y;
        for (int j = 0; j < fit; j++)
        {
            int i = first + j;
            RowLook look = looks[i];
            if (look.Ruled && j > 0)
            {
                at += RuleRoom;
                root.AddChild(OptionsPieces.Rect($"Rule{i}", new Rect2I(x0 - 2, at - 4, x1 - x0 + 6, 1), pieces.Rule));
            }

            if (look.Group is { } group && (j == 0 || looks[i - 1].Group != group))
            {
                at += j > 0 ? GroupGap : 0;
                pieces.AddGroupHeading(root, group, x0 + 4, at, x1 + 2);
                at += GroupRoom;
            }

            var place = new Rect2I(x0 - 2, at - 2, x1 - x0 + 6, RowStep);
            if (!details)
                _places[i] = place;
            if (i == chosen)
                root.AddChild(OptionsPieces.Rect("Band", place, pieces.Band));
            AddRow(root, look, i == chosen, x0, x1, at, i);
            at += RowStep;
        }

        // Under a rule, the words; DETAILS shows as much of its description as fits, from where it was scrolled to.
        bool above = first > 0, below = first + fit < looks.Count;
        if (details)
        {
            int room = Math.Max(1, (bottom - at - 8) / WordsStep);
            _detailsAt = Math.Clamp(_detailsAt, 0, Math.Max(0, lines.Count - room));
            (above, below) = (_detailsAt > 0, _detailsAt + room < lines.Count);
            lines = [.. lines.Skip(_detailsAt).Take(room)];
        }

        if (lines.Count + asked > 0)
            root.AddChild(OptionsPieces.Rect("WordsRule", new Rect2I(x0 - 2, at + 1, x1 - x0 + 6, 1), pieces.Rule));
        for (int k = 0; k < lines.Count; k++)
            root.AddChild(pieces.Written($"Line{k}", lines[k], pieces.Rows, pieces.Dim, x0 + 4, at + 8 + k * WordsStep));
        int after = at + 8 + lines.Count * WordsStep;
        if (_typing?.Entry is { } entry && _places.TryGetValue(_row, out Rect2 asking))
            (entry.Position, entry.Size) = (asking.Position, asking.Size);

        (_measure.Position, _measure.Size) = (new Vector2(x0 + 4, after), new Vector2(x1 - x0 - 8, MeasureHeight));
        int middle = (x0 + x1) / 2;
        if (above)
            AddMark(root, pieces.ScrollUp, middle, details ? at + 1 : y - 8);
        if (below)
            AddMark(root, pieces.ScrollDown, middle, details ? after - 4 : at + 1);
    }

    /// <summary>How tall <paramref name="count"/> rows of <paramref name="looks"/> from <paramref name="first"/> stand, with the rules and the groups' headings among them.</summary>
    private static int HeightOf(IReadOnlyList<RowLook> looks, int first, int count)
    {
        int height = 0;
        for (int j = 0; j < count; j++)
        {
            RowLook look = looks[first + j];
            height += RowStep + (look.Ruled && j > 0 ? RuleRoom : 0);
            if (look.Group is not null && (j == 0 || looks[first + j - 1].Group != look.Group))
                height += (j > 0 ? GroupGap : 0) + GroupRoom;
        }

        return height;
    }

    /// <summary>
    /// Writes <paramref name="look"/>, row <paramref name="at"/>, its top at <paramref name="y"/> between
    /// <paramref name="x0"/> and <paramref name="x1"/>: its name lit where it is chosen and dim where it is held; its value
    /// at the right, ON green, lit where the row is chosen; a second value before it, lit where it is an update.
    /// </summary>
    private void AddRow(Control root, RowLook look, bool chosen, int x0, int x1, int y, int at)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        int end = x1;
        if (look.Value is { } value)
        {
            int room = Math.Max((x1 - x0) / 2, x1 - x0 - 16 - OptionsPieces.WidthOf(pieces.Rows, look.Name));
            value = OptionsPieces.Squeezed(pieces.Rows, value, room);
            Color colour = look.Held ? pieces.Dim : look.Tone == Tone.On ? pieces.On : chosen ? pieces.Lit : look.Tone switch { Tone.Lit => pieces.Lit, Tone.Dim => pieces.Dim, _ => pieces.White };
            end = x1 - OptionsPieces.WidthOf(pieces.Rows, value);
            root.AddChild(pieces.Written($"Value{at}", value, pieces.Rows, colour, end, y));
        }

        if (look.Second is { } second)
        {
            end = x1 - 28 - OptionsPieces.WidthOf(pieces.Rows, second);
            root.AddChild(pieces.Written($"Second{at}", second, pieces.Rows, look.SecondLit ? pieces.Lit : pieces.Dim, end, y));
        }

        Color named = look.Held ? pieces.Dim : chosen ? pieces.Lit : pieces.White;
        root.AddChild(pieces.Written($"Name{at}", OptionsPieces.Squeezed(pieces.Rows, look.Name, end - x0 - 12), pieces.Rows, named, x0 + 4, y));
    }

    /// <summary>A scroll mark of <paramref name="rows"/>, its middle at <paramref name="x"/>, on black that cuts the line at <paramref name="y"/> under it.</summary>
    private void AddMark(Control root, string[] rows, int x, int y)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        int markX = x - rows[0].Length / 2;
        root.AddChild(OptionsPieces.Rect("Cut", new Rect2I(markX - 2, y - 1, rows[0].Length + 4, rows.Length), Colors.Black));
        root.AddChild(pieces.Dots("Mark", rows, markX, y - 1));
    }

    /// <summary>A mod's page's heading, its name, in the large lettering at (<paramref name="x"/>, <paramref name="y"/>), shortened to end by <paramref name="end"/>.</summary>
    private void AddHeading(Control root, string heading, int x, int y, int end) =>
        root.AddChild(OptionsMenuLook.Words(Session.Content, "Heading", OptionsPieces.Shortened(heading, (end - x) / OptionsMenuLook.CellWidth), OptionsMenuLook.Lettering.Large, x, y));

    /// <summary>
    /// A mod's picture L and R turned to, in <paramref name="width"/> by <paramref name="height"/> at
    /// (<paramref name="x"/>, <paramref name="y"/>) inside a rule, as it is or enlarged the most whole number of times that
    /// fits, one larger than that by its middle, as the page of previews shows it (<see cref="ShowPreview"/>), and never
    /// scaled down; NO PICTURE where it has none, or none yet; over its foot,
    /// where the mod has more than one, a strip with L at its left, which of how many it is in its middle and R at its right.
    /// </summary>
    private void AddPicture(Control root, ModLook? mod, int x, int y, int width, int height)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        root.AddChild(OptionsPieces.Rect("PictureEdge", new Rect2I(x - 1, y - 1, width + 2, height + 2), pieces.Rule));
        root.AddChild(OptionsPieces.Rect("PictureGround", new Rect2I(x, y, width, height), Colors.Black));
        if (mod?.Picture is { } picture)
        {
            int times = Math.Max(1, Math.Min(width / picture.GetWidth(), height / picture.GetHeight()));
            root.AddChild(new TextureRect
            {
                Name = "Picture", Texture = picture, TextureFilter = CanvasItem.TextureFilterEnum.Nearest, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepCentered, ClipContents = true, Position = new Vector2(x, y),
                Scale = new Vector2(times, times), Size = new Vector2(width, height) / times,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }
        else
        {
            string none = Said("mods_no_picture");
            root.AddChild(pieces.Written("NoPicture", none, pieces.Headings, pieces.Dim, x + (width - OptionsPieces.WidthOf(pieces.Headings, none)) / 2, y + height / 2 - 4));
        }

        if (mod is not { Pictures: > 1 })
            return;
        int strip = y + height - StripHeight;
        root.AddChild(OptionsPieces.Rect("Strip", new Rect2I(x, strip, width, StripHeight), new Color(0, 0, 0, 0.8f)));
        string count = Said("mods_preview_count", ("at", $"{mod.At + 1}"), ("count", $"{mod.Pictures}"));
        root.AddChild(pieces.Written("Count", count, pieces.Headings, pieces.White, x + (width - OptionsPieces.WidthOf(pieces.Headings, count)) / 2, strip + 1));
        TitleMark mark = CornerButtons.MarkNow();
        foreach ((string control, bool left) in new[] { (Data.Controls.L, true), (Data.Controls.R, false) })
        {
            (Node2D cap, Rect2 area, _) = CornerButtons.Lay(Session, _lettering, null, control, "", mark, 0, strip + 1);
            cap.Position = new Vector2(left ? x + 2 - area.Position.X : x + width - 2 - area.End.X + CornerButtons.MarkGap, 0);
            root.AddChild(cap);
        }
    }

    /// <summary>
    /// Writes what <paramref name="mod"/>'s manifest says from (<paramref name="x"/>, <paramref name="y"/>), wrapped to
    /// <paramref name="width"/> and down to <paramref name="bottom"/>: where <paramref name="described"/>, what it does in
    /// three lines at most; its maker; that an update of it is offered, lit; what is wrong with it, lit; and that
    /// it changes play. Gives where the words end down.
    /// </summary>
    private int AddFacts(Control root, ModLook mod, int x, int y, int width, int bottom, bool described)
    {
        const int Most = 3;
        OptionsPieces pieces = _pieces ?? throw NotShown();
        var facts = new List<(string Words, Color Colour)>();
        if (described && mod.Manifest.Description is { Length: > 0 } description)
        {
            IReadOnlyList<string> said = OptionsPieces.Wrapped(pieces.Rows, description.Capitals(InCapitals), width);
            for (int at = 0; at < Math.Min(said.Count, Most); at++)
                facts.Add((at == Most - 1 && said.Count > Most ? OptionsPieces.Squeezed(pieces.Rows, $"{said[at]} {said[at + 1]}", width) : said[at], pieces.White));
            facts.Add(("", pieces.White));
        }

        if (mod.Manifest.Author is { Length: > 0 } author)
            facts.Add((Said("mods_author", ("author", author.Capitals(InCapitals))), pieces.Dim));
        if (mod.Updates)
            facts.Add((UpdateOffered(), pieces.Lit));
        facts.AddRange(mod.Wrong.Select(wrong => (wrong, pieces.Lit)));
        if (mod.ChangesPlay)
            facts.Add((Said("mods_changes_play"), pieces.White));
        facts.AddRange(mod.Met.Select(met => (met, pieces.White)));
        foreach ((string words, Color colour) in facts)
        {
            if (words.Length == 0)
            {
                y += 4;
                continue;
            }

            foreach (string line in OptionsPieces.Wrapped(pieces.Rows, words, width))
            {
                if (y + OptionsPieces.Cell > bottom)
                    return y;
                root.AddChild(pieces.Written("Fact", line, pieces.Rows, colour, x, y));
                y += WordsStep;
            }
        }

        return y;
    }

    /// <summary>
    /// The path to <paramref name="page"/> from the first page: MODS, then each page on the way, its own heading last,
    /// as a mod's page is MODS &gt; INSTALLED &gt; its name.
    /// </summary>
    private IEnumerable<string> PathOf(Page page) => page switch
    {
        Page.Top => [HeadingOf(page)],
        Page.Installed or Page.Browse or Page.Repositories => [.. PathOf(Page.Top), HeadingOf(page)],
        Page.InstalledMod => [.. PathOf(Page.Installed), HeadingOf(page)],
        Page.Offered => [.. PathOf(Page.Browse), HeadingOf(page)],
        Page.Ask => [.. PathOf(_askFrom), HeadingOf(page)],
        _ => [.. PathOf(_from), HeadingOf(page)],
    };

    /// <summary>The words a row of the first page is named by.</summary>
    private string RowWords(Row row) => Said(row.Act switch
    {
        Act.Installed => "mods_installed_list",
        Act.Browse => "mods_browse",
        _ => "mods_repositories",
    });

    /// <summary>
    /// Shows the preview picture reached over the whole screen, as it is or enlarged the most whole number of times that
    /// fits, one larger than the screen by its middle; the corner says which of how many it is.
    /// </summary>
    private protected override void ShowPreview()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        ShowCorner();
        Image image = _preview.Pictures[_preview.At];
        int times = Math.Max(1, Math.Min(OptionsMenuLook.ScreenWidth / image.GetWidth(), OptionsMenuLook.ScreenHeight / image.GetHeight()));
        Vector2I size = image.GetSize() * times;
        // Turning to another picture shows it in the place of the one before.
        if (_picture is null)
        {
            _picture = new TextureRect
            {
                Name = "Preview", TextureFilter = CanvasItem.TextureFilterEnum.Nearest, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale,
            };
            layer.AddChild(_picture);
        }

        (_picture.Texture, _picture.Size) = (ImageTexture.CreateFromImage(image), size);
        _picture.Position = new Vector2((OptionsMenuLook.ScreenWidth - size.X) / 2, (OptionsMenuLook.ScreenHeight - size.Y) / 2);
    }

    /// <summary>The row the pointer is on, of those shown; none where it is on none.</summary>
    private protected override int? RowAt(Pointer pointer)
    {
        if (_page == Page.Top)
            return (_rows ?? throw NotShown()).RowAt(pointer);
        if (_framed is not { } framed || !framed.IsVisibleInTree() || pointer.On(framed) is not { } at)
            return null;
        foreach ((int row, Rect2 place) in _places)
        {
            if (place.HasPoint(at))
                return row;
        }

        return null;
    }

    /// <summary>Flashes <paramref name="row"/>, taken by a tap, over its place (#4838).</summary>
    private protected override void Flash(int row)
    {
        if (_page == Page.Top)
            (_rows ?? throw NotShown()).Flash(row);
        else if (_framed is { } framed && _places.TryGetValue(row, out Rect2 place))
            TapFlash.Over(framed, place);
    }

    /// <summary>Places the cursor on the row chosen: on the first page, Samus's helmet beside it; on a page in the frame, the band behind it, as the page is drawn again.</summary>
    private void PlaceCursor()
    {
        if (_page != Page.Top)
        {
            ShowFramed();
            return;
        }

        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = (_rows ?? throw NotShown()).Choose(_row);
        cursor.ShowPlace();
        ShowLines();
    }

    /// <summary>
    /// Writes what was last said, or else what the row the cursor is on is: on the first page, under its rows with how
    /// many each holds; on a page in the frame, under its
    /// rows, as it is drawn again.
    /// </summary>
    private void ShowLines()
    {
        ScreenLayer layer = _layer ?? throw NotShown();
        foreach (Control line in _lines)
            line.QueueFree();
        _lines.Clear();
        if (_page == Page.Top)
        {
            ShowCounts(layer);
            return;
        }

        if (_page != Page.Preview)
            ShowFramed();
    }

    /// <summary>Where the first page's rows' block ends across: past its longest name by <see cref="CountRoom"/>, within the screen.</summary>
    private const int CountRoom = 56, BlockMargin = 8;

    /// <summary>How far down a row's count stands from its slot's top, and the room between the last row's slot and the rule under the rows.</summary>
    private const int CountDown = 6, RuleDown = 2, AboutDown = 8;

    /// <summary>
    /// Lays on the first page, at its rows' block's right, how many each row holds in the small lettering, lit on the row
    /// the cursor is on and where an update waits, and dim on the rest; INSTALLED's with an up arrow and how many of the
    /// mods installed have an update offered. Under the rows, a rule as wide as the block, and under it, wrapped to
    /// its width and dim, what was last said, or else what the row the cursor is on holds.
    /// </summary>
    private void ShowCounts(ScreenLayer layer)
    {
        OptionsPieces pieces = _pieces ?? throw NotShown();
        Font small = pieces.Rows;
        int right = Math.Min(OptionsMenuLook.ScreenWidth - BlockMargin,
            OptionsMenuLook.NameX + _shown.Max(each => RowWords(each).Length) * OptionsMenuLook.CellWidth + CountRoom);
        int updates = Mods.All.Count(installed => (_offered ?? []).Any(offered => offered.Id == installed.Id && IsUpdate(offered, installed)));
        for (int at = 0; at < _shown.Length; at++)
        {
            string? count = _shown[at].Act switch
            {
                Act.Installed => updates > 0 ? $"{Mods.All.Count}  {Said("mods_update_offered", ("name", $"{updates}"))}" : $"{Mods.All.Count}",
                Act.Browse => _offered?.Count.ToString(System.Globalization.CultureInfo.InvariantCulture),
                _ => $"{Repositories().Count()}",
            };
            if (count is null)
                continue;
            bool lit = at == _row || (_shown[at].Act == Act.Installed && updates > 0);
            Add(pieces.Written($"Count{at}", count, small, lit ? pieces.Lit : pieces.Dim, right - OptionsPieces.WidthOf(small, count), OptionsMenuLook.PageFirstRowY + at * OptionsMenuLook.RowStep + CountDown));
        }

        int ruleY = OptionsMenuLook.PageFirstRowY + _shown.Length * OptionsMenuLook.RowStep + RuleDown;
        Add(new ColorRect
        {
            Name = "Rule", Color = pieces.Rule, MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(OptionsMenuLook.NameX, ruleY), Size = new Vector2(right - OptionsMenuLook.NameX, 1),
        });
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(small, _said ?? AboutOf(_shown[_row].Act, updates), right - OptionsMenuLook.NameX);
        for (int at = 0; at < lines.Count; at++)
            Add(pieces.Written($"Line{at}", lines[at], small, pieces.Dim, OptionsMenuLook.NameX, ruleY + AboutDown + at * LineStep));

        void Add(Control part)
        {
            layer.AddChild(part);
            _lines.Add(part);
        }
    }

    /// <summary>What a row of the first page holds, with how many updates wait on INSTALLED where any do.</summary>
    private string AboutOf(Act act, int updates) => act switch
    {
        Act.Installed => updates switch
        {
            0 => Said("mods_about_installed"),
            1 => $"{Said("mods_about_installed")} {Said("mods_about_update")}",
            _ => $"{Said("mods_about_installed")} {Said("mods_about_updates", ("count", $"{updates}"))}",
        },
        Act.Browse => Said("mods_about_browse"),
        _ => Said("mods_about_repositories"),
    };
}
