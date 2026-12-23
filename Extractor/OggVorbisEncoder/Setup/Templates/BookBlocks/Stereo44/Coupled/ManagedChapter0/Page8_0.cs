namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter0;

/// <summary>
///     Would write the first of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at quality
///     0 to 0.1 with the bit rate managed, which this encoder does not do. An entry is two values from -884 to 884, 221
///     apart; all 81 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 3, 3,11,11,11,11,11,11, 3, 7, 6,11,11,11,11,
        11,11, 4, 8, 7,11,11,11,11,11,11,11,11,11,11,11,
        11,11,11,11,11,11,11,11,11,11,11,11,11,11,11,11,
        11,12,12,12,12,12,12,12,12,12,12,12,12,12,12,12,
        12,12,12,12,12,12,12,12,12,12,12,12,12,12,12,12,
        12,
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
