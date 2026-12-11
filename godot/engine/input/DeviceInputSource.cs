using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>
/// The player's devices as an input source. It reads the keys by Godot's input map, where each action's name is bound
/// to the player's keys, and the controllers through <see cref="ControllerInput"/>, Godot's own state of them passed
/// through but for a controller the player made a layout for (#4753): an action is down while a controller's button
/// or axis bound to it is, an axis pushed the deadzone (<see cref="Options.Stick"/>), and a stick is read as one push for
/// the actions bound to its axes. It remembers every press between two updates so that a quick tap is not lost, and
/// reads only the controllers that are read (<see cref="Controllers"/>), worked out again as controllers come and go.
/// The mouse is the pointer (<see cref="Pointer"/>, #4627): where it stands in the game's pixels, its left button
/// pressing, its right asking to go back and its wheel's steps; a tap on a touch screen comes as the mouse's left button,
/// as Godot gives it. The system's arrow hides as a controller's button is pressed and shows again as the mouse moves.
/// Each finger on a touch screen is read where it stands (#4814), and one that touched and let go between two updates is
/// still given once. A finger let go is the pointer's too (#4836, #4837, #4838): soon, and not moved far, a tap, which
/// presses where it let go; moved far, a swipe the way it moved most. Godot's own turning of touches into the mouse's
/// clicks is off (the project's settings), as a click the moment a finger touches would take what a swipe is begun on.
/// </summary>
public partial class DeviceInputSource : Node, IInputSource
{
    /// <summary>The actions this source watches.</summary>
    private readonly List<GameAction> _actions = [];

    /// <summary>The actions that went down since they were last taken.</summary>
    private readonly HashSet<GameAction> _pressedSinceTaken = [];

    /// <summary>The buttons that went down since they were last taken, in order.</summary>
    private readonly List<string> _buttonsSinceTaken = [];

    /// <summary>For each controller, what was down on it as it was last read: as a press is taken, and as an action is held.</summary>
    private readonly Dictionary<int, HashSet<string>> _shown = [], _held = [];

    /// <summary>The options whose bindings and reading of the sticks are read; none until <see cref="Watch"/>.</summary>
    private Options? _options;

    /// <summary>The controllers as the game reads them; none until <see cref="Watch"/>.</summary>
    private ControllerInput? _controllerInput;

    /// <summary>The controllers read, by Godot's numbers for them, as they stood when they last came or went.</summary>
    private HashSet<int> _controllers = [];

    /// <summary>The pixel the pointer was last seen in, and the one it stood in as it was last taken; none before it was.</summary>
    private Vector2I? _pointerAt, _pointerTakenAt;

    /// <summary>What was asked of the pointer since it was last taken: a press, going back, and the wheel's steps.</summary>
    private bool _pointerPressed, _pointerBack;
    private int _wheel;

    /// <summary>The fingers down, by Godot's number for each, where they stand; and those let go since they were last taken that went down since, where they let go.</summary>
    private readonly Dictionary<int, Vector2I> _fingers = [];
    private readonly List<Vector2I> _tapsSinceTaken = [];

    /// <summary>The fingers that went down since they were last taken.</summary>
    private readonly HashSet<int> _downSinceTaken = [];

    /// <summary>For each finger down, where it went down, the update it went down in, by the pointer's takings, and how far from there it has moved.</summary>
    private readonly Dictionary<int, (Vector2I From, int Taken, float Far)> _strokes = [];

    /// <summary>How many times the pointer has been taken: once an update.</summary>
    private int _pointerTakings;

    /// <summary>Whether the press since the pointer was last taken was a tap, and the way a finger was swiped since then.</summary>
    private bool _tapped;
    private Swipe _swiped;

    /// <summary>
    /// The most a finger moves and still taps, in the game's pixels; the most updates a tap lasts, a finger held longer
    /// being a long press; and the least a finger moves to swipe.
    /// </summary>
    private const int TapReach = 6, TapUpdates = 20, SwipeReach = 16;

    /// <summary>
    /// Sets the actions to watch, each of which must be an action in Godot's input map, and the options whose bindings
    /// say which keys, buttons and axes give them.
    /// </summary>
    /// <exception cref="InvalidOperationException">An action is not in the input map.</exception>
    public void Watch(IEnumerable<GameAction> actions, Options options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
        _controllerInput = new ControllerInput(options);
        _actions.Clear();
        foreach (GameAction action in actions)
        {
            if (!InputMap.HasAction(action.Name))
                throw new InvalidOperationException($"The input map has no action named \"{action.Name}\".");
            _actions.Add(action);
        }

        _controllers = [.. Controllers.Read()];
    }

