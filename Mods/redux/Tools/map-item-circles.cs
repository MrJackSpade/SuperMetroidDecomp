// Writes the markers of the option Map Item Circles: every marker of each area's map as the game has them, on the pause screen
// and on a saved game's page, an item's showing only once its cell is explored ($82:FBC7 tests $07F7). A mod's list takes the
// place of the game's whole, so the option holds them all; run it again where the game's maps change, which the check
// ReduxMapItemCirclesChecks tells. From the repository's folder, with the assets extracted:
//
//   dotnet run Mods/redux/Tools/map-item-circles.cs
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

return MapItemCircles.Start();

/// <summary>Writes the option's markers.</summary>
internal static class MapItemCircles
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Writes them; what goes wrong is written whole to the console's error output.</summary>
    /// <returns>The program's exit code: 0 when they are written, 1 when something failed.</returns>
    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            string mod = Path.GetDirectoryName(Path.GetDirectoryName(Here())!)!;
            string assets = Path.Combine(mod, "..", "..", "Game", "assets"), option = Path.Combine(mod, "Release", "options", "map_item_circles");
            foreach (string folder in new[] { "areas", "menus/save_map/areas" })
            {
                foreach (string file in Directory.EnumerateFiles(Path.Combine(assets, folder), "*.json").Order(StringComparer.Ordinal))
                    Write(file, Path.Combine(option, folder, Path.GetFileName(file)));
            }

            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Writes one map's markers, or nothing for a map that marks no items.</summary>
    /// <param name="from">The game's file of the map.</param>
    /// <param name="to">The option's.</param>
    private static void Write(string from, string to)
    {
        JsonArray markers = JsonNode.Parse(File.ReadAllText(from))!["markers"]?.AsArray() ?? [];
        JsonObject[] items = [.. markers.Select(marker => marker!.AsObject()).Where(marker => marker.ContainsKey("facts"))];
        if (items.Length == 0)
            return;
        foreach (JsonObject item in items)
            item["when"] = "explored";
        var written = new StringBuilder("{\n  \"markers\": [\n");
        written.AppendJoin(",\n", markers.Select(marker => "    " + marker!.ToJsonString(new JsonSerializerOptions())));
        written.Append("\n  ]\n}\n");
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.WriteAllText(to, written.ToString());
        Console.WriteLine($"{to}: {markers.Count} markers, {items.Length} of them items");
    }

    /// <summary>This file's own path.</summary>
    private static string Here([CallerFilePath] string file = "") => file;
}
