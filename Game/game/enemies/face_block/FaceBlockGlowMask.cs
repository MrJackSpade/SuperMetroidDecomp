using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The mask of what of a face block's picture its glow recolours, which its light is shaped by: the face block shows
/// it; how it is worked out, pixel by pixel, is here.
/// </summary>
internal static class FaceBlockGlowMask
{
    /// <summary>For each picture, the mask of what of it the glow recolours, made once.</summary>
    private static readonly PerPicture<ImageTexture> GlowMasks = new();

    /// <summary>
    /// The mask of what of <paramref name="picture"/> the glow recolours: its own pixels whose colour some level of the
    /// glow changes, in the region the change names (as the picture's map of regions numbers it) or anywhere for one
    /// that names none; clear elsewhere. Made once a picture.
    /// </summary>
    /// <param name="picture">The picture shown, with its colours and, where it has one, its map of regions; one without colours is an error.</param>
    /// <param name="swapsOf">Gives the colour swaps of every level of the glow, as they fall on the picture; asked only when the mask is made.</param>
    /// <returns>The mask, as large as the picture.</returns>
    /// <exception cref="InvalidOperationException">The picture has no colours of its own.</exception>
    public static ImageTexture Of(Texture2D picture, Func<ColourSwap[]> swapsOf)
    {
        if (GlowMasks.TryGetValue(picture, out ImageTexture? made))
            return made;
        if (picture is not CanvasTexture { DiffuseTexture: { } diffuse } canvas)
            throw new InvalidOperationException($"The face block's picture has no colours of its own to find its glow in.");
        Image image = ContentLibrary.PixelsOf(diffuse);
        image.Convert(Image.Format.Rgba8);
        Image? regions = canvas.SpecularTexture is { } specular ? ContentLibrary.PixelsOf(specular) : null;
        regions?.Convert(Image.Format.Rgba8);
        ColourSwap[] swaps = swapsOf();
        int width = image.GetWidth(), height = image.GetHeight();
        Image mask = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        var glowing = new List<(int X, int Y, Color Colour)>();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color shown = image.GetPixel(x, y);
                if (shown.A <= 0)
                    continue;
                int region = regions is null ? 0 : (int)Math.Round((1 - regions.GetPixel(x, y).R) * 255);
                if (swaps.Any(swap => (swap.Region == ColourSwap.Everywhere || swap.Region == region)
                    && Math.Abs(swap.From.R8 - shown.R8) + Math.Abs(swap.From.G8 - shown.G8) + Math.Abs(swap.From.B8 - shown.B8) == 0))
                    glowing.Add((x, y, shown));
            }
        }

        // How strongly each glows, white, its colour given by the glow's level as it shines (its picture's own colours
        // are those the glow recolours, not the red it shows): as bright as it is against the brightest of them,
        // squared, as a space pirate's eye does, its darker pixels dimmer, so it keeps its shading.
        float brightest = glowing.Count == 0 ? 0 : glowing.Max(each => each.Colour.Luminance);
        foreach ((int x, int y, Color colour) in glowing)
        {
            float by = brightest > 0 ? MathF.Pow(colour.Luminance / brightest, 2) : 0;
            mask.SetPixel(x, y, new Color(by, by, by, colour.A));
        }

        return GlowMasks[picture] = ImageTexture.CreateFromImage(mask);
    }
}
