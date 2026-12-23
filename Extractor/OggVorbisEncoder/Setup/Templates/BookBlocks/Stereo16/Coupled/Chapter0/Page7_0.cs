namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter0;

/// <summary>
///     Writes the first of two stages of class 7 for coupled channels at 15 to 26 kilohertz, at quality -0.1 to 0.05. An
///     entry is four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 6, 7, 6, 6, 4, 7, 7,11,10,10,11,
        11,10, 4, 7, 7,10,10,10,11,10,10, 6,10,10,11,11,
        11,11,11,10, 6, 9, 9,11,12,12,11, 9, 9, 6, 9,10,
        11,12,12,11, 9,10, 7,11,11,11,11,11,12,13,12, 6,
         9,10,11,10,10,12,13,13, 6,10, 9,11,10,10,11,12,
        13,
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
