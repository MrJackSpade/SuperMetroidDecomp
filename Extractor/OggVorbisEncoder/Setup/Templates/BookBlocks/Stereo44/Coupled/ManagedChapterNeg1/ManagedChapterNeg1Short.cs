namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

/// <summary>
///     Would write the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality -0.1 to 0 with the bit rate managed, which this encoder does not do: an entry for each of the 81 pairs of nine
///     classes.
/// </summary>
public class ManagedChapterNeg1Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5, 6,12,14,12,14,16,17,18, 4, 2, 5,11, 7,10,12,
        14,15, 9, 4, 5,11, 7,10,13,15,18,15, 6, 7, 5, 6,
         8,11,13,16,11, 5, 6, 5, 5, 6, 9,13,15,12, 5, 7,
         6, 5, 6, 9,12,14,12, 6, 7, 8, 6, 7, 9,12,13,14,
         8, 8, 7, 5, 5, 8,10,12,16, 9, 9, 8, 6, 6, 7, 9,
         9,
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
