using Engine.Audio;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Tools;

/// <summary>
/// Renders the attract sequence (#4071): the scene <c>godot/attract-movie.ps1</c> runs under Godot's movie maker, which
/// records every frame and the game's sound at a steady sixty a second. The game begins as it does when switched on,
/// on an empty folder of saves, and nothing is pressed: the title's opening plays to the title at rest, which, left
/// alone, shows its demos; they go straight through, every set one after another, those of a completed game too, with
/// no return to the title between them (<see cref="AttractMovieGame"/>). On the first black update after the last demo
/// it stops, before the title begins again. It plays the game one update a frame, and its sound after each update, as
/// the game's own start does.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: optionally <c>--demos N</c> to stop after the first N demos (a short one). It
/// ends with 0 once it has shown them, and 1 on an error, which it prints in full.
/// </remarks>
public partial class AttractMovie : Node
{
    private GameLoop? _loop;
    private AudioDirector? _director;
    private Menus.DemoSchedule? _schedule;

    /// <inheritdoc/>
    public override void _Ready()
    {
        try
        {
            int most = Most(OS.GetCmdlineUserArgs());
            AttractMovieGame definition = AttractMovieGame.Of(
                ResourceLoader.Load<GameDefinition>(ProjectSettings.GetSetting(GameLoop.GameDefinitionSetting).AsString())
                    ?? throw new InvalidOperationException($"The project setting \"{GameLoop.GameDefinitionSetting}\" names no game definition."),
                most);

            // A game as switched on for the first time: an empty folder of saves, and the game's standard buttons.
            string saves = Path.Combine(Path.GetTempPath(), "attract-movie-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(saves);
            Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
            options.AddMissingControls(definition.StandardControls);
            options.ApplyBindings(definition.AllActions);

            _loop = new GameLoop { Name = "AttractLoop" };
            _loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), new SaveFile(saves, definition.SaveSlots), options);
            AddChild(_loop);
            // It plays the game and its sound itself, so that it stops on the very update the last demo ends.
            _loop.SetPhysicsProcess(false);
            _director = new AudioDirector(_loop.Session);
            _loop.AddChild(_director);
            _director.SetPhysicsProcess(false);
            _loop.FitToWindow();
            _schedule = _loop.Session.Service<Menus.DemoSchedule>();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_loop is null || _director is null || _schedule is null)
            return;
        try
        {
            _loop.Step();
            _director.Step();
            if (!_schedule.HasShownAll)
                return;
            SetPhysicsProcess(false);
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>How many demos to show, from its arguments: all of them unless <c>--demos N</c> asks for fewer.</summary>
    private static int Most(string[] arguments)
    {
        int most = int.MaxValue;
        for (int index = 0; index < arguments.Length; index++)
        {
            if (arguments[index] == "--demos" && index + 1 < arguments.Length)
                most = int.Parse(arguments[++index], System.Globalization.CultureInfo.InvariantCulture);
            else
                throw new ArgumentException($"The argument \"{arguments[index]}\" is not known.");
        }

        return most;
    }

    /// <summary>The process boundary: the error is printed in full and it ends with a failing exit code.</summary>
    private void Fail(Exception exception)
    {
        GD.PrintErr(exception.ToString());
        SetPhysicsProcess(false);
        GetTree().Quit(1);
    }

    /// <summary>Input from no one: nothing is ever pressed, so the title is left alone and its demos play out.</summary>
    private sealed class NothingPressed : IInputSource
    {
        public IReadOnlySet<GameAction> TakeActionsDown() => new HashSet<GameAction>();

        public IReadOnlyList<string> TakeButtonsPressed() => [];
    }
}
