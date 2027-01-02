using Engine.Content;
using Godot;

namespace Game.Tests;

/// <summary>
/// The project's assets with a synthetic room's layout beside them, for a check that sets a glitch up in a room no
/// scene has, as Classic's verifications built theirs, and the data a check authors for what it puts in the room, as an
/// enemy made to a probe's definition. The files it adds are held in memory (<see cref="ProjectContent.With"/>).
/// </summary>
public sealed class GlitchAssets
{
    /// <summary>The folder, within the assets, that the synthetic layouts are in.</summary>
    private const string LayoutFolder = "glitch_rooms";

    /// <summary>The folder, within the assets, that the data a check authors is in.</summary>
    private const string DataFolder = "glitch_data";

    /// <summary>The text of each data file the check authored, by its path within the assets.</summary>
    private readonly Dictionary<string, string> _authored = new(StringComparer.Ordinal);

    /// <summary>What <see cref="Library"/> gives; null until it is asked for or a layout is written, and again once data is written.</summary>
    private ContentLibrary? _library;

    /// <summary>The library of each layout written, with what the layout held, by its path.</summary>
    private readonly Dictionary<string, (string Layout, ContentLibrary Library)> _ofLayouts = new(StringComparer.Ordinal);

    /// <summary>
    /// The assets, the project's with the synthetic layout written last and the data written so far: one library for each
    /// layout, kept while the layout and the data stand, so that what is worked out for a room is worked out once for it and
    /// not for each of the cases played in it.
    /// </summary>
    public ContentLibrary Library => _library ??= ProjectContent.With(_authored);

    /// <summary>A layout's value as JSON: text, a number, true or false, a list, names each with a value, or JSON read as it stands; null for none.</summary>
    /// <param name="value">The value.</param>
    /// <exception cref="NotSupportedException">The value is none of those.</exception>
    private static System.Text.Json.Nodes.JsonNode? NodeOf(object? value) => value switch
    {
        null => null,
        System.Text.Json.Nodes.JsonNode node => node.DeepClone(),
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
            _ofLayouts[path] = kept = (text, ProjectContent.With(new Dictionary<string, string>(_authored, StringComparer.Ordinal) { [path] = text }));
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
        _authored[path] = data.ToJsonString();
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
}
