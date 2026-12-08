using Engine.Shared;
using Engine.Tests.Content;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>
/// Which of a terrain's tiles the light on its wall leaves out (#4737): those whose light no one can see, the part in
/// front of the tile's picture covering the whole of it. Checks run headless, where nothing is drawn, so they ask the
/// terrain what the light's drawing asks it (<see cref="Terrain.LightSeenAt"/>).
/// </summary>
public sealed class WallLightChecks
{
    private const int Size = 16;
    private static readonly Color Rock = new(0.5f, 0.25f, 0.125f);
    private static readonly Color Clear = new(0, 0, 0, 0);

    /// <summary>A tile's picture or part in front: <paramref name="colour"/> all over, but for the pixels given.</summary>
    private static byte[] Picture(Color colour, params (int X, int Y, Color Colour)[] but)
    {
        Image image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        image.Fill(colour);
        foreach ((int x, int y, Color pixel) in but)
            image.SetPixel(x, y, pixel);
        return image.SavePngToBuffer();
    }

    /// <summary>
    /// A room one row high, each tile a solid one of the wall, with a patch that shows the first as the second:
    /// <c>C</c> a picture its part in front covers whole; <c>H</c> one whose part in front has one clear pixel over an
    /// opaque pixel of the picture; <c>S</c> one with a clear pixel its part in front leaves clear too; <c>A</c> one whose
    /// part in front is all but opaque at one pixel; <c>N</c> one with no part in front.
    /// </summary>
    private static (TempAssets Assets, Terrain Terrain) Room()
    {
        var assets = new TempAssets()
            .With("pictures/region_maps.json", """{ "maps": {} }""")
            .WithBytes("tiles/covered.png", Picture(Rock))
            .WithBytes("tiles/covered.front.png", Picture(Rock))
            .WithBytes("tiles/holed.png", Picture(Rock))
            .WithBytes("tiles/holed.front.png", Picture(Rock, (5, 9, Clear)))
            .WithBytes("tiles/shaped.png", Picture(Rock, (5, 9, Clear)))
            .WithBytes("tiles/shaped.front.png", Picture(Rock, (5, 9, Clear)))
            .WithBytes("tiles/almost.png", Picture(Rock))
            .WithBytes("tiles/almost.front.png", Picture(Rock, (5, 9, new Color(Rock, 254 / 255f))))
            .WithBytes("tiles/none.png", Picture(Rock))
            .With("room.json", """
                {
                  "tile_size": 16,
                  "tiles": {
                    "C": { "kind": "solid", "picture": "tiles/covered.png" },
                    "H": { "kind": "solid", "picture": "tiles/holed.png" },
                    "S": { "kind": "solid", "picture": "tiles/shaped.png" },
                    "A": { "kind": "solid", "picture": "tiles/almost.png" },
                    "N": { "kind": "solid", "picture": "tiles/none.png" }
                  },
                  "rows": ["CHSAN"],
                  "patches": { "holed": { "column": 0, "row": 0, "rows": ["H"] } }
                }
                """);
        var terrain = new Terrain { LayoutFile = "room.json" };
        terrain.Load(assets.Library);
        return (assets, terrain);
    }

    [Check]
    public void ATileWhosePartInFrontCoversItIsLeftOutAndOneClearPixelOverAnOpaqueOneKeepsItIn()
    {
        (TempAssets assets, Terrain terrain) = Room();
        using (assets)
        {
            Expect.False(terrain.LightSeenAt(0, 0), "a tile whose part in front covers it whole is lit");
            Expect.True(terrain.LightSeenAt(0, 1), "a tile whose part in front is clear over one of its pixels is left out");
            Expect.False(terrain.LightSeenAt(0, 2), "a tile whose part in front covers every pixel of it that is not clear is lit");
            Expect.True(terrain.LightSeenAt(0, 3), "a tile whose part in front is not opaque over one of its pixels is left out");
            Expect.True(terrain.LightSeenAt(0, 4), "a tile with no part in front is left out");
            terrain.Free();
        }
    }

    [Check]
    public void ATileThatChangesIsJudgedByThePictureItThenShows()
    {
        (TempAssets assets, Terrain terrain) = Room();
        using (assets)
        {
            var drawnAgain = new List<IReadOnlyCollection<Vector2I>?>();
            terrain.PiecesChanged += drawnAgain.Add;
            terrain.ApplyPatch("holed");
            Expect.True(terrain.LightSeenAt(0, 0), "a tile shown as a picture its part in front does not cover is left out");
            Expect.Equal(1, drawnAgain.Count);
            Expect.True(drawnAgain[0] is { } pieces && pieces.Contains(Vector2I.Zero), "the piece the tile lies in is not drawn again");
            terrain.RevertPatch("holed");
            Expect.False(terrain.LightSeenAt(0, 0), "a tile shown again as a picture its part in front covers is lit");
            Expect.Equal(2, drawnAgain.Count);
            terrain.Free();
        }
    }

    [Check]
    public void WhileAColourOfTheTilesIsShownSeeThroughEveryTilesLightIsSeenAndEveryPieceIsDrawnAgain()
    {
        (TempAssets assets, Terrain terrain) = Room();
        using (assets)
        {
            var drawnAgain = new List<IReadOnlyCollection<Vector2I>?>();
            terrain.PiecesChanged += drawnAgain.Add;

            // A colour shown as another, opaque, shows nothing of what lies under the part in front.
            terrain.Recolour("flash", [new ColourSwap(Rock, new Color(1, 1, 1))]);
            Expect.False(terrain.LightSeenAt(0, 0), "a colour shown opaque lights a tile its part in front covers");
            Expect.Equal(0, drawnAgain.Count);

            terrain.Recolour("fade", [new ColourSwap(Rock, new Color(Rock, 0.5f))]);
            Expect.True(terrain.LightSeenAt(0, 0), "a tile whose part in front is shown see-through is left out");
            Expect.Equal(1, drawnAgain.Count);
            Expect.True(drawnAgain[0] is null, "not every piece is drawn again as a colour is first shown see-through");

            terrain.Recolour("fade", []);
            Expect.False(terrain.LightSeenAt(0, 0), "a tile whose part in front is opaque again is lit");
            Expect.Equal(2, drawnAgain.Count);
            Expect.True(drawnAgain[1] is null, "not every piece is drawn again as the last see-through colour is taken back");
            terrain.Free();
        }
    }

    [Check]
    public void APartInFrontOfAnotherSizeThanItsPictureIsRefused()
    {
        Image small = Image.CreateEmpty(8, 8, false, Image.Format.Rgba8);
        small.Fill(Rock);
        using var assets = new TempAssets()
            .With("pictures/region_maps.json", """{ "maps": {} }""")
            .WithBytes("tiles/odd.png", Picture(Rock))
            .WithBytes("tiles/odd.front.png", small.SavePngToBuffer());
        Expect.Throws<Engine.Content.ContentException>(() => assets.Library.FrontCoversWhole("tiles/odd.png"));
    }
}
