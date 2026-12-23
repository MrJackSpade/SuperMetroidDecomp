namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter2;

/// <summary>
///     Writes the first of two stages of class 5 for coupled channels at 15 to 26 kilohertz, at quality 0.5 to 1. An entry is
///     four values, each -11, 0 or 11; all 81 have a codeword.
/// </summary>
public class Page5_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 4;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 5, 7, 7, 6, 7, 7, 4, 6, 6,10,11,10,10,
        10,11, 4, 6, 6,10,10,11,10,11,10, 5,10,10, 9,12,
        11,10,12,12, 7,10,10,12,12,12,12,13,13, 7,11,10,
        11,12,12,12,13,13, 6,11,10,10,12,12,11,12,12, 7,
        11,10,12,13,13,12,12,12, 7,10,11,12,13,13,12,12,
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
