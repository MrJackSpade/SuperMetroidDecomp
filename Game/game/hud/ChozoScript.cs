using Engine.Ui;
using Engine.Core;
using Engine.Looks;
using Godot;

namespace Game;

/// <summary>
/// An item's words on the band as they are first read (<see cref="VisorBand"/>, #5402): in the Chozo's script, which then decodes into the
/// player's letters. A caret reads the title and how the item is used, line after line, and a wave sweeps the description from left to
/// right, each line a little after the one above. It is drawn in the place of the band's own words, in the picture they are drawn in, until
/// all is read, and from then the band draws them itself.
/// </summary>
/// <remarks>
/// What is in the script is laid as its font lays it, and not letter for letter where the player's stand: a line of it is longer or shorter
/// than what it says, and its words, a button's key among them, shift as it is read. What the script has nothing for, a character it has no
/// glyph of or a picture among the words, is left out, and is first seen as it is read. It goes by the updates of the band's own clock and
/// draws no random number. Every place is from the corner of the band's words, whose child it is.
/// <para>
/// Its glyphs and letters are text nodes, made with it. Each letter and key has a node of its own (<see cref="PieceShown"/>), which shows the
/// one thing that is drawn of it; the glyphs cut out of the keys lie over them all.
/// </para>
/// </remarks>
internal sealed partial class ChozoScript : Node2D
{
    /// <summary>The Chozo's script: the font PixelChozo by Trudy5304 (<c>CREDITS.md</c>), of ten by ten pixels.</summary>
    private const string FontPath = "res://game/fonts/pixel-chozo/PixelChozo.ttf";

    /// <summary>The size at which one of the font's pixels is one, and how tall its letters then stand.</summary>
    private const int Native = 16, GlyphPixels = 10;

    /// <summary>When the caret begins, in updates since the band first showed: once the title's line is typed.</summary>
    private const int Begins = 45;

    /// <summary>How many updates the caret takes over the lines of the title and the use together, however wide they are, and the wave to cross the description.</summary>
    private const int TitleUpdates = 48, RestUpdates = 36;

    /// <summary>How many updates each line of the description lags the one above, and the lowest the highest at most.</summary>
    private const int LagPerLine = 6, LagMost = 36;

    /// <summary>How much of a button's key lies around its letter's ink, across and down, both sides together.</summary>
    private const int RimAcross = 4, RimDown = 2;

    /// <summary>All that is drawn in the one colour it is given, whatever colours its letters are drawn in, as the band writes its own words.</summary>
    private const string InkCode = """
        shader_type canvas_item;
        varying vec4 ink;
        void vertex() { ink = COLOR; }
        void fragment() { COLOR = vec4(ink.rgb, ink.a * texture(TEXTURE, UV).a); }
        """;

    private readonly FontFile _font = GD.Load<FontFile>(FontPath);

    /// <summary>The message's lines of words, those the caret reads before those of the description.</summary>
    private readonly List<Line> _lines = [];

    /// <summary>How wide the lines the caret reads are together, and those of the description at the widest.</summary>
    private readonly double _titled, _across;

    /// <summary>How long after the caret the wave begins, and when all is read, both in updates from the caret's beginning.</summary>
    private readonly int _restBegins, _ends;

