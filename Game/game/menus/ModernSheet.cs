using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>A page of a modern menu, as it now stands.</summary>
internal sealed record ModernSheet(string Heading, IReadOnlyList<ModernRow> Rows, int Row)
{
    /// <summary>The kinds the page is one of, as tabs, and which is shown; none for a page without them.</summary>
    public IReadOnlyList<string> Tabs { get; init; } = [];

    public int Tab { get; init; }

    /// <summary>Whether what a row is for begins in one place, level with the top of the list, whichever is chosen; else it ends in one.</summary>
    public bool AboutStays { get; init; }

    /// <summary>Whether the cursor stands on the tabs rather than on a row.</summary>
    public bool OnTabs { get; init; }

    /// <summary>What the tab shown holds, told beside the rows as a row is while the cursor stands on the tabs; null where nothing is said of it.</summary>
    public ModernRow? OfTab { get; init; }

    /// <summary>Whether L and R go from tab to tab, and so stand either side of them: the menus along the top have them otherwise.</summary>
    public bool TabsTurned { get; init; }

    /// <summary>The page this one was opened from, in the tabs' place, where it has one.</summary>
    public string? From { get; init; }

    /// <summary>Words under the heading: a question asked, or how something stands.</summary>
    public string? Notice { get; init; }

    /// <summary>The menus listed along the top in the heading's place, and which of them this page is; none for a page within one.</summary>
    public IReadOnlyList<string> Links { get; init; } = [];

    public int LinkAt { get; init; } = -1;

    /// <summary>What stands at the far end of the menus along the top, apart from them, from the right.</summary>
    public IReadOnlyList<ModernSide> Side { get; init; } = [];

    /// <summary>How many lines are kept under the rows for what the one chosen is for; as many as the longest takes, to three, where 0.</summary>
    public int AboutLines { get; init; }

    /// <summary>Whether the rows are the saved games: listed beside the map of Zebes with the area of the one chosen lit, and what there is to say of it under them.</summary>
    public bool Cards { get; init; }

    /// <summary>Whether it is a question: in the display's middle, on the night of Zebes, its answers side by side.</summary>
    public bool Asks { get; init; }

    /// <summary>Whether its rows, each with words under its name, are the few things there are to choose from, and large.</summary>
    public bool Large { get; init; }

    /// <summary>The scene it stands in (<see cref="ModernScene.Section"/>), where that is not its own menu's.</summary>
    public int? Seen { get; init; }

    /// <summary>A line said over the corner's buttons, wherever the rows are scrolled to: what was just done, or what goes for every row; null for nothing.</summary>
    public string? Told { get; init; }

    /// <summary>Words under the rows, scrolling with them, however long.</summary>
    public string? Words { get; init; }
}
