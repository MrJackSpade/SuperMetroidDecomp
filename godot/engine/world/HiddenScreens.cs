using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// What covers the part of the display that shows what the camera never would: past the room's edges, and the
/// screens closed to the view, but for what lies in the camera's own view, which is always shown as the camera has
/// it. A room shown turned (<see cref="Room.ShownTurn"/>) is hidden turned, so what is turned with it may be seen
/// past its edges. The room has one, over everything in it, and puts it where the display is each time it shows
/// itself.
/// </summary>
public partial class HiddenScreens : Node2D
{
    private ShownView? _shown;
    private PixelRect _rect;
    private PixelRect _view;
    private RoomTurn? _turn;

    /// <summary>Covers, for this update, what <paramref name="shown"/> hides about the camera's view, the room shown with <paramref name="turn"/>.</summary>
    internal void Follow(ShownView shown, Camera camera, RoomTurn? turn)
    {
        _shown = shown;
        _rect = shown.RectOf(camera);
        _view = camera.View;
        _turn = turn;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_shown is null)
            return;
        Vector2[][] around = [.. AroundView()];
        if (around.Length == 0)
            return;
        foreach (Vector2[] hidden in HiddenShapes(_shown))
        {
            Vector2[] turned = Turned(hidden);
            foreach (Vector2[] part in around)
            {
                foreach (Vector2[] covered in Geometry2D.IntersectPolygons(part, turned))
                    DrawColoredPolygon(covered, Colors.Black);
            }
        }
    }

    /// <summary>
    /// What is hidden, in the room's own place before any turn: what lies around the room, as four strips reaching past
    /// everything the display can show, and each screen of the room that is hidden.
    /// </summary>
    private IEnumerable<Vector2[]> HiddenShapes(ShownView shown)
    {
        Vector2I screens = shown.RoomScreens;
        float width = screens.X * Camera.Screen, height = screens.Y * Camera.Screen;

        // Far enough that a strip turned any way still covers the display.
        float reach = 2 * (Math.Abs(_rect.Left) + Math.Abs(_rect.Top) + _rect.Width + _rect.Height + width + height);
        yield return Box(-reach, -reach, 0, height + reach);
        yield return Box(width, -reach, width + reach, height + reach);
        yield return Box(0, -reach, width, 0);
        yield return Box(0, height, width, height + reach);
        for (int row = 0; row < screens.Y; row++)
        {
            for (int column = 0; column < screens.X; column++)
            {
                if (shown.IsHiddenScreen(column, row))
                    yield return Box(column * Camera.Screen, row * Camera.Screen, (column + 1) * Camera.Screen, (row + 1) * Camera.Screen);
            }
        }
    }

    /// <summary>The display less the camera's view, as up to four boxes: above it, below it, and to either side.</summary>
    private IEnumerable<Vector2[]> AroundView()
    {
        int left = _rect.Left, top = _rect.Top, right = _rect.Right, bottom = _rect.Bottom;
        int viewLeft = Math.Clamp(_view.Left, left, right), viewRight = Math.Clamp(_view.Right, left, right);
        int viewTop = Math.Clamp(_view.Top, top, bottom), viewBottom = Math.Clamp(_view.Bottom, top, bottom);
        if (viewTop > top)
            yield return Box(left, top, right, viewTop);
        if (viewBottom < bottom)
            yield return Box(left, viewBottom, right, bottom);
        if (viewLeft > left)
            yield return Box(left, viewTop, viewLeft, viewBottom);
        if (viewRight < right)
            yield return Box(viewRight, viewTop, right, viewBottom);
    }

    /// <summary>A shape as the room's turn shows it.</summary>
    private Vector2[] Turned(Vector2[] shape)
    {
        if (_turn is not { } turn)
            return shape;
        var centre = new Vector2(turn.Centre.X.Whole, turn.Centre.Y.Whole);
        return [.. shape.Select(point => centre + (point - centre).Rotated((float)turn.Radians))];
    }

    private static Vector2[] Box(float left, float top, float right, float bottom) =>
        [new(left, top), new(right, top), new(right, bottom), new(left, bottom)];
}
