namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter2;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.2 to 0.3: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter2Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        11, 9,13,12,12,11,12,12,13,15, 8, 2,11, 4, 8, 5,
         7,10,12,15,13, 7,10, 9, 8, 8,10,13,17,17,11, 4,
        12, 5, 9, 5, 8,11,14,16,12, 6, 8, 7, 6, 6, 8,11,
        13,16,11, 4, 9, 5, 6, 4, 6,10,13,16,11, 6,11, 7,
         7, 6, 7,10,13,15,13, 9,12, 9, 8, 6, 8,10,12,14,
        14,10,10, 8, 6, 5, 6, 9,11,13,15,11,11, 9, 6, 5,
         6, 8, 9,12,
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
