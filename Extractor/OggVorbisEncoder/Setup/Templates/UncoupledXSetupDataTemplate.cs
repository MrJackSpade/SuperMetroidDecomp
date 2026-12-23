using OggVorbisEncoder.Setup.Templates.Psyche;
using OggVorbisEncoder.Setup.Templates.Residue;

namespace OggVorbisEncoder.Setup.Templates;

/// <summary>
///     The setup of any number of channels, each by itself, at 50 to 200 kilohertz, at eleven steps of quality. Two channels
///     go by the coupled one (<see cref="StereoXSetupDataTemplate"/>), which is asked first.
/// </summary>
public class UncoupledXSetupDataTemplate : ISetupTemplate
{
    /// <inheritdoc/>
    public int Mappings => SampleRateMapping.Length - 1;

    /// <inheritdoc/>
    public double[] SampleRateMapping => PsyX.RateMap;

    /// <inheritdoc/>
    public double[] QualityMapping => Psy44.QualityMapping;

    /// <inheritdoc/>
    public int CouplingRestriction => -1;

    /// <inheritdoc/>
    public int SampleRateMinRestriction => 50000;

    /// <inheritdoc/>
    public int SampleRateMaxRestriction => 200000;

    /// <inheritdoc/>
    public int[] BlockSizeShort => Psy44.BlockSizeShort;

    /// <inheritdoc/>
    public int[] BlockSizeLong => Psy44.BlockSizeLong;

    /// <inheritdoc/>
    public Att3[] PsyToneMasterAtt => Psy44.ToneMasterAtt;

    /// <inheritdoc/>
    public int[] PsyTone0Decibel => Psy.ToneZeroDecibel;

    /// <inheritdoc/>
    public int[] PsyToneDecibelSuppress => Psy.ToneSuppress;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjImpulse => Psy44.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjLong => Psy44.VpToneMaskAdjLongBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjOther => Psy44.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public NoiseGuard[] PsyNoiseGuards => Psy44.NoiseGuards;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasImpulse => Psy.NoiseBiasImpulse;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasPadding => Psy.NoiseBiasPadding;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasTrans => Psy.NoiseBiasTransition;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasLong => Psy.NoiseBiasLongBlock;

    /// <inheritdoc/>
    public int[] PsyNoiseDecibelSuppress => Psy.NoiseSuppress;

    /// <inheritdoc/>
    public CompandBlock[] PsyNoiseCompand => Psy44.Compand;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandShortMapping => Psy.CompandShortMapping;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandLongMapping => Psy.CompandLongMapping;

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalStart => new int[][] { Psy44.NoiseStartShort, Psy44.NoiseStartLong };

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalPartition => new int[][] { Psy44.NoisePartShort, Psy44.NoisePartLong };

    /// <inheritdoc/>
    public double[] PsyNoiseNormalThreshold => Psy44.NoiseThresh;

    /// <inheritdoc/>
    public int[] PsyAthFloat => Psy.AthFloater;

    /// <inheritdoc/>
    public int[] PsyAthAbs => Psy.AthAbs;

    /// <inheritdoc/>
    public double[] PsyLowPass => Psy44.Lowpass;

    /// <inheritdoc/>
    public PsyGlobal[] GlobalParams => Psy44.Global;

    /// <inheritdoc/>
    public double[] GlobalMapping => Psy44.GlobalMapping;

    /// <inheritdoc/>
    public AdjStereo[] StereoModes => null;

    /// <inheritdoc/>
    public IStaticCodeBook[][] FloorBooks => SharedFloors.FloorBooks;

    /// <inheritdoc/>
    public Floor[] FloorParams => SharedFloors.Floor;

    /// <inheritdoc/>
    public int[][] FloorMappings => Psy44.FloorMapping;

    /// <inheritdoc/>
    public IMappingTemplate[] Maps => Residue44.MapRes_Uncoupled;
}
