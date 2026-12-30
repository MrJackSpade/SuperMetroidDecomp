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

}
