using Engine.Shared;

namespace Game.Compatibility;

/// <summary>
/// The shove the cartridge's Mother Brain and its dead Torizo give Samus off a part of theirs, which one measure reckons
/// for both: how far her body reaches into a rectangle laid from the part's place, by half her body's size and the
/// rectangle's edge on her side of that place, each axis by itself. It is asked of the collision world's rectangles, each
/// laid so that its test of two sharing a pixel answers as the cartridge's sums do.
/// </summary>
public static class PartShove
{
    /// <summary>How far she is pushed across at the least, and how far down, in pixels.</summary>
    private const int LeastAcross = 4, Down = 4;

    /// <summary>
    /// How far Samus is shoved off a rectangle of a part: right by as far as her body reaches into it, and by
    /// <see cref="LeastAcross"/> pixels at the least, and down by <see cref="Down"/>. Null where her body does not reach it.
    /// </summary>
    /// <param name="body">Her body.</param>
    /// <param name="from">Where she is from the part's place.</param>
    /// <param name="left">The rectangle's left edge from that place; left of it, where less than nothing.</param>
    /// <param name="top">Its top edge; above the place, where less than nothing.</param>
    /// <param name="right">Its right edge.</param>
    /// <param name="bottom">Its bottom edge.</param>
    public static PixelOffset? Off(PixelRect body, PixelOffset from, int left, int top, int right, int bottom)
    {
        // The cartridge counts her as reaching the part when she is no farther from an edge than half her body, so one
        // just touching it reaches it. Both rectangles therefore take in the pixel at their far edge: hers is half her
        // body's size each way from her place and that place's own pixel, a half of an odd size being its whole pixels;
        // the part's is as far each way from its place as each edge is given, whichever side the number puts it.
        int halfWidth = body.Width / 2, halfHeight = body.Height / 2;
        var reach = new PixelRect(from.X.Whole - halfWidth, from.Y.Whole - halfHeight, halfWidth * 2 + 1, halfHeight * 2 + 1);
        var part = new PixelRect(-Math.Abs(left), -Math.Abs(top), Math.Abs(left) + Math.Abs(right) + 1, Math.Abs(top) + Math.Abs(bottom) + 1);
        if (!reach.Overlaps(part))
            return null;

        // How far her reach goes past the part's edge on her side of its place, that edge's own pixel not counted.
        int across = from.X.Whole >= 0 ? part.Right - reach.Left - 1 : reach.Right - part.Left - 1;
        return PixelOffset.FromWhole(Math.Max(across, LeastAcross), Down);
    }
}
