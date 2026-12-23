using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus in colour for the equipment page (#4805), which no stock page shows: one picture, of the wireframes' size, with
/// Samus as the ending's reward shows her standing in all her armour as her gesture begins, in the ending's own colours,
/// and the white lines and dots that point from her to her equipment over her, which are the same in every wireframe (#5560).
/// A mod that shows it in the wireframe's place, as Super Metroid Redux's Coloured Samus does, colours it as her suit
/// with her colours file.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>How far, in pixels, Samus in colour lies in from the left and bottom edges of the wireframe's picture, as the wireframe does.</summary>
    private const int SuitedSamusMargin = 4;

    /// <summary>Whether <paramref name="path"/> is the picture of Samus at rest in all her armour in the ending, which the pause screen draws her in colour from.</summary>
    /// <param name="path">A path in the tree, of any picture.</param>
    private static bool IsArmouredSamusAtRest(string path) => path == ArmouredSamusAtRest;

    /// <summary>
    /// Writes Samus in colour for the wireframe whose picture is <paramref name="wireframePicture"/>, at its size: Samus at
    /// rest in all her armour in the ending, placed <see cref="SuitedSamusMargin"/> pixels in from its left and bottom edges,
    /// and over her every pure white pixel of the wireframe, the lines and dots that point to her equipment. It is one
    /// picture for all the wireframes, each of which is held to it (<see cref="SharedPicture"/>).
    /// </summary>
    /// <param name="wireframePicture">The path of its picture, already written and kept for reading back.</param>
    /// <param name="folder">The folder of the tree the picture goes in.</param>
    /// <exception cref="InvalidOperationException">The ending, whose picture of her it reads back, is not written yet.</exception>
    /// <exception cref="InvalidDataException">Samus does not fit in the wireframe's picture, or its lines are not the other wireframes'.</exception>
    private void WriteSamusInColour(string wireframePicture, string folder)
    {
        RgbaPixel[] lines = _tree.ReadPicture(wireframePicture, out Extent16<ImagePixels> size);
        RgbaPixel[] samus = _tree.ReadPicture(ArmouredSamusAtRest, out Extent16<ImagePixels> samusSize);
        int top = size.Y - SuitedSamusMargin - samusSize.Y;
        if (top < 0 || SuitedSamusMargin + samusSize.X > size.X)
            throw new InvalidDataException($"Samus in her armour ({ArmouredSamusAtRest}) does not fit in the wireframe's picture {wireframePicture}.");
        var pixels = new RgbaPixel[size.X * size.Y];
        for (int y = 0; y < samusSize.Y; y++)
            samus.AsSpan(y * samusSize.X, samusSize.X).CopyTo(pixels.AsSpan((top + y) * size.X + SuitedSamusMargin, samusSize.X));

        for (int i = 0; i < pixels.Length; i++)
        {
            if (lines[i] is { A: > 0, R: 255, G: 255, B: 255 })
                pixels[i] = lines[i];
        }

        SharedPicture(
            $"{folder}/pause_equipment_samus.png", pixels, size.X, size.Y,
            PictureSource.Made("Samus in colour for the equipment page: the ending's Samus at rest in all her armour, with the wireframe's pointing lines over her"));
    }
}
