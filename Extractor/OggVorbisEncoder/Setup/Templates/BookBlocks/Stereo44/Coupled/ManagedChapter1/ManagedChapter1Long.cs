namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter1;

/// <summary>
///     Would write the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.1 to 0.2 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of
///     nine classes.
/// </summary>
public class ManagedChapter1Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5, 4, 8,10, 9, 9,10,11,12, 4, 2, 5, 6, 6, 8,10,
        11,13, 8, 4, 6, 8, 7, 9,12,12,14,10, 6, 8, 4, 5,
         6, 9,11,12, 9, 5, 6, 5, 5, 6, 9,11,11, 9, 7, 9,
         6, 5, 5, 7,10,10,10, 9,11, 8, 7, 6, 7, 9,11,11,
        12,13,10,10, 9, 8, 9,11,11,15,15,12,13,11, 9,10,
        11,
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
