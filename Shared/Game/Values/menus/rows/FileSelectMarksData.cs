namespace Rebirth.Values.Game;

/// <summary>Where the choice of saved game, in the cartridge's look, stands what the cartridge's has not, in pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class FileSelectMarksData
{
    /// <summary>How far below a saved game's time the mark of a game on Hard stands: a row of the lettering.</summary>
    public int HardBelowTime { get; set; }
}
