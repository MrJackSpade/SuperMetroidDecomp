using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Data;

namespace Game.Menus;

/// <summary>
/// What a player is told as the game starts where their options held values that settings cannot be (#5803): each setting,
/// the value it had and what is used instead, in the look of the Godot game's own menus (<see cref="OptionsMenuLook"/>), over
/// one row, which goes on to the title.
/// </summary>
/// <param name="settings">The settings, at least one.</param>
public partial class SettingsPassedOverMode(IReadOnlyList<PassedOverSetting> settings) : RowsScreen, Settings.IShownUnfiltered
{
    /// <summary>Where the lines stand, how far apart, how many of them there is room for, and how many letters fit in one.</summary>
    private const int LinesX = 8, LinesY = 36, LineStep = 9, LinesMost = 15, LineLetters = (OptionsMenuLook.ScreenWidth - 2 * LinesX) / OptionsMenuLook.CellWidth;

    /// <summary>Where the row stands, beneath the lines.</summary>
    private const int RowY = 184;

    /// <summary>The look and the sounds of the options' menus, which the screen shares; null until it is shown.</summary>
    private OptionsMenuData? _data;

    /// <summary>The page in the modern look, over its own, which it hides; null elsewhere.</summary>
    private ModernScreen? _modern;

    /// <summary>A take a tap asked for, waiting out its flash.</summary>
    private readonly TapTake _tapTake = new();

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("settings_wrong_heading"), 0, OptionsMenuLook.ScreenWidth));
        string[] lines = [.. Told("settings_wrong_line", static words => words.ToUpperInvariant()).SelectMany(line => (string[])[.. OptionsMenuLook.Wrapped(line, LineLetters), ""])];
        for (int at = 0; at < Math.Min(lines.Length, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words($"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        MenuRows rows = OptionsMenuLook.Rows([new MenuRows.Row(Session.Text.Get("menu_ok"))], OptionsMenuLook.NameX, values: null, firstRowY: RowY);
        layer.AddChild(rows);
        if (MainMenu.Drawn(Session))
        {
            layer.Visible = false;
            _modern = new ModernScreen(this, Session, depth: 10);
            _modern.Page.Show(new ModernSheet(Session.Text.Get("menus_settings_wrong"), [new ModernRow(Session.Text.Get("menus_continue"), ModernMark.Opens)], 0)
            {
                Words = string.Join('\n', Told("menus_settings_wrong_line", static words => words)), Seen = (int)MainMenuItem.Settings,
            });
        }

        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <summary>What is said of each setting, by its name in the options' file.</summary>
    /// <param name="line">The name of the words.</param>
    /// <param name="written">How the setting's name and values are written among them.</param>
    private IEnumerable<string> Told(string line, Func<string, string> written) => settings.Select(setting => Session.Text.Get(line,
        ("setting", written(ConfigurationPath.GetSectionKey(setting.Path))), ("value", written(setting.Value)), ("used", written(setting.Used ?? ModernWords.Cased(Session.Text.Get("menu_off"))))));

    /// <inheritdoc/>
    protected override GameMode? BeforeRows(GameInput input)
    {
        if (_modern is not { } modern)
            return null;
        modern.Step();
        CornerButtons corner = modern.Corner;
        corner.Show([new CornerButtons.Button(Controls.A, "menus_continue")]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        (_, bool taken) = input.Pointer.Asks(corner.On(input.Pointer) ? null : modern.Page.RowAt(input.Pointer));
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => modern.Page.Flash(0));
        return taken || input.AsksBack || input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || corner.Pressed(input, Controls.A) ? Take(0) : this;
    }

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        Sound((_data ?? throw new InvalidOperationException("The screen has not been shown.")).SelectSound);
        return new TitleMode(TitleMode.Beginning.Afresh);
    }

    /// <inheritdoc/>
    protected override GameMode Back() => Take(0);
}
