using Engine.Content;
using Engine.Tests;
using Godot;
using Rebirth.Values;

using TileData = Rebirth.Values.TileData;

namespace Game.Tests;

/// <summary>
/// Checks of the pictures of the rooms' tiles, each stored under one name whichever ways the rooms turn it, the layout's
/// tile saying how (#5554).
/// </summary>
public sealed class TileTurnChecks
{
    /// <summary>The layouts of the assets, each by its file.</summary>
    /// <param name="content">The library they are read from.</param>
    private static IEnumerable<string> Layouts(ContentLibrary content) => content.FilesWithin("rooms")
        .Where(file => file.Contains("_in_", StringComparison.Ordinal) && file.EndsWith(".json", StringComparison.Ordinal) && !file.EndsWith(".drips.json", StringComparison.Ordinal))
        .Select(file => $"rooms/{file}");

    /// <summary>
    /// No picture of the tiles is named for a way it is turned, a block's number with "_h" or "_v" after it, and every tile
    /// of every layout names pictures the assets hold, turned left for right, top for bottom or both where it says a turn. Only a
    /// picture several sets of graphics share is turned around too, where one set draws it lying and another upright (#5553).
    /// </summary>
    [Check]
    public void ATilesPictureHasOneNameAndItsLayoutSaysHowItIsTurned()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        PictureNames names = PictureNames.Of(ContentLibrary.ProjectFolder);
        Expect.Equal("", string.Join(" ", names.All.Where(name => System.Text.RegularExpressions.Regex.IsMatch(name, "^tiles/[^/]+/[0-9]+(_h|_v)[._]"))));

        var wrong = new List<string>();
        int turned = 0, around = 0;
        foreach (string file in Layouts(content))
        {
            foreach ((string letter, TileData tile) in content.Data<TerrainLayoutData>(file).Tiles)
            {
                foreach (string picture in (tile.Pictures ?? []).Concat(tile.Picture is { } one ? [one] : []))
                {
                    if (!names.Has(picture) || picture.StartsWith(PictureNames.LaidFolder, StringComparison.Ordinal))
                        wrong.Add($"{file} {letter} shows {picture}, which is no picture of the assets");
                }

                turned += tile.Turn is null ? 0 : 1;
                bool shared = tile.Picture?.StartsWith("tiles/shared/", StringComparison.Ordinal) == true;
                if (tile.Turn is not (null or 1 or 2 or 3) && !(shared && tile.Turn is >= 4 and <= 7))
                    wrong.Add($"{file} {letter} is turned {tile.Turn}");
                around += tile.Turn is >= 4 ? 1 : 0;
            }
        }

