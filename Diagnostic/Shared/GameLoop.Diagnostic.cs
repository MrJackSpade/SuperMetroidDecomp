using Engine.Content;
using Engine.Input;
using Godot;

namespace Engine.Core;

/// <summary>
/// The diagnostic builds' start of the loop (#4907): the game the project names, as the diagnostic builds it, played from
/// the player's options and mods, unattended, nothing the player presses reaching it, every frame timed
/// (<see cref="FrameTimes"/>), until it has played all it plays (<see cref="GameDefinition.HasDiagnosed"/>).
/// </summary>
public partial class GameLoop
{
    /// <summary>The timing of the run; none before it begins, or once it is written.</summary>
    private FrameTimes? _frameTimes;

    /// <summary>Begins the diagnostic run as the program starts: what the build readies first, then the run.</summary>
    /// <param name="definition">The game to be played.</param>
    partial void Begin(GameDefinition definition) => BeforeRun(definition, () => Settle(definition));

    /// <summary>What the build readies before its run, which then goes on with <paramref name="then"/>.</summary>
    /// <param name="definition">The game to be played.</param>
    /// <param name="then">What goes on with the run, called at once where there is nothing to ready.</param>
    private partial void BeforeRun(GameDefinition definition, Action then);

    /// <summary>Settles the renderer and has the game's shaders drawn, then plays the run.</summary>
    /// <param name="definition">The game to be played, which says what its options and shaders are.</param>
    private void Settle(GameDefinition definition)
    {
        try
        {
            // The renderer is settled from the player's options before anything is drawn. A diagnostic run is never
            // started again with another: the launcher that works around one would lose the run it started (#4907).
            Options before = OptionsBeforePlay(definition);
            SettleRenderer(definition, before, startsAgain: false);

            // The game's shaders are drawn before play, so that none is compiled while the run is timed. A run is
            // unattended: one that ended drawing them is not asked about.
            ContentLibrary content = ContentLibrary.ForProject();
            if (!DrawsShaders(definition, before, content, asksAfterCrash: false, () => Run(definition, content)))
                Run(definition, content);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Plays the run, its shaders drawn: from the player's options and mods, nothing pressed, timed.</summary>
    /// <param name="definition">The game to be played.</param>
    /// <param name="content">The project's files, which it is played from.</param>
    private void Run(GameDefinition definition, ContentLibrary content)
    {
        try
        {
            Options options = OptionsOf(definition);
            SettleRenderer(definition, options, startsAgain: false);
            SaveFile saves = SavesOf(definition);
            InstalledMods mods = InstalledModsOf(definition);
            Play(definition, new NothingPressed(), content, mods, saves, options);

            // Nothing the player presses reaches the run: no devices are watched (its input is NothingPressed), the
            // picture passes no key or button on to what it holds, and the window's own controls take none.
            Picture.Shown.SetProcessInput(false);
            GetWindow().GuiDisableInput = true;
            _frameTimes = new FrameTimes(Session);
            AddChild(_frameTimes);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>A run held back by its build plays nothing until it is let go.</summary>
    /// <param name="held">Set to whether the run waits still.</param>
    partial void Holds(ref bool held) => held = _frameTimes is { Waits: true };

    /// <summary>Has the update just played timed, and ends the run once the game has played all it plays.</summary>
    /// <param name="microseconds">How long the update took, by the wall clock.</param>
    partial void Updated(ulong microseconds)
    {
        if (_frameTimes is not { } times)
            return;
        times.Updated(microseconds);

        // A run that has played all it plays is written, and nothing more of it is played.
        if (Session.Definition.HasDiagnosed(Session))
        {
            _frameTimes = null;
            SetPhysicsProcess(false);
            times.Finish();
        }
    }
}
