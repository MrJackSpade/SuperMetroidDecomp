namespace Rebirth.Values.Game;

/// <summary>How long the modern choice of saved game shows a press and keeps a saved game cleared, in updates.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernSavedGamesData
{
    /// <summary>How many updates the bar is pressed for before what was chosen is gone to.</summary>
    public int PressShown { get; set; }

    /// <summary>The updates a saved game cleared can be brought back for: eight seconds, long enough to read what was done and answer.</summary>
    public int UndoStays { get; set; }
}
