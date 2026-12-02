using System.Security.Cryptography;
using System.Text.Json.Nodes;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pictures written more than once under different names: the same pixels, cut for different things, as a boss's
/// explosion drawn from the same art as an enemy's death. Each group of them is listed in one data file
/// (<see cref="TwinsPath"/>), so that whatever the game draws in place of a picture (a blast in three dimensions) it can
/// draw in place of its twins too, wherever they come from (#3999). The same pixels are written as the same bytes, so
/// pictures are told apart by their files.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The data file of the pictures' twins: <c>{ "groups": [ [ path, path, ... ], ... ] }</c>, each group in order of its paths.</summary>
    internal const string TwinsPath = "pictures/twins.json";

    /// <summary>Writes the groups of pictures written with the same pixels under different names.</summary>
    private void WritePictureTwins()
    {
        // A picture is one of the tree's pictures, not a map beside one (its emission, its regions, its front).
        static bool IsPicture(string path) => path.EndsWith(".png", StringComparison.Ordinal) && Path.GetFileName(path).Count(c => c == '.') == 1;

        var groups = new List<string[]>();
        foreach (IGrouping<int, string> alike in _tree.WrittenSums.Where(each => IsPicture(each.Path)).GroupBy(each => each.Sum, each => each.Path))
        {
            if (alike.Count() < 2)
                continue;

            // The same sum, told apart by the files themselves.
            foreach (IGrouping<string, string> same in alike.GroupBy(path => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(_tree.Root, path))))))
            {
                if (same.Count() > 1)
                    groups.Add([.. same.Order(StringComparer.Ordinal)]);
            }
        }

        var written = new JsonArray();
        foreach (string[] group in groups.OrderBy(group => group[0], StringComparer.Ordinal))
            written.Add(new JsonArray([.. group.Select(path => (JsonNode)JsonValue.Create(path))]));
        _tree.WriteData(TwinsPath, new JsonObject { ["groups"] = written });
    }
}
