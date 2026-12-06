using Engine.Content;
using Engine.Input;
using Godot;

namespace Engine.Core;

/// <summary>
/// The one owner of advancing the game. Godot calls it sixty times a second; each call it takes the update's input and
/// plays one update of the session. Nothing else in gameplay advances itself from Godot's own callbacks, and Godot's
/// node order never decides the order of play. It is also the one place a failure is caught: the error is printed in
/// full and the program ends with a failing exit code.
/// </summary>
public partial class GameLoop : Node
{
    /// <summary>The project setting naming the game definition to run.</summary>
    public const string GameDefinitionSetting = "engine/game_definition";

    /// <summary>The running game, once started.</summary>
    private GameSession? _session;

    /// <summary>Makes each update's input, once started.</summary>
    private InputSampler? _input;

    /// <summary>
    /// Whether the loop sets its window as the game asks (<see cref="GameDefinition.DisplayWindow"/>): the game's own
    /// start on a computer alone; and the window it last set, none until it first does.
    /// </summary>
    private bool _setsWindow;
    private (Vector2I Size, bool FullScreen)? _windowSet;

    /// <summary>Whether the game's window is the player's to set: on a computer, where a handheld's screen is the device's own.</summary>
    public static bool WindowIsSettable => OS.HasFeature("pc");

    /// <summary>A loop, its game drawn into a picture of its own (<see cref="Picture"/>).</summary>
    public GameLoop() => AddChild(Picture);

    /// <summary>The picture the game is drawn into, which the window shows once the loop is fitted to it.</summary>
    public GamePicture Picture { get; } = new();

    /// <summary>
    /// Starts a session of <paramref name="definition"/>'s game, taking its input from <paramref name="source"/> and
    /// its assets from <paramref name="content"/>.
    /// </summary>
    public void Start(GameDefinition definition, IInputSource source, ContentLibrary content, SaveFile saves, Options options)
    {
        if (_session is not null)
            throw new InvalidOperationException("The game loop has already been started.");
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(content);
        definition.CheckRememberedNames(content);
        GodotValuesLetGo.KeepUntilShutdown();
        _input = new InputSampler(source);
        _session = new GameSession(definition, Picture, content, saves, options);
    }

    /// <summary>The running game.</summary>
    /// <exception cref="InvalidOperationException">The loop has not been started.</exception>
    public GameSession Session => _session ?? throw new InvalidOperationException("The game loop has not been started.");

    /// <summary>Plays one update: takes the update's input and steps the session.</summary>
    public void Step()
    {
        InputSampler input = _input ?? throw new InvalidOperationException("The game loop has not been started.");
        Session.Step(input.Sample());
    }

