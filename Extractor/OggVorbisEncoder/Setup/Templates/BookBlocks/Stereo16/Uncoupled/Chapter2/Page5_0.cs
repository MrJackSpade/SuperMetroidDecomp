namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the first of two stages of class 5 for channels each by itself at 15 to 26 kilohertz, at quality 0.5 to 1. An
///     entry is four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page5_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 7, 7, 5, 7, 7, 5, 8, 8, 7, 9, 9, 7,
         9,10, 5, 8, 8, 7,10, 9, 7,10, 9, 5, 8, 8, 8,11,
        10, 8,10,10, 7,10,10, 9, 9,12,10,12,12, 7,10,10,
         9,12,10,10,11,12, 5, 8, 8, 8,10,10, 8,11,11, 7,
        11,10,10,12,11, 9,10,12, 7,10,11,10,12,12, 9,12,
         9,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -11, as a packed float.</summary>
    public int QuantMin { get; } = -529137664;

    /// <summary>The step between values, 11, as a packed float.</summary>
    public int QuantDelta { get; } = 1618345984;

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
