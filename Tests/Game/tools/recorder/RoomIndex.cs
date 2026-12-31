using System.Text.Json;
using Engine.Core;

namespace Game.Tools;

/// <summary>
/// The recording's index of where the game was (#4110): each stretch of the video's frames spent in one room, in order,
/// with the frames and the seconds of the video it covers, so that whoever looks into the recording can find a room's
/// part of it and cut it out. Where no room is in play (the title, the menus, the ending), the stretch names the mode in
/// control instead. Written as JSON beside the video once the recording ends.
/// </summary>
public sealed class RoomIndex
{
    /// <summary>The stretches that are over, in order.</summary>
    private readonly List<Stretch> _stretches = [];
    /// <summary>The name of the room of the stretch being noted; null where no room is in play.</summary>
    private string? _room;
    /// <summary>That room's file, or its node's name where it has none; null where no room is in play.</summary>
    private string? _scene;
    /// <summary>The name of the mode in control over that stretch; null where a room is in play.</summary>
    private string? _mode;
    /// <summary>The first frame of that stretch.</summary>
    private long _first;
    /// <summary>The last frame noted; -1 before the first and once the index is written.</summary>
    private long _last = -1;

    /// <summary>Notes where <paramref name="session"/> is on the video's frame <paramref name="frame"/>, the frame after the last noted.</summary>
    /// <param name="frame">The frame, counted from nought; one that skips or repeats is an error.</param>
    /// <param name="session">The game, as that frame shows it.</param>
    public void Note(long frame, GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (frame != _last + 1)
            throw new ArgumentOutOfRangeException(nameof(frame), frame, $"The index was given frame {frame} after frame {_last}.");
        string? scene = session.RoomInPlay is { } room ? (room.SceneFilePath.Length > 0 ? room.SceneFilePath : room.Name.ToString()) : null;
        string? mode = scene is null ? session.Mode.GetType().Name : null;
        if (_last >= 0 && (scene != _scene || mode != _mode))
            Close();
        if (_last < 0 || scene != _scene || mode != _mode)
        {
            (_scene, _mode, _first) = (scene, mode, frame);
            _room = scene is null ? null : Path.GetFileNameWithoutExtension(scene);
        }

        _last = frame;
    }

    /// <summary>Writes the index, every stretch to the last frame noted, to <paramref name="path"/>.</summary>
    /// <param name="path">The JSON file; one already there is written over.</param>
    public void Write(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (_last >= 0)
            Close();
        using var written = new MemoryStream();
        using (var json = new Utf8JsonWriter(written, new JsonWriterOptions { Indented = true }))
        {
            json.WriteStartObject();
            json.WriteNumber("framesPerSecond", Recording.FramesPerSecond);
            json.WriteNumber("frames", _last + 1);
            json.WriteStartArray("stretches");
            foreach (Stretch stretch in _stretches)
            {
                json.WriteStartObject();
                json.WriteString("room", stretch.room);
                json.WriteString("scene", stretch.scene);
                json.WriteString("mode", stretch.mode);
                json.WriteNumber("firstFrame", stretch.firstFrame);
                json.WriteNumber("lastFrame", stretch.lastFrame);
                json.WriteNumber("frames", stretch.frames);
                json.WriteNumber("startSeconds", stretch.startSeconds);
                json.WriteNumber("endSeconds", stretch.endSeconds);
                json.WriteEndObject();
            }

            json.WriteEndArray();
            json.WriteEndObject();
        }

        File.WriteAllBytes(path, written.ToArray());
        _last = -1;
    }

    /// <summary>Ends the stretch being noted at the last frame noted, and keeps it.</summary>
    private void Close() => _stretches.Add(new Stretch(
        _room, _scene, _mode, _first, _last, _last - _first + 1,
        Math.Round((double)_first / Recording.FramesPerSecond, 3), Math.Round((double)(_last + 1) / Recording.FramesPerSecond, 3)));

    /// <summary>
    /// One stretch of the video in one room (<paramref name="room"/>, its scene <paramref name="scene"/>), or with none in
    /// play under <paramref name="mode"/>: its frames from <paramref name="firstFrame"/> to <paramref name="lastFrame"/>,
    /// and the seconds of the video from <paramref name="startSeconds"/> to just before <paramref name="endSeconds"/>.
    /// </summary>
    /// <param name="room">The room's name, its file's without folder and ending; null with no room in play.</param>
    /// <param name="scene">The room's file; null with no room in play.</param>
    /// <param name="mode">The class of the mode in control; null with a room in play.</param>
    /// <param name="firstFrame">The stretch's first frame, counted from nought at the video's start.</param>
    /// <param name="lastFrame">Its last frame, itself in the stretch.</param>
    /// <param name="frames">How many frames it has.</param>
    /// <param name="startSeconds">When its first frame begins to show, to the thousandth.</param>
    /// <param name="endSeconds">When its last frame stops showing, to the thousandth.</param>
    private sealed record Stretch(string? room, string? scene, string? mode, long firstFrame, long lastFrame, long frames, double startSeconds, double endSeconds);
}
