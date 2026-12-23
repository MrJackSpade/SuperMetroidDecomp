namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter1;

/// <summary>
///     Writes the first of two stages of class 8 for channels each by itself at 15 to 26 kilohertz, at quality 0.05 to 0.5. An
///     entry is two values from -55 to 55, 11 apart; all 121 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 5, 8, 8,10,10,12,12, 4, 7, 7, 8, 8,
         9, 9,12,11,14,13, 4, 7, 7, 7, 8, 9,10,11,11,13,
        12, 5, 8, 8, 9, 9,11,11,12,13,15,14, 5, 7, 8, 9,
         9,11,11,13,13,17,15, 8, 9,10,11,11,12,13,17,14,
        17,16, 8,10, 9,11,11,12,12,13,15,15,17,10,11,11,
        12,13,14,15,15,16,16,17, 9,11,11,12,12,14,15,17,
        15,15,16,11,14,12,14,15,16,15,16,16,16,15,11,13,
        13,14,14,15,15,16,16,15,16,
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
