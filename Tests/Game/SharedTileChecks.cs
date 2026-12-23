using Engine.Content;
using Engine.Tests;
using Engine.World;
using Godot;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>Checks of the pictures of tiles that several sets of graphics draw alike, each one picture in one folder (#5553).</summary>
public sealed class SharedTileChecks
{
    /// <summary>The folder of the pictures the sets share.</summary>
    private const string Shared = "tiles/shared/";

    /// <summary>
    /// The pictures of the hot rooms' set that are drawn as a shared one and kept apart from it, since two of its rooms tell
    /// their rock by which of the two a tile shows (<see cref="RockByPictures"/>).
    /// </summary>
    private static readonly string[] KeptApart = ["tiles/heated_norfair/1023.png", "tiles/heated_norfair/128.png"];

    /// <summary>Every way round a picture may be, as it is first.</summary>
    private static readonly PictureTurn[] Turns = [.. Enumerable.Range(0, (int)PictureTurns.Every + 1).Select(flags => (PictureTurn)flags)];

    /// <summary>
    /// No two sets of graphics have a picture each of one drawing, the same to the pixel with the same part in front and the
    /// same maps beside it, whichever way round each has it, nor do two colourings of the blocks that react (#5540), nor a set and
    /// a colouring; but for the two kept apart.
    /// </summary>
    [Check]
    public void WhatSeveralSetsDrawAlikeIsOnePicture()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        PictureNames names = PictureNames.Of(ContentLibrary.ProjectFolder);
        string[] tiles = [.. names.All.Where(name => name.StartsWith("tiles/", StringComparison.Ordinal) && name.Count(letter => letter == '/') >= 2
            && name.IndexOf('.', StringComparison.Ordinal) == name.Length - ".png".Length)];
        Expect.True(tiles.Any(name => name.StartsWith(Shared, StringComparison.Ordinal)), "some pictures are shared");
        Expect.True(tiles.Any(name => name.StartsWith("tiles/blocks/", StringComparison.Ordinal)), "blocks that react have pictures");

        // One file keeps a drawing for every way round it is shown, so what two folders draw alike is among what shows one file.
        var twice = new List<string>();
        var read = new Dictionary<string, Image>(StringComparer.Ordinal);
        foreach (IGrouping<string?, string> kept in tiles.Where(name => !KeptApart.Contains(name)).GroupBy(name => names.FileOf(name)))
        {
            string[] shown = [.. kept.Order(StringComparer.Ordinal)];
            for (int one = 0; one < shown.Length; one++)
            {
                twice.AddRange(shown.Skip(one + 1).Where(other => FolderOf(other) != FolderOf(shown[one]) && Turns.Any(turn => IsDrawnAs(shown[one], other, turn)))
                    .Select(other => $"{shown[one]} {other}"));
            }
        }

        Expect.Equal("", string.Join("\n", twice));

        static string FolderOf(string name) => name[..name.LastIndexOf('/')];

        // Whether one picture turned so is the other, and each beside the one, turned the same way, what lies beside the other.
        bool IsDrawnAs(string one, string other, PictureTurn turn) => new[] { "", ".front", ".regions", ".front.regions", ".emission" }.All(beside =>
        {
            string ofOne = Beside(one, beside), ofOther = Beside(other, beside);
            return names.Has(ofOne) == names.Has(ofOther)
                && (!names.Has(ofOne) || TileTurnChecks.Alike(Read(ofOne), Read(ofOther), turn));
        });

        Image Read(string name) => read.TryGetValue(name, out Image? image) ? image : (read[name] = content.ReadPicture(name));

        static string Beside(string name, string beside) => name[..^".png".Length] + beside + ".png";
    }

    /// <summary>Every shared picture is shown by the layouts of two sets of graphics at least, and every picture of a tile that lies in a set's folder is shown by that set's layouts alone.</summary>
    [Check]
    public void ASharedPictureIsShownBySeveralSetsAndASetsOwnByItAlone()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var shownIn = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (string file in content.FilesWithin("rooms").Where(file => file.Contains("_in_", StringComparison.Ordinal)
            && file.EndsWith(".json", StringComparison.Ordinal) && !file.EndsWith(".drips.json", StringComparison.Ordinal)))
        {
            TerrainLayoutData layout = content.Data<TerrainLayoutData>($"rooms/{file}");
            foreach (string picture in layout.Tiles.Values.SelectMany(tile => (tile.Pictures ?? []).Concat(tile.Picture is { } one ? [one] : [])))
            {
                if (!shownIn.TryGetValue(picture, out HashSet<string>? sets))
                    shownIn[picture] = sets = new HashSet<string>(StringComparer.Ordinal);
                sets.Add(layout.Graphics ?? "");
            }
        }

        string[] shared = [.. PictureNames.Of(ContentLibrary.ProjectFolder).All
            .Where(name => name.StartsWith(Shared, StringComparison.Ordinal) && name.IndexOf('.', StringComparison.Ordinal) == name.Length - ".png".Length)];
        Expect.True(shared.Length > 0, "some pictures are shared");
        Expect.Equal("", string.Join(" ", shared.Where(name => !shownIn.TryGetValue(name, out HashSet<string>? sets) || sets.Count < 2)));
        Expect.Equal("", string.Join(" ", shownIn.Where(shown => shown.Key.Count(letter => letter == '/') == 2 && !shown.Key.StartsWith(Shared, StringComparison.Ordinal)
            && shown.Value.Any(set => !shown.Key.StartsWith($"tiles/{set}/", StringComparison.Ordinal))).Select(shown => shown.Key)));
    }

    /// <summary>
    /// A room's effects change the colours of its shared tiles with its set's own: the terrain is given the changes listed for
    /// its set's folder, which it shows pictures from, and shows them on all its tiles.
    /// </summary>
    [Check]
    public void ARoomWithSharedTilesIsGivenTheChangesOfItsSetsColours()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/brinstar/caterpillar.room", "ToRedFish");
        Terrain terrain = room.Terrain;
        Expect.True(terrain.ShowsPicturesIn(Shared.TrimEnd('/')), "the room shows shared tiles");
        Expect.True(terrain.ShowsPicturesIn("tiles/red_brinstar_kraid"), "the room shows tiles of its set's own");
    }
}
