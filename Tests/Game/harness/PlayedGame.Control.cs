using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Menus;

namespace Game.Tests;

/// <content>
/// How a check plays the game: what is held, pressed, pointed at and waited for. An update on which a mod's failure stops
/// play fails the check, saying what is wrong and where, unless the check asks for the failure (<see cref="FailureOf"/>).
/// </content>
public abstract partial class PlayedGame
{
    /// <summary>How many updates <see cref="Until"/> waits.</summary>
    private const int LongestWait = 2000;

    /// <summary>What was held on the update last played, from which the next update's presses are told.</summary>
    private HashSet<GameAction> _held = [];

    /// <summary>The inputs held on the update before (<see cref="StepInputs"/>).</summary>
    private HashSet<string> _inputsHeld = [];

    /// <summary>Whether a mod's failure is what the check plays for, and does not fail it (<see cref="FailureOf"/>).</summary>
    private bool _failureWanted;

    /// <summary>The screen that told of the last failure a check was failed for or asked for, which it is not failed for again; null for none yet.</summary>
    private GameMode? _failureTold;

    /// <summary>The controllers the updates played by <see cref="Step"/> from now on are told the player has; none until a check says.</summary>
    public DevicesUsed Devices { get; set; } = DevicesUsed.None;

    /// <summary>
    /// Has <paramref name="held"/> held already as the next update begins, as a state set up mid-way was being held
    /// into: none of it is pressed afresh on that update. No input of the control scheme's counts as held (<see cref="StepInputs"/>).
    /// </summary>
    /// <param name="held">All that counts as held; what is left out counts as let go.</param>
    public void HoldAlready(params GameAction[] held)
    {
        _held = [.. held];
        _inputsHeld = [];
    }

    /// <summary>
    /// Plays one update with <paramref name="held"/> held: each one not held on the update before is pressed on this
    /// one, as a controller's buttons are. One the control scheme in use has an input of the name for is that input.
    /// </summary>
    /// <param name="held">The actions; none for nothing held.</param>
    public void Step(params GameAction[] held)
    {
        Engine.Tests.CheckTime.ThrowIfOver();
        var now = new HashSet<GameAction>(held);
        InputSample sample = InputSample.None with
        {
            Down = now.Select(action => action.Name).ToHashSet(),
            Pressed = now.Where(action => !_held.Contains(action)).Select(action => action.Name).ToHashSet(),
            Devices = Devices,
        };

        Play(session =>
        {
            if (now.Count == 0)
            {
                session.Step(sample);
                return;
            }

            // What the scheme in use has an input for is asked through it, as a player asks: with the missiles armed CLASSIC's shot is a
            // missile. What it has none for, nor the menus, is asked for outright.
            ControlSchemes schemes = session.Schemes;
            GameAction[] outright = [.. now.Where(action => !schemes.Play.Has(action.Name) && !schemes.Menus.Has(action.Name))];
            session.Step(schemes.IntentsOf(sample).With(outright, outright.Where(action => !_held.Contains(action))));
        });
        HoldAlready(held);
    }

    /// <summary>Plays <paramref name="updates"/> updates with <paramref name="held"/> held on each, pressed on the first alone.</summary>
    /// <param name="updates">How many are played; 0 for none.</param>
    /// <param name="held">The actions held; none for nothing held.</param>
    public void Run(int updates, params GameAction[] held)
    {
        for (int update = 0; update < updates; update++)
            Step(held);
    }

    /// <summary>Plays <paramref name="count"/> updates with nothing held.</summary>
    /// <param name="count">How many are played; 0 for none.</param>
    public void Steps(int count) => Run(count);

    /// <summary>
    /// Plays one update with the control scheme's inputs <paramref name="held"/> held, by name: each one not held on the
    /// update before is pressed on this one. What they mean is the scheme's, the one the settings choose.
    /// </summary>
    /// <param name="held">The inputs' names, as the scheme gives them; none for nothing held.</param>
    public void StepInputs(params string[] held)
    {
        HashSet<string> now = [.. held];
        Play(session => session.Step(InputSample.None with { Down = now, Pressed = now.Where(input => !_inputsHeld.Contains(input)).ToHashSet() }));
        _held = [];
        _inputsHeld = now;
    }

    /// <summary>Plays <paramref name="updates"/> updates with the control scheme's inputs <paramref name="held"/> held on each, as <see cref="StepInputs"/> does.</summary>
    /// <param name="updates">How many are played; 0 for none.</param>
    /// <param name="held">The inputs' names, as the scheme gives them; none for nothing held.</param>
    public void RunInputs(int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            StepInputs(held);
    }

    /// <summary>Plays one update with an action newly pressed, and one with nothing held.</summary>
    /// <param name="action">What is pressed.</param>
    public void Press(GameAction action)
    {
        HoldAlready();
        Step(action);
        Step();
    }

    /// <summary>
    /// Plays one update with nothing held and the pointer moved onto the middle of <paramref name="area"/> as the display
    /// shows it, pressed there or not (#4627).
    /// </summary>
    /// <param name="area">What is pointed at, such as a row of a menu.</param>
    /// <param name="press">Whether the pointer is pressed there on that update.</param>
    public void PointAt(Godot.Control area, bool press)
    {
        Godot.Vector2 middle = area.GetGlobalTransformWithCanvas() * (area.Size / 2);
        var at = new Godot.Vector2I(Godot.Mathf.FloorToInt(middle.X), Godot.Mathf.FloorToInt(middle.Y));
        Play(session => session.Step(new GameInput([], [], pointer: new Pointer(at, Moved: true, Pressed: press, Back: false, Wheel: 0))));
        HoldAlready();
    }

