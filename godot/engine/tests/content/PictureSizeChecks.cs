using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>Checks of the size a library draws a picture at: its name's, whatever size its file is (#4759).</summary>
public sealed class PictureSizeChecks
{
    /// <summary>The picture as extracted: three by two pixels.</summary>
    private const int Width = 3, Height = 2;

    /// <summary>A picture of <paramref name="width"/> by <paramref name="height"/>, every pixel <paramref name="colour"/>.</summary>
    private static byte[] Picture(int width, int height, Color colour)
    {
        Image picture = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        picture.Fill(colour);
        return picture.SavePngToBuffer();
    }

    /// <summary>
    /// A picture redrawn in place at twice the resolution, its file overwritten in the assets folder as a player edits it,
    /// is drawn at the size its name gives, its file's every pixel kept for drawing.
    /// </summary>
    [Check]
    public void APictureRedrawnLargerIsDrawnAtItsNamesSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/edited.png", Picture(Width, Height, Colors.Red));
        System.IO.File.WriteAllBytes(assets.FileOf("pictures/edited.png"), Picture(Width * 2, Height * 2, Colors.Blue));
        Texture2D texture = assets.Library.LoadTexture("pictures/edited.png");
        Expect.Equal(new Vector2(Width, Height), texture.GetSize());
        Image drawn = assets.Library.LoadPicture("pictures/edited.png").GetImage();
        Expect.Equal(new Vector2I(Width * 2, Height * 2), drawn.GetSize());
        Expect.Equal(Colors.Blue, drawn.GetPixel(0, 0));
    }

    /// <summary>
    /// A picture redrawn at four times the resolution is read by code that reads its pixels a game pixel to a pixel:
    /// a tile's picture packed into the tiles' atlas (it refused one and the game closed at the first door, #4812), a
    /// picture read as an image, and a loaded picture's pixels. Each game pixel reads as the file's pixel at its place.
    /// </summary>
    [Check]
    public void APictureRedrawnLargerIsReadAtItsNamesSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/edited.png", Picture(Width, Height, Colors.Red));
        Image larger = Image.CreateEmpty(Width * 4, Height * 4, false, Image.Format.Rgba8);
        larger.Fill(Colors.Blue);
        larger.FillRect(new Rect2I(Width * 4 - 4, 0, 4, 4), Colors.Green);
        System.IO.File.WriteAllBytes(assets.FileOf("pictures/edited.png"), larger.SavePngToBuffer());

        foreach (Image read in (Image[])[
            assets.Library.TileSurfaces("pictures/edited.png").Picture,
            assets.Library.ReadPicture("pictures/edited.png"),
            ContentLibrary.PixelsOf(assets.Library.LoadTexture("pictures/edited.png")),
        ])
        {
            Expect.Equal(new Vector2I(Width, Height), read.GetSize());
            Expect.Equal(Colors.Blue, read.GetPixel(0, 0));
            Expect.Equal(Colors.Green, read.GetPixel(Width - 1, 0));
            Expect.Equal(Colors.Blue, read.GetPixel(Width - 1, 1));
        }
    }

    /// <summary>A picture whose file is the size its name gives is drawn at that size, as extracted.</summary>
    [Check]
    public void APictureAsExtractedIsDrawnAtItsOwnSize()
    {
        using TempAssets assets = new TempAssets().WithBytes("pictures/extracted.png", Picture(Width, Height, Colors.Red));
        Expect.Equal(new Vector2(Width, Height), assets.Library.LoadTexture("pictures/extracted.png").GetSize());
        Expect.Equal(new Vector2I(Width, Height), assets.Library.LoadPicture("pictures/extracted.png").GetImage().GetSize());
    }
}
