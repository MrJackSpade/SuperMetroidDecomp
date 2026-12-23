namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter1;

/// <summary>
///     Writes the second of three stages of class 9, the loudest, for channels each by itself at 15 to 26 kilohertz, at quality
///     0.05 to 0.5. An entry is two values from -119 to 119, 17 apart; all 225 have a codeword.
/// </summary>
public class Page9_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 6, 5, 9, 9,10,10, 6, 7, 9, 9,10,10,10,10, 5,
        10, 8,10, 8,10,10, 8, 8,10, 9,10,10,10,10, 5, 8,
         9,10,10,10,10, 8,10,10,10,10,10,10,10, 9,10,10,
        10,10,10,10, 9, 9,10,10,10,10,10,10, 9, 9, 8, 9,
        10,10,10, 9,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10, 8,10,10,10,10,
        10,10,10,10,10,10,10,10,10, 6, 8, 8,10,10,10, 8,
        10,10,10,10,10,10,10,10, 5, 8, 8,10,10,10, 9, 9,
        10,10,10,10,10,10,10,10, 9,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,
        10,10,10,10,10,10,10,10, 9, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,
         9,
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
