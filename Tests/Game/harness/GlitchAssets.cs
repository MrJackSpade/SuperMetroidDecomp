using System.Diagnostics;
using System.Text.Json;
using Engine.Content;
using Godot;

namespace Game.Tests;

/// <summary>
/// The project's assets with a synthetic room's layout beside them, for a check that sets a glitch up in a room no
/// scene has, as Classic's verifications built theirs: a folder of its own whose every folder is a junction to the
/// project's, with the layouts written in a folder of their own, and the data a check authors for what it puts in the
/// room, as an enemy made to a probe's definition, in another. Disposed, it takes its junctions away without
/// reaching through them, and then its own files.
/// </summary>
public sealed class GlitchAssets : IDisposable
{
    /// <summary>The folder, within the assets, that the synthetic layouts are written to.</summary>
    private const string LayoutFolder = "glitch_rooms";

    /// <summary>The folder, within the assets, that the data a check authors is written to.</summary>
    private const string DataFolder = "glitch_data";

    /// <summary>The whole path of each junction made, to be taken away again one by one.</summary>
    private readonly List<string> _junctions = [];

    /// <summary>Makes the folder, joining each of the project's asset folders into it.</summary>
    public GlitchAssets()
    {
        Root = Path.Combine(Path.GetTempPath(), "glitch-assets-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
        string project = ProjectSettings.GlobalizePath("res://assets");
        // The assets hold three files at their top: one tells Godot to leave the folder alone (godot/assets.ps1), which the
        // glitch room's folder, outside the project, needs not; the other names the pictures (PictureNames), copied in.
        // A third, the pictures' tags (#4755), is for tools to edit pictures by, and the game never reads it.
        if (Directory.GetFiles(project).Any(file => Path.GetFileName(file) is not (".gdignore" or PictureNames.File or PictureNames.TagsFile)))
            throw new InvalidOperationException($"The project's assets hold files at their top, which a glitch room's assets do not join: {project}.");
        File.Copy(Path.Combine(project, PictureNames.File), Path.Combine(Root, PictureNames.File));
        foreach (string folder in Directory.GetDirectories(project))
        {
            string link = Path.Combine(Root, Path.GetFileName(folder));
            Junction(link, folder);
            _junctions.Add(link);
        }

        Directory.CreateDirectory(Path.Combine(Root, LayoutFolder));
        Directory.CreateDirectory(Path.Combine(Root, DataFolder));
    }

    /// <summary>The folder the assets are read from.</summary>
    public string Root { get; }

    /// <summary>What <see cref="Library"/> gives; null until it is asked for or a layout is written, and again once data is written.</summary>
    private ContentLibrary? _library;

    /// <summary>The library of each layout written, with what the layout held, by its path.</summary>
    private readonly Dictionary<string, (string Layout, ContentLibrary Library)> _ofLayouts = new(StringComparer.Ordinal);

    /// <summary>
    /// The assets, the project's with the synthetic layout written last and the data written so far: a library reads the
    /// folder as it is when made (<see cref="AssetTree"/>), so one is made for each layout, and kept while the layout and
    /// the data stand. What is worked out once for a library, the world of its rooms among it, is then worked out once
    /// for a room and not for each of the cases played in it.
    /// </summary>
    public ContentLibrary Library => _library ??= new ContentLibrary(new Game.DiskAssets(Root), OwnFiles.All);

    /// <summary>A layout's value as JSON: text, a number, true or false, a list, or names each with a value; null for none.</summary>
    /// <param name="value">The value.</param>
    /// <exception cref="NotSupportedException">The value is none of those.</exception>
    private static System.Text.Json.Nodes.JsonNode? NodeOf(object? value) => value switch
    {
        null => null,
        string text => System.Text.Json.Nodes.JsonValue.Create(text),
        int whole => System.Text.Json.Nodes.JsonValue.Create(whole),
        double number => System.Text.Json.Nodes.JsonValue.Create(number),
        bool flag => System.Text.Json.Nodes.JsonValue.Create(flag),
        IEnumerable<KeyValuePair<string, object>> named => new System.Text.Json.Nodes.JsonObject(named.Select(each => KeyValuePair.Create(each.Key, NodeOf(each.Value)))),
        IEnumerable<KeyValuePair<string, string>> named => new System.Text.Json.Nodes.JsonObject(named.Select(each => KeyValuePair.Create(each.Key, NodeOf(each.Value)))),
        System.Collections.IEnumerable listed => new System.Text.Json.Nodes.JsonArray([.. listed.Cast<object?>().Select(NodeOf)]),
        _ => throw new NotSupportedException($"A {value.GetType().Name} is not a value a layout holds."),
    };

    /// <summary>Writes <paramref name="room"/>'s layout, and returns its path within the assets.</summary>
    /// <param name="room">The room, whose name the file has; one written before with the same layout is not written again.</param>
    public string WriteLayout(GlitchRoom room)
    {
        ArgumentNullException.ThrowIfNull(room);
        var layout = new Dictionary<string, object>
        {
            ["tile_size"] = 16,
            ["graphics"] = room.Graphics,
            ["tiles"] = new Dictionary<string, object>
            {
                ["."] = new Dictionary<string, string> { ["kind"] = "empty" },
                ["#"] = new Dictionary<string, string> { ["kind"] = "solid" },
            }.Concat(room.Tiles.Select(tile => KeyValuePair.Create(tile.Key.ToString(), (object)tile.Value))).ToDictionary(),
            ["rows"] = room.Rows,
            ["backdrop"] = "000000",
        };
        if (room.Patches.Count > 0)
        {
            layout["patches"] = room.Patches.ToDictionary(patch => patch.Key, patch => (object)new Dictionary<string, object>
            {
                ["column"] = patch.Value.Column,
                ["row"] = patch.Value.Row,
                ["rows"] = patch.Value.Rows,
            });
        }
        string path = $"{LayoutFolder}/{room.Name}.json";
        string text = NodeOf(layout)!.ToJsonString();
        if (!_ofLayouts.TryGetValue(path, out (string Layout, ContentLibrary Library) kept) || kept.Layout != text)
        {
            File.WriteAllText(Path.Combine(Root, path), text);
            _ofLayouts[path] = kept = (text, new ContentLibrary(new Game.DiskAssets(Root), OwnFiles.All));
        }

        _library = kept.Library;
        return path;
    }

    /// <summary>
    /// Writes <paramref name="data"/> as the data file <paramref name="name"/>, as the check authors it, and returns its
    /// path within the assets.
    /// </summary>
    /// <param name="name">The file's name, without its ending.</param>
    /// <param name="data">The whole of what the file holds.</param>
    public string WriteData(string name, System.Text.Json.Nodes.JsonNode data)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentNullException.ThrowIfNull(data);
        string path = $"{DataFolder}/{name}.json";
        File.WriteAllText(Path.Combine(Root, path), data.ToJsonString());
        _library = null;
        _ofLayouts.Clear();
        return path;
    }

