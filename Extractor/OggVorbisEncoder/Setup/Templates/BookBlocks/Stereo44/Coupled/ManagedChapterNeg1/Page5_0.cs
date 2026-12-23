namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

/// <summary>
///     Would write the third stage of class 5 for coupled channels at 26 to 200 kilohertz, at quality -0.1 to 0 with the bit
///     rate managed, which this encoder does not do. An entry is two values from -8 to 8; 217 of the 289 have a codeword.
/// </summary>
public class Page5_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 8, 8, 9, 9, 8, 8, 9, 9,10,10,11,
        11, 0, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9,10,10,11,11,
        12,12, 0, 6, 5, 7, 7, 8, 8, 9, 9, 9, 9,10,10,11,
        11,12,12, 0, 7, 7, 7, 7, 8, 8, 9, 9, 9, 9,10,10,
        11,11,12,12, 0, 0, 0, 7, 7, 8, 8, 9, 9,10,10,11,
        11,11,11,12,12, 0, 0, 0, 8, 8, 9, 9,10,10,10,10,
        11,11,12,12,12,12, 0, 0, 0, 8, 8, 9, 9,10,10,10,
        10,11,11,12,12,12,12, 0, 0, 0, 9, 9, 9, 9,10,10,
        10,10,11,11,12,12,13,13, 0, 0, 0, 0, 0, 9, 9,10,
        10,10,10,11,11,12,12,13,13, 0, 0, 0, 0, 0, 9, 9,
        10,10,11,11,12,12,13,13,13,13, 0, 0, 0, 0, 0, 9,
         9,10,10,11,11,12,12,12,13,13,13, 0, 0, 0, 0, 0,
        10,10,11,11,11,11,12,12,13,13,14,14, 0, 0, 0, 0,
         0, 0, 0,11,11,11,11,12,12,13,13,14,14, 0, 0, 0,
         0, 0, 0, 0,11,11,12,12,13,13,13,13,14,14, 0, 0,
         0, 0, 0, 0, 0,11,11,12,12,13,13,13,13,14,14, 0,
         0, 0, 0, 0, 0, 0,12,12,12,13,13,13,14,14,14,14,
         0, 0, 0, 0, 0, 0, 0, 0, 0,12,12,13,13,14,14,14,
        14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -8, as a packed float.</summary>
    public int QuantMin { get; } = -529530880;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 5;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        8,
        7,
        9,
        6,
        10,
        5,
        11,
        4,
        12,
        3,
        13,
        2,
        14,
        1,
        15,
        0,
        16,
    };
}
