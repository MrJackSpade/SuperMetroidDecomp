using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The pieces the pause screen's options page is drawn with, which its CONFIGURATION page (<see cref="PauseOptionsLook"/>)
/// and the pages under MODS (<see cref="ModsMode"/>) both draw with (<see cref="OptionsDress"/>): its frame, cut from the
/// pause screen's pictures; its rows' and headings' letterings; its words'
/// white, lit and dim; the band behind a row chosen; and a group's heading with the line after it. Nothing of it is the
/// cartridge's. Its own colours, its marks and where a page's heading stands are data (<see cref="OptionsPiecesData"/>, of
/// <see cref="DataFile"/>).
/// </summary>
public sealed class OptionsPieces
{
    /// <summary>The data file of where the menus' own pages of rows lay what they draw, and in which colours.</summary>
    public const string DataFile = "menus/rows.json";

    /// <summary>A character's cell, which the frame and its pieces are laid out in.</summary>
    public const int Cell = 8;

    /// <summary>
    /// The colours that are not the pause screen's own: an ON's green; the band behind the row chosen; a group's
    /// heading, the box's own lilac, and the line after it; and the rule under a page's rows, a grey darker than its words.
    /// </summary>
    public readonly Color On, Band, GroupWords, GroupLine, Rule;

    /// <summary>The marks saying rows are hidden above, and below.</summary>
    public readonly string[] ScrollUp, ScrollDown;

    private readonly GameSession _session;
    private readonly Dictionary<(Font, Color), LabelSettings> _letterings = [];

    /// <summary>
    /// The pieces of <paramref name="dress"/>, for <paramref name="session"/>: the equipment page's letterings, whose font
    /// files hold the figures and marks drawn to stand with their letters; any other character they lack is written in the
    /// menus' small lettering.
    /// </summary>
    public OptionsPieces(GameSession session, OptionsDress dress)
    {
        ArgumentNullException.ThrowIfNull(dress);
        _session = session ?? throw new ArgumentNullException(nameof(session));
        OptionsPiecesData look = session.Content.Data<MenuRowsData>(DataFile).Pieces;
        (On, Band, GroupWords, GroupLine, Rule) = (new Color(look.On), new Color(look.Band), new Color(look.GroupWords), new Color(look.GroupLine), new Color(look.Rule));
        ScrollUp = [.. look.ScrollUp];
        ScrollDown = [.. look.ScrollDown];
        (HeadingY, HeadingRuleY, HeadingRuleWidth) = (look.HeadingY, look.HeadingRuleY, look.HeadingRuleWidth);
        Pictures = dress.Pictures;
        White = new Color(Pictures.Letters);
        Lit = new Color(Pictures.Label.Lit.Field);
        Dim = new Color(Pictures.Label.Dim.Field);
        RowsLetters = LetterFont.Read(session.Content, dress.RowsLettering);
        Rows = new FontVariation { BaseFont = RowsLetters.Face, Fallbacks = [OptionsMenuLook.SmallFont(session.Content)] };
        Headings = new FontVariation { BaseFont = LetterFont.Read(session.Content, dress.HeadingsLettering).Face, Fallbacks = [OptionsMenuLook.SmallFont(session.Content)] };
    }

    /// <summary>The pause screen's pictures of its options page.</summary>
    public OptionsPageData Pictures { get; }

    /// <summary>The rows' lettering as its picture draws it, and as a font; and the headings' lettering as a font.</summary>
    public LetterFont RowsLetters { get; }

    /// <inheritdoc cref="RowsLetters"/>
    public Font Rows { get; }

    /// <inheritdoc cref="RowsLetters"/>
    public Font Headings { get; }

    /// <summary>The words' colours: white, lit as a row chosen's, and dim.</summary>
    public Color White { get; }

    /// <inheritdoc cref="White"/>
    public Color Lit { get; }

    /// <inheritdoc cref="White"/>
    public Color Dim { get; }

    /// <summary>The picture at <paramref name="file"/>.</summary>
    public Texture2D Picture(string file) => _session.Content.LoadTexture(file);

