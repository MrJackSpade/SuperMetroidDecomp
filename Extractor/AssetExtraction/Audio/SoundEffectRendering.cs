using System.Runtime.InteropServices;
using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// Renders one sound-effect request alone from the driver's power-on state (#1305): the common
/// upload and the bank context's upload on frame 0, the request written on frame 1, and PCM
/// collected from the poll that accepts it. A one-shot effect renders as one layer; a
/// never-ending effect renders one looping layer per channel, each with only its own voice in the
/// mix, because the channels loop independently and their joint period can run for minutes. At a
/// rate other than the S-DSP's own a channel's loop is no whole number of frames, so each is
/// retimed to the nearest whole number (<see cref="RetimedLayer"/>): never off by a frame a loop.
/// </summary>
internal static partial class SoundEffectRendering
{
    /// <summary>A rendered one-shot effect: its clip through the release and its logical end.</summary>
    /// <param name="Clip">Interleaved stereo PCM from the start, ending at the last nonzero frame; empty for a silent effect.</param>
    /// <param name="ActiveFrames">Frames from the start to the library's logical end.</param>
    internal sealed partial record OneShot(short[] Clip, long ActiveFrames);

    /// <summary>One channel of a never-ending effect: its clip through its second state repeat and its loop.</summary>
    /// <param name="Clip">Interleaved stereo PCM of the channel's voice from the start to its E2.</param>
    /// <param name="LoopStart">The channel's E1: the clip repeats [E1, E2).</param>
    internal sealed partial record LoopingLayer(short[] Clip, long LoopStart);

    /// <summary>
    /// Prepares <paramref name="renderer"/>, attached to <paramref name="observer"/>, having uploaded the common and
    /// <paramref name="context"/> banks on frame 0 (rendered when <paramref name="synthesize"/>,
    /// otherwise only sequenced) and queued <paramref name="library"/>'s request
    /// <paramref name="command"/> for frame 1, once <paramref name="loaded"/>, when given, has changed what the loads
    /// left in the sound program's memory.
    /// </summary>
    /// <param name="renderer">A renderer that has advanced no frame yet; it is left at frame 1, before the request applies.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the request is sent to.</param>
    /// <param name="command">The request byte.</param>
    /// <param name="observer">Follows the request through the driver from here on.</param>
    /// <param name="synthesize">Whether PCM is to be rendered, so that the DSP is clocked from frame 0; false for the driver alone.</param>
    /// <param name="loaded">Changes what the loads left in the sound program's memory before the request; null changes nothing.</param>
    internal static void Start(
        SpcAudioClipRenderer renderer,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        SoundEffectObserver observer,
        bool synthesize,
        Action<SpcRam>? loaded = null)
    {
        renderer.Observe(observer);
        renderer.LoadBank(AudioAssetCatalogDefinitions.Common.AudioSet);
        if (context is not null)
            renderer.LoadBank(context.Value);
        if (synthesize)
            renderer.RenderFrame(new short[SpcAudioClipRenderer.NativeSamplesPerFrame]);
        else
            renderer.AdvanceSequencerFrame();
        loaded?.Invoke(renderer.Player.ram);
        renderer.RequestSound(SoundEffectCommands.Decode(library, command));
    }

    /// <summary>
    /// Renders frames, appending the samples from the observed start on to <paramref name="pcm"/>,
    /// until <paramref name="done"/> holds for the frame just rendered.
    /// </summary>
    /// <param name="renderer">The renderer, prepared by <see cref="Start"/>.</param>
    /// <param name="observer">Knows the sample the driver accepted the request on.</param>
    /// <param name="pcm">The interleaved stereo samples collected.</param>
    /// <param name="done">Asked after each frame, with its samples. At least one frame is rendered.</param>
    internal static void RenderFromStart(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, Func<short[], bool> done)
    {
        short[] frame = new short[SpcAudioClipRenderer.NativeSamplesPerFrame];
        do
            RenderFrameFromStart(renderer, observer, pcm, frame);
        while (!done(frame));
    }

    /// <summary>
    /// Renders frames as <see cref="RenderFromStart"/> does until <paramref name="finished"/> yields its result for the
    /// frame just rendered, and returns that result.
    /// </summary>
    /// <typeparam name="T">What is waited for.</typeparam>
    /// <param name="renderer">The renderer, prepared by <see cref="Start"/>.</param>
    /// <param name="observer">Knows the sample the driver accepted the request on.</param>
    /// <param name="pcm">The interleaved stereo samples collected.</param>
    /// <param name="finished">Asked after each frame, with its samples; null to go on.</param>
    private static T RenderUntil<T>(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, Func<short[], T?> finished)
        where T : class
    {
        short[] frame = new short[SpcAudioClipRenderer.NativeSamplesPerFrame];
        T? result;
        do
        {
            RenderFrameFromStart(renderer, observer, pcm, frame);
            result = finished(frame);
        }
        while (result is null);
        return result;
    }

