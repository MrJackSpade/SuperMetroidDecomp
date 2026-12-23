namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter1;

/// <summary>
///     Writes the first of three stages of class 7, the loudest, for channels each by itself at 26 to 200 kilohertz, at
///     quality 0.1 to 0.2. An entry is two values from -507 to 507, 169 apart; all 49 have a codeword.
/// </summary>
public class Page7_0 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         1, 3, 2, 9, 9, 7, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9, 9,
         9, 9, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
         8,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -507, as a packed float.</summary>
    public int QuantMin { get; } = -518017024;

    /// <summary>The step between values, 169, as a packed float.</summary>
    public int QuantDelta { get; } = 1626677248;

    /// <inheritdoc/>
    public int Quant { get; } = 3;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        3,
        2,
        4,
        1,
        5,
        0,
        6,
    };
}
