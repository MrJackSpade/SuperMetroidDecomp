namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter0;

/// <summary>
///     Writes the third stage of class 2 for channels each by itself at 15 to 26 kilohertz, at quality -0.1 to 0.05. An entry
///     is four values from -1 to 1; all 81 have a codeword.
/// </summary>
public class Page2_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         2, 4, 4, 5, 6, 6, 5, 6, 6, 5, 7, 7, 7, 8, 9, 7,
         8, 9, 5, 7, 7, 7, 9, 8, 7, 9, 7, 4, 7, 7, 7, 9,
         9, 7, 8, 8, 6, 9, 8, 7, 8,11, 9,11,10, 6, 8, 9,
         8,11, 8, 9,10,11, 4, 7, 7, 7, 8, 8, 7, 9, 9, 6,
         9, 8, 9,11,10, 8, 8,11, 6, 8, 9, 9,10,11, 8,11,
         8,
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
