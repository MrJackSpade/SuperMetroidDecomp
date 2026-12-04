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
    private float _musicVolume = 1, _soundVolume = 1;

    /// <inheritdoc/>
    public void Play(string channel, AudioStream sound)
    {
        if (!_channels.TryGetValue(channel, out AudioStreamPlayer? player))
        {
            player = Add($"Channel{_channels.Count}", _soundVolume);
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
        _music ??= Add("Music", _musicVolume);
        _music.Stop();
        if (music is null)
            return;
        _music.Stream = music;
        _music.Play();
    }

    /// <inheritdoc/>
    public void SetVolumes(float music, float sounds)
    {
        if (music == _musicVolume && sounds == _soundVolume)
            return;
        (_musicVolume, _soundVolume) = (music, sounds);
        if (_music is not null)
            _music.VolumeLinear = music;
        foreach (AudioStreamPlayer player in _channels.Values)
            player.VolumeLinear = sounds;
    }

    /// <summary>Adds a player beneath the parent, as loud as <paramref name="volume"/>.</summary>
    private AudioStreamPlayer Add(string name, float volume)
    {
        var player = new AudioStreamPlayer { Name = name, VolumeLinear = volume };
        parent.AddChild(player);
        return player;
    }
}
