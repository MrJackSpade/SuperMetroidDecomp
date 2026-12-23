namespace Rebirth.Values.Game;

/// <summary>One pose of Crocomire's colliders, with its mouth.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomirePoseData : ColliderPoseData
{
    /// <summary>The state of its mouth in the pose.</summary>
    public string Mouth { get; set; } = "";
}
