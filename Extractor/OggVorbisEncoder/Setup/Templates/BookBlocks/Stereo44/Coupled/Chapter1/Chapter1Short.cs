namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter1;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.1 to 0.2: an entry for each of the 81 pairs of nine classes.
/// </summary>
public class Chapter1Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         6, 8,13,12,13,14,15,16,16, 4, 2, 4, 7, 6, 8,11,
        13,15,10, 4, 4, 8, 6, 8,11,14,17,11, 5, 6, 5, 6,
         8,12,14,17,11, 5, 5, 6, 5, 7,10,13,16,12, 6, 7,
         8, 7, 8,10,13,15,13, 8, 8, 7, 7, 8,10,12,15,15,
         7, 7, 5, 5, 7, 9,12,14,15, 8, 8, 6, 6, 7, 8,10,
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
