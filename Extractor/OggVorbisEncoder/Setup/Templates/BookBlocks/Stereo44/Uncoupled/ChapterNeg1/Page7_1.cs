namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.ChapterNeg1;

/// <summary>
///     Writes the second of three stages of class 7, the loudest, for channels each by itself at 26 to 200 kilohertz, at
///     quality -0.1 to 0. An entry is two values from -78 to 78, 13 apart; all 169 have a codeword.
/// </summary>
public class Page7_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 6, 6, 9, 8, 9, 8, 8, 8, 5, 7, 7,
         7, 7, 8, 8, 8,10, 8,10, 8, 9, 5, 7, 7, 8, 7, 7,
         8,10,10,11,10,12,11, 7, 8, 8, 9, 9, 9,10,11,11,
        11,11,11,11, 7, 8, 8, 8, 9, 9, 9,10,10,10,11,11,
        12, 7, 8, 8, 9, 9,10,11,11,12,11,12,11,11, 7, 8,
         8, 9, 9,10,10,11,11,11,12,12,11, 8,10,10,10,10,
        11,11,14,11,12,12,12,13, 9,10,10,10,10,12,11,14,
        11,14,11,12,13,10,11,11,11,11,13,11,14,14,13,13,
        13,14,11,11,11,12,11,12,12,12,13,14,14,13,14,12,
        11,12,12,12,12,13,13,13,14,13,14,14,11,12,12,14,
        12,13,13,12,13,13,14,14,14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -78, as a packed float.</summary>
    public int QuantMin { get; } = -523010048;

    /// <summary>The step between values, 13, as a packed float.</summary>
    public int QuantDelta { get; } = 1618608128;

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
