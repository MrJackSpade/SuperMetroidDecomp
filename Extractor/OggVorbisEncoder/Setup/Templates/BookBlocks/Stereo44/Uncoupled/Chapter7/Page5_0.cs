namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter7;

/// <summary>
///     Writes the third stage of class 5 for channels each by itself at 26 to 200 kilohertz, at quality 0.7 to 0.8. An entry
///     is two values from -4 to 4; all 81 have a codeword.
/// </summary>
public class Page5_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         2, 3, 3, 6, 6, 7, 8,10,10, 4, 5, 5, 8, 7, 8, 8,
        11,11, 3, 5, 5, 7, 7, 8, 9,11,11, 6, 8, 7, 9, 9,
        10,10,12,12, 6, 7, 8, 9,10,10,10,12,12, 8, 8, 8,
        10,10,12,11,13,13, 8, 8, 9,10,10,11,11,13,13,10,
        11,11,12,12,13,13,14,14,10,11,11,12,12,13,13,14,
        14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -4, as a packed float.</summary>
    public int QuantMin { get; } = -531628032;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        4,
        3,
        5,
        2,
        6,
        1,
        7,
        0,
        8,
    };
}
