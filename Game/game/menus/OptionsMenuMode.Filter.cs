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
/// A search typed to narrow a list, as FILTER's and the Find page's are, and the filter tried over the whole picture.
/// </content>
public partial class OptionsMenuMode
{
    /// <summary>Where the Filter page's search is typed: the screen's foot.</summary>
    private int SearchY => OptionsMenuLook.ScreenHeight - Placed.SearchAboveFoot;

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

    /// <summary>The preset the row at <paramref name="row"/> of the page shown tries over the picture (<see cref="OptionsRow.Tries"/>); none for a row that tries none.</summary>
    private protected string? PresetAt(int row) => row < Book.Rows.Length ? Book.Rows[row].Tries : null;

    /// <summary>With the room shown alone, the filter the cursor is on, over all of it.</summary>
    /// <inheritdoc/>
    string? Settings.IShownUnfiltered.FilterTried => FilterTriedNow;

    /// <summary>Takes the strip the search is typed in away, so that the menu takes presses again.</summary>
    private void PutSearchAway()
    {
        _searchLayer?.QueueFree();
        (_searchLayer, _searchTyping) = (null, null);
    }
}
