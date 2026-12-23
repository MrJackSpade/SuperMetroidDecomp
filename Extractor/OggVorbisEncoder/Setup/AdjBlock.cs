namespace OggVorbisEncoder.Setup;

/// <summary>How the masking curves of tones are raised or lowered in each band, at one step of quality.</summary>
public class AdjBlock
{
    /// <summary>The changes of each band.</summary>
    /// <param name="block">The changes, in decibels, of the seventeen half-octave bands from the lowest.</param>
    public AdjBlock(int[] block)
    {
        Block = block;
    }

    /// <summary>The changes, in decibels, of the seventeen half-octave bands from the lowest.</summary>
    public int[] Block { get; }
}
