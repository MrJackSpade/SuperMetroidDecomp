using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tree of files the Godot game loads its assets from: pictures as PNG and data as JSON, each named by its path
/// within the tree, with forward slashes, as the game names it.
/// </summary>
internal sealed partial class EngineAssetTree
{
    /// <summary>The buffers every picture this tree writes is encoded with.</summary>
    private readonly RgbaPngBuffers _buffers = new();

    /// <summary>The paths written so far, so that writing one twice with different contents is caught.</summary>
    private readonly Dictionary<string, int> _written = new(StringComparer.Ordinal);

    /// <summary>Taken around <see cref="_written"/>: the sounds and the music are written alongside the rest.</summary>
    private readonly Lock _writtenGate = new();

    /// <summary>Told how many files have been written, after each; null when nobody watches.</summary>
    private readonly Action<int>? _onWritten;

    /// <summary>
    /// The maps of regions given so far, by the path beside their picture: each map's size, its greys, and what tells it
    /// from another; written together, each map once, by <see cref="WriteRegionMaps"/>. Taken around by <see cref="_writtenGate"/>.
    /// </summary>
    private readonly Dictionary<string, (int Width, int Height, byte[] Greys, string Content)> _regionMaps = new(StringComparer.Ordinal);

    /// <summary>Each map of regions the same as another picture's, by the path beside its picture, and the path it was written at.</summary>
    private readonly Dictionary<string, string> _sharedRegionMaps = new(StringComparer.Ordinal);

    /// <summary>The data file of the maps of regions shared: <c>{ "maps": { path beside its picture: path written } }</c>.</summary>
    internal const string SharedRegionMapsPath = "pictures/region_maps.json";

    /// <summary>A tree rooted at <paramref name="root"/>, which is created if it is not there.</summary>
    /// <param name="root">The directory the tree is in.</param>
    /// <param name="written">Told how many files have been written, after each; null when nobody watches.</param>
    internal EngineAssetTree(string root, Action<int>? written = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _onWritten = written;
        Root = Path.GetFullPath(root);
        Directory.CreateDirectory(Root);
    }

    /// <summary>The directory the tree is in.</summary>
    internal string Root { get; }

    /// <summary>Whether a file has been written at <paramref name="path"/>.</summary>
    internal bool Holds(string path)
    {
        lock (_writtenGate)
            return _written.ContainsKey(path);
    }

    /// <summary>The path of every file written so far, for a part that writes beside what others wrote (the glowing enemies' emission maps).</summary>
    internal IReadOnlyList<string> WrittenPaths
    {
        get
        {
            lock (_writtenGate)
                return [.. _written.Keys];
        }
    }

    /// <summary>The path of every file written so far, and the sum of its bytes, which files with the same bytes share (the pictures' twins).</summary>
    internal IReadOnlyList<(string Path, int Sum)> WrittenSums
    {
        get
        {
            lock (_writtenGate)
                return [.. _written.Select(each => (each.Key, each.Value))];
        }
    }

    /// <summary>Writes a picture of <paramref name="width"/> by <paramref name="height"/> pixels, given row by row.</summary>
    /// <exception cref="InvalidOperationException">A different picture was already written at the path.</exception>
    internal void WritePicture(string path, int width, int height, ReadOnlySpan<RgbaPixel> pixels)
    {
        if (pixels.Length != width * height)
            throw new ArgumentException($"The picture {path} is {width} by {height} but has {pixels.Length} pixels.", nameof(pixels));
        Write(path, RgbaPng.Encode(new Extent16<ImagePixels>(width, height), pixels, _buffers));
    }

