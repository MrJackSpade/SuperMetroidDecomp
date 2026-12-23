namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes how far a post of class 2 is from the height foretold by its neighbours, 32 to 127, in the floor of 1024 lines
///     and 27 posts: the greater of the class's two books. The first 32 entries have no codeword, as the smaller book has them.
/// </summary>
public class Line1024X27_2Sub1 : IStaticCodeBook
{
    /// <summary>An entry is one number, for one post.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        4, 3, 4, 3, 4, 4, 5, 4, 5, 4, 5, 5, 6, 5, 6, 5,
        7, 5, 7, 6, 7, 6, 8, 7, 8, 7, 8, 7, 9, 8, 9, 9,
        9, 9, 10, 10, 10, 11, 9, 12, 9, 12, 9, 15, 10, 14, 9, 13,
        10, 13, 10, 12, 10, 12, 10, 13, 10, 12, 11, 13, 11, 14, 12, 13,
        13, 14, 14, 13, 14, 15, 14, 16, 13, 13, 14, 16, 16, 16, 16, 16,
        16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 15, 15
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
