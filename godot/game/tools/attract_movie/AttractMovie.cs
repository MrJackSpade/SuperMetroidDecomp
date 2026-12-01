using Engine.Audio;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Tools;

/// <summary>
/// Records the attract sequence (#4071): the scene <c>godot/attract-movie.ps1</c> runs, which records every frame and
/// the game's sound as fast as the machine draws them (<see cref="Recording"/>). The game begins as it does when
/// switched on, on an empty folder of saves, and nothing is pressed: the title's opening plays to the title at rest,
/// which, left alone, shows its demos; they go straight through, every set one after another, those of a completed
/// game too, with no return to the title between them (<see cref="AttractMovieGame"/>). On the first black update after
/// the last demo it stops, before the title begins again. It plays the game one update a frame, and its sound after
/// each update, as the game's own start does.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: <c>--ffmpeg</c> the ffmpeg to encode with, <c>--video</c> the video file to
/// write, <c>--sound</c> the WAV file to write its sound to, optionally <c>--demos N</c> to stop after the first N
/// demos (a short one), and <c>--overlay true</c> to show over the picture, to find a moment of the video by, its
/// frame, the game's update and the room in play (or, where there is none, the mode in control), and optionally
/// <c>--timeline</c> a CSV file to write a row to once a second of how long the frames took and the lights in the scene
/// (<see cref="LightCensus"/>). The window must be the recording's size, 1920 by 1080 (Godot's <c>--resolution</c>), and the
/// game run a fixed sixtieth of a second a frame (Godot's <c>--fixed-fps 60</c>). It ends with 0 once the recording is
/// written, and 1 on an error, which it prints in full.
/// </remarks>
public partial class AttractMovie : Node
{
    /// <summary>The size of the recording, and of the window it is drawn in.</summary>
    private static readonly Vector2I Size = new(1920, 1080);

    private GameLoop? _loop;
    private AudioDirector? _director;
    private Menus.DemoSchedule? _schedule;
    private Recording? _recording;
    private Label? _overlay;
    private LightCensus? _census;
    private bool _shownAll;

    /// <inheritdoc/>
    public override void _Ready()
    {
        try
        {
            Arguments arguments = Arguments.Read(OS.GetCmdlineUserArgs());
            AttractMovieGame definition = AttractMovieGame.Of(
                ResourceLoader.Load<GameDefinition>(ProjectSettings.GetSetting(GameLoop.GameDefinitionSetting).AsString())
                    ?? throw new InvalidOperationException($"The project setting \"{GameLoop.GameDefinitionSetting}\" names no game definition."),
                arguments.Demos);

            // Drawn as fast as it can be: never held to the display's refresh.
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);

            // A game as switched on for the first time: an empty folder of saves, and the game's standard buttons.
            string saves = Path.Combine(Path.GetTempPath(), "attract-movie-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(saves);
            Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
            options.AddMissingControls(definition.StandardControls);
            options.ApplyBindings(definition.AllActions);

            _recording = new Recording(GetViewport(), Size, arguments.Ffmpeg, arguments.Video, arguments.Sound);
            _loop = new GameLoop { Name = "AttractLoop" };
            _loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), new SaveFile(saves, definition.SaveSlots), options);
            AddChild(_loop);
            // It plays the game and its sound itself, so that it stops on the very update the last demo ends.
            _loop.SetPhysicsProcess(false);
            _director = new AudioDirector(_loop.Session, _recording.Sound);
            _loop.AddChild(_director);
            _director.SetPhysicsProcess(false);
            _loop.FitToWindow();
            _schedule = _loop.Session.Service<Menus.DemoSchedule>();
            if (arguments.Overlay)
                _overlay = AddOverlay();
            if (arguments.Timeline is { } timeline)
                _census = new LightCensus(this, timeline);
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
        if (_loop is null || _director is null || _schedule is null || _recording is null || _shownAll)
            return;
        try
        {
            _recording.Update(() =>
            {
                _loop.Step();
                _director.Step();
            });
            _recording.Updated();
            _shownAll = _schedule.HasShownAll;
            if (_overlay is not null)
                _overlay.Text = $"frame {_recording.UpdatesRecorded - 1}  update {_loop.Session.UpdateNumber}  {Where(_loop.Session)}";
            _census?.Frame(_loop.Session, Where(_loop.Session));
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Records the frame just drawn; after the last update's, ends the recording and the program.</summary>
    private void Drawn()
    {
        if (_recording is null)
            return;
        try
        {
            _recording.Drawn();
            if (!_shownAll)
                return;
            RenderingServer.FramePostDraw -= Drawn;
            GD.Print(_recording.Finish());
            _census?.Close();
            _recording = null;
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
        AddChild(layer);
        return label;
    }

    /// <summary>Where the game is: the room in play, or the mode in control where there is none.</summary>
    private static string Where(GameSession session) => session.RoomInPlay is { } room
        ? "room " + (room.SceneFilePath.Length > 0 ? Path.GetFileNameWithoutExtension(room.SceneFilePath) : room.Name.ToString())
        : "mode " + session.Mode.GetType().Name;

    /// <summary>The process boundary: the error is printed in full and it ends with a failing exit code.</summary>
    private void Fail(Exception exception)
    {
        GD.PrintErr(exception.ToString());
        RenderingServer.FramePostDraw -= Drawn;
        _recording = null;
        SetPhysicsProcess(false);
        GetTree().Quit(1);
    }

    /// <summary>What it was asked to record, read from its arguments.</summary>
    private sealed record Arguments(string Ffmpeg, string Video, string Sound, int Demos, bool Overlay, string? Timeline)
    {
        /// <exception cref="ArgumentException">An argument is not known, lacks its value, or one it needs is not given.</exception>
        public static Arguments Read(string[] arguments)
        {
            string? ffmpeg = null, video = null, sound = null;
            int demos = int.MaxValue;
            bool overlay = false;
            string? timeline = null;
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
                    case "--demos": demos = int.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                    case "--overlay": overlay = bool.Parse(value); break;
                    case "--timeline": timeline = value; break;
                    default: throw new ArgumentException($"The argument \"{name}\" is not known.");
                }
            }

            return new Arguments(
                ffmpeg ?? throw new ArgumentException("No --ffmpeg was given."),
                video ?? throw new ArgumentException("No --video was given."),
                sound ?? throw new ArgumentException("No --sound was given."),
                demos,
                overlay,
                timeline);
        }
    }

    /// <summary>Input from no one: nothing is ever pressed, so the title is left alone and its demos play out.</summary>
    private sealed class NothingPressed : IInputSource
    {
        public IReadOnlySet<GameAction> TakeActionsDown() => new HashSet<GameAction>();

        public IReadOnlyList<string> TakeButtonsPressed() => [];
    }
}
