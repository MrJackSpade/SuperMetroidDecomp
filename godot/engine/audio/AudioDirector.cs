using Engine.Core;
using Godot;

namespace Engine.Audio;

/// <summary>
/// Plays what gameplay asked to hear. Once per update, after the game has run, it takes the sounds the session
/// accepted and plays each on its channel, and changes the music when the music asked for changes. It decides nothing:
/// which sound wins a channel was settled when the sound was asked for. Gameplay never waits on it. Where the sounds
/// are played is its output's: Godot's players to the sound card (<see cref="SoundPlayers"/>), or a recording's own mix
/// (<see cref="MixedSoundOutput"/>).
/// </summary>
public partial class AudioDirector : Node
{
    private readonly GameSession _session;
    private readonly ISoundOutput _output;
    private readonly Dictionary<string, AudioStream> _loaded = new(StringComparer.Ordinal);
    private string _musicPlaying = "";

    /// <summary>A director playing what <paramref name="session"/> asks to hear through Godot's players, beneath itself.</summary>
    public AudioDirector(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        _output = new SoundPlayers(this);
        Name = "AudioDirector";
    }

    /// <summary>A director playing what <paramref name="session"/> asks to hear into <paramref name="output"/>.</summary>
    public AudioDirector(GameSession session, ISoundOutput output)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(output);
        _session = session;
        _output = output;
        Name = "AudioDirector";
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta) => Step();

    /// <summary>Plays what was accepted since the last update at the volumes the game sets now, and follows the music asked for.</summary>
    public void Step()
    {
        (float musicVolume, float soundVolume) = _session.Definition.Volumes(_session);
        _output.SetVolumes(musicVolume, soundVolume);
        if (_session.Sounds.TakeStop())
            _output.StopChannels();

        foreach (AcceptedSound accepted in _session.Sounds.TakeAccepted())
            _output.Play(accepted.Channel, Load($"{_session.Definition.SoundFolder}/{accepted.Sound}.ogg"));

        string music = _session.Sounds.Music;
        if (music == _musicPlaying)
            return;
        _musicPlaying = music;
        _output.PlayMusic(music.Length == 0 ? null : Load($"{_session.Definition.MusicFolder}/{music}.ogg"));
    }

    /// <summary>The sound at a path in the assets tree, loaded once.</summary>
    private AudioStream Load(string path)
    {
        if (!_loaded.TryGetValue(path, out AudioStream? stream))
        {
            stream = _session.Content.LoadSound(path);
            _loaded[path] = stream;
        }

        return stream;
    }
}
