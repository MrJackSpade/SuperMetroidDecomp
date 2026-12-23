namespace OggVorbisEncoder.Setup;

/// <summary>What frequency a residue is written up to.</summary>
public enum ResidueLimitType
{
    /// <summary>The setup's low pass.</summary>
    LowPass = 0,

    /// <summary>The point limit of the coupling (<see cref="PsyGlobal.CouplingPerKilohertz"/>).</summary>
    PointStereo = 1,

    /// <summary>250 hertz, for a channel of low effects alone.</summary>
    LowFrequencyEffects = 2
}
