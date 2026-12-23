namespace OggVorbisEncoder.Setup;

/// <summary>A kind of block of a stream, which each packet names by its place in the stream's list.</summary>
public struct Mode
{
    /// <summary>The size of the block: 0 for short, 1 for long.</summary>
    public int BlockFlag;
    /// <summary>The shape of the window; the format has 0 alone.</summary>
    public int WindowType;
    /// <summary>The transform; the format has 0 alone, the MDCT.</summary>
    public int TransformType;
    /// <summary>The mapping the block goes by, by its place in the stream's list.</summary>
    public int Mapping;

    /// <summary>A kind of block.</summary>
    /// <param name="blockFlag">Its size: 0 for short, 1 for long.</param>
    /// <param name="windowType">The shape of its window, 0.</param>
    /// <param name="transformType">Its transform, 0.</param>
    /// <param name="mapping">The mapping it goes by, by its place in the stream's list.</param>
    public Mode(
        int blockFlag,
        int windowType,
        int transformType,
        int mapping)
    {
        BlockFlag = blockFlag;
        WindowType = windowType;
        TransformType = transformType;
        Mapping = mapping;
    }
}
