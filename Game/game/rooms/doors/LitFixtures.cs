using Engine.Actors.Components;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game;

/// <summary>
/// The pictures of a room's fixtures drawn a second time beside its tiles as a door's passage draws those
/// (<see cref="DoorTransitionMode"/>): the cartridge draws a fixture with the room's tiles, and what of it is in the
/// colours the passage keeps, as the frames of Ceres's doors are nearly whole (#5511), stays lit as theirs does. It is
/// put beneath what draws the tiles, lies where that lies and is drawn with its material. On the screen of the room left,
/// which shows over its black only what of the tiles lies in front, it draws only that part of each picture, at that depth
/// (<see cref="ShowOnlyInFront"/>).
/// </summary>
/// <param name="room">The room whose fixtures they are.</param>
public partial class LitFixtures(Room room) : Node2D
{
    /// <summary>One picture as a fixture shows it.</summary>
    /// <param name="Picture">The picture drawn.</param>
    /// <param name="Front">The part of it that lies in front, the size of the whole; none where no part does.</param>
    /// <param name="Placed">Where the origin of the visual that shows it lies from the room's terrain, and how it is turned.</param>
    /// <param name="Corner">Where the picture's top left corner lies from that origin.</param>
    internal readonly record struct Shown(Texture2D Picture, Texture2D? Front, Transform2D Placed, Vector2I Corner);

    /// <summary>The pictures it draws: those the fixtures showed when it last followed them, which outlast the room.</summary>
    private List<Shown> _shown = [];

    /// <summary>Whether only the part of each picture that lies in front is drawn.</summary>
    private bool _onlyInFront;

    /// <summary>
    /// From here on draws only the part of each picture that lies in front, at the depth a terrain draws that part of its
    /// tiles: the screen of the room left is the terrain over black, and of the terrain only that part is over the black.
    /// </summary>
    public void ShowOnlyInFront()
    {
        _onlyInFront = true;
        (ZAsRelative, ZIndex) = (false, RoomDepth.TilesInFront);
        QueueRedraw();
    }

    /// <summary>Takes the pictures the fixtures show now. Not asked once the room is gone: it goes on drawing the last.</summary>
    public void Follow()
    {
        List<Shown> now = ShownIn(room);
        if (now.SequenceEqual(_shown))
            return;
        _shown = now;
        QueueRedraw();
    }

    /// <summary>The pictures that the fixtures of <paramref name="room"/> show now, in the order they stand in it; one that is hidden shows none.</summary>
    /// <param name="room">The room, which has its terrain.</param>
    internal static List<Shown> ShownIn(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        Transform2D toTerrain = room.Terrain.GlobalTransform.AffineInverse();
        var shown = new List<Shown>();
        foreach (Fixture fixture in EntityNode.ChildrenOf<Fixture>(room))
        {
            foreach (ActorVisual visual in EntityNode.ChildrenOf<ActorVisual>(fixture))
            {
                if (visual.IsVisibleInTree() && visual.ShownPicture is { } picture)
                    shown.Add(new Shown(picture, visual.ShownFront, toTerrain * visual.GlobalTransform, visual.ShownOffset));
            }
        }

        return shown;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (Shown shown in _shown)
        {
            if ((_onlyInFront ? shown.Front : shown.Picture) is not { } drawn)
                continue;
            DrawSetTransformMatrix(shown.Placed);
            DrawTextureRect(drawn, new Rect2(shown.Corner, drawn.GetSize()), tile: false);
        }
    }
}
