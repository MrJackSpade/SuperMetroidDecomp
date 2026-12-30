using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Godot;
using Engine.Values;

namespace Game.Menus;

/// <summary>
/// What the title shows at rest, over its backdrop (<see cref="TitleRest"/>): PRESS START centred over the copyright
/// (TAP TO START, played by touch), unseen as the title comes to rest, then fading in and blinking slowly; MODS, SETTINGS and
/// QUIT in the bottom right corner of the display, wherever its edges lie on a display wider than the standard screen,
/// and UPDATE in its top right once a newer full release is known, fading in with the prompt, each marked in white by the glyph of the game's own button it is taken by, as the game's
/// messages mark them (<see cref="TitleRest.MarkOf"/>); and the box that asks whether to quit, in the cartridge's
/// heading frame, YES or NO marked by the settings' red bullet, which hides the rest while it asks. Its words are laid a
/// letter at a time, each as wide as it is drawn (<see cref="Tight(ContentLibrary, string, string, OptionsMenuLook.Lettering, int, int)"/>), and outlined in black so that they read over
/// the lab. It says which of these the pointer stands over. That is <see cref="PlainTitleRestLook"/>; with the menus drawn
/// in a modern look the title says which button goes on and no more, the menus having the rest
/// (<see cref="ModernTitleRestLook"/>).
/// </summary>
public abstract partial class TitleRestLook : Node2D
{
    /// <summary>The data file of where the title at rest stands what it shows, and when its prompt shows.</summary>
    public const string DataFile = "menus/title_rest.json";

    /// <summary>
    /// How far the corner's buttons stand in from the display's edges, the room between two of them and between a
    /// button's glyph and its words, and how far round one it is taken.
    /// </summary>
    private protected const int CornerInset = CornerButtons.Inset, CornerGap = CornerButtons.Gap, Reach = CornerButtons.Reach;

