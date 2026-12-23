namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 3 goes by, in the floor of 2048 lines and 27 posts: an entry for
///     each of the 256 ways its four posts may choose among nothing written and three books.
/// </summary>
public class Line2048X27Class3 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        3, 3, 6, 16, 5, 5, 7, 16, 9, 8, 11, 16, 16, 16, 16, 16,
        5, 5, 8, 16, 5, 5, 7, 16, 8, 7, 9, 16, 16, 16, 16, 16,
        9, 9, 12, 16, 6, 8, 11, 16, 9, 10, 11, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 13, 16, 16, 16, 15, 16, 16, 16, 16, 16, 16, 16,
        5, 4, 7, 16, 6, 5, 8, 16, 9, 8, 10, 16, 16, 16, 16, 16,
        5, 5, 7, 15, 5, 4, 6, 15, 7, 6, 8, 16, 16, 16, 16, 16,
        9, 9, 11, 15, 7, 7, 9, 16, 8, 8, 9, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 15, 15, 15, 16, 15, 15, 14, 16, 16, 16, 16, 16,
        8, 8, 11, 16, 8, 9, 10, 16, 11, 10, 14, 16, 16, 16, 16, 16,
        6, 8, 10, 16, 6, 7, 10, 16, 8, 8, 11, 16, 14, 16, 16, 16,
        10, 11, 14, 16, 9, 9, 11, 16, 10, 10, 11, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 15, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        12, 16, 15, 16, 12, 14, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16
    };

    /// <summary>None: an entry's number is all it stands for, two bits of it for each post, the first post's the lowest.</summary>
    public CodeBookMapType MapType { get; } = CodeBookMapType.None;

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
