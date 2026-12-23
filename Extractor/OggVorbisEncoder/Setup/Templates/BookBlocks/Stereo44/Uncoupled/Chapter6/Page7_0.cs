namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter6;

/// <summary>
///     Writes the first of two stages of class 7 for channels each by itself at 26 to 200 kilohertz, at quality 0.6 to 0.7.
///     An entry is four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 7, 7, 5, 7, 7, 5, 9, 8, 7,10,10, 8,
        10,10, 5, 8, 9, 7,10,10, 7,10, 9, 4, 8, 8, 9,11,
        11, 8,11,11, 7,11,11,10,10,13,10,13,13, 7,11,11,
        10,13,12,10,13,13, 5, 9, 8, 8,11,11, 9,11,11, 7,
        11,11,10,13,13,10,12,13, 7,11,11,10,13,13, 9,13,
        10,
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
