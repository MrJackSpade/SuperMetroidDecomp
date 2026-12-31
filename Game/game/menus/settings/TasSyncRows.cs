using Engine.Configuration;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// TAS SYNC, ON or OFF: switched off at once; switched on only once the player has read on its own page what it does and
/// why, and confirmed there (#4828), which goes back to the page it was asked from. A player once switched it on unknowing
/// and found AUTO RUN doing nothing (#4825).
/// </summary>
[SettingRows("Gameplay:TasSync")]
public sealed partial class TasSyncRows : SettingsRows
{
    /// <summary>TAS SYNC: play held to the cartridge's (<see cref="CartridgePlay"/>).</summary>
    [Configuration("Gameplay:TasSync")]
    private partial bool TasSync { get; set; }

    /// <summary>The page TAS SYNC was asked for on, which its own page goes back to; null until it is asked for.</summary>
    private string? _askedFrom;

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() =>
    [
        Make.Toggle("menu_tas_sync", () => TasSync, on =>
        {
            if (!on)
            {
                TasSync = false;
                return;
            }

            _askedFrom = Menu.ShownPage;
            Menu.Ask(OptionsMenuMode.TasSyncPage);
        }),
    ];

    /// <summary>The page it asks on before it is switched on, headed as the row is, going back to where it was asked from.</summary>
    /// <inheritdoc/>
    protected override OptionsPage[] MadePages() =>
    [
        new(OptionsMenuMode.TasSyncPage, Words(OptionsMenuMode.TasSyncPage), [new(Words("menu_turn_on"), () => "", OnConfirm: TurnOn)],
            _askedFrom ?? Context.Page, Notice: Words("menu_tas_sync_notice"), LeftBy: Words("menu_back")),
    ];

    /// <summary>TAS SYNC confirmed: switched on, and back to its row.</summary>
    private void TurnOn()
    {
        TasSync = true;
        ShownSettings.Apply(Session);
        Menu.Back();
    }
}
