namespace Rebirth.Values.Game;

/// <summary>How far the pictures of the game over page reach among its lines, the larva's egg and the cursor, in pixels.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GameOverLinesData
{
    /// <summary>How far either side of the larva's place its egg reaches.</summary>
    public int EggHalfWidth { get; set; }

    /// <summary>How far above the larva's place its egg begins.</summary>
    public int EggAbove { get; set; }

    /// <summary>How tall its egg is.</summary>
    public int EggHeight { get; set; }

    /// <summary>How far the cursor's picture reaches from its place each way.</summary>
    public int Cursor { get; set; }
}