    /// <summary>Renders one frame into <paramref name="frame"/>, appending its samples from the observed start to <paramref name="pcm"/>.</summary>
    /// <param name="renderer">The renderer, advanced one frame.</param>
    /// <param name="observer">Knows the sample the driver accepted the request on; until it has, nothing is appended.</param>
    /// <param name="pcm">The interleaved stereo samples collected.</param>
    /// <param name="frame">A buffer of one native frame, overwritten whole.</param>
    private static void RenderFrameFromStart(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, short[] frame)
    {
        renderer.RenderFrame(frame);
        if (observer.StartSample is long start)
        {
            long frameStart = (renderer.Frame - 1) * ManagedSnesDsp.NativeStereoFramesPerVideoFrame;
            int skip = (int)Math.Max(0, start - frameStart) * 2;
            pcm.AddRange(frame.AsSpan(skip));
        }
    }

    /// <summary>
    /// Renders a one-shot effect through its logical end and the silent frame after its release, keeping what the
    /// render reads of the state its loads leave in <paramref name="footprint"/>, and changing that state with
    /// <paramref name="loaded"/> before the request, when given.
    /// </summary>
    /// <param name="catalog">The decoded audio the effect plays from.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the effect belongs to.</param>
    /// <param name="command">The effect's request byte.</param>
    /// <param name="rate">The rate the clip is rendered at and its length given in.</param>
    /// <param name="footprint">Filled with what the render reads of the state its loads leave; null keeps none.</param>
    /// <param name="loaded">Changes what the loads left in the sound program's memory before the request; null changes nothing.</param>
    /// <exception cref="InvalidDataException">The effect never ends, or never starts.</exception>
    internal static OneShot RenderOneShot(
        ExtractedAudioAssetCatalog catalog, AudioBank? context, SoundEffectLibrary library, int command, ClipRate rate,
        RenderFootprint? footprint = null, Action<SpcRam>? loaded = null)
    {
        var renderer = new SpcAudioClipRenderer(catalog, rate);
        if (footprint is not null)
            renderer.KeepFootprint(footprint);
        var observer = new SoundEffectObserver(renderer, library, command);
        Start(renderer, context, library, command, observer, synthesize: true, loaded);
        bool silentAfterEnd = false;
        var pcm = new List<short>();
        SoundEffectSpan lifetime = RenderUntil(renderer, observer, pcm, frame =>
        {
            if (observer.Ended is not { } ended)
                return null;
            if (silentAfterEnd)
                return ended;
            silentAfterEnd = Array.TrueForAll(frame, sample => sample == 0);
            return null;
        });
        int frames = pcm.Count / 2;
        while (frames > 0 && pcm[frames * 2 - 1] == 0 && pcm[frames * 2 - 2] == 0)
            frames--;
        short[] native = CollectionsMarshal.AsSpan(pcm)[..(frames * 2)].ToArray();
        long start = observer.StartSample ?? throw new InvalidDataException($"{library} ${command:X2} ended without starting.");
        return new OneShot(
            frames == 0 ? native : renderer.Cut(native, start, start + frames),
            rate.Frame(lifetime.EndSample) - rate.Frame(lifetime.StartSample));
    }

    /// <summary>
    /// Each channel's first repeated state of a never-ending effect, found with the sequencer alone: a layer of the
    /// effect for each, rendered by <see cref="RenderLayer"/>.
    /// </summary>
    /// <param name="catalog">The decoded audio the effect plays from.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the effect belongs to.</param>
    /// <param name="command">The effect's request byte.</param>
    /// <param name="allocatedChannels">How many channels the effect's policy allocates, every one of which must loop.</param>
    /// <returns>The channels' loops in channel order, in native stereo frames from the effect's start.</returns>
    /// <exception cref="InvalidDataException">The effect ends, or a channel the effect allocated ends instead of looping.</exception>
    internal static IReadOnlyList<ChannelLoop> FindChannelLoops(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        int allocatedChannels)
    {
        var sequencer = new SpcAudioClipRenderer(catalog, ClipRate.Native);
        var finder = new SoundEffectObserver(sequencer, library, command);
        Start(sequencer, context, library, command, finder, synthesize: false);
        while (!finder.AllChannelLoopsFound)
        {
            if (finder.Ended is not null)
                throw new InvalidDataException($"Never-ending {library} ${command:X2} reached its logical end.");
            sequencer.AdvanceSequencerFrame();
        }
        IReadOnlyList<ChannelLoop> loops = finder.ChannelLoops;
        if (loops.Count != allocatedChannels)
        {
            throw new InvalidDataException(
                $"Never-ending {library} ${command:X2} loops {loops.Count} of its {allocatedChannels} channels; a channel ended.");
        }

        return loops;
    }

