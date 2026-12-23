namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter7;

/// <summary>
///     Writes the first of two stages of class 8 for channels each by itself at 26 to 200 kilohertz, at quality 0.7 to 0.8.
///     An entry is two values from -55 to 55, 11 apart; all 121 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 8, 8,10,10,11,11, 4, 6, 6, 7, 7,
         9, 9,11,10,12,12, 5, 6, 5, 7, 7, 9, 9,10,11,12,
        12, 6, 7, 7, 8, 8,10,10,11,11,13,13, 6, 7, 7, 8,
         8,10,10,11,12,13,13, 8, 9, 9,10,10,11,11,12,12,
        14,14, 8, 9, 9,10,10,11,11,12,12,14,14,10,10,10,
        11,11,13,12,14,14,15,15,10,10,10,12,12,13,13,14,
        14,15,15,11,12,12,13,13,14,14,15,14,16,15,11,12,
        12,13,13,14,14,15,15,15,16,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -55, as a packed float.</summary>
    public int QuantMin { get; } = -524582912;

    /// <summary>The step between values, 11, as a packed float.</summary>
    public int QuantDelta { get; } = 1618345984;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        5,
        4,
        6,
        3,
        7,
        2,
        8,
        1,
        9,
        0,
        10,
    };
}
