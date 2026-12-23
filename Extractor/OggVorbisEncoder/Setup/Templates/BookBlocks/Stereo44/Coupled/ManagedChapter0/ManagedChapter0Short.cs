namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter0;

/// <summary>
///     Would write the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0 to 0.1 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of nine
///     classes.
/// </summary>
public class ManagedChapter0Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         6, 6,12,13,13,14,16,17,17, 4, 2, 5, 8, 7, 9,12,
        15,15, 9, 4, 5, 9, 7, 9,12,16,18,11, 6, 7, 4, 6,
         8,11,14,18,10, 5, 6, 5, 5, 7,10,14,17,10, 5, 7,
         7, 6, 7,10,13,16,11, 5, 7, 7, 7, 8,10,12,15,13,
         6, 7, 5, 5, 7, 9,12,13,16, 8, 9, 6, 6, 7, 9,10,
        12,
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
