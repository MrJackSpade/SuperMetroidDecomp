using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The colours read of the flare's picture.
/// </content>
public sealed partial class FlareInDepth
{
    /// <summary>A picture's colours: its most coloured, its brightest that is not white, and each opaque pixel with its place from the picture's middle.</summary>
    /// <param name="Beam">Its most coloured pixel's colour.</param>
    /// <param name="Light">Its brightest coloured pixel's colour; the same as the first where none is coloured.</param>
    /// <param name="Pixels">Its opaque pixels: each one's middle from the picture's middle, in pixels, its colour, and the region of the picture it lies in.</param>
    private sealed record Colours(Color Beam, Color Light, (Vector2 At, Color Colour, int Region)[] Pixels);

    /// <summary>The colours of each picture asked about so far.</summary>
    private static readonly PerPicture<Colours> Known = new();

    /// <summary>A picture's colours and opaque pixels, worked out once.</summary>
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
        int width = image.GetWidth(), height = image.GetHeight();
        byte[] data = image.GetData();

        // A region is its map's red counted down from 255; a picture without a map is of the first alone.
        byte[]? regions = null;
        if (picture is CanvasTexture { SpecularTexture: { } map })
        {
            Image regionImage = ContentLibrary.PixelsOf(map);
            regionImage.Convert(Image.Format.Rgba8);
            regions = regionImage.GetData();
        }

        var pixels = new List<(Vector2, Color, int)>();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 4;
                if (data[i + 3] >= 128)
                    pixels.Add((new Vector2(x + 0.5f - width / 2f, y + 0.5f - height / 2f), Color.Color8(data[i], data[i + 1], data[i + 2]), regions is null ? 0 : 255 - regions[i]));
            }
        }

        if (pixels.Count == 0)
            throw new InvalidOperationException("A flare picture shows nothing to build from.");
        Color beam = pixels.MaxBy(p => p.Item2.S * p.Item2.V).Item2;
        // Its light colour is its brightest coloured pixel; a picture with none coloured (the last sparks, near white)
        // has its most coloured as its light too.
        var coloured = pixels.Where(p => p.Item2.S > 0.15f).ToList();
        Color light = coloured.Count > 0 ? coloured.MaxBy(p => p.Item2.V).Item2 : beam;
        return Known[picture] = new Colours(beam, light, [.. pixels]);
    }
}