    /// <summary>The pause screen's frame at <paramref name="place"/>, its edges tiled.</summary>
    public NinePatchRect Frame(Rect2I place) => new()
    {
        Name = "Frame", Texture = Picture(Pictures.Frame), Position = place.Position, Size = place.Size,
        PatchMarginLeft = Cell, PatchMarginTop = Cell, PatchMarginRight = Cell, PatchMarginBottom = Cell,
        AxisStretchHorizontal = NinePatchRect.AxisStretchMode.Tile, AxisStretchVertical = NinePatchRect.AxisStretchMode.Tile,
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>How wide <paramref name="words"/> are in <paramref name="font"/>, in capitals, as they are written.</summary>
    public static int WidthOf(Font font, string words) => (int)font.GetStringSize(words.ToUpperInvariant(), HorizontalAlignment.Left, -1, Cell).X;

    /// <summary><paramref name="words"/> broken between words into lines no wider than <paramref name="width"/> in <paramref name="font"/>; a word wider than a line has one to itself.</summary>
    public static IReadOnlyList<string> Wrapped(Font font, string words, int width)
    {
        ArgumentNullException.ThrowIfNull(words);
        var lines = new List<string>();
        foreach (string word in words.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (lines.Count > 0 && WidthOf(font, $"{lines[^1]} {word}") <= width)
                lines[^1] += " " + word;
            else
                lines.Add(word);
        }

        return lines;
    }

    /// <summary>
    /// A name in <paramref name="letters"/> characters: whole where it fits, else as many of its whole words as fit with
    /// "..." after them, so that no word is cut into another; a first word longer than the room is cut, with "...".
    /// </summary>
    /// <param name="name">A mod's, an option's or a page's name, as it is shown.</param>
    /// <param name="letters">How many characters there is room for, the "..." among them.</param>
    internal static string Shortened(string name, int letters)
    {
        if (name.Length <= letters)
            return name;
        const string Cut = "...";
        int room = letters - Cut.Length;
        int space = name.LastIndexOf(' ', Math.Min(room, name.Length - 1));
        return (space > 0 ? name[..space] : name[..room]).TrimEnd() + Cut;
    }

    /// <summary>
    /// <paramref name="words"/> as wide as <paramref name="width"/> holds in <paramref name="font"/>: whole where they
    /// fit, else cut after the last whole word that fits with "..." after it, or within a first word too long.
    /// </summary>
    internal static string Squeezed(Font font, string words, int width)
    {
        const string Cut = "...";
        if (WidthOf(font, words) <= width)
            return words;
        int room = words.Length;
        while (room > 0 && WidthOf(font, words[..room].TrimEnd() + Cut) > width)
            room--;
        string kept = words[..room];
        if (words[room] != ' ' && kept.LastIndexOf(' ') is > 0 and int space)
            kept = kept[..space];
        return kept.TrimEnd(' ', ',', '.') + Cut;
    }

    /// <summary>Words in <paramref name="font"/> and <paramref name="colour"/>, in capitals, their top left at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public Label Written(string name, string words, Font font, Color colour, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (!_letterings.TryGetValue((font, colour), out LabelSettings? lettering))
            _letterings[(font, colour)] = lettering = new LabelSettings { Font = font, FontSize = Cell, FontColor = colour };
        return new Label
        {
            Name = name, Text = words.ToUpperInvariant(), LabelSettings = lettering, Position = new Vector2(x, y),
            MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
    }

    /// <summary>A rectangle of <paramref name="colour"/> at <paramref name="place"/>.</summary>
    public static ColorRect Rect(string name, Rect2I place, Color colour) => new()
    {
        Name = name, Color = colour, Position = place.Position, Size = place.Size, MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>Where a page's heading in the large lettering stands down, and the short rule under it, as wide as it is.</summary>
    public readonly int HeadingY, HeadingRuleY, HeadingRuleWidth;

    /// <summary>
    /// Lays <paramref name="words"/> in <paramref name="parent"/> as a page's heading where the menus have no frame about
    /// it: in the large lettering, outlined, across the middle of the standard screen, over a short lilac rule.
    /// </summary>
    public void AddPageHeading(Node parent, string words)
    {
        ArgumentNullException.ThrowIfNull(parent);
        (Node2D headed, int width) = TitleRestLook.Tight(_session.Content, "Heading", words, OptionsMenuLook.Lettering.Large, 0, HeadingY);
        headed.Position = headed.Position with { X = (OptionsMenuLook.ScreenWidth - width) / 2 };
        parent.AddChild(headed);
        parent.AddChild(Rect("HeadingRule", new Rect2I((OptionsMenuLook.ScreenWidth - HeadingRuleWidth) / 2, HeadingRuleY, HeadingRuleWidth, 1), GroupWords));
    }

    /// <summary>A group's heading in <paramref name="parent"/>: its name, its left at <paramref name="x"/>, and a line after it to <paramref name="end"/>.</summary>
    public void AddGroupHeading(Control parent, string heading, int x, int y, int end)
    {
        ArgumentNullException.ThrowIfNull(parent);
        int words = WidthOf(Rows, heading);
        parent.AddChild(Written($"Group{heading}", heading, Rows, GroupWords, x, y));
        parent.AddChild(Rect("GroupLine", new Rect2I(x + words + 4, y + 4, Math.Max(0, end - x - words - 6), 1), GroupLine));
    }

    /// <summary>A small picture drawn from rows of pixels (1 <paramref name="colour"/>, white where none is given), its top left at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public Sprite2D Dots(string name, string[] rows, int x, int y, Color? colour = null)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var image = Image.CreateEmpty(rows.Max(row => row.Length), rows.Length, false, Image.Format.Rgba8);
        for (int line = 0; line < rows.Length; line++)
        {
            for (int at = 0; at < rows[line].Length; at++)
            {
                if (rows[line][at] != '0')
                    image.SetPixel(at, line, colour ?? White);
            }
        }

        return new Sprite2D
        {
            Name = name, Texture = ImageTexture.CreateFromImage(image), Centered = false, Position = new Vector2(x, y),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
    }
}
