namespace Rebirth.Values.Game;

/// <summary>The Morph Ball lying in its room, drawn in depth.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthMorphBallData
{
    /// <summary>The item's looks, by the name a form shows each by (<see cref="InDepthFormData.BallLook"/>).</summary>
    public Dictionary<string, InDepthMorphBallLookData> Looks { get; set; } = [];
}
