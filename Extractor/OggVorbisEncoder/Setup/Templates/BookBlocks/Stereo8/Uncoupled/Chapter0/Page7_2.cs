namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled.Chapter0;

/// <summary>
///     Writes the last of three stages of class 7, the loudest there are books for, for channels each by itself at 8 to 15
///     kilohertz, at quality -0.1 to 0. An entry is two values from -10 to 10; all 441 have a codeword.
/// </summary>
public class Page7_2 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 6, 5, 7, 7, 9, 9, 9, 9,10,12,12,10,11,11,10,
        11,11,11,10,11, 6, 8, 8, 9, 9,10,10, 9,10,11,11,
        10,11,11,11,11,10,11,11,11,11, 6, 7, 8, 9, 9, 9,
        10,11,10,11,12,11,10,11,11,11,11,11,11,12,10, 8,
         9, 9,10, 9,10,10, 9,10,10,10,10,10, 9,10,10,10,
        10, 9,10,10, 9, 9, 9, 9,10,10, 9, 9,10,10,11,10,
         9,12,10,11,10, 9,10,10,10, 8, 9, 9,10, 9,10, 9,
         9,10,10, 9,10, 9,11,10,10,10,10,10, 9,10, 8, 8,
         9, 9,10, 9,11, 9, 8, 9, 9,10,11,10,10,10,11,12,
         9, 9,11, 8, 9, 8,11,10,11,10,10, 9,11,10,10,10,
        10,10,10,10,11,11,11,11, 8, 9, 9, 9,10,10,10,11,
        11,12,11,12,11,10,10,10,12,11,11,11,10, 8,10, 9,
        11,10,10,11,12,10,11,12,11,11,12,11,12,12,10,11,
        11,10, 9, 9,10,11,12,10,10,10,11,10,11,11,10,12,
        12,10,11,10,11,12,10, 9,10,10,11,10,11,11,11,11,
        11,12,11,11,11, 9,11,10,11,10,11,10, 9, 9,10,11,
        11,11,10,10,11,12,12,11,12,11,11,11,12,12,12,12,
        11, 9,11,11,12,10,11,11,11,11,11,11,12,11,11,12,
        11,11,11,10,11,11, 9,11,10,11,11,11,10,10,10,11,
        11,11,12,10,11,10,11,11,11,11,12, 9,11,10,11,11,
        10,10,11,11, 9,11,11,12,10,10,10,10,10,11,11,10,
         9,10,11,11,12,11,10,10,12,11,11,12,11,12,11,11,
        10,10,11,11,10,12,11,10,11,10,11,10,10,10,11,11,
        10,10,11,11,11,11,10,10,10,12,11,11,11,11,10, 9,
        10,11,11,11,12,11,11,11,12,10,11,11,11, 9,10,11,
        11,11,11,11,11,10,10,11,11,12,11,10,11,12,11,10,
        10,11, 9,10,11,11,11,11,11,10,11,11,10,12,11,11,
        11,12,11,11,11,10,10,11,11,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -10, as a packed float.</summary>
    public int QuantMin { get; } = -529268736;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 5;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        10,
        9,
        11,
        8,
        12,
        7,
        13,
        6,
        14,
        5,
        15,
        4,
        16,
        3,
        17,
        2,
        18,
        1,
        19,
        0,
        20,
    };
}
