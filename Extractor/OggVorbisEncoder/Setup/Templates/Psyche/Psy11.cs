namespace OggVorbisEncoder.Setup.Templates.Psyche;

/// <summary>
///     How a setup at 9 to 15 kilohertz judges what is heard, where it differs from <see cref="Psy8"/>, in two steps of
///     quality: a table of three values has one for each place of <see cref="QualityMapping"/>. All blocks are of one size.
/// </summary>
internal class Psy11
{
    /// <summary>The frequency, in kilohertz, past which nothing is written, at each quality; at 1 it is past every line there is.</summary>
    internal static readonly double[] Lowpass = { 4.5, 5.5, 30.0 };

    /// <summary>How much tones mask at each quality.</summary>
    internal static readonly Att3[] ToneMasterAtt ={
        new Att3(new int[]{ 30,  25,  12},  0,   0),
        new Att3(new int[]{ 30,  25,  12},  0,   0),
        new Att3(new int[]{ 20,   0, -14},  0,   0)
    };

    /// <summary>
    ///     How the tones' masking curves are changed by the band at each quality. The last three bands, from 8 kilohertz up,
    ///     are past what these sample rates hold, and have 99.
    /// </summary>
    internal static readonly AdjBlock[] VpToneMaskAdjOtherBlock ={
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10, 0, 0, 0, 0,10, 2, 0,99,99,99 }),
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10, 0, 0, 0, 0, 5, 0, 0,99,99,99 }),
        new AdjBlock(new int[]{-20,-20,-20,-20,-20,-16,-10, 0, 0, 0, 0, 0, 0, 0,99,99,99 })
    };

    /// <summary>
    ///     How the noise's mask is changed by the band at each quality, whether the sound jumps in the block or not. The last
    ///     three bands have 99, as they are past what these sample rates hold.
    /// </summary>
    internal static readonly Noise3[] NoiseBias =
    {
        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4, 10, 10, 12, 12, 12, 99, 99, 99},
            new int[]{-15,-15,-15,-15,-10,-10, -5,  0,  0,  4,  4,  5,  5, 10, 99, 99, 99},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, 99, 99, 99}
        }),

        new Noise3(new int[][]{
            new int[]{-10,-10,-10,-10, -5, -5, -5,  0,  4, 10, 10, 12, 12, 12, 99, 99, 99},
            new int[]{-15,-15,-15,-15,-10,-10, -5, -5, -5,  0,  0,  0,  0,  0, 99, 99, 99},
            new int[]{-30,-30,-30,-30,-30,-24,-20,-14,-10, -6, -8, -8, -6, -6, 99, 99, 99},
        }),

        new Noise3(new int[][]{
            new int[]{-15,-15,-15,-15,-15,-12,-10, -8,  0,  2,  4,  4,  5,  5, 99, 99, 99},
            new int[]{-30,-30,-30,-30,-26,-22,-20,-14,-12,-12,-10,-10,-10,-10, 99, 99, 99},
            new int[]{-30,-30,-30,-30,-26,-26,-26,-26,-26,-26,-26,-26,-26,-24, 99, 99, 99},
        })
    };

    /// <summary>How much must have been lost, of a line's least height, for a line to be raised to it, in each step of quality; the third is not read.</summary>
    internal static readonly double[] NoiseThresh = { .3, .5, .5 };

    /// <summary>How many samples every block has, in both steps of quality.</summary>
    internal static readonly int[] BlockSize = { 512, 512 };

    /// <summary>Which of <see cref="SharedFloors.Floor"/> a block has in each step of quality: always that of 256 lines and 4 posts for low bit rates.</summary>
    internal static readonly int[] FloorMappingA = { 6, 6 };

    /// <summary>The floors of the one size of block there is.</summary>
    internal static readonly int[][] FloorMapping = { FloorMappingA };

    /// <summary>About how many bits a second each of two coupled channels takes at each quality.</summary>
    internal static readonly double[] RateMap_Coupled = { 8000.0, 13000.0, 44000.0 };

    /// <summary>About how many bits a second a channel by itself takes at each quality.</summary>
    internal static readonly double[] RateMap_Uncoupled = { 12000.0, 20000.0, 50000.0 };

    /// <summary>The qualities the tables' values are for: where each of the two steps begins, and where the last ends.</summary>
    internal static readonly double[] QualityMapping = { -0.1, 0.0, 1.0 };
}
