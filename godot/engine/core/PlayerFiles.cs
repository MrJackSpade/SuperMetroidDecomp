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

    /// <summary>
    /// The folder, as an absolute path: the player's own, or, while a recording is played (<see cref="PlayFrom"/>), the
    /// folder its files were put in.
    /// </summary>
    public static string Folder { get; private set; } = Own;

    /// <summary>
    /// The folder the player puts files of their own in for the game to read, such as their own music (#4861): their
    /// own folder, whatever recording is played, or on Android, where a computer cannot reach that, the game's folder
    /// of the device's storage, which the assets lie in too. Neither is touched when the game is updated or its assets
    /// are made again.
    /// </summary>
    public static string Added { get; } = OS.GetName() == "Android" ? OS.GetSystemDir(OS.SystemDir.Documents, sharedStorage: false) : Own;

    /// <summary>The player's own folder: RecompLauncher's, or Godot's user folder.</summary>
    private static string Own => System.Environment.GetEnvironmentVariable(LauncherFolder) is { Length: > 0 } named
        ? named
        : ProjectSettings.GlobalizePath("user://");

    /// <summary>
    /// Has the game keep its files in <paramref name="folder"/> from now on: a recording's own, as the recording is played
    /// (<see cref="Input.InputPlayback"/>), so that it starts from the files the recorded session started from and writes
    /// nothing of the player's.
    /// </summary>
    public static void PlayFrom(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Folder = Path.GetFullPath(folder);
    }

    /// <summary>The path of <paramref name="name"/>, a file or folder within the folder.</summary>
    public static string PathOf(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Path.Combine(Folder, name);
    }
}
