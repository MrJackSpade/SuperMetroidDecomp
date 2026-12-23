namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapter1;

/// <summary>
///     Would write the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.1 to 0.2 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of
///     nine classes.
/// </summary>
public class ManagedChapter1Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         4, 7,13,14,14,15,16,18,18, 4, 2, 5, 8, 7, 9,12,
        15,15,10, 4, 5,10, 6, 8,11,15,17,12, 5, 7, 5, 6,
         8,11,14,17,11, 5, 6, 6, 5, 6, 9,13,17,12, 6, 7,
         6, 5, 6, 8,12,14,14, 7, 8, 6, 6, 7, 9,11,14,14,
         8, 9, 6, 5, 6, 9,11,13,16,10,10, 7, 6, 7, 8,10,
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
