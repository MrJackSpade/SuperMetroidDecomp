namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes how far a post of class 0 is from the height foretold by its neighbours, 0 to 127, in the floor of 128 lines
///     and 11 posts: the only book of the class, which therefore has none to say which book a post goes by.
/// </summary>
public class Line128X11_0Sub0 : IStaticCodeBook
{
    /// <summary>An entry is one number, for one post.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        5, 5, 5, 5, 5, 5, 6, 5, 6, 5, 6, 5, 6, 5, 6, 5,
        6, 5, 6, 5, 6, 5, 6, 5, 6, 5, 6, 6, 6, 6, 7, 6,
        7, 6, 7, 6, 7, 6, 7, 6, 7, 6, 8, 6, 8, 6, 8, 7,
        8, 7, 8, 7, 8, 7, 9, 7, 9, 8, 9, 8, 9, 8, 10, 8,
        10, 9, 10, 9, 10, 9, 11, 9, 11, 9, 10, 10, 11, 10, 11, 10,
        11, 11, 11, 11, 11, 11, 12, 13, 14, 14, 14, 15, 15, 16, 16, 16,
        17, 15, 16, 15, 16, 16, 17, 17, 16, 17, 17, 17, 17, 17, 17, 17,
        17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17
    };

    /// <summary>None: an entry's number is itself what the post is written as.</summary>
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
