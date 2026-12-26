using Engine.Core;
using Godot;

namespace Game.Tools;

/// <summary>
/// Records the game as it plays, the scene <c>Tests/record.ps1</c> runs: the attract sequence (#4071,
/// <see cref="AttractPlay"/>), a recorded movie (<see cref="MoviePlay"/>) or the ending by itself (<see cref="EndingPlay"/>), every frame and the game's sound as fast
/// as the machine draws them (<see cref="Recording"/>). It plays the game one update a frame, and its sound after each
/// update, as the game's own start does, and stops after the last update to record.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: <c>--video</c> the video file to write, with <c>--ffmpeg</c> the ffmpeg to encode
/// it with and <c>--sound</c> the WAV file to write its sound to, and/or <c>--hashes</c> the file to write every frame's
/// hash to (<see cref="FrameHashes"/>); <c>--index</c> the JSON file to write the index of its
/// rooms to (<see cref="RoomIndex"/>); <c>--lights</c>, <c>--effects-3d</c> and <c>--darkness</c> the look it is drawn
/// in (<see cref="RecordedLook"/>); <c>--movie</c> the folder of a movie's trace to record that
/// movie, optionally with <c>--until N</c> to stop after its update N, or else optionally <c>--demos N</c> to stop the
/// attract sequence after its first N demos; or <c>--ending true</c> to record the ending by itself; or <c>--showcase true</c> to record the showcase of the look's settings (<see cref="ShowcasePlay"/>); <c>--overlay true</c> to show over the picture, to find a moment of the
/// video by, its frame, the game's update, where in the movie it is and the room in play (or, where there is none, the
/// mode in control); and optionally <c>--timeline</c> a CSV file to write a row to once a second of how long the frames
/// took and the lights in the scene (<see cref="LightCensus"/>). The game is drawn in a window of its own within the
/// program's (<see cref="_display"/>), always the recording's size, 1920 by 1080; and run a fixed sixtieth of a second a frame (Godot's <c>--fixed-fps 60</c>).
/// It ends with 0 once the recording is written, and 1 on an error, which it prints in full.
/// </remarks>
public partial class Recorder : Node
{
    /// <summary>The size of the recording, and of the window it is drawn in.</summary>
    private static readonly Vector2I Size = new(1920, 1080);

    /// <summary>
    /// The window the game is played and recorded in: one Godot draws within the program's own, which Windows knows
    /// nothing of. The program's own window Windows resizes when the display changes (a Remote Desktop client turned on
    /// its side), and Godot then draws it in another texture: a recording of it was the one frame from then on.
    /// </summary>
    private readonly Window _display = new() { Name = "Display", Borderless = true, Size = Size };

    /// <summary>What is being recorded; null before it is begun and once it is done.</summary>
    private IRecordedPlay? _play;
    /// <summary>Where its frames and sound go; null before it is begun, and once it is finished or has failed.</summary>
    private Recording? _recording;
    /// <summary>The line of text over the picture; null where none was asked for.</summary>
    private Label? _overlay;
    /// <summary>The timeline of the frames' cost and the lights; null where none was asked for.</summary>
    private LightCensus? _census;
    /// <summary>Which room each stretch of the recording is in, noted a frame at a time.</summary>
    private readonly RoomIndex _index = new();
    /// <summary>The JSON file that index is written to at the end; null until the arguments are read.</summary>
    private string? _indexFile;
    /// <summary>Whether the last update to record has been played, its frame perhaps still to be drawn.</summary>
    private bool _playedAll;

