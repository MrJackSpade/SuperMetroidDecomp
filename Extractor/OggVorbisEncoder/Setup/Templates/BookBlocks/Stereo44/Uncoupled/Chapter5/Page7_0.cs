namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter5;

/// <summary>
///     Writes the first of two stages of class 7 for channels each by itself at 26 to 200 kilohertz, at quality 0.5 to 0.6.
///     An entry is four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 7, 7, 5, 7, 7, 5, 9, 9, 8,11,10, 7,
        11,10, 5, 9, 9, 7,10,10, 8,10,11, 4, 9, 9, 9,12,
        12, 9,12,12, 8,12,12,11,12,12,10,12,13, 7,12,12,
        11,12,12,10,12,13, 4, 9, 9, 9,12,12, 9,12,12, 7,
        12,11,10,13,13,11,12,12, 7,12,12,10,13,13,11,12,
        12,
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
