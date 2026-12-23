namespace Rebirth.Values.Game;

/// <summary>What the data file of a space pirate gives it.</summary>
[Rebirth.Json.JsonSerializable]
public partial class SpacePirateValues : EnemyValues
{
    /// <summary>The poses of its colliders, each by its name.</summary>
    public Dictionary<string, ColliderPoseData> Poses { get; set; } = [];
}
