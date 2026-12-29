namespace Game.Menus;

/// <summary>Where the title at rest goes on to from a press.</summary>
public enum TitleTake
{
    /// <summary>Nowhere: it stays at rest.</summary>
    None,

    /// <summary>The choice of saved game.</summary>
    SavedGames,

    /// <summary>The page of mods (#4860).</summary>
    Mods,

    /// <summary>The settings.</summary>
    Settings,

    /// <summary>The page of a full release newer than the game, opened in the web browser (#4586).</summary>
    Update,

    /// <summary>Out of the game.</summary>
    Quit,
}
