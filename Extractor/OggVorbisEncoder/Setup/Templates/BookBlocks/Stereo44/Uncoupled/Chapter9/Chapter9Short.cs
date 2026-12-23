namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter9;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for channels each by itself at 26 to 200 kilohertz,
///     at quality 0.9 to 1: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter9Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         9,16,18,18,17,17,17,17,17,17, 5, 8,11,12,11,12,
        17,17,16,16, 6, 6, 8, 8, 9,10,14,15,16,16, 6, 7,
         7, 4, 6, 9,13,16,16,16, 6, 6, 7, 4, 5, 8,11,15,
        17,16, 7, 6, 7, 6, 6, 8, 9,10,14,16,11, 8, 8, 7,
         6, 6, 3, 4,10,15,14,12,12,10, 5, 6, 3, 3, 8,13,
        15,17,15,11, 6, 8, 6, 6, 9,14,17,15,15,12, 8,10,
         9, 9,12,15,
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
