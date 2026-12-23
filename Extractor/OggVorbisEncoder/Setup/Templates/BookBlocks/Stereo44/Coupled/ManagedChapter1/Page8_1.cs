namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter1;

/// <summary>
///     Would write the second of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.1 to 0.2 with the bit rate managed, which this encoder does not do. An entry is two values from -102 to 102,
///     17 apart; all 169 have a codeword.
/// </summary>
public class Page8_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 7, 7, 9, 9,10,11,12,12, 6, 5, 5,
         7, 7, 8, 7,10,10,11,11,12,12, 6, 5, 5, 7, 7, 8,
         8,10,10,11,11,12,12,16, 7, 7, 8, 8, 9, 9,11,11,
        12,12,13,13,17, 7, 7, 8, 7, 9, 9,11,10,12,12,13,
        13,19,11,10, 8, 8,10,10,11,11,12,12,13,13,19,11,
        11, 9, 7,11,10,11,11,12,12,13,12,19,19,19,10,10,
        10,10,11,12,12,12,13,14,18,19,19,11, 9,11, 9,13,
        12,12,12,13,13,19,20,19,13,15,11,11,12,12,13,13,
        14,13,18,19,20,15,13,12,10,13,10,13,13,13,14,20,
        20,20,20,20,13,14,12,12,13,12,13,13,20,20,20,20,
        20,13,12,12,12,14,12,14,13,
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
