using Godot;

namespace Engine.Core;

/// <summary>
/// The folder the player's own files are kept in: saves, options and the like. It is Godot's user folder, unless the
/// game was started by RecompLauncher, which names a folder of the game's own for them in <c>RECOMPLAUNCHER_DATA</c>
/// and moves, backs up and uninstalls the game with what is in it (#4669).
/// </summary>
public static class PlayerFiles
{
    /// <summary>The variable RecompLauncher names the game's data folder in.</summary>
    private const string LauncherFolder = "RECOMPLAUNCHER_DATA";

    /// <summary>The folder, as an absolute path.</summary>
    public static string Folder { get; } = System.Environment.GetEnvironmentVariable(LauncherFolder) is { Length: > 0 } named
        ? named
        : ProjectSettings.GlobalizePath("user://");

    /// <summary>The path of <paramref name="name"/>, a file or folder within the folder.</summary>
    public static string PathOf(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Path.Combine(Folder, name);
    }
}
