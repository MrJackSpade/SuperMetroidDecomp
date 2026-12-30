using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// Buttons in the display's bottom right corner, as the title's rest lays its own (#4961): each the glyph of the game's
/// own button, as a key, then its words, from the right, 6 in from the display's edges and 12 apart; the words alone where
/// the game is played by touch. A page lays those that do something on it, and each is taken by its button or by a tap
/// on it, a little round it. In the menus' modern look they are <see cref="ModernCornerButtons"/>.
/// </summary>
public partial class CornerButtons : Node2D
{
    /// <summary>
    /// How far the buttons stand in from the display's edges, the room between two of them, between a button's glyph
    /// and its words and between the two glyphs of a button of two, and how far round one a tap takes it.
    /// </summary>
    public const int Inset = 6, Gap = 12, MarkGap = 4, PairGap = 1, Reach = 3;

    /// <summary>
    /// A button: the game's own control it is marked with and pressed by, and the words it is named by; a second
    /// control marked beside the first, for a button of two, as left and right are to change a value; and the colour of
    /// its words where they are not white, as one is lit when something waits on it; and the words as said, where the
    /// words named carry a value, as which of how many pictures is shown.
    /// </summary>
    public readonly record struct Button(string Control, string Words, string? Paired = null, Color? Colour = null, string? Said = null);

