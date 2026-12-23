using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>The byte the sound driver's music port holds for each control (#2556): the one place the port's control bytes are known.</summary>
internal static partial class MusicPortCommands
{
    /// <summary>The port byte of each control.</summary>
    private static readonly Dictionary<int, MusicPortCommand> commands = new()
    {
        [0xF0] = MusicPortCommand.Pause,
        [0xF1] = MusicPortCommand.Resume,
        [0xFF] = MusicPortCommand.None,
    };

    /// <summary>Distinguishes a control byte from a track number.</summary>
    /// <param name="port">The byte the music port holds.</param>
    /// <param name="command">The control it is; the enum's default where it is a track number.</param>
    /// <returns>Whether it is a control.</returns>
    internal static bool TryDecode(int port, out MusicPortCommand command) => commands.TryGetValue(port, out command);

    /// <summary>The port byte of <paramref name="command"/>.</summary>
    /// <param name="command">Pause ($F0), resume ($F1) or none ($FF).</param>
    /// <exception cref="InvalidOperationException">The control has no byte.</exception>
    internal static byte Encode(MusicPortCommand command) => checked((byte)commands.Single(entry => entry.Value == command).Key);
}
