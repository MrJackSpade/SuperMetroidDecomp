namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 4 goes by, in the floor of 2048 lines and 27 posts: an entry for
///     each of the 64 ways its three posts may choose among nothing written and three books.
/// </summary>
public class Line2048X27Class4 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        2, 4, 7, 13, 4, 5, 7, 15, 8, 7, 10, 16, 16, 14, 16, 16,
        2, 4, 7, 16, 3, 4, 7, 14, 8, 8, 10, 16, 16, 16, 15, 16,
        6, 8, 11, 16, 7, 7, 9, 16, 11, 9, 13, 16, 16, 16, 15, 16,
        16, 16, 16, 16, 14, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16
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
