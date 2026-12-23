using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Rooms.Display;

/// <summary>
/// One screen of a room, by where this node stands, closed to the display alone as the room is set up, until it is
/// told to "open" (<see cref="IShownRules.IsClosedToDisplay"/>): for what the cartridge never shows before the player reaches
/// it, which a display wider than the camera's view would. The camera, and play with it, go by the room's own screens
/// as the cartridge's do; only what the display shows beyond the camera's view keeps out of this one. Presentation
/// alone: nothing of play reads it.
/// </summary>
[Tool]
public partial class ScreenClosedToDisplay : Node2D, IPlaced, ITriggerTarget
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The screen, by column and row in the room.</summary>
    public Vector2I Screen => new(Mathf.FloorToInt(Position.X / SuperMetroid.RoomScreen), Mathf.FloorToInt(Position.Y / SuperMetroid.RoomScreen));

    /// <summary>Whether it has been told to open, and its screen is closed to the display no more.</summary>
    public bool IsOpen { get; private set; }

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        if (what != "open")
            throw new ArgumentException($"A screen closed to the display can be told to \"open\", not \"{what}\".", nameof(what));
        IsOpen = true;
    }

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, new Vector2I(SuperMetroid.RoomScreen, SuperMetroid.RoomScreen), Colors.Purple);
}
