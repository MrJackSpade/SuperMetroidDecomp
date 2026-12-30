using System.Diagnostics.CodeAnalysis;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Assists;
using Game.Data;
using Engine.Filters;
using Game.Schemes;
using Game.Settings;

namespace Game.Menus;

/// <content>
/// The FILTER page: the presets it lists, and the search that narrows them.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>
    /// How many letters of a name, or of what is searched for, the Filter page shows (#4927): the screen's from where its
    /// names stand on, less the room for ON after it.
    /// </summary>
    private int FilterNameLetters => (OptionsMenuLook.ScreenWidth - Placed.FilterNameX) / OptionsMenuLook.CellWidth - 3;

    /// <summary>Where the Filter page's search is typed: the screen's foot.</summary>
    private int SearchY => OptionsMenuLook.ScreenHeight - Placed.SearchAboveFoot;

    /// <summary>The presets the mods give, read once as the Filter page first needs them; null until then.</summary>
    private IReadOnlyList<string>? _presets;

    /// <summary>What the Filter page's list is narrowed to: the presets whose place holds it, in any case (#4927); empty for all.</summary>
    private string _presetSearch = "";

    /// <summary>The layer the Filter page's search is typed on while it is asked for; null while it is not.</summary>
    private ScreenLayer? _searchLayer;

    /// <summary>The Filter page's search as it is typed, while it is asked for; null while it is not.</summary>
    private protected Typing? _searchTyping;
    /// <summary>Whether ALL EQUIPMENT was already on as the menu was come to: only switching it on here gives the equipment as it is left.</summary>
    private bool _grantedAtEntry;

    /// <summary>What the search is typed into, <paramref name="before"/> already there: in a strip at the screen's foot, laid on <paramref name="layer"/>.</summary>
    private protected virtual Godot.LineEdit SearchEntry(ScreenLayer layer, string before)
    {
        layer.AddChild(new Godot.ColorRect
        {
            Name = "Strip", Color = Godot.Colors.Black, Position = new Godot.Vector2(0, SearchY), Size = new Godot.Vector2(OptionsMenuLook.ScreenWidth, Placed.SearchHeight),
            MouseFilter = Godot.Control.MouseFilterEnum.Ignore,
        });
        Godot.LineEdit entry = OptionsMenuLook.Entry(Session.Content, "Entry", OptionsMenuLook.NameX / 2, SearchY + 2, OptionsMenuLook.ScreenWidth - OptionsMenuLook.NameX);
        entry.Text = before.ToUpperInvariant();
        entry.CaretColumn = entry.Text.Length;
        return entry;
    }

    /// <summary>Lays what is typed into where the look shows it.</summary>
    private protected virtual void LaySearch()
    {
    }

    /// <summary>The filter tried over the whole picture now, where the look shows the room alone; none.</summary>
    private protected virtual string? FilterTriedNow => null;

    /// <summary>
    /// Asks for what a list is narrowed to by <paramref name="narrow"/>, from <paramref name="before"/>: the list narrows as it is typed; enter keeps it,
    /// cancel puts back what it was (<see cref="Typing"/>). While it is asked for, the menu takes no presses.
    /// </summary>
    private protected void AskSearch(string before, Action<string> narrow)
    {
        var layer = _searchLayer = new ScreenLayer { Name = "Search", Layer = 40 };
        AddChild(layer);
        Godot.LineEdit entry = SearchEntry(layer, before);
        entry.TextChanged += typed =>
        {
            narrow(typed);
            LaySearch();
        };
        _searchTyping = new Typing(entry, typed =>
        {
            PutSearchAway();
            narrow(typed);
        }, () =>
        {
            PutSearchAway();
            narrow(before);
        });
        layer.AddChild(entry);
        entry.GrabFocus();
        _look?.ShowValues();
        LaySearch();
    }

    /// <summary>
    /// The Filter page (#4927): SEARCH, what the list is narrowed to, which confirm asks for; then a row for each preset
    /// the mods give whose place holds it, in the order they are listed, or NONE where there is none. Pressing a preset
    /// chooses it, and pressing the one chosen again turns the filter off; the one chosen shows ON after its name, or
    /// CAN'T USE where it cannot be drawn. The page opens on the one chosen.
    /// </summary>
    private OptionsPage FilterPageOf()
    {
        HashSet<string> shared = [.. Presets.GroupBy(FilterPresets.NameOf, StringComparer.OrdinalIgnoreCase).Where(alike => alike.Count() > 1).Select(alike => alike.Key)];
        OptionsRow[] presets = [.. PresetsShown
            .Select(preset => PresetRow(preset, shared.Contains(FilterPresets.NameOf(preset))))];
        OptionsRow[] rows =
        [
            new(Words("menu_search"), () => Fitted(_presetSearch.ToUpperInvariant()), OnConfirm: () => AskSearch(_presetSearch, Narrow)),
            .. presets.Length > 0 ? presets : [new OptionsRow(Words("menu_none"), () => "")],
        ];
        return Page(FilterPage, rows, within: DisplayPage, valuesFollowNames: true,
            opensAt: () => Math.Max(0, Array.FindIndex(rows, row => row.IsOn?.Invoke() == true))) with { Names = Placed.FilterNameX };
    }

    /// <summary>The presets on the Filter page: those the mods give that what is searched for is in.</summary>
    private IEnumerable<string> PresetsShown => Presets.Where(preset => preset.Contains(_presetSearch, StringComparison.OrdinalIgnoreCase));

    /// <summary>The preset the row at <paramref name="row"/> of the page shown chooses: on the Filter page, one of those under its search.</summary>
    private protected string? PresetAt(int row) => Book.Pages[Book.Page].Name == FilterPage && row > 0 ? PresetsShown.ElementAtOrDefault(row - 1) : null;

    /// <summary>With the room shown alone, the filter the cursor is on, over all of it.</summary>
    /// <inheritdoc/>
    string? Settings.IShownUnfiltered.FilterTried => FilterTriedNow;

    /// <summary>The presets the mods give, read once.</summary>
    private IReadOnlyList<string> Presets => _presets ??= FilterPresets.All(Session.Content);

    /// <summary>
    /// The Filter page's row of <paramref name="preset"/>: named by its own name, and where another preset has the same
    /// one (<paramref name="nameShared"/>), by its folder's own name before it (<c>crt/crt-royale</c>); any press chooses
    /// it, or turns the filter off where it is the one chosen.
    /// </summary>
    /// <param name="preset">Where the preset lies among those the mods give, which is what is kept as the filter chosen.</param>
    /// <param name="nameShared">Whether another preset would be called the same without its folder.</param>
    private OptionsRow PresetRow(string preset, bool nameShared)
    {
        bool Chosen() => Filter == preset;
        string folder = FilterPresets.FolderOf(preset);
        string name = !nameShared || folder.Length == 0 ? FilterPresets.NameOf(preset) : $"{folder[(folder.LastIndexOf('/') + 1)..]}/{FilterPresets.NameOf(preset)}";
        return new(Fitted(name), () => Chosen() ? FilterStatus() : "", _ => Filter = Chosen() ? null : preset, IsOn: Chosen) { ShowsInRoom = true };
    }

    /// <summary>Whether the picture is drawn through the preset chosen: ON, or CAN'T USE when it cannot be.</summary>
    private string FilterStatus() => Words(_shownSettings.Chosen(Session) is not null ? "menu_on" : "menu_cant_use");

    /// <summary>As much of a name as fits on the Filter page.</summary>
    /// <param name="name">A preset's name, or what is searched for, cut at <see cref="FilterNameLetters"/> characters.</param>
    private string Fitted(string name) => name.Length <= FilterNameLetters ? name : name[..FilterNameLetters];

    /// <summary>Narrows the Filter page's list to the presets whose place holds <paramref name="typed"/>, the cursor on SEARCH.</summary>
    /// <param name="typed">In any case, the spaces about it dropped; empty for every preset.</param>
    private void Narrow(string typed)
    {
        _presetSearch = typed.Trim();
        Book.Show(Book.Page, 0);
    }

    /// <summary>Takes the strip the search is typed in away, so that the menu takes presses again.</summary>
    private void PutSearchAway()
    {
        _searchLayer?.QueueFree();
        (_searchLayer, _searchTyping) = (null, null);
    }
}
