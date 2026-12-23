using Engine.Content;
using Engine.Tests;
using Rebirth.Values;

using TileData = Rebirth.Values.TileData;

namespace Game.Tests;

/// <summary>Checks of the pictures the rules of the blocks that react name, one for each colouring several sets of graphics may show (#5540).</summary>
public sealed class BlockPictureChecks
{
    /// <summary>The folder of the blocks' pictures, within it a folder for each colouring.</summary>
    private const string Blocks = "tiles/blocks/";

    /// <summary>The layouts of the assets, each by its file.</summary>
    /// <param name="content">The library they are read from.</param>
    private static IEnumerable<string> Layouts(ContentLibrary content) => content.FilesWithin("rooms")
        .Where(file => file.Contains("_in_", StringComparison.Ordinal) && file.EndsWith(".json", StringComparison.Ordinal) && !file.EndsWith(".drips.json", StringComparison.Ordinal))
        .Select(file => $"rooms/{file}");

    /// <summary>Every picture the rules of a block name: hidden, known, breaking and growing back.</summary>
    /// <param name="content">The library the rules are read from.</param>
    /// <param name="block">The rules' data file.</param>
    private static string[] PicturesOf(ContentLibrary content, string block)
    {
        BlockTypeData rules = content.Data<BlockTypeData>(block);
        string?[] named =
        [
            rules.Pictures?.Hidden, rules.Pictures?.Intact, rules.Pictures?.IntactWhole?.Picture, .. rules.Pictures?.IntactParts ?? [],
            .. (rules.Breaking?.Steps ?? []).Concat(rules.Regrowing?.Steps ?? []).SelectMany(step => (step.Pictures ?? []).Append(step.Picture ?? "")),
        ];
        return [.. named.OfType<string>().Where(picture => picture.Length > 0).Select(PictureNames.Unturned).Distinct()];
    }

    /// <summary>
    /// The rules of a block name each picture by the colouring the room's set of graphics shows, and every set a layout with the
    /// block is drawn with says a colouring that has the picture, the blocks a Wave shot reads halfway among them.
    /// </summary>
    [Check]
    public void EverySetWithABlockShowsItsPicturesInAColouringItSays()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var wrong = new SortedSet<string>(StringComparer.Ordinal);
        foreach (string file in content.FilesWithin("blocks").Where(file => file.EndsWith(".json", StringComparison.Ordinal)))
        {
            foreach (string picture in PicturesOf(content, $"blocks/{file}").Where(picture => !picture.StartsWith(Blocks + ContentLibrary.ColouringOpening, StringComparison.Ordinal)))
                wrong.Add($"{file} names {picture}");
        }

        int found = 0;
        foreach (string file in Layouts(content))
        {
            TerrainLayoutData layout = content.Data<TerrainLayoutData>(file);
            ContentLibrary drawn = content.DrawnWith(layout.Graphics!);
            foreach (string block in layout.Tiles.Values.Select(tile => tile.Block).Concat((layout.Halfway ?? []).Select(read => read.Block)).OfType<string>().Distinct())
            {
                foreach (string picture in PicturesOf(content, block))
                {
                    found++;
                    if (!drawn.Has(picture))
                        wrong.Add($"{layout.Graphics} has no {drawn.Named(picture)}, which {block} names");
                }
            }
        }

        Expect.Equal("", string.Join("\n", wrong));
        Expect.True(found > 0, "rooms have blocks with pictures");
    }

    /// <summary>
    /// A tile of a layout that shows a block's picture by its own letter shows the very picture the block's rules show in that
    /// layout's set of graphics, and every picture of a block is one some set says it shows.
    /// </summary>
    [Check]
    public void ALayoutShowsABlocksPictureInItsSetsColouring()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        string[] named = [.. content.FilesWithin("blocks").Where(file => file.EndsWith(".json", StringComparison.Ordinal)).SelectMany(file => PicturesOf(content, $"blocks/{file}")).Distinct()];
        var shownIn = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var wrong = new SortedSet<string>(StringComparer.Ordinal);
        int shown = 0;
        foreach (string file in Layouts(content))
        {
            TerrainLayoutData layout = content.Data<TerrainLayoutData>(file);
            string graphics = layout.Graphics!;
            if (!shownIn.TryGetValue(graphics, out HashSet<string>? own))
                shownIn[graphics] = own = InSet(graphics);
            foreach (TileData tile in layout.Tiles.Values)
            {
                foreach (string picture in (tile.Pictures ?? []).Concat(tile.Picture is { } one ? [one] : []).Where(picture => picture.StartsWith(Blocks, StringComparison.Ordinal)))
                {
                    shown++;
                    if (!own.Contains(picture))
                        wrong.Add($"{file} shows {picture}");
                }
            }
        }

        Expect.Equal("", string.Join("\n", wrong));
        Expect.True(shown > 0, "layouts show pictures of blocks");
        HashSet<string> any = [.. shownIn.Values.SelectMany(own => own)];
        Expect.Equal("", string.Join(" ", PictureNames.Of(ContentLibrary.ProjectFolder).All.Where(name => name.StartsWith(Blocks, StringComparison.Ordinal)
            && name.IndexOf('.', StringComparison.Ordinal) == name.Length - ".png".Length && !any.Contains(name))));

        // The blocks' pictures a set shows: those of the blocks it says a colouring of; a set that shows no block's has no file of colourings.
        HashSet<string> InSet(string graphics)
        {
            ContentLibrary drawn = content.DrawnWith(graphics);
            if (!drawn.Has(ContentLibrary.ColouringsFile))
                return [];
            Dictionary<string, string> said = drawn.Data<GraphicsColouringsData>(ContentLibrary.ColouringsFile).Colourings;
            return [.. named.Where(picture => said.Keys.Any(thing => picture.StartsWith($"{Blocks}{ContentLibrary.ColouringOpening}{thing}}}/", StringComparison.Ordinal))).Select(drawn.Named)];
        }
    }
}
