using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The settings as a page of the modern looks, the same at the title and on the
/// sheet dropped over a paused game: each kind a tab, each setting a row.
/// </summary>
internal sealed class ModernSettingsLook : ITabbedOptionsLook
{
    private readonly GameSession _session;
    private readonly ModernScreen _screen;
    private readonly bool _paused;
    private readonly HudStyles _hudStyles;
    private readonly ReleaseCheck _release;
    private OptionsPage? _page;
    private IReadOnlyList<OptionsRow> _rows = [];
    private OptionsTabs? _tabs;
    private int _row;

    /// <summary>The settings over <paramref name="owner"/>: beside Zebes with the title's other menus, or on a sheet over a <paramref name="paused"/> game.</summary>
    /// <param name="owner">The screen the settings are shown over.</param>
    /// <param name="session">The game.</param>
    /// <param name="styles">The styles of the HUD, which the help of its row tells of.</param>
    /// <param name="release">The check for a newer release, which the title's menus offer.</param>
    /// <param name="depth">The layer it is drawn on.</param>
    /// <param name="paused">Whether it is over a paused game.</param>
    public ModernSettingsLook(Node owner, GameSession session, HudStyles styles, ReleaseCheck release, int depth, bool paused)
    {
        (_session, _paused, _hudStyles, _release) = (session, paused, styles, release);
        _screen = new ModernScreen(owner, session, depth, sheet: paused);
    }

    /// <inheritdoc/>
    public CornerButtons Corner => _screen.Corner;

    /// <inheritdoc/>
    public bool Scrolls => _screen.Page.Scrolls;

    public ModernScreen Screen => _screen;

    /// <summary>Asked for the preset of the filter a row of the page shown chooses, by the row's place; null for a row of anything else.</summary>
    public Func<int, string?> FilterOf { get; init; } = static _ => null;

    /// <inheritdoc/>
    public void ShowTabs(OptionsTabs tabs, bool lay = true)
    {
        _tabs = tabs;
        if (lay)
            Draw();
    }

    /// <inheritdoc/>
    public int? TabAt(Pointer pointer) => _screen.Page.TabAt(pointer);

    /// <inheritdoc/>
    public void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row)
    {
        bool fresh = page.Name != _page?.Name;
        (_page, _rows, _row) = (page, rows, row);
        Draw(fresh);
    }

    /// <inheritdoc/>
    public void ShowValues() => Draw();

    /// <inheritdoc/>
    public void Choose(int row)
    {
        _row = row;
        Draw();
    }

    /// <inheritdoc/>
    public void Step(int row) => _screen.Step();

    /// <inheritdoc/>
    public int? RowAt(Pointer pointer) => _screen.Page.RowAt(pointer);

    /// <inheritdoc/>
    public void Flash(int row) => _screen.Page.Flash(row);

    public (int Row, float Level)? LevelAt(Vector2I pixel) => _screen.Page.LevelAt(pixel);

    public int? StepAt(Vector2I pixel) => _screen.Page.StepAt(pixel);

    public bool Drags(IReadOnlyList<Touch> touches) => _screen.Page.Drags(touches);

    public void Turns(int way) => _screen.Page.Turns(way);

    public void Hover(Pointer? pointer) => _screen.Page.Hover(pointer);

    private void Draw(bool fresh = false)
    {
        if (_page is not { } page || _tabs is not { } tabs)
            return;
        bool within = !tabs.Turns;
        var sheet = new ModernSheet(within ? ModernWords.Cased(_session.Text, page.Heading) : MainMenu.Named(_session, MainMenuItem.Settings), [.. _rows.Select((row, at) => Row(row) with { Help = FilterOf(at) is null ? ModernHelp.For(_session, _hudStyles, row.Name) : null, Filter = FilterOf(at), Scene = FilterOf(at) is null ? null : LiveScenes.Filtered })], _row)
        {
            AboutStays = true,
            Tabs = [.. tabs.Names.Select(name => ModernWords.Cased(_session.Text, name))], Tab = tabs.Shown, OnTabs = tabs.OnRow, TabsTurned = !within, OfTab = within ? null : OfTab(tabs.Names[tabs.Shown]),
            From = within && page.Within is { } above && _session.Text.Has(above) ? ModernWords.Cased(_session.Text, _session.Text.Get(above)) : within && tabs.Shown < tabs.Names.Count ? ModernWords.Cased(_session.Text, tabs.Names[tabs.Shown]) : null,
            Notice = (page.Notice ?? page.Subheading) is { Length: > 0 } notice ? ModernWords.Cased(_session.Text, notice) : null,
        };
        _screen.Page.Show(within ? sheet : _paused ? sheet with { Side = [MainMenu.QuitToTitle(_session)] } : sheet.Linked(_session, _release, MainMenuItem.Settings), fresh);
    }

    /// <summary>What the tab named <paramref name="name"/> holds, told as a setting of it is; null for one nothing is said of.</summary>
    private ModernRow? OfTab(string name) => ModernHelp.For(_session, _hudStyles, name) is { } help ? new ModernRow(ModernWords.Cased(_session.Text, name)) { Help = help } : null;

    private ModernRow Row(OptionsRow row)
    {
        bool held = row.Locked?.Invoke() == true;
        string shows = row.Shows();
        ModernMark mark = row.Leaves ? ModernMark.Back
            : row.Level is not null ? ModernMark.Slider
            : row.IsOn is not null ? ModernMark.Switch
            : row.Binds is not null ? ModernMark.Key
            : row.Opens is not null || row.OnConfirm is not null ? ModernMark.Opens
            : row.Steps ? ModernMark.Choice : ModernMark.None;
        string? about = held && row.HeldWhy is { } why ? why : row.About;
        return new ModernRow(ModernWords.Cased(_session.Text, row.Name), mark, mark == ModernMark.Switch ? "" : mark == ModernMark.Key ? shows : ModernWords.Cased(_session.Text, shows), row.IsOn?.Invoke() == true, row.Level?.Invoke() ?? 0,
            row.Group is { } group ? ModernWords.Cased(_session.Text, group) : null, row.Sub, held, about is { Length: > 0 } ? ModernWords.Cased(_session.Text, about) : null)
        {
            Changed = !held && row.Differs?.Invoke() == true,
            Unset = mark == ModernMark.Key && shows == _session.Text.Get("mapping_none") ? ModernMapping.Unset(_session) : null,
        };
    }
}
