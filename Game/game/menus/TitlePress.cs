namespace Game.Menus;

/// <summary>
/// One update of input at the title's rest, as <see cref="TitleRest"/> reads it.
/// </summary>
/// <param name="Start">Confirm or Start pressed.</param>
/// <param name="Back">Asked to go back: the cancel button, or the pointer's.</param>
/// <param name="Mods">The game's own L pressed, the button MODS is marked with.</param>
/// <param name="Settings">The game's own X pressed, the button the settings are marked with.</param>
/// <param name="Quit">The game's own Select pressed, the button QUIT is marked with.</param>
/// <param name="Update">The game's own Y pressed, the button UPDATE is marked with.</param>
/// <param name="Across">Left or right asked.</param>
/// <param name="Taken">The spot the pointer took, if it took one.</param>
/// <param name="Marked">The spot the pointer moved onto or pressed, if any.</param>
public readonly record struct TitlePress(
    bool Start = false, bool Back = false, bool Mods = false, bool Settings = false, bool Quit = false, bool Update = false, bool Across = false,
    TitleSpot? Taken = null, TitleSpot? Marked = null);
