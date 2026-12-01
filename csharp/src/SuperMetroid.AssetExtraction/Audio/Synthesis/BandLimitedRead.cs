namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Frames of a sampled signal by index, silent or wrapped outside its stored frames as the source defines.</summary>
internal interface IFrameSource
{
    /// <summary>Frame <paramref name="index"/>.</summary>
    double At(int index);
}

/// <summary>
/// Reads a sampled signal at a fractional position with a Blackman-windowed sinc, low-passed below the reader's own
/// Nyquist when it steps through the source faster than one frame per output frame.
/// </summary>
internal static partial class BandLimitedRead
{
    /// <summary>Zero crossings of the kernel on each side of its centre.</summary>
    private const int KernelHalfWidth = 8;

    /// <summary>Kernel table entries per zero crossing.</summary>
    private const int KernelResolution = 512;

    /// <summary>The kernel from 0 to <see cref="KernelHalfWidth"/>.</summary>
    private static readonly float[] Kernel = BuildKernel();

    /// <summary>
    /// The source at <paramref name="position"/>, read by an output that steps <paramref name="framesPerOutput"/> source
    /// frames per frame.
    /// </summary>
    internal static double At<TSource>(TSource source, double position, double framesPerOutput) where TSource : IFrameSource
    {
        double cutoff = framesPerOutput > 1 ? 1 / framesPerOutput : 1;
        int reach = (int)Math.Ceiling(KernelHalfWidth / cutoff);
        int centre = (int)Math.Floor(position);
        double sum = 0;
        for (int index = centre - reach + 1; index <= centre + reach; index++)
        {
            double distance = Math.Abs(position - index) * cutoff;
            if (distance >= KernelHalfWidth)
                continue;
            sum += source.At(index) * Kernel[(int)(distance * KernelResolution)];
        }
        return sum * cutoff;
    }

    /// <summary>Tabulates the Blackman-windowed sinc.</summary>
    private static float[] BuildKernel()
    {
        var table = new float[KernelHalfWidth * KernelResolution + 1];
        for (int entry = 0; entry < table.Length; entry++)
        {
            double x = (double)entry / KernelResolution;
            double sinc = x == 0 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
            double window = 0.42 + 0.5 * Math.Cos(Math.PI * x / KernelHalfWidth) + 0.08 * Math.Cos(2 * Math.PI * x / KernelHalfWidth);
            table[entry] = (float)(sinc * window);
        }
        return table;
    }
}
