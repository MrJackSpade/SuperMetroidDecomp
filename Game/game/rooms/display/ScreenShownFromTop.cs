using Engine.World;
using Godot;

namespace Game.Rooms.Display;

/// <summary>
/// One screen of a room, by where this node stands, whose top the display keeps at its own top while the camera's view
/// rests in it (<see cref="IShownRules.IsShownFromTop"/>), for as long as the room is played: for a screen in which the
/// camera lets its view rest lower than in the screen beside it, where a display taller than the camera's view would
/// follow the view down as it comes in and up again as it leaves, though the display could show the whole of both from
/// one place (#5319). The camera, and play with it, go by the room's own screens as the cartridge's do. Presentation
/// alone: nothing of play reads it.
/// </summary>
[Tool]
public partial class ScreenShownFromTop : Node2D, IPlaced
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The screen, by column and row in the room.</summary>
    public Vector2I Screen => new(Mathf.FloorToInt(Position.X / SuperMetroid.RoomScreen), Mathf.FloorToInt(Position.Y / SuperMetroid.RoomScreen));

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, new Vector2I(SuperMetroid.RoomScreen, SuperMetroid.RoomScreen), Colors.SkyBlue);
}
