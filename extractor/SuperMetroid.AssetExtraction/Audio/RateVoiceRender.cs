using System.Runtime.CompilerServices;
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
    /// <summary>Native cycles run.</summary>
    private long cycle;
    /// <summary>The next frame at the rate to render.</summary>
    private long frame;

    /// <summary>Creates a render at <paramref name="rate"/>.</summary>
    internal RateVoiceRender(ClipRate rate) => this.rate = rate;

    /// <summary>
    /// Makes room at once for a render that runs to native sample <paramref name="end"/>, in whole frames, so what it
    /// keeps is held without growing: a song's render is long, and grown as it went it was copied again and again.
    /// </summary>
    internal void Reserve(long end)
    {
        long natives = checked(end + ManagedSnesDsp.NativeStereoFramesPerVideoFrame);
        side.EnsureCapacity(checked((int)(natives * 2)));
        dry.EnsureCapacity(checked((int)((rate.Frame(natives) + 1) * 2)));
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cycled(int voice, PlayedSamples played, double position, double step, int envelope, int volumeLeft, int volumeRight, bool dry)
    {
        ref VoiceReading reading = ref voices[voice];
        // The frames change only at a key-on; stored only then, as storing what holds arrays costs the collector's
        // bookkeeping each time.
        if (!reading.Played.SameAs(played))
            reading.Played = played;
        reading.Position = position;
        reading.Step = step;
        reading.Gain = dry ? envelope / 2048.0 : 0;
        reading.Left = volumeLeft / 64.0;
        reading.Right = volumeRight / 64.0;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void CycleEnded(int masterLeft, int masterRight, bool mute)
    {
        // The frames at the rate whose moment falls within this cycle, each read where the voices are by then.
        double framesPerOutput = (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / rate.FramesPerUpdate;
        double moment;
        while ((moment = rate.NativeAt(frame)) < cycle + 1)
        {
            double within = moment - cycle;
            double left = 0, right = 0;
            if (!mute)
            {
                for (int voice = 0; voice < voices.Length; voice++)
                {
                    ref readonly VoiceReading reading = ref voices[voice];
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
        ReadOnlySpan<short> sides = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(side);
        for (int channel = 0; channel < 2; channel++)
            CutChannel(ChannelFrames.Of(sides, channel), channel, first, last, framesPerOutput, output);
        return output;
    }

    /// <summary>Channel <paramref name="channel"/> of <see cref="Cut"/>, frames [<paramref name="first"/>, <paramref name="last"/>) into <paramref name="output"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void CutChannel(ChannelFrames native, int channel, long first, long last, double framesPerOutput, short[] output)
    {
        for (long at = first; at < last; at++)
        {
            double value = dry[(int)(at * 2 + channel)] + BandLimitedRead.At(native, rate.NativeAt(at), framesPerOutput);
            output[(at - first) * 2 + channel] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
        }
    }

    /// <summary>One voice's reading this cycle, changed in place each cycle.</summary>
    private partial struct VoiceReading
    {
        /// <summary>The frames it plays.</summary>
        public PlayedSamples Played;
        /// <summary>Where it reads this cycle.</summary>
        public double Position;
        /// <summary>The frames it advances a cycle.</summary>
        public double Step;
        /// <summary>Its envelope as a share of full, zero when this does not play it.</summary>
        public double Gain;
        /// <summary>Its left volume as a multiplier.</summary>
        public double Left;
        /// <summary>Its right volume as a multiplier.</summary>
        public double Right;
    }
}
