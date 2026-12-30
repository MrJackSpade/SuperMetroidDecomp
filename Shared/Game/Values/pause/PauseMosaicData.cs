namespace Rebirth.Values.Game;

/// <summary>The blocks the pause screen opens out of and closes into.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PauseMosaicData
{
    /// <summary>How many of the game's pixels the blocks are at their largest, as the screen is darkest.</summary>
    public int LargestBlock { get; set; }

    /// <summary>How much of the screen the darkness takes away at its darkest where it opens out of blocks, none to all (1): it never goes black.</summary>
    public double BlocksDarkness { get; set; }
}
