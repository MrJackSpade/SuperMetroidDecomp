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
        var behaves = new TileData();
        behaves.Deserialize(said["behaves"]!.ToString());
        var tile = new CustomTile(saidBy[..^Ending.Length] + ".png", said.Text("name"), [], Tile.Of(behaves), (int)((JsonNumber)said["updates"]!).Value, ((JsonBoolean)said["in_front"]!).Value);
        int count = (int)((JsonNumber)said["frames"]!).Value;
        return tile with { Frames = [.. Enumerable.Range(0, count).Select(at => ColoursOf(Opened(System.IO.Path.Combine(folder, tile.PictureAt(at)))))] };
    }

    /// <summary>The image a PNG on the disk holds.</summary>
    /// <exception cref="InvalidDataException">It is not one.</exception>
    public static Image Opened(string file)
    {
        var image = new Image();
        if (image.LoadPngFromBuffer(File.ReadAllBytes(file)) != Error.Ok)
            throw new InvalidDataException(Words.Of("not_a_png", System.IO.Path.GetFileName(file)));
        image.Convert(Image.Format.Rgba8);
        return image;
    }

    /// <summary>What a new tile behaves as: solid ground.</summary>
    public static Tile Solid { get; } = Tile.Of(new TileData { Kind = TileKind.Solid });
}
