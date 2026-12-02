using System.Diagnostics;
using System.Text.Json;
using Engine.Content;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The project's assets with a synthetic room's layout beside them, for a check that sets a glitch up in a room no
/// scene has, as Classic's verifications built theirs: a folder of its own whose every folder is a junction to the
/// project's, with the layouts written in a folder of their own. Disposed, it takes its junctions away without
/// reaching through them, and then its own files.
/// </summary>
public sealed class GlitchAssets : IDisposable
{
    /// <summary>The folder, within the assets, that the synthetic layouts are written to.</summary>
    private const string LayoutFolder = "glitch_rooms";

    private readonly List<string> _junctions = [];

    /// <summary>Makes the folder, joining each of the project's asset folders into it.</summary>
    public GlitchAssets()
    {
        Root = Path.Combine(Path.GetTempPath(), "glitch-assets-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
        string project = ProjectSettings.GlobalizePath("res://assets");
        if (Directory.GetFiles(project).Length > 0)
            throw new InvalidOperationException($"The project's assets hold files at their top, which a glitch room's assets do not join: {project}.");
        foreach (string folder in Directory.GetDirectories(project))
        {
            string link = Path.Combine(Root, Path.GetFileName(folder));
            Junction(link, folder);
            _junctions.Add(link);
        }

        Directory.CreateDirectory(Path.Combine(Root, LayoutFolder));
        Library = new ContentLibrary(Root);
    }

    /// <summary>The folder the assets are read from.</summary>
    public string Root { get; }

    /// <summary>The assets, the project's and the synthetic layouts.</summary>
    public ContentLibrary Library { get; }

    /// <summary>Writes <paramref name="room"/>'s layout, and returns its path within the assets.</summary>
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
        File.WriteAllText(Path.Combine(Root, path), JsonSerializer.Serialize(layout));
        return path;
    }

    /// <summary>Takes away the junctions, each by itself, leaving what they lead to as it is, and then the folder's own files.</summary>
    public void Dispose()
    {
        foreach (string link in _junctions)
            Directory.Delete(link);
        _junctions.Clear();
        Directory.Delete(Path.Combine(Root, LayoutFolder), recursive: true);
        Directory.Delete(Root);
    }

    /// <summary>Makes <paramref name="link"/> a junction to <paramref name="target"/>, which needs no privilege, as a link does.</summary>
    private static void Junction(string link, string target)
    {
        var start = new ProcessStartInfo("cmd.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (string argument in new[] { "/c", "mklink", "/J", link, target })
            start.ArgumentList.Add(argument);
        using Process process = Process.Start(start) ?? throw new InvalidOperationException("cmd.exe could not be started to make a junction.");
        string output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0 || !Directory.Exists(link))
            throw new InvalidOperationException($"The junction {link} to {target} was not made (exit {process.ExitCode}): {output}");
    }
}
