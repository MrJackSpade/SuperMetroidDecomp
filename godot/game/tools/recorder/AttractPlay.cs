using Engine.Audio;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Tools;

/// <summary>
/// The attract sequence, as the recorder plays it (#4071): the game begins as it does when switched on, on an empty
/// folder of saves, and nothing is pressed: the title's opening plays to the title at rest, which, left alone, shows
/// its demos; they go straight through, every set one after another, those of a completed game too, with no return
/// to the title between them (<see cref="AttractMovieGame"/>). Its last update to record is the first black one after
/// the last demo, before the title begins again.
/// </summary>
public sealed class AttractPlay : IRecordedPlay
{
    private readonly GameLoop _loop;
    private readonly AudioDirector _director;
    private readonly Menus.DemoSchedule _schedule;
    private readonly string _saves;

    /// <summary>
    /// Begins the game under <paramref name="host"/>, its sound played into <paramref name="sound"/>, to show at most
    /// <paramref name="demos"/> demos.
    /// </summary>
    public AttractPlay(Node host, ISoundOutput sound, int demos)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(sound);
        AttractMovieGame definition = AttractMovieGame.Of(
            ResourceLoader.Load<GameDefinition>(ProjectSettings.GetSetting(GameLoop.GameDefinitionSetting).AsString())
                ?? throw new InvalidOperationException($"The project setting \"{GameLoop.GameDefinitionSetting}\" names no game definition."),
            demos);

        // A game as switched on for the first time: an empty folder of saves, and the game's standard buttons.
        _saves = Path.Combine(Path.GetTempPath(), "attract-movie-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_saves);
        Options options = Options.Load(Path.Combine(_saves, "options.json"), definition.StandardBindings);
        options.AddMissingControls(definition.StandardControls);
        options.ApplyBindings(definition.AllActions);

        _loop = new GameLoop { Name = "AttractLoop" };
        _loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), new SaveFile(_saves, definition.SaveSlots), options);
        host.AddChild(_loop);
        // The recorder plays the game and its sound itself, so that it stops on the very update the last demo ends.
        _loop.SetPhysicsProcess(false);
        _director = new AudioDirector(_loop.Session, sound);
        _loop.AddChild(_director);
        _director.SetPhysicsProcess(false);
        _loop.FitToWindow();
        _schedule = _loop.Session.Service<Menus.DemoSchedule>();
    }

    /// <inheritdoc/>
    public GameSession Session => _loop.Session;

    /// <inheritdoc/>
    public string Place => "";

    /// <inheritdoc/>
    public string Account => "";

    /// <inheritdoc/>
    public bool Step()
    {
        _loop.Step();
        _director.Step();
        return _schedule.HasShownAll;
    }

    /// <summary>Deletes the saves it was played on.</summary>
    public void Dispose() => Directory.Delete(_saves, recursive: true);

    /// <summary>Input from no one: nothing is ever pressed, so the title is left alone and its demos play out.</summary>
    private sealed class NothingPressed : IInputSource
    {
        public IReadOnlySet<GameAction> TakeActionsDown() => new HashSet<GameAction>();

        public IReadOnlyList<string> TakeButtonsPressed() => [];
    }
}
