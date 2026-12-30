namespace Rebirth.Values.Game;

/// <summary>The flare's glow at one stage, its sizes in game pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthFlareStageData
{
    /// <summary>The radius of the ball at its middle.</summary>
    public double Core { get; set; }

    /// <summary>The radius of the shell about the ball; none where it has no shell.</summary>
    public double Shell { get; set; }

    /// <summary>How far its longest spikes reach; none where it has no spikes.</summary>
    public double Straight { get; set; }

    /// <summary>How far its shorter spikes reach; none where all its spikes are of one length and half as many.</summary>
    public double Slanted { get; set; }

    /// <summary>How far across its soft glow is.</summary>
    public double Halo { get; set; }

    /// <summary>How strong its light is.</summary>
    public double Light { get; set; }

    /// <summary>The colour of the ball at its middle: "beam" for the beam's colour, "light" for the beam's lighter colour, "white" for white.</summary>
    public string Centre { get; set; } = "";

    /// <summary>The colour of its shell, said as the colour of the ball at its middle is.</summary>
    public string ShellColour { get; set; } = "";
}
