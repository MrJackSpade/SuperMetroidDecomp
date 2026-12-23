namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter9;

/// <summary>
///     Writes the classes of a long block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.9 to 1: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter9Long : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         3, 8,12,14,15,15,15,13,15,15, 6, 5, 8,10,12,12,
        13,12,14,13,10, 6, 5, 6, 8, 9,11,11,13,13,13, 8,
         5, 4, 5, 6, 8,10,11,13,14,10, 7, 5, 4, 5, 7, 9,
        11,12,13,11, 8, 6, 5, 4, 5, 7, 9,11,12,11,10, 8,
         7, 5, 4, 5, 9,10,13,13,11,10, 8, 6, 5, 4, 7, 9,
        15,14,13,12,10, 9, 8, 7, 8, 9,12,12,14,13,12,11,
        10, 9, 8, 9,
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
