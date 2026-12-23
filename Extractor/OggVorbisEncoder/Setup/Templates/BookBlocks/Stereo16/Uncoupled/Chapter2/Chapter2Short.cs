namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter2;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for channels each by itself at 15 to 26 kilohertz, at
///     quality 0.5 to 1: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter2Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         8,11,13,13,15,16,19,19,19,19,11, 8, 8, 9, 9,11,
        13,15,19,20,14, 8, 7, 7, 8, 9,12,13,15,20,15, 9,
         6, 5, 5, 7,10,12,14,18,14, 9, 7, 5, 3, 4, 7,10,
        12,16,13,10, 8, 6, 3, 3, 5, 8,11,14,11,10, 9, 7,
         5, 4, 4, 6,11,14,10,10,10, 8, 6, 5, 5, 6,10,14,
        10,10,10, 9, 8, 7, 7, 7,10,14,11,12,12,12,11,10,
        10,10,12,16,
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
