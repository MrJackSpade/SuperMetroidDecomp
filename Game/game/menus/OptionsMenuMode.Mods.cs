using Engine.Content;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// The mods' options among the settings: a mod says which of its options are shown on a tab of the settings too, each the
/// same switch as on the mod's page. With no such mod on, the settings are the game's own.
/// </summary>
public partial class OptionsMenuMode
{
    /// <summary>The tabs a mod may ask for, by the names it gives them, each with the page it is.</summary>
    internal static readonly IReadOnlyDictionary<string, string> ModTabs = new Dictionary<string, string>
    {
        ["graphics"] = GraphicsPage, ["display"] = DisplayPage, ["controls"] = ControlsPage, ["sound"] = SoundTextPage,
    };

    /// <summary>
    /// The rows of the tab <paramref name="tab"/> that are mods' options, those of a mod together under its name, of the
    /// mods played with now. An option that changes play is no setting of the game's, and stays on its mod's page.
    /// </summary>
    private IEnumerable<OptionsRow> ModRows(string tab) => !Drawn ? [] :
        from mod in Session.Mods.All
        where Session.Mods.IsPlayedWith(mod)
        from option in mod.Options
        where !option.ChangesPlay && option.SettingsTab is { } asked && ModTabs.GetValueOrDefault(asked) == tab
        select ModRow(mod, option);

    private OptionsRow ModRow(InstalledMod mod, InstalledOption option)
    {
        InstalledMods mods = Session.Mods;
        bool first = mod.Manifest.Options!.First(each => each.Id == option.Id).On;
        bool IsOn() => mods.Find(mod.Id).Options.First(each => each.Id == option.Id).On;
        string from = $"{ModernWords.Cased(Words("menu_about_from_mod"))} {mod.Manifest.Name}.";
        return new OptionsRow(ModernWords.AsOption(option.Name), () => Make.OnOff(IsOn()), _ => mods.SwitchOption(mod.Id, option.Id, !IsOn()), IsOn: IsOn,
            Group: mod.Manifest.Name, About: option.Description is { } does ? $"{does} {from}" : from)
        {
            Differs = () => IsOn() != first,
            Restores = () => mods.SwitchOption(mod.Id, option.Id, first),
        };
    }
}
