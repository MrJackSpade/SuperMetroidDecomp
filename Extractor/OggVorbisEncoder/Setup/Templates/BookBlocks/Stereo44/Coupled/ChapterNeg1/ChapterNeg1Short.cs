namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ChapterNeg1;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality -0.1 to 0: an entry for each of the 81 pairs of nine classes.
/// </summary>
public class ChapterNeg1Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        10, 9,12,15,12,13,16,14,16, 7, 1, 5,14, 7,10,13,
        16,16, 9, 4, 6,16, 8,11,16,16,16,14, 4, 7,16, 9,
        12,14,16,16,10, 5, 7,14, 9,12,14,15,15,13, 8, 9,
        14,10,12,13,14,15,13, 9, 9, 7, 6, 8,11,12,12,14,
         8, 8, 5, 4, 5, 8,11,12,16,10,10, 6, 5, 6, 8, 9,
        10,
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
