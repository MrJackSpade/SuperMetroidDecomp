namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Coupled.Chapter0;

/// <summary>
///     Writes the first of two stages of class 8 for coupled channels at 8 to 15 kilohertz, at quality -0.1 to 0. An entry
///     is two values from -30 to 30, 5 apart; 136 of the 169 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 7, 6, 7, 7, 7, 7, 8, 8, 9, 9, 7, 6, 6,
         7, 7, 8, 8, 7, 7, 8, 9,10,10, 7, 6, 6, 7, 7, 8,
         7, 7, 7, 9, 9,10,12, 0, 8, 8, 8, 8, 8, 9, 8, 8,
         9, 9,10,10, 0, 8, 8, 8, 8, 8, 9, 8, 9, 9, 9,11,
        10, 0, 0,13, 9, 8, 9, 9, 9, 9,10,10,11,11, 0,13,
         0, 9, 9, 9, 9, 9, 9,11,10,11,11, 0, 0, 0, 8, 9,
        10, 9,10,10,13,11,12,12, 0, 0, 0, 8, 9, 9, 9,10,
        10,13,12,12,13, 0, 0, 0,12, 0,10,10,12,11,10,11,
        12,12, 0, 0, 0,13,13,10,10,10,11,12, 0,13, 0, 0,
         0, 0, 0, 0,13,11, 0,12,12,12,13,12, 0, 0, 0, 0,
         0, 0,13,13,11,13,13,11,12,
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
