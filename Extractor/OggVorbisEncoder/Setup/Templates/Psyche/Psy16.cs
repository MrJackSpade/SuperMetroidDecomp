namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>
///     How a setup at 15 to 26 kilohertz judges what is heard, in three steps of quality. A table of four values has one for
///     each place of <see cref="QualityMapping"/>, and one of three a value for each step between them.
/// </summary>
class Psy16
{
    /// <summary>
    ///     How two channels are coupled at each quality: the higher it is, the less loud a line need be to be coupled without
    ///     loss. Their end of the coupling, 99 kilohertz, is past any line there is.
    /// </summary>
    internal static readonly AdjStereo[] StereoModes = {
        new AdjStereo(
            new int[]{  4,  4,  4,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  6,  5,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{  2,  2,  2,  2,  2,  2,  2,  2,  2,  2,  2,  3,  3,  4,  4},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),

        new AdjStereo(
            new int[]{  4,  4,  4,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  6,  5,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{  2,  2,  2,  2,  2,  2,  2,  2,  2,  3,  4,  4,  4,  4,  4},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),

        new AdjStereo(
            new int[]{  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new int[]{  5,  4,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3,  3},
            new float[]{  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4,  4},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),

        new AdjStereo(
            new int[]{  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0},
            new int[]{  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0},
            new float[]{  8,  8,  8,  8,  8,  8,  8,  8,  8,  8,  8,  8,  8,  8,  8},
            new float[]{ 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99, 99}),
    };

    /// <summary>How much tones mask at each quality, less the higher it is.</summary>
    internal static readonly Att3[] VpToneMasterAtt = {
        new Att3(new int[]{ 30,  25,  12},  0,   0),
        new Att3(new int[]{ 25,  22,  12},  0,   0),
        new Att3(new int[]{ 20,  12,   0},  0,   0),
        new Att3(new int[]{ 15,   0, -14},  0,   0),
    };

    /// <summary>How the tones' masking curves are changed by the band at each quality, in every kind of block at these rates.</summary>
    internal static readonly AdjBlock[] VpToneMaskAdjOtherBlock = {
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10,  0,  0, 0, 0,10, 0, 0, 0, 0, 0}),
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10,  0,  0, 0, 0,10, 0, 0, 0, 0, 0}),
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10,  0,  0, 0, 0, 0, 0, 0, 0, 0, 0}),
        new AdjBlock(new int[]{-30,-30,-30,-30,-30,-26,-20,-10, -5, 0, 0, 0, 0, 0, 0, 0, 0})
    };


    /// <summary>
    ///     How the noise's mask is changed by the band at each quality, in a short block where the sound does not jump and in
    ///     a long one beside a short one.
    /// </summary>
    internal static readonly Noise3[] NoiseBiasShort = {
        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-10,-10,-5,   4, 10, 10, 10, 10, 12, 12, 14, 20},
            new int[]{-15,-15,-15,-15,-15,-10,-10, -5,  0,  0,  4,  5,  5,  6,  8,  8, 15},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, -6, -6, -6}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-10,-10,-5,   4,  6,  6,  6,  6,  8, 10, 12, 20},
            new int[]{-15,-15,-15,-15,-15,-15,-15,-10, -5, -5, -5,  4,  5,  6,  8,  8, 15},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10,-10,-10,-10,-10,-10,-10,-10,-10}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8,  0,  2,  4,  4,  5,  5,  5,  8, 12},
            new int[]{-20,-20,-20,-20,-16,-12,-20,-14,-10,-10, -8,  0,  0,  0,  0,  2,  5},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8, -5, -5, -5, -5, -5,  0,  0,  0,  6},
            new int[]{-30,-30,-30,-30,-26,-22,-20,-14,-12,-12,-10,-10,-10,-10,-10,-10, -6},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),
    };

    /// <summary>The same in a short block where the sound jumps.</summary>
    internal static readonly Noise3[] NoiseBiasImpulse = {
        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-10,-10,-5,   4, 10, 10, 10, 10, 12, 12, 14, 20},
            new int[]{-15,-15,-15,-15,-15,-10,-10, -5,  0,  0,  4,  5,  5,  6,  8,  8, 15},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, -6, -6, -6}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-10,-10,-5,   4,  4,  4,  4,  5,  5,  6,  8, 15},
            new int[]{-15,-15,-15,-15,-15,-15,-15,-10, -5, -5, -5,  0,  0,  0,  0,  4, 10},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10,-10,-10,-10,-10,-10,-10,-10,-10}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8,  0,  0,  0,  0,  0,  0,  0,  4, 10},
            new int[]{-20,-20,-20,-20,-16,-12,-20,-14,-10,-10,-10,-10,-10,-10,-10, -7, -5},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8, -5, -5, -5, -5, -5,  0,  0,  0,  6},
            new int[]{-30,-30,-30,-30,-26,-22,-20,-18,-18,-18,-20,-20,-20,-20,-20,-20,-16},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),
    };

    /// <summary>The same in a long block between long ones.</summary>
    internal static readonly Noise3[] NoiseBias = {
        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4,  6,  8,  8, 10, 10, 10, 14, 20},
            new int[]{-10,-10,-10,-10,-10, -5, -2, -2,  0,  0,  0,  4,  5,  6,  8,  8, 15},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, -6, -6, -6}}),

        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4,  6,  6,  6,  6,  8, 10, 12, 20},
            new int[]{-15,-15,-15,-15,-15,-10, -5, -5,  0,  0,  0,  4,  5,  6,  8,  8, 15},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, -6, -6, -6}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8,  0,  2,  4,  4,  5,  5,  5,  8, 12},
            new int[]{-20,-20,-20,-20,-16,-12,-20,-10, -5, -5,  0,  0,  0,  0,  0,  2,  5},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8, -5, -5, -5, -5, -5,  0,  0,  0,  6},
            new int[]{-30,-30,-30,-30,-26,-22,-20,-14,-12,-12,-10,-10,-10,-10,-10,-10, -6},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24,-20,-20,-20}}),
    };

    /// <summary>
    ///     How many lines about each the noise is measured over, for the four kinds of block and not by quality: the first two
    ///     for short blocks, the last two for long ones.
    /// </summary>
    internal static readonly NoiseGuard[] NoiseGuards ={
            new NoiseGuard(10,10,-1),
            new NoiseGuard(10,10,-1),
            new NoiseGuard(20,20,-1),
            new NoiseGuard(20,20,-1),
    };

    /// <summary>How much must have been lost, of a line's least height, for a line to be raised to it, in each step of quality; the fourth is not read.</summary>
    internal static readonly double[] NoiseThresh = { 0.3, 0.5, 0.5, 0.5 };

    /// <summary>
    ///     The frequency, in kilohertz, past which nothing is written, at each quality, for 15 to 19 kilohertz alone. From 0.5
    ///     up it is past every line there is.
    /// </summary>
    internal static readonly double[] Lowpass = { 6.5, 8, 30.0, 99.0 };

    /// <summary>The line from which up lost noise is made up for, in each step of quality; in the last, past every line, so never.</summary>
    internal static readonly int[] NoiseStart = { 256, 256, 9999 };

    /// <summary>How many lines at a time lost noise is made up for, the same in every step of quality; the fourth is not read.</summary>
    internal static readonly int[] NoisePart = { 8, 8, 8, 8 };

    /// <summary>How far under the block's loudest the threshold of hearing is put, in decibels, at each quality.</summary>
    internal static readonly int[] AthFloater = { -100, -100, -100, -105, };

    /// <summary>The least the threshold of hearing's place may sink to in a quiet block, in decibels, at each quality.</summary>
    internal static readonly int[] AthAbs = { -130, -130, -130, -140, };

    /// <summary>How many samples a short block has in each step of quality: in the lowest, as many as a long one.</summary>
    internal static readonly int[] BlocksizeShort = { 1024, 512, 512 };

    /// <summary>How many samples a long block has in each step of quality.</summary>
    internal static readonly int[] BlocksizeLong = { 1024, 1024, 1024 };

    /// <summary>Which of <see cref="SharedFloors.Floor"/> a short block has in each step of quality: that of 512 lines, then that of 256.</summary>
    internal static readonly int[] FloorMappingA = { 9, 3, 3 };

    /// <summary>Which of <see cref="SharedFloors.Floor"/> a long block has in each step of quality: always that of 512 lines.</summary>
    internal static readonly int[] FloorMappingB = { 9, 9, 9 };

    /// <summary>The floors of each size of block, short then long.</summary>
    internal static readonly int[][] FloorMapping = { FloorMappingA, FloorMappingB };

    /// <summary>About how many bits a second each of two coupled channels takes at each quality, at 15 to 19 kilohertz.</summary>
    internal static readonly double[] RateMap_Coupled = { 12000.0, 20000.0, 44000.0, 86000.0 };

    /// <summary>About how many bits a second a channel by itself takes at each quality, at 15 to 19 kilohertz.</summary>
    internal static readonly double[] RateMap_Uncoupled = { 16000.0, 28000.0, 64000.0, 100000.0 };

    /// <summary>The qualities the tables' values are for: where each of the three steps begins, and where the last ends.</summary>
    internal static readonly double[] QualityMapping = { -0.1, 0.05, 0.5, 1.0 };

    /// <summary>Which of the tables of how noise masks by its spread, <see cref="Psy8.Compand"/>, each quality goes by; between two, both are mixed.</summary>
    internal static readonly double[] CompandMapping = { 0.0, 0.8, 1.0, 1.0 };

    /// <summary>Which of the settings all kinds of block share, <see cref="Psy44.Global"/>, each quality goes by.</summary>
    internal static readonly double[] GlobalMapping = { 1.0, 2.0, 3.0, 4.0 };
}
