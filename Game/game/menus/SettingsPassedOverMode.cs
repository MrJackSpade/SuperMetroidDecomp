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
/// one row, which goes on to the title. The menus' modern look has a screen of its own for it
/// (<see cref="ModernSettingsPassedOverMode"/>).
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

    /// <summary>The screen that tells of <paramref name="settings"/> in <paramref name="session"/>: the modern menus' where they are drawn, else this one.</summary>
    /// <param name="session">The game.</param>
    /// <param name="settings">The settings, at least one.</param>
    public static GameMode Of(GameSession session, IReadOnlyList<PassedOverSetting> settings) =>
        MainMenu.Drawn(session) ? new ModernSettingsPassedOverMode(settings) : new SettingsPassedOverMode(settings);

    /// <inheritdoc/>
    protected override Laid Lay()
    {
        OptionsMenuData data = _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        (ScreenLayer layer, CinematicSprite cursor, _) = OptionsMenuLook.Lay(this, Session, data, depth: 10);
        layer.AddChild(OptionsMenuLook.Heading(Session, data, Session.Text.Get("settings_wrong_heading"), 0, OptionsMenuLook.ScreenWidth));
        string[] lines = [.. Told(Session, settings, "settings_wrong_line", static words => words.ToUpperInvariant()).SelectMany(line => (string[])[.. OptionsMenuLook.Wrapped(line, LineLetters), ""])];
        for (int at = 0; at < Math.Min(lines.Length, LinesMost); at++)
            layer.AddChild(OptionsMenuLook.Words(Session.Content, $"Line{at}", lines[at], OptionsMenuLook.Lettering.Small, LinesX, LinesY + at * LineStep));
        MenuRows rows = OptionsMenuLook.Rows(Session.Content, [new MenuRows.Row(Session.Text.Get("menu_ok"))], OptionsMenuLook.NameX, values: null, firstRowY: RowY);
        layer.AddChild(rows);
        return new Laid(rows, cursor, Fade: null, data.MoveSound);
    }

    /// <summary>What is said of each of <paramref name="settings"/>, by its name in the options' file.</summary>
    /// <param name="session">The game, whose words they are said in.</param>
    /// <param name="settings">The settings told of.</param>
    /// <param name="line">The name of the words.</param>
    /// <param name="written">How the setting's name and values are written among them.</param>
    internal static IEnumerable<string> Told(GameSession session, IReadOnlyList<PassedOverSetting> settings, string line, Func<string, string> written) => settings.Select(setting => session.Text.Get(line,
        ("setting", written(ConfigurationPath.GetSectionKey(setting.Path))), ("value", written(setting.Value)), ("used", written(setting.Used ?? ModernWords.Cased(session.Text, session.Text.Get("menu_off"))))));

    /// <inheritdoc/>
    protected override GameMode Take(int row)
    {
        Sound((_data ?? throw new InvalidOperationException("The screen has not been shown.")).SelectSound);
        return new TitleMode(TitleMode.Beginning.Afresh);
    }

    /// <inheritdoc/>
    protected override GameMode Back() => Take(0);
}
