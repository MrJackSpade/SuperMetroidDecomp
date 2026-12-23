// Redux's own check of its room files: each is laid over a room the game has, and each thing, part of a thing and version of
// the room that it changes or takes away (null) is in that room by that name. Given a name the game no longer has, a removal
// or a version does nothing and says nothing, and a changed thing or part fails as the room is made in play. One the mod adds
// says what it is made from (definition or kind), or when it is (a version's when), and is passed over, and so is one it
// replaces whole. The names of settings are not looked at: the game refuses one it does not have. The exit code is 0 when all
// pass. From the repository's folder:
//
//   dotnet run Mods/redux/Tests/rooms.cs
using System.Runtime.CompilerServices;
using System.Text.Json;

string mod = Path.GetDirectoryName(Here())!, released = Path.Combine(mod, "Release");
string world = Path.Combine(mod, "..", "..", "Game", "game", "world");
List<string> failures = [];

string[] files = [.. Directory.EnumerateFiles(released, "*.room", SearchOption.AllDirectories).Order(StringComparer.Ordinal)];
if (files.Length == 0)
    failures.Add("the mod has no room file");
foreach (string file in files)
{
    string told = Path.GetRelativePath(released, file).Replace('\\', '/');
    // An option's files are at options/<option>/, each from there at the path of what it is laid over.
    string room = told.StartsWith("options/", StringComparison.Ordinal) ? told.Split('/', 3)[2] : told;
    string laidOver = Path.Combine(world, room);
    if (!File.Exists(laidOver))
    {
        failures.Add($"{told}: the game has no {room}");
        continue;
    }

    using JsonDocument given = JsonDocument.Parse(File.ReadAllText(file)), had = JsonDocument.Parse(File.ReadAllText(laidOver));
    Compare(told, "things", given.RootElement, had.RootElement, "definition", "kind");
    Compare(told, "versions", given.RootElement, had.RootElement, "when");
}

foreach (string failure in failures)
    Console.Error.WriteLine(failure);
Console.WriteLine(failures.Count == 0 ? "Every check passed." : $"{failures.Count} failed.");
return failures.Count == 0 ? 0 : 1;

// Each name the mod's file gives under a key is the game's too, but for one that gives any of what makes it new; and so are
// the names of its parts.
void Compare(string told, string key, JsonElement given, JsonElement had, params string[] makesNew)
{
    if (!given.TryGetProperty(key, out JsonElement named))
        return;
    bool has = had.TryGetProperty(key, out JsonElement there);
    foreach (JsonProperty each in named.EnumerateObject())
    {
        bool isObject = each.Value.ValueKind == JsonValueKind.Object;
        if (isObject && makesNew.Any(setting => each.Value.TryGetProperty(setting, out _)))
            continue;
        if (!has || !there.TryGetProperty(each.Name, out JsonElement games))
            failures.Add($"{told}: the game's room has no \"{each.Name}\" in its {key}");
        else if (isObject)
            Compare(told, "parts", each.Value, games, makesNew);
    }
}

static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;
