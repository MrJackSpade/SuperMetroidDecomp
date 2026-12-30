namespace Rebirth.Values.Game;

/// <summary>What enemies spit, and the energy they leave, drawn in depth in flight: what each is at each of its stages, by the stage's name (<see cref="InDepthFormData.Stage"/>).</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthSpitsData
{
    /// <summary>What an eye door's spit is at each stage.</summary>
    public Dictionary<string, InDepthEnergyBallStageData> EnergyBallStages { get; set; } = [];

    /// <summary>How hot a piece of the beam from Mother Brain's hand is at each stage.</summary>
    public Dictionary<string, InDepthHandFireStageData> HandFireStages { get; set; } = [];

    /// <summary>What the energy an enemy leaves is at each stage.</summary>
    public Dictionary<string, InDepthEnergyStageData> EnergyStages { get; set; } = [];
}
