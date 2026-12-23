namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

/// <summary>
///     Writes how far a post is from the height foretold by its neighbours, 0 to 3, in the floor of 256 lines and 4 posts
///     for low bit rates: the smallest of its four books.
/// </summary>
public class Line256X4LowSub0 : IStaticCodeBook
{
    /// <summary>An entry is one number, for one post.</summary>
    public int Dimensions { get; } = 1;

    /// <inheritdoc/>
    public byte[] LengthList { get; } = {
        1, 3, 2, 3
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
