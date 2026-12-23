namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter1;

/// <summary>
///     Writes the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at quality
///     0.1 to 0.2: an entry for each of the 81 pairs of nine classes.
/// </summary>
public class Chapter1Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5, 5, 9,10, 9, 9,10,11,12, 5, 1, 5, 6, 6, 7,10,
        12,14, 9, 5, 6, 8, 8,10,12,14,14,10, 5, 8, 5, 6,
         8,11,13,14, 9, 5, 7, 6, 6, 8,10,12,11, 9, 7, 9,
         7, 6, 6, 7,10,10,10, 9,12, 9, 8, 7, 7,10,12,11,
        11,13,12,10, 9, 8, 9,11,11,14,15,15,13,11, 9, 9,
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
