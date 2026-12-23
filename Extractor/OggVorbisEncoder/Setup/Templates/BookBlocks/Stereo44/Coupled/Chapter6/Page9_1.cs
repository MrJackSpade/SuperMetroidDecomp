namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter6;

/// <summary>
///     Writes the second of three stages of class 9, the loudest, for coupled channels at 26 to 200 kilohertz, at quality 0.6
///     to 0.7. An entry is two values from -294 to 294, 49 apart; all 169 have a codeword.
/// </summary>
public class Page9_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 7, 7, 7, 7, 6, 8, 8, 8, 8, 6, 6, 6,
         8, 8, 8, 8, 8, 7, 9, 8,10,10, 5, 6, 6, 8, 8, 9,
         9, 8, 8,10,10,10,10,16, 9, 9, 9, 9, 9, 9, 9, 8,
        10, 9,11,11,16, 8, 9, 9, 9, 9, 9, 9, 9,10,10,11,
        11,16,13,13, 9, 9,10, 9, 9,10,11,11,11,12,16,13,
        14, 9, 8,10, 8, 9, 9,10,10,12,11,16,14,16, 9, 9,
         9, 9,11,11,12,11,12,11,16,16,16, 9, 7, 9, 6,11,
        11,11,10,11,11,16,16,16,11,12, 9,10,11,11,12,11,
        13,13,16,16,16,12,11,10, 7,12,10,12,12,12,12,16,
        16,15,16,16,10,11,10,11,13,13,14,12,16,16,16,15,
        15,12,10,11,11,13,11,12,13,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -294, as a packed float.</summary>
    public int QuantMin { get; } = -518889472;

    /// <summary>The step between values, 49, as a packed float.</summary>
    public int QuantDelta { get; } = 1622704128;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        6,
        5,
        7,
        4,
        8,
        3,
        9,
        2,
        10,
        1,
        11,
        0,
        12,
    };
}
