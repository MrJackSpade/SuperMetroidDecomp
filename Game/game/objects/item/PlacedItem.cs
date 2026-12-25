using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game;

/// <summary>
/// An item of this game as a room places it: one that may lie in a Chozo ball. The ball is a barrier around it, which it lays
/// in the room beside itself (<see cref="Lays"/>), and is there until the item has been taken.
/// </summary>
[ModOverridable]
public partial class PlacedItem : Item, Rooms.ILaysThings
{
    /// <summary>The definition of a Chozo ball.</summary>
    private const string BallFile = "objects/item_shell.json";

    /// <summary>How far the ball's corner is from the item, which lies at its middle, in pixels.</summary>
    private static readonly Vector2 BallCorner = new(-8, -8);

    /// <summary>Whether it lies in a Chozo ball.</summary>
    [Export]
    public virtual bool InBall { get; set; }

    /// <summary>
    /// When its ball is there, the item not taken: for an item that lies bare where its room has none for it, as the Gravity
    /// Suit does in a game whose items are all there before Phantoon is beaten. Null for one in its ball wherever it lies.
    /// </summary>
    [Export]
    public virtual Condition? BallWhen { get; set; }

    /// <summary>Its ball, where it lies in one: there when the item is, or as <see cref="BallWhen"/> says, and gone for good once the item has been taken.</summary>
    /// <param name="content">What makes the ball from its definition.</param>
    /// <returns>What it lays in the room with it; nothing for one in no ball.</returns>
    public virtual IEnumerable<Rooms.LaidThing> Lays(ContentLibrary content)
    {
        if (InBall)
            yield return new Rooms.LaidThing(Rooms.RoomLaying.Numbered("ItemShell", this), Rooms.LaidPlace.Beside, () => Ball(content));
    }

    /// <summary>A new ball around it.</summary>
    /// <param name="content">What makes the ball from its definition.</param>
    /// <returns>The ball.</returns>
    protected virtual Barrier Ball(ContentLibrary content)
    {
        var notTaken = new Condition { Kind = ConditionKind.None, Parts = [new Condition { Kind = ConditionKind.FactRecorded, About = RememberedAs }] };
        var ball = (Barrier)content.MakeFrom(BallFile);
        ball.DataFile = BallFile;
        ((Node2D)ball).Position = ((Node2D)this).Position + BallCorner;
        ball.PresentWhen = (BallWhen ?? PresentWhen) is { } there ? new Condition { Kind = ConditionKind.All, Parts = [there, notTaken] } : notTaken;
        return ball;
    }
}
