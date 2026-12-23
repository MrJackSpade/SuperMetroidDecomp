using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Engine.Audio;
using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// A recorded movie played through the game drawn, not headless, every frame timed (#4326, #3747): one update of the
/// game a frame, as the movie runner plays it (<see cref="MoviePlayback"/>), playing on past any difference from the
/// cartridge. For each frame drawn it writes a row: the movie's update and the game's, where the game is, and the
/// frame's costs in milliseconds, each the work itself and not a wait on the display: the game's update (with its
/// sounds' host), what every node does after it before drawing (the presentation's processing), the CPU's drawing of
/// every viewport, the GPU's, the time from one frame's start to the next (which takes in presenting), and the garbage collector's
/// pauses and collections since the frame before.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: the trace's folder, <c>--out &lt;csv&gt;</c>, and optionally <c>--from N</c>
/// (the movie is played undrawn, many updates a frame, up to its update N, and timed from there) and <c>--until N</c>
/// (stops after its update N). Run with Godot's <c>--audio-driver Dummy</c>, so nothing is heard. The GPU's time of a
/// frame is read once it is known, a frame or two later: it is written on the row of the frame it is read on.
/// </remarks>
public partial class MovieTiming : Node
{
    /// <summary>How many updates are played in one undrawn frame while going to <c>--from</c>.</summary>
    private const int UpdatesPerUndrawnFrame = 200;

    /// <summary>The file to be written, its heading and the rows so far; it is written once, at the end.</summary>
    private readonly StringBuilder _rows = new();
    /// <summary>The viewports whose drawing the next row adds up: those found by the row before it, so that they were measured.</summary>
    private readonly List<Viewport> _measuring = [];
    /// <summary>The movie being played; null before it is opened and once it is done.</summary>
    private MoviePlayback? _movie;
    /// <summary>The movie's play, moved on by an update of the game at a time; null before the movie is opened.</summary>
    private IEnumerator<MovieStep>? _steps;
    /// <summary>The movie's update last played; null before the first.</summary>
    private MovieUpdate? _update;
    /// <summary>The CSV file the rows are written to; empty until the arguments are read.</summary>
    private string _out = "";
    /// <summary>The movie's updates timing begins from and stops after: its beginning and its end unless told.</summary>
    private int _from, _until = int.MaxValue;
    /// <summary>Whether frames are drawn and timed yet, and whether the movie has ended or failed.</summary>
    private bool _drawing, _done;
    /// <summary>
    /// When this frame and the one before began, and when this frame's update of the game was over, in microseconds since the
    /// program started; the frame before is nought until one has been timed.
    /// </summary>
    private ulong _frameStart, _lastFrameStart, _stepEnd;
    /// <summary>How long the garbage collector had paused the program in all, as the last row was written.</summary>
    private TimeSpan _gcPaused;
    /// <summary>How many collections of any generation there had been, as the last row was written.</summary>
    private int _gcs;
    /// <summary>How long the last update of the game took with its sounds, in milliseconds.</summary>
    private double _stepMs;
    /// <summary>The first update on which the game differed from the cartridge, and how; null while it has agreed.</summary>
    private string? _firstDifference;
    /// <summary>On how many of the movie's updates the game has differed from the cartridge.</summary>
    private int _differing;
    /// <summary>The node that notes when every other's processing is over; null before the movie is opened.</summary>
    private Tail? _tail;

    /// <summary>
    /// The viewports measured and the lights counted, looked for again every <see cref="LookEvery"/> frames: looking every
    /// frame cost more than many a frame's own work. A viewport found that has left the tree since (its room left) is not
    /// asked for its times: Godot answers a freed viewport with an error, its stack trace taking some 500 ms, which held
    /// every frame up to the next look after a room was left.
    /// </summary>
    private const int LookEvery = 30;

    /// <summary>The viewports found at the last look, the window's first.</summary>
    private readonly List<Viewport> _viewports = [];
    /// <summary>
    /// The rows written since the last look, begun so that the first row looks; and how many lights shone at that look, and how
    /// many of them cast shadows.
    /// </summary>
    private int _framesSinceLook = LookEvery, _lightsOn, _shadowed;

    /// <summary>Runs after every other node's processing, to time it.</summary>
    private sealed partial class Tail : Node
    {
        /// <summary>When its last turn came, in microseconds since the program started; nought before the first.</summary>
        public ulong End { get; private set; }

        /// <summary>One whose turn comes after that of every node of a lower priority, which is every other.</summary>
        public Tail() => ProcessPriority = int.MaxValue;

