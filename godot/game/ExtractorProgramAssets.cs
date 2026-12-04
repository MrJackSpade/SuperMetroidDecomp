#if !GODOT_ANDROID
using System.Diagnostics;
using System.Text.Json;
using Engine.Content;
using Godot;

namespace Game;

/// <summary>
/// Makes this game's assets from the player's own ROM on a computer, by running the asset extractor's program that
/// ships beside the game (<c>SuperMetroidRebirthAssets</c>). The game carries nothing of the extractor: it starts the
/// program, reads its reports line by line and shows them on the setup screen. The program ends itself if the game
/// goes away while it works.
/// </summary>
public sealed class ExtractorProgramAssets : ExtractorAssets
{
    /// <summary>The program's version, asked of it once.</summary>
    private readonly Lazy<string> _version = new(() => AskVersion());

    /// <inheritdoc/>
    public override string Version => _version.Value;

    /// <summary>The extractor's program, beside the game's executable.</summary>
    private static string Program
    {
        get
        {
            string folder = Path.GetDirectoryName(OS.GetExecutablePath())
                ?? throw new InvalidOperationException("The game's executable has no folder.");
            string program = Path.Combine(folder, OperatingSystem.IsWindows() ? "SuperMetroidRebirthAssets.exe" : "SuperMetroidRebirthAssets");
            if (!File.Exists(program))
                throw new FileNotFoundException($"The program that makes the game's assets is not beside the game: {program}", program);
            return program;
        }
    }

    /// <inheritdoc/>
    public override void Make(string source, string folder, IProgress<MakingProgress> steps)
    {
        var bar = new Bar(steps);
        using Process program = Start(source, folder);
        System.Threading.Tasks.Task<string> errors = program.StandardError.ReadToEndAsync();
        while (program.StandardOutput.ReadLine() is { } line)
        {
            Report report = JsonSerializer.Deserialize<Report>(line)
                ?? throw new InvalidDataException($"The asset program printed a line that is no report: {line}");
            bar.Report(report.Doing, report.Read, report.ToRead, report.Part, report.Parts, report.Files);
        }

        program.WaitForExit();
        if (program.ExitCode != 0)
            throw new InvalidOperationException($"The asset program failed (exit code {program.ExitCode}).\n{errors.Result}");
    }

    /// <summary>Asks the program which version of the extractor it is.</summary>
    private static string AskVersion()
    {
        using Process program = Start("--version");
        System.Threading.Tasks.Task<string> errors = program.StandardError.ReadToEndAsync();
        string version = program.StandardOutput.ReadToEnd().Trim();
        program.WaitForExit();
        if (program.ExitCode != 0 || version.Length == 0)
            throw new InvalidOperationException($"The asset program did not say its version (exit code {program.ExitCode}).\n{errors.Result}");
        return version;
    }

    /// <summary>
    /// Starts the program with <paramref name="arguments"/>, its output read by the game, and its input held open for
    /// as long as the game keeps it: the program ends itself when that closes.
    /// </summary>
    private static Process Start(params string[] arguments)
    {
        var start = new ProcessStartInfo(Program)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        return Process.Start(start) ?? throw new InvalidOperationException($"The asset program could not be started: {start.FileName}");
    }

    /// <summary>One of the program's reports, as it prints them: one a line.</summary>
    private sealed record Report(string Doing, int Read, int ToRead, int Part, int Parts, int Files);
}
#endif
