namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 2 goes by, in the floor of 128 lines and 11 posts: an entry for
///     each of the 64 ways its three posts may choose among nothing written and three books.
/// </summary>
public class Line128X11Class2 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        1, 6, 12, 16, 4, 12, 15, 16, 9, 15, 16, 16, 16, 16, 16, 16,
        2, 5, 11, 16, 5, 11, 13, 16, 9, 13, 16, 16, 16, 16, 16, 16,
        4, 8, 12, 16, 5, 9, 12, 16, 9, 13, 15, 16, 16, 16, 16, 16,
        15, 16, 16, 16, 11, 14, 13, 16, 12, 15, 16, 16, 16, 16, 16, 15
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
