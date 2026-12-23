namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 3 goes by, in the floor of 512 lines and 17 posts: an entry for
///     each of the 64 ways its three posts may choose among nothing written and three books.
/// </summary>
public class Line512X17Class3 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        2, 4, 6, 17, 4, 5, 7, 17, 8, 7, 10, 17, 17, 17, 17, 17,
        3, 4, 6, 15, 3, 3, 6, 15, 7, 6, 9, 17, 17, 17, 17, 17,
        6, 8, 10, 17, 6, 6, 8, 16, 9, 8, 10, 17, 17, 15, 16, 17,
        17, 17, 17, 17, 12, 15, 15, 16, 12, 15, 15, 16, 16, 16, 16, 16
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
