using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// A render at another <see cref="ClipRate"/> of what the S-DSP plays: the DSP runs as ever, keying the voices and running
/// their envelopes, volumes, noise and echo cycle by cycle, while this reads every sample voice band-limited at each
/// frame of the rate, at the exact place the DSP's voice is in its sample at that moment. The DSP's echo and noise-voice
/// output, which this does not play itself, is carried to the rate with the same band-limited read and added. The whole
/// render from frame 0 is kept, so any span of native samples can be cut out of it at the rate.
/// </summary>
internal sealed partial class RateVoiceRender : IDspVoiceTap
{
    /// <summary>The rate rendered at.</summary>
    private readonly ClipRate rate;
    /// <summary>Each voice's reading this cycle.</summary>
    private readonly VoiceReading[] voices = new VoiceReading[ManagedSnesDsp.VoiceCount];
    /// <summary>The sample voices' interleaved stereo at the rate, from frame 0, before the master volume's clamp.</summary>
    private readonly List<float> dry = [];
    /// <summary>The DSP's echo and noise-voice output, interleaved stereo at the native rate, from frame 0.</summary>
    private readonly List<short> side = [];
    /// <summary>How many frames at the rate one thread of a cut reads together.</summary>
    private const int CutBlock = 1 << 14;

    /// <summary>Native cycles run.</summary>
    private long cycle;
    /// <summary>The next frame at the rate to render.</summary>
    private long frame;

    /// <summary>Creates a render at <paramref name="rate"/>.</summary>
    internal RateVoiceRender(ClipRate rate) => this.rate = rate;

    /// <inheritdoc />
    public void Cycled(int voice, PlayedSamples played, double position, double step, int envelope, int volumeLeft, int volumeRight, bool dry) =>
        voices[voice] = new VoiceReading(played, position, step, dry ? envelope / 2048.0 : 0, volumeLeft / 64.0, volumeRight / 64.0);

    /// <inheritdoc />
    public void CycleEnded(int masterLeft, int masterRight, bool mute)
    {
        // The frames at the rate whose moment falls within this cycle, each read where the voices are by then.
        double framesPerOutput = (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / rate.FramesPerUpdate;
        while (rate.NativeAt(frame) < cycle + 1)
        {
            double within = rate.NativeAt(frame) - cycle;
            double left = 0, right = 0;
            if (!mute)
            {
                foreach (VoiceReading reading in voices)
                {
                    if (reading.Gain == 0)
                        continue;
                    double value = BandLimitedRead.At(reading.Played, reading.Position + reading.Step * within, reading.Step * framesPerOutput)
                        * reading.Gain;
                    left += value * reading.Left;
                    right += value * reading.Right;
                }
            }
            dry.Add((float)(left * masterLeft / 128));
            dry.Add((float)(right * masterRight / 128));
            frame++;
        }
        cycle++;
    }

    /// <inheritdoc />
    public void FrameEnded(ReadOnlySpan<short> side) => this.side.AddRange(side);

    /// <summary>
    /// The render of native samples [<paramref name="start"/>, <paramref name="end"/>) at the rate, as 16-bit interleaved
    /// stereo: the sample voices with the echo and noise carried over and added, held within 16 bits as the DSP holds its
    /// own output.
    /// </summary>
    /// <exception cref="InvalidOperationException">The span reaches past what has been rendered.</exception>
    internal short[] Cut(long start, long end)
    {
        long first = rate.Frame(start), last = rate.Frame(end);
        if (last * 2 > dry.Count || end * 2 > side.Count)
            throw new InvalidOperationException($"Native samples {start} to {end} reach past the {side.Count / 2} rendered.");
        double framesPerOutput = (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / rate.FramesPerUpdate;
        var output = new short[checked((last - first) * 2)];
        // Each frame is read on its own, so blocks of them are read on every core at once.
        long blocks = (last - first + CutBlock - 1) / CutBlock;
        Parallel.For(0L, blocks * 2, piece =>
        {
            int channel = (int)(piece % 2);
            var native = new NativeChannel(side, channel);
            long from = first + piece / 2 * CutBlock, to = Math.Min(last, from + CutBlock);
            for (long at = from; at < to; at++)
            {
                double value = dry[(int)(at * 2 + channel)] + BandLimitedRead.At(native, rate.NativeAt(at), framesPerOutput);
                output[(at - first) * 2 + channel] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
            }
        });
        return output;
    }

    /// <summary>One voice's reading this cycle.</summary>
    /// <param name="Played">The frames it plays.</param>
    /// <param name="Position">Where it reads this cycle.</param>
    /// <param name="Step">The frames it advances a cycle.</param>
    /// <param name="Gain">Its envelope as a share of full, zero when this does not play it.</param>
    /// <param name="Left">Its left volume as a multiplier.</param>
    /// <param name="Right">Its right volume as a multiplier.</param>
    private readonly partial record struct VoiceReading(PlayedSamples Played, double Position, double Step, double Gain, double Left, double Right);

    /// <summary>One channel of the native side output, silent outside what was rendered.</summary>
    /// <param name="side">The interleaved stereo side output.</param>
    /// <param name="channel">The channel, 0 left and 1 right.</param>
    private readonly partial struct NativeChannel(List<short> side, int channel) : IFrameSource
    {
        /// <inheritdoc />
        public void Read(int first, Span<double> into)
        {
            ReadOnlySpan<short> frames = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(side);
            for (int at = 0; at < into.Length; at++)
            {
                int index = first + at;
                into[at] = index < 0 || index * 2 + channel >= frames.Length ? 0 : frames[index * 2 + channel];
            }
        }
    }
}
