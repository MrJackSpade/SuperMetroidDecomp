using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Stable identity, routing and voice-allocation class for a one-based SFX command.</summary>
/// <param name="Command">The request byte the library plays it for.</param>
/// <param name="Id">The effect's identity, made of its library's number and its command.</param>
/// <param name="StreamPointer">Where its table of channel program pointers lies in audio RAM, a word for each channel.</param>
/// <param name="Policy">The written key of how it takes voices and priority in its library.</param>
/// <param name="ChannelPrograms">The program each channel it takes plays, by identity.</param>
public sealed partial record AudioSoundEffectMetadata(
    int Command,
    string Id,
    int StreamPointer,
    string Policy,
    IReadOnlyList<string> ChannelPrograms)
{
    /// <summary>The one-based sound-effect command, 0 through 255.</summary>
    public int Command { get; init; } = Ensure.BetweenInclusive(0, byte.MaxValue, Command);

    /// <summary>The effect's audio-RAM stream address, 0 through 65535.</summary>
    public int StreamPointer { get; init; } = Ensure.BetweenInclusive(0, ushort.MaxValue, StreamPointer);

    /// <summary>The written key of how it takes voices and priority in its library; never empty.</summary>
    public string Policy { get; init; } = string.IsNullOrEmpty(Policy) ? throw new ArgumentException("A sound effect names its policy.", nameof(Policy)) : Policy;
}
