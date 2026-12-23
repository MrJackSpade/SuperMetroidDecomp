namespace OggVorbisEncoder.Setup;

/// <summary>How noise masks by how far it stands over the noise about it.</summary>
public class CompandBlock
{
    /// <summary>A table of the mask.</summary>
    /// <param name="data">What the mask is at each whole decibel, from 0 to 39.</param>
    public CompandBlock(int[] data)
    {
        Data = data;
    }

    /// <summary>What is added to the noise's own level for its mask, in decibels, at each whole decibel of its spread from 0 to 39.</summary>
    public int[] Data { get; }
}
