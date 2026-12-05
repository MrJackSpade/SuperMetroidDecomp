using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Menus;

/// <summary>
/// A screen whose pages turn in a ring with the options menu as one of them (the pause screen, #4438): the menu, laid
/// over it, hands it each update's input, and it says which of its own pages that input turns to, by its own buttons.
/// </summary>
public interface IPageRing
{
    /// <summary>
    /// The mode that takes over from the options menu when <paramref name="input"/> turns from it to one of this
    /// screen's pages, that page turned to; none when it turns to none.
    /// </summary>
    GameMode? TurnsFromOptions(GameInput input);

    /// <summary>
    /// The mode that takes over when Start leaves the options menu, which has faded the screen out: play, restored
    /// under the dark and brightening, not this screen's pages first (#4571).
    /// </summary>
    GameMode ResumesPlayFromOptions();

    /// <summary>
    /// The bar of buttons the options page shows at the foot of the screen, as this screen's pages show theirs (#4464):
    /// the way out, and beside each of the buttons that turn the pages, the page it turns to. Its corner is at the bar's
    /// top left, above which the options' rows stay.
    /// </summary>
    Node2D OptionsBar();
}
