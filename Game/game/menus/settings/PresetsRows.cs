using Engine.Configuration;
using Engine.Core;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// PRESETS, first on GRAPHICS in the menus' modern look, which opens a page listing the presets (<see cref="SettingPreset"/>),
/// the one the settings now stand as marked, and a page for each saying what it sets before it is put on.
/// </summary>
[ConfigurationRow("Graphics:Presets", Layout = "Modern", Order = 0)]
public sealed class PresetsRows : SettingsRows
{
    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => [Make.Opener(OptionsMenuMode.PresetsPage)];

    /// <inheritdoc/>
    protected override OptionsPage[] MadePages()
    {
        bool shaped = GameLoop.WindowIsSettable;
        return
        [
            new(OptionsMenuMode.PresetsPage, Words(OptionsMenuMode.PresetsPage),
                [.. SettingPreset.All.Select(preset => Make.Opener(preset.Name) with { Shows = () => preset.IsOn(Session.Configuration, shaped) ? Words("menu_preset_on") : "" })]),
            .. SettingPreset.All.Select(preset => new OptionsPage(preset.Name, Words(preset.Name),
            [
                new(Words("menu_preset_use"), () => "", OnConfirm: () =>
                {
                    preset.PutOn(Session.Configuration, shaped);
                    ShownSettings.Apply(Session);
                    Menu.Back();
                }),
            ], OptionsMenuMode.PresetsPage, Notice: Words($"{preset.Name}_notice"))),
        ];
    }
}
