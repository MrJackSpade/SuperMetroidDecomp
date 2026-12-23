namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.ChapterNeg1;

/// <summary>
///     Writes the third stage of class 1 for channels each by itself at 26 to 200 kilohertz, at quality -0.1 to 0. An entry
///     is four values from -1 to 1; all 81 have a codeword.
/// </summary>
public class Page1_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 8, 7, 5, 7, 8, 5, 8, 8, 8,10,11, 8,
        10,11, 5, 8, 8, 8,11,10, 8,11,10, 4, 9, 9, 8,11,
        11, 8,11,11, 8,12,11,10,12,14,11,13,13, 7,11,11,
        10,13,11,11,13,14, 4, 8, 9, 8,11,11, 8,11,12, 7,
        11,11,11,14,13,10,11,13, 8,11,12,11,13,13,10,14,
        12,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -1, as a packed float.</summary>
    public int QuantMin { get; } = -535822336;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 2;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        1,
        0,
        2,
    };
}