        Expect.Equal("", string.Join("\n", wrong));
        Expect.True(turned > 0, "some tiles are turned");
        Expect.True(around > 0, "some shared tiles are turned around");
    }

    /// <summary>
    /// The spikes that move have three pictures for each way they are drawn, upright and lying, in each set of graphics that
    /// shows them in colours of its own, and once for the sets that draw them alike (#5545, #5553): a way they point is the
    /// tile's turn, the fourth step shows the second picture again, and spikes at rest show the first.
    /// </summary>
    [Check]
    public void MovingSpikesHaveThreePicturesInEachSet()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        string[] drawnAs = ["/86_vertical_spikes_idle_", "/156_horizontal_spikes_idle_", "/spikes_blue_upright_", "/spikes_pink_upright_", "/spikes_pink_lying_"];
        string[] spikes = [.. PictureNames.Of(ContentLibrary.ProjectFolder).All.Where(name => name.StartsWith("tiles/", StringComparison.Ordinal)
            && name.IndexOf('.', StringComparison.Ordinal) == name.Length - ".png".Length && System.Text.RegularExpressions.Regex.IsMatch(name, "/(86|156|spikes)_"))];
        Expect.True(spikes.Length > 0, "there are spikes that move");
        foreach (IGrouping<string, string> drawn in spikes.GroupBy(name => name[..^"0.png".Length]))
        {
            Expect.True(drawnAs.Any(way => drawn.Key.EndsWith(way, StringComparison.Ordinal)), $"{drawn.Key} are spikes named as they are drawn");
            Expect.Equal("0 1 2", string.Join(" ", drawn.Select(name => name[^"0.png".Length]).Order()));
        }

        int moving = 0;
        foreach (TileData tile in Layouts(content).SelectMany(file => content.Data<TerrainLayoutData>(file).Tiles.Values))
        {
            if (tile.Pictures is not { } steps || !steps.Any(step => drawnAs.Any(way => step.Contains(way, StringComparison.Ordinal))))
                continue;
            Expect.Equal("0 1 2 1", string.Join(" ", steps.Select(step => step[^"0.png".Length])));
            moving++;
        }

        Expect.True(moving > 0, "spikes move in some room");
    }

    /// <summary>
    /// The Wrecked Ship's conveyor belt is four pictures (#5598): running right its tiles step through them in order and
    /// running left from the last to the first, on a ceiling they are turned top for bottom, and standing still, in the
    /// entrance while the ship has no power, they show the first.
    /// </summary>
    [Check]
    public void TheConveyorBeltIsFourPictures()
    {
        const string Belt = "tiles/wrecked_ship_power_on/269_";
        ContentLibrary content = ContentLibrary.ForProject();
        string[] four = [.. Enumerable.Range(0, 4).Select(step => $"{Belt}wrecked_ship_treadmill_idle_{step}.png")];
        Expect.Equal(string.Join(" ", four), string.Join(" ", PictureNames.Of(ContentLibrary.ProjectFolder).All
            .Where(name => name.StartsWith(Belt, StringComparison.Ordinal) && name.IndexOf('.', StringComparison.Ordinal) == name.Length - ".png".Length).Order(StringComparer.Ordinal)));

        TerrainLayoutData entrance = content.Data<TerrainLayoutData>("rooms/wrecked_ship/wrecked_ship_entrance_in_wrecked_ship_power_on.json");
        Expect.Equal($"{four[0]} , {four[0]} 2", Shown(entrance.Rows));
        Expect.Equal($"{string.Join(" ", four)} , {string.Join(" ", four)} 2", Shown(entrance.Patches!["treadmill_rightwards"].Rows));
        Expect.Equal($"{string.Join(" ", Enumerable.Reverse(four))} , {string.Join(" ", Enumerable.Reverse(four))} 2", Shown(entrance.Patches["treadmill_leftwards"].Rows));

        // What the belt's tiles among some rows show, each different tile once: its pictures, and its turn where it has one.
        string Shown(IEnumerable<string> rows) => string.Join(", ", rows.SelectMany(row => row).Distinct().Select(letter => entrance.Tiles[letter.ToString()])
            .Where(tile => (tile.Pictures ?? []).Append(tile.Picture ?? "").Any(picture => picture.StartsWith(Belt, StringComparison.Ordinal)))
            .Select(tile => $"{string.Join(" ", tile.Pictures ?? [tile.Picture!])} {tile.Turn}").Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// What a turned tile shows, its part in front and that part's and its own map of regions are its picture's, turned as the
    /// tile says: every turned tile of a hot room, whose set of graphics tells regions apart.
    /// </summary>
    [Check]
    public void ATurnedTileShowsItsPictureItsFrontAndItsMapsTurned()
    {
        const string Layout = "rooms/norfair/red_kihunter_shaft_in_heated_norfair.json";
        ContentLibrary content = ContentLibrary.ForProject();
        int pictures = 0, fronts = 0, regions = 0;
        foreach (TileData tile in content.Data<TerrainLayoutData>(Layout).Tiles.Values.Where(tile => tile is { Turn: not null, Picture: not null }))
        {
            var turn = (PictureTurn)tile.Turn!.Value;
            string plain = tile.Picture!, shown = PictureNames.Turned(plain, turn);
            Expect.True(TurnedAlike(plain, shown), $"{shown} is {plain} turned");
            pictures++;
            string? front = content.FrontOf(plain);
            Expect.Equal(front is null, content.FrontOf(shown) is null, $"whether {shown} has a part in front");
            if (front is not null)
            {
                Expect.True(TurnedAlike(front, content.FrontOf(shown)!), $"the part of {shown} in front is that of {plain} turned");
                fronts++;
            }

            Image? map = content.TileSurfaces(plain).Regions, own = content.TileSurfaces(shown).Regions;
            Expect.Equal(map is null, own is null, $"whether {shown} has a map of regions");
            if (map is not null)
            {
                Expect.True(Alike(map, own!, turn), $"the regions of {shown} are those of {plain} turned");
                regions++;
            }

            bool TurnedAlike(string one, string other) => Alike(content.ReadPicture(one), content.ReadPicture(other), turn);
        }

        Expect.True(pictures > 0 && fronts > 0 && regions > 0, $"{pictures} turned tiles, {fronts} parts in front and {regions} maps of regions are held");
    }

    /// <summary>
    /// The extractor's spelling of a turned picture's name is the game's (<see cref="PictureNames.Turned"/>): each such name a
    /// drips file gives is a picture, and is what the game calls the picture it is laid from, turned as it is.
    /// </summary>
    [Check]
    public void ATurnedPictureIsNamedInTheDripsAsTheGameNamesIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        PictureNames names = PictureNames.Of(ContentLibrary.ProjectFolder);
        int turned = 0;
        foreach (string file in content.FilesWithin("rooms").Where(file => file.EndsWith(".drips.json", StringComparison.Ordinal)))
        {
            foreach (DripBlockData block in content.Data<DripsData>($"rooms/{file}").Blocks)
            {
                Expect.True(content.Has(block.Picture), $"{file} shows {block.Picture}, a picture");
                if (!block.Picture.StartsWith(PictureNames.LaidFolder, StringComparison.Ordinal))
                    continue;
                PicturePart piece = names.LaidFrom(block.Picture)!.Value.Pieces.Single();
                Expect.Equal(PictureNames.Turned(piece.Picture, piece.Turn), block.Picture);
                turned++;
            }
        }

        Expect.True(turned > 0, "a drip block is turned");
    }

    /// <summary>Whether <paramref name="other"/> is <paramref name="one"/> turned by <paramref name="turn"/>, to every pixel.</summary>
    /// <param name="one">The picture as it is stored under its name, which is left as it is.</param>
    /// <param name="other">The picture held to it.</param>
    /// <param name="turn">The turn.</param>
    internal static bool Alike(Image one, Image other, PictureTurn turn)
    {
        var wanted = (Image)one.Duplicate();
        PictureTurns.Turn(wanted, turn);
        return wanted.GetSize() == other.GetSize() && wanted.GetFormat() == other.GetFormat() && wanted.GetData().AsSpan().SequenceEqual(other.GetData());
    }
}
