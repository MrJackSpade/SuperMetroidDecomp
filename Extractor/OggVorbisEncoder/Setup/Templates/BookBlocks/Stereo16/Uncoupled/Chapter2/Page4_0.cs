namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the third stage of class 4 for channels each by itself at 15 to 26 kilohertz, at quality 0.5 to 1. An entry is
///     two values from -8 to 8; all 289 have a codeword.
/// </summary>
public class Page4_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         2, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9,10,10,11,11,11,
        11, 5, 5, 5, 7, 6, 8, 7, 9, 9, 9, 9,10,10,11,11,
        12,12, 5, 5, 5, 6, 6, 7, 8, 8, 9, 9, 9,10,10,11,
        11,12,12, 6, 7, 6, 7, 7, 8, 8, 9, 9, 9, 9,10,10,
        11,11,12,12, 6, 6, 7, 7, 7, 8, 8, 9, 9, 9, 9,10,
        10,11,11,12,12, 7, 8, 8, 8, 8, 9, 9, 9, 9,10,10,
        11,11,11,11,12,12, 7, 7, 8, 8, 8, 9, 9, 9, 9,10,
        10,11,11,11,11,12,12, 8, 9, 9, 9, 9, 9, 9,10,10,
        10,10,11,11,12,12,12,12, 8, 9, 9, 9, 9, 9, 9,10,
        10,10,10,11,11,12,12,12,12, 9, 9, 9, 9, 9,10,10,
        10,10,10,11,11,11,12,12,13,13, 9, 9, 9, 9, 9,10,
        10,10,10,11,10,11,11,12,12,13,13,10,10,10,10,10,
        11,11,11,11,11,11,11,12,12,12,13,13,10,10,10,10,
        10,11,11,11,11,11,11,12,11,12,12,13,13,11,11,11,
        11,11,11,11,12,12,12,12,12,12,13,13,13,13,11,11,
        11,11,11,11,11,12,12,12,12,13,12,13,13,13,13,11,
        12,12,12,12,12,12,12,12,13,13,13,13,13,13,14,14,
        11,12,12,12,12,12,12,12,13,13,13,13,13,13,13,14,
        14,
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
