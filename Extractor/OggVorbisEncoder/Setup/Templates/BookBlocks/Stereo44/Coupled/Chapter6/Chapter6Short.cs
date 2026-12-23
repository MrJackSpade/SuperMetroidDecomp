namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter6;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.6 to 0.7: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter6Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 9,11,11,13,14,19,17,17,19, 5, 4, 5, 8,10,10,
        13,16,18,19, 7, 4, 4, 5, 8, 9,12,14,17,19, 8, 6,
         5, 5, 7, 7,10,13,16,18,10, 8, 7, 6, 5, 5, 8,11,
        17,19,11, 9, 7, 7, 5, 4, 5, 8,17,19,13,11, 8, 7,
         7, 5, 5, 7,16,18,14,13, 8, 6, 6, 5, 5, 7,16,18,
        18,16,10, 8, 8, 7, 7, 9,16,18,18,18,12,10,10, 9,
         9,10,17,18,
    };

    /// <summary>None: an entry's number is all it stands for, the first class times ten and the second.</summary>
    public CodeBookMapType MapType { get; } = (CodeBookMapType)0;

    /// <summary>Not used, as the entries have no values.</summary>
    public int QuantMin { get; } = 0;

    /// <summary>Not used, as the entries have no values.</summary>
    public int QuantDelta { get; } = 0;

    /// <summary>Not used, as the entries have no values.</summary>
    public int Quant { get; } = 0;

    /// <summary>Not used, as the entries have no values.</summary>
    public int QuantSequenceP { get; } = 0;

    /// <summary>Null, as the entries have no values.</summary>
    public int[] QuantList { get; } = null;
}
