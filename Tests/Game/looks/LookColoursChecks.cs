using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The colours a look is given of the game's pictures (#5311): those a picture is drawn in, the most used first, worked out
/// from the picture's file; a tile's of the picture drawn there, an enemy's of the pictures it shows.
/// </summary>
public sealed class LookColoursChecks
{
    /// <summary>
    /// The colours told for a place below her at the gunship are all those of the picture of the tile there, counted afresh from
    /// it, the most used first.
    /// </summary>
    [Check]
    public void ATilesColoursAreThoseOfThePictureDrawnThereTheMostUsedFirst()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(2);

        // The first tile drawn below her, where she stands on the gunship.
        Engine.Shared.PixelRect body = room.Player.BodyRect;
        int x = body.Left + body.Width / 2, y = body.Top + body.Height, size = room.Terrain.TileSize;
        while (room.Terrain.PictureLitAt(y / size, x / size).Length == 0)
        {
            y += size;
            Expect.True(y < room.Terrain.HeightInPixels, "a tile is drawn below her");
        }

        string picture = room.Terrain.PictureLitAt(y / size, x / size);
        IReadOnlyList<Color> colours = room.Terrain.ColoursShownAt(x, y);
        ExpectTheColoursOf(Counted(play.Session.Content.TileSurfaces(picture).Picture), colours);
    }

    /// <summary>
    /// The colours told of an enemy are those of each picture it shows, one picture after another and each colour once, and each
    /// picture's are those counted from its file, the most used first.
    /// </summary>
    [Check]
    public void AnEnemysColoursAreThoseOfThePicturesItShowsReadFromTheirFilesTheMostUsedFirst()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Run(2);
        Engine.Actors.Enemy enemy = room.Enemies.FirstOrDefault(enemy => enemy.Visuals.Any(visual => visual.ShownPicture is not null))
            ?? throw new CheckFailedException("an enemy of the room shows a picture");

        // Each picture it shows counted afresh from its file, one after another, a colour told once.
        var expected = new List<Color>();
        foreach (Engine.Actors.Components.ActorVisual visual in enemy.Visuals.Where(visual => visual.ShownPicture is not null))
        {
            Dictionary<Color, int> counts = Counted(play.Session.Content.ReadPicture(visual.Picture));
            ExpectTheColoursOf(counts, visual.ShownColours);
            expected.AddRange(visual.ShownColours.Where(colour => !expected.Contains(colour)));
        }

        IReadOnlyList<Engine.Looks.LookColour> told = Engine.Looks.LookColour.OfShown(enemy.Visuals);
        Expect.Equal(expected.Count, told.Count);
        for (int at = 0; at < told.Count; at++)
            Expect.Equal(Engine.Looks.LookColour.Of(expected[at]), told[at]);
    }

    /// <summary>
    /// With an enemy's most used colour swapped for red and its picture turned the other way round, a look sees each pixel of
    /// the picture's file where it is drawn, mirrored and in its swapped colour, and is given a picture in the same colours.
    /// </summary>
    [Check]
    public void AnEnemysPictureAsALookSeesItIsAsTheGameShowedItItsColoursChangedAndMirroredReadFromItsFile()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Run(2);
        Engine.Actors.Components.ActorVisual visual = room.Enemies.SelectMany(enemy => enemy.Visuals).FirstOrDefault(each => each.ShownPicture is not null && each.IsVisibleInTree())
            ?? throw new CheckFailedException("an enemy of the room shows a picture");

        // Its most used colour shown red, and it shown the other way round from how it was.
        Image file = play.Session.Content.ReadPicture(visual.Picture);
        Color first = visual.ShownColours[0];
        var red = new Color(1, 0, 0);
        visual.Recolour("check", [new Engine.Shared.ColourSwap(first, red)]);
        visual.Mirror(!visual.ShownMirrored);
        bool mirrored = visual.ShownMirrored;
        Engine.Looks.SeenPicture seen = Engine.Looks.SeenPicture.Of(visual, room) ?? throw new CheckFailedException("a look sees the picture");

        // Where its top left pixel is drawn, mirrored as it is.
        int width = file.GetWidth(), height = file.GetHeight();
        Vector2I offset = visual.ShownOffset;
        Vector2 place = room.ToLocal(visual.GlobalPosition);
        float left = mirrored ? -(offset.X + width) : offset.X;
        Expect.Equal(new Rect2(Mathf.Floor(place.X + left), Mathf.Floor(place.Y + offset.Y), width, height), seen.Place);

        // Each pixel drawn in its file, in its file's order, where it is drawn and in its colour as shown; and the picture a pen
        // draws it with holds the same colours.
        var pixels = (IReadOnlyList<Engine.Looks.SeenPixel>)typeof(Engine.Looks.SeenPicture).GetMethod("Pixels", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(seen, [])!;
        Engine.Content.ContentLibrary.ShownPicture shown = seen.Shown;
        var wanted = new List<Engine.Looks.SeenPixel>();
        for (int v = 0; v < height; v++)
        {
            for (int u = 0; u < width; u++)
            {
                Color colour = file.GetPixel(u, v);
                if (colour.A8 < 128)
                    continue;
                int across = mirrored ? width - 1 - u : u;
                Color drawn = colour.R8 == first.R8 && colour.G8 == first.G8 && colour.B8 == first.B8 ? red : new Color(colour.R, colour.G, colour.B);
                wanted.Add(new Engine.Looks.SeenPixel((int)seen.Place.Position.X + across, (int)seen.Place.Position.Y + v, Engine.Looks.LookColour.Of(drawn)));
                Expect.Equal(Engine.Looks.LookColour.Of(drawn), Engine.Looks.LookColour.Of(shown.Colours[v * width + across]));
            }
        }

        Expect.True(wanted.Exists(pixel => pixel.Colour == Engine.Looks.LookColour.Of(red)), "some of it is shown red");
        Expect.Equal(wanted.Count, pixels.Count);
        for (int at = 0; at < wanted.Count; at++)
            Expect.Equal(wanted[at], pixels[at]);
    }

    /// <summary>
    /// The average colour of a mod's picture of four pixels weighs each by its opacity: a half opaque one counts half, and one
    /// not drawn at all counts nothing.
    /// </summary>
    [Check]
    public void APicturesAverageColourIsThatOfItsPixelsEachCountedByHowMuchOfItIsDrawn()
    {
        // A picture of four pixels: red drawn whole, blue half drawn, green not drawn at all, and a grey blue drawn whole.
        const string path = "pictures/average_of_four.png";
        byte[] pixels = [255, 0, 0, 255, 0, 0, 255, 128, 0, 255, 0, 0, 51, 102, 153, 255];
        using var play = new ModPlaying(ModPlaying.NewGame, mods => mods.Install(folder =>
        {
            File.WriteAllText(Engine.Content.InstalledMods.PlaceIn(folder, Engine.Content.InstalledMods.ManifestFile), Engine.Content.InstalledMods.MadeManifest("average", "Average").Serialize());
            File.WriteAllBytes(Engine.Content.InstalledMods.PlaceIn(folder, path), Image.CreateFromData(4, 1, false, Image.Format.Rgba8, pixels).SavePngToBuffer());
        }));

        float half = 128 / 255f, drawn = 1 + half + 0 + 1;
        var wanted = new Color((255 + 51) / drawn / 255f, 102 / drawn / 255f, (255 * half + 153) / drawn / 255f);
        Color average = play.Session.Content.AverageColour(path) ?? throw new CheckFailedException("the picture has something drawn");
        Expect.True(Math.Abs(average.R - wanted.R) < 1e-6f && Math.Abs(average.G - wanted.G) < 1e-6f && Math.Abs(average.B - wanted.B) < 1e-6f, $"its average is {average}, not {wanted}");
    }

    /// <summary>How many of <paramref name="picture"/>'s seen pixels are of each colour.</summary>
    /// <param name="picture">The picture, left as it is; a pixel of it is seen when it is at least half opaque.</param>
    private static Dictionary<Color, int> Counted(Image picture)
    {
        Image pixels = (Image)picture.Duplicate();
        pixels.Convert(Image.Format.Rgba8);
        byte[] bytes = pixels.GetData();
        var counts = new Dictionary<Color, int>();
        for (int at = 0; at < bytes.Length; at += 4)
        {
            if (bytes[at + 3] >= 128)
            {
                Color colour = Color.Color8(bytes[at], bytes[at + 1], bytes[at + 2]);
                counts[colour] = counts.GetValueOrDefault(colour) + 1;
            }
        }

        return counts;
    }

    /// <summary>That <paramref name="colours"/> are every colour <paramref name="counts"/> has, the most used first.</summary>
    /// <param name="counts">How many pixels have each colour, from <see cref="Counted"/>.</param>
    /// <param name="colours">The colours a look is told, in the order it is told them.</param>
    private static void ExpectTheColoursOf(Dictionary<Color, int> counts, IReadOnlyList<Color> colours)
    {
        Expect.True(colours.Count > 0, "it is drawn in colours");
        Expect.Equal(counts.Count, colours.Count);
        Expect.Equal(counts.Values.Max(), counts[colours[0]]);
        for (int at = 1; at < colours.Count; at++)
            Expect.True(counts[colours[at]] <= counts[colours[at - 1]], "the most used first");
    }
}
