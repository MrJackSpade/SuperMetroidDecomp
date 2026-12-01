using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The Godot game's sounds at <see cref="SampleRate"/>: each installed clip, rendered at the S-DSP's native rate, carried
/// to it with a band-limited sinc. The Godot game plays its sound files through its own mixer, which nothing ties to the
/// sound clock, so its files need not be at the clock's rate. A looping sound's loop is carried as a seamless cycle of a
/// whole number of frames, the start of the loop scaled to the new rate, so it repeats without a seam.
/// </summary>
internal static partial class EngineAudioResampling
{
    /// <summary>The Godot game's sound files' rate in frames per second.</summary>
    internal const int SampleRate = 48_000;

    /// <summary>
    /// <paramref name="samples"/>, interleaved stereo at <paramref name="fromRate"/>, at <see cref="SampleRate"/>, with its
    /// loop start (when it loops) at the new rate.
    /// </summary>
    internal static (short[] Samples, long? LoopStart) Resample(short[] samples, int fromRate, long? loopStart)
    {
        const int channels = 2;
        long frames = samples.Length / channels;
        double ratio = (double)SampleRate / fromRate;
        // The intro keeps the rate exactly; the loop's cycle is fitted to a whole number of frames, so it plays at most
        // half a frame per cycle faster or slower than the rate.
        long outputStart = loopStart is long start ? (long)Math.Round(start * ratio) : 0;
        long outputFrames = loopStart is long begin
            ? outputStart + Math.Max(1, (long)Math.Round((frames - begin) * ratio))
            : Math.Max(1, (long)Math.Round(frames * ratio));
        double loopStep = loopStart is long first ? (double)(frames - first) / (outputFrames - outputStart) : 0;

        var output = new short[checked(outputFrames * channels)];
        for (int channel = 0; channel < channels; channel++)
        {
            var source = new Channel(samples, channel, frames, loopStart);
            for (long frame = 0; frame < outputFrames; frame++)
            {
                double position = loopStart is long cycle && frame >= outputStart
                    ? cycle + (frame - outputStart) * loopStep
                    : frame / ratio;
                double value = BandLimitedRead.At(source, position, 1 / ratio);
                output[frame * channels + channel] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
            }
        }
        return (output, loopStart is null ? null : outputStart);
    }

    /// <summary>One channel of a clip: silent before its start, and past its end silent or round its loop.</summary>
    /// <param name="samples">The interleaved stereo clip.</param>
    /// <param name="channel">The channel, 0 left and 1 right.</param>
    /// <param name="frames">The clip's frames.</param>
    /// <param name="loopStart">Where its loop starts, or null when it does not loop.</param>
    private readonly partial struct Channel(short[] samples, int channel, long frames, long? loopStart) : IFrameSource
    {
        /// <inheritdoc />
        public double At(int index)
        {
            if (index < 0)
                return 0;
            long frame = index;
            if (frame >= frames)
            {
                if (loopStart is not long start)
                    return 0;
                frame = start + (frame - start) % (frames - start);
            }
            return samples[frame * 2 + channel];
        }
    }
}
