using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page a new game opens on after its difficulty while a mod gives a way to play (#4979): the game itself, and each way
/// the mods laid give (<see cref="ScriptedMode"/>), what the one the cursor is on is said beneath. Going back, by cancel or
/// BACK, goes to the difficulty again.
/// </summary>
/// <param name="newGameFacts">The facts the game begun records as it begins: its difficulty.</param>
public partial class WaysToPlayMode(IReadOnlyList<string> newGameFacts) : RowsScreen
{
    /// <summary>Where the description's first line stands, and how far apart its lines are.</summary>
    private const int DescriptionX = 8, DescriptionY = 168, DescriptionStep = 9,
        DescriptionLetters = (OptionsMenuLook.ScreenWidth - 2 * DescriptionX) / OptionsMenuLook.CellWidth;

    /// <summary>The lines now written beneath the rows, taken away as the cursor moves.</summary>
    private readonly List<Label> _description = [];

    /// <summary>The ways the mods give, each its data file and what that says, in the order of their rows; none until the page is shown.</summary>
    private (string Path, ScriptedScreenData Data)[] _ways = [];

    /// <summary>What the page is laid on; null until it is shown.</summary>
    private ScreenLayer? _layer;

    /// <summary>The look and the sounds of the options' menus, which the page shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>The look and the sounds of the options' menus, as read when the page was laid out.</summary>
    private OptionsMenuData Data => _data ?? throw NotShown();

    /// <summary>Whether <paramref name="content"/> holds a way to play: whether a mod laid over the assets gives one.</summary>
    /// <param name="content">The game's content, the mods that are on laid over it.</param>
    public static bool AreIn(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.FilesWithin(ScriptedMode.Folder).Count > 0;
    }

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        _ways = [.. Session.Content.FilesWithin(ScriptedMode.Folder).Select(file => $"{ScriptedMode.Folder}/{file}").Select(way => (way, ScriptedScreen.Read(Session.Content, way)))];
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        _layer = layer;
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("modes_heading"), 0, OptionsMenuLook.ScreenWidth));
        MenuRows rows = OptionsMenuLook.Rows([new MenuRows.Row(Session.Text.Get("modes_game")), .. _ways.Select(way => new MenuRows.Row(way.Data.Name.ToUpperInvariant())), new MenuRows.Row(Session.Text.Get("menu_back"))],
            OptionsMenuLook.NameX, values: null, bottom: DescriptionY - 4);
        layer.AddChild(rows);
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        Sound(Data.SelectSound);
        return row == 0 ? DifficultyMode.AsTheGameBegins(Session, newGameFacts)
            : row > _ways.Length ? new DifficultyMode()
            : new ScriptedMode(_ways[row - 1].Path, newGameFacts);
    }

    /// <inheritdoc/>
    protected override GameMode Back() => new DifficultyMode();

    /// <summary>Writes beneath the rows what the way to play the cursor is on is; on BACK, nothing.</summary>
    /// <param name="row">The row the cursor has come onto, the game itself being 0 and BACK the last.</param>
    protected override void OnRowChosen(int row)
    {
        foreach (Label line in _description)
            line.QueueFree();
        _description.Clear();
        string words = row == 0 ? Session.Text.Get("modes_game_description") : row > _ways.Length ? "" : _ways[row - 1].Data.Description?.ToUpperInvariant() ?? "";
        foreach (string line in words.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, DescriptionLetters)))
        {
            Label shown = OptionsMenuLook.Words($"Description{_description.Count}", line, OptionsMenuLook.Lettering.Small, DescriptionX, DescriptionY + _description.Count * DescriptionStep);
            (_layer ?? throw NotShown()).AddChild(shown);
            _description.Add(shown);
        }
    }

    /// <summary>The error of using the page before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The page of ways to play has not been shown.");
}
