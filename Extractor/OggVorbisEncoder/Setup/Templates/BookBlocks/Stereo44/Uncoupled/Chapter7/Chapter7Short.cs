namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter7;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for channels each by itself at 26 to 200 kilohertz,
///     at quality 0.7 to 0.8: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter7Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5,12,17,16,16,17,17,17,17,17, 4, 7,11,11,12, 9,
        17,10,17,17, 7, 7, 8, 9, 7, 9,11,10,15,17, 7, 9,
        10,11,10,12,14,12,16,17, 7, 8, 5, 7, 4, 7, 7, 8,
        16,16, 6,10, 9,10, 7,10,11,11,16,17, 6, 8, 8, 9,
         5, 7, 5, 8,16,17, 5, 5, 8, 7, 6, 7, 7, 6, 6,14,
        12,10,12,11, 7,11, 4, 4, 2, 7,17,15,15,15, 8,15,
         6, 8, 5, 9,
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
