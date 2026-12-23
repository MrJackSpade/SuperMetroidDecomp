// Runs Pixel Effects' own checks: those of its code, each a function a file of checks here returns, run in the game's Luau; and
// that SOUNDS.md says where each of its sounds came from. The exit code is 0 when all pass. From the repository's folder:
//
//   dotnet run --project Mods/pixel_effects/Tests
using System.Runtime.CompilerServices;
using Rebirth.Scripting;

string mod = Path.GetDirectoryName(Here())!, released = Path.Combine(mod, "Release");
List<string> failures = [];

// The mod's own files are asked for by their paths in it, and the checks' by tests/, as the Randomizer's are.
using (var code = new LuauMod("pixel_effects", (_, _) => { }, file => File.ReadAllText(
    file.StartsWith("tests/", StringComparison.Ordinal) ? Path.Combine(mod, "Tests", file["tests/".Length..]) : Path.Combine(released, file))))
{
    int run = code.Find(code.Require("tests/run.luau"), "run")!.Value;
    string[] files = [.. Directory.EnumerateFiles(Path.Combine(mod, "Tests"), "*_checks.luau").Order(StringComparer.Ordinal)];
    if (files.Length == 0)
        failures.Add("there is no file of checks");
    foreach (string file in files)
    {
        var result = new ModValue[1];
        code.Call(run, [ModValue.Of("tests/" + Path.GetFileName(file))], result);
        failures.AddRange(result[0].Entries.Select(entry => entry.Value.Text));
    }
}

// Each sound has a line of SOUNDS.md, which begins with its path and goes on to say its source; and no line is of one there is not.
string[] endings = [".ogg", ".wav", ".pcm"];
string[] held = [.. Directory.EnumerateFiles(released, "*", SearchOption.AllDirectories)
    .Where(file => endings.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
    .Select(file => Path.GetRelativePath(released, file).Replace('\\', '/'))];
string[] told = [.. File.ReadLines(Path.Combine(mod, "SOUNDS.md")).Where(line => line.StartsWith("- `", StringComparison.Ordinal))
    .Select(line => line[3..].Split("`: ")).Where(parts => parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1])).Select(parts => parts[0])];
failures.AddRange(held.Except(told).Select(sound => $"SOUNDS.md does not say where {sound} came from"));
failures.AddRange(told.Except(held).Select(sound => $"SOUNDS.md tells of {sound}, which the mod does not hold"));

// The glass tube's are there: the two its look plays by name, and the shattering, which the game plays in place of its own by
// its path alone.
string[] tube = ["sounds/glass_tube_crack.ogg", "sounds/glass_tube_water.ogg", "sounds/red_brinstar/enemy_glass_tube_shatter.ogg"];
failures.AddRange(tube.Except(held).Select(sound => $"the mod does not hold {sound}"));

foreach (string failure in failures)
    Console.Error.WriteLine(failure);
Console.WriteLine(failures.Count == 0 ? "Every check passed." : $"{failures.Count} failed.");
return failures.Count == 0 ? 0 : 1;

static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;
