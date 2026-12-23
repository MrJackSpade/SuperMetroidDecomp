namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ChapterNeg1;

/// <summary>
///     Writes the first of two stages of class 7 for coupled channels at 26 to 200 kilohertz, at quality -0.1 to 0. An entry
///     is two values from -30 to 30, 5 apart; 143 of the 169 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 7, 7, 8, 8, 9, 9,10,10, 6, 5, 5,
         7, 7, 8, 8, 8, 8, 9, 9,11,11, 7, 5, 5, 7, 7, 8,
         8, 8, 8, 9,10,11,11, 0, 8, 8, 8, 8, 9, 9, 9, 9,
        10,10,11,11, 0, 8, 8, 8, 8, 9, 9, 9, 9,10,10,11,
        11, 0,12,12, 9, 9, 9,10,10,10,11,11,11,12, 0,13,
        13, 9, 9, 9, 9,10,10,11,11,11,12, 0, 0, 0,10,10,
        10,10,11,11,12,12,12,13, 0, 0, 0,10,10,10,10,11,
        11,12,12,13,12, 0, 0, 0,14,14,11,10,11,12,12,13,
        13,14, 0, 0, 0,15,15,11,11,12,11,12,12,14,13, 0,
         0, 0, 0, 0,12,12,12,12,13,13,14,14, 0, 0, 0, 0,
         0,13,13,12,12,13,13,13,14,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -30, as a packed float.</summary>
    public int QuantMin { get; } = -526516224;

    /// <summary>The step between values, 5, as a packed float.</summary>
    public int QuantDelta { get; } = 1616117760;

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
