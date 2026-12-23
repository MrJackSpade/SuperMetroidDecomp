namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ChapterNeg1;

/// <summary>
///     Writes the second of three stages of class 8, the loudest, for coupled channels at 26 to 200 kilohertz, at quality
///     -0.1 to 0. An entry is two values from -102 to 102, 17 apart; all 169 have a codeword.
/// </summary>
public class Page8_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 8, 8, 9,10,10,11,11,11, 6, 5, 5,
         7, 7, 8, 8, 9,10, 9,11,11,12, 5, 5, 5, 7, 7, 8,
         9,10,10,12,12,14,13,15, 7, 7, 8, 8, 9,10,11,11,
        10,12,10,11,15, 7, 8, 8, 8, 9, 9,11,11,13,12,12,
        13,15,10,10, 8, 8,10,10,12,12,11,14,10,10,15,11,
        11, 8, 8,10,10,12,13,13,14,15,13,15,15,15,10,10,
        10,10,12,12,13,12,13,10,15,15,15,10,10,11,10,13,
        11,13,13,15,13,15,15,15,13,13,10,11,11,11,12,10,
        14,11,15,15,14,14,13,10,10,12,11,13,13,14,14,15,
        15,15,15,15,11,11,11,11,12,11,15,12,15,15,15,15,
        15,12,12,11,11,14,12,13,14,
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
