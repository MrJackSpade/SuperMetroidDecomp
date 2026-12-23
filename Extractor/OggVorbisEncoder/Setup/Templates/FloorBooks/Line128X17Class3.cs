namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 3 goes by, in the floor of 128 lines and 17 posts: an entry for
///     each of the 64 ways its three posts may choose among nothing written and three books.
/// </summary>
public class Line128X17Class3 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        3, 6, 10, 17, 4, 8, 11, 20, 8, 10, 11, 20, 20, 20, 20, 20,
        2, 4, 8, 18, 4, 6, 8, 17, 7, 8, 10, 20, 20, 17, 20, 20,
        3, 5, 8, 17, 3, 4, 6, 17, 8, 8, 10, 17, 17, 12, 16, 20,
        13, 13, 15, 20, 10, 10, 12, 20, 15, 14, 15, 20, 20, 20, 19, 19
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
