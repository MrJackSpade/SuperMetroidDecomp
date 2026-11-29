using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// What covers the part of the display that shows what the camera never would: past the room's edges, and the
/// screens closed to the view, but for what lies in the camera's own view. The room has one, over everything in it,
/// and puts it where the display is each time it shows itself.
/// </summary>
public partial class HiddenScreens : Node2D
{
    private ShownView? _shown;
    private PixelRect _rect;
    private PixelRect _view;

    /// <summary>Covers, for this update, what <paramref name="shown"/> hides about the camera's view.</summary>
    internal void Follow(ShownView shown, Camera camera)
    {
        _shown = shown;
        _rect = shown.RectOf(camera);
        _view = camera.View;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_shown is null)
            return;
        for (int row = Camera.ScreenOf(_rect.Top); row <= Camera.ScreenOf(_rect.Bottom - 1); row++)
        {
            for (int column = Camera.ScreenOf(_rect.Left); column <= Camera.ScreenOf(_rect.Right - 1); column++)
            {
                if (!_shown.IsHiddenScreen(column, row))
                    continue;
                Rect2I screen = new Rect2I(column * Camera.Screen, row * Camera.Screen, Camera.Screen, Camera.Screen)
                    .Intersection(new Rect2I(_rect.Left, _rect.Top, _rect.Width, _rect.Height));
                foreach (Rect2I part in Outside(screen, new Rect2I(_view.Left, _view.Top, _view.Width, _view.Height)))
                    DrawRect(part, Colors.Black);
            }
        }
    }

    /// <summary>The parts of <paramref name="whole"/> that lie outside <paramref name="kept"/>: above, below, left and right of it.</summary>
    private static IEnumerable<Rect2I> Outside(Rect2I whole, Rect2I kept)
    {
        Rect2I within = whole.Intersection(kept);
        if (within.Size.X <= 0 || within.Size.Y <= 0)
        {
            if (whole.Size.X > 0 && whole.Size.Y > 0)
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
