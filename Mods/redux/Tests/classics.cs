// Redux's own check of its Classic options, each of which gives a part of its Physics back to the cartridge. Each is listed
// above Physics, or Physics would be laid over it and it would do nothing, and is off until asked for. Each rule one answers
// is one Physics answers yes, answered no, and each value one gives is the cartridge's where Physics gives another. A rule or
// value of Physics that no Classic option gives back is named here as one that stays: one added to Physics fails until it is
// given a place. The exit code is 0 when all pass. From the repository's folder:
//
//   dotnet run Mods/redux/Tests/classics.cs
using System.Runtime.CompilerServices;
using System.Text.Json;

string mod = Path.GetDirectoryName(Here())!, options = Path.Combine(mod, "Release", "options");
List<string> failures = [];

// What stays Redux's while its Physics is on: how she runs, jumps, lands, falls and builds her boost.
HashSet<string> stays =
[
    "landing_holds_still", "fall_keeps_speed_off_floor", "rolling_builds_dash", "low_form_falls_as_jump", "jump_gathers_unheard",
    "wall_jump_steered", "body_attack_breaks_bomb_blocks", "speed_glow_kept_to_its_colours", "boost_paced_by_stage",
    "jump_adds_half_dash", "spin_free_in_liquid", "spit_bursts_with_its_eye",
    "wall_jump_reach", "landing_pictures", "spin_landing_pictures", "standing_turn_pictures", "turn_pictures", "mediums",
];

// The cartridge's own, which the game's assets are given from the ROM.
Dictionary<string, int> cartridge = new() { ["knockback_updates"] = 5, ["shinespark_windup_updates"] = 30, ["boost_stage_step"] = 1 };

using JsonDocument list = JsonDocument.Parse(File.ReadAllText(Path.Combine(mod, "..", "mods.json")));
JsonElement[] listed = [.. list.RootElement.GetProperty("mods").GetProperty("redux").GetProperty("options").EnumerateArray()];
string[] order = [.. listed.Select(option => option.GetProperty("id").GetString()!)];
string[] classics = [.. Directory.EnumerateDirectories(options, "classic_*").Select(folder => Path.GetFileName(folder)!).Order(StringComparer.Ordinal)];

Dictionary<string, JsonElement> rules = Given("physics", "decisions.json"), values = Given("physics", "samus/samus.json");
HashSet<string> givenBack = [];
foreach (string classic in classics)
{
    int at = Array.IndexOf(order, classic);
    if (at < 0 || at > Array.IndexOf(order, "physics"))
        failures.Add($"{classic}: not listed above physics in mods.json");
    else if (listed[at].GetProperty("on").GetBoolean())
        failures.Add($"{classic}: on before it is asked for");

    foreach ((string rule, JsonElement answer) in Given(classic, "decisions.json"))
    {
        givenBack.Add(rule);
        if (answer.ValueKind != JsonValueKind.False)
            failures.Add($"{classic}: {rule} is not answered no");
        if (!rules.TryGetValue(rule, out JsonElement physics) || physics.ValueKind != JsonValueKind.True)
            failures.Add($"{classic}: {rule} is no rule Physics answers yes");
    }

    foreach ((string name, JsonElement value) in Given(classic, "samus/samus.json"))
    {
        givenBack.Add(name);
        if (!cartridge.TryGetValue(name, out int own) || value.GetInt32() != own)
            failures.Add($"{classic}: {name} is {value}, not the cartridge's");
        if (!values.TryGetValue(name, out JsonElement physics) || physics.GetInt32() == value.GetInt32())
            failures.Add($"{classic}: Physics gives no other {name}");
    }
}

string[] named = [.. rules.Keys, .. values.Keys];
foreach (string name in named.Where(name => stays.Contains(name) == givenBack.Contains(name)))
    failures.Add($"physics: {name} is {(stays.Contains(name) ? "both given back and said to stay" : "neither given back nor said to stay")}");
foreach (string name in stays.Except(named))
    failures.Add($"physics: {name} is said to stay, and Physics does not give it");

foreach (string failure in failures)
    Console.Error.WriteLine(failure);
Console.WriteLine(failures.Count == 0 ? "Every check passed." : $"{failures.Count} failed.");
return failures.Count == 0 ? 0 : 1;

// What an option's file gives, by name; nothing where it has no such file.
Dictionary<string, JsonElement> Given(string option, string file)
{
    string path = Path.Combine(options, option, file);
    if (!File.Exists(path))
        return [];
    using JsonDocument given = JsonDocument.Parse(File.ReadAllText(path));
    return given.RootElement.EnumerateObject().ToDictionary(one => one.Name, one => one.Value.Clone());
}

static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;
