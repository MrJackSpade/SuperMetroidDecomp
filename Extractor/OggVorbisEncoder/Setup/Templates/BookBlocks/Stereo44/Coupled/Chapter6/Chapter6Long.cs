namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter6;

/// <summary>
///     Writes the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.6 to 0.7: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter6Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 8,11,13,14,14,13,13,16,14, 6, 3, 4, 7, 9, 9,
        10,11,14,13,10, 4, 3, 5, 7, 7, 9,10,13,15,12, 7,
         4, 4, 6, 6, 8,10,13,15,12, 8, 6, 6, 6, 6, 8,10,
        13,14,11, 9, 7, 6, 6, 6, 7, 8,12,11,13,10, 9, 8,
         7, 6, 6, 7,11,11,13,11,10, 9, 9, 7, 7, 6,10,11,
        13,13,13,13,13,11, 9, 8,10,12,12,15,15,16,15,12,
        11,10,10,12,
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
