using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Looks;

/// <summary>What a look is told of the room it is in (<see cref="SeenRoom"/>).</summary>
public sealed class SeenRoomChecks
{
    /// <summary>
    /// For every pixel of the view, the colour a look is told is the one in the picture of the tile there, or none where the tile
    /// has no picture or its pixel is less than half opaque; outside the room it is told none.
    /// </summary>
    [Check]
    public void ALookSeesTheColourOfEachPixelOfTheRoomsTilesAsTheirPicturesAreKept()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);
        Terrain terrain = room.Terrain;
        var drawn = LookReading.Read<string[][]>(terrain, "_drawnPicture");
        var seen = new SeenRoom(room);
        System.Reflection.MethodInfo colourAt = typeof(SeenRoom).GetMethod("ColourAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        PixelRect view = play.Session.Shown.RectOf(play.Session.Camera);
        int size = terrain.TileSize, coloured = 0, clear = 0;
        for (int y = view.Top; y < view.Bottom; y++)
        {
            for (int x = view.Left; x < view.Right; x++)
            {
                string picture = drawn[y / size][x / size];
                Color? wanted = null;
                if (picture.Length > 0)
                {
                    Color pixel = play.Session.Content.TileSurfaces(picture).Picture.GetPixel(x % size, y % size);
                    if (pixel.A8 >= 128)
                        wanted = new Color(pixel.R, pixel.G, pixel.B);
                }

                var told = (LookColour?)colourAt.Invoke(seen, [(double)x, (double)y]);
                Color? got = told is null ? null : new Color((float)told.Red, (float)told.Green, (float)told.Blue);
                if (got != wanted)
                    throw new CheckFailedException($"at {x}, {y} a look sees {got}, and the tile's picture is {wanted}");
                if (wanted is null)
                    clear++;
                else
                    coloured++;
            }
        }

        Expect.True(coloured > 0 && clear > 0, "the view holds pixels of tiles and pixels with none");
        Expect.True(colourAt.Invoke(seen, [-1.0, 0.0]) is null, "none outside the room");
    }
}