    /// <inheritdoc/>
    public override void _Ready()
    {
        try
        {
            Arguments arguments = Arguments.Read(OS.GetCmdlineUserArgs());
            _indexFile = arguments.Index;

            // Drawn as fast as it can be: never held to the display's refresh.
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);

            // The game's window shows as the program's own does, by the project's settings, which Godot gives that one alone.
            Window program = GetWindow();
            program.GuiEmbedSubwindows = true;
            _display.ContentScaleMode = program.ContentScaleMode;
            _display.ContentScaleAspect = program.ContentScaleAspect;
            _display.ContentScaleStretch = program.ContentScaleStretch;
            _display.CanvasItemDefaultTextureFilter = program.CanvasItemDefaultTextureFilter;
            _display.CanvasItemDefaultTextureRepeat = program.CanvasItemDefaultTextureRepeat;
            // Unstretched itself, or Godot would draw the window within it larger by as much as it is stretched.
            program.ContentScaleMode = Window.ContentScaleModeEnum.Disabled;
            AddChild(_display);

            var sinks = new List<IFrameSink>();
            if (arguments.Video is { } video)
                sinks.Add(new FfmpegVideo(arguments.Ffmpeg ?? throw new ArgumentException("No --ffmpeg was given."), video, Size, Recording.FramesPerSecond));
            if (arguments.Hashes is { } hashes)
                sinks.Add(new FrameHashes(hashes));
            _recording = new Recording(_display, Size, sinks, arguments.Sound);
            _play = arguments.Movie is { } movie ? new MoviePlay(_display, _recording.Sound, movie, arguments.Until, arguments.Look)
                : arguments.Ending ? new EndingPlay(_display, _recording.Sound, arguments.Look)
                : arguments.Showcase ? new ShowcasePlay(_display, _recording.Sound, arguments.Look)
                : new AttractPlay(_display, _recording.Sound, arguments.Demos, arguments.Look, arguments.PlayersTitle);
            if (arguments.Overlay)
                _overlay = AddOverlay();
            if (arguments.Timeline is { } timeline)
                _census = new LightCensus(this, timeline);
            RenderingServer.FramePreDraw += Stretch;
            RenderingServer.FramePostDraw += Drawn;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_play is null || _recording is null || _playedAll)
            return;
        try
        {
            IRecordedPlay play = _play;
            _recording.Update(() => _playedAll = play.Step());
            _recording.Updated();
            _index.Note(_recording.UpdatesRecorded - 1, play.Session);
            if (_overlay is not null)
                _overlay.Text = $"frame {_recording.UpdatesRecorded - 1}  update {play.Session.UpdateNumber}  " +
                    (play.Place.Length > 0 ? play.Place + "  " : "") + Where(play.Session);
            _census?.Frame(play.Session, Where(play.Session));
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Has the game's window drawn stretched as its content is to be: Godot (4.7, <c>Window::_update_viewport_size</c>) gives
    /// a window drawn within another the outer one's stretch in place of its own each time it is laid out.
    /// </summary>
    private void Stretch() =>
        RenderingServer.ViewportSetGlobalCanvasTransform(_display.GetViewportRid(), _display.GetStretchTransform() * _display.GlobalCanvasTransform);

    /// <summary>Records the frame just drawn; after the last update's, ends the recording and the program.</summary>
    private void Drawn()
    {
        if (_recording is null || _play is null)
            return;
        try
        {
            _recording.Drawn();
            if (!_playedAll)
                return;
            RenderingServer.FramePreDraw -= Stretch;
            RenderingServer.FramePostDraw -= Drawn;
            GD.Print(_recording.Finish());
            _index.Write(_indexFile ?? throw new InvalidOperationException("No index file was given."));
            if (_play.Account.Length > 0)
                GD.Print(_play.Account);
            _census?.Close();
            _recording = null;
            _play.Dispose();
            _play = null;
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>The overlay: a line of text over everything, at the top left of the picture, light on a dark edge.</summary>
    private Label AddOverlay()
    {
        var layer = new CanvasLayer { Name = "Overlay", Layer = 128 };
        var label = new Label
        {
            Position = new Vector2(2, 1),
            LabelSettings = new LabelSettings { FontSize = 8, FontColor = Colors.White, OutlineSize = 2, OutlineColor = Colors.Black },
        };
        layer.AddChild(label);
        _display.AddChild(layer);
        return label;
    }

    /// <summary>Where the game is: the room in play, or the mode in control where there is none.</summary>
    /// <param name="session">The game being recorded.</param>
    private static string Where(GameSession session) => session.RoomInPlay is { } room
        ? "room " + (room.SceneFilePath.Length > 0 ? Path.GetFileNameWithoutExtension(room.SceneFilePath) : room.Name.ToString())
        : "mode " + session.Mode.GetType().Name;

    /// <summary>The process boundary: the error is printed in full and it ends with a failing exit code.</summary>
    /// <param name="exception">What stopped the setting up, an update or the recording of a frame.</param>
    private void Fail(Exception exception)
    {
        GD.PrintErr(exception.ToString());
        RenderingServer.FramePreDraw -= Stretch;
        RenderingServer.FramePostDraw -= Drawn;
        _recording = null;
        SetPhysicsProcess(false);
        GetTree().Quit(1);
    }

    /// <summary>What it was asked to record, read from its arguments.</summary>
    /// <param name="Ffmpeg">The ffmpeg program to encode the video with; null exactly where there is no video.</param>
    /// <param name="Video">The video file to write; null where only the frames' hashes are wanted.</param>
    /// <param name="Sound">The WAV file to write the video's sound to; null exactly where there is no video.</param>
    /// <param name="Hashes">The file to write each frame's hash to; null for none, which there may be only with a video.</param>
    /// <param name="Index">The JSON file to write the index of rooms to.</param>
    /// <param name="Movie">The folder of the trace of the movie to record; null to record none.</param>
    /// <param name="Until">The movie's update to stop after, the greatest number for its end.</param>
    /// <param name="Demos">How many of the attract sequence's demos to record, the greatest number for all.</param>
    /// <param name="Ending">Whether the ending by itself is recorded.</param>
    /// <param name="Showcase">Whether the showcase of the look's settings is; with none of the three it is the attract sequence.</param>
    /// <param name="Overlay">Whether a line telling the frame and where the game is lies over the picture.</param>
    /// <param name="Timeline">The CSV file to write the lights and the frames' cost to; null for none.</param>
    /// <param name="Look">The settings of the display the game is drawn with.</param>
    /// <param name="PlayersTitle">Whether the attract sequence's title is the one a player sees, and not the cartridge's.</param>
    private sealed record Arguments(string? Ffmpeg, string? Video, string? Sound, string? Hashes, string Index, string? Movie, int Until, int Demos, bool Ending, bool Showcase, bool Overlay, string? Timeline, RecordedLook Look, bool PlayersTitle)
    {
        /// <summary>Reads the arguments, a name and its value each, and refuses those that do not go together.</summary>
        /// <param name="arguments">The arguments after Godot's <c>--</c>, in any order.</param>
        /// <exception cref="ArgumentException">An argument is not known, lacks its value, or one it needs is not given.</exception>
        public static Arguments Read(string[] arguments)
        {
            string? ffmpeg = null, video = null, sound = null, hashes = null, indexFile = null, movie = null, timeline = null, hudStyle = null;
            string[] mods = [];
            int until = int.MaxValue, demos = int.MaxValue, darkness = Engine.Settings.StandardSettings.DefaultDarkness;
            bool overlay = false, untilGiven = false, demosGiven = false, ending = false, showcase = false, lights = true, effects3D = true, playersTitle = false;
            for (int index = 0; index < arguments.Length; index++)
            {
                string name = arguments[index];
                if (index + 1 >= arguments.Length)
                    throw new ArgumentException($"The argument \"{name}\" has no value.");
                string value = arguments[++index];
                switch (name)
                {
                    case "--ffmpeg": ffmpeg = value; break;
                    case "--video": video = value; break;
                    case "--sound": sound = value; break;
                    case "--hashes": hashes = value; break;
                    case "--index": indexFile = value; break;
                    case "--movie": movie = value; break;
                    case "--until": until = int.Parse(value, System.Globalization.CultureInfo.InvariantCulture); untilGiven = true; break;
                    case "--demos": demos = int.Parse(value, System.Globalization.CultureInfo.InvariantCulture); demosGiven = true; break;
                    case "--overlay": overlay = bool.Parse(value); break;
                    case "--ending": ending = bool.Parse(value); break;
                    case "--showcase": showcase = bool.Parse(value); break;
                    case "--timeline": timeline = value; break;
                    case "--lights": lights = bool.Parse(value); break;
                    case "--effects-3d": effects3D = bool.Parse(value); break;
                    case "--darkness": darkness = int.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                    case "--mods": mods = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries); break;
                    case "--players-title": playersTitle = bool.Parse(value); break;
                    case "--hud-style": hudStyle = value; break;
                    default: throw new ArgumentException($"The argument \"{name}\" is not known.");
                }
            }

            if (movie is null && untilGiven)
                throw new ArgumentException("--until is a movie's update; it is given with --movie.");
            if (movie is not null && demosGiven)
                throw new ArgumentException("--demos is the attract sequence's; a movie is recorded without it.");
            if (ending && (movie is not null || demosGiven))
                throw new ArgumentException("--ending records the ending by itself; it is given without --movie and --demos.");
            if (showcase && (ending || movie is not null || demosGiven))
                throw new ArgumentException("--showcase records the showcase by itself; it is given without --ending, --movie and --demos.");
            if (movie is not null && (mods.Length > 0 || hudStyle is not null))
                throw new ArgumentException("--mods and --hud-style are of the game's own play; a movie is recorded without them.");
            if (playersTitle && (ending || showcase || movie is not null))
                throw new ArgumentException("--players-title is the attract sequence's; it is given without --ending, --showcase and --movie.");
            if (video is null && hashes is null)
                throw new ArgumentException("Neither --video nor --hashes was given: a recording writes its frames to one or both.");
            if (video is not null && (ffmpeg is null || sound is null))
                throw new ArgumentException("--video is given with --ffmpeg, to encode it, and --sound, to write its sound to.");
            if (video is null && (ffmpeg is not null || sound is not null))
                throw new ArgumentException("--ffmpeg and --sound are the video's; they are given with --video.");
            if (darkness < 0 || darkness > Engine.Settings.StandardSettings.FullLevel)
                throw new ArgumentException($"--darkness is from 0 to {Engine.Settings.StandardSettings.FullLevel}, not {darkness}.");
            return new Arguments(
                ffmpeg,
                video,
                sound,
                hashes,
                indexFile ?? throw new ArgumentException("No --index was given."),
                movie,
                until,
                demos,
                ending,
                showcase,
                overlay,
                timeline,
                new RecordedLook(lights, effects3D, darkness, hudStyle, mods),
                playersTitle);
        }
    }
}
