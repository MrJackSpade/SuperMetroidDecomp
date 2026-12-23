namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter7;

/// <summary>
///     Writes the first of two stages of class 7 for coupled channels at 26 to 200 kilohertz, at quality 0.7 to 0.8. An entry
///     is two values from -66 to 66, 11 apart; all 169 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 7, 8, 9, 9,10,10,12,11, 6, 5, 5,
         7, 7, 8, 8, 9,10,11,11,12,12, 7, 5, 5, 7, 7, 8,
         8,10,10,11,11,12,12,20, 7, 7, 7, 7, 8, 9,10,10,
        11,11,12,13,20, 7, 7, 7, 7, 9, 9,10,10,11,12,13,
        13,20,11,11, 8, 8, 9, 9,11,11,12,12,13,13,20,11,
        11, 8, 8, 9, 9,11,11,12,12,13,13,20,20,20,10,10,
        10,10,12,12,13,13,13,13,20,20,20,10,10,10,10,12,
        12,13,13,13,14,20,20,20,14,14,11,11,12,12,13,13,
        14,14,20,20,20,14,14,11,11,12,12,13,13,14,14,20,
        20,20,20,19,13,13,13,13,14,14,15,14,19,19,19,19,
        19,13,13,13,13,14,14,15,15,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -66, as a packed float.</summary>
    public int QuantMin { get; } = -523206656;

    /// <summary>The step between values, 11, as a packed float.</summary>
    public int QuantDelta { get; } = 1618345984;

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