        /// <summary>Notes the time its turn came.</summary>
        /// <param name="delta">The seconds since the last frame, not used.</param>
        public override void _Process(double delta) => End = Time.GetTicksUsec();
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        try
        {
            string[] arguments = OS.GetCmdlineUserArgs();
            if (arguments.Length == 0)
                throw new ArgumentException("Give the folder of the movie's trace.");
            for (int index = 1; index < arguments.Length; index++)
            {
                string value = index + 1 < arguments.Length ? arguments[index + 1] : throw new ArgumentException($"\"{arguments[index]}\" needs a value.");
                switch (arguments[index++])
                {
                    case "--out": _out = value; break;
                    case "--from": _from = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "--until": _until = int.Parse(value, CultureInfo.InvariantCulture); break;
                    default: throw new ArgumentException($"The argument \"{arguments[index - 1]}\" is not known.");
                }
            }

            if (_out.Length == 0)
                throw new ArgumentException("Give --out <csv>.");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_out))!);
            _rows.AppendLine("movie_update,game_update,where,update_ms,process_ms,cpu_draw_ms,gpu_ms,frame_ms,gc_ms,gcs,lights_on,shadowed,differs");

            StepAside();
            DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
            Godot.Engine.MaxFps = 0;
            ProcessPriority = int.MinValue;
            _tail = new Tail { Name = "Tail" };
            AddChild(_tail);
            GetTree().ProcessFrame += () => _frameStart = Time.GetTicksUsec();

            _movie = new MoviePlayback(this, arguments[0], MovieFolders.OfProject(), session => new AudioDirector(session), loop => loop.FitToWindow(), new Game.Tools.RecordedLook(Lights: true, Effects3D: true));
            _steps = _movie.Play().GetEnumerator();
            _drawing = _from <= 0;
            RenderingServer.RenderLoopEnabled = _drawing;
            GD.Print($"[timing] {_movie.Trace.Name}: from update {_from}, until {(_until == int.MaxValue ? "the end" : _until)}");
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_movie is null || _steps is null || _done)
            return;
        try
        {
            if (!_drawing)
            {
                for (int played = 0; played < UpdatesPerUndrawnFrame && !_drawing && !_done; played++)
                {
                    Step();
                    if (_update is { } reached && reached.Number >= _from)
                    {
                        _drawing = true;
                        (_gcPaused, _gcs) = (GC.GetTotalPauseDuration(), GC.CollectionCount(0));
                        RenderingServer.RenderLoopEnabled = true;
                        GD.Print($"[timing] reached update {reached.Number}; timing from here");
                    }
                }

                return;
            }

            // The frame before: its work after the update, its drawing as now known, and the time to this frame.
            if (_lastFrameStart != 0 && _update is { } shown)
                Row(shown);
            _lastFrameStart = _frameStart;

            ulong start = Time.GetTicksUsec();
            Step();
            _stepEnd = Time.GetTicksUsec();
            _stepMs = (_stepEnd - start) / 1000.0;
            if (_done)
                Finish();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Plays one update of the game; the movie done at its end or at <c>--until</c>.</summary>
    private void Step()
    {
        if (!_steps!.MoveNext())
        {
            _done = true;
            return;
        }

        MovieStep step = _steps.Current;
        _update = step.Update;
        if (step.Ends && step.Differences.Count > 0)
        {
            _differing++;
            if (_firstDifference is null)
            {
                _firstDifference = $"update {step.Update.Number}: {string.Join("; ", step.Differences)}";
                GD.Print($"[timing] FIRST DIFFERENCE at {_firstDifference}");
            }
        }

        if (step.Ends && (step.Last || step.Update.Number >= _until))
            _done = true;
    }

    /// <summary>Writes the row of the frame last drawn, for the movie's update <paramref name="update"/>.</summary>
    /// <param name="update">The movie's update that frame showed.</param>
    private void Row(MovieUpdate update)
    {
        double gpu = 0, cpu = RenderingServer.GetFrameSetupTimeCpu();
        foreach (Viewport viewport in _measuring)
        {
            if (!IsInstanceValid(viewport) || !viewport.IsInsideTree())
                continue;
            gpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(viewport.GetViewportRid());
            cpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(viewport.GetViewportRid());
        }

        if (++_framesSinceLook >= LookEvery)
        {
            _framesSinceLook = 0;
            _viewports.Clear();
            _viewports.Add(GetViewport());
            (_lightsOn, _shadowed) = (0, 0);
            foreach (Node node in Everything(this))
            {
                if (node is SubViewport sub)
                    _viewports.Add(sub);
                if (node is Light2D { Enabled: true } light && light.IsVisibleInTree())
                {
                    _lightsOn++;
                    if (light.ShadowEnabled)
                        _shadowed++;
                }
            }

            foreach (Viewport viewport in _viewports)
                RenderingServer.ViewportSetMeasureRenderTime(viewport.GetViewportRid(), true);
        }

        _measuring.Clear();
        _measuring.AddRange(_viewports);
        (int on, int shadowed) = (_lightsOn, _shadowed);

        Engine.Core.GameSession session = _movie!.Session;
        string where = session.RoomInPlay is { } room
            ? Path.GetFileNameWithoutExtension(room.SceneFilePath.Length > 0 ? room.SceneFilePath : room.Name.ToString())
            : session.Mode.GetType().Name;
        double process = _tail!.End > _stepEnd ? (_tail.End - _stepEnd) / 1000.0 : 0;
        double frame = (_frameStart - _lastFrameStart) / 1000.0;
        // The collector's pauses since the row before, and how many collections: the managed heap's cost, wherever it fell.
        TimeSpan paused = GC.GetTotalPauseDuration();
        int collections = GC.CollectionCount(0);
        double gcMs = (paused - _gcPaused).TotalMilliseconds;
        int gcs = collections - _gcs;
        (_gcPaused, _gcs) = (paused, collections);
        _rows.Append(update.Number.ToString(CultureInfo.InvariantCulture)).Append(',')
            .Append(session.UpdateNumber.ToString(CultureInfo.InvariantCulture)).Append(',')
            .Append(where).Append(',')
            .Append(_stepMs.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(process.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(cpu.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(gpu.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(frame.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(gcMs.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(gcs.ToString(CultureInfo.InvariantCulture)).Append(',')
            .Append(on.ToString(CultureInfo.InvariantCulture)).Append(',')
            .Append(shadowed.ToString(CultureInfo.InvariantCulture)).Append(',')
            .Append(_firstDifference is null ? '0' : '1').AppendLine();
    }

    /// <summary>
    /// Writes the file, prints whether the game agreed with the cartridge, closes the movie and ends the program with nought, a
    /// difference being no failure here.
    /// </summary>
    private void Finish()
    {
        File.WriteAllText(_out, _rows.ToString());
        GD.Print($"[timing] wrote {_out}; last update {_update?.Number}; " +
            (_firstDifference is null ? "agreed with the cartridge throughout" : $"differed on {_differing} updates, the first at {_firstDifference}"));
        _steps!.Dispose();
        _movie!.Dispose();
        _movie = null;
        GetTree().Quit(0);
    }

    /// <summary>Every node below another, however deep, Godot's internal ones among them, each before its own children.</summary>
    /// <param name="from">The node looked below, itself left out.</param>
    private static IEnumerable<Node> Everything(Node from)
    {
        foreach (Node child in from.GetChildren(includeInternal: true))
        {
            yield return child;
            foreach (Node below in Everything(child))
                yield return below;
        }
    }

    /// <summary>Sends the window below every other without taking the focus.</summary>
    private static void StepAside()
    {
        if (!OperatingSystem.IsWindows())
            return;
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.NoFocus, true);
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        DisplayServer.WindowSetSize(new Vector2I(1920, 1080));
        var own = (nint)DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);
        if (!SetWindowPos(own, 1, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010))
            throw new InvalidOperationException($"The window could not be sent below the others (error {Marshal.GetLastWin32Error()}).");
    }

    /// <summary>Windows' own call to move a window, size it or change what it lies over; false where it failed.</summary>
    /// <param name="window">The window's handle.</param>
    /// <param name="after">The window it is put behind, or 1 for behind every other.</param>
    /// <param name="x">Its new left edge on the desktop, not read where the flags keep its place.</param>
    /// <param name="y">Its new top edge, likewise.</param>
    /// <param name="width">Its new width, not read where the flags keep its size.</param>
    /// <param name="height">Its new height, likewise.</param>
    /// <param name="flags">Bits for what to leave alone: 1 its size, 2 its place, 16 which window is active.</param>
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags);

    /// <summary>The process boundary: the error is printed in full, what was timed is written, and it ends failing.</summary>
    /// <param name="exception">What stopped the setting up or a frame of the movie, printed with its stack.</param>
    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        if (_out.Length > 0 && _rows.Length > 0)
            File.WriteAllText(_out, _rows.ToString());
        _done = true;
        GetTree().Quit(2);
    }
}
