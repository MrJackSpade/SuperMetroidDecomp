using System.Runtime.InteropServices;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Shares a sheet's pictures between its frames (#1633): frames whose extracted pictures are the same, pixel for pixel in
/// colour, recolour region and blending, hold one picture. Composed frames that differed only in where their colours came
/// from install the same picture; the first frame in reading order keeps its rectangle, every later one shows that
/// rectangle, and the rectangle a later one held is cleared wherever no remaining frame lies.
/// </summary>
internal static partial class FrameSharing
{
    /// <summary>
    /// Points every frame of <paramref name="frames"/> whose picture an earlier frame already holds at that frame's
    /// rectangle, and clears what it held from <paramref name="pixels"/>, <paramref name="regions"/> and
    /// <paramref name="blending"/>, all <paramref name="size"/> pixels in reading order.
    /// </summary>
    internal static void Share(Dictionary<string, ConvertedSheetFrameDocument> frames, Extent16<ImagePixels> size,
        RgbaPixel[] pixels, int[]? regions, bool[] blending)
    {
        Ensure.NotNull(frames);
        Ensure.NotNull(pixels);
        Ensure.NotNull(blending);
        var held = new List<Rectangle>();
        // The held rectangles by the hash of what they hold: no two held hold the same, so a rectangle is the same as
        // at most one of them, and that one hashes alike.
        var heldByContent = new Dictionary<int, List<Rectangle>>();
        var vacated = new List<Rectangle>();
        var shownAt = new Dictionary<Rectangle, Rectangle>();
        foreach (Rectangle rectangle in frames.Values.Where(frame => frame.Size.X > 0 && frame.Size.Y > 0)
            .Select(frame => new Rectangle(frame.Corner, frame.Size)).Distinct()
            .OrderBy(rectangle => rectangle.Corner.Y).ThenBy(rectangle => rectangle.Corner.X))
        {
            int content = ContentHash(rectangle, size, pixels, regions, blending);
            if (!heldByContent.TryGetValue(content, out List<Rectangle>? alike))
                heldByContent[content] = alike = [];
            int same = alike.FindIndex(earlier => Same(earlier, rectangle, size, pixels, regions, blending));
            if (same >= 0)
            {
                shownAt.Add(rectangle, alike[same]);
                vacated.Add(rectangle);
            }
            else
            {
                held.Add(rectangle);
                alike.Add(rectangle);
            }
        }
        if (vacated.Count == 0)
            return;
        foreach (string name in frames.Keys.ToArray())
        {
            ConvertedSheetFrameDocument frame = frames[name];
            if (shownAt.TryGetValue(new Rectangle(frame.Corner, frame.Size), out Rectangle holder))
                frames[name] = frame with { Corner = holder.Corner };
        }
        foreach (Rectangle rectangle in vacated)
            Clear(rectangle, held, size, pixels, regions, blending);
    }

    /// <summary>Whether two frame rectangles hold the same extracted picture.</summary>
    private static bool Same(Rectangle first, Rectangle second, Extent16<ImagePixels> size, RgbaPixel[] pixels, int[]? regions,
        bool[] blending)
    {
        if (first.Size != second.Size)
            return false;
        int width = first.Size.X;
        for (int y = 0; y < first.Size.Y; y++)
        {
            int left = (first.Corner.Y + y) * size.X + first.Corner.X;
            int right = (second.Corner.Y + y) * size.X + second.Corner.X;
            if (!MemoryMarshal.AsBytes(pixels.AsSpan(left, width)).SequenceEqual(MemoryMarshal.AsBytes(pixels.AsSpan(right, width)))
                || !blending.AsSpan(left, width).SequenceEqual(blending.AsSpan(right, width))
                || (regions is not null && !regions.AsSpan(left, width).SequenceEqual(regions.AsSpan(right, width))))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>A hash of the size of <paramref name="rectangle"/> and what it holds, alike wherever <see cref="Same"/> holds.</summary>
    private static int ContentHash(Rectangle rectangle, Extent16<ImagePixels> size, RgbaPixel[] pixels, int[]? regions, bool[] blending)
    {
        var hash = new HashCode();
        hash.Add(rectangle.Size);
        int width = rectangle.Size.X;
        for (int y = 0; y < rectangle.Size.Y; y++)
        {
            int start = (rectangle.Corner.Y + y) * size.X + rectangle.Corner.X;
            hash.AddBytes(MemoryMarshal.AsBytes(pixels.AsSpan(start, width)));
            hash.AddBytes(MemoryMarshal.AsBytes(blending.AsSpan(start, width)));
            if (regions is not null)
                hash.AddBytes(MemoryMarshal.AsBytes(regions.AsSpan(start, width)));
        }
        return hash.ToHashCode();
    }

    /// <summary>Clears the pixels of <paramref name="rectangle"/> that no rectangle of <paramref name="kept"/> covers.</summary>
    private static void Clear(Rectangle rectangle, List<Rectangle> kept, Extent16<ImagePixels> size, RgbaPixel[] pixels,
        int[]? regions, bool[] blending)
    {
        // Each row's pixels the kept rectangles cover are marked once, from the rectangles that cross the row, rather than
        // every rectangle asked about every pixel.
        int left = rectangle.Corner.X, width = rectangle.Size.X;
        var covered = new bool[width];
        for (int y = rectangle.Corner.Y; y < rectangle.Corner.Y + rectangle.Size.Y; y++)
        {
            Array.Clear(covered);
            foreach (Rectangle other in kept)
            {
                if (y < other.Corner.Y || y >= other.Corner.Y + other.Size.Y)
                    continue;
                int from = Math.Max(left, other.Corner.X), to = Math.Min(left + width, other.Corner.X + other.Size.X);
                if (from < to)
                    covered.AsSpan(from - left, to - from).Fill(true);
            }

            for (int x = 0; x < width; x++)
            {
                if (covered[x])
                    continue;
                int pixel = y * size.X + left + x;
                pixels[pixel] = default;
                blending[pixel] = false;
                if (regions is not null)
                    regions[pixel] = 0;
            }
        }
    }

    /// <summary>A frame's rectangle on its sheet.</summary>
    /// <param name="Corner">The rectangle's top-left pixel.</param>
    /// <param name="Size">The rectangle's width and height.</param>
    private readonly partial record struct Rectangle(Position16<ImagePixels> Corner, Extent16<ImagePixels> Size);
}
