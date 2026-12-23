namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

/// <summary>
///     Would write the first of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at quality
///     -0.1 to 0 with the bit rate managed, which this encoder does not do. An entry is two values from -884 to 884, 221
///     apart; all 81 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4,12,11,13,13,14,14, 4, 7, 7,11,13,14,14,
        14,14, 3, 8, 3,14,14,14,14,14,14,14,10,12,14,14,
        14,14,14,14,14,14, 5,14, 8,14,14,14,14,14,12,14,
        13,14,14,14,14,14,14,14,13,14,10,14,14,14,14,14,
        14,14,14,14,14,14,14,14,14,14,14,14,14,14,14,14,
        14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -884, as a packed float.</summary>
    public int QuantMin { get; } = -516186112;

    /// <summary>The step between values, 221, as a packed float.</summary>
    public int QuantDelta { get; } = 1627103232;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        4,
        3,
        5,
        2,
        6,
        1,
        7,
        0,
        8,
    };
}