    private static readonly int SmallHeight = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small);

    private protected readonly GameSession _session;
    private readonly bool _goesBack;
    private readonly MessageLettering? _lettering;
    private readonly LetterFont? _font;
    private protected readonly List<(string Control, Rect2 Area)> _areas = [];

    /// <summary>Where the mark of each control of the buttons laid stands, as a tap on one of a button of two tells which.</summary>
    private protected readonly List<(string Control, Rect2 Area)> _marks = [];

    /// <summary>
    /// What the buttons were last laid for; none before they are, and once a controller comes or goes, as that may change
    /// how they are marked (<see cref="MarkNow"/>), so that an update that changes nothing asks no device.
    /// </summary>
    private (Rect2 Display, Vector2I? At, Button[] Buttons, Notice? Notice, int Printed)? _laid;

    /// <summary>Words a page says at the display's bottom left, beside the buttons, in their colour: that work goes on, failed or is done.</summary>
    public readonly record struct Notice(string Words, Color Colour);

    /// <summary>
    /// The corner of <paramref name="session"/>'s menus, with no buttons until a page lays them; on a page that
    /// <paramref name="goesBack"/> on cancel, a button that cancels is not taken as the corner's, so going back stays.
    /// </summary>
    public CornerButtons(GameSession session, bool goesBack = false)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _goesBack = goesBack;
        (_lettering, _font) = (LetteringOf(session), FontOf(session));
        Name = "Corner";
    }

    /// <summary>The lettering of the game's messages, whose glyphs of its buttons mark the corner; none for a game that names no message style.</summary>
    public static MessageLettering? LetteringOf(GameSession session) =>
        session.Definition.MessageBoxFile is { Length: > 0 } style ? MessageBoxStyle.Read(session.Content, style).Lettering : null;

    /// <summary>
    /// The lettering of the corner's words: the pause screen's equipment headings', narrower and lighter than the menus';
    /// none where the pause screen has none, the menus' small lettering taking its place.
    /// </summary>
    public static LetterFont? FontOf(GameSession session) =>
        PauseFile.Read(session.Content).Equipment.Base.Words.FirstOrDefault() is { Lettering.Length: > 0 } heading
            ? LetterFont.Read(session.Content, heading.Lettering) : null;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        // A controller may have come or gone while the corner was out of the tree, unheard.
        _laid = null;
        Controllers.Changed += ControllersChanged;
    }

    /// <inheritdoc/>
    public override void _ExitTree() => Controllers.Changed -= ControllersChanged;

    /// <summary>A controller came or went: the buttons are laid again as they are next shown, marked as they now are.</summary>
    private void ControllersChanged() => _laid = null;

    /// <summary>How the corner is marked now: a controller may have come or gone.</summary>
    public static TitleMark MarkNow() => TitleRest.MarkOf(Controllers.AnyConnected, OS.HasFeature("mobile"));

    /// <summary>
    /// What the controller held prints on the face button that presses <paramref name="control"/> in the menus, as
    /// <see cref="FaceButtons.GlyphOf"/> names it: its X and Y do not lie where every controller's do. Null with no controller
    /// held, as the update's input told (<see cref="GameSession.Devices"/>), and where no face button presses it, as the shoulders': the cartridge's name for it is then shown.
    /// </summary>
    internal static string? PrintedOn(GameSession session, string control)
    {
        if (AskedBy(control) is not { } asked || session.Devices.Held is not { } controller)
            return null;
        FaceLabels labels = ControllerInput.LabelsOf(session.Options, controller);
        IReadOnlyList<string> buttons = FaceButtons.MenuButton(asked, labels) is { } menu ? [menu] : MessageLettering.ButtonsOf(session, asked.Name);
        return buttons.Select(button => Options.FacePlaceOf(button) is int place ? FaceButtons.GlyphOf(labels, place) : null).FirstOrDefault(name => name is not null);
    }

    /// <summary>A number that changes as what <see cref="PrintedOn"/> answers may: with the controller held, as the update's input told of it, and what the player says is printed on each. Asks no device.</summary>
    internal static int PrintedNow(GameSession session)
    {
        var printed = new HashCode();
        printed.Add(session.Devices.Held);
        foreach ((string kind, string labels) in session.Options.LabelsByKind)
        {
            printed.Add(kind);
            printed.Add(labels);
        }

        return printed.ToHashCode();
    }

    /// <summary>
    /// Where the buttons stand instead of the display's corner, where a page has no room under its foot for them: the
    /// right edge of the first and the top of their words' cells; null in the corner.
    /// </summary>
    public Vector2I? At { get; set; }

    /// <summary>Where the buttons are laid in the corner of instead of the display: the sheet they stand on.</summary>
    internal Rect2? Within { get; set; }

    /// <summary>How far round a button a tap takes it.</summary>
    private protected virtual int TapReach => Reach;

    /// <summary>Where the words of the buttons at the foot of <paramref name="display"/> stand down: their cells' tops.</summary>
    public static int FootWordsY(Rect2 display) => Mathf.FloorToInt(display.End.Y) - Inset - SmallHeight;

    /// <summary>
    /// Lays <paramref name="buttons"/> in the corner, the first rightmost, none where there are none, and
    /// <paramref name="notice"/>, where there is one, at the bottom left, in the buttons' lettering, cut short where it does
    /// not fit beside them; laid again only as they, the notice, the display, or how they are marked change, as another
    /// controller is pressed or the player says what one's buttons are labelled.
    /// </summary>
    public void Show(IReadOnlyList<Button> buttons, Notice? notice = null)
    {
        ArgumentNullException.ThrowIfNull(buttons);
        Rect2 display = Within ?? ScreenLayer.WholeDisplayAround(this);
        int printed = PrintedNow(_session);
        if (_laid is { } laid && laid.Display == display && laid.At == At && laid.Buttons.SequenceEqual(buttons) && laid.Notice == notice && laid.Printed == printed)
            return;
        _laid = (display, At, [.. buttons], notice, printed);
        TitleMark mark = MarkNow();
        foreach (Node child in GetChildren())
        {
            RemoveChild(child);
            child.QueueFree();
        }

        _areas.Clear();
        _marks.Clear();
        Lay(display, mark, buttons, notice);
    }

    /// <summary>Lays <paramref name="buttons"/> and <paramref name="notice"/> in <paramref name="display"/>, marked as <paramref name="mark"/> says, noting where each is taken.</summary>
    private protected virtual void Lay(Rect2 display, TitleMark mark, IReadOnlyList<Button> buttons, Notice? notice)
    {
        (int edge, int y) = At is { } at ? (at.X, at.Y) : (Mathf.FloorToInt(display.End.X) - Inset, FootWordsY(display));
        foreach (Button button in buttons)
        {
            (Node2D laidButton, Rect2 area, Rect2[] marks) = Lay(_session, _lettering, _font, button.Control, button.Said ?? _session.Text.Get(button.Words), mark, edge, y, paired: button.Paired, colour: button.Colour);
            AddChild(laidButton);
            _areas.Add((button.Control, area));
            _marks.AddRange(new[] { button.Control, button.Paired }.OfType<string>().Zip(marks));
            edge = (int)area.Position.X - Gap;
        }

        if (notice is not { } said)
            return;
        int left = Mathf.CeilToInt(display.Position.X) + Inset;
        Node2D words = Noticed(said.Words, left, y, edge);
        words.Modulate = said.Colour;
        AddChild(words);
    }

    /// <summary>
    /// <paramref name="said"/> laid from <paramref name="left"/>, <paramref name="y"/> down, ending before
    /// <paramref name="edge"/>: a notice that would come closer to the buttons than they stand to each other is cut short,
    /// its last letters "..." in place of the rest.
    /// </summary>
    private Node2D Noticed(string said, int left, int y, int edge)
    {
        for (int kept = said.Length; ; kept--)
        {
            string words = kept == said.Length ? said : said[..kept].TrimEnd() + "...";
            (Node2D laid, int width) = Holding(_font, words) is { } font
                ? TitleRestLook.Tight("Notice", words, font, left, y)
                : TitleRestLook.Tight(_session.Content, "Notice", words, OptionsMenuLook.Lettering.Small, left, y);
            if (left + width <= edge || kept == 0)
                return laid;
            laid.Free();
        }
    }

    /// <summary>Whether <paramref name="input"/> presses the button marked <paramref name="control"/>: by the button bound to it, or by a click or a tap on it while it is laid.</summary>
    public bool Pressed(GameInput input, string control)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!_areas.Any(each => each.Control == control))
            return false;
        if (input.Pointer.Pressed && input.Pointer.On(this) is { } at && _areas.Any(each => each.Control == control && each.Area.Grow(TapReach).HasPoint(at)))
            return true;
        // A button that confirms or starts, or cancels on a page that goes back, is not taken as the corner's too: whatever
        // button did, on whatever device and however it is labelled, as a controller's printed A confirms where the
        // cartridge's B lies on another, the corner takes no button in that update.
        if (input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || (_goesBack && input.WasPressed(GameAction.Cancel)))
            return false;
        return AskedBy(control) is { } asked && input.WasPressed(asked);
    }

    /// <summary>Whether the button marked <paramref name="control"/> is held in <paramref name="input"/>, while it is laid.</summary>
    public bool Held(GameInput input, string control)
    {
        ArgumentNullException.ThrowIfNull(input);
        return _areas.Any(each => each.Control == control) && AskedBy(control) is { } asked && input.IsHeld(asked);
    }

    /// <summary>
    /// Whether <paramref name="input"/> clicks or taps the mark of <paramref name="control"/> while it is laid, as the mark of one
    /// control of a button of two, which the rest of the button does not take; reaching out from the mark but towards the
    /// other's.
    /// </summary>
    public bool TapsMark(GameInput input, string control)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Pointer.Pressed && input.Pointer.On(this) is { } at
            && _marks.Any(each => each.Control == control && each.Area.GrowIndividual(TapReach, TapReach, 0, TapReach).HasPoint(at));
    }

    /// <summary>Whether the pointer stands on a button of the corner, which a page's rows then take nothing of.</summary>
    public bool On(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        return IsVisibleInTree() && pointer.On(this) is { } at && _areas.Any(each => each.Area.Grow(TapReach).HasPoint(at));
    }

    /// <summary>The corner's lettering where it has every letter of <paramref name="words"/>; none where it lacks one, as it has no figures, the menus' small lettering taking its place.</summary>
    private static LetterFont? Holding(LetterFont? font, string words) => font is not null && words.ToUpperInvariant().All(font.Has) ? font : null;

    /// <summary>
    /// The rows of the corner's words' cells their letters are drawn in, from the top: from the top of an H to the row
    /// under its foot, the line the words sit on.
    /// </summary>
    public static (int Top, int End) WordsInk(LetterFont? font)
    {
        return font?.InkOf('H') is { } ink ? (ink.Position.Y, ink.End.Y) : (0, SmallHeight);
    }

    /// <summary>
    /// One button, its glyph and <paramref name="words"/>, ending at <paramref name="edge"/>, its words
    /// <paramref name="y"/> down, in <paramref name="font"/> or the menus' small lettering; where its glyph and words lie, and
    /// where each glyph does, none where it is marked by none. A button of two controls, as left and right are to change a
    /// value, has the glyph of each, side by side. Its words are in <paramref name="colour"/>, where one is given.
    /// </summary>
    public static (Node2D Button, Rect2 Area, Rect2[] Marks) Lay(GameSession session, MessageLettering? lettering, LetterFont? font, string control, string words,
        TitleMark mark, int edge, int y, (int Top, int End)? wordsInk = null, string? paired = null, Color? colour = null)
    {
        ArgumentNullException.ThrowIfNull(session);
        var holder = new Node2D { Name = control };
        font = Holding(font, words);
        (Node2D laid, int wordsWidth) = font is not null
            ? TitleRestLook.Tight("Words", words, font, 0, y)
            : TitleRestLook.Tight(session.Content, "Words", words, OptionsMenuLook.Lettering.Small, 0, y);
        (int top, int end) = wordsInk ?? WordsInk(font);
        string[] keys = mark == TitleMark.Glyph && lettering is not null
            ? [.. new[] { control, paired }.OfType<string>().Select(each => lettering.GlyphOf(PrintedOn(session, each) ?? Schemes.CartridgeControls.ControlOf(session.Options, each))).OfType<string>().Select(button => KeyOf(session, button))]
            : [];
        Texture2D[] keycaps = [.. keys.Select(key => session.Content.LoadTexture(key))];
        int markWidth = keycaps.Length == 0 ? 0 : keycaps.Sum(keycap => keycap.GetWidth()) + (keycaps.Length - 1) * PairGap + MarkGap;
        int left = edge - wordsWidth - markWidth, pen = left;
        var marks = new List<Rect2>();
        foreach ((string key, Texture2D keycap) in keys.Zip(keycaps))
        {
            marks.Add(new Rect2(pen, y, keycap.GetWidth(), SmallHeight));
            // The key stands in the middle of the words' letters, from their tops to the line they sit on. It is outlined as they
            // are, and its letters are black on it.
            var marked = new Node2D { Name = "Glyph", Position = new Vector2(pen, y + (top + end - keycap.GetHeight()) / 2) };
            TitleRestLook.Outline(marked, new TextureRect { Name = "Glyph", Texture = keycap, MouseFilter = Control.MouseFilterEnum.Ignore });
            if (ButtonPicture.LettersOf(session.Content, session.Text, key) is { } letters)
            {
                letters.Modulate = Colors.Black;
                marked.AddChild(letters);
            }

            holder.AddChild(marked);
            pen += keycap.GetWidth() + PairGap;
        }

        laid.Position = laid.Position with { X = left + markWidth };
        if (colour is { } tint)
            laid.Modulate = tint;
        holder.AddChild(laid);
        return (holder, new Rect2(left, y, markWidth + wordsWidth, SmallHeight), [.. marks]);
    }

    /// <summary>SELECT's key, whose letters stand a pixel taller than the corner's words, and the one a pixel less tall, which stands centred on the words' line, as half a pixel cannot be.</summary>
    private const string SelectKey = "messages/lettering/key_select.png", LowSelectKey = "messages/lettering/key_select_low.png";

    /// <summary>The white key the visor shows <paramref name="button"/> as (<see cref="VisorMessagesData.Keys"/>), which marks a button of the corner: SELECT's the less tall of its two.</summary>
    /// <param name="session">The running game, whose visor's pictures are read.</param>
    /// <param name="button">The button's glyph, by its picture's path.</param>
    /// <exception cref="ContentException">The visor has no key for it.</exception>
    private static string KeyOf(GameSession session, string button)
    {
        string key = VisorBand.DataOf(session.Content).Keys.TryGetValue(button, out string? shown) ? shown
            : throw new ContentException(VisorBand.DataFile, $"has no key for the button {button}.");
        return key == SelectKey ? LowSelectKey : key;
    }

    /// <summary>
    /// What a menu asks by <paramref name="control"/>: a button of the corner is pressed by the device's own button for it, as
    /// the menus' other buttons are, whatever the game in play is controlled by.
    /// </summary>
    private static GameAction? AskedBy(string control) => control switch
    {
        Data.Controls.A => GameAction.Confirm,
        Data.Controls.B => GameAction.Cancel,
        Data.Controls.X => Actions.MenuThird,
        Data.Controls.Y => Actions.MenuFourth,
        Data.Controls.Select => Actions.MenuOther,
        Data.Controls.L => Actions.MenuPageLeft,
        Data.Controls.R => Actions.MenuPageRight,
        _ => null,
    };
}
