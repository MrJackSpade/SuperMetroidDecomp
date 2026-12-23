namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ChapterNeg1;

/// <summary>
///     Writes the last of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at quality -0.1
///     to 0, and is the same with the bit rate managed. An entry is two values from -8 to 8; all 289 have a codeword.
/// </summary>
public class Page8_2 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 4, 3, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9, 9, 9, 9,
         9,10,11,11, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9, 9, 9,
         9, 9,10,10,10, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9, 9,
         9, 9, 9,10,10,10, 7, 7, 7, 8, 8, 8, 9, 9, 9, 9,
         9, 9,10, 9,10,11,10, 7, 6, 7, 7, 8, 8, 9, 9, 9,
         9, 9, 9, 9,10,10,10,11, 7, 7, 8, 8, 8, 8, 9, 9,
         9, 9, 9, 9, 9, 9,10,10,10, 7, 7, 8, 8, 8, 8, 9,
         9, 9, 9, 9, 9, 9,10,11,11,11, 8, 8, 8, 8, 8, 8,
         9, 9, 9, 9, 9, 9, 9, 9,11,10,10,11,11, 8, 8, 8,
         9, 9, 9, 9, 9, 9,10, 9,10,10,10,10,11,11, 9, 9,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9,11,11,10,11,11, 9,
         9, 9, 9, 9, 9, 9, 9, 9,10,10,10,10,11,10,11,11,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,11,10,10,11,
        11,11,11, 9, 9, 9, 9, 9, 9, 9, 9,10,10,10,11,11,
        10,11,11,11, 9,10,10, 9, 9, 9, 9, 9, 9, 9,10,11,
        11,11,11,11,11, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,11,
        11,11,11,11,11,11,10,10, 9, 9, 9, 9, 9, 9, 9, 9,
        11,11,11,10,11,11,11,11,11, 9, 9, 9,10, 9, 9, 9,
         9,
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
