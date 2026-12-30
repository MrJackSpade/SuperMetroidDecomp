using Engine.Ui;
using Engine.Content;
using Engine.Core;
using Engine.Looks;
using Engine.Shared;
using Godot;

namespace Game;

/// <summary>
/// A message shown as light on glass, in place of the cartridge's box, with MODERN BANNERS: a band across the whole display,
/// the room behind it frosted, curved as the glass of Samus's visor is where the HUD is on the visor, and flat otherwise. In it the item, in the pause screen's options box, beside its title; under it how the item is used, and
/// its description smaller under a faint rule, all in the visor's cyan. A station's or the ship's notice is laid otherwise, its
/// words from the left on orange glass, and the answers of its question under them, the one chosen lit (<see cref="BandMessage"/>).
/// An item's words are first read in the Chozo's script, and decode into the player's letters (<see cref="ChozoScript"/>).
/// </summary>
/// <remarks>
/// It powers on as the message's window first opens, pulls into focus and types its lines out; it shuts as the window closes
/// (<see cref="Open"/>), within the cartridge's updates for closing (<see cref="VisorBandGlass"/>). Its words are drawn off screen
/// once, at the display's own size, with their glow, and the band's shader lays them over the room, on the band alone. The
/// room is seen through the band as frosted glass, blurred and in the visor's light, and darker still under the words, so
/// that they stand out on a small screen and the band keeps something of the room.
/// </remarks>
public sealed partial class VisorBand : ShownMessage, IStepsWhileShown
{
    /// <summary>The data file of what the messages on the visor are drawn with.</summary>
    public const string DataFile = "hud/visor_messages.json";

    /// <summary>How much the band is curved, as the visor's glass curves it: none where it lies flat.</summary>
    public float Curve { get; }

    /// <summary>The game it is shown in, whose settings say whether anything of it moves.</summary>
    private readonly GameSession _session;

    /// <summary>The measures it is laid out by, from its data: its padding, gaps and how far its glow reaches.</summary>
    private readonly VisorBandLayoutData _layout;

    /// <summary>How its glass opens, closes and lives once open, from its data.</summary>
    private readonly VisorGlassData _glass;

    /// <summary>What an answer not chosen is drawn in.</summary>
    private readonly Color _unchosen;

    /// <summary>Whether its glass is orange, as a notice's is, and not the visor's cyan; and whether the display's corners are dark while it shows.</summary>
    private readonly bool _warm, _darkens;

    /// <summary>Everything of the message that is drawn off screen: its words and the item's picture.</summary>
    private readonly Control _content = new() { Name = "Content", MouseFilter = MouseFilterEnum.Ignore };

    /// <summary>How far down the standard screen the band begins, and how tall it is, in pixels.</summary>
    private readonly int _top, _height;

    /// <summary>Where on the standard screen the box about the item's picture lies; null for a message with no picture.</summary>
    private readonly Rect2I? _frame;

    /// <summary>What of the standard screen the words and the item's picture take, which the glass darkens under.</summary>
    private readonly Rect2 _wordsBox;

    /// <summary>Where on the standard screen each of its lines lies, from the top down, the rule and the answers among them.</summary>
    private readonly List<Rect2> _rows = [];

    /// <summary>For each of its lines, the row under the lowest its ink can reach.</summary>
    private readonly List<float> _feet = [];

    /// <summary>The words of its two answers and the arrow that stands before the one chosen; null for a message that asks nothing.</summary>
    private readonly (BandWord Yes, BandWord No, Control Arrow)? _answers;

    // The words as drawn off screen, and what the band's shader is given: the same in the visor's colours, with their glow.
    /// <summary>The words drawn off screen in their own colours, and the same turned to the visor's with their glow, each at the display's size.</summary>
    private readonly SubViewport _drawn = OffScreen("Drawn"), _lit = OffScreen("Lit");

    /// <summary>What the band's shader draws over: the display's whole width, a little taller than the band for its glow.</summary>
    private readonly ColorRect _band = new() { Name = "Band", MouseFilter = MouseFilterEnum.Ignore, Visible = false };

