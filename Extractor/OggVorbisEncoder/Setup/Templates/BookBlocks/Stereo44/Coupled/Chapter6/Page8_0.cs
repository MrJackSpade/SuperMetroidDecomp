namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter6;

/// <summary>
///     Writes the first of two stages of class 8 for coupled channels at 26 to 200 kilohertz, at quality 0.6 to 0.7. An entry
///     is two values from -147 to 147, 21 apart; all 225 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 7, 8, 8, 7, 7, 8, 7, 9, 8,10, 9, 6,
         5, 5, 8, 8, 9, 9, 8, 8, 9, 9,11,10,11,10, 6, 5,
         5, 8, 8, 9, 9, 8, 8, 9, 9,10,10,11,11,18, 8, 8,
         9, 8,10,10, 9, 9,10,10,10,10,11,10,18, 8, 8, 9,
         9,10,10, 9, 9,10,10,11,11,12,12,18,12,13, 9,10,
        10,10, 9,10,10,10,11,11,12,11,18,13,13, 9, 9,10,
        10,10,10,10,10,11,11,12,12,18,18,18,10,10, 9, 9,
        11,11,11,11,11,12,12,12,18,18,18,10, 9,10, 9,11,
        10,11,11,11,11,13,12,18,18,18,14,13,10,10,11,11,
        12,12,12,12,12,12,18,18,18,14,13,10,10,11,10,12,
        12,12,12,12,12,18,18,18,18,18,12,12,11,11,12,12,
        13,13,13,14,18,18,18,18,18,12,12,11,11,12,11,13,
        13,14,13,18,18,18,18,18,16,16,11,12,12,13,13,13,
        14,13,18,18,18,18,18,16,15,12,11,12,11,13,11,15,
        14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -147, as a packed float.</summary>
    public int QuantMin { get; } = -520986624;

    /// <summary>The step between values, 21, as a packed float.</summary>
    public int QuantDelta { get; } = 1620377600;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        7,
        6,
        8,
        5,
        9,
        4,
        10,
        3,
        11,
        2,
        12,
        1,
        13,
        0,
        14,
    };
}
