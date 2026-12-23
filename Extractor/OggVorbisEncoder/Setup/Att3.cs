namespace OggVorbisEncoder.Setup;

/// <summary>How much tones mask at one step of quality.</summary>
public class Att3
{
    /// <summary>How much tones mask.</summary>
    /// <param name="att">What is added to the whole mask, at each of three bit rates.</param>
    /// <param name="boost">What is added to a masking curve at the tone itself.</param>
    /// <param name="decay">What is added to it besides for each eighth of an octave from the tone.</param>
    public Att3(int[] att, float boost, float decay)
    {
        Att = att;
        Boost = boost;
        Decay = decay;
    }

    /// <summary>What is added to the whole mask of the tones, in decibels, at each of three bit rates; the middle one is used.</summary>
    public int[] Att { get; }

    /// <summary>What is added to a masking curve at the tone itself, in decibels.</summary>
    public float Boost { get; }

    /// <summary>What is added to the curve besides for each eighth of an octave from the tone, in decibels, until the two cancel out.</summary>
    public float Decay { get; }
}
