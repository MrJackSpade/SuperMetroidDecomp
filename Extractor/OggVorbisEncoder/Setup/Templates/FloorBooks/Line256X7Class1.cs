namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 1 goes by, in the floor of 256 lines and 7 posts: an entry for
///     each of the 256 ways its four posts may choose among nothing written and three books.
/// </summary>
public class Line256X7Class1 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        5, 6, 8, 15, 6, 9, 10, 15, 10, 11, 12, 15, 15, 15, 15, 15,
        4, 6, 7, 15, 6, 7, 8, 15, 9, 8, 9, 15, 15, 15, 15, 15,
        6, 8, 9, 15, 7, 7, 8, 15, 10, 9, 10, 15, 15, 15, 15, 15,
        15, 13, 15, 15, 15, 10, 11, 15, 15, 13, 13, 15, 15, 15, 15, 15,
        4, 6, 7, 15, 6, 8, 9, 15, 10, 10, 12, 15, 15, 15, 15, 15,
        2, 5, 6, 15, 5, 6, 7, 15, 8, 6, 7, 15, 15, 15, 15, 15,
        5, 6, 8, 15, 5, 6, 7, 15, 9, 6, 7, 15, 15, 15, 15, 15,
        14, 12, 13, 15, 12, 10, 11, 15, 15, 15, 15, 15, 15, 15, 15, 15,
        7, 8, 9, 15, 9, 10, 10, 15, 15, 14, 14, 15, 15, 15, 15, 15,
        5, 6, 7, 15, 7, 8, 9, 15, 12, 9, 10, 15, 15, 15, 15, 15,
        7, 7, 9, 15, 7, 7, 8, 15, 12, 8, 9, 15, 15, 15, 15, 15,
        13, 13, 14, 15, 12, 11, 12, 15, 15, 15, 15, 15, 15, 15, 15, 15,
        15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
        13, 13, 13, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15,
        15, 12, 13, 15, 15, 12, 13, 15, 15, 14, 15, 15, 15, 15, 15, 15,
        15, 15, 15, 15, 15, 15, 13, 15, 15, 15, 15, 15, 15, 15, 15, 15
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
