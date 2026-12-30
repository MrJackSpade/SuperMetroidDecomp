namespace Rebirth.Values.Game;

/// <summary>A blast a form begins (<see cref="InDepthFormData.Blast"/>).</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthBlastFormData
{
    /// <summary>Which blast it is: "energy", "missile", "super_missile", "bomb", "cluster" or "puff".</summary>
    public string Kind { get; set; } = "";

    /// <summary>How long it burns, in updates of the game, sixty a second.</summary>
    public double Updates { get; set; }
}