    /// <summary>
    /// The path of the part of the picture at <paramref name="picture"/> that lies in front of the things standing in a
    /// room, which lies beside it: a picture of a room's tiles has one where some of it is drawn over what stands there.
    /// </summary>
    internal static string FrontPath(string picture) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + ".front.png"
        : throw new ArgumentException($"A front part lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>
    /// The path of the emission map that lies beside the picture at <paramref name="picture"/>: the picture's own pixels
    /// where it gives off light of its own, clear elsewhere (the experiment of #3999).
    /// </summary>
    internal static string EmissionPath(string picture) => MapPath(picture, "emission");

    /// <summary>
    /// The path of the map named <paramref name="map"/> that lies beside the picture at <paramref name="picture"/>, as
    /// the game's content library looks for it (<c>ContentLibrary.LoadMapOf</c>): its name before the picture's ending.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="picture"/> is not a picture.</exception>
    internal static string MapPath(string picture, string map) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + $".{map}.png"
        : throw new ArgumentException($"A map lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>The most regions a picture's map of regions tells apart.</summary>
    internal const int MostRegions = 256;

    /// <summary>The path of the map of regions that lies beside the picture at <paramref name="picture"/>.</summary>
    internal static string RegionMapPath(string picture) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + ".regions.png"
        : throw new ArgumentException($"A map of regions lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>
    /// Gives the map of regions of the picture at <paramref name="picture"/>: a map of the same size in greys, each pixel
    /// as far from white as the number of the region the picture's pixel there lies in, so the first region is white.
    /// What changes a picture's colours where it is drawn reads it to tell apart two parts of the picture that have one
    /// colour and are changed differently. A map of the first region alone tells nothing apart, and none is written:
    /// a picture with no map reads as all in the first region. The maps are written together (<see cref="WriteRegionMaps"/>),
    /// each the same map once.
    /// </summary>
    /// <exception cref="InvalidDataException">A region's number is not one a map can hold.</exception>
    /// <exception cref="InvalidOperationException">A different map was already given for the picture.</exception>
    internal void WriteRegionMap(string picture, int width, int height, ReadOnlySpan<int> regions)
    {
        if (regions.Length != width * height)
            throw new ArgumentException($"The picture {picture} is {width} by {height} but has {regions.Length} regions.", nameof(regions));
        var greys = new byte[regions.Length];
        bool tellsApart = false;
        for (int pixel = 0; pixel < regions.Length; pixel++)
        {
            int region = regions[pixel];
            if (region < 0 || region >= MostRegions)
                throw new InvalidDataException($"The picture {picture} has a pixel in the region {region}; a map of regions holds 0 through {MostRegions - 1}.");
            greys[pixel] = (byte)(MostRegions - 1 - region);
            tellsApart |= region != 0;
        }

        if (!tellsApart)
            return;
        string path = RegionMapPath(picture);
        string content = $"{width}x{height}:{Convert.ToHexString(SHA256.HashData(greys))}";
        lock (_writtenGate)
        {
            if (_regionMaps.TryGetValue(path, out var given) && given.Content != content)
                throw new InvalidOperationException($"Two different maps of regions were given for the picture {picture}.");
            _regionMaps[path] = (width, height, greys, content);
        }
    }

    /// <summary>
    /// Writes every map of regions given, in greys, one value a pixel: each map once, at the path beside the first of
    /// its pictures by name, and the rest of its pictures listed as sharing it (<see cref="SharedRegionMapsPath"/>), as
    /// a boss's pose drawn in each of its states of colour shares one map. Written once every picture that has a map has
    /// given it, before anything reads one.
    /// </summary>
    internal void WriteRegionMaps()
    {
        (string Path, int Width, int Height, byte[] Greys, string Content)[] maps;
        lock (_writtenGate)
            maps = [.. _regionMaps.Select(each => (each.Key, each.Value.Width, each.Value.Height, each.Value.Greys, each.Value.Content))];
        var shared = new JsonObject();
        foreach (var alike in maps.GroupBy(map => map.Content))
        {
            var ordered = alike.OrderBy(map => map.Path, StringComparer.Ordinal).ToArray();
            var first = ordered[0];
            Write(first.Path, RgbaPng.EncodeGrey(new Extent16<ImagePixels>(checked((ushort)first.Width), checked((ushort)first.Height)), first.Greys, _buffers));
            foreach (var other in ordered.Skip(1))
            {
                lock (_writtenGate)
                    _sharedRegionMaps[other.Path] = first.Path;
            }
        }

        foreach (KeyValuePair<string, string> pair in _sharedRegionMaps.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            shared[pair.Key] = pair.Value;
        WriteData(SharedRegionMapsPath, new JsonObject { ["maps"] = shared });
    }

    /// <summary>
    /// The path the map of regions of the picture at <paramref name="picture"/> is written at, once the maps are written:
    /// beside it, or another picture's that it shares. A picture with no map has none at either.
    /// </summary>
    internal string RegionMapOf(string picture)
    {
        string beside = RegionMapPath(picture);
        lock (_writtenGate)
            return _sharedRegionMaps.GetValueOrDefault(beside, beside);
    }

    /// <summary>Writes a data file.</summary>
    /// <exception cref="InvalidOperationException">Different data was already written at the path.</exception>
    internal void WriteData(string path, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(data);
        EngineDefaults.Check(path, data);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
            data.WriteTo(writer);
        Write(path, stream.ToArray());
    }

    /// <summary>Writes a file's bytes, once; writing the same bytes again changes nothing.</summary>
    private void Write(string path, byte[] bytes)
    {
        if (path.Contains('\\') || path.StartsWith('/') || path.Contains(".."))
            throw new ArgumentException($"An asset is named by its path within the tree, with forward slashes: {path}", nameof(path));
        int sum = 17;
        foreach (byte value in bytes)
            sum = unchecked(sum * 31 + value);
        int count;
        lock (_writtenGate)
        {
            if (_written.TryGetValue(path, out int before))
            {
                if (before != sum)
                    throw new InvalidOperationException($"Two different files were written as the asset {path}.");
                return;
            }

            _written[path] = sum;
            count = _written.Count;
        }

        string full = Path.Combine(Root, path.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllBytes(full, bytes);
        _onWritten?.Invoke(count);
    }
}
