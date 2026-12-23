// Installs the reviewed read-only observation hook in a pinned private Snes9x clone.
//
//   dotnet run Tests/Tools/SmvNativeCapture/Instrument.cs -- <Snes9x source folder>
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

return Instrument.Start(args);

/// <summary>The program: patches Snes9x's source so that the capture is told of the cartridge's own boundaries as it runs.</summary>
internal static class Instrument
{
    /// <summary>The hook as first installed: C++ that tells of the main loop's two ends, the controller read's two and the wait for a frame.</summary>
    private const string BoundaryHookV1 =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)))\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";
    /// <summary>The C++ condition that the processor is entering the cartridge's message box routine.</summary>
    private const string MessageBoxCondition = "(Registers.PB == 0x85 && Registers.PCw == 0x8080)";
    /// <summary>The hook's second form, which tells of a message box opening as well.</summary>
    private const string BoundaryHookV2 =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)) ||\n"
        + "            " + MessageBoxCondition + ")\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";
    /// <summary>The C++ condition that the processor is leaving the message box routine.</summary>
    private const string MessageBoxReturnCondition = "(Registers.PB == 0x85 && Registers.PCw == 0x80ba)";
    /// <summary>The hook as it is installed now, its third form, which tells of a message box closing too.</summary>
    private const string BoundaryHook =
        "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||\n"
        + "            (Registers.PB == 0x80 && (Registers.PCw == 0x9496 || Registers.PCw == 0x9459 || Registers.PCw == 0x8338)) ||\n"
        + "            " + MessageBoxCondition + " ||\n"
        + "            " + MessageBoxReturnCondition + ")\n"
        + "            RidleyObserveBoundary(Registers.PBPC);\n";

    /// <summary>Win32 SetErrorMode: keeps Windows from putting up a dialog over a failure.</summary>
    /// <param name="mode">Bits for the failures Windows is to say nothing of: 1 critical errors, 2 crashes, 0x8000 files not found.</param>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Patches the source and gives the exit code: 0, or 1 for an error, which is printed whole.</summary>
    /// <param name="args">The folder of the Snes9x source, and nothing else.</param>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args.Length != 1)
                throw new ArgumentException("usage: dotnet run Tests/Tools/SmvNativeCapture/Instrument.cs -- <Snes9x source folder>");
            Install(args[0]);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>A source file's text, every end of line "\n"; its bytes kept as they are.</summary>
    /// <param name="path">The file, read a byte a character, so that writing it back changes none it did not mean to.</param>
    private static string Read(string path) => File.ReadAllText(path, Encoding.Latin1).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

    /// <summary>A source file written with the system's own ends of line.</summary>
    /// <param name="path">The file, written over.</param>
    /// <param name="text">Its text as <see cref="Read"/> gave it and it was changed, every end of line "\n".</param>
    private static void Write(string path, string text) => File.WriteAllText(path, text.Replace("\n", Environment.NewLine, StringComparison.Ordinal), Encoding.Latin1);

    /// <summary>How many times a part stands in a text, none overlapping another: a patch is made only where there is one.</summary>
    /// <param name="text">The text looked through.</param>
    /// <param name="part">What is looked for, letter for letter; not empty.</param>
    private static int Count(string text, string part)
    {
        int count = 0;
        for (int at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    /// <summary>
    /// Brings the source to the hook's present form from whichever it has, or from none, adds the trace of instructions, and
    /// mends what the present compiler refuses. Run again on a source so patched it changes nothing.
    /// </summary>
    /// <param name="source">The folder of a clone of Snes9x at the one revision the patches are for; any other is an error.</param>
    private static void Install(string source)
    {
        var start = new ProcessStartInfo("git") { UseShellExecute = false, RedirectStandardOutput = true };
        foreach (string argument in new[] { "-C", source, "rev-parse", "HEAD" })
            start.ArgumentList.Add(argument);
        using (Process git = Process.Start(start) ?? throw new InvalidOperationException("git could not be started."))
        {
            string sha = git.StandardOutput.ReadToEnd().Trim();
            git.WaitForExit();
            if (git.ExitCode != 0)
                throw new InvalidOperationException($"git rev-parse failed ({git.ExitCode}).");
            if (sha != "913b75d07c6e8d54e966e2c4a79d7c55428007df")
                throw new InvalidOperationException("Use the pinned Snes9x 1.60 source revision");
        }
        string path = Path.Combine(source, "cpuexec.cpp");
        string text = Read(path);
        if (!text.Contains("RidleyObserveBoundary", StringComparison.Ordinal))
        {
            const string declaration = "static inline void S9xReschedule (void);";
            const string instruction = "\t\tuint8\t\t\t\tOp;";
            if (Count(text, declaration) != 1 || Count(text, instruction) != 1)
                throw new InvalidDataException("Unexpected CPU execution source layout");
            text = text.Replace(declaration, declaration + "\nextern void RidleyObserveBoundary(unsigned pc);", StringComparison.Ordinal);
            text = text.Replace(instruction, BoundaryHook + instruction, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains(MessageBoxCondition, StringComparison.Ordinal))
        {
            // Revision two also observes MessageBox_Routine entry ($85:8080). Its frame proves how many lag frames the
            // dispatch spent before the box's own controller reads.
            if (Count(text, BoundaryHookV1) != 1)
                throw new InvalidDataException("Unexpected instrumented boundary hook");
            text = text.Replace(BoundaryHookV1, BoundaryHookV2, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains(MessageBoxReturnCondition, StringComparison.Ordinal))
        {
            // Revision three also observes MessageBox_Routine's common return ($85:80BA). A dispatch can keep running after
            // the box closes (a save writes SRAM), so only this frame separates the box's own frames from the dispatch's
            // later lag frames.
            if (Count(text, BoundaryHookV2) != 1)
                throw new InvalidDataException("Unexpected revision-two boundary hook");
            text = text.Replace(BoundaryHookV2, BoundaryHook, StringComparison.Ordinal);
            Write(path, text);
        }
        if (!text.Contains("RidleyObserveInstruction", StringComparison.Ordinal))
        {
            // Optional execution trace: a single flag test per instruction when inactive.
            const string declaration = "extern void RidleyObserveBoundary(unsigned pc);";
            const string boundary = "        if ((Registers.PB == 0x82 && (Registers.PCw == 0x8948 || Registers.PCw == 0x897a)) ||";
            if (Count(text, declaration) != 1 || Count(text, boundary) != 1)
                throw new InvalidDataException("Unexpected instrumented CPU execution source layout");
            text = text.Replace(declaration, declaration + "\nextern bool RidleyTraceActive;\nextern void RidleyObserveInstruction(unsigned pc);", StringComparison.Ordinal);
            text = text.Replace(boundary, "        if (RidleyTraceActive)\n            RidleyObserveInstruction(Registers.PBPC);\n" + boundary, StringComparison.Ordinal);
            Write(path, text);
        }
        // Current MSVC requires associative-container comparators to be const.
        (string File, string Original, string Replacement)[] changes =
        [
            ("conffile.cpp", "section_then_key_less::operator()(const ConfigEntry &a, const ConfigEntry &b) {", "section_then_key_less::operator()(const ConfigEntry &a, const ConfigEntry &b) const {"),
            ("conffile.h", "bool operator()(const ConfigEntry &a, const ConfigEntry &b);", "bool operator()(const ConfigEntry &a, const ConfigEntry &b) const;"),
            ("conffile.h", "bool operator()(const ConfigEntry &a, const ConfigEntry &b){", "bool operator()(const ConfigEntry &a, const ConfigEntry &b) const{"),
        ];
        foreach ((string file, string original, string replacement) in changes)
        {
            string changed = Path.Combine(source, file);
            string content = Read(changed);
            if (content.Contains(original, StringComparison.Ordinal))
            {
                if (Count(content, original) != 1)
                    throw new InvalidDataException("Ambiguous compiler compatibility patch");
                Write(changed, content.Replace(original, replacement, StringComparison.Ordinal));
            }
            else if (!content.Contains(replacement, StringComparison.Ordinal))
                throw new InvalidDataException("Unexpected configuration comparator source");
        }
    }
}
