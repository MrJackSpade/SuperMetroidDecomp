using Engine.Actors.Components;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A picture of the standard screen that can be shown again beyond its sides, repeated (<see cref="SidesBeyond"/>), so
/// that a picture [ABC] shown beyond both is [ABC][ABC][ABC] and reaches on across a wide screen: the starfield of the
/// menus and of Zebes seen from space, where the wide screen showed black past the standard one (#4435), its stars
/// repeated as stars are (#4518). Where only a strip at each edge may be shown again (<see cref="RepeatedWidth"/>), as
/// the stars at the sides of the menus' picture, its planet in the middle, the picture is shown as if repeated with its
/// middle left out: beyond its left edge its right edge's strip, again and again, and beyond its right edge its left
/// edge's, as far out as the picture is wide. Drawn from its corner, nearest-pixel.
/// </summary>
public partial class WidePicture : Sprite2D
{
    private SidesBeyond _repeatedBeyond;
    private int _repeatedWidth;

    /// <summary>The sides of the screen it is shown again beyond, repeated; none until it is told.</summary>
    [Export]
    public SidesBeyond RepeatedBeyond
    {
        get => _repeatedBeyond;
        set
        {
            _repeatedBeyond = value;
            QueueRedraw();
        }
    }

    /// <summary>
    /// How wide a strip of each of its edges is shown again beyond the other, in the picture's pixels; the whole picture
    /// until it is told (zero).
    /// </summary>
    [Export]
    public int RepeatedWidth
    {
        get => _repeatedWidth;
        set
        {
            _repeatedWidth = value;
            QueueRedraw();
        }
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Texture is not { } texture || Centered)
            return;
        Vector2 size = texture.GetSize();
        float strip = _repeatedWidth > 0 ? Math.Min(_repeatedWidth, size.X) : size.X;
        if (_repeatedBeyond.HasFlag(SidesBeyond.Left))
            DrawBeyond(texture, size, strip, left: true);
        if (_repeatedBeyond.HasFlag(SidesBeyond.Right))
            DrawBeyond(texture, size, strip, left: false);
    }

    /// <summary>
    /// Draws a strip <paramref name="strip"/> wide again and again beyond one edge of <paramref name="texture"/>, out to as
    /// far as the picture is wide: beyond its left edge the strip at its right edge, beyond its right edge the strip at its
    /// left, each as it is, so the picture and the strips beyond it lie as the picture repeated would.
    /// </summary>
    private void DrawBeyond(Texture2D texture, Vector2 size, float strip, bool left)
    {
        var source = new Rect2(left ? size.X - strip : 0, 0, strip, size.Y);
        for (int i = 0; i * strip < size.X; i++)
            DrawTextureRectRegion(texture, new Rect2(left ? -(i + 1) * strip : size.X + i * strip, 0, strip, size.Y), source);
    }
}
