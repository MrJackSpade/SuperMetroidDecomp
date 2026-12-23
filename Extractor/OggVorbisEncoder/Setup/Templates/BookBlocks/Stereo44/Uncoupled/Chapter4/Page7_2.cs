namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter4;

/// <summary>
///     Writes the last of three stages of class 7, the loudest there are books for, for channels each by itself at 26 to 200
///     kilohertz, at quality 0.4 to 0.5. An entry is two values from -8 to 8; all 289 have a codeword.
/// </summary>
public class Page7_2 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         2, 5, 5, 7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9,
         9, 5, 6, 6, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9, 9,
         9, 9, 5, 6, 6, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9,
         9, 9, 9, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9, 9,
        10,10,10,10, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9,10,
         9,10, 9,10,10, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9, 9,
        10,10,10,10,10,10, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9,
         9,10,10,10,10,10,10, 8, 9, 8, 9, 9, 9, 9, 9, 9,
        10,10,10,10,10,10,10,10, 8, 8, 8, 9, 9, 9, 9, 9,
        10,10,10,10,10,10,10,10,10, 9, 9, 9, 9, 9,10,10,
        10,10,10,10,10,10,10,10,10,10, 9, 9, 9, 9, 9,10,
        10,10,10,10,10,10,10,10,10,10,10, 9, 9, 9, 9,10,
        10,10,10,10,10,10,10,10,10,10,10,10, 9, 9, 9, 9,
        10,10,10,10,10,10,10,10,10,11,10,10,10, 9, 9, 9,
        10,10,10,10,10,10,10,10,10,10,10,10,10,10, 9, 9,
         9,10,10,10,10,10,10,10,10,10,10,10,10,10,10, 9,
        10, 9,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
         9,10, 9,10,10,10,10,10,10,10,10,10,10,11,10,10,
        10,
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
