using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the
/// places that reveal it, and shown for good from then on: for a secret the cartridge hides only by the edges of its
/// screen, which a larger display would show. It covers what it hides with black, whatever the camera shows: what it
/// hides is to lie where the cartridge's camera never goes before a place that reveals it is reached. Revealed while
/// the room is played it fades away; found revealed as the room is entered, by progress or by where the player
/// arrives, it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the
/// room is left and come back to. Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// What it hides (<see cref="Hides"/>) and the places that reveal it (<see cref="Reveals"/>) are given in the room's own
/// pixels; it stands at the room's corner. It is drawn over everything of the room.
/// </remarks>
public partial class HiddenArea : RoomObject
{
    /// <summary>How many updates it takes to fade away once revealed.</summary>
    private const int FadeUpdates = 15;

    /// <summary>What it hides until it is revealed, each a rectangle in the room's own pixels.</summary>
    [Export]
    public Godot.Collections.Array<Rect2I> Hides { get; set; } = [];

    /// <summary>The places that reveal it when the player's middle is within one, each a rectangle in the room's own pixels.</summary>
    [Export]
    public Godot.Collections.Array<Rect2I> Reveals { get; set; } = [];

    /// <inheritdoc/>
    public override bool MustBeRemembered => true;

    /// <summary>How much of the cover is left: 1 whole, 0 gone.</summary>
    private float _cover;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        ZAsRelative = false;
        ZIndex = RoomDepth.Hidden;
        if (!IsRemembered && PlayerIsInAReveal())
            Remember();
        _cover = IsRemembered ? 0 : 1;
        QueueRedraw();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        if (_cover <= 0)
            return;
        if (IsRemembered)
            _cover = Math.Max(0, _cover - 1f / FadeUpdates);
        else if (PlayerIsInAReveal())
            Remember();
        QueueRedraw();
    }

    /// <summary>Whether the player's middle is within one of the places that reveal it.</summary>
    private bool PlayerIsInAReveal()
    {
        PixelPosition player = Room.Player.Position;
        var at = new Vector2I(player.X.Whole, player.Y.Whole);
        foreach (Rect2I reveal in Reveals)
        {
            if (reveal.HasPoint(at))
                return true;
        }

        return false;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_cover <= 0)
            return;
        var colour = new Color(0, 0, 0, _cover);
        foreach (Rect2I hidden in Hides)
            DrawRect(hidden, colour);
    }
}
