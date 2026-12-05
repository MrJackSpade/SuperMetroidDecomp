using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// Parts of a room kept hidden on a display larger than the camera's view until the player has been in one of the
/// places that reveal it, and shown for good from then on: for a secret the cartridge hides only by the edges of its
/// screen, which a larger display would show; or, with no place that reveals it, hidden for good: what the cartridge never
/// shows from the room at all, as the East Pants room's part of the Pants room's layout (#4530). It covers what it hides with black, or, where black would stand out
/// against what is about it, with a picture of the room's own repeated (<see cref="Cover"/>, #4532), whatever the camera
/// shows: what it hides is to lie where the cartridge's camera never goes before a place that reveals it is reached. Revealed while
/// the room is played it fades away; found revealed as the room is entered, by progress or by where the player
/// arrives, it is not there at all. Its revealing is remembered in progress by its name, so it stays shown however the
/// room is left and come back to. Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// What it hides (<see cref="Hides"/>) and the places that reveal it (<see cref="Reveals"/>) are given in the room's own
/// pixels; it stands at the room's corner. It is drawn over everything of the room, and no light falls on it: a cover of
/// the room's rock is as dark as the rock deep in it. A black cover lies under the fog, which lies over the dark about the
/// room too; a cover of the room's rock lies over it, as the rock would (<see cref="RoomDepth.HiddenUnderRock"/>, #4534).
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

    /// <summary>
    /// The picture it covers with, in the room's set of graphics (<c>{graphics}</c> in its path), laid again and again
    /// across what it hides from the room's corner, so its pattern keeps to the room's own; empty covers with black.
    /// </summary>
    [Export]
    public string Cover { get; set; } = "";

    /// <summary>The part of <see cref="Cover"/> laid again and again: the whole picture where it has no size.</summary>
    [Export]
    public Rect2I CoverPart { get; set; }

    /// <inheritdoc/>
    public override bool MustBeRemembered => true;

    /// <summary>The picture it covers with; null for black.</summary>
    private Texture2D? _coverPicture;

    /// <summary>How much of the cover is left: 1 whole, 0 gone.</summary>
    private float _cover;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        ZAsRelative = false;
        _coverPicture = Cover.Length > 0 ? Room.Content.LoadTexture(Cover) : null;
        ZIndex = _coverPicture is null ? RoomDepth.Hidden : RoomDepth.HiddenUnderRock;
        LightMask = 0;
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
        if (_coverPicture is not { } picture)
        {
            var black = new Color(0, 0, 0, _cover);
            foreach (Rect2I hidden in Hides)
                DrawRect(hidden, black);
            return;
        }

        Rect2I part = CoverPart.HasArea() ? CoverPart : new Rect2I(Vector2I.Zero, (Vector2I)picture.GetSize());
        var shade = new Color(1, 1, 1, _cover);
        foreach (Rect2I hidden in Hides)
        {
            // Each laying of the part from the room's corner that meets what it hides, cut to it.
            for (int top = hidden.Position.Y - Mathf.PosMod(hidden.Position.Y, part.Size.Y); top < hidden.End.Y; top += part.Size.Y)
            {
                for (int left = hidden.Position.X - Mathf.PosMod(hidden.Position.X, part.Size.X); left < hidden.End.X; left += part.Size.X)
                {
                    Rect2I shown = new Rect2I(left, top, part.Size.X, part.Size.Y).Intersection(hidden);
                    var from = new Rect2I(part.Position + shown.Position - new Vector2I(left, top), shown.Size);
                    DrawTextureRectRegion(picture, shown, from, shade);
                }
            }
        }
    }
}
