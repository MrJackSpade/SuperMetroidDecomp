namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter9;

/// <summary>
///     Writes the second and last stage of class 5 for coupled channels at 26 to 200 kilohertz, at quality 0.9 to 1. An entry
///     is two values from -5 to 5; all 121 have a codeword.
/// </summary>
public class Page5_1 : IStaticCodeBook
{
    /// <inheritdoc/>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         4, 5, 5, 6, 6, 7, 7, 7, 7, 7, 7,11, 5, 5, 6, 6,
         7, 7, 7, 7, 8, 8,11, 5, 5, 6, 6, 7, 7, 7, 7, 8,
         8,11, 5, 5, 6, 6, 7, 7, 8, 8, 8, 8,11,11,11, 6,
         6, 7, 7, 7, 8, 8, 8,11,11,11, 6, 6, 7, 7, 7, 8,
         8, 8,11,11,11, 6, 6, 7, 7, 7, 7, 8, 8,11,11,11,
         7, 7, 7, 7, 7, 7, 8, 8,11,11,11,10,10, 7, 7, 7,
         7, 8, 8,11,11,11,11,11, 7, 7, 7, 7, 7, 7,11,11,
        11,11,11, 7, 7, 7, 7, 7, 7,
    };

    /// <summary>An entry is any choice from <see cref="QuantList"/> for each of its values.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)1;

    /// <summary>The least value, -5, as a packed float.</summary>
    public int QuantMin { get; } = -531365888;

    /// <summary>The step between values, 1, as a packed float.</summary>
    public int QuantDelta { get; } = 1611661312;

    /// <inheritdoc/>
    public int Quant { get; } = 4;

    /// <inheritdoc/>
    public int QuantSequenceP { get; } = 0;

    /// <inheritdoc/>
    public int[] QuantList { get; } = {
        5,
        4,
        6,
        3,
        7,
        2,
        8,
        1,
        9,
        0,
        10,
    };
}
