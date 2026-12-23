namespace OggVorbisEncoder.Setup;

/// <summary>
///     How two channels are coupled at one step of quality, each value for every one of the <see cref="PsyGlobal.PacketBlobs"/>
///     bit rates a packet may be tried at, of which the middle one is used.
/// </summary>
public class AdjStereo
{
    /// <summary>How two channels are coupled.</summary>
    /// <param name="pre">How loud a line below the point limit must be to be coupled without loss.</param>
    /// <param name="post">How loud one above it must be.</param>
    /// <param name="kilohertz">Where the point limit is.</param>
    /// <param name="lowPassKilohertz">Where the coupling ends.</param>
    public AdjStereo(
        int[] pre,
        int[] post,
        float[] kilohertz,
        float[] lowPassKilohertz)
    {
        Pre = pre;
        Post = post;
        Kilohertz = kilohertz;
        LowPassKilohertz = lowPassKilohertz;
    }

    /// <summary>How loud a line below the point limit must be over its floor to be coupled without loss, as a step from 0 to 8.</summary>
    public int[] Pre { get; }

    /// <summary>How loud a line above the point limit must be over its floor to be coupled without loss, as a step from 0 to 8.</summary>
    public int[] Post { get; }

    /// <summary>The point limit, in kilohertz, from which up the noise is made up for.</summary>
    public float[] Kilohertz { get; }

    /// <summary>The frequency, in kilohertz, from which up the channels are not coupled.</summary>
    public float[] LowPassKilohertz { get; }
}
