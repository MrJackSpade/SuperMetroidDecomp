namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 3 goes by, in the floor of 128 lines and 11 posts: an entry for
///     each of the 64 ways its three posts may choose among nothing written and three books.
/// </summary>
public class Line128X11Class3 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        7, 6, 9, 17, 7, 6, 8, 17, 12, 9, 11, 16, 16, 16, 16, 16,
        5, 4, 7, 16, 5, 3, 6, 14, 9, 6, 8, 15, 16, 16, 16, 16,
        5, 4, 6, 13, 3, 2, 4, 11, 7, 4, 6, 13, 16, 11, 10, 14,
        12, 12, 12, 16, 9, 7, 10, 15, 12, 9, 11, 16, 16, 15, 15, 16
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
