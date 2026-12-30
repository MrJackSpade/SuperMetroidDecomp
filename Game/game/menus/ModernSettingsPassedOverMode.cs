using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;

namespace Game.Menus;

/// <summary>
/// What a player is told as the game starts where their options held values that settings cannot be (#5803), in the menus'
/// modern look: a page of the menus' (<see cref="ModernScreen"/>) with each setting, the value it had and what is used
/// instead, and one row, which goes on to the title. The cartridge-lettered one is <see cref="SettingsPassedOverMode"/>.
/// </summary>
/// <param name="settings">The settings, at least one.</param>
public partial class ModernSettingsPassedOverMode(IReadOnlyList<PassedOverSetting> settings) : GameMode, Settings.IShownUnfiltered
{
    /// <summary>The page; null until it is shown.</summary>
    private ModernScreen? _modern;

    /// <summary>How the player works the page's one row.</summary>
    private readonly RowsAsk _rowsAsk = new();

    /// <inheritdoc/>
    protected override void Enter()
    {
        _modern = new ModernScreen(this, Session, depth: 10);
        _modern.Page.Show(new ModernSheet(Session.Text.Get("menus_settings_wrong"), [new ModernRow(Session.Text.Get("menus_continue"), ModernMark.Opens)], 0)
        {
            Words = string.Join('\n', SettingsPassedOverMode.Told(Session, settings, "menus_settings_wrong_line", static words => words)), Seen = (int)MainMenuItem.Settings,
        });
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ModernScreen modern = _modern ?? throw new InvalidOperationException("The screen has not been shown.");
        modern.Step();
        CornerButtons corner = modern.Corner;
        corner.Show([new CornerButtons.Button(Controls.A, "menus_continue")]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (_rowsAsk.Step(modern, input, static () => 0, 1, static _ => { }) is RowsAsk.Asked.Nothing or RowsAsk.Asked.Moved && !input.AsksBack)
            return this;
        Session.Sounds.Request(Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound, channel: "menu");
        return new TitleMode(TitleMode.Beginning.Afresh);
    }
}
