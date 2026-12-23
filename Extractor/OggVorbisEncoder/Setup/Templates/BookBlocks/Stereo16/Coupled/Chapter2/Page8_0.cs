namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter2;

/// <summary>
///     Writes the first of two stages of class 8 for coupled channels at 15 to 26 kilohertz, at quality 0.5 to 1. An entry is
///     two values from -147 to 147, 21 apart; all 225 have a codeword.
/// </summary>
public class Page8_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 4, 4, 6, 6, 7, 7, 7, 7, 8, 8, 9, 9,10,10, 6,
         6, 6, 8, 8, 9, 9, 8, 8, 9, 9,10,10,11,11, 6, 5,
         5, 8, 7, 9, 9, 8, 8, 9, 9,10,10,11,11,20, 8, 8,
         8, 8, 9, 9, 9, 9,10,10,11,10,12,11,20, 8, 8, 8,
         8, 9, 9, 9, 9,10,10,11,11,12,12,20,12,12, 9, 9,
        10,10,10,10,11,11,12,12,13,12,20,13,13, 9, 9,10,
        10,10,10,11,11,12,12,13,13,20,20,20, 9, 9, 9, 9,
        10,10,11,11,12,12,13,12,20,20,20, 9, 9, 9, 8,10,
        10,12,11,12,12,13,13,20,20,20,13,13,10,10,11,11,
        12,12,13,13,13,13,20,20,20,13,13,10,10,11,10,12,
        11,13,13,14,14,20,20,20,20,20,11,11,11,11,12,12,
        13,13,14,14,20,20,20,20,20,11,10,11,11,13,11,13,
        13,14,14,20,20,21,21,21,14,14,11,12,13,13,13,13,
        14,14,21,21,21,21,21,15,15,12,11,13,12,14,13,15,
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