    /// <summary>
    /// When the loop is the program's main scene, starts the game the project setting names, played from the player's
    /// devices. A loop created in code is started by <see cref="Start"/> and does nothing here.
    /// </summary>
    public override void _Ready()
    {
        if (_session is not null)
            return;
        try
        {
            string path = ProjectSettings.GetSetting(GameDefinitionSetting, "").AsString();
            if (path.Length == 0)
                throw new InvalidOperationException($"The project setting \"{GameDefinitionSetting}\" names no game definition.");
            GameDefinition definition = ResourceLoader.Load<GameDefinition>(path)
                ?? throw new InvalidOperationException($"\"{path}\" is not a game definition.");

#if !TOOLS
            // An exported game with no assets installed has nothing of the game to show: it has them made first, when
            // there are none or they are another version's, and begins after.
            AssetsMaker maker = definition.AssetsMaker;
            if (AssetsSetup.IsNeeded(maker, ContentLibrary.InstalledFolder))
            {
                AddChild(AssetsSetup.Of(maker, ContentLibrary.InstalledFolder, () => Begin(definition)));
                return;
            }
#endif

            Begin(definition);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Begins the game the project names, played from the player's devices, its assets being there.</summary>
    private void Begin(GameDefinition definition)
    {
        try
        {
            IReadOnlyList<GameAction> actions = definition.AllActions;
            Options options = Options.Load(ProjectSettings.GlobalizePath("user://options.json"), definition.StandardBindings);
            options.AddMissingControls(definition.StandardControls);
            options.ApplyBindings(actions);
            var devices = new DeviceInputSource();
            AddChild(devices);
            devices.Watch(actions);
            var saves = new SaveFile(ProjectSettings.GlobalizePath("user://saves"), definition.SaveSlots);
            Start(definition, devices, ContentLibrary.ForProject(), saves, options);
            AddChild(new Engine.Audio.AudioDirector(Session));
            FitToWindow();
            _setsWindow = WindowIsSettable;
            SetWindow();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Shows the started game's picture in the window, fitted to it now and each time the window changes size
    /// (<see cref="FitScreen"/>): for a loop that shows the game, as the game's own start does and a renderer of it.
    /// </summary>
    public void FitToWindow()
    {
        AddChild(Picture.Shown);
        GetWindow().SizeChanged += FitScreen;
        FitScreen();
    }

    /// <summary>
    /// Fits the game's picture to the window: the standard screen whole, scaled up by whole multiples, with as much
    /// more shown either way as the window has room for at that scale. Every screen is laid out on the standard
    /// screen, which stands in the middle of the display; the room in play shows more of itself about the camera's view.
    /// Filling the screen at the game's asking, it is fitted to the largest part of the screen of the shape of the window
    /// the game asks for (#4645): the shape alone, not its size, so the picture is the same whatever size was asked.
    /// </summary>
    private void FitScreen()
    {
        Window window = GetWindow();
        Vector2I area = window.Mode == Window.ModeEnum.Fullscreen && _windowSet is { FullScreen: true } set ? Within(window.Size, set.Size) : window.Size;
        Vector2I size = ScreenFor(area, GameSession.StandardScreen);
        window.ContentScaleSize = size;
        Session.Shown.Resize(size);
        Picture.Fit(size, ScaleFor(area, GameSession.StandardScreen), Session.Shown.Margin);
    }

    /// <summary>The largest size of <paramref name="shape"/>'s shape that lies within <paramref name="screen"/>.</summary>
    private static Vector2I Within(Vector2I screen, Vector2I shape) =>
        (long)screen.X * shape.Y <= (long)screen.Y * shape.X
            ? new Vector2I(screen.X, (int)((long)screen.X * shape.Y / shape.X))
            : new Vector2I((int)((long)screen.Y * shape.X / shape.Y), screen.Y);

    /// <summary>
    /// The size of the picture, in the game's pixels, for a window <paramref name="window"/> pixels in size: scaled by
    /// the largest whole multiple at which the standard screen fits whole, so the window's short side shows all of it,
    /// and each side as long as the window has room for at that scale, so the rows or columns left over on the short
    /// side show more as well. Never smaller than the standard screen either way.
    /// </summary>
    public static Vector2I ScreenFor(Vector2I window, Vector2I standard)
    {
        int scale = ScaleFor(window, standard);
        return new Vector2I(Math.Max(standard.X, window.X / scale), Math.Max(standard.Y, window.Y / scale));
    }

    /// <summary>How many of a window's pixels <paramref name="window"/> in size show each of the game's: the largest whole multiple at which the standard screen fits whole.</summary>
    public static int ScaleFor(Vector2I window, Vector2I standard) => Math.Max(1, Math.Min(window.X / standard.X, window.Y / standard.Y));

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_session is null)
            return;
        try
        {
            Step();
            SetWindow();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Sets the window as the game asks, when it asks for other than was last set: filling the screen, or of its size
    /// in the middle of the screen. The window the player sizes by hand stays so until the game asks for another.
    /// </summary>
    private void SetWindow()
    {
        if (!_setsWindow)
            return;
        (Vector2I Size, bool FullScreen) asked = Session.Definition.DisplayWindow(Session);
        if (_windowSet == asked)
            return;
        _windowSet = asked;
        Window window = GetWindow();
        if (asked.FullScreen)
        {
            window.Mode = Window.ModeEnum.Fullscreen;
        }
        else
        {
            window.Mode = Window.ModeEnum.Windowed;
            window.Size = asked.Size;
            window.MoveToCenter();
        }

        // Fitted at once to what was asked: a shape asked for in full screen changes no size of the window, and so
        // brings no word that the window changed.
        FitScreen();
    }

    /// <summary>
    /// The process boundary. Godot would log an escaping exception and carry on with half an update done, so the error
    /// is printed in full and the program ends with a failing exit code.
    /// </summary>
    private void Fail(Exception exception)
    {
        // Through Godot's own printing, so that it reaches the log file as well as standard error: an exported game has
        // no console, and the log is all that is left of it.
        GD.PrintErr(exception.ToString());
        SetPhysicsProcess(false);
        GetTree().Quit(1);
    }
}
