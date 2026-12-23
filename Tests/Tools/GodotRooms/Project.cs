using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>A file of the Godot project: where it is, and its path within the project, as res:// names it without the prefix.</summary>
/// <param name="FullPath">The file's whole path on the disk.</param>
/// <param name="Path">Its path in the project, with forward slashes; the engine's files begin <c>engine/</c>.</param>
internal sealed record ProjectFile(string FullPath, string Path);

/// <summary>
/// Where the checks read from: the repository, the Godot project (Game, at res://) with the shared engine laid in it
/// (Engine, at res://engine), and the extractor.
/// </summary>
internal static class Project
{
    /// <summary>The repository's root, found from where this file was when it was built.</summary>
    public static readonly string Repository = System.IO.Path.GetFullPath(System.IO.Path.Combine(Here(), "..", "..", ".."));
    /// <summary>The Godot project's folder.</summary>
    public static readonly string Game = System.IO.Path.Combine(Repository, "Game");
    /// <summary>The shared engine's folder.</summary>
    public static readonly string Engine = System.IO.Path.Combine(Repository, "Engine", "Godot");
    /// <summary>The folder of the asset extractor and what it reads.</summary>
    public static readonly string Extractor = System.IO.Path.Combine(Repository, "Extractor");
    /// <summary>The folder of the extractor's writers of the Godot game's assets.</summary>
    public static readonly string Writers = System.IO.Path.Combine(Extractor, "Engine", "AssetExtraction");
    /// <summary>The folder of what is kept of the old game: the definitions the extractor reads.</summary>
    public static readonly string OldGame = System.IO.Path.Combine(Extractor, "Core");
    /// <summary>The folder of the classes data files are read into.</summary>
    public static readonly string Values = System.IO.Path.Combine(Repository, "Engine", "Shared", "Core", "Values");
    /// <summary>The list of the assets the project names, which <see cref="AssetManifest"/> writes.</summary>
    public static readonly string Manifest = System.IO.Path.Combine(Repository, "Docs", "asset-manifest.md");

    /// <summary>UTF-8 with no mark at its beginning.</summary>
    private static readonly UTF8Encoding Utf8 = new(false);

    /// <summary>The folder of this source file.</summary>
    /// <param name="file">Filled in by the compiler with this file's path; not to be given.</param>
    private static string Here([CallerFilePath] string file = "") =>
        System.IO.Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The checks' own folder is unknown.");

    /// <summary>A file's text, without the mark of UTF-8 it may begin with, every end of line "\n".</summary>
    /// <param name="path">The file's path on the disk.</param>
    public static string Read(string path) =>
        File.ReadAllText(path, Utf8).TrimStart('\uFEFF').Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

    /// <summary>A path below the repository, as the checks name it in what they print.</summary>
    /// <param name="path">The whole path on the disk.</param>
    public static string FromRepository(string path) => System.IO.Path.GetRelativePath(Repository, path);

    /// <summary>
    /// Every file of the Godot project with one of <paramref name="extensions"/>, by its path in the project, but those in
    /// a folder <paramref name="skipped"/> says to leave out, given the folder's path in the project with "/" before it.
    /// </summary>
    /// <param name="extensions">What the files' names may end with, dots included.</param>
    /// <param name="skipped">Whether a folder is left out; the project's own root is given as an empty path.</param>
    public static List<ProjectFile> Files(string[] extensions, Func<string, bool> skipped)
    {
        var found = new List<ProjectFile>();
        foreach ((string root, string prefix) in new[] { (Game, ""), (Engine, "engine/") })
        {
            foreach (string path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            {
                string relative = prefix + System.IO.Path.GetRelativePath(root, path).Replace('\\', '/');
                string folder = "/" + (relative.Contains('/') ? relative[..relative.LastIndexOf('/')] : "");
                if (skipped(folder) || !extensions.Any(extension => path.EndsWith(extension, StringComparison.Ordinal)))
                    continue;
                found.Add(new ProjectFile(path, relative));
            }
        }
        return [.. found.OrderBy(file => file.Path, StringComparer.Ordinal)];
    }

    /// <summary>Whether a folder's path in the project has a part of one of <paramref name="names"/>.</summary>
    /// <param name="folder">The folder's path, with forward slashes.</param>
    /// <param name="names">Names of folders, each compared whole and by its letters' case.</param>
    public static bool HasPart(string folder, params string[] names) => folder.Split('/').Any(names.Contains);

    /// <summary>The file a res:// path names.</summary>
    /// <param name="resource">A path beginning <c>res://</c>; whether a file is there is not looked at.</param>
    public static string Resolve(string resource)
    {
        string relative = resource["res://".Length..];
        return relative.StartsWith("engine/", StringComparison.Ordinal)
            ? System.IO.Path.Combine(Engine, relative["engine/".Length..])
            : System.IO.Path.Combine(Game, relative);
    }

    /// <summary>The C# files of a folder of the extractor, at its top alone.</summary>
    public static IEnumerable<string> WriterFiles() => Directory.EnumerateFiles(Writers, "*.cs").Order(StringComparer.Ordinal);

    /// <summary>A name in snake case, as the old game's enum members are named in the assets.</summary>
    /// <param name="name">The name in C#, such as <c>PowerBomb</c>.</param>
    public static string Snake(string name) => Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", "_").ToLowerInvariant();

    /// <summary>The members of an enum of the old game, in order.</summary>
    /// <param name="path">The C# file the enum is declared in.</param>
    /// <param name="enumName">The enum's name; it is an error for the file to declare none of it.</param>
    public static List<string> Members(string path, string enumName)
    {
        Match body = Regex.Match(Read(path), "enum " + enumName + @"\s*\{(.*?)\}", RegexOptions.Singleline);
        if (!body.Success)
            throw new InvalidDataException($"{path} has no enum {enumName}.");
        string code = string.Join("\n", body.Groups[1].Value.Split('\n').Where(line => !line.Trim().StartsWith("///", StringComparison.Ordinal)));
        return [.. Regex.Matches(code, @"^\s*(\w+)\s*(?:=[^,]*)?,?\s*$", RegexOptions.Multiline).Select(match => match.Groups[1].Value)];
    }

    /// <summary>Code without its documentation comments: each line of one emptied.</summary>
    /// <param name="text">The text of a C# file; its other comments stay.</param>
    public static string WithoutDocumentation(string text) => Regex.Replace(text, @"^\s*///.*$", "", RegexOptions.Multiline);
}
