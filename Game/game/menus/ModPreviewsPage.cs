using Engine.Input;
using Godot;

namespace Game.Menus;

/// <summary>
/// The page of a mod's previews, on the menu of mods (<see cref="ModsMode"/>): the pictures it shows one at a time over
/// the whole screen, which of them is shown now, and the turning from one to the next by the update's input.
/// </summary>
internal sealed class ModPreviewsPage
{
    /// <summary>The preview pictures shown; empty while none are.</summary>
    internal IReadOnlyList<Image> Pictures { get; private set; } = [];

    /// <summary>Which of the preview pictures is shown now, the first being 0.</summary>
    internal int At { get; private set; }

    /// <summary>Has the page show <paramref name="pictures"/>, the one at <paramref name="at"/> first.</summary>
    /// <param name="pictures">The previews of one mod.</param>
    /// <param name="at">Which of them is shown, the first being 0.</param>
    internal void Show(IReadOnlyList<Image> pictures, int at) => (Pictures, At) = (pictures, at);

    /// <summary>
    /// Turns to the picture before by L, a tap on the corner's L, or a swipe or press the other way, and to the next by R, a
    /// press, any other tap or a swipe, round past the last; not where there is no other.
    /// </summary>
    /// <param name="input">The update's input.</param>
    /// <param name="corner">The corner's buttons, whose L a tap may be on.</param>
    /// <returns>Whether it turned to another picture.</returns>
    internal bool Turns(GameInput input, CornerButtons corner)
    {
        int by = corner.TapsMark(input, Data.Controls.L) ? -1
            : input.WasPressed(Data.Actions.MenuPageRight) || input.WasAsked(GameAction.MenuRight) || input.WasAsked(GameAction.MenuDown)
            || input.WasPressed(GameAction.Confirm) || input.Pointer.Tapped || input.Pointer.Swiped == Swipe.Left ? 1
            : input.WasPressed(Data.Actions.MenuPageLeft) || input.WasAsked(GameAction.MenuLeft) || input.WasAsked(GameAction.MenuUp)
            || input.Pointer.Swiped == Swipe.Right ? -1 : 0;
        if (by == 0 || Pictures.Count < 2)
            return false;
        At = (At + by + Pictures.Count) % Pictures.Count;
        return true;
    }
}
