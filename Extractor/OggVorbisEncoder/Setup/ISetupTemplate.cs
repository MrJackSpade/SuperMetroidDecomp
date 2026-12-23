namespace OggVorbisEncoder.Setup;

/// <summary>
///     What a stream's setup is made from, for streams of some sample rates and channels: tables with a value for each step
///     of quality, a quality between two steps taking a value between theirs where the values can be mixed.
/// </summary>
public interface ISetupTemplate
{
    /// <summary>How many steps of quality there are, each from one place of <see cref="QualityMapping"/> to the next.</summary>
    int Mappings { get; }

    /// <summary>
    ///     About how many bits a second a channel takes where each step begins, and where the last ends, by which the stream's
    ///     nominal bit rate is told; -1 for not known, and null for a template that does not say.
    /// </summary>
    double[] SampleRateMapping { get; }

    /// <summary>The quality each step begins at, on Vorbis's scale to 1, and the one the last step ends at.</summary>
    double[] QualityMapping { get; }

    /// <summary>How many channels a stream must have for the template to be used; -1 for any number.</summary>
    int CouplingRestriction { get; }

    /// <summary>The lowest sample rate the template is used for, in hertz.</summary>
    int SampleRateMinRestriction { get; }

    /// <summary>The highest sample rate the template is used for, in hertz, itself among them.</summary>
    int SampleRateMaxRestriction { get; }

    /// <summary>How many samples a short block has, at each step.</summary>
    int[] BlockSizeShort { get; }

    /// <summary>How many samples a long block has, at each step; the same as a short one's where all blocks are of one size.</summary>
    int[] BlockSizeLong { get; }

    /// <summary>How much tones mask, at each step.</summary>
    Att3[] PsyToneMasterAtt { get; }

    /// <summary>The level, in decibels, the block's loudest is taken to be played at, by which a tone's masking curve is chosen, at each step.</summary>
    int[] PsyTone0Decibel { get; }

    /// <summary>The most a tone's mask may reach, in decibels, at each step.</summary>
    int[] PsyToneDecibelSuppress { get; }

    /// <summary>How the tones' masking curves are changed by the band in a short block where the sound jumps, at each step.</summary>
    AdjBlock[] PsyToneAdjImpulse { get; }

    /// <summary>The same in a long block between long ones; null where all blocks are of one size.</summary>
    AdjBlock[] PsyToneAdjLong { get; }

    /// <summary>The same in every other block: a short one where the sound does not jump, and a long one beside a short one.</summary>
    AdjBlock[] PsyToneAdjOther { get; }

    /// <summary>
    ///     How many lines about each the noise is measured over, for each kind of block: a short one where the sound jumps,
    ///     any other short one, a long one beside a short one, and a long one between long ones.
    /// </summary>
    NoiseGuard[] PsyNoiseGuards { get; }

    /// <summary>How the noise's mask is changed by the band in a short block where the sound jumps, at each step.</summary>
    Noise3[] PsyNoiseBiasImpulse { get; }

    /// <summary>The same in any other short block.</summary>
    Noise3[] PsyNoiseBiasPadding { get; }

    /// <summary>The same in a long block beside a short one; null where all blocks are of one size.</summary>
    Noise3[] PsyNoiseBiasTrans { get; }

    /// <summary>The same in a long block between long ones; null where all blocks are of one size.</summary>
    Noise3[] PsyNoiseBiasLong { get; }

    /// <summary>The most the noise's mask may reach, in decibels, at each step.</summary>
    int[] PsyNoiseDecibelSuppress { get; }

    /// <summary>The tables of how noise masks by its spread, which the two mappings choose among.</summary>
    CompandBlock[] PsyNoiseCompand { get; }

    /// <summary>Which of <see cref="PsyNoiseCompand"/> a short block goes by, at each step; between two, both are mixed.</summary>
    double[] PsyNoiseCompandShortMapping { get; }

    /// <summary>Which of them a long block goes by, at each step; null where all blocks are of one size.</summary>
    double[] PsyNoiseCompandLongMapping { get; }

    /// <summary>The line from which up lost noise is made up for, by the size of block, short then long, and the step.</summary>
    int[][] PsyNoiseNormalStart { get; }

    /// <summary>How many lines at a time it is made up for, by the size of block, short then long, and the step.</summary>
    int[][] PsyNoiseNormalPartition { get; }

    /// <summary>How much must have been lost, of a line's least height, for a line to be raised to it, at each step.</summary>
    double[] PsyNoiseNormalThreshold { get; }

    /// <summary>How far under the block's loudest the threshold of hearing is put, in decibels, at each step.</summary>
    int[] PsyAthFloat { get; }

    /// <summary>The least that threshold's place may sink to in a quiet block, in decibels, at each step.</summary>
    int[] PsyAthAbs { get; }

    /// <summary>The frequency, in kilohertz, past which nothing is written, at each step.</summary>
    double[] PsyLowPass { get; }

    /// <summary>The settings all kinds of block share, which <see cref="GlobalMapping"/> chooses among.</summary>
    PsyGlobal[] GlobalParams { get; }

    /// <summary>Which of <see cref="GlobalParams"/> each step goes by; between two, the thresholds of a jump are mixed.</summary>
    double[] GlobalMapping { get; }

    /// <summary>How two channels are coupled, at each step; null for none.</summary>
    AdjStereo[] StereoModes { get; }

    /// <summary>The codebooks of each of <see cref="FloorParams"/>, by the numbers it gives them.</summary>
    IStaticCodeBook[][] FloorBooks { get; }

    /// <summary>The floors, which <see cref="FloorMappings"/> chooses among.</summary>
    Floor[] FloorParams { get; }

    /// <summary>Which floor each size of block has at each step, short then long; one list alone where all blocks are of one size.</summary>
    int[][] FloorMappings { get; }

    /// <summary>Each step's mappings of channels to floors and residues, with the residues.</summary>
    IMappingTemplate[] Maps { get; }
}