    /// <summary>Takes the glyphs of the buttons' keys out of them, over the rest.</summary>
    private readonly Node2D _cuts = new() { Name = "Cuts", Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Sub } };

    private readonly List<ChozoMark> _marks = [];

    /// <summary>The words of an item's message, laid as <paramref name="lines"/>, the first of them its title. They are the band's own until it is begun.</summary>
    public ChozoScript(IReadOnlyList<LaidLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        (Name, Visible, Material) = ("ChozoScript", false, new ShaderMaterial { Shader = KeptShaders.Of(InkCode) });
        LaidLine[] rest = [.. lines.Where(line => line.Part == MessagePart.Description)];
        foreach (LaidLine line in lines.Where(line => line.Part != MessagePart.Description))
        {
            _lines.Add(new Line(line, Titled: true, Before: _titled, Lag: 0, PiecesOf(line)));
            _titled += line.Place.Size.X;
        }

        // The description begins as the caret reaches the last line it reads.
        _restBegins = (int)Math.Ceiling(_lines[^1].Before * TitleUpdates / _titled);
        _ends = TitleUpdates;
        if (rest.Length > 0)
        {
            int lag = Math.Min(LagMost, LagPerLine * (rest.Length - 1)), first = rest[0].Place.Position.Y, foot = rest[^1].Place.End.Y;
            _across = rest.Max(line => line.Place.Size.X);
            _lines.AddRange(rest.Select(line => new Line(line, Titled: false, Before: 0, Lag: Math.Max(0, CellTopOf(line) - first) * lag / Math.Max(1, foot - first), PiecesOf(line))));
            _ends = Math.Max(TitleUpdates, _restBegins + RestUpdates + lag);
        }

        AddChild(_cuts);
    }

    /// <summary>Whether the words are the band's own: before it is begun, and once all of them are read.</summary>
    public bool IsRead { get; private set; } = true;

    /// <summary>What is drawn now in the place of the band's words, line by line; nothing once all is read.</summary>
    internal IReadOnlyList<ChozoMark> Marks => _marks;

    /// <summary>How far across the script on the band's row <paramref name="row"/> goes; none where none of it is in the script.</summary>
    public float? ReachOf(int row) => _lines.Find(line => line.Laid.Row == row)?.Reach;

    /// <summary>
    /// The band first shows, its message held for <paramref name="held"/> updates: its words are in the script, unless it can be
    /// dismissed before all would be read, when they are the player's letters from the first.
    /// </summary>
    public void Begin(int held)
    {
        IsRead = held < Begins + _ends;
        Mark();
    }

    /// <summary>
    /// The words as they stand <paramref name="updates"/> after the band first showed; all read at once as the caret would begin, where
    /// nothing <paramref name="moves"/>. Gives whether anything of them changed.
    /// </summary>
    public bool Step(int updates, bool moves)
    {
        int since = updates - Begins;
        if (IsRead || since < 0)
            return false;
        IsRead = !moves || since >= _ends;
        bool changed = IsRead;
        foreach (Line line in _lines)
        {
            foreach (Piece piece in line.Pieces)
            {
                ChozoShows now = ShowsOf(line, piece, since);
                changed |= now != piece.Shows;
                piece.Shows = now;
            }
        }

        if (changed)
            Mark();
        return changed;
    }

    /// <summary>
    /// Shows it in the place of the band's words, or not, where a mod's look draws them: what the band draws among them, as a button's key, is
    /// hidden while its place is in the script, and is there where this is not shown.
    /// </summary>
    public void Show(bool shown)
    {
        Visible = shown && !IsRead;
        foreach (Piece piece in _lines.SelectMany(line => line.Pieces))
        {
            if (piece.Letter is null)
                piece.Node.Visible = !Visible || piece.Shows != ChozoShows.Glyph;
        }
    }

    /// <summary>What <paramref name="piece"/> of <paramref name="line"/> shows so many updates after the caret begins, by how far along the line the sweep over it has come.</summary>
    private ChozoShows ShowsOf(Line line, Piece piece, int since)
    {
        double front;
        if (line.Titled)
            front = since * _titled / TitleUpdates - line.Before;
        else
        {
            int swept = since - _restBegins - line.Lag;
            if (swept < 0)
                return ChozoShows.Glyph;
            front = swept * _across / RestUpdates;
        }

        if (front >= piece.Ends)
            return ChozoShows.Letter;
        return line.Titled && front >= piece.X ? ChozoShows.Caret : ChozoShows.Glyph;
    }

    /// <summary>
    /// Works out what is drawn: what is read of each line at the band's places, and what is not after it, in the script, where the script has
    /// it or, where what is read reaches further, after that; and how far along each line the script goes.
    /// </summary>
    private void Mark()
    {
        _marks.Clear();
        foreach (Line line in _lines)
        {
            line.Reach = null;
            if (!IsRead)
            {
                Mark(line);
                continue;
            }

            foreach (Piece piece in line.Pieces)
                piece.Show(null);
        }
    }

    private void Mark(Line line)
    {
        BandLetters letters = line.Laid.Letters;
        float left = line.Laid.Place.Position.X;
        // How much further along than it was laid the script still to be read stands; none before the first of it.
        float? moved = null;
        foreach (Piece piece in line.Pieces)
        {
            var place = new Rect2(left + piece.X, piece.Node.Position.Y, piece.Width, piece.Height);
            var ink = new Rect2(place.Position + new Vector2(0, letters.InkTop), place.Size);
            ChozoMark? mark = null;
            if (piece.Shows != ChozoShows.Glyph)
            {
                if (piece.Letter is { } read)
                {
                    // The caret is a block over the letter being read, a pixel short of the next.
                    mark = piece.Shows == ChozoShows.Caret ? new ChozoMark(ChozoDrawn.Caret, null, ink.GrowIndividual(0, 0, -1, 0), InkOf(piece))
                        : new ChozoMark(ChozoDrawn.Letter, read, place, InkOf(piece));
                }
                else if (piece.IsKey && piece.Shows == ChozoShows.Caret)
                    mark = new ChozoMark(ChozoDrawn.Key, null, place, Colors.White);
            }
            else
            {
                moved ??= Math.Max(0, piece.X - piece.Laid);
                float x = left + piece.Laid + moved.Value;
                if (piece.IsKey)
                    mark = new ChozoMark(ChozoDrawn.Key, piece.Glyph, place with { Position = new Vector2(x, place.Position.Y) }, Colors.White);
                else if (piece.Glyph is not null)
                    mark = new ChozoMark(ChozoDrawn.Glyph, piece.Glyph, new Rect2(x, ink.Position.Y, piece.Advance, ink.Size.Y), InkOf(piece));
                line.Reach = x + piece.Advance;
            }

            piece.Show(mark);
            if (mark is not null)
                _marks.Add(mark);
        }
    }

    private static Color InkOf(Piece piece) => ((BandWord)piece.Node).Ink;

    /// <summary>How far down the cells of a line's letters begin, all of them alike; the line itself where it has none, but a key alone.</summary>
    private static int CellTopOf(LaidLine line) =>
        line.Pieces.Select(piece => piece.Node).OfType<BandWord>().FirstOrDefault() is { } word ? (int)word.Position.Y : line.Place.Position.Y;

    /// <summary>
    /// What lies on <paramref name="line"/>, from its left, each laid in the script from where the line begins: a glyph as far from the last as
    /// the font has it, a key as wide as it is, and the font's own space between two words.
    /// </summary>
    private List<Piece> PiecesOf(LaidLine line)
    {
        var pieces = new List<Piece>();
        foreach (LaidPiece laid in line.Pieces)
        {
            float x = laid.Node.Position.X - line.Place.Position.X;
            if (laid.Node is not BandWord)
            {
                bool isKey = laid.Piece.Glyph.Length > 0;
                Add(laid.Node, null, isKey, isKey && SeenBandMessage.LetterOf(laid.Piece.Glyph) is { } shown ? GlyphOf(shown[0]) : null, x, laid.Piece.Size);
                continue;
            }

            foreach (char letter in laid.Piece.Words)
            {
                int width = line.Letters.FontOf(letter).Advance(letter);
                Add(laid.Node, letter, false, GlyphOf(letter), x, new Vector2I(width, line.Letters.InkHeight));
                x += width;
            }
        }

        float scale = (float)line.Letters.InkHeight / GlyphPixels, along = 0, ended = 0;
        bool apart = false;
        for (int at = 0; at < pieces.Count; at++)
        {
            Piece piece = pieces[at];
            apart |= piece.X > ended;
            ended = piece.X + piece.Width;
            // A picture among the words is read with the space after it.
            piece.Ends = piece.Letter is null && !piece.IsKey && at + 1 < pieces.Count ? pieces[at + 1].X : ended;
            piece.Laid = along + (apart && along > 0 ? AdvanceOf(' ') * scale : 0);
            piece.Advance = piece.IsKey ? piece.Width : piece.Glyph is { } glyph ? AdvanceOf(glyph) * scale : 0;
            if (piece.Advance > 0)
                (along, apart) = (piece.Laid + piece.Advance, false);
        }

        return pieces;

        // Each with what draws it, one over another in the order they lie; a key's glyph is cut out over them all.
        void Add(Control node, char? letter, bool isKey, char? has, float x, Vector2I size)
        {
            ScriptGlyph? glyph = has is { } character ? new ScriptGlyph(_font, character) : null;
            BandLetter? read = letter is { } itself ? new BandLetter(line.Letters.FontOf(itself), itself) : null;
            var piece = new Piece(node, letter, isKey, has, x, size) { Shown = new PieceShown(isKey ? null : glyph, read), Cut = isKey ? glyph : null };
            pieces.Add(piece);
            AddChild(piece.Shown);
            if (piece.Cut is not null)
                _cuts.AddChild(piece.Cut);
        }
    }

    private float AdvanceOf(char glyph) => _font.GetCharSize(glyph, Native).X;

    /// <summary>The glyph the script has of <paramref name="character"/>, or of its letter without the accent; none where it has neither.</summary>
    private char? GlyphOf(char character) => _font.HasChar(character) ? character : PlainOf(character) is { } plain && _font.HasChar(plain) ? plain : null;

    /// <summary>The letter a letter with an accent is written as, of those the game's letterings have: the script has none. None for anything else.</summary>
    private static char? PlainOf(char letter) => letter switch
    {
        >= '\u00C0' and <= '\u00C4' => 'A',
        '\u00C7' => 'C',
        >= '\u00C8' and <= '\u00CB' => 'E',
        >= '\u00CC' and <= '\u00CF' => 'I',
        '\u00D1' => 'N',
        >= '\u00D2' and <= '\u00D6' => 'O',
        >= '\u00D9' and <= '\u00DC' => 'U',
        '\u00DD' => 'Y',
        _ => null,
    };

    /// <summary>A line of the message: as the band laid it; whether the caret reads it, and how much of what that reads lies on the lines before it; and how many updates after the first of the description's the wave crosses it.</summary>
    private sealed record Line(LaidLine Laid, bool Titled, double Before, int Lag, List<Piece> Pieces)
    {
        /// <summary>How far across the script on it goes as it stands; none where none of it is in the script.</summary>
        public float? Reach { get; set; }
    }

    /// <summary>
    /// A letter, a button's key, or another picture the band draws among the words: what draws it for the band; its glyph, none where the
    /// script has none; and how far along its line it lies and how large it is there, a letter as tall as its line's capitals.
    /// </summary>
    private sealed class Piece(Control node, char? letter, bool isKey, char? glyph, float x, Vector2I size)
    {
        public Control Node { get; } = node;

        public char? Letter { get; } = letter;

        public bool IsKey { get; } = isKey;

        public char? Glyph { get; } = glyph;

        public float X { get; } = x;

        public int Width { get; } = size.X;

        public int Height { get; } = size.Y;

        /// <summary>How far along its line the sweep has read it.</summary>
        public float Ends { get; set; }

        /// <summary>How far along the line the script has it, and how much of the line it takes there, none where it is left out.</summary>
        public float Laid { get; set; }

        /// <inheritdoc cref="Laid"/>
        public float Advance { get; set; }

        public ChozoShows Shows { get; set; }

        /// <summary>What draws it.</summary>
        public required PieceShown Shown { get; init; }

        /// <summary>The glyph cut out of it, for a key that has one.</summary>
        public ScriptGlyph? Cut { get; init; }

        /// <summary>Has it drawn as <paramref name="mark"/> says, or where there is none, not at all.</summary>
        public void Show(ChozoMark? mark)
        {
            Shown.Show(mark);
            if (Cut is null)
                return;
            Cut.Visible = mark?.Character is not null;
            if (mark is null || !Cut.Visible)
                return;
            // As the key's own letter is: square, as big as the key's room for a letter lets it be, in the middle of it. A key that shows no letter, but a shape or a word, is blank.
            Rect2 key = mark.Place;
            float side = Math.Min(key.Size.X - RimAcross, key.Size.Y - RimDown);
            Cut.Stand(key.Position + new Vector2((key.Size.X + 1 - side) / 2, (key.Size.Y + side) / 2), side / GlyphPixels, Colors.White);
        }
    }

    /// <summary>What draws a letter or a button's key, in the one place or the other: its glyph and the letter itself, which are text, the caret over it, or the blank key; one of them at a time.</summary>
    private sealed partial class PieceShown : Node2D
    {
        private readonly ScriptGlyph? _glyph;
        private readonly BandLetter? _letter;
        private ChozoMark? _mark;

        /// <summary>One that shows nothing yet, of a piece with that <paramref name="glyph"/> and that <paramref name="letter"/>, where it has them.</summary>
        public PieceShown(ScriptGlyph? glyph, BandLetter? letter)
        {
            (_glyph, _letter, UseParentMaterial) = (glyph, letter, true);
            if (glyph is not null)
                AddChild(glyph);
            if (letter is not null)
                AddChild(letter);
        }

        /// <summary>Draws <paramref name="mark"/> from now, or nothing.</summary>
        public void Show(ChozoMark? mark)
        {
            if (mark == _mark)
                return;
            _mark = mark;
            if (_glyph is not null)
            {
                _glyph.Visible = mark?.Drawn == ChozoDrawn.Glyph;
                if (mark is not null && _glyph.Visible)
                    _glyph.Stand(new Vector2(mark.Place.Position.X, mark.Place.End.Y), mark.Place.Size.Y / GlyphPixels, mark.Ink);
            }

            if (_letter is not null)
            {
                _letter.Visible = mark?.Drawn == ChozoDrawn.Letter;
                if (mark is not null && _letter.Visible)
                    _letter.Stand(mark.Place.Position, mark.Ink);
            }

            QueueRedraw();
        }

        /// <inheritdoc/>
        public override void _Draw()
        {
            switch (_mark)
            {
                case { Drawn: ChozoDrawn.Caret } caret:
                    DrawRect(caret.Place, caret.Ink);
                    break;
                case { Drawn: ChozoDrawn.Key } key:
                    // A blank key, its corners cut.
                    DrawRect(key.Place.GrowIndividual(-1, 0, -1, 0), key.Ink);
                    DrawRect(key.Place.GrowIndividual(0, -1, 0, -1), key.Ink);
                    break;
            }
        }
    }

    /// <summary>A glyph of the script, a text node standing on the left end of its foot, at any size.</summary>
    /// <remarks>The node about the text has its place and size: a text node's own place is kept to whole pixels, and a glyph's need not be one.</remarks>
    private sealed partial class ScriptGlyph : Node2D
    {
        private readonly LabelSettings _lettering;

        /// <summary><paramref name="glyph"/> of <paramref name="font"/>, not shown yet.</summary>
        public ScriptGlyph(FontFile font, char glyph)
        {
            (Name, Visible, UseParentMaterial) = ("Glyph", false, true);
            _lettering = new LabelSettings { Font = font, FontSize = Native };
            // A line of text hangs from its top, and its letters stand the font's ascent below that.
            AddChild(new Label
            {
                Name = "Text", Text = glyph.ToString(), LabelSettings = _lettering, Position = new Vector2(0, -font.GetAscent(Native)), UseParentMaterial = true, MouseFilter = Control.MouseFilterEnum.Ignore,
            });
        }

        /// <summary>Stands with the left end of its foot at <paramref name="foot"/>, <paramref name="scale"/> times as large as the font's own, in <paramref name="ink"/>.</summary>
        public void Stand(Vector2 foot, float scale, Color ink)
        {
            (Position, Scale) = (foot, new Vector2(scale, scale));
            _lettering.FontColor = ink;
        }
    }

    /// <summary>A letter as the band writes it, a text node for each layer of its lettering; nothing for one the lettering has not.</summary>
    private sealed partial class BandLetter : Node2D
    {
        /// <summary>How each of its text nodes draws.</summary>
        private readonly List<LabelSettings> _layers = [];

        /// <summary><paramref name="letter"/> in <paramref name="font"/>, not shown yet.</summary>
        public BandLetter(LetterFont font, char letter)
        {
            (Name, Visible, UseParentMaterial) = ("Letter", false, true);
            if (letter == ' ' || !font.Has(letter))
                return;
            foreach (LabelSettings layer in font.Layers)
            {
                var drawn = new LabelSettings { Font = layer.Font, FontSize = layer.FontSize };
                _layers.Add(drawn);
                AddChild(new Label { Name = $"Layer{_layers.Count}", Text = letter.ToString(), LabelSettings = drawn, UseParentMaterial = true, MouseFilter = Control.MouseFilterEnum.Ignore });
            }
        }

        /// <summary>Stands with its cell's corner at <paramref name="at"/>, all of it in <paramref name="ink"/> whatever the lettering's own colours, as the band's words are (<see cref="BandWord"/>): the small lettering's own is black (#5749).</summary>
        public void Stand(Vector2 at, Color ink)
        {
            Position = at;
            foreach (LabelSettings drawn in _layers)
                drawn.FontColor = ink;
        }
    }

    /// <summary>What a letter or a key shows.</summary>
    private enum ChozoShows
    {
        /// <summary>Its glyph.</summary>
        Glyph,

        /// <summary>The caret over it.</summary>
        Caret,

        /// <summary>Itself.</summary>
        Letter,
    }
}

/// <summary>What a mark of the Chozo's script is (<see cref="ChozoMark"/>).</summary>
internal enum ChozoDrawn
{
    /// <summary>A glyph of the script.</summary>
    Glyph,

    /// <summary>The caret, over the letter being read.</summary>
    Caret,

    /// <summary>A letter that is read, as the band writes it.</summary>
    Letter,

    /// <summary>A button's key, blank but for the glyph cut out of it.</summary>
    Key,
}

/// <summary>Something drawn in the place of the band's words while they decode (<see cref="ChozoScript"/>).</summary>
/// <param name="Drawn">What it is.</param>
/// <param name="Character">The character of the script or of the player's letters it shows; for a key, the glyph cut out of it; none for the caret and for a key with none.</param>
/// <param name="Place">Where it lies from the corner of the words: a glyph as wide as the font has it and as tall as its line's capitals, a letter from its cell's corner, the caret and a key as they are drawn.</param>
/// <param name="Ink">The colour it is drawn in.</param>
internal sealed record ChozoMark(ChozoDrawn Drawn, char? Character, Rect2 Place, Color Ink);