    /// <summary>The materials of the band itself (<see cref="BandCode"/>) and of the turning of its words to the visor's colours (<see cref="LitCode"/>).</summary>
    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(BandCode) }, _lighting = new() { Shader = KeptShaders.Of(LitCode) };

    /// <summary>The dark toward the display's corners, there as long as the band is.</summary>
    private readonly VisorCorners _corners = new() { Visible = false };

    /// <summary>The mods' looks of the message, which may draw its words in their place; none where no mod gives one, for which nothing is made or worked out.</summary>
    private readonly MessageLooks? _looks;

    /// <summary>What lies on each of its lines of words, the rule left out.</summary>
    private readonly List<LaidLine> _laid = [];

    /// <summary>Where on the standard screen the corner is that its words are laid from.</summary>
    private readonly Vector2I _wordsCorner;

    /// <summary>An item's words as they decode from the Chozo's script; none for a notice.</summary>
    private readonly ChozoScript? _script;

    /// <summary>Whether the words are drawn by the band itself, in the script or not, and not by a mod's look in their place.</summary>
    private bool _drawsOwnWords = true;

    // Its clock, in updates from its first showing (none before), and the update it began to close.
    /// <summary>
    /// How many updates it has been open, below nothing before it first opens; how many it had been as it began to close, below
    /// nothing until it does; and how far open the message's window was last, by which its closing is told.
    /// </summary>
    private int _updates = -1, _closedAt = -1, _lastRadius;

    /// <summary>How much the glass curves the band, as its shader's <c>curve</c>: on the visor's glass as on the cartridge's own visor.</summary>
    private const float GlassCurve = 0.10f;

    /// <summary>
    /// The band showing <paramref name="message"/> about the line <paramref name="centreY"/> pixels down the screen, kept below
    /// <paramref name="below"/>; words in <paramref name="font"/>; <paramref name="curved"/> with the visor's glass, or flat;
    /// the display's corners dark while it shows where it <paramref name="darkens"/> them.
    /// </summary>
    /// <param name="session">The game it is shown in, whose content its lettering, pictures and measures are read from.</param>
    /// <param name="message">What it says; one that is a notice has orange glass.</param>
    /// <param name="font">The file of the lettering of all but its description, which has a smaller one of its own.</param>
    /// <param name="centreY">Where the band's middle is asked to be, in the standard screen's pixels; it keeps off the screen's foot.</param>
    /// <param name="below">The lowest row of the HUD's, which it never rises over even where it is too tall for the screen under it.</param>
    /// <param name="curved">Whether it bends as the visor's glass does.</param>
    /// <param name="darkens">Whether the display's corners are dark while it shows.</param>
    public VisorBand(GameSession session, BandMessage message, string font, int centreY, int below, bool curved, bool darkens)
    {
        Curve = curved ? GlassCurve : 0;
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(message);
        (_session, _warm, _darkens) = (session, message.IsNotice, darkens);
        (Name, Size, MouseFilter, TextureFilter) = ("VisorBand", GameSession.StandardScreen, MouseFilterEnum.Ignore, TextureFilterEnum.Nearest);
        VisorMessagesData data = DataOf(session.Content);
        _layout = data.Layout;
        _glass = data.Glass;
        VisorBandLayoutData at = data.Layout;
        // The colours the words are drawn in, which the glass turns to the visor's: the pause screen's lit labels' amber, the
        // brightest; white; its panels' grey, dim; and an answer not chosen.
        (Color title, Color rim) = (new Color(data.Colours.Title), new Color(data.Colours.Rule));
        List<double> unchosen = data.Colours.Unchosen.Count == 3 ? data.Colours.Unchosen
            : throw new ContentException(DataFile, $"gives the colour of an answer not chosen as {data.Colours.Unchosen.Count} numbers, where it is red, green and blue.");
        _unchosen = new Color((float)unchosen[0], (float)unchosen[1], (float)unchosen[2]);
        LetterFont letters = LetterFont.Read(session.Content, font);
        var words = new BandLetters(letters, null, Space: letters.Cell.X, LineGap: at.UseGap);

        // Everything is laid from the words' own top left corner, and then put where the band comes to lie.
        var column = new Control { Name = "Words", MouseFilter = MouseFilterEnum.Ignore };
        var lines = new List<Rect2I>();

        // What was last laid, line by line.
        List<List<LaidPiece>> pieces = [];
        int bottom = 0;
        if (!message.IsNotice)
            Add(words.Lay(column, [[new BandPiece(message.Title)]], Vector2I.Zero, at.WordsWidth, 0, title, Pieces()), words, MessagePart.Title);
        if (message.Use.Count > 0)
            Add(words.Lay(column, message.Use, new Vector2I(0, message.IsNotice ? 0 : bottom + at.TitleGap), at.WordsWidth, 0, message.IsNotice ? title : Colors.White, Pieces()), words, MessagePart.Use);
        if (message.Answers is { } answers)
        {
            // The arrow, then the answers three cells apart.
            int cell = letters.Cell.X, answersAt = bottom + 2 * at.UseGap, noAt = cell + Math.Max(3, answers.Yes.Length) * cell + 3 * cell;
            var arrow = new Control { Name = "Arrow", MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(0, answersAt) };
            arrow.Draw += () => arrow.DrawColoredPolygon([new Vector2(1, 0), new Vector2(6, 3), new Vector2(1, 6)], title);
            var yes = new BandWord(words, answers.Yes, Colors.White) { Name = "Yes", Position = new Vector2(cell, answersAt) };
            var no = new BandWord(words, answers.No, Colors.White) { Name = "No", Position = new Vector2(noAt, answersAt) };
            foreach (Control part in new[] { arrow, yes, no })
                column.AddChild(part);
            _answers = (yes, no, arrow);
            Pieces().Add([new LaidPiece(new BandPiece(answers.Yes), yes), new LaidPiece(new BandPiece(answers.No), no)]);
            Add([new Rect2I(0, answersAt, noAt + words.WidthOf(answers.No), words.InkHeight)], words, MessagePart.Answers);
            Choose(yes: true);
        }

        if (message.Description.Count > 0)
        {
            int rule = bottom + at.RuleAbove;
            var small = new BandLetters(LetterFont.Read(session.Content, data.SmallLetters), LetterFont.Read(session.Content, data.SmallMarks), Space: at.SmallSpace, LineGap: at.SmallLineGap);
            List<Rect2I> described = small.Lay(column, message.Description, new Vector2I(0, rule + at.RuleGap), at.WordsWidth, at.DescriptionGap, Colors.White, Pieces());
            int across = lines.Concat(described).Max(line => line.Size.X);
            column.Draw += () => column.DrawRect(new Rect2(0, rule, across, 1), rim);
            Add([new Rect2I(0, rule, across, 1)], null, null);
            Add(described, small, MessagePart.Description);
        }

        int width = lines.Max(line => line.Size.X), framed = message.Picture is null ? 0 : at.FrameSize + at.FrameGap, inner = Math.Max(message.Picture is null ? 0 : at.FrameSize, bottom);
        _height = at.Pad + inner + at.Pad;
        // A band taller than the room under the HUD keeps its top in that room and runs off the foot of the screen.
        _top = Math.Max(below + at.Inset, Math.Min(centreY - _height / 2, GameSession.StandardScreen.Y - at.Inset - _height));
        var corner = new Vector2I((GameSession.StandardScreen.X - framed - width) / 2, _top + at.Pad);
        var columnAt = new Vector2I(corner.X + framed, corner.Y);
        (column.Position, _wordsCorner) = (columnAt, columnAt);
        if (!message.IsNotice)
        {
            _script = new ChozoScript(session.Content, _laid, data.Script);
            column.AddChild(_script);
        }

        _content.AddChild(column);
        if (message.Picture is { } item)
        {
            _frame = new Rect2I(corner, new Vector2I(at.FrameSize, at.FrameSize));
            Show(session.Content.LoadTexture(data.Frame));
            Show(item);

            void Show(Texture2D picture) => _content.AddChild(new TextureRect
            {
                Texture = picture, Position = corner + (new Vector2I(at.FrameSize, at.FrameSize) - (Vector2I)picture.GetSize()) / 2, MouseFilter = MouseFilterEnum.Ignore,
            });
        }

        _rows.AddRange(lines.Select(line => new Rect2(line.Position + columnAt, line.Size)));
        _wordsBox = _rows.Aggregate((a, b) => a.Merge(b));
        if (_frame is { } frame)
            _wordsBox = _wordsBox.Merge(new Rect2(frame.Position, frame.Size));
        for (int line = 0; line < _feet.Count; line++)
            _feet[line] += columnAt.Y;
        _drawn.AddChild(_content);
        _lit.AddChild(_drawn);
        _lighting.SetShaderParameter("drawn", _drawn.GetTexture());
        VisorBandColoursData colours = data.Colours;
        foreach ((string name, List<double> shade, ShaderMaterial on) in new (string, List<double>, ShaderMaterial)[]
                 {
                     ("brightest", colours.Brightest, _lighting), ("visor_light", colours.Light, _lighting), ("dim", colours.Dim, _lighting),
                     ("brightest", colours.Brightest, _look), ("visor_light", colours.Light, _look), ("ghost_tint", colours.Ghost, _look),
                     ("glass", colours.Glass, _look), ("roll_light", colours.Roll, _look), ("orange", colours.Orange, _look),
                 })
        {
            on.SetShaderParameter(name, shade.Count == 3 ? new Vector3((float)shade[0], (float)shade[1], (float)shade[2])
                : throw new ContentException(DataFile, $"gives the band's colour \"{name}\" as {shade.Count} numbers, where it is red, green and blue."));
        }

        _lit.AddChild(new ColorRect { Name = "Lighting", Material = _lighting, AnchorRight = 1, AnchorBottom = 1 });
        _look.SetShaderParameter("words", _lit.GetTexture());
        _look.SetShaderParameter("curve", Curve);
        _band.Material = _look;
        AddChild(_lit);
        AddChild(_band);
        AddChild(_corners);
        if (MessageLooks.In(session) is { } looksIn)
            _looks = LooksIn(looksIn, new SeenBandMessage(this, message, _laid, columnAt));

        // Where what is laid next is kept, line by line.
        List<List<LaidPiece>> Pieces() => pieces = [];

        // Lines laid in letters, whose ink may reach below them, or a rule, whose does not and which is no line of words.
        void Add(List<Rect2I> laid, BandLetters? letters, MessagePart? part)
        {
            if (letters is not null)
                LaidLine.Keep(_laid, part!.Value, lines.Count, laid, letters, pieces);
            lines.AddRange(laid);
            _feet.AddRange(laid.Select(line => (float)(letters?.InkFoot(line) ?? line.End.Y)));
            bottom = laid[^1].End.Y;
        }
    }

    /// <summary>The mods' looks of the message, which they see as <paramref name="seen"/>, over play in <paramref name="room"/>, in front of its words.</summary>
    private MessageLooks LooksIn(Engine.World.Room room, SeenBandMessage seen)
    {
        try
        {
            var looks = new MessageLooks(room, new LookedAtWords(this, seen), Words);
            _content.AddChild(looks);
            return looks;
        }
        catch
        {
            Free();
            throw;
        }
    }

    /// <summary>
    /// The band's words as a mod's look of a message may draw them in their place (<c>draw_message_words</c>), all of them: what is
    /// drawn among them, as a button's key, stays the band's.
    /// </summary>
    private sealed class LookedAtWords(VisorBand band, SeenBandMessage seen) : IDrawnByLook
    {
        public string LookName => "message_words";

        public object Seen => seen;

        public void ShowOwn(bool shown) => band.ShowOwnWords(shown);
    }

    /// <summary>Shows the band's own words, an item's in the Chozo's script until they are read, or where not <paramref name="shown"/>, as a mod's look draws them, none.</summary>
    private void ShowOwnWords(bool shown)
    {
        _drawsOwnWords = shown;
        foreach (BandWord word in _laid.SelectMany(line => line.Pieces).Select(piece => piece.Node).OfType<BandWord>())
            word.Visible = shown && _script is not { IsRead: false };
        _script?.Show(shown);
    }

    /// <summary>A clear picture to draw into off screen, which is drawn only when asked.</summary>
    /// <param name="name">What its node is called.</param>
    private static SubViewport OffScreen(string name) => new()
    {
        Name = name, TransparentBg = true, Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
        CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
    };

    /// <summary>What the messages on the visor are drawn with, as <paramref name="content"/> holds it.</summary>
    /// <param name="content">The game's content <see cref="DataFile"/> is read from, any mods laid over it.</param>
    public static VisorMessagesData DataOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        VisorMessagesData data = content.Data<VisorMessagesData>(DataFile);
        return data;
    }

    /// <summary>The arrow moves before the answer chosen and it lights, the other dimmed.</summary>
    /// <param name="yes">True for the first answer, false for the second; a message that asks nothing takes no notice.</param>
    public override void Choose(bool yes)
    {
        if (_answers is not { } answers)
            return;
        answers.Arrow.Position = answers.Arrow.Position with { X = (yes ? answers.Yes : answers.No).Position.X - answers.Yes.Position.X };
        (answers.Yes.Ink, answers.No.Ink) = yes ? (Colors.White, _unchosen) : (_unchosen, Colors.White);
        if (_updates >= 0)
            _looks?.DrawWords();
        DrawWords();
    }

    /// <inheritdoc/>
    public override void Holds(int updates) => HeldFor = updates;

    /// <summary>How many updates it was told it is held for before it can go (<see cref="Holds"/>).</summary>
    internal int HeldFor { get; private set; }

    /// <summary>The updates since it first showed, for a look of the message; none before it does.</summary>
    internal int ShownFor => Math.Max(0, _updates);

    /// <summary>Whether it has begun to close, for a look of the message.</summary>
    internal bool IsClosing => _closedAt >= 0;

    /// <summary>How the glass stands now.</summary>
    internal GlassState State => VisorBandGlass.At(_glass, _updates / 60f, _closedAt < 0 ? null : (_updates - _closedAt) / 60f, _rows, VisorOptics.Moves(_session.Configuration));

    /// <inheritdoc/>
    public override Rect2? AnswerArea(bool yes)
    {
        if (_answers is not { } answers)
            return null;
        BandWord answer = yes ? answers.Yes : answers.No;
        return new Rect2(((Control)answer.GetParent()).Position + answer.Position, answer.Size);
    }

    /// <summary>
    /// Follows the window: its first opening starts the band's clock, and its closing from its fullest shuts the band,
    /// silently, as the cartridge's box closes (#5178).
    /// </summary>
    /// <param name="centreY">The middle line of the window, which the band does not follow: it was placed as it was made.</param>
    /// <param name="radius">How far the window is open to either side of that line, in pixels; its first fall begins the closing.</param>
    /// <param name="fullRadius">How far it opens at most, which nothing here goes by.</param>
    public override void Open(int centreY, int radius, int fullRadius)
    {
        if (_updates < 0 && radius > 0)
        {
            _updates = 0;
            _script?.Begin(HeldFor);
            ShowOwnWords(shown: true);
            _looks?.DrawWords();
        }

        if (radius < _lastRadius && _closedAt < 0)
            _closedAt = _updates;

        _lastRadius = radius;
        QueueRedraw();
    }

    /// <summary>One update of the band's own clock, once it has begun to open.</summary>
    public void Step()
    {
        if (_updates < 0)
            return;
        _updates++;
        // A message that is going stays as it is.
        bool decoded = !IsClosing && _script?.Step(_updates, VisorOptics.Moves(_session.Configuration)) == true && _drawsOwnWords;
        if (decoded)
            ShowOwnWords(shown: true);
        if (_looks?.Step() == true || decoded)
            DrawWords();
        QueueRedraw();
    }

    /// <summary>Has the words drawn again, once: first, as the answer chosen changes, as an item's words decode, as a mod's look of the message asks, and as the display's size does.</summary>
    private void DrawWords() => (_drawn.RenderTargetUpdateMode, _lit.RenderTargetUpdateMode) = (SubViewport.UpdateMode.Once, SubViewport.UpdateMode.Once);

    /// <summary>
    /// What of the standard screen each line is revealed in, as it is typed: from where the line above's ends, or the band's
    /// top, to as low as its letters' ink can reach, so that its accents and the tails of its commas are revealed with its
    /// letters; a rule as it lies. As far across as the line, or as its words in the Chozo's script reach, or as a look that draws its words said it reaches.
    /// </summary>
    internal List<Rect2> Revealed
    {
        get
        {
            var revealed = new List<Rect2>();
            float from = _top;
            for (int row = 0; row < Math.Min(_rows.Count, VisorBandGlass.MostRows); row++)
            {
                Rect2 line = _rows[row];
                float foot = Math.Max(line.End.Y + 1, _feet[row]);
                revealed.Add(line.Size.Y < 3 ? line : new Rect2(line.Position.X, from, RightOf(row) - line.Position.X, foot - from));
                from = line.Size.Y < 3 ? line.End.Y + 1 : foot;
            }

            return revealed;
        }
    }

    /// <summary>How far across the row at <paramref name="row"/> is shown: to its own end, or as far past it as its words in the Chozo's script reach, or as a look that draws its words said they reach.</summary>
    private float RightOf(int row)
    {
        float right = _rows[row].End.X;
        if (_drawsOwnWords && _script?.ReachOf(row) is { } script)
            right = Math.Max(right, _wordsCorner.X + script);
        if (_looks is not null && _laid.FindIndex(laid => laid.Row == row) is >= 0 and int seen && _looks.ReachOf(seen) is { } reach)
            right = Math.Max(right, (float)reach);
        return right;
    }

    /// <summary>What of the standard screen the glass is darker under: the words and the item's picture, as far across as each line is shown.</summary>
    internal Rect2 DarkUnder =>
        _wordsBox with { Size = _wordsBox.Size with { X = Math.Max(_wordsBox.End.X, Enumerable.Range(0, _rows.Count).Max(RightOf)) - _wordsBox.Position.X } };

    /// <summary>What of the standard screen the words are drawn in, off screen: the band, and what its glow reaches past it.</summary>
    private Rect2 Words => new(0, _top - _layout.Reach, GameSession.StandardScreen.X, _height + 2 * _layout.Reach);

    /// <inheritdoc/>
    public override void _Draw()
    {
        GlassState state = State;
        _band.Visible = _updates >= 0 && (state.Shown || state.Ghost > 0.01f || state.Dot > 0.01f);
        _corners.Visible = _band.Visible && _darkens;
        if (!_band.Visible)
            return;

        // The words are drawn at the display's own size, so that the glass reads them pixel for pixel.
        Viewport screen = GetViewport();
        Vector2 target = screen.GetTexture().GetSize();
        Transform2D toScreen = screen.GetFinalTransform() * GetGlobalTransformWithCanvas();
        Vector2 scale = toScreen.Scale;
        Rect2 words = Words;
        var size = (Vector2I)(words.Size * scale).Ceil();
        if (_drawn.Size != size || _drawn.RenderTargetUpdateMode == SubViewport.UpdateMode.Disabled)
        {
            (_drawn.Size, _lit.Size) = (size, size);
            _drawn.CanvasTransform = new Transform2D(0, scale, 0, -words.Position * scale);
            _lighting.SetShaderParameter("ring", new Vector2(0.0035f, 0.006f) * target / size);
            DrawWords();
        }

        Rect2 whole = ScreenLayer.WholeDisplayAround(this);
        (_band.Position, _band.Size) = (new Vector2(whole.Position.X, words.Position.Y - _layout.Reach), new Vector2(whole.Size.X, words.Size.Y + 2 * _layout.Reach));
        _corners.Show(state.Presence * state.There);

        Vector2 At(Vector2 point) => toScreen * point / target;
        Vector4 Span(Rect2 rect)
        {
            Vector2 from = At(rect.Position), to = At(rect.End);
            return new Vector4(from.X, from.Y, to.X, to.Y);
        }
        Vector2 pixel = At(Vector2.One) - At(Vector2.Zero);

        List<Rect2> revealed = Revealed;
        int count = revealed.Count;
        var rows = new Vector4[VisorBandGlass.MostRows];
        var typed = new float[VisorBandGlass.MostRows];
        for (int row = 0; row < count; row++)
            (rows[row], typed[row]) = (Span(revealed[row]), state.Typed[row]);

        float middle = _top + _height / 2f, half = _height / 2f + _layout.EdgeOut;
        foreach ((string name, Variant value) in new (string, Variant)[]
                 {
                     ("words_at", Span(new Rect2(words.Position, (Vector2)size / scale))), ("there", state.There), ("warm", _warm ? 1f : 0f),
                     ("open_y", state.Open), ("across", state.Across), ("gain", state.Gain), ("blur", state.Blur),
                     ("pull", state.Scale), ("picture", state.Picture), ("ghost", state.Ghost), ("dot_glow", state.Dot), ("shown", state.Shown ? 1f : 0f),
                     ("jolt", state.Jolt), ("breath", state.Breath), ("rim", state.Rim), ("roll", state.Roll), ("words_box", Span(DarkUnder)),
                     ("spark", state.Letters.Turn), ("spark_glow", state.Letters.Glow), ("spark_share", _glass.SparkShare),
                     ("flare", state.Letters.Flare), ("flare_glow", state.Letters.FlareGlow), ("flare_fading", state.Letters.Fading), ("flare_share", _glass.FlareShare),
                     ("pixel", pixel), ("centre_y", At(new Vector2(0, middle)).Y), ("half_height", half * pixel.Y),
                     ("picture_rect", _frame is { } frame ? Span(frame) : new Vector4(-1, -1, -1, -1)),
                     ("rows", rows), ("typed", typed), ("row_count", count),
                 })
            _look.SetShaderParameter(name, value);
    }

    /// <summary>The words in the visor's colours, with how much they glow at each place as the fourth of them: a ring of what is drawn about it.</summary>
    private const string LitCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_disabled;
        uniform sampler2D drawn : filter_linear, repeat_disable;
        uniform vec2 ring;
        uniform vec3 brightest;
        uniform vec3 visor_light;
        uniform vec3 dim;

        // The words' own colours turned to the visor's cyan: the amber title brightest, white words cyan, grey dim.
        vec3 cyan(vec3 c) {
            float l = max(c.r, max(c.g, c.b));
            if (c.r > c.g + 0.2) return brightest * l;
            if (l < 0.86 && abs(c.r - c.b) < 0.12) return dim * l / 0.74;
            return visor_light * l;
        }

        void fragment() {
            vec4 m = texture(drawn, UV);
            float around = 0.0;
            for (int i = 0; i < 12; i++) {
                float a = float(i) * 0.5236;
                vec4 by = texture(drawn, UV + vec2(cos(a), sin(a)) * ring);
                around += max(by.r, max(by.g, by.b)) * by.a;
            }
            COLOR = vec4(cyan(m.rgb) * m.a, around / 12.0);
        }
        """;

    /// <summary>
    /// The band over the room: light added to it, and the room behind the band hidden, seen only frosted through its glass. Positions are fractions of the screen;
    /// <c>pixel</c> is one of the standard screen's pixels.
    /// </summary>
    private const string BandCode = """
        shader_type canvas_item;
        render_mode unshaded, blend_premul_alpha;
        uniform sampler2D words : filter_linear, repeat_disable;
        uniform vec4 words_at;
        uniform float there = 1.0;
        uniform float warm;
        uniform float open_y;
        uniform float across;
        uniform float gain;
        uniform float blur;
        uniform float pull;
        uniform float picture;
        uniform float ghost;
        uniform float dot_glow;
        uniform float shown;
        uniform float curve;
        uniform vec2 jolt;
        uniform float breath;
        uniform float rim;
        uniform float roll;
        uniform float spark;
        uniform float spark_glow;
        uniform float spark_share;
        uniform float flare;
        uniform float flare_glow;
        uniform float flare_fading;
        uniform float flare_share;
        uniform vec2 pixel;
        uniform float centre_y;
        uniform float half_height;
        uniform vec4 picture_rect;
        uniform vec4 words_box;
        uniform vec4 rows[16];
        uniform float typed[16];
        uniform int row_count;
        uniform vec3 brightest;
        uniform vec3 visor_light;
        uniform vec3 ghost_tint;
        uniform vec3 glass;
        uniform vec3 roll_light;
        uniform vec3 orange;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        """ + VisorOptics.Shared + """
        // A number from nought to one for a place on the glass at a turn (a spark's or a flare's), alike each time asked.
        // Turns are wrapped so the sine stays small enough to scatter well however long the band is open.
        float pick(vec2 at, float turn) { return fract(sin(dot(at, vec2(12.9898, 78.233)) + mod(turn, 512.0) * 0.731) * 43758.5453); }

        vec4 light_at(vec2 at) {
            vec2 w = (at - words_at.xy) / (words_at.zw - words_at.xy);
            return w.x < 0.0 || w.y < 0.0 || w.x > 1.0 || w.y > 1.0 ? vec4(0.0) : textureLod(words, w, 0.0);
        }

        // Whether a place on the screen shows on the band as the glass bends, jolts and pulls it, as the band itself is found.
        float on_band(vec2 s) {
            vec2 q = bend(s - jolt, curve);
            q = vec2(0.5, centre_y) + (q - vec2(0.5, centre_y)) / pull;
            return step(abs(q.y - centre_y), half_height * open_y) * step(abs(q.x - 0.5), across);
        }

        // The visor's effect on the words, weak enough to leave the shapes of their letters clear, the description's small ones too.
        const float FRINGE = 0.0009, GLOW = 0.45, GHOST = 0.1, ROWS = 0.15;
        // The glass: how much its lines brighten it; how far the room seen through it is blurred, in pixels, near and far;
        // how much of it shows; and how much darker the glass and the room are under the words.
        const float STRIPES = 0.35, FROST_NEAR = 5.0, FROST_FAR = 11.0, FROST = 0.18, UNDER_WORDS = 0.5;

        void fragment() {
            vec2 s = SCREEN_UV;
            vec2 q = bend(s - jolt, curve);
            vec2 middle = vec2(0.5, centre_y);
            q = middle + (q - middle) / pull;
            float d = abs(q.y - centre_y);
            float inside = step(d, half_height * open_y) * step(abs(q.x - 0.5), across) * shown;
            vec2 cq = vec2(q.x, centre_y + (q.y - centre_y) / max(open_y, 0.02));

            vec4 here = light_at(cq);
            vec3 colour = here.rgb;
            if (blur > 0.0001) {
                for (int i = 0; i < 8; i++) {
                    float a = float(i) * 0.785;
                    colour += light_at(cq + vec2(cos(a), sin(a)) * blur * vec2(0.5625, 1.0)).rgb;
                }
                colour /= 9.0;
            } else {
                float fringe = FRINGE * (1.0 + 2.0 * abs(q.x - 0.5));
                colour = vec3(light_at(cq + vec2(fringe, 0.0)).r, here.g, light_at(cq - vec2(fringe, 0.0)).b);
            }

            // How much of this pixel's line is typed, the cursor at its end, and the picture's flash as it comes.
            float reveal = 0.0, cursor = 0.0, flash = 0.0;
            if (all(greaterThanEqual(cq, picture_rect.xy - pixel * 1.5)) && all(lessThanEqual(cq, picture_rect.zw + pixel * 1.5))) {
                reveal = step(0.001, picture);
                flash = (1.0 - picture) * reveal * 1.6;
            } else {
                for (int i = 0; i < row_count; i++) {
                    vec4 l = rows[i];
                    if (cq.y < l.y || cq.y > l.w) continue;
                    float p = typed[i];
                    if (l.w - l.y < 3.0 * pixel.y) {
                        float w = (l.z - l.x) * 0.5;
                        reveal = step(abs(cq.x - l.x - w), w * p) * step(0.001, p);
                    } else {
                        float edge = l.x - 4.0 * pixel.x + (l.z - l.x + 8.0 * pixel.x) * p;
                        reveal = step(cq.x, edge) * step(0.001, p);
                        cursor = step(edge - 3.0 * pixel.x, cq.x) * step(cq.x, edge) * step(p, 0.999) * step(0.001, p) * step(l.w - 7.0 * pixel.y, cq.y);
                    }
                }
            }

            // The background's lines drift down, twenty-eight rows each roll of the bar (four a second; even, so each roll ends
            // where the next begins), drawn soft so they slide rather than strobe.
            float row = 0.5 + 0.5 * sin((q.y / pixel.y - roll * 28.0) * 3.14159);
            vec3 band = glass * (1.0 + STRIPES * row) * (1.0 + 0.6 * breath) * inside;
            // How near the words this is, in pixels from their box, as a share of the glass darkened under them.
            vec2 from_words = max(max(words_box.xy - cq, cq - words_box.zw), 0.0) / pixel;
            float under = UNDER_WORDS * exp(-dot(from_words, from_words) / 160.0);
            band *= 1.0 - under;
            // Behind the words only: a faint bar rolling down the band, as a projector's light hums.
            float down = (q.y - centre_y + half_height) / (2.0 * half_height);
            float off = fract(down - roll + 0.5) - 0.5;
            band += roll_light * exp(-off * off / 0.03) * inside;
            float edge = abs(d - half_height * open_y);
            float running = rim < -0.5 ? 0.0 : smoothstep(0.16, 0.0, abs(q.x - rim));
            band += visor_light * smoothstep(0.0045 + blur, 0.0015, edge) * (1.0 - 30.0 * blur)
                * step(abs(q.x - 0.5), across) * step(0.01, open_y) * (0.65 + 0.5 * breath) * shown;
            band += brightest * smoothstep(0.006, 0.0015, edge) * running * step(abs(q.x - 0.5), across) * 0.35 * shown;

            float lit = inside * reveal * gain * (1.0 - 25.0 * blur);
            // The letters' sparks: now and then a dot of a letter swells and fades, and a soft glow the size of a letter
            // wells up about one and dies away. Only light: nothing about the words moves.
            vec2 dot_at = floor(cq / pixel);
            float lively = 1.0;
            if (spark_glow > 0.0 && pick(dot_at, spark) < spark_share)
                lively += spark_glow;
            if (flare_glow + flare_fading > 0.0) {
                vec2 size = pixel * vec2(6.0, 8.0), cell = floor(cq / size);
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++) {
                        vec2 near = cell + vec2(float(dx), float(dy));
                        vec2 away = (cq - (near + 0.5) * size) / pixel;
                        float soft = exp(-dot(away, away) / 9.0);
                        if (pick(near, flare) < flare_share) lively += flare_glow * soft;
                        if (pick(near, flare - 1.0) < flare_share) lively += flare_fading * soft;
                    }
            }
            lit *= lively;
            vec3 text = colour * lit + colour * flash * inside + brightest * cursor * inside * 0.85;
            text += visor_light * here.a * (0.3 + 0.7 * breath) * lit * GLOW;
            text += light_at(cq + vec2(0.006, 0.008)).rgb * lit * GHOST;
            text += light_at(q).rgb * ghost_tint * ghost * (1.0 - min(lit, 1.0));
            text *= 1.0 - ROWS + ROWS * sin(FRAGCOORD.y * 3.14159 / 1.6);

            vec3 light = band + text * 1.15;
            if (open_y > 0.0 && open_y < 1.0) {
                float line = smoothstep(0.0025, 0.0, abs(d - half_height * open_y)) * step(abs(q.x - 0.5), across);
                light += brightest * line * (1.0 - open_y) * 1.5 * shown;
            }
            float r = length((q - middle) * vec2(1.0, 0.5625));
            light += brightest * dot_glow * (smoothstep(0.006, 0.0, r) * 1.5 + smoothstep(0.05, 0.0, r) * 0.35);
            // The room through the band as frosted glass: blurred, in the visor's light, darker under the words. It is read
            // from the band's own rows alone, so nothing drawn above or below the band (the HUD) is frosted into it: two
            // rings of six about the pixel, the far one turned half a step.
            if (inside > 0.5) {
                // Only what lies behind the band itself is frosted into it, never the HUD beside it. Sampled at the
                // screen's own level, as derivatives are undefined in a branch that differs from pixel to pixel.
                vec3 behind = textureLod(screen, SCREEN_UV, 0.0).rgb;
                float taken = 1.0;
                for (int i = 0; i < 12; i++) {
                    float a = float(i) * 1.0472 + (i < 6 ? 0.0 : 0.5236);
                    vec2 at = SCREEN_UV + vec2(cos(a), sin(a)) * pixel * (i < 6 ? FROST_NEAR : FROST_FAR);
                    float on = on_band(at);
                    behind += textureLod(screen, at, 0.0).rgb * on;
                    taken += on;
                }
                light += visor_light * dot(behind / taken, vec3(0.3, 0.5, 0.2)) * 1.6 * FROST * (1.0 - under);
            }
            // A notice's glass is orange: the visor's light, and the room frosted in it, turned from cyan to amber.
            light = mix(light, vec3(light.g, light.g, light.r) * orange, warm);
            // The room is hidden behind the band, seen only through its glass; about it, only the band's light is added.
            COLOR = vec4(light, inside) * there;
        }
        """;
}
