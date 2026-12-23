namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes which book each post of a partition of class 1 goes by, in the floor of 128 lines and 11 posts: an entry for
///     each of the 8 ways its three posts may choose between two books.
/// </summary>
public class Line128X11Class1 : IStaticCodeBook
{
    /// <summary>An entry is one number, the choices of all the partition's posts together.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        1, 6, 3, 7, 2, 4, 5, 7
    };

    /// <summary>None: an entry's number is all it stands for, one bit of it for each post, the first post's the lowest.</summary>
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
