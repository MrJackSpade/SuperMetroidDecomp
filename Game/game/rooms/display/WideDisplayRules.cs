using Engine.World;
using Godot;

namespace Game.Rooms.Display;

/// <summary>
/// A room's rules for a display larger than the cartridge's screen, as the engine's shown view asks them: what the
/// room's <see cref="WideDisplay"/> says, if it has one, and the screens it marks.
/// </summary>
public sealed class WideDisplayRules : IShownRules
{
    private readonly Room _room;
    private WideDisplay? _display;
    private HashSet<Vector2I> _priority = [];
    private HashSet<Vector2I> _shown = [];
    private HashSet<Vector2I> _fromTop = [];
    private List<ScreenClosedToDisplay> _closed = [];
    private bool _read;

    /// <summary>The rules of <paramref name="room"/>, read from what it places when they are first asked.</summary>
    public WideDisplayRules(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        _room = room;
    }

    /// <summary>What the room says, read once: asked first as the room is shown, by when what is not present has left it.</summary>
    private WideDisplayRules Read()
    {
        if (_read)
            return this;
        _read = true;
        Godot.Collections.Array<Node> placed = _room.GetChildren();
        _display = placed.OfType<WideDisplay>().FirstOrDefault();
        _priority = [.. _display?.PriorityScreens ?? []];
        _shown = [.. placed.OfType<ScreenShownToDisplay>().Select(mark => mark.Screen)];
        _fromTop = [.. placed.OfType<ScreenShownFromTop>().Select(mark => mark.Screen)];
        _closed = [.. placed.OfType<ScreenClosedToDisplay>()];
        return this;
    }

    /// <inheritdoc/>
    public bool HidesBelowViewRest => Read()._display?.HidesBelowViewRest ?? false;

    /// <inheritdoc/>
    public bool AcrossFromMiddleRow => Read()._display?.ShownAcrossFromMiddleRow ?? false;

    /// <inheritdoc/>
    public bool AgainstLeft => Read()._display?.ShownAgainstLeft ?? false;

    /// <inheritdoc/>
    public bool AgainstRight => Read()._display?.ShownAgainstRight ?? false;

    /// <inheritdoc/>
    public bool AgainstBottom => Read()._display?.ShownAgainstBottom ?? false;

    /// <inheritdoc/>
    public bool HasPriority(Vector2I screen) => Read()._priority.Contains(screen);

    /// <inheritdoc/>
    public bool IsClosedToDisplay(Vector2I screen) => Read()._closed.Any(mark => !mark.IsOpen && mark.Screen == screen);

    /// <inheritdoc/>
    public bool IsShownToDisplay(Vector2I screen) => Read()._shown.Contains(screen);

    /// <inheritdoc/>
    public bool IsShownFromTop(Vector2I screen) => Read()._fromTop.Contains(screen);
}
