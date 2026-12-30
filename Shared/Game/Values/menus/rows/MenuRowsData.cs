namespace Rebirth.Values.Game;

/// <summary>
/// Where the menus' pages of rows that are the game's own lay what they draw: the saved games' rows of IMPORT's page, the
/// pieces the pause screen's options page is drawn with, that page's own layout, and where the options menu's pages
/// stand what is theirs, as lists and whatever draws them.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class MenuRowsData
{
    /// <summary>The saved games' rows of IMPORT's page.</summary>
    public SavedGameRowsData SavedGames { get; set; } = new();

    /// <summary>The pieces the pause screen's options page and the pages under MODS are drawn with.</summary>
    public OptionsPiecesData Pieces { get; set; } = new();

    /// <summary>The options menu's pages as a page of the pause screen.</summary>
    public PauseOptionsLookData Options { get; set; } = new();

    /// <summary>Where the options menu's pages stand their settings and the Filter page its names and search, whatever draws them, and the ending's time's steps.</summary>
    public OptionsMenuPagesData OptionsMenu { get; set; } = new();

    /// <summary>What the choice of saved game, in the cartridge's look, shows that the cartridge's has not.</summary>
    public FileSelectMarksData FileSelect { get; set; } = new();

    /// <summary>The options menu's pages as lists, in the look of the game's own menus.</summary>
    public ListedOptionsLookData ListedOptions { get; set; } = new();
}
