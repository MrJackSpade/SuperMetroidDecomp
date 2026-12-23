namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

/// <summary>
///     Would write the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality -0.1 to 0 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of
///     nine classes.
/// </summary>
public class ManagedChapterNeg1Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 3, 8, 8, 8, 8,10,12,14, 3, 2, 6, 7, 7, 8,10,
        12,16, 7, 6, 7, 9, 8,10,12,14,16, 8, 6, 8, 4, 5,
         7, 9,11,13, 7, 6, 8, 5, 6, 7, 9,11,14, 8, 8,10,
         7, 7, 6, 8,10,13, 9,11,12, 9, 9, 7, 8,10,12,10,
        13,15,11,11,10, 9,10,13,13,16,17,14,15,14,13,14,
        17,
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
