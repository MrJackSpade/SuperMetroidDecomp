using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>A look of the options menu that has a row of tabs over its pages, and its buttons in a corner.</summary>
public interface ITabbedOptionsLook : IOptionsLook
{
    /// <summary>The buttons that do something on the page, in its corner.</summary>
    CornerButtons Corner { get; }

    /// <summary>Shows the row of tabs over the page.</summary>
    /// <param name="tabs">The tabs, which is shown and where the cursor is.</param>
    /// <param name="lay">Whether to lay the page out at once; false where it is about to be shown anew, which lays it.</param>
    void ShowTabs(OptionsTabs tabs, bool lay = true);

    /// <summary>Which tab the pointer is on, from nought, QUIT TO TITLE coming after the last; null for none.</summary>
    /// <param name="pointer">Where it is on the display.</param>
    int? TabAt(Pointer pointer);
}
