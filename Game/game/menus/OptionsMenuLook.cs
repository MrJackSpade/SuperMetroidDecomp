using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The look of the Godot game's own menus, the options menu (<see cref="OptionsMenuMode"/>) and the pages of
/// IMPORT (<see cref="ImportSaveMode"/>): the options' backdrop, background and cursor, a heading wrapped in the
/// cartridge's heading frame, and words in the cartridge's white lettering, large and small, drawn as text in fonts made of
/// it (the assets' <c>fonts/</c>, credited in <c>CREDITS.md</c>), with its shadow, as <see cref="LetteringFile"/> has them.
/// </summary>
public static class OptionsMenuLook
{
    /// <summary>The data file of the options, whose background, cursor, fades and sounds these menus use.</summary>
    public const string DataFile = "menus/options.json";

    /// <summary>The two sizes of the menus' white lettering, as the cartridge's file select has them.</summary>
    public enum Lettering
    {
        /// <summary>A page's main entries, as the file select's SAMUS DATA: a character 8 pixels by 16.</summary>
        Large,

        /// <summary>An entry's sub-items, as the file select's DATA CLEAR: a character 8 pixels by 8.</summary>
        Small,
    }

    /// <summary>How wide a character of either lettering is.</summary>
    public const int CellWidth = 8;

    /// <summary>Where a page's first row's slot stands down, under its heading; the line a page's slots stay above; and how far apart its rows stand.</summary>
    public const int PageFirstRowY = 40, PageBottom = 216, RowStep = 20;

    /// <summary>The lettering and the layout of these menus' rows.</summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    private sealed class MenuRowsLook(ContentLibrary content) : RowsLook
    {
        /// <inheritdoc/>
        public override int CellWidth => OptionsMenuLook.CellWidth;

        /// <inheritdoc/>
        public override int RowStep => OptionsMenuLook.RowStep;

        /// <inheritdoc/>
        public override int SlotHeight => 16;

        /// <inheritdoc/>
        public override int CursorLeft => 8;

        /// <inheritdoc/>
        public override Color Greyed => new(0.5f, 0.5f, 0.5f);

        /// <inheritdoc/>
        public override int CellHeight(bool small) => OptionsMenuLook.CellHeight(Of(small));

        /// <inheritdoc/>
        public override Label Words(string name, string words, bool small, int x, int y) => OptionsMenuLook.Words(content, name, words, Of(small), x, y);

        /// <inheritdoc/>
        public override Vector2 PlaceOf(bool small, int x, int y) => OptionsMenuLook.PlaceOf(Of(small), x, y);

        /// <inheritdoc/>
        public override void Rewrite(Label label, string words) => OptionsMenuLook.Rewrite(label, words);

        private static Lettering Of(bool small) => small ? Lettering.Small : Lettering.Large;
    }

    /// <summary>
    /// The rows of a page of the Godot game's own menus, in the cartridge's white lettering: a page's main entries large,
    /// as the file select's SAMUS DATA, and an entry's sub-items small under it, as its DATA CLEAR.
    /// </summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    /// <param name="rows">Top to bottom, those that stand at the page's foot last.</param>
    /// <param name="nameX">In the standard screen's pixels, the cursor standing a character left of it.</param>
    /// <param name="values">One column for all, or each after its own name; null for a page with no settings.</param>
    /// <param name="firstRowY">In the standard screen's pixels, under a page's heading where it is left out.</param>
    /// <param name="bottom">In the standard screen's pixels, the page's foot where it is left out.</param>
    public static MenuRows Rows(ContentLibrary content, IReadOnlyList<MenuRows.Row> rows, int nameX, MenuRows.Values? values, int firstRowY = PageFirstRowY, int bottom = PageBottom) =>
        new(rows, new MenuRowsLook(content), nameX, values, firstRowY, bottom);

    /// <summary>The standard screen's width and height, which the menus are laid out on, and where the names of a page's rows stand across.</summary>
    public const int ScreenWidth = 256, ScreenHeight = 224, NameX = 56;

