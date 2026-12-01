namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Frames of a sampled signal by index, silent or wrapped outside its stored frames as the source defines.</summary>
internal interface IFrameSource
{
    /// <summary>
    /// The frames from <paramref name="first"/> on, as many as <paramref name="into"/> holds: read in one pass, which a
    /// read about every output frame does many millions of times.
    /// </summary>
    void Read(int first, Span<double> into);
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
        int centre = (int)Math.Floor(position);
        double sum = 0;
        if (framesPerOutput <= 1)
        {
            // No low-pass: the kernel at its own width, the most common read by far, without its scaling by one.
            int nearest = centre - KernelHalfWidth + 1;
            Span<double> near = Window(2 * KernelHalfWidth);
            source.Read(nearest, near);
            for (int at = 0; at < near.Length; at++)
            {
                double distance = Math.Abs(position - (nearest + at));
                if (distance >= KernelHalfWidth)
                    continue;
                sum += near[at] * Kernel[(int)(distance * KernelResolution)];
            }

            return sum;
        }

        double cutoff = 1 / framesPerOutput;
        int reach = (int)Math.Ceiling(KernelHalfWidth / cutoff);
        int first = centre - reach + 1, count = 2 * reach;
        Span<double> frames = Window(count);
        source.Read(first, frames);
        for (int at = 0; at < count; at++)
        {
            double distance = Math.Abs(position - (first + at)) * cutoff;
            if (distance >= KernelHalfWidth)
                continue;
            sum += frames[at] * Kernel[(int)(distance * KernelResolution)];
        }
        return sum * cutoff;
    }

    /// <summary>Each thread's room for the frames a read takes, kept from read to read: filled before it is read.</summary>
    [ThreadStatic]
    private static double[]? window;

    /// <summary>Room for <paramref name="count"/> frames, this thread's own.</summary>
    private static Span<double> Window(int count)
    {
        if (window is null || window.Length < count)
            window = new double[Math.Max(count, 64)];
        return window.AsSpan(0, count);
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