    /// <summary>The eight ways a pixel lies about another, by which words are outlined.</summary>
    private static readonly Vector2[] Around = [new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1)];

    /// <summary>How tall a cell of the menus' small lettering is, in pixels, which the corner's words stand in.</summary>
    private static readonly int SmallHeight = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small);

    /// <summary>The game, whose words, pictures and bindings are shown.</summary>
    private protected readonly GameSession _session;

    /// <summary>The options' data, which names the picture of the box's frame.</summary>
    private protected readonly OptionsMenuData _data;

    /// <summary>
    /// Where the prompt and the box that asks whether to quit stand, and when the prompt shows, as the data has them
    /// (<see cref="TitleRestData"/>, of <see cref="DataFile"/>).
    /// </summary>
    private protected readonly TitleRestData _rest;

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
    private protected readonly Node2D _prompt = new() { Name = "Prompt" };

    /// <summary>What holds the corner's buttons and UPDATE, each under a node of its spot's name.</summary>
    private protected readonly Node2D _corner = new() { Name = "Corner" };

    /// <summary>The copyright as the modern menus say it, in place of the cartridge's picture of it.</summary>
    private protected readonly Node2D _copyright = new() { Name = "Copyright" };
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

    /// <summary>What the buttons were laid as printed with (<see cref="CornerButtons.PrintedNow"/>).</summary>
    private int _printed;

    /// <summary>The release UPDATE named as the corner was last laid; null where none was offered.</summary>
    private string? _updateShown;

    /// <summary>The colour UPDATE's words are lit in, as a mod's update is on the MODS pages.</summary>
    private protected readonly Color _lit;

    /// <summary>Where the whole display lay about the standard screen as the corner was last laid.</summary>
    private protected Rect2 _display;

    /// <summary>How many updates the title has rested, by which the prompt fades in and blinks.</summary>
    private protected int _age;

    /// <summary>How far the lit entrance has brought PRESS START and the corner in, while it plays (<see cref="TitleEntrance"/>).</summary>
    private TitleEntranceLook? _entering;

    /// <summary>The look of the title at rest, hidden until <see cref="Show"/>, with the options' data, whose heading frame its box has.</summary>
    /// <param name="session">The game, whose letterings and pause screen's pieces it is drawn with.</param>
    /// <param name="data">The options' data, already read.</param>
    private protected TitleRestLook(GameSession session, OptionsMenuData data)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _data = data ?? throw new ArgumentNullException(nameof(data));
        _rest = session.Content.Data<TitleRestData>(DataFile);
        _lettering = CornerButtons.LetteringOf(session);
        _pause = PauseFile.Read(session.Content);
        _cornerFont = CornerButtons.FontOf(session);
        _lit = new Color(PauseScreen.OptionsDressOf(session.Content).Pictures.Label.Lit.Field);
        Name = "Rest";
        Visible = false;
        AddChild(_prompt);
        AddChild(_corner);
        AddChild(_copyright);
        AddChild(_box);
        LayBox();
    }

    /// <summary>The look of the title of <paramref name="session"/> at rest, over <paramref name="owner"/>, as its menus are drawn.</summary>
    /// <param name="owner">The title, over which the look lays what it asks on a screen of its own.</param>
    /// <param name="session">The game.</param>
    /// <param name="data">The options' data, already read.</param>
    public static TitleRestLook For(Node owner, GameSession session, OptionsMenuData data) =>
        MainMenu.Drawn(session) ? new ModernTitleRestLook(owner, session, data) : new PlainTitleRestLook(session, data);

    /// <summary>Whether the title offers the mods, the settings, quitting and a newer release by buttons of its own.</summary>
    public abstract bool OffersCorner { get; }

    /// <summary>Whether the look asks something over the title, which is then not being left alone.</summary>
    public virtual bool AsksOver => false;

    /// <summary>Plays an update of what the look asks over the title, begun by <paramref name="input"/> or going on; whether the update is its own.</summary>
    public virtual bool StepOver(GameInput input) => false;

    /// <summary>Fades the prompt and what stands with it as far as they have come at rest.</summary>
    private protected abstract void FadeAtRest();

    /// <summary>Lays the prompt and what stands with it, marked as <paramref name="mark"/> says, <paramref name="update"/> the newer release offered, if any.</summary>
    private protected abstract void LayLook(TitleMark mark, string? update);

    /// <summary>Shows the title's rest as <paramref name="rest"/> has it, UPDATE and the version <paramref name="update"/> in the top right where a newer release is offered.</summary>
        /// <param name="rest">Whether the box asks, which hides the rest, and which answer is chosen in it.</param>
    /// <param name="update">The newer full release known; null where there is none.</param>
    public void Show(TitleRest rest, string? update)
    {
        // PRESS START and the corner are unseen as the title first comes to rest, and fade in from there.
        if (!Visible)
            _age = 0;
        Visible = true;
        Fade();
        // Laid only once on screen, where the display's edges are known; the next update lays it if not yet.
        if (IsInsideTree() && Stale(update))
            Lay(MarkNow(), update);
        _prompt.Visible = !rest.Asking;
        _corner.Visible = !rest.Asking;
        _box.Visible = rest.Asking;
        Sprite2D cursor = _cursor ?? throw NotLaid();
        Vector2 chosen = rest.YesChosen ? _yesAt : _noAt;
        cursor.Position = new Vector2(chosen.X - _rest.CursorLeft, chosen.Y + _bulletDown);
    }

    /// <summary>
    /// Plays an update: PRESS START and the corner fade in, then PRESS START blinks; and the rest is laid anew if a
    /// controller came or went, a release came to be known or the display changed its size.
    /// </summary>
    /// <param name="rest">Where the title stands now, shown again where the rest is laid anew.</param>
    /// <param name="update">The newer full release known by now; null where there is none.</param>
    public void Step(TitleRest rest, string? update)
    {
        _age++;
        Fade();
        if (Stale(update))
            Show(rest, update);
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
        _age = _rest.PromptWait + _rest.PromptFadeIn;
        _prompt.Position = Vector2.Zero;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = Colors.White;
        }

        Fade();
    }

    /// <summary>Whether the rest was laid for another mark, another offer or another display than now.</summary>
    /// <param name="update">The newer full release known now; null where there is none.</param>
    private bool Stale(string? update) =>
        MarkNow() != _mark || CornerButtons.PrintedNow(_session) != _printed || update != _updateShown || ScreenLayer.WholeDisplayAround(this) != _display;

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
        int left = Mathf.CeilToInt(display.Position.X) + CornerInset;
        return PixelPosition.FromWhole(left - ink.Position.X, line - ink.End.Y);
    }

    /// <summary>Where the words of the corner's buttons at the foot of <paramref name="display"/> stand down: their cells' tops.</summary>
    /// <param name="display">Where the whole display lies about the standard screen, in its pixels.</param>
    private protected static int CornerWordsY(Rect2 display) => Mathf.FloorToInt(display.End.Y) - CornerInset - SmallHeight;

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
    /// <param name="rest">The title's rest's data, which says how long it waits, fades in, shows and is hidden.</param>
    /// <param name="age">0 as the title comes to rest.</param>
    public static float PromptAlpha(TitleRestData rest, int age)
    {
        ArgumentNullException.ThrowIfNull(rest);
        int since = age - rest.PromptWait;
        if (since < rest.PromptFadeIn)
            return CornerAlpha(rest, age);
        return (since - rest.PromptFadeIn) % (rest.PromptShown + rest.PromptHidden) < rest.PromptShown ? 1 : 0;
    }

    /// <summary>How much the corner shows <paramref name="age"/> updates into the rest: as PRESS START fades in, and all of it after.</summary>
    /// <param name="rest">The title's rest's data, which says how long PRESS START waits and fades in.</param>
    /// <param name="age">0 as the title comes to rest.</param>
    public static float CornerAlpha(TitleRestData rest, int age)
    {
        ArgumentNullException.ThrowIfNull(rest);
        return Math.Clamp((float)(age - rest.PromptWait) / rest.PromptFadeIn, 0, 1);
    }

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

        if (asking || _buttons.Any(button => button.Grow(_rest.NearMiss).HasPoint(at)))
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
    /// <param name="content">Where the lettering's fonts are read from.</param>
    /// <param name="name">What the node that holds them is called.</param>
    /// <param name="words">In any case: they are shown in capitals, a letter the font has not as half a cell of room.</param>
    /// <param name="lettering">Which size of the menus' lettering.</param>
    /// <param name="x">How far across, in the pixels of what they are added to.</param>
    /// <param name="y">How far down.</param>
    public static (Node2D Words, int Width) Tight(ContentLibrary content, string name, string words, OptionsMenuLook.Lettering lettering, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        var laid = new Node2D { Name = name, Position = new Vector2(x, y) };
        var letters = new Node2D { Name = "Letters" };
        Font font = OptionsMenuLook.Words(content, "Sample", "H", lettering, 0, 0).LabelSettings.Font;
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

            Label drawn = OptionsMenuLook.Words(content, "Letter", letter, lettering, 0, 0);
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
    internal static void Outline(Node parent, CanvasItem drawn)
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

        FadeAtRest();
    }

    /// <summary>Fades PRESS START and the corner as far as the lit entrance has brought them in, <paramref name="look"/>.</summary>
    /// <param name="look">The entrance on the update last shown, whose shares of the prompt, the corner and UPDATE are read.</param>
    private void FadeEntering(TitleEntranceLook look)
    {
        _prompt.Modulate = new Color(1, 1, 1, look.Prompt);
        _copyright.Modulate = new Color(1, 1, 1, look.Copyright);
        _prompt.Position = new Vector2(0, Mathf.Round(look.PromptDown));
        _corner.Modulate = Colors.White;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = new Color(1, 1, 1, child.Name == nameof(TitleSpot.Update) ? look.Update : look.Corners);
        }

    }

    /// <summary>How the corner is marked now: a controller may have come or gone.</summary>
    private static TitleMark MarkNow() => CornerButtons.MarkNow();

    /// <summary>
    /// Lays the prompt, TAP TO START where there are no buttons to mark the corner by; and the corner's buttons in the
    /// display's bottom right corner, from the right: QUIT, SETTINGS before it, and MODS before that; and UPDATE and the
    /// version <paramref name="update"/> in its top right corner where a newer release is offered, lit, as a mod's update
    /// is. Each is its glyph, if any, then its words, and is taken anywhere along it, a little round it.
    /// </summary>
    /// <param name="mark">Whether each has its glyph, which decides the prompt's words too.</param>
    /// <param name="update">The release UPDATE is laid for; null for none.</param>
    private void Lay(TitleMark mark, string? update)
    {
        (_mark, _printed, _updateShown, _display) = (mark, CornerButtons.PrintedNow(_session), update, ScreenLayer.WholeDisplayAround(this));
        Clear(_prompt);
        Clear(_corner);
        Clear(_copyright);
        _buttons.Clear();
        _spots.Remove(TitleSpot.Mods);
        _spots.Remove(TitleSpot.Settings);
        _spots.Remove(TitleSpot.Quit);
        _spots.Remove(TitleSpot.Update);

        LayLook(mark, update);
    }

    /// <summary>
    /// Lays one of the corner's buttons, its glyph and words, ending at <paramref name="edge"/>, its words
    /// <paramref name="y"/> down and in <paramref name="colour"/> where one is given, and says where its glyph and words lie.
    /// </summary>
    /// <param name="spot">Which button it is, by which the pointer takes it.</param>
    /// <param name="control">The game's own button that takes it, whose glyph marks it.</param>
    /// <param name="words">Its words, as they are read.</param>
    /// <param name="mark">Whether it has a glyph before its words.</param>
    /// <param name="edge">In the standard screen's pixels, where its words' right end stands.</param>
    /// <param name="y">Where the tops of its words' cells are.</param>
    /// <param name="colour">Its words' colour; white where none is given.</param>
    private protected Rect2 LayButton(TitleSpot spot, string control, string words, TitleMark mark, int edge, int y, Color? colour = null)
    {
        (Node2D holder, Rect2 area, _) = CornerButtons.Lay(_session, _lettering, _cornerFont, control, words, mark, edge, y, WordsInk, colour: colour);
        holder.Name = spot.ToString();
        _corner.AddChild(holder);
        _buttons.Add(area);
        _spots[spot] = area.Grow(Reach);
        return area;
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
        int boxWidth = _rest.BoxWidth, boxHeight = _rest.BoxHeight, frameCorner = _rest.FrameCorner, choicesY = _rest.ChoicesY;
        _box.Position = new Vector2((OptionsMenuLook.ScreenWidth - boxWidth) / 2, (OptionsMenuLook.ScreenHeight - boxHeight) / 2);
        Color fill = new Color(_rest.BoxFill) with { A = _rest.BoxFillShown };
        _box.AddChild(new ColorRect { Name = "Fill", Color = fill, Position = new Vector2(2, 2), Size = new Vector2(boxWidth - 4, boxHeight - 4), MouseFilter = Control.MouseFilterEnum.Ignore });
        _box.AddChild(new NinePatchRect
        {
            Name = "Frame", Texture = _session.Content.LoadTexture(_data.HeadingFrame), TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore, Size = new Vector2(boxWidth, boxHeight),
            PatchMarginLeft = frameCorner, PatchMarginTop = frameCorner, PatchMarginRight = frameCorner, PatchMarginBottom = frameCorner,
        });
        (Node2D question, int questionWidth) = Tight(_session.Content, "Question", _session.Text.Get("title_menu_quit_ask"), OptionsMenuLook.Lettering.Large, 0, _rest.QuestionY);
        question.Position = question.Position with { X = (boxWidth - questionWidth) / 2 };
        _box.AddChild(question);
        (Node2D yes, int yesWidth) = Tight(_session.Content, "Yes", _session.Text.Get("title_menu_yes"), OptionsMenuLook.Lettering.Large, 0, choicesY);
        (Node2D no, int noWidth) = Tight(_session.Content, "No", _session.Text.Get("title_menu_no"), OptionsMenuLook.Lettering.Large, 0, choicesY);
        int high = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Large);
        int third = boxWidth / 3;
        _yesAt = new Vector2(third - yesWidth / 2, choicesY);
        _noAt = new Vector2(2 * third - noWidth / 2, choicesY);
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
