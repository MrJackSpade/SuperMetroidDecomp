namespace Rebirth.Values.Game;

/// <summary>Where the pause screen's page of a randomizer game's objectives lays what it lists, in pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PauseObjectivesData
{
    /// <summary>Where the gap of the frame's name lies on the screen, which the page writes its own name in over the area's.</summary>
    public Box NameGap { get; set; } = new();

    /// <summary>How far across the objectives' lines begin.</summary>
    public int X { get; set; }

    /// <summary>How far each line lies below the one before.</summary>
    public int Step { get; set; }
}
