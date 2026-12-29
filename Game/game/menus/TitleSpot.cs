namespace Game.Menus;

/// <summary>A place on the title at rest that the pointer can take.</summary>
public enum TitleSpot
{
    /// <summary>Anywhere but the others: as Start, while the title offers to begin.</summary>
    Elsewhere,

    /// <summary>The corner's MODS.</summary>
    Mods,

    /// <summary>The corner's SETTINGS.</summary>
    Settings,

    /// <summary>The corner's QUIT.</summary>
    Quit,

    /// <summary>UPDATE, in the top right corner once a newer full release is known.</summary>
    Update,

    /// <summary>YES, in the box that asks whether to quit.</summary>
    Yes,

    /// <summary>NO, in the box that asks whether to quit.</summary>
    No,
}
