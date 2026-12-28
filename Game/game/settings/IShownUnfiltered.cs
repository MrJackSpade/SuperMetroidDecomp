namespace Game.Settings;

/// <summary>
/// A mode the player's filter is not drawn over (<see cref="ShownSettings.Filter"/>): the start screen, its demos, and every
/// screen of the menus' modern look, wherever it is opened, the settings over a paused game among them. The filter is for the game.
/// A new screen of the menus is one too.
/// </summary>
public interface IShownUnfiltered
{
    /// <summary>The preset of a filter the whole picture is shown through all the same: the one pointed at in the settings, while the room behind them is shown alone. None otherwise.</summary>
    string? FilterTried => null;
}
