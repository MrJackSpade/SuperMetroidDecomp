namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The CPU recording around a diagnostic run, each system's own: on Windows, Windows' recorder
/// (<see cref="WindowsRecording"/>), and on Linux, the diagnostic's own, run as root (<see cref="LinuxRecording"/>, #5893).
/// Started once the game has been started, so that it knows the game's process, it records until it is saved.
/// Disposed unsaved, it is cancelled.
/// </summary>
internal interface IRecording : IDisposable
{
    /// <summary>Starts the recording of this system around the game.</summary>
    /// <param name="folder">The folder the launcher and the game are in.</param>
    /// <param name="game">The game's process, by the number the system gave it.</param>
    /// <returns>The recording, started.</returns>
    /// <exception cref="PlatformNotSupportedException">The system is neither Windows nor Linux.</exception>
    public static IRecording Start(string folder, int game) =>
        OperatingSystem.IsWindows() ? WindowsRecording.Start(game)
        : OperatingSystem.IsLinux() ? LinuxRecording.Start(folder, game)
        : throw new PlatformNotSupportedException("The diagnostic records the CPU on Windows and on Linux alone.");

    /// <summary>
    /// Stops the recording and writes what it recorded, cut down to the thread switches the game takes part in, into the
    /// run's folder, telling <paramref name="step"/> the name of each step as it begins.
    /// </summary>
    /// <param name="run">The run's own folder.</param>
    /// <param name="step">Told each step's name, as DiagnosticHost names the steps ("saving", "filtering").</param>
    /// <returns>The files written, which are packed and then deleted.</returns>
    IReadOnlyList<string> Save(string run, Action<string> step);
}
