using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The Linux recording (#5893), from the launcher's side: the launcher itself started again as root by <c>pkexec</c>,
/// which asks the player once, as the recording helper (<see cref="RecordingHelper"/>), while the launcher and the game
/// stay the player's. It records into a scratch file in the launcher's <c>diagnostics</c> folder until it is told to save
/// into the run's folder, where it writes <c>perf.data</c> and <c>kallsyms</c>. Disposed unsaved, its input is closed,
/// and it deletes what it recorded.
/// </summary>
internal sealed class LinuxRecording : IRecording
{
    /// <summary>The helper, running as root.</summary>
    private readonly Process _helper;

    /// <summary>The helper's lines, as it says them; completed once it closes its output.</summary>
    private readonly BlockingCollection<string> _said;

    private LinuxRecording(Process helper, BlockingCollection<string> said) => (_helper, _said) = (helper, said);

    /// <summary>Starts the helper through pkexec and waits until it is recording.</summary>
    /// <param name="folder">The launcher's folder, whose diagnostics folder takes the scratch file.</param>
    /// <param name="game">The game's process.</param>
    /// <returns>The recording, recording.</returns>
    /// <exception cref="InvalidOperationException">pkexec could not be started, or the helper ended before it was recording, as when the player refuses it.</exception>
    public static LinuxRecording Start(string folder, int game)
    {
        string self = Environment.ProcessPath ?? throw new InvalidOperationException("The launcher does not know its own executable.");
        string diagnostics = Path.Combine(folder, "diagnostics");
        Directory.CreateDirectory(diagnostics);
        string scratch = Path.Combine(diagnostics, $"recording-{Environment.ProcessId.ToString(CultureInfo.InvariantCulture)}.tmp");

        var start = new ProcessStartInfo("pkexec") { UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true };
        start.ArgumentList.Add(self);
        start.ArgumentList.Add(RecordingHelper.Flag);
        start.ArgumentList.Add(game.ToString(CultureInfo.InvariantCulture));
        start.ArgumentList.Add(scratch);
        Process helper;
        try
        {
            helper = Process.Start(start) ?? throw new InvalidOperationException("pkexec could not be started.");
        }
        catch (Win32Exception missing)
        {
            throw new InvalidOperationException("The CPU recording runs as root through pkexec, which this system does not have.", missing);
        }

        var said = new BlockingCollection<string>();
        helper.OutputDataReceived += (_, line) =>
        {
            if (line.Data is null)
                said.CompleteAdding();
            else
                said.Add(line.Data);
        };
        helper.BeginOutputReadLine();
        var recording = new LinuxRecording(helper, said);
        try
        {
            recording.WaitFor(RecordingHelper.RecordingLine);
        }
        catch
        {
            recording.Dispose();
            throw;
        }

        return recording;
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> Save(string run, Action<string> step)
    {
        step("saving");
        _helper.StandardInput.WriteLine(RecordingHelper.SaveCommand + run);
        _helper.StandardInput.Flush();
        WaitFor(RecordingHelper.SavedLine);
        _helper.WaitForExit();
        if (_helper.ExitCode != 0)
            throw new InvalidOperationException($"The CPU recording ended with {_helper.ExitCode} after saving.");
        return [Path.Combine(run, RecordingHelper.RecordingFile), Path.Combine(run, RecordingHelper.SymbolsFile)];
    }

    /// <summary>Closes the helper's input, which cancels a recording not yet saved, and waits for it to end.</summary>
    public void Dispose()
    {
        if (!_helper.HasExited)
        {
            _helper.StandardInput.Close();
            _helper.WaitForExit();
        }

        _helper.Dispose();
        _said.Dispose();
    }

    /// <summary>Waits until the helper says <paramref name="line"/>, passing on whatever else it says.</summary>
    /// <exception cref="InvalidOperationException">The helper ended first.</exception>
    private void WaitFor(string line)
    {
        foreach (string said in _said.GetConsumingEnumerable())
        {
            if (said == line)
                return;
            Console.WriteLine($"[recording] {said}");
        }

        _helper.WaitForExit();
        throw new InvalidOperationException(_helper.ExitCode is 126 or 127
            ? "The CPU recording was not allowed to run as root (pkexec refused, or was dismissed)."
            : $"The CPU recording ended with {_helper.ExitCode} before it said \"{line}\".");
    }
}
