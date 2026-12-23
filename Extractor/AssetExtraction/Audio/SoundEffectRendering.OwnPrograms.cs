using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

internal static partial class SoundEffectRendering
{
    /// <summary>
    /// Renders sound programs of the project's own, written in the old game's sound-program instructions, one for each
    /// channel, through the old game's driver and instruments as a one-shot effect: played by
    /// <paramref name="library"/>'s request <paramref name="command"/> in place of that request's own programs. Their
    /// bytes are laid from where that request's first program lies on, over programs this render plays none of, and the
    /// request's table entries are pointed at them; a channel given none ends at once.
    /// </summary>
    /// <param name="catalog">The audio the instruments and the driver come from.</param>
    /// <param name="library">The library of the request that plays them.</param>
    /// <param name="command">The request that plays them, one of as many channels as there are programs, or more.</param>
    /// <param name="channels">Each channel's program, ending with its end instruction (<c>$FF</c>).</param>
    /// <param name="rate">The rate the clip is rendered at.</param>
    /// <returns>The clip, left then right for each frame, from its start to its last sound.</returns>
    /// <exception cref="ArgumentException">More programs than the request's channels, or one not ended.</exception>
    /// <exception cref="InvalidDataException">The programs run past the library's own sound programs.</exception>
    internal static short[] RenderOwnPrograms(
        ExtractedAudioAssetCatalog catalog, SoundEffectLibrary library, int command, IReadOnlyList<byte[]> channels, ClipRate rate)
    {
        AudioSoundEffectMetadata host = catalog.SoundLibraries
            .Single(each => each.Library == SoundLibraryNumbers.Number(library)).Effects
            .Single(effect => effect.Command == command);
        if (channels.Count > host.ChannelPrograms.Count)
            throw new ArgumentException($"{channels.Count} programs, where {library} ${command:X2} plays {host.ChannelPrograms.Count} channels.", nameof(channels));
        if (channels.Any(program => program.Length == 0 || program[^1] != 0xFF))
            throw new ArgumentException("A program does not end with its end instruction.", nameof(channels));
        Dictionary<string, AudioSoundProgramMetadata> programs = catalog.SoundPrograms.ToDictionary(program => program.Id);
        int first = programs[host.ChannelPrograms[0]].Address;
        // They may lie only over the host library's own programs, which no other library's table points into.
        HashSet<string> hosts = [.. catalog.SoundLibraries.Single(each => each.Library == SoundLibraryNumbers.Number(library)).Effects
            .SelectMany(effect => effect.ChannelPrograms)];
        int end = catalog.SoundPrograms.Where(program => hosts.Contains(program.Id)).Max(program => program.Address + program.ByteCapacity);
        byte[][] laid = [.. Enumerable.Range(0, host.ChannelPrograms.Count).Select(channel => channel < channels.Count ? channels[channel] : [0xFF])];
        if (first + laid.Sum(program => program.Length) > end)
            throw new InvalidDataException($"The programs run past {library}'s sound programs, which end at ${end:X4}.");

        void Lay(SpcRam ram)
        {
            int at = first;
            for (int channel = 0; channel < laid.Length; channel++)
            {
                for (int i = 0; i < laid[channel].Length; i++)
                    ram[at + i] = laid[channel][i];
                int entry = host.StreamPointer + (channel * 2);
                ram[entry] = (byte)(at & 0xFF);
                ram[entry + 1] = (byte)(at >> 8);
                at += laid[channel].Length;
            }
        }

        return RenderOneShot(catalog, null, library, command, rate, loaded: Lay).Clip;
    }
}
