using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Godot;

namespace Game.Menus;

/// <summary>
/// The rows a screen of a mod's code adds, and the lines it says beneath them (#4979, #5242), in the look of the game's own
/// menus: a heading, the rows with what each is set to, and BACK, with the cursor and the touch of the game's pages. The
/// page (<see cref="ScriptedPage"/>) and the way to play (<see cref="ScriptedMode"/>) each have them.
/// </summary>
/// <param name="valueX">Where what a row is set to stands, in pixels from the screen's left.</param>
/// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
internal sealed partial class ScriptedRows(int valueX, Action<int> movedTo)
{
    /// <summary>Where the lines said stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 160, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>What a press on the rows asks.</summary>
    public enum Asked
    {
        /// <summary>Nothing of the screen.</summary>
        Nothing,

        /// <summary>To go back: BACK, or cancel.</summary>
        Back,

        /// <summary>A row was chosen (<see cref="Chosen"/>).</summary>
        Chosen,
    }

    /// <summary>The names of the rows the code has added, in order, without BACK.</summary>
    private readonly List<string> _names = [];

    /// <summary>What rows are set to, by their numbers from 1; a row never given anything is not there.</summary>
    private readonly Dictionary<int, string> _values = [];

    /// <summary>The lines now said beneath the rows.</summary>
    private readonly List<Label> _said = [];

    /// <summary>What was last asked to be said, kept until there is a layer to say it on; empty for nothing.</summary>
    private string _saying = "";

    /// <summary>What the rows are laid on; null until they are opened.</summary>
    private ScreenLayer? _layer;

    /// <summary>The look and the sounds of the options' menus, which the rows share; null until they are opened.</summary>
    private OptionsMenuData? _data;

    /// <summary>The game, whose text and sounds are used; null until the rows are opened.</summary>
    private GameSession? _session;

    /// <summary>The cursor on the rows, and how the player works it; null until the rows are opened.</summary>
    private RowsCursor? _cursor;

    /// <summary>The rows as laid out, BACK last; null until they are shown, after which none is added.</summary>
    private MenuRows? _rows;

    /// <summary>Whether any row was added.</summary>
    public bool Any => _names.Count > 0;

    /// <summary>The row chosen last, by its number from 1.</summary>
    public int Chosen { get; private set; }

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added before they are shown.</summary>
    /// <param name="name">The words of the row, in the player's language.</param>
    public int Add(string name)
    {
        if (_rows is not null)
            throw new InvalidOperationException("The rows are added as the screen is opened.");
        _names.Add(name);
        _stale = true;
        return _names.Count;
    }

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">Its number, from 1, as <see cref="Add"/> gave it.</param>
    /// <param name="value">What it is set to, in words; kept until the rows are shown where they are not yet.</param>
    /// <exception cref="ArgumentException">There is no such row.</exception>
    public void SetValue(int row, string value)
    {
        if (row < 1 || row > _names.Count)
            throw new ArgumentException($"There is no row {row}.");
        _stale |= _values.GetValueOrDefault(row) != value;
        _values[row] = value;
        _rows?.Show(row - 1, value);
    }

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what was said before; shown once the rows are.</summary>
    /// <param name="words">In the player's language, broken into lines that fit; empty for nothing.</param>
    public void Say(string words)
    {
        _stale |= _saying != words;
        _saying = words;
        if (_layer is not { } layer)
            return;
        foreach (Label line in _said)
            line.QueueFree();
        _said.Clear();
        foreach (string line in words.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters)))
        {
            Label shown = OptionsMenuLook.Words($"Said{_said.Count}", line, OptionsMenuLook.Lettering.Small, LinesX, LinesY + _said.Count * LineStep);
            layer.AddChild(shown);
            _said.Add(shown);
        }
    }

    /// <summary>Lays the menus' look on <paramref name="screen"/>, headed <paramref name="name"/>; the rows are shown by <see cref="Show"/>.</summary>
    /// <remarks>In the modern look the heading is <paramref name="name"/>, under the page it was come to from, <paramref name="from"/>, one of the menu <paramref name="under"/>'s.</remarks>
    /// <param name="screen">The mode the rows are of, which the layer is added to and goes with.</param>
    /// <param name="session">The game, whose content, text and sounds are used.</param>
    /// <param name="name">The words of the heading, as a mod writes them: in capitals in the game's own look.</param>
    /// <param name="from">The heading of the page it was come to from.</param>
    /// <param name="under">Which of the menu's pages it is one of.</param>
    public void Open(GameMode screen, GameSession session, string name, string from, MainMenuItem under)
    {
        string heading = name.ToUpperInvariant();
        OptionsMenuData data = _data = session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        _session = session;
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(screen, session, data, depth: 10);
        _layer = layer;

        // The code is told the row the cursor comes to; on BACK, what was said goes.
        _cursor = new RowsCursor(cursor, moved: () => Sound(data.MoveSound), stood: row =>
        {
            if (row < _names.Count)
                movedTo(row + 1);
            else
                Say("");
            ShowModern();
        });
        layer.AddChild(OptionsMenuLook.Heading(session, data, heading, 0, OptionsMenuLook.ScreenWidth));
        if (!MainMenu.Drawn(session))
            return;
        layer.Visible = false;
        (_heading, _from, _under) = (name, from, under);
        _modern = new ModernScreen(screen, session, depth: 10);
    }

    /// <summary>Shows the rows added, and BACK beneath them, the cursor on the first.</summary>
    public void Show()
    {
        GameSession session = _session ?? throw NotOpen();
        _rows = OptionsMenuLook.Rows([.. _names.Select(name => new MenuRows.Row(name)), new MenuRows.Row(session.Text.Get("menu_back"))], OptionsMenuLook.NameX,
            new MenuRows.Column(valueX), bottom: LinesY - 4);
        (_layer ?? throw NotOpen()).AddChild(_rows);
        foreach ((int row, string value) in _values)
            _rows.Show(row - 1, value);
        Say(_saying);
        (_cursor ?? throw NotOpen()).Show(_rows, 0);
    }

    /// <summary>Works the rows by an update's input, and says what was asked of the screen.</summary>
    /// <param name="input">The update's input.</param>
    public Asked Step(GameInput input)
    {
        if (_modern is { } modern)
            return StepModern(modern, input);
        RowsCursor cursor = _cursor ?? throw NotOpen();
        cursor.Animate();
        switch (cursor.Step(input))
        {
            case RowsCursor.Asked.Back:
                return Asked.Back;
            case RowsCursor.Asked.Taken:
                Sound((_data ?? throw NotOpen()).SelectSound);
                if (cursor.Row == _names.Count)
                    return Asked.Back;
                Chosen = cursor.Row + 1;
                return Asked.Chosen;
            default:
                return Asked.Nothing;
        }
    }

    /// <summary>Asks for one of the menus' sounds.</summary>
    /// <param name="sound">The sound's name.</param>
    private void Sound(string sound) => (_session ?? throw NotOpen()).Sounds.Request(sound, channel: "menu");

    /// <summary>The error of using the rows before they have been opened and shown.</summary>
    private static InvalidOperationException NotOpen() => new("The rows have not been shown.");
}
