using System.Collections.Immutable;
using Engine.Json;
using Engine.Shared;
using Engine.Values;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor;

/// <summary>
/// A tile a mod draws of its own: its pictures, one or several shown in turn, and how a tile painted with it behaves until it is told
/// otherwise. In the mod it is a PNG for each picture, and beside the first a file that says the rest, so that it can be opened again.
/// </summary>
/// <param name="Path">Its first picture's path in the mod, which a room's layout names it by.</param>
/// <param name="Name">What the editor calls it.</param>
/// <param name="Frames">The colours of each of its pictures, row by row, a clear one clear.</param>
/// <param name="Behaves">What a layout writes of it, its pictures left aside.</param>
/// <param name="Updates">How many updates each picture shows, where there are several.</param>
/// <param name="InFront">Whether it is drawn in front of the things of the room.</param>
internal sealed record CustomTile(string Path, string Name, ImmutableArray<ImmutableArray<Color>> Frames, Tile Behaves, int Updates, bool InFront)
{
    /// <summary>How many pixels a tile has.</summary>
    public const int Pixels = Tile.Size * Tile.Size;

    /// <summary>The ending of the file that says what a tile is beside its pictures.</summary>
    public const string Ending = ".tile.json";

    /// <summary>A clear picture.</summary>
    public static ImmutableArray<Color> Clear { get; } = [.. Enumerable.Repeat(Colors.Transparent, Pixels)];

    /// <summary>Whether its glow lights the room.</summary>
    public bool Lights => Behaves.Data.Lights == true;

    /// <summary>The path of each of its pictures.</summary>
    public IEnumerable<string> Pictures => Frames.Select((_, at) => PictureAt(at));

    /// <summary>The file that says the rest of it.</summary>
    public string SaidBy => Path[..^".png".Length] + Ending;

    /// <summary>The path of its picture at a place among them.</summary>
    public string PictureAt(int frame) => frame == 0 ? Path : $"{Path[..^".png".Length]}_{frame + 1}.png";

    /// <summary>The tile a brush paints with it.</summary>
    public Tile Painted => Behaves.With(data =>
    {
        data.Picture = Frames.Length > 1 ? null : Path;
        data.Pictures = Frames.Length > 1 ? [.. Pictures] : null;
        data.Updates = Frames.Length > 1 ? Updates : null;
    });

    /// <summary>One of its pictures as an image.</summary>
    public Image ImageOf(int frame)
    {
        Image image = Image.CreateEmpty(Tile.Size, Tile.Size, false, Image.Format.Rgba8);
        for (int at = 0; at < Pixels; at++)
            image.SetPixel(at % Tile.Size, at / Tile.Size, Frames[frame][at]);
        return image;
    }

    /// <summary>The colours of an image a tile's size, or of the tile's worth of a larger one from a corner in it.</summary>
    public static ImmutableArray<Color> ColoursOf(Image image, Vector2I corner = default) =>
        [.. Enumerable.Range(0, Pixels).Select(at => image.GetPixel(corner.X + at % Tile.Size, corner.Y + at / Tile.Size)).Select(colour => colour.A < 0.5f ? Colors.Transparent : new Color(colour, 1))];

    /// <summary>What the file beside its pictures says.</summary>
    public string Said() => new JsonObject()
        .Add("name", new JsonText(Name)).Add("frames", new JsonNumber(Frames.Length)).Add("updates", new JsonNumber(Updates))
        .Add("in_front", new JsonBoolean(InFront)).Add("behaves", JsonValue.Parse(Behaves.Key)) + "\n";

    /// <summary>The tile a mod's folder holds, said by one of its files.</summary>
    /// <param name="folder">The mod's folder.</param>
    /// <param name="saidBy">The path in it of the file that says it.</param>
    public static CustomTile Read(string folder, string saidBy)
    {
        var said = (JsonObject)JsonValue.Parse(File.ReadAllText(System.IO.Path.Combine(folder, saidBy)));
        CustomTile tile = Of(saidBy[..^Ending.Length] + ".png", said, []);
        int count = (int)((JsonNumber)said["frames"]!).Value;
        return tile with { Frames = [.. Enumerable.Range(0, count).Select(at => ColoursOf(Opened(System.IO.Path.Combine(folder, tile.PictureAt(at)))))] };
    }

    /// <summary>The tile what is said beside its pictures makes with them.</summary>
    /// <param name="path">Its first picture's path in the mod.</param>
    /// <param name="said">What is said (<see cref="Said"/>).</param>
    /// <param name="pictures">Its pictures.</param>
    public static CustomTile Of(string path, JsonObject said, IEnumerable<Image> pictures)
    {
        var behaves = new TileData();
        behaves.Deserialize(said["behaves"]!.ToString());
        return new CustomTile(path, said.Text("name"), [.. pictures.Select(picture => ColoursOf(picture))], Tile.Of(behaves), (int)((JsonNumber)said["updates"]!).Value, ((JsonBoolean)said["in_front"]!).Value);
    }

    /// <summary>Whether another tile is this one in all but its path.</summary>
    public bool LooksAs(CustomTile other) => Said() == other.Said() && Frames.Zip(other.Frames).All(pair => pair.First.SequenceEqual(pair.Second));

    /// <summary>A tile of the mod's own that is a copy of one a room may be painted with: its pictures as they lie there, and how it behaves.</summary>
    /// <param name="path">The copy's path in the mod.</param>
    /// <param name="name">What it is called.</param>
    /// <param name="tile">The tile copied.</param>
    /// <param name="pictures">What each tile looks like.</param>
    /// <param name="graphics">The set of graphics it is seen in.</param>
    /// <param name="inFront">Whether it is drawn in front of the things of the room.</param>
    public static CustomTile CopyOf(string path, string name, Tile tile, TilePictures pictures, string graphics, bool inFront)
    {
        string[] shown = tile.Data.Pictures is { Count: > 0 } several ? [.. several] : [tile.Picture];
        return new CustomTile(path, name, [.. shown.Select(picture => ColoursOf(pictures.Of(tile.With(data => (data.Picture, data.Pictures, data.Updates) = (picture, null, null)), graphics)!))],
            tile.With(data => (data.Picture, data.Pictures, data.Updates, data.Turn) = (null, null, null, null)), tile.Data.Updates ?? 8, inFront);
    }

    /// <summary>The image a PNG on the disk holds.</summary>
    /// <exception cref="InvalidDataException">It is not one.</exception>
    public static Image Opened(string file) => ImageIn(File.ReadAllBytes(file), file);

    /// <summary>The image the bytes of a PNG hold.</summary>
    /// <param name="png">The bytes.</param>
    /// <param name="file">The file they are of, which is named where they are none.</param>
    /// <exception cref="InvalidDataException">They are no PNG's.</exception>
    public static Image ImageIn(byte[] png, string file)
    {
        var image = new Image();
        if (image.LoadPngFromBuffer(png) != Error.Ok)
            throw new InvalidDataException(Words.Of("not_a_png", System.IO.Path.GetFileName(file)));
        image.Convert(Image.Format.Rgba8);
        return image;
    }

    /// <summary>What a new tile behaves as: solid ground.</summary>
    public static Tile Solid { get; } = Tile.Of(new TileData { Kind = TileKind.Solid });
}
