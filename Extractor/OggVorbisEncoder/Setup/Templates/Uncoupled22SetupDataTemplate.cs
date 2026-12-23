using OggVorbisEncoder.Setup.Templates.Psyche;
using OggVorbisEncoder.Setup.Templates.Residue;

namespace OggVorbisEncoder.Setup.Templates;

/// <summary>
///     The setup of any number of channels, each by itself, at 19 to 26 kilohertz, at three steps of quality. Two channels go
///     by the coupled one (<see cref="Stereo22SetupDataTemplate"/>), which is asked first.
/// </summary>
class Uncoupled22SetupDataTemplate : ISetupTemplate
{
    /// <inheritdoc/>
    public int Mappings => SampleRateMapping.Length - 1;

    /// <inheritdoc/>
    public double[] SampleRateMapping => Psy22.RateMap_Uncoupled;

    /// <inheritdoc/>
    public double[] QualityMapping => Psy16.QualityMapping;

    /// <inheritdoc/>
    public int CouplingRestriction => -1;

    /// <inheritdoc/>
    public int SampleRateMinRestriction => 19000;

    /// <inheritdoc/>
    public int SampleRateMaxRestriction => 26000;

    /// <inheritdoc/>
    public int[] BlockSizeShort => Psy16.BlocksizeShort;

    /// <inheritdoc/>
    public int[] BlockSizeLong => Psy16.BlocksizeLong;

    /// <inheritdoc/>
    public Att3[] PsyToneMasterAtt => Psy16.VpToneMasterAtt;

    /// <inheritdoc/>
    public int[] PsyTone0Decibel => Psy.ToneZeroDecibel;

    /// <inheritdoc/>
    public int[] PsyToneDecibelSuppress => Psy.ToneSuppress;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjImpulse => Psy16.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjLong => Psy16.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjOther => Psy16.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public NoiseGuard[] PsyNoiseGuards => Psy16.NoiseGuards;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasImpulse => Psy16.NoiseBiasImpulse;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasPadding => Psy16.NoiseBiasShort;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasTrans => Psy16.NoiseBiasShort;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasLong => Psy16.NoiseBias;

    /// <inheritdoc/>
    public int[] PsyNoiseDecibelSuppress => Psy.NoiseSuppress;

    /// <inheritdoc/>
    public CompandBlock[] PsyNoiseCompand => Psy8.Compand;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandShortMapping => Psy16.CompandMapping;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandLongMapping => Psy16.CompandMapping;

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalStart => new int[][] { Psy16.NoiseStart, Psy16.NoiseStart };

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalPartition => new int[][] { Psy16.NoisePart, Psy16.NoisePart };

    /// <inheritdoc/>
    public double[] PsyNoiseNormalThreshold => Psy16.NoiseThresh;

    /// <inheritdoc/>
    public int[] PsyAthFloat => Psy16.AthFloater;

    /// <inheritdoc/>
    public int[] PsyAthAbs => Psy16.AthAbs;

    /// <inheritdoc/>
    public double[] PsyLowPass => Psy22.Lowpass;

    /// <inheritdoc/>
    public PsyGlobal[] GlobalParams => Psy44.Global;

    /// <inheritdoc/>
    public double[] GlobalMapping => Psy16.GlobalMapping;

    /// <inheritdoc/>
    public AdjStereo[] StereoModes => Psy16.StereoModes;

    /// <inheritdoc/>
    public IStaticCodeBook[][] FloorBooks => SharedFloors.FloorBooks;

    /// <inheritdoc/>
    public Floor[] FloorParams => SharedFloors.Floor;

    /// <inheritdoc/>
    public int[][] FloorMappings => Psy16.FloorMapping;

    /// <inheritdoc/>
    public IMappingTemplate[] Maps => Residue16.MapRes_Uncoupled;
}
