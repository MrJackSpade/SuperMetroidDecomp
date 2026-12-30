namespace Rebirth.Values.Game;

/// <summary>What an eye door's spit is at one stage of its forming: a ring that tightens and fills into a ball.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthEnergyBallStageData
{
    /// <summary>How many times its own size its ring is across; 0 for none.</summary>
    public double Ring { get; set; }

    /// <summary>How strong its ring shows.</summary>
    public double RingStrength { get; set; }

    /// <summary>The radius of the ball at its heart, in pixels of the game; 0 for none.</summary>
    public double Core { get; set; }

    /// <summary>The radius of the shell about its heart, in pixels of the game; 0 for none.</summary>
    public double Shell { get; set; }

    /// <summary>How bright its light is.</summary>
    public double Light { get; set; }
}
