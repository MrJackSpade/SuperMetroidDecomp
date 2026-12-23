namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter1;

/// <summary>
///     Would write the first of two stages of class 7 for coupled channels at 26 to 200 kilohertz, at quality 0.1 to 0.2 with
///     the bit rate managed, which this encoder does not do. An entry is two values from -30 to 30, 5 apart; 143 of the 169
///     have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 7, 7, 7, 7, 8, 8, 9, 9, 7, 5, 5,
         7, 7, 8, 8, 8, 8, 9, 9,10,10, 7, 5, 6, 7, 7, 8,
         8, 8, 8, 9, 9,11,10, 0, 8, 8, 8, 8, 9, 9, 9, 9,
        10,10,11,11, 0, 8, 8, 8, 8, 9, 9, 9, 9,10,10,11,
        11, 0,12,12, 9, 9,10,10,10,10,11,11,11,11, 0,13,
        13, 9, 9, 9, 9,10,10,11,11,12,12, 0, 0, 0, 9,10,
         9,10,11,11,12,11,13,12, 0, 0, 0,10,10, 9, 9,11,
        11,12,12,13,12, 0, 0, 0,13,13,10,10,11,11,12,12,
        13,13, 0, 0, 0,14,14,10,10,11,11,12,12,13,13, 0,
         0, 0, 0, 0,11,12,11,11,12,13,14,13, 0, 0, 0, 0,
         0,12,12,11,11,13,12,14,13,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -30, as a packed float.</summary>
    public int QuantMin { get; } = -526516224;

    /// <summary>The step between values, 5, as a packed float.</summary>
    public int QuantDelta { get; } = 1616117760;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        6,
        5,
        7,
        4,
        8,
        3,
        9,
        2,
        10,
        1,
        11,
        0,
        12,
    };
}
