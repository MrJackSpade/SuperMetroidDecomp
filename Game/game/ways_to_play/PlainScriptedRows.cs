using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Menus;
using Godot;

namespace Game.WaysToPlay;

/// <summary>
/// A mod's rows (<see cref="ScriptedRows"/>) in the look of the game's own menus: a heading in capitals, the rows with
/// what each is set to, and BACK, with the cursor and the touch of the game's pages, and the lines said beneath them.
/// </summary>
/// <param name="session">The game, whose content, text and sounds are used.</param>
/// <param name="valueX">Where what a row is set to stands, in pixels from the screen's left.</param>
/// <param name="movedTo">Told the row the cursor has come to, by its number from 1.</param>
internal sealed class PlainScriptedRows(GameSession session, int valueX, Action<int> movedTo) : ScriptedRows(session, movedTo)
{
    /// <summary>Where the lines said stand, how far apart, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 160, LineStep = 9, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>The lines now said beneath the rows.</summary>
    private readonly List<Label> _said = [];

    /// <summary>What the rows are laid on; null until they are opened.</summary>
    private ScreenLayer? _layer;

    /// <summary>The cursor on the rows, and how the player works it; null until the rows are opened.</summary>
    private RowsCursor? _cursor;

    /// <summary>The rows as laid out, BACK last; null until they are shown.</summary>
    private MenuRows? _rows;

    /// <inheritdoc/>
    protected override bool AreShown => _rows is not null;

    /// <inheritdoc/>
    protected override void ShowValue(int row, string value) => _rows?.Show(row - 1, value);

    /// <inheritdoc/>
    protected override void ShowSaid()
    {
        if (_layer is not { } layer)
            return;
        foreach (Label line in _said)
            line.QueueFree();
        _said.Clear();
        foreach (string line in Saying.Split('\n').SelectMany(line => OptionsMenuLook.Wrapped(line, LineLetters)))
        {
            Label shown = OptionsMenuLook.Words(Session.Content, $"Said{_said.Count}", line, OptionsMenuLook.Lettering.Small, LinesX, LinesY + _said.Count * LineStep);
            layer.AddChild(shown);
            _said.Add(shown);
        }
    }

    /// <inheritdoc/>
    public override void Open(GameMode screen, string name, string from, MainMenuItem under)
    {
        ArgumentNullException.ThrowIfNull(name);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(screen, Session, Menu, depth: 10);
        _layer = layer;

        // The code is told the row the cursor comes to; on BACK, what was said goes.
        _cursor = new RowsCursor(cursor, moved: () => Sound(Menu.MoveSound), stood: row =>
        {
            if (row < Names.Count)
                Stood(row);
            else
                Say("");
        });
        layer.AddChild(OptionsMenuLook.Heading(Session, Menu, name.ToUpperInvariant(), 0, OptionsMenuLook.ScreenWidth));
    }

    /// <summary>Shows the rows added, and BACK beneath them, the cursor on the first.</summary>
    /// <inheritdoc/>
    public override void Show()
    {
        _rows = OptionsMenuLook.Rows(Session.Content, [.. Names.Select(name => new MenuRows.Row(name)), new MenuRows.Row(Session.Text.Get("menu_back"))], OptionsMenuLook.NameX,
            new MenuRows.Column(valueX), bottom: LinesY - 4);
        (_layer ?? throw NotOpen()).AddChild(_rows);
        foreach ((int row, string value) in Values)
            _rows.Show(row - 1, value);
        ShowSaid();
        (_cursor ?? throw NotOpen()).Show(_rows, 0);
    }

    /// <inheritdoc/>
    public override Asked Step(GameInput input)
    {
        RowsCursor cursor = _cursor ?? throw NotOpen();
        cursor.Animate();
        switch (cursor.Step(input))
        {
            case RowsCursor.Asked.Back:
                return Asked.Back;
            case RowsCursor.Asked.Taken:
                Sound(Menu.SelectSound);
                if (cursor.Row == Names.Count)
                    return Asked.Back;
                Chosen = cursor.Row + 1;
                return Asked.Chosen;
            default:
                return Asked.Nothing;
        }
    }
}
