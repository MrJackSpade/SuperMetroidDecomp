namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter5;

/// <summary>
///     Writes the second of three stages of class 9, the loudest, for channels each by itself at 26 to 200 kilohertz, at
///     quality 0.5 to 0.6. An entry is two values from -119 to 119, 17 apart; all 225 have a codeword.
/// </summary>
public class Page9_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 7, 8, 8, 8, 7, 8, 7, 9, 8, 9, 9, 4,
         7, 6, 9, 8,10,10, 9, 8, 9, 9, 9, 9, 9, 8, 5, 6,
         6, 8, 9,10,10, 9, 9, 9,10,10,10,10,11, 7, 8, 8,
        10,10,11,11,10,10,11,11,11,12,11,11, 7, 8, 8,10,
        10,11,11,10,10,11,11,12,11,11,11, 8, 9, 9,11,11,
        12,12,11,11,12,11,12,12,12,12, 8, 9,10,11,11,12,
        12,11,11,12,12,12,12,12,12, 8, 9, 9,10,10,12,11,
        12,12,12,12,12,12,12,13, 8, 9, 9,11,11,11,11,12,
        12,12,12,13,12,13,13, 9,10,10,11,11,12,12,12,13,
        12,13,13,13,14,13, 9,10,10,11,11,12,12,12,13,13,
        12,13,13,14,13, 9,11,10,12,11,13,12,12,13,13,13,
        13,13,13,14, 9,10,10,12,12,12,12,12,13,13,13,13,
        13,14,14,10,11,11,12,12,12,13,13,13,14,14,13,14,
        14,14,10,11,11,12,12,12,12,13,12,13,14,13,14,14,
        14,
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
