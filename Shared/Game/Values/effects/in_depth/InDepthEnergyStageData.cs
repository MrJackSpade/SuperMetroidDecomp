namespace Rebirth.Values.Game;

/// <summary>What the energy an enemy leaves is at one stage of its pulsing.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthEnergyStageData
{
    /// <summary>The radius of the ball at its heart, as a share of half its picture's width.</summary>
    public double Core { get; set; }

    /// <summary>The radius of the shell about its heart, as a share of half its picture's width.</summary>
    public double Shell { get; set; }

    /// <summary>How far across the ring of light it throws off is, as a share of its picture's width; 0 for none.</summary>
    public double Ring { get; set; }

    /// <summary>How strong it shows, the brightest stage being 1.</summary>
    public double Strength { get; set; }
}
