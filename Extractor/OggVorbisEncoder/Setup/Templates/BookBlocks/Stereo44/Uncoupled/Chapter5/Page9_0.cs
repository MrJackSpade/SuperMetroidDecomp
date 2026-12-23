namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter5;

/// <summary>
///     Writes the first of three stages of class 9, the loudest, for channels each by itself at 26 to 200 kilohertz, at
///     quality 0.5 to 0.6. An entry is two values from -1530 to 1530, 255 apart; all 169 have a codeword.
/// </summary>
public class Page9_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 3, 2,12,10,13,13,13,13,13,13,13,13, 4, 9, 9,
        13,13,13,13,13,13,13,13,13,13, 5,10, 9,13,13,13,
        13,13,13,13,13,13,13,12,13,13,13,13,13,13,13,13,
        13,13,13,13,11,13,13,13,13,13,13,13,13,13,13,13,
        13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,
        13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,
        13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,
        13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,13,
        13,13,13,13,13,13,13,13,13,13,13,13,13,12,12,12,
        12,12,12,12,12,12,12,12,12,12,12,12,12,12,12,12,
        12,12,12,12,12,12,12,12,12,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -1530, as a packed float.</summary>
    public int QuantMin { get; } = -514332672;

    /// <summary>The step between values, 255, as a packed float.</summary>
    public int QuantDelta { get; } = 1627381760;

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
