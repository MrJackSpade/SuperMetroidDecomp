using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// What the title shows at rest, over its backdrop (<see cref="TitleRest"/>): PRESS START centred over the copyright
/// (TAP TO START, played by touch), unseen as the title comes to rest, then fading in and blinking slowly; MODS, SETTINGS and
/// QUIT in the bottom right corner of the display, wherever its edges lie on a display wider than the standard screen,
/// and UPDATE in its top right once a newer full release is known, fading in with the prompt, each marked in white by the glyph of the game's own button it is taken by, as the game's
/// messages mark them (<see cref="TitleRest.MarkOf"/>); and the box that asks whether to quit, in the cartridge's
/// heading frame, YES or NO marked by the settings' red bullet, which hides the rest while it asks. Its words are laid a
/// letter at a time, each as wide as it is drawn (<see cref="Tight(string, string, OptionsMenuLook.Lettering, int, int)"/>), and outlined in black so that they read over
/// the lab. It says which of these the pointer stands over.
/// </summary>
public partial class TitleRestLook : Node2D
{
    /// <summary>
    /// Where PRESS START stands down: in the quiet dark band between the lab's consoles and its floor, where the
    /// cartridge's copyright stood, its letters three pixels clear of each.
    /// </summary>
    private const int PromptY = 191;

    /// <summary>
    /// How far the corner's buttons stand in from the display's edges, the room between two of them and between a
    /// button's glyph and its words, and how far round one it is taken.
    /// </summary>
    private const int CornerInset = 6, CornerGap = 12, MarkGap = 4, Reach = 3;

    /// <summary>How far round the corner's buttons a press takes none of them and does not begin either: a near miss.</summary>
    private const int NearMiss = 6;

    /// <summary>
    /// How long PRESS START (and the corner with it) waits unseen as the title comes to rest, how long it then takes to
    /// fade in, and how long it shows and is hidden as it blinks after that.
    /// </summary>
    public const int PromptWait = 20, PromptFadeIn = 40, PromptShown = 48, PromptHidden = 16;

    /// <summary>The box that asks whether to quit: its size, and where its question and its choices stand down within it.</summary>
    private const int BoxWidth = 176, BoxHeight = 60, QuestionY = 11, ChoicesY = 32, FrameCorner = 8;

    /// <summary>How far left of a choice's words the bullet that marks it chosen stands.</summary>
    private const int CursorLeft = 10;

    /// <summary>What the box is filled with: black, a little of the title showing through.</summary>
    private static readonly Color BoxFill = new(0, 0, 0, 0.85f);

