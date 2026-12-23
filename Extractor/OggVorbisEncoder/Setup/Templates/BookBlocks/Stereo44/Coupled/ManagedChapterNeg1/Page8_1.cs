namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

/// <summary>
///     Would write the second of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at
///     quality -0.1 to 0 with the bit rate managed, which this encoder does not do. An entry is two values from -102 to 102,
///     17 apart; all 169 have a codeword.
/// </summary>
public class Page8_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 8, 8, 9, 9,10,11,11,11, 6, 5, 5,
         7, 7, 8, 8,10,10,10,11,11,11, 6, 5, 5, 7, 7, 8,
         8,10,10,11,12,12,12,14, 7, 7, 7, 8, 9, 9,11,11,
        11,12,11,12,17, 7, 7, 8, 7, 9, 9,11,11,12,12,12,
        12,14,11,11, 8, 8,10,10,11,12,12,13,11,12,14,11,
        11, 8, 8,10,10,11,12,12,13,13,12,14,15,14,10,10,
        10,10,11,12,12,12,12,11,14,13,16,10,10,10, 9,12,
        11,12,12,13,14,14,15,14,14,13,10,10,11,11,12,11,
        13,11,14,12,15,13,14,11,10,12,10,12,12,13,13,13,
        13,14,15,15,12,12,11,11,12,11,13,12,14,14,14,14,
        17,12,12,11,10,13,11,13,13,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -102, as a packed float.</summary>
    public int QuantMin { get; } = -522616832;

    /// <summary>The step between values, 17, as a packed float.</summary>
    public int QuantDelta { get; } = 1620115456;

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
