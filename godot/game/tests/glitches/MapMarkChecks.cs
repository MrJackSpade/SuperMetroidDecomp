using System.Text.Json.Nodes;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The item marks of the maps (#3041, #4387): every place an item lies is marked on its cell, once, on the pause
/// screen's map, the HUD's and the map of a saved game.
/// </summary>
public sealed class MapMarkChecks
{
    /// <summary>The folders, within the assets, of the three maps' area files.</summary>
    private static readonly string[] MapFolders = ["areas", "hud/areas", "menus/save_map/areas"];

    [Check]
    public void EveryItemLocationIsMarkedOnceOnEachMap()
    {
        foreach (string folder in MapFolders)
        {
            var marked = new List<string>();
            foreach (string file in Directory.GetFiles(ProjectSettings.GlobalizePath($"res://assets/{folder}"), "*.json"))
            {
                JsonNode area = GlitchAssets.ReadProjectData($"{folder}/{Path.GetFileName(file)}");
                foreach (JsonNode? marker in area["markers"]?.AsArray() ?? [])
                    marked.AddRange(marker!["facts"]?.AsArray().Select(fact => fact!.GetValue<string>()) ?? []);
            }

            Expect.Equal(ItemLocations.All.Count, marked.Count);
            Expect.True(ItemLocations.All.Order(StringComparer.Ordinal).SequenceEqual(marked.Order(StringComparer.Ordinal)));
        }
    }
}
