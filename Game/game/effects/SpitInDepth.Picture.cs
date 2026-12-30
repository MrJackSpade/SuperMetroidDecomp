using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// What is read of a spit's picture: its colours, how far it reaches and where its sparks lie.
/// </content>
public sealed partial class SpitInDepth
{
    /// <summary>A picture's colours: its brightest, its most coloured, and its darkest.</summary>
    /// <param name="Hot">Its brightest pixel's colour.</param>
    /// <param name="Mid">Its most coloured pixel's colour, which its light has too.</param>
    /// <param name="Deep">Its darkest pixel's colour.</param>
    private sealed record Colours(Color Hot, Color Mid, Color Deep);

    /// <summary>The colours of each picture asked about so far.</summary>
    private static readonly PerPicture<Colours> Known = new();

    /// <summary>For each picture, how far across and down its drawn pixels reach, found once.</summary>
    private static readonly PerPicture<Vector2> Extents = new();

    /// <summary>For each picture, where its drawn pixels lie from its middle, found once: a cannon's gathering sparks.</summary>
    private static readonly PerPicture<Vector2[]> Sparks = new();

    /// <summary>How far across and down a picture's drawn pixels reach.</summary>
    /// <param name="picture">The picture, which must have a pixel drawn.</param>
    /// <returns>The width and height of what is drawn, in pixels.</returns>
    private static Vector2 ExtentOf(Texture2D picture)
    {
        if (Extents.TryGetValue(picture, out Vector2 known))
            return known;
        Vector2[] drawn = DrawnOf(picture);
        if (drawn.Length == 0)
            throw new InvalidOperationException("A spit's picture shows nothing to take its size from.");
        float left = drawn.Min(at => at.X), right = drawn.Max(at => at.X), top = drawn.Min(at => at.Y), bottom = drawn.Max(at => at.Y);
        return Extents[picture] = new Vector2(right - left + 1, bottom - top + 1);
    }

    /// <summary>Where a picture's drawn pixels lie from its middle: a cannon's sparks.</summary>
    /// <param name="picture">The picture of the sparks gathering.</param>
    /// <returns>Each one's place, in pixels, down the picture positive.</returns>
    private static IReadOnlyList<Vector2> SparksOf(Texture2D picture)
    {
        if (!Sparks.TryGetValue(picture, out Vector2[]? known))
            Sparks[picture] = known = DrawnOf(picture);
        return known;
    }

    /// <summary>Each drawn pixel of a picture, its middle, from the picture's middle.</summary>
    /// <param name="picture">The picture, read afresh each time.</param>
    private static Vector2[] DrawnOf(Texture2D picture)
    {
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] data = image.GetData();
        int width = image.GetWidth(), height = image.GetHeight();
        var drawn = new List<Vector2>();
        for (int i = 0; i < data.Length; i += 4)
        {
            if (data[i + 3] >= 128)
                drawn.Add(new Vector2((i / 4) % width + 0.5f - width / 2f, (i / 4) / width + 0.5f - height / 2f));
        }

        return [.. drawn];
    }

    /// <summary>A picture's colours, worked out once.</summary>
    /// <param name="picture">The picture, which must have an opaque pixel.</param>
    private static Colours ColoursOf(Texture2D picture)
    {
        if (Known.TryGetValue(picture, out Colours? known))
            return known;
        Texture2D own = picture is CanvasTexture { DiffuseTexture: { } diffuse } ? diffuse : picture;
        Image image = ContentLibrary.PixelsOf(own);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] data = image.GetData();
        var pixels = new List<Color>();
        for (int i = 0; i < data.Length; i += 4)
        {
            if (data[i + 3] >= 128)
                pixels.Add(Color.Color8(data[i], data[i + 1], data[i + 2]));
        }

        if (pixels.Count == 0)
            throw new InvalidOperationException("A spit's picture shows nothing to take its colours from.");
        // Brightest and darkest by all their light together: by value alone a full blue ties with near white.
        return Known[picture] = new Colours(pixels.MaxBy(c => c.R + c.G + c.B), pixels.MaxBy(c => c.S * c.V), pixels.MinBy(c => c.R + c.G + c.B));
    }
}