    /// <summary>
    /// Plays <paramref name="count"/> updates with nothing held and a finger on a touch screen at <paramref name="at"/>
    /// in <paramref name="control"/>'s own coordinates, as the display shows it (#4814).
    /// </summary>
    /// <param name="control">What is touched, such as a touch control.</param>
    /// <param name="at">The place from the control's own top left corner, before it is scaled or moved.</param>
    /// <param name="count">How many updates the finger stays down for.</param>
    public void TouchAt(Godot.Control control, Godot.Vector2 at, int count)
    {
        Godot.Vector2 shown = control.GetGlobalTransformWithCanvas() * at;
        var finger = new Godot.Vector2I(Godot.Mathf.FloorToInt(shown.X), Godot.Mathf.FloorToInt(shown.Y));
        for (int update = 0; update < count; update++)
            Play(session => session.Step(new GameInput([], [], touches: [new Touch(0, finger)])));
        HoldAlready();
    }

    /// <summary>Plays with <paramref name="held"/> held until <paramref name="holds"/>, which it does within the updates a check can wait.</summary>
    /// <param name="holds">What is waited for, asked before each update; within 2000, or the check fails.</param>
    /// <param name="held">The actions held on every update; none for nothing held.</param>
    public void Until(Func<GameSession, bool> holds, params GameAction[] held)
    {
        for (int update = 0; update < LongestWait; update++)
        {
            if (holds(Session))
                return;
            Step(held);
        }

        throw new CheckFailedException($"It was not so in {LongestWait} updates; {Session.Mode.GetType().Name} is in control.");
    }

    /// <summary>Plays with nothing held until the room is in play, as a game begun anew is only once its room has faded in.</summary>
    /// <returns>The room.</returns>
    public Room UntilInPlay()
    {
        Until(static session => session.Mode is PlayingMode);
        return Room;
    }

    /// <summary>
    /// Plays as <paramref name="playing"/> does, for a check of a mod's failure: that stops play there without failing the
    /// check, which fails where nothing stops it, or where a failure had stopped it before.
    /// </summary>
    /// <param name="playing">Plays or draws until past the failure, such as <c>() => play.Run(30)</c>.</param>
    /// <returns>What the player is told is wrong: the mod, the file, the line and the problem.</returns>
    public ModFailure FailureOf(Action playing)
    {
        ArgumentNullException.ThrowIfNull(playing);
        FailsNot();
        GameMode before = Session.Mode;
        _failureWanted = true;
        try
        {
            playing();
        }
        finally
        {
            _failureWanted = false;
        }

        ModFailure failure = (ReferenceEquals(Session.Mode, before) ? null : Failure) ?? throw new CheckFailedException($"No mod's failure stops play; {Session.Mode.GetType().Name} is in control.");
        _failureTold = Session.Mode;
        return failure;
    }

    /// <summary>What is wrong with a mod, where that has stopped play and the player is being told of it; null while play goes on.</summary>
    private ModFailure? Failure => (Session.Mode as IModFailureScreen)?.Failure;

    /// <summary>
    /// Has the game do <paramref name="act"/>, and fails the check where a mod's failure has stopped play, then or since it was last
    /// asked, as what a check does to the session itself can.
    /// </summary>
    /// <param name="act">Steps the game once, has it drawn, or changes what is in it.</param>
    private void Play(Action<GameSession> act)
    {
        FailsNot();
        act(Session);
        FailsNot();
    }

    /// <summary>Fails the check where a mod's failure has stopped play that it has not been told of, unless it asks for one.</summary>
    private void FailsNot()
    {
        if (_failureWanted || ReferenceEquals(Session.Mode, _failureTold) || Failure is not { } failure)
            return;
        _failureTold = Session.Mode;
        throw new CheckFailedException($"play stops at a failure of the mod \"{failure.Mod}\": {(failure.Line == 0 ? failure.File : $"{failure.File}:{failure.Line}")}: {failure.Problem ?? failure.Words?.Name}");
    }

    /// <summary>Pauses play and waits until the pause screen takes presses, on its map.</summary>
    /// <returns>The screen, in use.</returns>
    public PauseScreen Pause()
    {
        Step(GameAction.Pause);
        Until(static session => session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse });
        return (PauseScreen)Session.Mode;
    }

    /// <summary>Pauses play as <see cref="Pause"/> does and turns to the equipment page, waiting until it has slid in and takes its presses.</summary>
    /// <returns>The screen, on that page.</returns>
    public PauseScreen PauseOnEquipment()
    {
        PauseScreen screen = Pause();
        InUse(10, Actions.MenuPageRight);
        InUse(190);
        return screen;

        // Updates on which the screen is fading count for none of them; the page turned to slides in within the 190.
        void InUse(int updates, params GameAction[] held)
        {
            for (int update = 0; update < updates; update++)
            {
                Until(_ => screen.Doing == PauseScreen.Phase.InUse);
                Step(held);
            }
        }
    }
}
