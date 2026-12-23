using Engine.World;
using Godot;

namespace Game.Rooms.Display;

/// <summary>
/// What one room says of how it is shown on a display larger than the cartridge's screen, which its rooms were drawn
/// for: where the display stands in the room's narrow places. A room places one where it has something to say; the
/// screens the display alone is kept from or shown are marked each by itself (<see cref="ScreenClosedToDisplay"/>,
/// <see cref="ScreenShownToDisplay"/>, <see cref="ScreenShownFromTop"/>). None of it is the cartridge's, whose screen is
/// no larger than its view. Presentation alone: nothing of play reads it.
/// </summary>
[Tool]
public partial class WideDisplay : Node2D, IPlaced
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>
    /// Whether a display taller than the camera's view shows nothing lower than the view itself can reach: for a room
    /// that hides something in the rows of a screen the view rests short of. Elsewhere the display shows them.
    /// </summary>
    [Export]
    public bool HidesBelowViewRest { get; set; }

    /// <summary>
    /// The room's screens, by column and row, whose closing wins over another's: where an open stretch is narrower
    /// than the display and it must show a closed screen on one side or the other, it shows the side without one of
    /// these while they are closed. Parlor's hidden area at its top left, closed beside its shaft, over the screens
    /// its triggers close only to steer the camera.
    /// </summary>
    [Export]
    public Godot.Collections.Array<Vector2I> PriorityScreens { get; set; } = [];

    /// <summary>
    /// Whether a stretch of the room narrower than the display, that reaches the room's right edge, is shown against
    /// the display's right edge, not in its middle: for a door on the room's right edge reached by a way too narrow
    /// to fill the display, which stays at the display's edge as Samus goes to it and through it (Big Pink's door to
    /// the Spore Spawn Farming room, #5191).
    /// </summary>
    [Export]
    public bool ShownAgainstRight { get; set; }

    /// <summary>
    /// Whether a stretch of the room shorter than the display, that reaches the room's bottom, is shown against the
    /// display's bottom, not about its middle: for a way along the room's bottom too short to fill the display, which
    /// would otherwise show past the room's bottom, where there is nothing (the Landing Site's passage to its lower
    /// left door, #5184).
    /// </summary>
    [Export]
    public bool ShownAgainstBottom { get; set; }

    /// <summary>
    /// Whether what the display shows across is read from the row of screens the middle of the camera's view is in
    /// alone, not from every row the view is in: for a way under a floor whose row of screens opens differently from
    /// the row above it, which the view straddles, so that a jump lifting the view's top into the row above does not
    /// slide the display sideways (West Ocean's way under the ground, #5349).
    /// </summary>
    [Export]
    public bool ShownAcrossFromMiddleRow { get; set; }

    /// <summary>
    /// Whether a stretch of the room narrower than the display, that reaches the room's left edge, is shown against
    /// the display's left edge, not in its middle, as <see cref="ShownAgainstRight"/> is at the right: for a door on
    /// the room's left edge, which stays at the display's edge as Samus comes in by it (the Pillar Room, #5375).
    /// </summary>
    [Export]
    public bool ShownAgainstLeft { get; set; }
}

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
