using OggVorbisEncoder.Setup.Templates.Psyche;
using OggVorbisEncoder.Setup.Templates.Residue;

namespace OggVorbisEncoder.Setup.Templates;

/// <summary>
///     The setup of any number of channels, each by itself, at 40 to 50 kilohertz, at eleven steps of quality. Two channels
///     go by the coupled one (<see cref="Stereo44SetupDataTemplate"/>), which is asked first.
/// </summary>
class Uncoupled44SetupDataTemplate : ISetupTemplate
{
    /// <inheritdoc/>
    public int Mappings => SampleRateMapping.Length - 1;

    /// <inheritdoc/>
    public double[] SampleRateMapping { get; } = Psy44.RateMap_Uncoupled;

    /// <inheritdoc/>
    public double[] QualityMapping { get; } = Psy44.QualityMapping;

    /// <inheritdoc/>
    public int CouplingRestriction { get; } = -1;

    /// <inheritdoc/>
    public int SampleRateMinRestriction { get; } = 40000;

    /// <inheritdoc/>
    public int SampleRateMaxRestriction { get; } = 50000;

    /// <inheritdoc/>
    public int[] BlockSizeShort { get; } = Psy44.BlockSizeShort;

    /// <inheritdoc/>
    public int[] BlockSizeLong { get; } = Psy44.BlockSizeLong;

    /// <inheritdoc/>
    public Att3[] PsyToneMasterAtt { get; } = Psy44.ToneMasterAtt;

    /// <inheritdoc/>
    public int[] PsyTone0Decibel { get; } = Psy.ToneZeroDecibel;

    /// <inheritdoc/>
    public int[] PsyToneDecibelSuppress { get; } = Psy.ToneSuppress;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjImpulse { get; } = Psy44.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjLong { get; } = Psy44.VpToneMaskAdjLongBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjOther { get; } = Psy44.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public NoiseGuard[] PsyNoiseGuards { get; } = Psy44.NoiseGuards;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasImpulse { get; } = Psy.NoiseBiasImpulse;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasPadding { get; } = Psy.NoiseBiasPadding;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasTrans { get; } = Psy.NoiseBiasTransition;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasLong { get; } = Psy.NoiseBiasLongBlock;

    /// <inheritdoc/>
    public int[] PsyNoiseDecibelSuppress { get; } = Psy.NoiseSuppress;

    /// <inheritdoc/>
    public CompandBlock[] PsyNoiseCompand { get; } = Psy44.Compand;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandShortMapping { get; } = Psy.CompandShortMapping;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandLongMapping { get; } = Psy.CompandLongMapping;

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalStart { get; } = { Psy44.NoiseStartShort, Psy44.NoiseStartLong };

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalPartition { get; } = { Psy44.NoisePartShort, Psy44.NoisePartLong };

    /// <inheritdoc/>
    public double[] PsyNoiseNormalThreshold { get; } = Psy44.NoiseThresh;

    /// <inheritdoc/>
    public int[] PsyAthFloat { get; } = Psy.AthFloater;

    /// <inheritdoc/>
    public int[] PsyAthAbs { get; } = Psy.AthAbs;

    /// <inheritdoc/>
    public double[] PsyLowPass { get; } = Psy44.Lowpass;

    /// <inheritdoc/>
    public PsyGlobal[] GlobalParams { get; } = Psy44.Global;

    /// <inheritdoc/>
    public double[] GlobalMapping { get; } = Psy44.GlobalMapping;

    /// <inheritdoc/>
    public AdjStereo[] StereoModes { get; } = Psy44.StereoModes;

    /// <inheritdoc/>
    public IStaticCodeBook[][] FloorBooks { get; } = SharedFloors.FloorBooks;

    /// <inheritdoc/>
    public Floor[] FloorParams { get; } = SharedFloors.Floor;

    /// <inheritdoc/>
    public int[][] FloorMappings { get; } = Psy44.FloorMapping;

    /// <inheritdoc/>
    public IMappingTemplate[] Maps { get; } = Residue44.MapRes_Uncoupled;
}
