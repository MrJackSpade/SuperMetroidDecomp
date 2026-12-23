using OggVorbisEncoder.Setup.Templates.Psyche;
using OggVorbisEncoder.Setup.Templates.Residue;

namespace OggVorbisEncoder.Setup.Templates;

/// <summary>
///     The setup of any number of channels, each by itself, at 9 to 15 kilohertz, at two steps of quality and with blocks of one
///     size. Two channels go by the coupled one (<see cref="Stereo11SetupDataTemplate"/>), which is asked first.
/// </summary>
public class Uncoupled11SetupDataTemplate : ISetupTemplate
{
    /// <inheritdoc/>
    public int Mappings => SampleRateMapping.Length - 1;

    /// <inheritdoc/>
    public double[] SampleRateMapping => Psy11.RateMap_Uncoupled;

    /// <inheritdoc/>
    public double[] QualityMapping => Psy11.QualityMapping;

    /// <inheritdoc/>
    public int CouplingRestriction => -1;

    /// <inheritdoc/>
    public int SampleRateMinRestriction => 9000;

    /// <inheritdoc/>
    public int SampleRateMaxRestriction => 15000;

    /// <inheritdoc/>
    public int[] BlockSizeShort => Psy11.BlockSize;

    /// <inheritdoc/>
    public int[] BlockSizeLong => Psy11.BlockSize;

    /// <inheritdoc/>
    public Att3[] PsyToneMasterAtt => Psy11.ToneMasterAtt;

    /// <inheritdoc/>
    public int[] PsyTone0Decibel => Psy.ToneZeroDecibel;

    /// <inheritdoc/>
    public int[] PsyToneDecibelSuppress => Psy.ToneSuppress;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjImpulse => Psy11.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjLong => null;

    /// <inheritdoc/>
    public AdjBlock[] PsyToneAdjOther => Psy11.VpToneMaskAdjOtherBlock;

    /// <inheritdoc/>
    public NoiseGuard[] PsyNoiseGuards => Psy8.NoiseGuards;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasImpulse => Psy11.NoiseBias;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasPadding => Psy11.NoiseBias;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasTrans => null;

    /// <inheritdoc/>
    public Noise3[] PsyNoiseBiasLong => null;

    /// <inheritdoc/>
    public int[] PsyNoiseDecibelSuppress => Psy.NoiseSuppress;

    /// <inheritdoc/>
    public CompandBlock[] PsyNoiseCompand => Psy8.Compand;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandShortMapping => Psy8.CompandMapping;

    /// <inheritdoc/>
    public double[] PsyNoiseCompandLongMapping => null;

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalStart => new int[][] { Psy8.NoiseStart, Psy8.NoiseStart };

    /// <inheritdoc/>
    public int[][] PsyNoiseNormalPartition => new int[][] { Psy8.NoisePart, Psy8.NoisePart };

    /// <inheritdoc/>
    public double[] PsyNoiseNormalThreshold => Psy11.NoiseThresh;

    /// <inheritdoc/>
    public int[] PsyAthFloat => Psy8.AthFloater;

    /// <inheritdoc/>
    public int[] PsyAthAbs => Psy8.AthAbs;

    /// <inheritdoc/>
    public double[] PsyLowPass => Psy11.Lowpass;

    /// <inheritdoc/>
    public PsyGlobal[] GlobalParams => Psy44.Global;

    /// <inheritdoc/>
    public double[] GlobalMapping => Psy8.GlobalMapping;

    /// <inheritdoc/>
    public AdjStereo[] StereoModes => Psy8.StereoModes;

    /// <inheritdoc/>
    public IStaticCodeBook[][] FloorBooks => SharedFloors.FloorBooks;

    /// <inheritdoc/>
    public Floor[] FloorParams => SharedFloors.Floor;

    /// <inheritdoc/>
    public int[][] FloorMappings => Psy11.FloorMapping;

    /// <inheritdoc/>
    public IMappingTemplate[] Maps => Residue8.MapRes_Uncoupled;
}
