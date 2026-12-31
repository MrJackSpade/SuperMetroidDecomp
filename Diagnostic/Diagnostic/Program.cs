using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SuperMetroid.RebirthDiagnostic;

/// <summary>
/// The frame-time diagnostic shipped beside the desktop game, on Windows (#4907) and Linux (#5893). It starts the
/// diagnostic's own build of the game beside it, <c>SuperMetroidRebirthDemos</c> (Diagnostic/Desktop), as the run it
/// works around (<c>--diagnose-hosted</c>), whose window shows every step: it starts recording the CPU
/// (<see cref="IRecording"/>, each system's own, which asks once for the rights it needs) and tells the game to begin, and
/// the game plays every demo, nothing pressed reaching it, timing every frame. Once the game says its play is over and its
/// frame times are written, it saves the recording, cut down to the game's own thread switches, and packs the frame times
/// and the recording into parts small enough to send (<see cref="ReportPacker"/>) in the run's folder's <c>send</c>; the
/// game shows that folder and closes.
/// </summary>
/// <remarks>
/// It exits with 0 once the game has closed after it is done, and with 1 and the whole failure on any other end, which
/// the game shows too while it is still open. A recording still running at a failure is cancelled. On Linux, started with
/// <see cref="RecordingHelper.Flag"/>, it is the recording itself, run as root (<see cref="RecordingHelper"/>).
/// </remarks>
internal static partial class Program
{
    /// <summary>Keeps Windows from putting up a dialog over an unhandled failure: the failure is printed and returned.</summary>
    /// <param name="errorMode">The failures no dialog is put up over, a bit each.</param>
    /// <returns>What they were before.</returns>
    [LibraryImport("kernel32.dll")]
    private static partial uint SetErrorMode(uint errorMode);

    /// <summary>What the diagnostic's build says, before its folder, once its play is over: its DiagnosticHost.PlayedLine.</summary>
    private const string PlayedLine = "[diagnostic] played ";

    /// <summary>The folder within the run's folder the parts to send are written into.</summary>
    private const string SendFolder = "send";

    /// <summary>The diagnostic's own build of the game, beside this one, as each system names its programs.</summary>
    private static string Game => OperatingSystem.IsWindows()
        ? "SuperMetroidRebirthDemos.exe"
        : RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X64 => "SuperMetroidRebirthDemos.x86_64",
            Architecture.Arm64 => "SuperMetroidRebirthDemos.arm64",
            var other => throw new PlatformNotSupportedException($"No diagnostic's build is made for {other}."),
        };

    /// <summary>Runs the diagnostic, or the recording helper, behind the no-dialog process boundary; a failing exit code on error.</summary>
    /// <param name="arguments">Nothing, or the helper's flag and its arguments.</param>
    private static int Main(string[] arguments)
    {
        if (OperatingSystem.IsWindows())
            _ = SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            return arguments.Length > 0 && arguments[0] == RecordingHelper.Flag
                ? RecordingHelper.Run(arguments[1..])
                : Run();
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Starts the diagnostic's build of the game, records while it plays, and packs what is to be sent.</summary>
    /// <returns>The program's exit code: 0 once the game has closed after it is done, 1 for a failure while it was open, which it is told of.</returns>
    /// <exception cref="FileNotFoundException">The diagnostic's build is not beside this one.</exception>
    private static int Run()
    {
        string folder = AppContext.BaseDirectory;
        string gamePath = Path.Combine(folder, Game);
        if (!File.Exists(gamePath))
            throw new FileNotFoundException($"The diagnostic's build of the game is not beside it: {gamePath}", gamePath);
        var start = new ProcessStartInfo(gamePath) { WorkingDirectory = folder, UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true };
        start.ArgumentList.Add("--diagnose-hosted");
        using Process game = Process.Start(start) ?? throw new InvalidOperationException($"{gamePath} could not be started.");

        // The game's output is read as it comes, so that it never waits on a full pipe, and its played line kept.
        string? played = null;
        using var playedOrGone = new ManualResetEventSlim();
        game.OutputDataReceived += (_, line) =>
        {
            if (line.Data is null)
            {
                playedOrGone.Set();
                return;
            }

            Console.WriteLine(line.Data);
            if (line.Data.StartsWith(PlayedLine, StringComparison.Ordinal))
            {
                played = line.Data[PlayedLine.Length..];
                playedOrGone.Set();
            }
        };
        game.BeginOutputReadLine();

        try
        {
            Tell(game, "step starting");
            using IRecording recording = IRecording.Start(folder, game.Id);
            Tell(game, "begin");
            playedOrGone.Wait();
            string run = played ?? throw new InvalidOperationException("The game closed before its demos were over.");

            IReadOnlyList<string> recorded = recording.Save(run, step => Tell(game, $"step {step}"));

            string send = Path.Combine(run, SendFolder);
            Directory.CreateDirectory(send);
            int told = -1;
            ReportPacker.Pack(run, recorded, send, done =>
            {
                int percent = (int)(done * 100);
                if (percent == told)
                    return;
                told = percent;
                Tell(game, $"step packing {percent}");
            });
            foreach (string file in recorded)
                File.Delete(file);

            Tell(game, $"done {send}");
            game.WaitForExit();
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            if (!game.HasExited)
                Tell(game, $"failed {exception.Message.ReplaceLineEndings(" ")}");
            return 1;
        }
    }

    /// <summary>Tells the game a line of the host's.</summary>
    /// <param name="game">The diagnostic's build, still open, whose input the line goes to.</param>
    /// <param name="line">What it is told, as "begin" or "step saving".</param>
    private static void Tell(Process game, string line)
    {
        game.StandardInput.WriteLine(line);
        game.StandardInput.Flush();
    }
}
