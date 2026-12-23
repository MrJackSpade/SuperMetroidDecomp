namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter3;

/// <summary>
///     Writes the first of two stages of class 7 for coupled channels at 26 to 200 kilohertz, at quality 0.3 to 0.4. An entry
///     is four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 6, 6, 7, 6, 6, 4, 7, 7,10, 9, 9,11,
         9, 9, 4, 7, 7,10, 9, 9,11, 9, 9, 7,10,10,11,11,
        10,12,11,11, 6, 9, 9,11,10,10,11,10,10, 6, 9, 9,
        11,10,10,11,10,10, 7,11,11,11,11,11,12,11,11, 6,
         9, 9,11,10,10,11,10,10, 6, 9, 9,11,10,10,11,10,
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
