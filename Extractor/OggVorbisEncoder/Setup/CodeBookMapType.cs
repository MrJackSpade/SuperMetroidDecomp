namespace OggVorbisEncoder.Setup;

/// <summary>How a codebook gives the values its entries stand for; each number is what the stream's header has for it.</summary>
public enum CodeBookMapType : int
{
    /// <summary>It gives none: an entry stands for its own number alone, as in the books of the floors.</summary>
    None = 0,

    /// <summary>It lists the values one element may have, and the entries are every way of choosing one for each element.</summary>
    Implicit = 1, // implicitly populated values from map column

    /// <summary>It lists every value of every entry.</summary>
    Listed = 2 // listed arbitrary values
}
