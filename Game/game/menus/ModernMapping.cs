using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Game.Schemes;

namespace Game.Menus;

/// <summary>
/// The Mapping page's rows by what they are for.
/// </summary>
internal static class ModernMapping
{
    /// <summary>The kinds in the order they come, each with the inputs in it.</summary>
    private static readonly (string Name, string[] Inputs)[] Kinds =
    [
        ("menus_mapping_movement", [.. GameAction.Directions.Select(way => way.Name), GameAction.Jump.Name, Actions.Run.Name, GameAction.Crawl.Name]),
        ("menus_mapping_aiming", [Actions.AngleUp.Name, Actions.AngleDown.Name]),
        ("menus_mapping_weapons", [GameAction.Attack.Name, Actions.ItemSelect.Name, Actions.ItemCancel.Name]),
        ("menus_mapping_select", [.. PlayInputs.Items.Select(item => item.Input)]),
    ];

    /// <summary><paramref name="rows"/> with those of a kind together under its name, in the order they came; a scheme's own inputs last, under Other.</summary>
    public static IEnumerable<OptionsRow> Grouped(GameSession session, IEnumerable<OptionsRow> rows) =>
        rows.Select(row => (Row: row, Kind: Array.FindIndex(Kinds, kind => kind.Inputs.Contains(row.Binds))))
            .OrderBy(each => each.Kind < 0 ? Kinds.Length : each.Kind)
            .Select(each => each.Row with { Group = session.Text.Get(each.Kind < 0 ? "menus_mapping_other" : Kinds[each.Kind].Name) });

    /// <summary>What an input with no button says.</summary>
    public static string Unset(GameSession session) => session.Text.Get("menus_mapping_unset");

    /// <summary>What to say of the actions whose buttons changed, of <paramref name="rows"/> with the button each had and has: where each is now. Null with none changed.</summary>
    public static string? Moved(GameSession session, IEnumerable<(string Words, string Had, string Has)> rows)
    {
        string none = session.Text.Get("mapping_none");
        string[] said = [.. rows.Where(row => row.Had != row.Has)
            .Select(row => row.Has == none ? session.Text.Get("menus_mapping_lost", ("action", ModernWords.Cased(session.Text, row.Words)))
                : session.Text.Get("menus_mapping_moved", ("action", ModernWords.Cased(session.Text, row.Words)), ("button", row.Has)))];
        return said.Length > 0 ? string.Join(". ", said) : null;
    }
}
