namespace OggVorbisEncoder.Setup;

/// <summary>How a residue takes its channels and its partitions' lines; each number is what the stream's header has for it.</summary>
public enum ResidueType
{
    /// <summary>The format's first type, which this encoder cannot write; the shared templates have it until a stream's type is given.</summary>
    Zero = 0,

    /// <summary>Each channel by itself, a codeword's values being lines side by side.</summary>
    One = 1,

    /// <summary>All channels as one, their lines taken in turn, and then as <see cref="One"/>.</summary>
    Two = 2
}
