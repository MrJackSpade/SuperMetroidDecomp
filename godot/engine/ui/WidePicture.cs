using Engine.Actors.Components;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A picture of the standard screen that can be shown again beyond its sides, turned over against its own edge
/// (<see cref="MirroredSides"/>), so that a picture [ABC] shown beyond both is [CBA][ABC][CBA] and reaches on across a
/// wide screen with no seam: the starfield of the menus and of Zebes seen from space, where the wide screen showed
/// black past the standard one (#4435). Where only a strip at each edge may be shown again (<see cref="MirroredWidth"/>),
/// as the stars beside the planet in the middle of the menus' picture, the strip is turned over against the edge and
/// then against itself, back and forth, as far out as the picture is wide. Drawn from its corner, nearest-pixel.
/// </summary>
public partial class WidePicture : Sprite2D
{
    private MirroredSides _mirroredBeyond;
    private int _mirroredWidth;

    /// <summary>The sides of the screen it is shown again beyond, turned over; none until it is told.</summary>
    [Export]
    public MirroredSides MirroredBeyond
    {
        get => _mirroredBeyond;
        set
        {
            _mirroredBeyond = value;
            QueueRedraw();
        }
    }

    /// <summary>
    /// How wide a strip of each of its edges is shown again beyond it, in the picture's pixels; the whole picture until
    /// it is told (zero).
    /// </summary>
    [Export]
    public int MirroredWidth
    {
        get => _mirroredWidth;
        set
        {
            _mirroredWidth = value;
            QueueRedraw();
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Texture is not { } texture || Centered)
            return;
        Vector2 size = texture.GetSize();
        float strip = _mirroredWidth > 0 ? Math.Min(_mirroredWidth, size.X) : size.X;
        if (_mirroredBeyond.HasFlag(MirroredSides.Left))
            DrawBeyond(texture, size, strip, left: true);
        if (_mirroredBeyond.HasFlag(MirroredSides.Right))
            DrawBeyond(texture, size, strip, left: false);
        DrawSetTransformMatrix(Transform2D.Identity);
    }

    /// <summary>
    /// Draws the strip <paramref name="strip"/> wide at one edge of <paramref name="texture"/> again and again beyond
    /// that edge, out to as far as the picture is wide: the first turned over against the edge, each next turned over
    /// against the one before, so each meets its neighbour in the same column of the picture.
    /// </summary>
    private void DrawBeyond(Texture2D texture, Vector2 size, float strip, bool left)
    {
        var source = new Rect2(left ? 0 : size.X - strip, 0, strip, size.Y);
        for (int i = 0; i * strip < size.X; i++)
        {
            float x = left ? -(i + 1) * strip : size.X + i * strip;
            // Turned over about the copy's own middle, x + strip / 2.
            DrawSetTransformMatrix(i % 2 == 0
                ? new Transform2D(new Vector2(-1, 0), new Vector2(0, 1), new Vector2(2 * x + strip, 0))
                : Transform2D.Identity);
            DrawTextureRectRegion(texture, new Rect2(x, 0, strip, size.Y), source);
        }
    }
}
