namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter8;

/// <summary>
///     Writes the first of two stages of class 7 for coupled channels at 26 to 200 kilohertz, at quality 0.8 to 0.9. An entry
///     is two values from -66 to 66, 11 apart; all 169 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 8, 7, 9, 9,10,10,12,12, 6, 5, 5,
         7, 7, 8, 8,10,10,11,11,12,12, 7, 5, 5, 7, 7, 8,
         8,10,10,11,11,12,12,21, 7, 7, 7, 7, 8, 9,10,10,
        11,11,12,12,21, 7, 7, 7, 7, 9, 9,10,10,12,12,13,
        13,21,11,11, 8, 8, 9, 9,11,11,12,12,13,13,21,11,
        11, 8, 8, 9, 9,11,11,12,12,13,13,21,21,21,10,10,
        10,10,11,11,12,13,13,13,21,21,21,10,10,10,10,11,
        11,13,13,14,13,21,21,21,13,13,11,11,12,12,13,13,
        14,14,21,21,21,14,14,11,11,12,12,13,13,14,14,21,
        21,21,21,20,13,13,13,12,14,14,16,15,20,20,20,20,
        20,13,13,13,13,14,13,15,15,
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
