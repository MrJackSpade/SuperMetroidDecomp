namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled.Chapter1;

/// <summary>
///     Writes the second of three stages of class 9, the loudest, for channels each by itself at 8 to 15 kilohertz, at
///     quality 0 to 1. An entry is two values from -119 to 119, 17 apart; all 225 have a codeword.
/// </summary>
public class Page9_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 7, 9, 9, 7, 7, 8, 8,10,10,11,11, 4,
         7, 7, 9, 9,10,10, 8, 8,10,10,10,11,10,11, 4, 7,
         7, 9, 9,10,10, 8, 8,10, 9,11,11,11,11, 7, 9, 9,
        12,12,11,12,10,10,11,10,12,11,11,11, 7, 9, 9,11,
        11,13,12, 9, 9,11,10,11,11,12,11, 9,10,10,12,12,
        14,14,10,10,11,12,12,11,11,11, 9,10,11,11,13,14,
        13,10,11,11,11,12,11,12,12, 7, 8, 8,10, 9,11,10,
        11,12,12,11,12,14,12,13, 7, 8, 8, 9,10,10,11,12,
        12,12,11,12,12,12,13, 9, 9, 9,11,11,13,12,12,12,
        12,11,12,12,13,12, 8,10,10,11,10,11,12,12,12,12,
        12,12,14,12,12, 9,11,11,11,12,12,12,12,13,13,12,
        12,13,13,12,10,11,11,12,11,12,12,12,11,12,13,12,
        12,12,13,11,11,12,12,12,13,12,12,11,12,13,13,12,
        12,13,12,11,12,12,13,13,12,13,12,13,13,13,13,14,
        13,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -119, as a packed float.</summary>
    public int QuantMin { get; } = -522338304;

    /// <summary>The step between values, 17, as a packed float.</summary>
    public int QuantDelta { get; } = 1620115456;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        7,
        6,
        8,
        5,
        9,
        4,
        10,
        3,
        11,
        2,
        12,
        1,
        13,
        0,
        14,
    };
}
