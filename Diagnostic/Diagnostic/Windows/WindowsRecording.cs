namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The Windows recording (#4907): Windows' recorder (<see cref="CpuRecording"/>), in the launcher's own process, which runs
/// with an administrator's rights, and once stopped, the recording cut down to the game's own thread switches by Windows'
/// trace relogger (<see cref="GameSwitchesFilter"/>), as <c>trace.etl</c>.
/// </summary>
internal sealed class WindowsRecording : IRecording
{
    /// <summary>Windows' recorder, recording.</summary>
    private readonly CpuRecording _recording;

    /// <summary>The game's process, by the number Windows gave it.</summary>
    private readonly int _game;

    private WindowsRecording(CpuRecording recording, int game) => (_recording, _game) = (recording, game);

    /// <summary>Starts Windows' recorder.</summary>
    /// <param name="game">The game's process, whose thread switches are kept.</param>
    /// <returns>The recording, started.</returns>
    public static WindowsRecording Start(int game) => new(CpuRecording.Start(), game);

    /// <inheritdoc/>
    public IReadOnlyList<string> Save(string run, Action<string> step)
    {
        step("saving");
        string recorded = Path.Combine(run, "recorded.etl");
        _recording.Stop(recorded);

        step("filtering");
        string filtered = Path.Combine(run, "trace.etl");
        GameSwitchesFilter.Filter(recorded, filtered, _game);
        File.Delete(recorded);
        return [filtered];
    }

    /// <summary>Cancels the recording if it was never saved.</summary>
    public void Dispose() => _recording.Dispose();
}
