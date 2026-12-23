namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>
///     How a setup under 9 kilohertz judges what is heard, in two steps of quality; that for 9 to 15 kilohertz shares much of
///     it. A table of three values has one for each place of <see cref="QualityMapping"/>, and one of two a value for each
///     step between them. All blocks are of one size.
/// </summary>
class Psy8
{
    /// <summary>How much tones mask at each quality, less the higher it is.</summary>
    internal static readonly Att3[] ToneMasterAtt ={
        new Att3(new int[]{ 32,  25,  12},  0,   0),
        new Att3(new int[]{ 30,  25,  12},  0,   0),
        new Att3(new int[]{ 20,   0, -14},  0,   0)
    };

    /// <summary>
    ///     How the tones' masking curves are changed by the band at each quality. The last three bands, from 8 kilohertz up,
    ///     are past what these sample rates hold, and have 99.
    /// </summary>
    internal static readonly AdjBlock[] VpToneMaskAdjOtherBlock ={
        new AdjBlock(new int[]{-15,-15,-15,-15,-10,-10, -6, 0, 0, 0, 0,10, 0, 0,99,99,99}),
        new AdjBlock(new int[]{-15,-15,-15,-15,-10,-10, -6, 0, 0, 0, 0,10, 0, 0,99,99,99}),
        new AdjBlock(new int[]{-15,-15,-15,-15,-10,-10, -6, 0, 0, 0, 0, 0, 0, 0,99,99,99})
    };

    /// <summary>
    ///     How the noise's mask is changed by the band at each quality, whether the sound jumps in the block or not. The last
    ///     three bands have 99, as they are past what these sample rates hold.
    /// </summary>
    internal static readonly Noise3[] NoiseBias ={
        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4,  8,  8,  8, 10, 10, 99, 99, 99},
            new int []{-10,-10,-10,-10, -5, -5, -5,  0,  0,  4,  4,  4,  4,  4, 99, 99, 99},
            new int []{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, 99, 99, 99}}),

        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4,  8,  8,  8, 10, 10, 99, 99, 99},
            new int []{-10,-10,-10,-10,-10,-10, -5, -5, -5,  0,  0,  0,  0,  0, 99, 99, 99},
            new int []{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, 99, 99, 99}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8,  0,  2,  4,  4,  5,  5, 99, 99, 99},
            new int []{-30,-30,-30,-30,-26,-22,-20,-14,-12,-12,-10,-10,-10,-10, 99, 99, 99},
            new int []{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24, 99, 99, 99}}),
    };

    /// <summary>
    ///     How two channels are coupled at each quality, up to 15 kilohertz: the point limit is always 1 kilohertz, and the
    ///     end of the coupling, 99, is past any line there is.
    /// </summary>
    internal static readonly AdjStereo[] StereoModes ={
        new AdjStereo(
            new int[]{  4,  4,  4,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  6,  5,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),

        new AdjStereo(
            new int[]{  4,  4,  4,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  6,  5,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),

        new AdjStereo(
            new int[]{  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99})
    };

    /// <summary>
    ///     How many lines about each the noise is measured over, up to 15 kilohertz: for a block where the sound jumps, and
    ///     for any other. There are no more, as there are no long blocks.
    /// </summary>
    internal static readonly NoiseGuard[] NoiseGuards ={
        new NoiseGuard(10,10,-1),
        new NoiseGuard(10,10,-1),
    };

    /// <summary>
    ///     The tables of how noise masks by its spread, a value for each decibel from 0 to 39, for every setup up to 26
    ///     kilohertz: the first for the lowest quality, and the second for the higher ones.
    /// </summary>
    internal static readonly CompandBlock[] Compand ={
        new CompandBlock(new int[]{
            0, 1, 2, 3, 4, 5, 6,  7,     /* 7dB */
            8, 8, 9, 9,10,10,11, 11,     /* 15dB */
            12,12,13,13,14,14,15, 15,     /* 23dB */
            16,16,17,17,17,18,18, 19,     /* 31dB */
            19,19,20,21,22,23,24, 25,     /* 39dB */
        }),

        new CompandBlock(new int[]{
            0, 1, 2, 3, 4, 5, 6,  6,     /* 7dB */
            7, 7, 6, 6, 5, 5, 4,  4,     /* 15dB */
            3, 3, 3, 4, 5, 6, 7,  8,     /* 23dB */
            9,10,11,12,13,14,15, 16,     /* 31dB */
            17,18,19,20,21,22,23, 24,     /* 39dB */
        })
    };

    /// <summary>The frequency, in kilohertz, past which nothing is written, at each quality.</summary>
    internal static readonly double[] Lowpass = { 3.0, 4.0, 4.0 };

    /// <summary>The line from which up lost noise is made up for, in both steps of quality up to 15 kilohertz.</summary>
    internal static readonly int[] NoiseStart = { 64, 64 };

    /// <summary>How many lines at a time lost noise is made up for, in both steps of quality up to 15 kilohertz.</summary>
    internal static readonly int[] NoisePart = { 8, 8 };

    /// <summary>How far under the block's loudest the threshold of hearing is put, in decibels, at each quality up to 15 kilohertz.</summary>
    internal static readonly int[] AthFloater = { -100, -100, -105 };

    /// <summary>The least the threshold of hearing's place may sink to in a quiet block, in decibels, at each quality up to 15 kilohertz.</summary>
    internal static readonly int[] AthAbs = { -130, -130, -140 };

    /// <summary>How many samples every block has, in both steps of quality.</summary>
    internal static readonly int[] BlockSize = { 512, 512 };

    /// <summary>Which of <see cref="SharedFloors.Floor"/> a block has in each step of quality: always that of 256 lines and 4 posts for low bit rates.</summary>
    internal static readonly int[] FloorMappingA = { 6, 6 };

    /// <summary>The floors of the one size of block there is.</summary>
    internal static readonly int[][] FloorMapping = { FloorMappingA };

    /// <summary>About how many bits a second each of two coupled channels takes at each quality, at 8 to 9 kilohertz.</summary>
    internal static readonly double[] RateMap_Coupled = { 6000.0, 9000.0, 32000.0 };

    /// <summary>About how many bits a second a channel by itself takes at each quality, at 8 to 9 kilohertz.</summary>
    internal static readonly double[] RateMap_Uncoupled = { 8000.0, 14000.0, 42000.0 };

    /// <summary>The qualities the tables' values are for: where each of the two steps begins, and where the last ends.</summary>
    internal static readonly double[] QualityMapping = { -0.1, 0.0, 1.0 };

    /// <summary>Which table of <see cref="Compand"/> each quality goes by, up to 15 kilohertz; between two, both are mixed.</summary>
    internal static readonly double[] CompandMapping = { 0.0, 1.0, 1.0 };

    /// <summary>Which of the settings all kinds of block share, <see cref="Psy44.Global"/>, each quality goes by, up to 15 kilohertz.</summary>
    internal static readonly double[] GlobalMapping = { 1.0, 2.0, 3.0 };
}
