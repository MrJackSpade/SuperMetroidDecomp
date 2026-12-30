namespace Rebirth.Values.Game;

/// <summary>The blasts drawn in depth.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthBlastsData
{
    /// <summary>Which blast each is and how long it burns, by the name a form begins it by (<see cref="InDepthFormData.Blast"/>).</summary>
    public Dictionary<string, InDepthBlastFormData> Forms { get; set; } = [];
}
