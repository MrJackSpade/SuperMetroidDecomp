using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The look of the Godot game's own menus, the options menu (<see cref="OptionsMenuMode"/>) and the page of
/// difficulties (<see cref="DifficultyMode"/>): the options' backdrop, background and cursor, and a heading over rows of
/// words in the game's font, each where the options menu lays it.
/// </summary>
public static class OptionsMenuLook
{
    /// <summary>The data file of the options, whose background, cursor, fades and sounds these menus use.</summary>
    public const string DataFile = "menus/options.json";

    /// <summary>Where a page's heading stands.</summary>
    public const int HeadingX = 56, HeadingY = 16;

    /// <summary>Where the names of the rows stand across, where the first stands down, and how far apart the rows stand.</summary>
    public const int NameX = 56, FirstRowY = 40, RowStep = 16;

    /// <summary>Where the cursor lies beside a row: as far left of the row's name, and as far below its top, as the options' page of buttons has it.</summary>
    private const int CursorLeft = 16, CursorBelow = 8;

    /// <summary>
    /// Lays the menus' screen over <paramref name="owner"/>, at <paramref name="depth"/> among the screen's layers: the
    /// options' backdrop and background, within a backing that may reach only part way across, and their cursor, which
    /// it gives back with the layer and the backing.
    /// </summary>
    public static (ScreenLayer Layer, CinematicSprite Cursor, MenuBacking Backing) Lay(Node owner, GameSession session, DataNode data, int depth)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        var layer = new ScreenLayer { Name = "Screen", Layer = depth };
        owner.AddChild(layer);
        var backing = new MenuBacking { Name = "Backing" };
        layer.AddChild(backing);
        backing.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(data.Text("backdrop")) });
        backing.AddChild(new WidePicture
        {
            Name = "Background", Centered = false, Texture = session.Content.LoadTexture(data.Text("background")),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MirroredBeyond = MirroredSides.Left | MirroredSides.Right,
            MirroredWidth = data.Int("background_stars_width"),
        });
        CinematicSprite cursor = CinematicSprite.Of(session.Content, TimelineSet.ReadFrom(data).Get("cursor"), PixelPosition.Origin);
        cursor.Name = "Cursor";
        layer.AddChild(cursor);
        return (layer, cursor, backing);
    }

    /// <summary>One line of words in the game's font, with its corner at a place on the screen; empty words show nothing yet.</summary>
    public static ChoiceList Line(GameSession session, string name, string words, int x, int y)
    {
        PixelFont font = Font(session);
        var line = new ChoiceList { Name = name, Font = font, Mark = "", Position = new Vector2(x, y) };
        if (words.Length > 0)
            line.Present([InFont(font, words)]);
        return line;
    }

    /// <summary>Where the cursor lies beside row <paramref name="row"/> of rows <paramref name="rowStep"/> apart, whose names stand across at <paramref name="nameX"/>.</summary>
    public static PixelPosition CursorBeside(int row, int rowStep, int nameX = NameX) =>
        PixelPosition.FromWhole(nameX - CursorLeft, FirstRowY + row * rowStep + CursorBelow);

    /// <summary>The game's font, which the menus are written in.</summary>
    public static PixelFont Font(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Font ?? throw new InvalidOperationException("The game has no font to show its menus in.");
    }

    /// <summary>Words as <paramref name="font"/> can show them: in capitals, with a space for each character the font has not.</summary>
    public static string InFont(PixelFont font, string words)
    {
        ArgumentNullException.ThrowIfNull(font);
        ArgumentNullException.ThrowIfNull(words);
        return string.Concat(words.ToUpperInvariant().Select(character => font.Has(character) ? character : ' '));
    }
}
