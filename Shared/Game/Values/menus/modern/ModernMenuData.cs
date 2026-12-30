namespace Rebirth.Values.Game;

/// <summary>What the modern menus draw that is theirs alone: their colours and lettering, the map of Zebes' areas beside the saved games, and Zebes as each menu looks at it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernMenuData
{
    /// <summary>Every colour and lettering they draw with.</summary>
    public ModernThemeData Theme { get; set; } = new();

    /// <summary>The areas of Zebes as the cartridge's own map of them stands, cell for cell and in its colours.</summary>
    public ModernMapData Map { get; set; } = new();

    /// <summary>How Zebes is looked at behind the menus.</summary>
    public ModernSceneData Scene { get; set; } = new();

    /// <summary>How a screen of theirs comes and goes, and how its sheet over a paused game stands.</summary>
    public ModernScreenData Screen { get; set; } = new();

    /// <summary>How long the choice of saved game shows a press and keeps a saved game cleared.</summary>
    public ModernSavedGamesData SavedGames { get; set; } = new();

    /// <summary>What a new game's page says of the mods it would begin with.</summary>
    public ModernNewGameData NewGame { get; set; } = new();

    /// <summary>How a scene of the game played within a page comes, stays and tells of a failure.</summary>
    public ModernLiveRoomData LiveRoom { get; set; } = new();

    /// <summary>How the title's prompt and its copyright are written over the lab.</summary>
    public ModernCornerData Corner { get; set; } = new();

    /// <summary>How long the mods' pages wait before a mod offered is shown.</summary>
    public ModernModsData Mods { get; set; } = new();

    /// <summary>How a page turns from one tab to another.</summary>
    public ModernTurnData Turn { get; set; } = new();

    /// <summary>A button laid over the touch controls.</summary>
    public ModernTouchButtonData TouchButton { get; set; } = new();
}
