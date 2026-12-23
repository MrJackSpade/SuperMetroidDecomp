namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.ChapterNeg1;

/// <summary>
///     Writes the second and last stage of class 6 for channels each by itself at 26 to 200 kilohertz, at quality -0.1 to 0.
///     An entry is two values from -2 to 2; all 25 have a codeword.
/// </summary>
public class Page6_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         2, 4, 4, 5, 5, 4, 5, 5, 5, 5, 4, 5, 5, 6, 5, 5,
         6, 5, 6, 6, 5, 6, 6, 6, 6,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -2, as a packed float.</summary>
    public int QuantMin { get; } = -533725184;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 3;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        2,
        1,
        3,
        0,
        4,
    };
}
