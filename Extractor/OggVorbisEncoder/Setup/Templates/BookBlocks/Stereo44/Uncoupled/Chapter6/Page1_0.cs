namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter6;

/// <summary>
///     Writes the third stage of class 1 for channels each by itself at 26 to 200 kilohertz, at quality 0.6 to 0.7. An entry
///     is four values from -1 to 1; all 81 have a codeword.
/// </summary>
public class Page1_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 4, 8, 7, 5, 7, 7, 5, 8, 8, 8,10,10, 7,
         9,10, 5, 8, 8, 7,10, 9, 8,10,10, 5, 8, 8, 8,10,
        10, 8,10,10, 8,10,10,10,12,13,10,13,13, 7,10,10,
        10,13,11,10,13,13, 5, 8, 8, 8,11,10, 8,10,10, 7,
        10,10,10,13,13,10,11,13, 8,10,11,10,13,13,10,13,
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