    /// <summary>Reads the project's data file <paramref name="path"/>, for a check to author its own from.</summary>
    /// <param name="path">The file's path within the project's assets.</param>
    /// <returns>What it holds, the caller's own to change.</returns>
    public static System.Text.Json.Nodes.JsonNode ReadProjectData(string path) =>
        System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(ProjectSettings.GlobalizePath($"res://assets/{path}")))
            ?? throw new InvalidOperationException($"The data file {path} holds nothing.");

    /// <summary>Takes away the junctions, each by itself, leaving what they lead to as it is, and then the folder's own files.</summary>
    public void Dispose()
    {
        foreach (string link in _junctions)
            Directory.Delete(link);
        _junctions.Clear();
        Directory.Delete(Path.Combine(Root, LayoutFolder), recursive: true);
        Directory.Delete(Path.Combine(Root, DataFolder), recursive: true);
        File.Delete(Path.Combine(Root, PictureNames.File));
        Directory.Delete(Root);
    }

    /// <summary>Makes <paramref name="link"/> a junction to <paramref name="target"/>, which needs no privilege, as a link does.</summary>
    /// <param name="link">The path of the junction, where nothing is yet.</param>
    /// <param name="target">The folder it leads to.</param>
    /// <exception cref="InvalidOperationException">Windows did not make it.</exception>
    private static void Junction(string link, string target)
    {
        var start = new ProcessStartInfo("cmd.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        // Both in Windows' own form: Godot's paths are written with forward slashes, and mklink takes an unquoted path
        // with no space in it, as C:/git/..., for a switch ("Invalid switch - "git"").
        foreach (string argument in new[] { "/c", "mklink", "/J", Path.GetFullPath(link), Path.GetFullPath(target) })
            start.ArgumentList.Add(argument);
        using Process process = Process.Start(start) ?? throw new InvalidOperationException("cmd.exe could not be started to make a junction.");
        string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0 || !Directory.Exists(link))
            throw new InvalidOperationException($"The junction {link} to {target} was not made (exit {process.ExitCode}): {output}");
    }
}
