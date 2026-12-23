using Engine.Content;
using Engine.Tests;
using Engine.World;
using Godot;
using Rebirth.Values;

using TileData = Rebirth.Values.TileData;

namespace Game.Tests;

/// <summary>Checks of the shot blocks of several tiles, each one stone with one picture in each colouring (#5541, #5540).</summary>
public sealed class LargeShotBlockChecks
{
    /// <summary>
    /// Each block type of a stone names one picture as large as the block, the same whether or not the block comes back,
    /// and no block type names a picture for each tile of one intact.
    /// </summary>
    [Check]
    public void AStoneNamesOnePictureAsLargeAsItself()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach (string file in content.FilesWithin("blocks"))
            Expect.True(content.Data<BlockTypeData>($"blocks/{file}").Pictures?.IntactParts is null, $"{file} names no picture for each of its tiles");

        foreach ((int across, int down) in new[] { (2, 1), (1, 2), (2, 2) })
        {
            foreach (string kind in new[] { "permanent", "respawning" })
            {
                BlockPicturesData pictures = content.Data<BlockTypeData>($"blocks/shot_block_{kind}_break{across}x{down}.json").Pictures!;
                BlockWholePictureData whole = pictures.IntactWhole!;
                Expect.Equal($"tiles/blocks/{{colouring:shot_block_{across}x{down}}}/shot_block_{across}x{down}.png", whole.Picture);
                Expect.Equal((across, down, 16), (whole.Across, whole.Down, whole.TileSize));
                Expect.True(pictures.Intact is null, $"the {kind} stone of {across} by {down} names no other picture");
            }
        }
    }

    /// <summary>
    /// In every set of graphics a room with a stone is drawn with, the stone has its picture, and each of its tiles shows the
    /// piece of it that lies there, with that piece of its part in front and of its map of regions.
    /// </summary>
    [Check]
    public void EachTileOfAStoneShowsItsPieceInEverySetThatHasIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var stones = new HashSet<(string Graphics, string Block)>();
        foreach (string file in content.FilesWithin("rooms")
            .Where(file => file.Contains("_in_", StringComparison.Ordinal) && file.EndsWith(".json", StringComparison.Ordinal) && !file.EndsWith(".drips.json", StringComparison.Ordinal)))
        {
            TerrainLayoutData layout = content.Data<TerrainLayoutData>($"rooms/{file}");
            foreach (TileData tile in layout.Tiles.Values)
            {
                if (tile.Block is { } block && content.Data<BlockTypeData>(block).Pictures?.IntactWhole is not null)
                    stones.Add((layout.Graphics!, block));
            }
        }

        Expect.True(stones.Count > 0, "a room has a stone of several tiles");
        foreach ((string graphics, string block) in stones)
        {
            ContentLibrary drawn = content.DrawnWith(graphics);
            BlockWholePictureData whole = content.Data<BlockTypeData>(block).Pictures!.IntactWhole!;
            Expect.True(drawn.Has(whole.Picture), $"{graphics} has the picture of {block}");
            Image picture = drawn.ReadPicture(whole.Picture);
            Expect.Equal(new Vector2I(whole.Across, whole.Down) * whole.TileSize, picture.GetSize(), $"the size of {block} in {graphics}");
            string? front = drawn.FrontOf(whole.Picture);
            Image? regions = drawn.TileSurfaces(whole.Picture).Regions;

            BlockType type = BlockType.Read(drawn, block);
            Expect.Equal(whole.Across * whole.Down, type.IntactPictures.Count);
            for (int part = 0; part < type.IntactPictures.Count; part++)
            {
                string shown = type.IntactPictureOf(part);
                var lies = new Rect2I(new Vector2I(part % whole.Across, part / whole.Across) * whole.TileSize, new Vector2I(whole.TileSize, whole.TileSize));
                Expect.True(IsPiece(picture, lies, drawn.ReadPicture(shown)), $"{shown} in {graphics} is its piece of the stone");
                string? shownFront = drawn.FrontOf(shown);
                Expect.Equal(front is null, shownFront is null, $"whether {shown} in {graphics} has a part in front");
                if (front is not null)
                    Expect.True(IsPiece(drawn.ReadPicture(front), lies, drawn.ReadPicture(shownFront!)), $"the part of {shown} in front in {graphics} is its piece of the stone's");
                Image? shownRegions = drawn.TileSurfaces(shown).Regions;
                Expect.Equal(regions is null, shownRegions is null, $"whether {shown} in {graphics} has a map of regions");
                if (regions is not null)
                    Expect.True(IsPiece(regions, lies, shownRegions!), $"the regions of {shown} in {graphics} are their piece of the stone's");
            }
        }
    }

    /// <summary>Whether <paramref name="piece"/> is what lies at <paramref name="lies"/> on <paramref name="whole"/>, to every pixel.</summary>
    /// <param name="whole">The stone's picture, or one beside it.</param>
    /// <param name="lies">The tile's place on it.</param>
    /// <param name="piece">What the tile shows.</param>
    private static bool IsPiece(Image whole, Rect2I lies, Image piece)
    {
        Image cut = whole.GetRegion(lies);
        return cut.GetSize() == piece.GetSize() && cut.GetFormat() == piece.GetFormat() && cut.GetData().AsSpan().SequenceEqual(piece.GetData());
    }
}
