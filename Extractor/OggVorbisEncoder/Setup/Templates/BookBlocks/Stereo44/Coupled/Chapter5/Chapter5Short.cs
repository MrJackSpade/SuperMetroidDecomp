namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter5;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 26 to 200 kilohertz, at
///     quality 0.5 to 0.6: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter5Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         5, 8,10,14,11,11,12,16,15,17, 5, 5, 7, 9, 7, 8,
        10,13,17,17, 7, 5, 5,10, 5, 7, 8,11,13,15,10, 8,
        10, 8, 8, 8,11,15,18,18, 8, 5, 5, 8, 3, 4, 6,10,
        14,16, 9, 7, 6, 7, 4, 3, 5, 9,14,18,10, 9, 8,10,
         6, 5, 6, 9,14,18,12,12,11,12, 8, 7, 8,11,14,18,
        14,13,12,10, 7, 5, 6, 9,14,18,14,14,13,10, 6, 5,
         6, 8,11,16,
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
