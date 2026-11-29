using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// Parts of a room kept hidden on a display larger than the camera's view until the player has stepped onto its tile,
/// and shown for good from then on: for a secret the cartridge hides only by the edges of its screen, which a larger
/// display would show. It covers what it hides with black, but never inside the camera's own view, so nothing the
/// cartridge shows is ever covered. Its revealing is remembered in progress by its name, so it stays shown however the
/// room is left and come back to. Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// It stands at the top-left corner of the tile that reveals it, <see cref="RevealSize"/> across and down; what it
/// hides (<see cref="Hides"/>) is given in the room's own pixels. It is drawn over everything of the room.
/// </remarks>
public partial class HiddenArea : RoomObject
{
    /// <summary>What it hides until it is revealed, each a rectangle in the room's own pixels.</summary>
    [Export]
    public Godot.Collections.Array<Rect2I> Hides { get; set; } = [];

    /// <summary>The size of the place that reveals it, from where it stands.</summary>
    [Export]
    public Vector2I RevealSize { get; set; } = new(16, 16);

    /// <inheritdoc/>
    public override bool MustBeRemembered => true;

    /// <summary>Whether it has been revealed, in this room or ever before.</summary>
    private bool _revealed;

    /// <summary>Whether it is in a room, and may be drawn.</summary>
    private bool _inRoom;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_revealed, _inRoom) = (IsRemembered, true);
        ZAsRelative = false;
        ZIndex = RoomDepth.Hidden;
        QueueRedraw();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        if (_revealed)
            return;
        PixelPosition player = Room.Player.Position;
        var tile = new PixelRect(Position.X.Whole, Position.Y.Whole, RevealSize.X, RevealSize.Y);
        if (!tile.Contains(player.X.Whole, player.Y.Whole))
            return;
        _revealed = true;
        Remember();
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // What it covers keeps out of the camera's view, which moves on every update.
        if (_inRoom && !_revealed)
            QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (!_inRoom || _revealed)
            return;
        PixelRect view = Room.Session.Camera.View;
        var kept = new Rect2I(view.Left, view.Top, view.Width, view.Height);
        var at = new Vector2I(Position.X.Whole, Position.Y.Whole);
        foreach (Rect2I hidden in Hides)
        {
            foreach (Rect2I part in Outside(hidden, kept))
                DrawRect(new Rect2I(part.Position - at, part.Size), Colors.Black);
        }
    }

    /// <summary>The parts of <paramref name="whole"/> that lie outside <paramref name="kept"/>: above, below, left and right of it.</summary>
    private static IEnumerable<Rect2I> Outside(Rect2I whole, Rect2I kept)
    {
        Rect2I within = whole.Intersection(kept);
        if (within.Size.X <= 0 || within.Size.Y <= 0)
        {
            yield return whole;
            yield break;
        }

        if (within.Position.Y > whole.Position.Y)
            yield return new Rect2I(whole.Position.X, whole.Position.Y, whole.Size.X, within.Position.Y - whole.Position.Y);
        if (within.End.Y < whole.End.Y)
            yield return new Rect2I(whole.Position.X, within.End.Y, whole.Size.X, whole.End.Y - within.End.Y);
        if (within.Position.X > whole.Position.X)
            yield return new Rect2I(whole.Position.X, within.Position.Y, within.Position.X - whole.Position.X, within.Size.Y);
        if (within.End.X < whole.End.X)
            yield return new Rect2I(within.End.X, within.Position.Y, whole.End.X - within.End.X, within.Size.Y);
    }
}
