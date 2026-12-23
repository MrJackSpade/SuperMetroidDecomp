namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter4;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.4 to 0.5: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter4Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         4, 7,14,10,15,10,12,15,16,15, 4, 2,11, 5,10, 6,
         8,11,14,14,14,10, 7,11, 6, 8,10,11,13,15, 9, 4,
        11, 5, 9, 6, 9,12,14,15,14, 9, 6, 9, 4, 5, 7,10,
        12,13, 9, 5, 7, 6, 5, 5, 7,10,13,13,10, 8, 9, 8,
         7, 6, 8,10,14,14,13,11,10,10, 7, 7, 8,11,14,15,
        13,12, 9, 9, 6, 5, 7,10,14,17,15,13,11,10, 6, 6,
         7, 9,12,17,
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
