using System.Text.RegularExpressions;
using Engine.Content;
using Engine.Tests;

namespace Game.Tests;

/// <summary>
/// The checks kept with a mod, in its <c>Tests/Game</c>, and the repository's own stand apart: the repository's name no
/// mod of the project's, and a mod's use nothing of the repository's but <see cref="Written"/> and the harness (<c>Tests/Game/harness</c>).
/// </summary>
public sealed partial class ModChecksApartChecks
{
    /// <summary>
    /// What every check is written with, the engine's stand-ins among it, which a mod's use besides the harness. A run both a mod's
    /// checks and the game's need is put in the harness.
    /// </summary>
    private static readonly string[] Written =
    [
        "CheckAttribute", "CheckFailedException", "CheckShard", "Expect", "RepositoryFolder", "TestRunner",
        "StandInDefinition", "StandInEnemy", "StandInWorld"
    ];

    /// <summary>The scenes that take screenshots, which may be asked for a mod's and check nothing.</summary>
    private static readonly string[] Screenshots = ["FxShots.cs"];

    /// <summary>The mods whose id is a word of the game's too, as her X-ray visor's is; alone in quotes it is the mod's only where a mod is asked for by it.</summary>
    private static readonly string[] AlsoTheGames = ["dawn", "visor"];

    /// <summary>A mod's checks name no type of the repository's checks but the shared ones.</summary>
    [Check]
    public void AModsChecksUseOnlyWhatIsSharedWithThem()
    {
        string harness = RepositoryFolder.Of("Tests", "Game", "harness");
        (string Name, string Space)[] declared = [.. Repositorys().SelectMany(file => TypesOf(File.ReadAllText(file)))];
        HashSet<string> shared = [.. Written, .. Sources(harness).SelectMany(file => TypesOf(File.ReadAllText(file))).Select(type => type.Name)];
        Expect.True(shared.Contains(nameof(PlayedGame)), "the harness is found");
        foreach (string name in Written)
            Expect.True(declared.Any(type => type.Name == name), $"{name}, shared with the mods' checks, is a type of the repository's");

        var astray = new List<string>();
        foreach (string file in Mods().Where(mod => Directory.Exists(ChecksOf(mod))).SelectMany(mod => Sources(ChecksOf(mod))))
        {
            string code = File.ReadAllText(file);
            string bare = WithoutProse(code);
            string[] seen = [.. SpaceIn().Matches(code).Select(match => match.Groups[1].Value)];
            HashSet<string> words = [.. Word().Matches(bare).Select(match => match.Value)];
            astray.AddRange(declared
                .Where(type => !shared.Contains(type.Name) && words.Contains(type.Name)
                    && (seen.Any(space => space == type.Space || space.StartsWith(type.Space + ".", StringComparison.Ordinal))
                        || bare.Contains($"{type.Space.Split('.')[^1]}.{type.Name}", StringComparison.Ordinal)))
                .Select(type => $"{Path.GetFileName(file)} uses {type.Name}"));
        }

        Expect.Equal("", string.Join(", ", astray.Distinct().Order(StringComparer.Ordinal)), "what the mods' checks use that is not shared with them");
    }

    /// <summary>The repository's checks lay no mod of the project's.</summary>
    [Check]
    public void TheRepositorysChecksNameNoModOfTheProjects()
    {
        string[] mods = [.. Mods()];
        Expect.True(mods.Length > 0, "the project has mods");
        string[] naming = [.. Repositorys().Where(file => !Screenshots.Contains(Path.GetFileName(file)))
            .SelectMany(file =>
            {
                string code = WithoutProse(File.ReadAllText(file));
                return mods.Where(mod => Names(code, mod)).Select(mod => $"{Path.GetFileName(file)} names {mod}");
            })];
        Expect.Equal("", string.Join(", ", naming.Order(StringComparer.Ordinal)), "the repository's checks that name a mod of the project's");
    }

    /// <summary>The C# files of the repository's checks: the game's, and the engine's in its own folder.</summary>
    private static IEnumerable<string> Repositorys() =>
        Sources(RepositoryFolder.Of("Tests")).Concat(Sources(RepositoryFolder.Of("Engine", "Tests")));

    /// <summary>The ids of the project's mods.</summary>
    private static IEnumerable<string> Mods() =>
        Directory.EnumerateDirectories(RepositoryFolder.Of(ModRepository.Folder)).Select(folder => Path.GetFileName(folder));

    /// <summary>The folder of the checks kept with a mod.</summary>
    /// <param name="mod">The mod's id.</param>
    private static string ChecksOf(string mod) => RepositoryFolder.Of(ModRepository.Folder, mod, "Tests", "Game");

    /// <summary>Whether a file's text names the mod <paramref name="mod"/>, by its id in quotes or in a path.</summary>
    /// <param name="code">The text, without its comments.</param>
    /// <param name="mod">The mod's id.</param>
    private static bool Names(string code, string mod)
    {
        string id = Regex.Escape(mod);
        return Regex.IsMatch(code, AlsoTheGames.Contains(mod)
            ? $@"[/\\]{id}[""/\\]|""{id}[/\\]|(?:ProjectMod|RepositoryFolder\.Of)\([^)]*""{id}"""
            : $@"[""/\\]{id}[""/\\]");
    }

    /// <summary>The C# files under <paramref name="folder"/>, but for what a build leaves there.</summary>
    /// <param name="folder">The folder's path.</param>
    private static IEnumerable<string> Sources(string folder) =>
        Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
            .Where(file => !Path.GetRelativePath(folder, file).Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin" or ".godot" or "TestTemp" or "Out"));

    /// <summary>The types a file declares outside any other, each with its namespace.</summary>
    /// <param name="code">The file's text.</param>
    private static IEnumerable<(string Name, string Space)> TypesOf(string code) =>
        OwnSpace().Match(code) is { Success: true } space
            ? Declared().Matches(code).Select(match => (match.Groups[1].Value, space.Groups[1].Value))
            : [];

    /// <summary>A file's text without its comments, whose words use nothing.</summary>
    /// <param name="code">The file's text.</param>
    private static string WithoutProse(string code) => TextOrComment().Replace(code, match => match.Value[0] == '/' ? "" : match.Value);

    /// <summary>A namespace a file is in or uses, given in its first group.</summary>
    [GeneratedRegex(@"^(?:namespace|using(?: static| \w+ =)?) ([\w.]+);", RegexOptions.Multiline)]
    private static partial Regex SpaceIn();

    /// <summary>The namespace a file is in, given in its first group.</summary>
    [GeneratedRegex(@"^namespace ([\w.]+);", RegexOptions.Multiline)]
    private static partial Regex OwnSpace();

    /// <summary>A type declared at a file's left edge, its name in the first group.</summary>
    [GeneratedRegex(@"^(?:public|internal)[\w ]*? (?:class|record struct|record|struct|interface|enum) (\w+)", RegexOptions.Multiline)]
    private static partial Regex Declared();

    /// <summary>A name as code writes one.</summary>
    [GeneratedRegex(@"\b[A-Z]\w*")]
    private static partial Regex Word();

    /// <summary>A string or a character written out, whose slashes begin no comment, or a comment to its line's end.</summary>
    [GeneratedRegex("""
        "(?:\\.|[^"\\\n])*"|'(?:\\.|[^'\\\n])+'|//.*
        """)]
    private static partial Regex TextOrComment();
}