    /// <summary>
    /// One channel of a never-ending effect, <paramref name="loop"/>, as a layer of its own: its voice by itself from the
    /// start to its E2, retimed at a rate other than the S-DSP's own (<see cref="RetimedLayer"/>). What the render reads
    /// of the state its loads leave is kept in <paramref name="footprint"/>; null keeps none.
    /// </summary>
    /// <param name="catalog">The decoded audio the effect plays from.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the effect belongs to.</param>
    /// <param name="command">The effect's request byte.</param>
    /// <param name="loop">The channel's voice and its first two arrivals at one state, found with the same bank loaded.</param>
    /// <param name="rate">The rate the clip is rendered at and its loop given in.</param>
    /// <param name="footprint">Filled with what the render reads of the state its loads leave; null keeps none.</param>
    internal static LoopingLayer RenderLayer(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        ChannelLoop loop,
        ClipRate rate,
        RenderFootprint? footprint = null)
    {
        if (!rate.IsNative)
            return RetimedLayer(catalog, context, library, command, loop, rate, footprint);
        (short[] native, _) = RenderSpan(catalog, context, library, command, loop.Voice, loop.Second, rate, footprint);
        return new LoopingLayer(native, loop.First);
    }

    /// <summary>How far past what it needs a retimed channel is rendered, in native samples, for the reads about its end.</summary>
    private const int RetimeMargin = 64;

    /// <summary>
    /// At a rate other than the S-DSP's own, one channel's voice as a layer of its own: rendered at the rate from its
    /// start through two rounds of its loop, kept as rendered up to the frame its loop first comes round on, then its
    /// second round, where what lies about either end is the loop itself, read band-limited into the nearest whole
    /// number of frames to the round's length at the rate. The layer loops from the frame its loop comes round on; each
    /// round lasts that whole number of frames, less than a frame from the cartridge's.
    /// </summary>
    /// <param name="catalog">The decoded audio the effect plays from.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the effect belongs to.</param>
    /// <param name="command">The effect's request byte.</param>
    /// <param name="loop">The channel's voice and its first two arrivals at one state, in native stereo frames.</param>
    /// <param name="rate">The rate, other than the DSP's own.</param>
    /// <param name="footprint">Filled with what the render reads of the state its loads leave; null keeps none.</param>
    private static LoopingLayer RetimedLayer(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        ChannelLoop loop,
        ClipRate rate,
        RenderFootprint? footprint)
    {
        long round = loop.Second - loop.First;
        (short[] clip, long start) = RenderSpan(catalog, context, library, command, loop.Voice, checked(loop.Second + round + RetimeMargin), rate, footprint);
        long loopsFrom = rate.Frame(start + loop.First) - rate.Frame(start);
        // The second round, in the rendered clip's frames: where it starts, and how long it lasts.
        double perNative = rate.FramesPerUpdate / (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame;
        double from = (start + loop.Second) * perNative - rate.Frame(start);
        double length = round * perNative;
        int frames = checked((int)Math.Round(length));
        if (frames <= 0)
            throw new InvalidDataException($"{library} ${command:X2} loops a channel round in {round} native samples, which is no frame at {rate.SampleRate} a second.");
        double step = length / frames;
        var layer = new short[checked((loopsFrom + frames) * 2)];
        clip.AsSpan(0, checked((int)loopsFrom * 2)).CopyTo(layer);
        for (int channel = 0; channel < 2; channel++)
        {
            var source = ChannelFrames.Of(clip, channel);
            for (int frame = 0; frame < frames; frame++)
            {
                double value = BandLimitedRead.At(source, from + frame * step, step);
                layer[(loopsFrom + frame) * 2 + channel] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
            }
        }

        return new LoopingLayer(layer, loopsFrom);
    }

    /// <summary>
    /// The effect's <paramref name="voices"/> from its start for <paramref name="span"/> native samples, cut at
    /// <paramref name="rate"/>, and the native sample it started on; what the render reads of the state its loads leave
    /// is kept in <paramref name="footprint"/>.
    /// </summary>
    /// <param name="catalog">The decoded audio the effect plays from.</param>
    /// <param name="context">The music bank loaded over the common one, or null for the common one alone.</param>
    /// <param name="library">The library the effect belongs to.</param>
    /// <param name="command">The effect's request byte.</param>
    /// <param name="voices">The voices heard in the clip, a bit for each of the eight; the others run unheard.</param>
    /// <param name="span">How long a clip to cut, in native stereo frames.</param>
    /// <param name="rate">The rate the clip is cut at.</param>
    /// <param name="footprint">Filled with what the render reads of the state its loads leave; null keeps none.</param>
    private static (short[] Clip, long Start) RenderSpan(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        int voices,
        long span,
        ClipRate rate,
        RenderFootprint? footprint)
    {
        var renderer = new SpcAudioClipRenderer(catalog, rate);
        if (footprint is not null)
            renderer.KeepFootprint(footprint);
        var observer = new SoundEffectObserver(renderer, library, command);
        Start(renderer, context, library, command, observer, synthesize: true);
        renderer.Player.dsp.OutputVoices = voices;
        // The last frame overshoots the span by less than a frame, so the buffer never regrows.
        int length = checked((int)(span * 2));
        var pcm = new List<short>(length + SpcAudioClipRenderer.NativeSamplesPerFrame);
        RenderFromStart(renderer, observer, pcm, _ => pcm.Count >= length);
        long start = observer.StartSample ?? throw new InvalidDataException($"{library} ${command:X2} rendered without starting.");
        return (renderer.Cut(CollectionsMarshal.AsSpan(pcm)[..length].ToArray(), start, start + span), start);
    }
}
