using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The row of tabs of the pause screen's CONFIGURATION page, as the options menu shows it: the tabs' names, a kind of
/// setting each, and QUIT TO TITLE at the row's end where the page has it (null where it has none, as at home, where
/// B BACK leaves); the tab shown, and whether QUIT TO TITLE is chosen; whether the cursor is on the row, rather than on
/// a setting; and whether the row turns, as it does on a tab and not on a page a tab opens.
/// </summary>
/// <param name="Names">The tabs' names, in order, in the player's language.</param>
/// <param name="Quit">The words of QUIT TO TITLE; null where the row has none.</param>
/// <param name="Shown">Which tab is shown, the first being 0; the one a page a tab opens is under.</param>
/// <param name="QuitChosen">Whether the cursor is on QUIT TO TITLE where it is on the row at all.</param>
/// <param name="OnRow">Whether the cursor is on the row.</param>
/// <param name="Turns">False on a page a tab opens, where the row is not gone to.</param>
public sealed record OptionsTabs(IReadOnlyList<string> Names, string? Quit, int Shown, bool QuitChosen, bool OnRow, bool Turns);
