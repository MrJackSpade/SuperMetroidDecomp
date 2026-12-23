namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Coupled.Chapter2;

/// <summary>
///     Writes the classes of a short block's partitions, two at a time, for coupled channels at 15 to 26 kilohertz, at
///     quality 0.5 to 1: an entry for each of the 100 pairs of ten classes.
/// </summary>
public class Chapter2Short : IStaticCodeBook
{
    /// <summary>How many partitions' classes an entry stands for.</summary>
    public int Dimensions { get; } = 2;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
         7,10,12,11,12,13,15,16,18,15,10, 8, 8, 8, 9,10,
        12,13,14,17,10, 7, 7, 7, 7, 8,10,12,15,18,10, 7,
         7, 5, 5, 6, 8,10,13,15,10, 7, 6, 5, 4, 4, 6, 9,
        12,15,11, 7, 7, 5, 4, 3, 4, 7,11,13,12, 9, 8, 7,
         5, 4, 4, 5,10,13,11,11,11, 9, 7, 5, 5, 5, 9,12,
        13,12,13,12,10, 8, 8, 7, 9,13,14,14,14,14,13,11,
        11,10,10,13,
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
