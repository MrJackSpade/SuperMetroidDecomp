namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the second and last stage of class 8 for channels each by itself at 15 to 26 kilohertz, at quality 0.5 to 1. An
///     entry is two values from -10 to 10; all 441 have a codeword.
/// </summary>
public class Page8_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 5, 5, 7, 7, 8, 8, 8, 8, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 5, 6, 6, 7, 7, 8, 8, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 9,10,10,10,10, 5, 6, 6, 7, 7, 8,
         8, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 7,
         7, 7, 8, 8, 9, 8, 9, 9, 9, 9, 9, 9,10,10,10,10,
        10,10,10,10, 7, 7, 7, 8, 8, 9, 9, 9, 9, 9, 9, 9,
         9,10, 9,10,10,10, 9,10, 9, 8, 8, 8, 9, 8, 9, 9,
         9, 9,10, 9,10,10,10,10,10,10,10,10,10,10, 8, 8,
         8, 8, 9, 9, 9, 9, 9, 9, 9,10,10,10,10,10,10,10,
        10,10,10, 8, 9, 9, 9, 9, 9, 9, 9, 9,10,10,10,10,
        10,10,10,10,10,10,10,10, 8, 9, 9, 9, 9, 9, 9, 9,
        10,10,10,10,10,10,10,10,10,10,10,10,10, 9, 9, 9,
         9, 9, 9, 9,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10, 9, 9, 9, 9, 9, 9, 9,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10, 9, 9, 9, 9, 9,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10,10, 9, 9, 9, 9,
         9,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
        10, 9, 9, 9,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10,10, 9, 9, 9,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10, 9, 9,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
         9,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10, 9,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10, 9,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10,10,10,10,10, 9,
        10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10, 9,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,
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
