using Engine.Configuration;
using Engine.Core;
using Engine.Filters;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// FILTER, the filter the picture is drawn through, ON or OFF, which opens its page (#4927): SEARCH, what the list is narrowed
/// to, which confirm asks for; then a row for each preset the mods give whose place holds it, in the order they are listed, or
/// NONE where there is none. Pressing a preset chooses it, and pressing the one chosen again turns the filter off; the one
/// chosen shows ON after its name, or CAN'T USE where it cannot be drawn. The page opens on the one chosen, and each preset's
/// row tries it over the picture while the cursor is on it (<see cref="OptionsRow.Tries"/>).
/// </summary>
[SettingRows("Display:Filter")]
public sealed partial class FilterRows : SettingsRows, ITakes<ShownSettings>
{
    /// <summary>The session's looks shown as the player's settings have them, handed as this is made.</summary>
    private ShownSettings _shown = null!;

    /// <inheritdoc/>
    void ITakes<ShownSettings>.Take(ShownSettings service) => _shown = service;

    /// <summary>The filter the picture is drawn through, by its preset; none for none.</summary>
    [Configuration("Display:Filter")]
    private partial string? Filter { get; set; }

    /// <summary>The presets the mods give, read once as the page first needs them; null until then.</summary>
    private IReadOnlyList<string>? _presets;

    /// <summary>What the list is narrowed to: the presets whose place holds it, in any case (#4927); empty for all.</summary>
    private string _search = "";

    /// <summary>Where the menu's pages stand what is theirs, as the data has them.</summary>
    private OptionsMenuPagesData Placed => Session.Content.Data<MenuRowsData>(OptionsPieces.DataFile).OptionsMenu;

    /// <summary>
    /// How many letters of a name, or of what is searched for, the page shows (#4927): the screen's from where its names stand
    /// on, less the room for ON after it.
    /// </summary>
    private int NameLetters => (OptionsMenuLook.ScreenWidth - Placed.FilterNameX) / OptionsMenuLook.CellWidth - 3;

    /// <summary>The presets the mods give.</summary>
    private IReadOnlyList<string> Presets => _presets ??= FilterPresets.All(Session.Content);

    /// <summary>The presets on the page: those the mods give that what is searched for is in.</summary>
    private IEnumerable<string> PresetsShown => Presets.Where(preset => preset.Contains(_search, StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc/>
    protected override OptionsRow[] MadeRows() => [new(Words(OptionsMenuMode.FilterPage), () => Make.OnOff(Filter is not null), Opens: OptionsMenuMode.FilterPage)];

    /// <inheritdoc/>
    protected override OptionsPage[] MadePages()
    {
        HashSet<string> shared = [.. Presets.GroupBy(FilterPresets.NameOf, StringComparer.OrdinalIgnoreCase).Where(alike => alike.Count() > 1).Select(alike => alike.Key)];
        OptionsRow[] presets = [.. PresetsShown.Select(preset => PresetRow(preset, shared.Contains(FilterPresets.NameOf(preset))))];
        OptionsRow[] rows =
        [
            new(Words("menu_search"), () => Fitted(_search.ToUpperInvariant()), OnConfirm: () => Menu.AskText(_search, Narrow)),
            .. presets.Length > 0 ? presets : [new OptionsRow(Words("menu_none"), () => "")],
        ];
        return
        [
            new(OptionsMenuMode.FilterPage, Words(OptionsMenuMode.FilterPage), rows, ValuesFollowNames: true,
                OpensAt: () => Math.Max(0, Array.FindIndex(rows, row => row.IsOn?.Invoke() == true)), Names: Placed.FilterNameX),
        ];
    }

    /// <summary>
    /// The row of <paramref name="preset"/>: named by its own name, and where another preset has the same one
    /// (<paramref name="nameShared"/>), by its folder's own name before it (<c>crt/crt-royale</c>); any press chooses it, or turns
    /// the filter off where it is the one chosen.
    /// </summary>
    /// <param name="preset">Where the preset lies among those the mods give, which is what is kept as the filter chosen.</param>
    /// <param name="nameShared">Whether another preset would be called the same without its folder.</param>
    private OptionsRow PresetRow(string preset, bool nameShared)
    {
        bool Chosen() => Filter == preset;
        string folder = FilterPresets.FolderOf(preset);
        string name = !nameShared || folder.Length == 0 ? FilterPresets.NameOf(preset) : $"{folder[(folder.LastIndexOf('/') + 1)..]}/{FilterPresets.NameOf(preset)}";
        return new(Fitted(name), () => Chosen() ? Status() : "", _ => Filter = Chosen() ? null : preset, IsOn: Chosen) { ShowsInRoom = true, Tries = preset };
    }

    /// <summary>Whether the picture is drawn through the preset chosen: ON, or CAN'T USE when it cannot be.</summary>
    private string Status() => Words(_shown.Chosen(Session) is not null ? "menu_on" : "menu_cant_use");

    /// <summary>As much of a name as fits on the page.</summary>
    /// <param name="name">A preset's name, or what is searched for, cut at <see cref="NameLetters"/> characters.</param>
    private string Fitted(string name) => name.Length <= NameLetters ? name : name[..NameLetters];

    /// <summary>Narrows the list to the presets whose place holds <paramref name="typed"/>, the cursor on SEARCH.</summary>
    /// <param name="typed">In any case, the spaces about it dropped; empty for every preset.</param>
    private void Narrow(string typed)
    {
        _search = typed.Trim();
        Menu.Show(OptionsMenuMode.FilterPage);
    }
}