    /// <inheritdoc/>
    public override void _EnterTree() => Godot.Input.JoyConnectionChanged += ControllersChanged;

    /// <inheritdoc/>
    public override void _ExitTree() => Godot.Input.JoyConnectionChanged -= ControllersChanged;

    /// <summary>A controller came or went: the controllers read are worked out again.</summary>
    private void ControllersChanged(long controller, bool connected) => _controllers = [.. Controllers.Read()];

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventJoypadButton or InputEventJoypadMotion)
        {
            // The arrow is in the way of a game played on a controller, in a window or filling the screen.
            if (@event is InputEventJoypadButton { Pressed: true })
                Godot.Input.MouseMode = Godot.Input.MouseModeEnum.Hidden;
            if (_controllers.Contains(@event.Device))
                Read(@event.Device);
            return;
        }

        if (@event is InputEventMouse mouse)
        {
            ReadPointer(mouse);
            return;
        }

        if (@event is InputEventScreenTouch or InputEventScreenDrag)
        {
            ReadFinger(@event);
            return;
        }

        if (Core.Options.KeyOf(@event) is { } key)
            _buttonsSinceTaken.Add(key);
        foreach (GameAction action in _actions)
        {
            if (@event.IsActionPressed(action.Name))
                _pressedSinceTaken.Add(action);
        }
    }

    /// <summary>
    /// Reads <paramref name="controller"/> as something of it changed: what went down on it is taken as pressed, a
    /// button or an axis pushed half its reach as the buttons pressed, and the actions bound to what it holds.
    /// </summary>
    private void Read(int controller)
    {
        HashSet<string> shown = [.. Reading().Down(controller, Core.Options.AxisPressed)];
        _buttonsSinceTaken.AddRange(shown.Except(_shown.GetValueOrDefault(controller) ?? []));
        _shown[controller] = shown;

        HashSet<string> held = Held(controller);
        _pressedSinceTaken.UnionWith(ActionsOf(held.Except(_held.GetValueOrDefault(controller) ?? [])));
        _held[controller] = held;
        _pressedSinceTaken.UnionWith(OnSticks([controller]));
    }

    /// <inheritdoc/>
    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        var down = new HashSet<GameAction>(_pressedSinceTaken);
        foreach (GameAction action in _actions)
        {
            if (Godot.Input.IsActionPressed(action.Name))
                down.Add(action);
        }

        foreach (int controller in _controllers)
            down.UnionWith(ActionsOf(Held(controller)));
        down.UnionWith(OnSticks(_controllers));
        _pressedSinceTaken.Clear();
        return down;
    }

    /// <inheritdoc/>
    public Pointer TakePointer()
    {
        var pointer = new Pointer(_pointerAt, _pointerAt != _pointerTakenAt, _pointerPressed, _pointerBack, _wheel, _tapped, _swiped);
        _pointerTakenAt = _pointerAt;
        (_pointerPressed, _pointerBack, _wheel, _tapped, _swiped) = (false, false, 0, false, Swipe.None);
        _pointerTakings++;
        return pointer;
    }

    /// <inheritdoc/>
    public IReadOnlyList<Vector2I> TakeTouches()
    {
        List<Vector2I> touches = [.. _fingers.Values, .. _tapsSinceTaken];
        _tapsSinceTaken.Clear();
        _downSinceTaken.Clear();
        return touches;
    }

    /// <summary>
    /// Reads a finger on a touch screen: where it stands, in the pixel of the game it is in, as the window gives it; as it
    /// lets go it is gone, but one that went down since the fingers were last taken is kept for them once.
    /// </summary>
    private void ReadFinger(InputEvent finger)
    {
        (int index, Vector2 position, bool down) = finger switch
        {
            InputEventScreenTouch touch => (touch.Index, touch.Position, touch.Pressed),
            InputEventScreenDrag drag => (drag.Index, drag.Position, true),
            _ => throw new ArgumentException($"{finger.GetType().Name} is no finger's event.", nameof(finger)),
        };
        var at = new Vector2I(Mathf.FloorToInt(position.X), Mathf.FloorToInt(position.Y));
        if (down)
        {
            if (!_fingers.ContainsKey(index))
            {
                _downSinceTaken.Add(index);
                _strokes[index] = (at, _pointerTakings, 0);
            }

            _fingers[index] = at;
            (Vector2I from, int taken, float far) = _strokes[index];
            _strokes[index] = (from, taken, Math.Max(far, ((Vector2)(at - from)).Length()));
            return;
        }

        _fingers.Remove(index);
        if (_downSinceTaken.Remove(index))
            _tapsSinceTaken.Add(at);
        if (_strokes.Remove(index, out (Vector2I From, int Taken, float Far) stroke))
            EndStroke(stroke.From, at, _pointerTakings - stroke.Taken, Math.Max(stroke.Far, ((Vector2)(at - stroke.From)).Length()));
    }

    /// <summary>
    /// A finger let go at <paramref name="at"/>, having gone down at <paramref name="from"/> <paramref name="updates"/>
    /// updates before and moved at most <paramref name="far"/> from there: a tap, a swipe, or neither.
    /// </summary>
    private void EndStroke(Vector2I from, Vector2I at, int updates, float far)
    {
        if (far <= TapReach && updates <= TapUpdates)
        {
            (_pointerAt, _pointerPressed, _tapped) = (at, true, true);
            return;
        }

        if (far < SwipeReach || ((Vector2)(at - from)).Length() < SwipeReach)
            return;
        Vector2I moved = at - from;
        _swiped = Math.Abs(moved.X) >= Math.Abs(moved.Y) ? (moved.X < 0 ? Swipe.Left : Swipe.Right) : (moved.Y < 0 ? Swipe.Up : Swipe.Down);
    }

    /// <summary>
    /// Reads the mouse: where it stands, in the pixel of the game it is in, as every mouse event gives it in the window's
    /// own coordinates, which are the game's pixels across the whole display; its left button pressed, its right, and
    /// each step of its wheel. Moving it shows the arrow again.
    /// </summary>
    private void ReadPointer(InputEventMouse mouse)
    {
        _pointerAt = new Vector2I(Mathf.FloorToInt(mouse.Position.X), Mathf.FloorToInt(mouse.Position.Y));
        if (mouse is InputEventMouseMotion)
        {
            Godot.Input.MouseMode = Godot.Input.MouseModeEnum.Visible;
            return;
        }

        if (mouse is not InputEventMouseButton { Pressed: true } button)
            return;
        switch (button.ButtonIndex)
        {
            case MouseButton.Left:
                _pointerPressed = true;
                break;
            case MouseButton.Right:
                _pointerBack = true;
                break;
            case MouseButton.WheelUp:
                _wheel--;
                break;
            case MouseButton.WheelDown:
                _wheel++;
                break;
        }
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed()
    {
        List<string> taken = [.. _buttonsSinceTaken];
        _buttonsSinceTaken.Clear();
        return taken;
    }

    /// <summary>What <paramref name="controller"/> holds for the actions: its buttons pressed and its axes pushed the deadzone, but for the sticks, which are read as one push each.</summary>
    private HashSet<string> Held(int controller) =>
        [.. Reading().Down(controller, Watched().Stick.Deadzone).Where(button => !IsStickBinding(button))];

    private static bool IsStickBinding(string button) => button.StartsWith("axis:", StringComparison.Ordinal)
        && StickReading.IsStickAxis(int.Parse(button["axis:".Length..^1], System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>The actions bound to any of <paramref name="buttons"/>.</summary>
    private IEnumerable<GameAction> ActionsOf(IEnumerable<string> buttons)
    {
        Options options = Watched();
        var down = buttons.ToHashSet();
        return down.Count == 0 ? [] : _actions.Where(action => options.ButtonsOf(action.Name).Any(down.Contains));
    }

    /// <summary>The actions the sticks of <paramref name="controllers"/> give as they are pushed now.</summary>
    private IEnumerable<GameAction> OnSticks(IEnumerable<int> controllers)
    {
        Options options = Watched();
        ControllerInput read = Reading();
        var ways = new HashSet<string>();
        foreach (int controller in controllers)
        {
            foreach ((JoyAxis across, JoyAxis down) in StickReading.Sticks)
                ways.UnionWith(options.Stick.Ways(across, down, read.GetJoyAxis(controller, (int)across), read.GetJoyAxis(controller, (int)down)));
        }

        return ActionsOf(ways);
    }

    private Options Watched() => _options ?? throw new InvalidOperationException("The devices are read before they are told what to watch.");

    private ControllerInput Reading() => _controllerInput ?? throw new InvalidOperationException("The devices are read before they are told what to watch.");
}
