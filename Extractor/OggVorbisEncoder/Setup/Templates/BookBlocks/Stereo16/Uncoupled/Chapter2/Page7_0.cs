namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the first of two stages of class 7 for channels each by itself at 15 to 26 kilohertz, at quality 0.5 to 1. An
///     entry is two values from -66 to 66, 11 apart; all 169 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 7, 8, 8, 8, 8, 9, 9,10,10, 4, 6, 6,
         8, 8, 9, 9, 9, 9,10,10,11,10, 4, 6, 6, 8, 8, 9,
         9, 9, 9,10,10,11,11, 7, 8, 8,10, 9,10,10,10,10,
        11,11,12,12, 7, 8, 8,10,10,10,10,10,10,11,11,12,
        12, 8, 9, 9,10,10,11,11,11,11,12,12,13,13, 8, 9,
         9,10,10,11,11,11,11,12,12,13,13, 8, 9, 9,11,10,
        11,11,12,12,13,13,14,13, 8, 9, 9,10,10,11,11,12,
        12,13,13,13,13, 9,10,10,11,11,12,12,13,13,13,13,
        14,14, 9,10,10,11,11,12,12,13,13,13,13,14,14,10,
        11,11,12,12,13,13,14,13,14,14,15,14,10,11,11,12,
        12,13,13,14,13,14,14,15,14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -66, as a packed float.</summary>
    public int QuantMin { get; } = -523206656;

    /// <summary>The step between values, 11, as a packed float.</summary>
    public int QuantDelta { get; } = 1618345984;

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
