using System.Collections.Immutable;
using Engine.Json;
using Engine.Values;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>Tiles kept to be painted again.</summary>
/// <param name="File">The file it is kept in.</param>
/// <param name="Name">What it is called.</param>
/// <param name="Stamp">The tiles.</param>
/// <param name="Drawn">Those tiles among them that a mod draws, by their paths, which another mod has not.</param>
internal sealed record Pattern(string File, string Name, Stamp Stamp, ImmutableArray<CustomTile> Drawn);

/// <summary>
/// The patterns saved, each a file of its own in the editor's folder and not in a mod, so that every mod may be painted with them. A tile a
/// mod draws is kept with the pattern whole, and put in the mod that is painted with it.
/// </summary>
internal sealed class Patterns
{
    /// <summary>The folder they are kept in.</summary>
    private readonly string _folder;

    /// <summary>The patterns kept in a folder.</summary>
    public Patterns(string folder)
    {
        _folder = folder;
        Directory.CreateDirectory(folder);
        All = [.. Directory.EnumerateFiles(folder, "*.json").Select(Read).OrderBy(pattern => pattern.Name, StringComparer.CurrentCulture)];
    }

    /// <summary>Every one, by name.</summary>
    public ImmutableArray<Pattern> All { get; private set; }

    /// <summary>Keeps some tiles.</summary>
    /// <param name="project">The mod they are of.</param>
    /// <param name="name">What they are called.</param>
    /// <param name="stamp">The tiles.</param>
    /// <exception cref="InvalidDataException">The name has no letter or figure.</exception>
    public Pattern Save(ModProject project, string name, Stamp stamp)
    {
        if (Words.FileNameOf(name) is not { Length: > 0 } wanted)
            throw new InvalidDataException(Words.Of("pattern_needs_name"));
        string file = Path.Combine(_folder, JsonEdit.Free(wanted, taken => System.IO.File.Exists(Path.Combine(_folder, taken + ".json"))) + ".json");
        CustomTile[] drawn = [.. project.State.Tiles.Values.Where(own => stamp.Tiles.Values.Any(tile => own.Pictures.Contains(tile.Picture))).OrderBy(own => own.Path, StringComparer.Ordinal)];
        JsonObject said = new JsonObject().Add("name", new JsonText(name.Trim())).Add("columns", new JsonNumber(stamp.Columns)).Add("rows", new JsonNumber(stamp.Rows))
            .Add("tiles", new JsonArray([.. stamp.Tiles.OrderBy(each => each.Key.Y).ThenBy(each => each.Key.X).Select(each =>
                new JsonObject().Add("at", JsonEdit.List(each.Key.X, each.Key.Y)).Add("tile", JsonValue.Parse(each.Value.Written.Key)))]))
            .Add("drawn", new JsonArray([.. drawn.Select(tile => new JsonObject().Add("path", new JsonText(tile.Path)).Add("said", JsonValue.Parse(tile.Said()))
                .Add("pictures", new JsonArray([.. Enumerable.Range(0, tile.Frames.Length).Select(frame => new JsonText(Convert.ToBase64String(tile.ImageOf(frame).SavePngToBuffer())))])))]));
        System.IO.File.WriteAllText(file, said + "\n");
        Pattern made = Read(file);
        All = [.. All.Append(made).OrderBy(pattern => pattern.Name, StringComparer.CurrentCulture)];
        return made;
    }

    /// <summary>Keeps one no longer.</summary>
    public void Delete(Pattern pattern)
    {
        System.IO.File.Delete(pattern.File);
        All = All.Remove(pattern);
    }

    /// <summary>The state with every tile a pattern needs that the mod does not have.</summary>
    public static ModState WithDrawn(ModState state, Pattern pattern) =>
        pattern.Drawn.Where(tile => !state.Tiles.ContainsKey(tile.Path)).Aggregate(state, static (all, tile) => all with { Tiles = all.Tiles.Add(tile.Path, tile) });

    /// <summary>The pattern a file keeps.</summary>
    private static Pattern Read(string file)
    {
        var said = (JsonObject)JsonValue.Parse(System.IO.File.ReadAllText(file));
        var size = new Vector2I(Whole("columns"), Whole("rows"));
        Dictionary<Vector2I, Tile> written = ((JsonArray)said["tiles"]!).Items.Cast<JsonObject>().ToDictionary(each => new Vector2I(each.Numbers("at")![0], each.Numbers("at")![1]), each =>
        {
            var data = new TileData();
            data.Deserialize(each["tile"]!.ToString());
            return Tile.Of(data);
        });
        var tiles = written.ToImmutableDictionary();
        // A block of several is said by its first tile, and has each of its tiles one of its own (BlockPart).
        foreach (Vector2I at in written.Keys.Where(at => BlockPart.Leads(written[at])))
            tiles = tiles.SetItems(BlockPart.Apart(at, place => written[place]).Select(each => KeyValuePair.Create(each.At, each.Tile)));
        return new Pattern(file, said.Text("name"), new Stamp(size.X, size.Y, tiles), [.. ((JsonArray)said["drawn"]!).Items.Cast<JsonObject>().Select(tile =>
            CustomTile.Of(tile.Text("path"), (JsonObject)tile["said"]!, [.. ((JsonArray)tile["pictures"]!).Items.Cast<JsonText>().Select(picture => CustomTile.ImageIn(Convert.FromBase64String(picture.Value), file))]))]);

        int Whole(string name) => (int)((JsonNumber)said[name]!).Value;
    }
}
