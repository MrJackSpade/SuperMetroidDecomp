namespace Game.Sprites;

/// <summary>A picture's pixels, four bytes each, red, green, blue and how opaque; outside it, clear.</summary>
/// <param name="width">How many pixels wide it is.</param>
/// <param name="height">How many pixels tall it is.</param>
public sealed class SheetPixels(int width, int height)
{
    /// <summary>How many pixels wide it is.</summary>
    public int Width { get; } = width;

    /// <summary>How many pixels tall it is.</summary>
    public int Height { get; } = height;

    /// <summary>Its pixels, row by row from the top, four bytes each: red, green, blue and how opaque. Clear until they are set.</summary>
    public byte[] Data { get; } = new byte[width * height * 4];

    /// <summary>A picture read from a PNG file's bytes.</summary>
    /// <param name="png">The file's bytes; any that are no PNG picture throw.</param>
    public static SheetPixels FromPng(byte[] png)
    {
        ArgumentNullException.ThrowIfNull(png);
        var image = new Godot.Image();
        Godot.Error read = image.LoadPngFromBuffer(png);
        if (read != Godot.Error.Ok)
            throw new InvalidDataException($"The file is not a PNG picture: {read}.");
        image.Convert(Godot.Image.Format.Rgba8);
        var pixels = new SheetPixels(image.GetWidth(), image.GetHeight());
        image.GetData().CopyTo(pixels.Data, 0);
        return pixels;
    }

    /// <summary>The pixel at <paramref name="x"/>, <paramref name="y"/>: clear outside the picture.</summary>
    /// <param name="x">The column, from 0 at the left.</param>
    /// <param name="y">The row, from 0 at the top.</param>
    /// <returns>Its four bytes as one number, red the lowest.</returns>
    public uint Get(int x, int y) =>
        x < 0 || y < 0 || x >= Width || y >= Height ? 0 : BitConverter.ToUInt32(Data, (y * Width + x) * 4);

    /// <summary>Sets the pixel at <paramref name="x"/>, <paramref name="y"/>; one outside the picture is not set.</summary>
    /// <param name="x">The column, from 0 at the left.</param>
    /// <param name="y">The row, from 0 at the top.</param>
    /// <param name="pixel">The pixel, as <see cref="Get"/> gives one.</param>
    public void Set(int x, int y, uint pixel)
    {
        if (x >= 0 && y >= 0 && x < Width && y < Height)
            BitConverter.TryWriteBytes(Data.AsSpan((y * Width + x) * 4), pixel);
    }

    /// <summary>The red, green, blue and opaqueness of the pixel at <paramref name="x"/>, <paramref name="y"/>.</summary>
    /// <param name="x">The column, from 0 at the left.</param>
    /// <param name="y">The row, from 0 at the top.</param>
    /// <returns>Each from 0 to 255.</returns>
    public (int R, int G, int B, int A) Colour(int x, int y)
    {
        uint pixel = Get(x, y);
        return ((int)(pixel & 0xFF), (int)((pixel >> 8) & 0xFF), (int)((pixel >> 16) & 0xFF), (int)(pixel >> 24));
    }

    /// <summary>
    /// The picture made <paramref name="scale"/> times smaller, each pixel the one at the middle of the block it stands
    /// for, as the nearest pixel is taken in shrinking it by the version of the imaging library SpriteSomething uses.
    /// </summary>
    /// <param name="scale">How many pixels each way one pixel of the result stands for.</param>
    public SheetPixels Shrunk(int scale)
    {
        var shrunk = new SheetPixels(Width / scale, Height / scale);
        for (int y = 0; y < shrunk.Height; y++)
        {
            for (int x = 0; x < shrunk.Width; x++)
                shrunk.Set(x, y, Get(x * scale + scale / 2, y * scale + scale / 2));
        }

        return shrunk;
    }
}
