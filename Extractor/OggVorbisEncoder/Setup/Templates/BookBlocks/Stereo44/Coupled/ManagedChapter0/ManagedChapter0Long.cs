namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter0;

/// <summary>
///     Would write the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0 to 0.1 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of nine
///     classes.
/// </summary>
public class ManagedChapter0Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5, 4, 9,10, 9,10,11,12,13, 4, 1, 5, 7, 7, 9,11,
        12,14, 8, 5, 7, 9, 8,10,13,13,13,10, 7, 9, 4, 6,
         7,10,12,14, 9, 6, 7, 6, 6, 7,10,12,12, 9, 8, 9,
         7, 6, 7, 8,11,12,11,11,11, 9, 8, 7, 8,10,12,12,
        13,14,12,11, 9, 9, 9,12,12,17,17,15,16,12,10,11,
        13,
    };

    /// <summary>None: an entry's number is all it stands for, the first class times nine and the second.</summary>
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