    /// <summary>
    /// How far a heading's words stand in from either end of their frame, and below its top, as the cartridge's own pages
    /// wrap theirs; and how far in from its edges the frame's corners reach.
    /// </summary>
    private const int HeadingPadding = 16, HeadingY = 8, FrameCorner = 8;

    /// <summary>The data file of the menus' two letterings and of the font both fall back on for the flags, the project's own (<see cref="MenuLetteringsData"/>).</summary>
    public const string LetteringFile = "menus/lettering.json";

    /// <summary>The font, size, colour and shadow of the large lettering and of the small, as text nodes draw in them.</summary>
    /// <param name="Large">The large lettering's.</param>
    /// <param name="Small">The small lettering's.</param>
    private sealed record Letterings(LabelSettings Large, LabelSettings Small);

    /// <summary>
    /// The two letterings as <paramref name="content"/>'s data and font files give them: made once and kept with the data
    /// file, until the mods are laid again, so that every label of a lettering draws by the one <see cref="LabelSettings"/>.
    /// </summary>
    /// <param name="content">Where the data file and the fonts it names are read from.</param>
    /// <exception cref="ContentException">The data file or a font it names is missing or cannot be read.</exception>
    private static Letterings LetteringsOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Read(LetteringFile, text =>
        {
            var data = new MenuLetteringsData();
            data.Deserialize(text);
            FontFile flags = content.LoadFont(data.Flags, FontDrawing.Pictures);
            return new Letterings(Made(data.Large), Made(data.Small));

            LabelSettings Made(MenuLetteringData lettering) => new()
            {
                Font = new FontVariation { BaseFont = content.LoadFont(lettering.Font), Fallbacks = [flags] },
                FontSize = lettering.Size,
                ShadowSize = 0,
                ShadowColor = new Color(lettering.Shadow),
                ShadowOffset = new Vector2(lettering.ShadowAcross, lettering.ShadowDown),
            };
        });
    }

    /// <summary>The font of the menus' small lettering, which another lettering may fall back on for the characters it lacks.</summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    public static Font SmallFont(ContentLibrary content) => LetteringsOf(content).Small.Font;

    /// <summary>
    /// <paramref name="words"/> broken into lines of no more than <paramref name="most"/> characters, between words; a
    /// word longer than a line has a line to itself.
    /// </summary>
    /// <param name="words">Words with spaces between; several spaces together count as one, and a line break as no space.</param>
    /// <param name="most">How many characters fit in a line.</param>
    public static IReadOnlyList<string> Wrapped(string words, int most)
    {
        ArgumentNullException.ThrowIfNull(words);
        var lines = new List<string>();
        foreach (string word in words.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (lines.Count > 0 && lines[^1].Length + 1 + word.Length <= most)
                lines[^1] += " " + word;
            else
                lines.Add(word);
        }

        return lines;
    }

    /// <summary>How tall a character of <paramref name="lettering"/> is.</summary>
    /// <param name="lettering">Which size, whose cell's height in pixels is given.</param>
    public static int CellHeight(Lettering lettering) => lettering == Lettering.Large ? 16 : 8;

    /// <summary>
    /// Words in <paramref name="lettering"/>, the corner of their first character's cell at (<paramref name="x"/>,
    /// <paramref name="y"/>): the large font's letters stand two rows into their cell, as the cartridge draws them, and
    /// its line begins at its letters' tops.
    /// </summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    /// <param name="name">What the label's node is called.</param>
    /// <param name="words">In any case: they are shown in capitals.</param>
    /// <param name="lettering">Which size they are in.</param>
    /// <param name="x">How far across, in the standard screen's pixels.</param>
    /// <param name="y">How far down.</param>
    public static Label Words(ContentLibrary content, string name, string words, Lettering lettering, int x, int y)
    {
        Letterings letterings = LetteringsOf(content);
        LabelSettings settings = lettering == Lettering.Large ? letterings.Large : letterings.Small;
        return new Label
        {
            Name = name, Text = Shown(settings.Font, words), LabelSettings = settings, MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = PlaceOf(lettering, x, y),
        };
    }

    /// <summary>
    /// Words in the small lettering in one colour, <paramref name="colour"/>, without its shadow, as words lettered on a
    /// field are, the corner of their first character's cell at (<paramref name="x"/>, <paramref name="y"/>).
    /// </summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    /// <param name="name">What the label's node is called.</param>
    /// <param name="words">In any case: they are shown in capitals.</param>
    /// <param name="colour">What every letter is drawn in, in place of the lettering's white.</param>
    /// <param name="x">How far across, in the pixels of what the label is added to.</param>
    /// <param name="y">How far down.</param>
    public static Label Lettered(ContentLibrary content, string name, string words, Color colour, int x, int y)
    {
        LabelSettings small = LetteringsOf(content).Small;
        return new Label
        {
            Name = name, Text = Shown(small.Font, words), MouseFilter = Control.MouseFilterEnum.Ignore, Position = PlaceOf(Lettering.Small, x, y),
            LabelSettings = new LabelSettings { Font = small.Font, FontSize = small.FontSize, FontColor = colour },
        };
    }

    /// <summary>
    /// A line the player types into, in the small lettering, its first character's cell's corner at (<paramref name="x"/>,
    /// <paramref name="y"/>) and <paramref name="width"/> wide: on a touch screen it brings up the system's keyboard. What is
    /// typed is shown in capitals, as the lettering draws them; the page of mods asks for a GitHub repository so (#4860),
    /// whose names GitHub reads in either case.
    /// </summary>
    /// <param name="content">Where the lettering's fonts are read from.</param>
    /// <param name="name">What its node is called.</param>
    /// <param name="x">How far across, in the standard screen's pixels.</param>
    /// <param name="y">How far down.</param>
    /// <param name="width">In pixels; more may be typed than it shows at once.</param>
    public static LineEdit Entry(ContentLibrary content, string name, int x, int y, int width)
    {
        LabelSettings small = LetteringsOf(content).Small;
        var entry = new LineEdit { Name = name, Position = PlaceOf(Lettering.Small, x, y), Size = new Vector2(width, CellHeight(Lettering.Small) + 4), Flat = true };
        entry.AddThemeFontOverride("font", small.Font);
        entry.AddThemeFontSizeOverride("font_size", small.FontSize);
        entry.AddThemeColorOverride("font_color", small.FontColor);
        entry.TextChanged += typed =>
        {
            string capitals = typed.ToUpperInvariant();
            if (capitals == typed)
                return;
            int caret = entry.CaretColumn;
            entry.Text = capitals;
            entry.CaretColumn = caret;
        };
        return entry;
    }

    /// <summary>Where words in <paramref name="lettering"/> stand, the corner of their first character's cell at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    /// <param name="lettering">Which size they are in: the large one's line begins two rows down its cell.</param>
    /// <param name="x">How far across the cell's corner is.</param>
    /// <param name="y">How far down it is.</param>
    public static Vector2 PlaceOf(Lettering lettering, int x, int y) => new(x, y + (lettering == Lettering.Large ? 2 : 0));

    /// <summary>Writes <paramref name="words"/> in place of what <paramref name="label"/>, made by <see cref="Words"/>, says.</summary>
    /// <param name="label">The words to change, whose own font says which characters can be shown.</param>
    /// <param name="words">In any case: they are shown in capitals.</param>
    public static void Rewrite(Label label, string words)
    {
        ArgumentNullException.ThrowIfNull(label);
        label.Text = Shown(label.LabelSettings.Font, words);
    }

    /// <summary>
    /// A page's heading, in the large lettering wrapped in the cartridge's heading frame (<c>heading_frame</c> of the
    /// options' data) drawn as wide as the words need, at the screen's top and in the middle of the stretch
    /// <paramref name="width"/> wide from <paramref name="left"/>, on the grid of the characters.
    /// </summary>
    /// <param name="session">The game, whose content the frame's picture is loaded from.</param>
    /// <param name="data">The options' data, which names that picture.</param>
    /// <param name="words">One line of them, as long as fits the stretch with the frame's ends.</param>
    /// <param name="left">Where the stretch begins across the standard screen, in pixels.</param>
    /// <param name="width">How wide it is, the whole screen's width for a heading in its middle.</param>
    public static Control Heading(GameSession session, OptionsMenuData data, string words, int left, int width)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(words);
        Texture2D frame = session.Content.LoadTexture(data.HeadingFrame);
        int frameWidth = words.Length * CellWidth + 2 * HeadingPadding;
        var heading = new Control
        {
            Name = "Heading", MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(left + (width - frameWidth) / 2 / CellWidth * CellWidth, 0),
        };
        heading.AddChild(new NinePatchRect
        {
            Name = "Frame", Texture = frame, TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
            PatchMarginLeft = FrameCorner, PatchMarginTop = FrameCorner, PatchMarginRight = FrameCorner, PatchMarginBottom = FrameCorner,
            Size = new Vector2(frameWidth, frame.GetHeight()),
        });
        heading.AddChild(Words(session.Content, "Words", words, Lettering.Large, HeadingPadding, HeadingY));
        return heading;
    }

    /// <summary>Words as <paramref name="font"/> can show them: in capitals, with a space for each character it has not.</summary>
    /// <param name="font">Asked for each character whether it has it.</param>
    /// <param name="words">As the game's text or the player gives them, in any case.</param>
    private static string Shown(Font font, string words)
    {
        ArgumentNullException.ThrowIfNull(words);
        // By whole characters, so that one written in two halves, as a flag's letters are (#4870), is looked for whole.
        return string.Concat(words.ToUpperInvariant().EnumerateRunes().Select(character => character.Value == ' ' || font.HasChar(character.Value) ? character.ToString() : " "));
    }

    /// <summary>
    /// Lays the menus' screen over <paramref name="owner"/>, at <paramref name="depth"/> among the screen's layers: the
    /// options' backdrop and background (its planet moved clear of the rows on a wide display, <see cref="LeaningBackground"/>),
    /// within a backing that can be hidden as a whole, and their cursor, which it
    /// gives back with the layer and the backing.
    /// </summary>
    /// <param name="owner">The menu, which the layer is added to and goes with.</param>
    /// <param name="session">The game, whose content the pictures are loaded from.</param>
    /// <param name="data">The options' data: the backdrop's colour, the background's picture and the cursor's timeline.</param>
    /// <param name="depth">Which of the screen's layers it is, a higher one lying over a lower.</param>
    public static (ScreenLayer Layer, CinematicSprite Cursor, Node2D Backing) Lay(Node owner, GameSession session, OptionsMenuData data, int depth)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        var layer = new ScreenLayer { Name = "Screen", Layer = depth };
        owner.AddChild(layer);
        Node2D backing = Backing(session, data);
        layer.AddChild(backing);
        CinematicSprite cursor = Cursor(session, data);
        layer.AddChild(cursor);
        return (layer, cursor, backing);
    }

    /// <summary>The menus' cursor, Samus's arm cannon, which stands beside the row chosen.</summary>
    public static CinematicSprite Cursor(GameSession session, OptionsMenuData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        CinematicSprite cursor = CinematicSprite.Of(session.Content, ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, data.Timelines)).Get("cursor"), PixelPosition.Origin);
        cursor.Name = "Cursor";
        return cursor;
    }

    /// <summary>
    /// The menus' backing: the options' backdrop and background, its planet moved clear of the rows on a wide display
    /// (<see cref="LeaningBackground"/>), as the title's pages stand over.
    /// </summary>
    public static Node2D Backing(GameSession session, OptionsMenuData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        var backing = new Node2D { Name = "Backing" };
        backing.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(data.Backdrop) });
        backing.AddChild(new LeaningBackground
        {
            Name = "Background", Centered = false, Texture = session.Content.LoadTexture(data.Background),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, RepeatedBeyond = SidesBeyond.Left | SidesBeyond.Right,
            RepeatedWidth = data.BackgroundStarsWidth,
        });
        return backing;
    }
}
