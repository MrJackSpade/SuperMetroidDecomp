namespace Rebirth.Values.Game;

/// <summary>The space pirates' eye beams, drawn in depth.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthEyeBeamData
{
    /// <summary>How strong a dim beam is (<see cref="InDepthFormData.Dim"/>), a full one being 1.</summary>
    public double DimStrength { get; set; }

    /// <summary>How many times half its picture's width the knot of a beam's flare (<see cref="InDepthFormData.Flare"/>) is across.</summary>
    public double FlareWidth { get; set; }
}