    /// <summary>The eight ways a pixel lies about another, by which words are outlined.</summary>
    private static readonly Vector2[] Around = [new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1)];

    /// <summary>How tall a cell of the menus' small lettering is, in pixels, which the corner's words stand in.</summary>
    private static readonly int SmallHeight = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small);

    /// <summary>The game, whose words, pictures and bindings are shown.</summary>
    private readonly GameSession _session;

    /// <summary>The options' data, which names the picture of the box's frame.</summary>
    private readonly OptionsMenuData _data;

    /// <summary>The lettering of the game's messages, whose glyphs of its buttons mark the corner; none for a game that names no message style.</summary>
    private readonly MessageLettering? _lettering;

    /// <summary>
    /// The lettering of the corner's words: the pause screen's equipment headings', narrower and lighter than the menus';
    /// the menus' small where the pause screen has none.
    /// </summary>
    private readonly LetterFont? _cornerFont;

    /// <summary>What the pause screen shows, whose options page's bullet marks the box's choice.</summary>
    private readonly PauseData _pause;

    /// <summary>What holds PRESS START, faded and blinking as a whole.</summary>
    private readonly Node2D _prompt = new() { Name = "Prompt" };

    /// <summary>What holds the corner's buttons and UPDATE, each under a node of its spot's name.</summary>
    private readonly Node2D _corner = new() { Name = "Corner" };

    /// <summary>The box that asks whether to quit, seen only while it asks.</summary>
    private readonly Node2D _box = new() { Name = "QuitBox", Visible = false };

    /// <summary>Where each button and each of the box's answers is taken by the pointer; one not laid now is not there.</summary>
    private readonly Dictionary<TitleSpot, Rect2> _spots = [];

    /// <summary>Where the corner's buttons lie, which a press near them, missing, does nothing for.</summary>
    private readonly List<Rect2> _buttons = [];

    /// <summary>Where the words YES and NO begin in the box, by which the bullet is placed.</summary>
    private Vector2 _yesAt, _noAt;

    /// <summary>How far below a choice's top the bullet's picture is placed, for its dot to stand level with the words' middle.</summary>
    private int _bulletDown;

    /// <summary>The bullet beside the answer chosen; null until the box is laid.</summary>
    private Sprite2D? _cursor;

    /// <summary>How the corner was marked as it was last laid; null before that.</summary>
    private TitleMark? _mark;

    /// <summary>Whether UPDATE was offered as the corner was last laid.</summary>
    private bool _updateShown;

    /// <summary>Where the whole display lay about the standard screen as the corner was last laid.</summary>
    private Rect2 _display;

    /// <summary>How many updates the title has rested, by which the prompt fades in and blinks.</summary>
    private int _age;

    /// <summary>How far the lit entrance has brought PRESS START and the corner in, while it plays (<see cref="TitleEntrance"/>).</summary>
    private TitleEntranceLook? _entering;

    /// <summary>The look of the title at rest, hidden until <see cref="Show"/>, with the options' data, whose heading frame its box has.</summary>
    /// <param name="session">The game, whose letterings and pause screen's pieces it is drawn with.</param>
    /// <param name="data">The options' data, already read.</param>
    public TitleRestLook(GameSession session, OptionsMenuData data)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _data = data ?? throw new ArgumentNullException(nameof(data));
        string style = session.Definition.MessageBoxFile;
        _lettering = style.Length == 0 ? null : MessageBoxStyle.Read(session.Content, style).Lettering;
        _pause = PauseFile.Read(session.Content);
        _cornerFont = _pause.Equipment.Base.Words.FirstOrDefault() is { Lettering.Length: > 0 } heading ? LetterFont.Read(session.Content, heading.Lettering) : null;
        Name = "Rest";
        Visible = false;
        AddChild(_prompt);
        AddChild(_corner);
        AddChild(_box);
        LayBox();
    }

    /// <summary>Shows the title's rest as <paramref name="rest"/> has it, UPDATE in the top right where <paramref name="updateOffered"/>.</summary>
    /// <param name="rest">Whether the box asks, which hides the rest, and which answer is chosen in it.</param>
    /// <param name="updateOffered">Whether a newer full release is known.</param>
    public void Show(TitleRest rest, bool updateOffered)
    {
        // PRESS START and the corner are unseen as the title first comes to rest, and fade in from there.
        if (!Visible)
            _age = 0;
        Visible = true;
        Fade();
        // Laid only once on screen, where the display's edges are known; the next update lays it if not yet.
        if (IsInsideTree() && Stale(updateOffered))
            Lay(MarkNow(), updateOffered);
        _prompt.Visible = !rest.Asking;
        _corner.Visible = !rest.Asking;
        _box.Visible = rest.Asking;
        Sprite2D cursor = _cursor ?? throw NotLaid();
        Vector2 chosen = rest.YesChosen ? _yesAt : _noAt;
        cursor.Position = new Vector2(chosen.X - CursorLeft, chosen.Y + _bulletDown);
    }

    /// <summary>
    /// Plays an update: PRESS START and the corner fade in, then PRESS START blinks; and the rest is laid anew if a
    /// controller came or went, a release came to be known or the display changed its size.
    /// </summary>
    /// <param name="rest">Where the title stands now, shown again where the rest is laid anew.</param>
    /// <param name="updateOffered">Whether a newer full release is known by now.</param>
    public void Step(TitleRest rest, bool updateOffered)
    {
        _age++;
        Fade();
        if (Stale(updateOffered))
            Show(rest, updateOffered);
    }

    /// <summary>
    /// Shows PRESS START and the corner as far as the lit entrance has brought them in, <paramref name="look"/>: PRESS
    /// START rising into its place as it fades in, then the corner, then UPDATE; nothing blinks until it ends.
    /// </summary>
    /// <param name="look">The entrance on this update, held until the next or until <see cref="Entered"/>.</param>
    public void Entering(TitleEntranceLook look)
    {
        _entering = look;
        Fade();
    }

    /// <summary>
    /// Ends the lit entrance's look: PRESS START and the corner show whole, as they do once faded in at rest, and PRESS
    /// START blinks from here.
    /// </summary>
    public void Entered()
    {
        _entering = null;
        _age = PromptWait + PromptFadeIn;
        _prompt.Position = Vector2.Zero;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = Colors.White;
        }

        Fade();
    }

    /// <summary>Whether the rest was laid for another mark, another offer or another display than now.</summary>
    /// <param name="updateOffered">Whether a newer full release is known now.</param>
    private bool Stale(bool updateOffered) =>
        MarkNow() != _mark || updateOffered != _updateShown || ScreenLayer.WholeDisplayAround(this) != _display;

    /// <summary>
    /// Where words whose letters fill <paramref name="ink"/> stand, by their place, in the bottom left corner of <paramref name="display"/>:
    /// their ink as far in from the display's left edge as the corner's buttons' from its right, and sitting on the line
    /// their words sit on. The copyright, at rest.
    /// </summary>
    /// <param name="display">Where the whole display lies about the standard screen, in its pixels.</param>
    /// <param name="ink">Where the letters are drawn, from the words' place.</param>
    public PixelPosition BottomLeftOf(Rect2 display, Rect2I ink)
    {
        int line = CornerWordsY(display) + WordsInk.End;
        return PixelPosition.FromWhole(Mathf.CeilToInt(display.Position.X) + CornerInset - ink.Position.X, line - ink.End.Y);
    }

    /// <summary>Where the words of the corner's buttons at the foot of <paramref name="display"/> stand down: their cells' tops.</summary>
    /// <param name="display">Where the whole display lies about the standard screen, in its pixels.</param>
    private static int CornerWordsY(Rect2 display) => Mathf.FloorToInt(display.End.Y) - CornerInset - SmallHeight;

    /// <summary>
    /// The rows of the corner's words' cells their letters are drawn in, from the top: from the top of an H to the row
    /// under its foot, the line the words sit on.
    /// </summary>
    private (int Top, int End) WordsInk
    {
        get
        {
            return _cornerFont?.InkOf('H') is { } ink ? (ink.Position.Y, ink.End.Y) : (0, SmallHeight);
        }
    }

    /// <summary>
    /// How many bars of the title's theme have passed, while it plays (<see cref="TitleEntrance.BarsAt"/>): PRESS
    /// START blinks on its half bars, not its own time, once it has faded in.
    /// </summary>
    public double? Bars { get; set; }

    /// <summary>How much PRESS START shows <paramref name="bars"/> bars into the theme: on for the first three quarters of each half bar.</summary>
    /// <param name="bars">Counted from the theme's first bar's hit, less than nothing before it.</param>
    public static float PromptOnTheBeat(double bars)
    {
        double half = bars * 2 - Math.Floor(bars * 2);
        return half < 0.75 ? 1 : 0;
    }

    /// <summary>How much PRESS START shows <paramref name="age"/> updates into the rest: none while it waits, rising as it fades in, then all or none as it blinks.</summary>
    /// <param name="age">0 as the title comes to rest.</param>
    public static float PromptAlpha(int age)
    {
        int since = age - PromptWait;
        if (since < PromptFadeIn)
            return CornerAlpha(age);
        return (since - PromptFadeIn) % (PromptShown + PromptHidden) < PromptShown ? 1 : 0;
    }

    /// <summary>How much the corner shows <paramref name="age"/> updates into the rest: as PRESS START fades in, and all of it after.</summary>
    /// <param name="age">0 as the title comes to rest.</param>
    public static float CornerAlpha(int age) => Math.Clamp((float)(age - PromptWait) / PromptFadeIn, 0, 1);

    /// <summary>
    /// The spot the pointer stands over: while the box asks, YES or NO, if either; otherwise a corner button, nothing
    /// for a near miss of one, or anywhere else. None while it has not been seen.
    /// </summary>
    /// <param name="pointer">The update's pointer, whether it moved or not.</param>
    public TitleSpot? SpotOf(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        if (!IsVisibleInTree() || pointer.On(this) is not { } at)
            return null;
        bool asking = _box.Visible;
        foreach ((TitleSpot spot, Rect2 area) in _spots)
        {
            bool inBox = spot is TitleSpot.Yes or TitleSpot.No;
            if (inBox == asking && area.HasPoint(at))
                return spot;
        }

        if (asking || _buttons.Any(button => button.Grow(NearMiss).HasPoint(at)))
            return null;
        return TitleSpot.Elsewhere;
    }

    /// <summary>Flashes <paramref name="spot"/>, which a tap took (#4838).</summary>
    /// <param name="spot">A button or one of the box's answers; anywhere else flashes nothing.</param>
    public void Flash(TitleSpot spot)
    {
        if (_spots.TryGetValue(spot, out Rect2 area))
            TapFlash.Over(this, area);
    }

    /// <summary>
    /// Words in <paramref name="lettering"/>, outlined in black, their first letter's cell's corner at
    /// (<paramref name="x"/>, <paramref name="y"/>), laid a letter at a time: each letter takes the room it is drawn in,
    /// as wide as the font's widest letters take less of their cell, so that a narrow letter, as I is, leaves no gap
    /// about it. Says how wide they are.
    /// </summary>
    /// <param name="name">What the node that holds them is called.</param>
    /// <param name="words">In any case: they are shown in capitals, a letter the font has not as half a cell of room.</param>
    /// <param name="lettering">Which size of the menus' lettering.</param>
    /// <param name="x">How far across, in the pixels of what they are added to.</param>
    /// <param name="y">How far down.</param>
    public static (Node2D Words, int Width) Tight(string name, string words, OptionsMenuLook.Lettering lettering, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        var laid = new Node2D { Name = name, Position = new Vector2(x, y) };
        var letters = new Node2D { Name = "Letters" };
        Font font = OptionsMenuLook.Words("Sample", "H", lettering, 0, 0).LabelSettings.Font;
        int size = OptionsMenuLook.CellHeight(lettering);
        (float wideLeft, float wideRight) = InkOf(font, size, 'H') ?? (0, OptionsMenuLook.CellWidth);
        float pen = 0;
        foreach (string letter in words.ToUpperInvariant().EnumerateRunes().Select(rune => rune.ToString()))
        {
            if (letter == " " || InkOf(font, size, letter[0]) is not { } ink)
            {
                pen += OptionsMenuLook.CellWidth / 2f;
                continue;
            }

            Label drawn = OptionsMenuLook.Words("Letter", letter, lettering, 0, 0);
            drawn.Position += new Vector2(Mathf.Round(pen - ink.Left + wideLeft), 0);
            letters.AddChild(drawn);
            pen += OptionsMenuLook.CellWidth - ((wideRight - wideLeft) - (ink.Right - ink.Left));
        }

        Outline(laid, letters);
        return (laid, Mathf.RoundToInt(pen));
    }

    /// <summary>
    /// Words in <paramref name="font"/>, one of the game's own fonts of cells, outlined in black, their first letter's
    /// cell's corner at (<paramref name="x"/>, <paramref name="y"/>), laid a letter at a time a pixel apart, each as wide
    /// as it is drawn in the font's picture. Says how wide they are.
    /// </summary>
    /// <param name="name">What the node that holds them is called.</param>
    /// <param name="words">In any case: they are shown in capitals, a letter the font has not as half a cell of room.</param>
    /// <param name="font">The font, whose picture's pixels are read to find each letter's own width.</param>
    /// <param name="x">How far across, in the pixels of what they are added to.</param>
    /// <param name="y">How far down.</param>
    public static (Node2D Words, int Width) Tight(string name, string words, LetterFont font, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(font);
        var laid = new Node2D { Name = name, Position = new Vector2(x, y) };
        var letters = new Node2D { Name = "Letters" };
        int pen = 0;
        foreach (char letter in words.ToUpperInvariant())
        {
            if (!font.Has(letter) || font.InkOf(letter) is not { } ink)
            {
                pen += font.Cell.X / 2;
                continue;
            }

            // The letter's own text node, moved left by the clear part of its cell so its ink begins at the pen.
            letters.AddChild(new PixelText { Name = "Letter", Font = font, Text = letter.ToString(), Position = new Vector2(pen - ink.Position.X, 0) });
            pen += ink.Size.X + 1;
        }

        Outline(laid, letters);
        return (laid, Math.Max(0, pen - 1));
    }

    /// <summary>Where a letter of <paramref name="font"/> at <paramref name="size"/> is drawn across its cell, from its left; none for one it draws nothing of.</summary>
    /// <param name="font">The font, and then those it falls back on, the first that has the letter being the one asked.</param>
    /// <param name="size">The height the font is drawn at, in pixels.</param>
    /// <param name="letter">As it is drawn, its case counting.</param>
    private static (float Left, float Right)? InkOf(Font font, int size, char letter)
    {
        TextServer server = TextServerManager.GetPrimaryInterface();
        foreach (Rid rid in font.GetRids())
        {
            if (!server.FontHasChar(rid, letter))
                continue;
            long glyph = server.FontGetGlyphIndex(rid, size, letter, 0);
            Godot.Collections.Dictionary contours = server.FontGetGlyphContours(rid, size, glyph);
            Vector3[] points = contours.TryGetValue("points", out Variant found) ? found.AsVector3Array() : [];
            return points.Length == 0 ? null : (points.Min(point => point.X), points.Max(point => point.X));
        }

        return null;
    }

    /// <summary>Puts <paramref name="drawn"/> in <paramref name="parent"/>, over copies of it in black a pixel round it each way: its outline.</summary>
    /// <param name="parent">What the copies and then the thing itself are added to.</param>
    /// <param name="drawn">What is outlined, with all it holds, in no parent yet.</param>
    private static void Outline(Node parent, CanvasItem drawn)
    {
        foreach (Vector2 way in Around)
        {
            var copy = (CanvasItem)drawn.Duplicate();
            copy.Name = drawn.Name + "Outline";
            copy.Modulate = Colors.Black;
            if (copy is Node2D node)
                node.Position += way;
            else if (copy is Control control)
                control.Position += way;
            parent.AddChild(copy);
        }

        parent.AddChild(drawn);
    }

    /// <summary>Puts PRESS START and the corner out at once, as the lab powers down with the title left.</summary>
    public void PutOut()
    {
        _prompt.Modulate = new Color(1, 1, 1, 0);
        _corner.Modulate = new Color(1, 1, 1, 0);
    }

    /// <summary>Fades PRESS START and the corner as far as they have come.</summary>
    private void Fade()
    {
        if (_entering is { } entering)
        {
            FadeEntering(entering);
            return;
        }

        _prompt.Modulate = new Color(1, 1, 1, Bars is { } bars && _age - PromptWait >= PromptFadeIn ? PromptOnTheBeat(bars) : PromptAlpha(_age));
        _corner.Modulate = new Color(1, 1, 1, CornerAlpha(_age));
    }

    /// <summary>Fades PRESS START and the corner as far as the lit entrance has brought them in, <paramref name="look"/>.</summary>
    /// <param name="look">The entrance on the update last shown, whose shares of the prompt, the corner and UPDATE are read.</param>
    private void FadeEntering(TitleEntranceLook look)
    {
        _prompt.Modulate = new Color(1, 1, 1, look.Prompt);
        _prompt.Position = new Vector2(0, Mathf.Round(look.PromptDown));
        _corner.Modulate = Colors.White;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = new Color(1, 1, 1, child.Name == nameof(TitleSpot.Update) ? look.Update : look.Corners);
        }

    }

    /// <summary>How the corner is marked now: a controller may have come or gone.</summary>
    private static TitleMark MarkNow() => TitleRest.MarkOf(Godot.Input.GetConnectedJoypads().Count > 0, OS.HasFeature("mobile"));

    /// <summary>
    /// Lays the prompt, TAP TO START where there are no buttons to mark the corner by; and the corner's buttons in the
    /// display's bottom right corner, from the right: QUIT, SETTINGS before it, and MODS before that; and UPDATE in its top right corner where
    /// it is offered. Each is its glyph, if any, then its words, and is taken anywhere along it, a little
    /// round it.
    /// </summary>
    /// <param name="mark">Whether each has its glyph, which decides the prompt's words too.</param>
    /// <param name="updateOffered">Whether UPDATE is laid.</param>
    private void Lay(TitleMark mark, bool updateOffered)
    {
        (_mark, _updateShown, _display) = (mark, updateOffered, ScreenLayer.WholeDisplayAround(this));
        Clear(_prompt);
        Clear(_corner);
        _buttons.Clear();
        _spots.Remove(TitleSpot.Mods);
        _spots.Remove(TitleSpot.Settings);
        _spots.Remove(TitleSpot.Quit);
        _spots.Remove(TitleSpot.Update);

        string start = _session.Text.Get(mark == TitleMark.None ? "title_menu_tap" : "title_menu_start");
        (Node2D prompt, int width) = Tight("Words", start, OptionsMenuLook.Lettering.Large, 0, PromptY);
        prompt.Position = prompt.Position with { X = (OptionsMenuLook.ScreenWidth - width) / 2 };
        _prompt.AddChild(prompt);

        int right = Mathf.FloorToInt(_display.End.X) - CornerInset;
        int bottom = CornerWordsY(_display);
        Rect2 quit = LayButton(TitleSpot.Quit, Controls.Select, "title_menu_quit", mark, right, bottom);
        Rect2 settings = LayButton(TitleSpot.Settings, Controls.X, "title_menu_options", mark, (int)quit.Position.X - CornerGap, bottom);
        LayButton(TitleSpot.Mods, Controls.L, "title_menu_mods", mark, (int)settings.Position.X - CornerGap, bottom);
        if (updateOffered)
            LayButton(TitleSpot.Update, Controls.Y, "title_menu_update", mark, right, Mathf.CeilToInt(_display.Position.Y) + CornerInset);
    }

    /// <summary>
    /// Lays one of the corner's buttons, its glyph and words, ending at <paramref name="edge"/>, its words
    /// <paramref name="y"/> down, and says where its glyph and words lie.
    /// </summary>
    /// <param name="spot">Which button it is, by which the pointer takes it.</param>
    /// <param name="control">The game's own button that takes it, whose glyph marks it.</param>
    /// <param name="words">What the game's text has its words under.</param>
    /// <param name="mark">Whether it has a glyph before its words.</param>
    /// <param name="edge">In the standard screen's pixels, where its words' right end stands.</param>
    /// <param name="y">Where the tops of its words' cells are.</param>
    private Rect2 LayButton(TitleSpot spot, string control, string words, TitleMark mark, int edge, int y)
    {
        var holder = new Node2D { Name = spot.ToString() };
        _corner.AddChild(holder);
        (Node2D laid, int wordsWidth) = _cornerFont is { } font
            ? Tight("Words", _session.Text.Get(words), font, 0, y)
            : Tight("Words", _session.Text.Get(words), OptionsMenuLook.Lettering.Small, 0, y);
        string? key = mark == TitleMark.Glyph && _lettering?.GlyphOf(Schemes.CartridgeControls.ControlOf(_session.Options, control)) is { } button ? KeyOf(button) : null;
        Texture2D? keycap = key is null ? null : _session.Content.LoadTexture(key);
        int markWidth = keycap is null ? 0 : keycap.GetWidth() + MarkGap;
        int left = edge - wordsWidth - markWidth;
        if (key is not null && keycap is not null)
        {
            // The key stands in the middle of the words' letters, from their tops to the line they sit on. It is outlined as they
            // are, and its letters are black on it.
            var marked = new Node2D { Name = spot + "Glyph", Position = new Vector2(left, y + (WordsInk.Top + WordsInk.End - keycap.GetHeight()) / 2) };
            Outline(marked, new TextureRect { Name = "Glyph", Texture = keycap, MouseFilter = Control.MouseFilterEnum.Ignore });
            if (ButtonPicture.LettersOf(_session.Content, _session.Text, key) is { } letters)
            {
                letters.Modulate = Colors.Black;
                marked.AddChild(letters);
            }

            holder.AddChild(marked);
        }

        laid.Position = laid.Position with { X = left + markWidth };
        holder.AddChild(laid);
        var area = new Rect2(left, y, markWidth + wordsWidth, SmallHeight);
        _buttons.Add(area);
        _spots[spot] = area.Grow(Reach);
        return area;
    }

    /// <summary>SELECT's key, whose letters stand a pixel taller than the corner's words, and the one a pixel less tall, which stands centred on the words' line, as half a pixel cannot be.</summary>
    private const string SelectKey = "messages/lettering/key_select.png", LowSelectKey = "messages/lettering/key_select_low.png";

    /// <summary>The white key the visor shows <paramref name="button"/> as (<see cref="VisorMessagesData.Keys"/>), which marks a button of the corner: SELECT's the less tall of its two.</summary>
    /// <param name="button">The button's glyph, by its picture's path.</param>
    /// <exception cref="ContentException">The visor has no key for it.</exception>
    private string KeyOf(string button)
    {
        string key = VisorBand.DataOf(_session.Content).Keys.TryGetValue(button, out string? shown) ? shown
            : throw new ContentException(VisorBand.DataFile, $"has no key for the button {button}.");
        return key == SelectKey ? LowSelectKey : key;
    }

    /// <summary>Takes away everything laid under a node, at once, so that what is laid next can have the same names.</summary>
    /// <param name="parent">The prompt or the corner.</param>
    private static void Clear(Node parent)
    {
        foreach (Node laid in parent.GetChildren())
        {
            parent.RemoveChild(laid);
            laid.QueueFree();
        }
    }

    /// <summary>
    /// Lays the box that asks whether to quit, in the middle of the screen, in the cartridge's heading frame: its
    /// question, and YES and NO under it, the settings' red bullet beside the one chosen.
    /// </summary>
    private void LayBox()
    {
        _box.Position = new Vector2((OptionsMenuLook.ScreenWidth - BoxWidth) / 2, (OptionsMenuLook.ScreenHeight - BoxHeight) / 2);
        _box.AddChild(new ColorRect { Name = "Fill", Color = BoxFill, Position = new Vector2(2, 2), Size = new Vector2(BoxWidth - 4, BoxHeight - 4), MouseFilter = Control.MouseFilterEnum.Ignore });
        _box.AddChild(new NinePatchRect
        {
            Name = "Frame", Texture = _session.Content.LoadTexture(_data.HeadingFrame), TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore, Size = new Vector2(BoxWidth, BoxHeight),
            PatchMarginLeft = FrameCorner, PatchMarginTop = FrameCorner, PatchMarginRight = FrameCorner, PatchMarginBottom = FrameCorner,
        });
        (Node2D question, int questionWidth) = Tight("Question", _session.Text.Get("title_menu_quit_ask"), OptionsMenuLook.Lettering.Large, 0, QuestionY);
        question.Position = question.Position with { X = (BoxWidth - questionWidth) / 2 };
        _box.AddChild(question);
        (Node2D yes, int yesWidth) = Tight("Yes", _session.Text.Get("title_menu_yes"), OptionsMenuLook.Lettering.Large, 0, ChoicesY);
        (Node2D no, int noWidth) = Tight("No", _session.Text.Get("title_menu_no"), OptionsMenuLook.Lettering.Large, 0, ChoicesY);
        int high = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Large);
        int third = BoxWidth / 3;
        _yesAt = new Vector2(third - yesWidth / 2, ChoicesY);
        _noAt = new Vector2(2 * third - noWidth / 2, ChoicesY);
        yes.Position = _yesAt;
        no.Position = _noAt;
        _box.AddChild(yes);
        _box.AddChild(no);
        // The options page's red bullet, as the settings mark the row chosen, its dot centred on the choices' line.
        Texture2D bullet = _session.Content.LoadTexture(_pause.OptionsPage.Label.Lit.Bullet);
        Rect2I dot = bullet.GetImage().GetUsedRect();
        _bulletDown = (high - dot.Size.Y) / 2 - dot.Position.Y;
        _cursor = new Sprite2D { Name = "Cursor", Texture = bullet, Centered = false, TextureFilter = TextureFilterEnum.Nearest };
        _box.AddChild(_cursor);
        _spots[TitleSpot.Yes] = new Rect2(_box.Position + _yesAt - new Vector2(2 * OptionsMenuLook.CellWidth, 6), yesWidth + 3 * OptionsMenuLook.CellWidth, high + 12);
        _spots[TitleSpot.No] = new Rect2(_box.Position + _noAt - new Vector2(2 * OptionsMenuLook.CellWidth, 6), noWidth + 3 * OptionsMenuLook.CellWidth, high + 12);
    }

    /// <summary>The error of showing the rest before its box has been laid.</summary>
    private static InvalidOperationException NotLaid() => new("The title's rest has not been laid.");
}
