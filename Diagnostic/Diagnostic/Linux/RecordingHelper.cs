using System.Globalization;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The launcher run as root (#5893), by <c>pkexec</c>, which asks the player once, as Windows asks for an administrator:
/// the recording itself, apart from the launcher and the game, which are the player's. Started with <see cref="Flag"/>,
/// the game's process and a scratch file, it records (<see cref="PerfRecorder"/>) into the scratch file and says
/// <see cref="RecordingLine"/>. Told <c>save</c> and the run's folder, it stops, writes <c>perf.data</c> there
/// (<see cref="PerfDataFile"/>) and a copy of the kernel's symbols, <c>kallsyms</c>, which name its code in the samples,
/// gives both to the player who asked for it (pkexec's <c>PKEXEC_UID</c>), deletes the scratch file and says
/// <see cref="SavedLine"/>. Its input closing before then means the launcher went away: it deletes the scratch file and fails.
/// </summary>
internal static class RecordingHelper
{
    /// <summary>The argument that starts the launcher as the helper.</summary>
    public const string Flag = "--record";

    /// <summary>What the helper says once it is recording, and once it has saved.</summary>
    public const string RecordingLine = "recording", SavedLine = "saved";

    /// <summary>What it is told to save, before the run's folder.</summary>
    public const string SaveCommand = "save ";

    /// <summary>The files it writes into the run's folder.</summary>
    public const string RecordingFile = "perf.data", SymbolsFile = "kallsyms";

    /// <summary>Records, saves when told, and returns the process's exit code.</summary>
    /// <param name="arguments">The game's process and the scratch file, after <see cref="Flag"/>.</param>
    /// <returns>0 once saved.</returns>
    /// <exception cref="ArgumentException">The arguments are not a process and a file.</exception>
    /// <exception cref="InvalidOperationException">It was not started by pkexec, or its input closed before it was told to save.</exception>
    public static int Run(IReadOnlyList<string> arguments)
    {
        if (arguments.Count != 2 || !int.TryParse(arguments[0], NumberStyles.None, CultureInfo.InvariantCulture, out int game))
            throw new ArgumentException($"The helper is started as: {Flag} <game's process> <scratch file>");
        string scratch = arguments[1];
        uint player = uint.Parse(Environment.GetEnvironmentVariable("PKEXEC_UID")
            ?? throw new InvalidOperationException("The helper is started by pkexec, which says who asked for it (PKEXEC_UID)."),
            CultureInfo.InvariantCulture);
        uint group = Native.GroupOf(player);

        try
        {
            string? run;
            PerfRecorder recorder;
            using (var data = new FileStream(scratch, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 1 << 20))
            {
                GiveTo(scratch, player, group);
                recorder = new PerfRecorder(game, data);
                using (recorder)
                {
                    recorder.Start(ProcSnapshot.Records().Prepend(PerfRecords.KernelMmap(ProcSnapshot.KernelText())));
                    Say(RecordingLine);
                    run = Console.ReadLine();
                    recorder.Stop();
                }

                if (run is null || !run.StartsWith(SaveCommand, StringComparison.Ordinal))
                    throw new InvalidOperationException(run is null ? "The launcher went away while recording." : $"The helper was told \"{run}\", not to save.");
                run = run[SaveCommand.Length..];

                string recording = Path.Combine(run, RecordingFile);
                data.Position = 0;
                PerfDataFile.Write(recording, recorder.Ids, recorder.CpuCount, data,
                    ["SuperMetroidRebirthDiagnostic", Flag, game.ToString(CultureInfo.InvariantCulture)]);
                GiveTo(recording, player, group);
            }

            string symbols = Path.Combine(run, SymbolsFile);
            using (FileStream from = File.OpenRead("/proc/kallsyms"), to = File.Create(symbols))
                from.CopyTo(to);
            GiveTo(symbols, player, group);
        }
        finally
        {
            File.Delete(scratch);
        }

        Say(SavedLine);
        return 0;
    }

    /// <summary>Gives a file the helper made to the player, whose folder it is in.</summary>
    private static void GiveTo(string path, uint player, uint group)
    {
        if (Native.ChangeOwner(path, player, group) != 0)
            throw Native.Fail($"Giving {path} to user {player}");
    }

    /// <summary>Says a line to the launcher.</summary>
    private static void Say(string line)
    {
        Console.Out.WriteLine(line);
        Console.Out.Flush();
    }
}
