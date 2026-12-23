namespace OggVorbisEncoder.Setup;

/// <summary>How the noise's mask is changed by the band, at one step of quality.</summary>
public class Noise3
{
    /// <summary>The changes of each band.</summary>
    /// <param name="data">The changes at each of three bit rates, in decibels, by the band.</param>
    public Noise3(int[][] data)
    {
        Data = data;
    }

    /// <summary>
    ///     What is added to the mask, in decibels, at each of three bit rates, of which the middle one is used, in each of the
    ///     seventeen half-octave bands from the lowest.
    /// </summary>
    public int[][] Data { get; }
}
