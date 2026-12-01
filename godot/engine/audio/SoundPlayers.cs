using Godot;

namespace Engine.Audio;

/// <summary>
/// The game's sound output: Godot's players, beneath the node given, which play to the sound card. Each channel has a
/// player of its own, made the first time the channel is used (<c>Channel0</c>, <c>Channel1</c>, ...), and the music
/// one (<c>Music</c>).
/// </summary>
/// <param name="parent">The node the players are added beneath; they sound only while it is in the scene tree.</param>
public sealed class SoundPlayers(Node parent) : ISoundOutput
{
    private readonly Dictionary<string, AudioStreamPlayer> _channels = new(StringComparer.Ordinal);
    private AudioStreamPlayer? _music;

    /// <inheritdoc/>
    public void Play(string channel, AudioStream sound)
    {
        if (!_channels.TryGetValue(channel, out AudioStreamPlayer? player))
        {
            player = Add($"Channel{_channels.Count}");
            _channels[channel] = player;
        }

        player.Stream = sound;
        player.Play();
    }

    /// <inheritdoc/>
    public void StopChannels()
    {
        foreach (AudioStreamPlayer player in _channels.Values)
            player.Stop();
    }

    /// <inheritdoc/>
    public void PlayMusic(AudioStream? music)
    {
        _music ??= Add("Music");
        _music.Stop();
        if (music is null)
            return;
        _music.Stream = music;
        _music.Play();
    }

    /// <summary>Adds a player beneath the parent.</summary>
    private AudioStreamPlayer Add(string name)
    {
        var player = new AudioStreamPlayer { Name = name };
        parent.AddChild(player);
        return player;
    }
}
