using System.Collections.Concurrent;
using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The encodings of the game's sounds and music (<see cref="EngineAssetTree.EncodeSound"/>), each begun as soon as the
/// render it encodes is made, and kept by what it encodes, a clip and where it loops, so each is encoded once however
/// many files hold it. Encoding is most of the writing of a sound, and a long song's is long: begun as its render is
/// made, it runs while the other renders are made rather than once every one of them is.
/// </summary>
/// <param name="sampleRate">The rate the clips are rendered at, in frames a second.</param>
/// <param name="scheduler">Where the encodings run.</param>
internal sealed partial class EngineSoundEncodings(int sampleRate, TaskScheduler scheduler)
{
    /// <summary>Each clip rendered, its interleaved stereo samples by the path the clips' index names it at.</summary>
    private readonly ConcurrentDictionary<string, short[]> _clips = new(StringComparer.Ordinal);

    /// <summary>Each encoding begun, by the clip it encodes and the frame it loops from.</summary>
    private readonly ConcurrentDictionary<(string Clip, long? LoopStart), Lazy<Task<byte[]>>> _begun = new();

    /// <summary>The file of one silent frame: a sound the old game plays with nothing to hear, or a request that only stops sounds.</summary>
    private readonly Lazy<byte[]> _silence = new(() =>
        EngineAssetTree.EncodeSound("of silence", sampleRate, new short[PcmSampleFormat.StereoChannelCount], null));

    /// <summary>The file of one silent frame (<see cref="_silence"/>).</summary>
    internal byte[] Silence => _silence.Value;

    /// <summary>Keeps a clip as it is rendered, to be encoded (<see cref="AudioClipExporter.Render"/>).</summary>
    /// <exception cref="InvalidOperationException">A clip of that path was kept before.</exception>
    internal void Keep(string clip, short[] samples)
    {
        if (!_clips.TryAdd(clip, samples))
            throw new InvalidOperationException($"The audio clip {clip} was rendered twice.");
    }

    /// <summary>Begins encoding <paramref name="clip"/>, looping from <paramref name="loopStart"/>, unless it is begun.</summary>
    internal void Begin(AudioClipFile clip, long? loopStart) => _ = Encoding(clip, loopStart);

    /// <summary>The file of <paramref name="clip"/>, looping from <paramref name="loopStart"/>, once it is encoded.</summary>
    internal byte[] Of(AudioClipFile clip, long? loopStart) => Encoding(clip, loopStart).GetAwaiter().GetResult();

    /// <summary>Waits for every encoding begun.</summary>
    /// <exception cref="AggregateException">Some failed: each of their failures.</exception>
    internal void Finish() => Task.WaitAll([.. _begun.Values.Select(begun => begun.Value)]);

    /// <summary>The encoding of <paramref name="clip"/>, looping from <paramref name="loopStart"/>, begun the first time it is asked for.</summary>
    private Task<byte[]> Encoding(AudioClipFile clip, long? loopStart) =>
        _begun.GetOrAdd((clip.Path, loopStart), _ => new Lazy<Task<byte[]>>(() => Task.Factory.StartNew(
            () => Encode(clip, loopStart), CancellationToken.None, TaskCreationOptions.DenyChildAttach, scheduler))).Value;

    /// <summary>Encodes <paramref name="clip"/>, as it was rendered, looping from <paramref name="loopStart"/>.</summary>
    /// <exception cref="InvalidOperationException">The clip was not rendered.</exception>
    private byte[] Encode(AudioClipFile clip, long? loopStart) =>
        EngineAssetTree.EncodeSound(clip.Path, sampleRate,
            _clips.TryGetValue(clip.Path, out short[]? samples) ? samples : throw new InvalidOperationException($"The audio clip {clip.Path} was never rendered."),
            loopStart);
}
