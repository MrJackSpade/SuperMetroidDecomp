namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the first of two stages of class 6 for channels each by itself at 15 to 26 kilohertz, at quality 0.5 to 1. An
///     entry is two values from -30 to 30, 5 apart; all 169 have a codeword.
/// </summary>
public class Page6_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 5, 4, 7, 7, 8, 8, 8, 8,10,10,11,11, 4, 6, 6,
         7, 7, 9, 9, 9, 9,10,10,11,11, 4, 6, 6, 7, 7, 9,
         9, 9, 9,10,10,11,11, 7, 8, 8, 9, 9, 9, 9,10,10,
        11,11,12,12, 7, 7, 7, 9, 8,10, 9,10,10,11,11,12,
        12, 8, 9, 9, 9,10,10,10,11,11,12,12,13,13, 8, 9,
         9,10, 9,10,10,11,11,12,12,13,13, 8, 9, 9,10,10,
        11,11,11,11,12,12,13,13, 8, 9, 9,10,10,11,11,12,
        11,12,12,13,13,10,10,10,11,11,12,12,12,12,13,13,
        14,14,10,10,10,11,11,12,12,12,12,13,13,14,14,11,
        11,11,12,12,13,13,13,13,14,14,14,14,11,11,11,12,
        12,13,13,13,13,14,14,14,14,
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
