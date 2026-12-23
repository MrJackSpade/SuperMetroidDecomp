namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo8.Uncoupled.Chapter1;

/// <summary>
///     Writes the classes of a block's partitions, two at a time, for channels each by itself at 8 to 15 kilohertz, at
///     quality 0 to 1, where all blocks are of one size: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter1Single : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         4, 7,13, 9,15, 9,16, 8,10,13, 7, 5, 8, 6, 9, 7,
        10, 7,10,11,11, 6, 7, 8, 8, 9, 9, 9,12,16, 8, 5,
         8, 6, 8, 6, 9, 7,10,12,11, 7, 7, 7, 6, 7, 7, 7,
        11,15, 7, 5, 8, 6, 7, 5, 7, 6, 9,13,13, 9, 9, 8,
         6, 6, 5, 5, 9,14, 8, 6, 8, 6, 6, 4, 5, 3, 5,13,
         9, 9,11, 8,10, 7, 8, 4, 5,12,11,16,17,15,17,12,
        13, 8, 8,15,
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
