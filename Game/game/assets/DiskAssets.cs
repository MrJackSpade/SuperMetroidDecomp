using Engine.Content;
using Godot;

namespace Game;

/// <summary>
/// The game's assets as files in a folder on the disk, which is where Super Metroid's are: they are made on the
/// player's own machine from the ROM the player supplies (<see cref="InstalledAssets"/>) and never ship with the game.
/// It is what the game's definition gives the engine to read every asset through (<see cref="IAssetResolver"/>). The
/// folder's files are found once, as it is made, and each is read from the disk when it is asked for.
/// </summary>
public sealed class DiskAssets : IAssetResolver
{
    /// <summary>
    /// The argument that has the running program read its assets from another folder, the folder after it, in place of
    /// the project's or the installed one: assets made anew, or edited, are tried without being copied over those. An
    /// exported game makes nothing into a folder named so; it reads it as it is.
    /// </summary>
    public const string FolderArgument = "--assets=";

    /// <summary>
    /// The folder the running program's command line names for its assets (<see cref="FolderArgument"/>), or null. An
    /// exported game takes arguments it does not know of among its own; one started from the editor, after "--".
    /// </summary>
    private static readonly Lazy<string?> CommandLineFolder = new(() => ContentLibrary.AskedFolder([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()], FolderArgument));

    /// <summary>Whether the running program's command line names the folder its assets are read from (<see cref="FolderArgument"/>).</summary>
    public static bool IsFolderAsked => CommandLineFolder.Value is not null;

    /// <summary>
    /// The folder an exported game's assets are installed in, named "assets": beside the game's executable, or on
    /// Android in the game's own folder of the device's storage, which a computer can copy into and the game needs no
    /// permission to read, or on macOS in Godot's user folder, as an update replaces the application whole and macOS
    /// may run a downloaded one from a copy that cannot be written to (#5359).
    /// </summary>
    public static string InstalledFolder => Path.Combine(
        OS.GetName() switch
        {
            "Android" => OS.GetSystemDir(OS.SystemDir.Documents, sharedStorage: false),
            "macOS" => Path.TrimEndingDirectorySeparator(ProjectSettings.GlobalizePath("user://")),
            _ => Path.GetDirectoryName(OS.GetExecutablePath()) ?? throw new InvalidOperationException("The game's executable has no folder."),
        },
        "assets");

    /// <summary>
    /// The running program's assets folder: the one its command line names (<see cref="FolderArgument"/>), or else the
    /// project's assets folder, or the installed one when exported.
    /// </summary>
    public static string ProjectFolder =>
#if TOOLS
        CommandLineFolder.Value ?? ProjectSettings.GlobalizePath("res://assets");
#else
        CommandLineFolder.Value ?? InstalledFolder;
#endif

    /// <summary>The running program's assets (<see cref="ProjectFolder"/>), as the folder holds them now.</summary>
    public static DiskAssets OfProject() => new(ProjectFolder);

    /// <summary>The folder, as an absolute path.</summary>
    private readonly string _folder;

    /// <summary>Each asset's file, as an absolute path, by its path in the tree.</summary>
    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);

    /// <summary>The assets the folder <paramref name="folder"/> holds now: every file under it, by its path below it.</summary>
    /// <param name="folder">The assets folder.</param>
    public DiskAssets(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        _folder = Path.GetFullPath(folder);
        foreach (string file in Directory.EnumerateFiles(_folder, "*", SearchOption.AllDirectories))
            _files[Path.GetRelativePath(_folder, file).Replace(Path.DirectorySeparatorChar, '/')] = file;
    }

    /// <inheritdoc/>
    public IEnumerable<string> Paths => _files.Keys;

    /// <inheritdoc/>
    public bool Has(string path) => _files.ContainsKey(path);

    /// <inheritdoc/>
    public byte[] Read(string path) =>
        File.ReadAllBytes(_files.TryGetValue(path, out string? file) ? file : throw new ContentException(path, "does not exist in the assets folder."));

    /// <inheritdoc/>
    public string Where(string path) => _files.TryGetValue(path, out string? file) ? file : Path.Combine(_folder, path);
}
