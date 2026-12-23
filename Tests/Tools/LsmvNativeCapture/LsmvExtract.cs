// Validates an lsnes movie and writes its controller-1 frames as SNES $4218 words.
//
//   dotnet run Tests/Tools/LsmvNativeCapture/LsmvExtract.cs -- <movie> --rom <rom> --output <words file>
//
// The capture adapter replays these words exactly as lsnes does: one line per emulated frame, every controller poll inside
// that frame returning the line. Anything this model cannot reproduce faithfully is refused rather than approximated.
#:project ../SmvUpdates/SmvUpdates.csproj
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using SmvUpdates;

return LsmvExtract.Start(args);

/// <summary>The program: writes the buttons an lsnes movie holds on each frame as the words the console's controller port gives.</summary>
internal static class LsmvExtract
{
    /// <summary>Win32 SetErrorMode: keeps Windows from putting up a dialog over a failure.</summary>
    /// <param name="mode">Bits for the failures Windows is to say nothing of: 1 critical errors, 2 crashes, 0x8000 files not found.</param>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>
    /// Reads the movie, writes its words, two bytes a frame with the low one first, and prints how many there are. Gives the exit
    /// code: 0, or 1 for an error, which is printed whole.
    /// </summary>
    /// <param name="args">The movie, <c>--rom</c> with the ROM it was recorded on, and <c>--output</c> with the file to write.</param>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            string? movie = null, rom = null, output = null;
            for (int at = 0; at < args.Length; at++)
            {
                switch (args[at])
                {
                    case "--rom": rom = args[++at]; break;
                    case "--output": output = args[++at]; break;
                    default:
                        if (movie is not null || args[at].StartsWith("--", StringComparison.Ordinal))
                            throw new ArgumentException($"{args[at]} is no argument: give the movie, --rom and --output.");
                        movie = args[at];
                        break;
                }
            }
            if (movie is null || rom is null || output is null)
                throw new ArgumentException("usage: dotnet run Tests/Tools/LsmvNativeCapture/LsmvExtract.cs -- <movie> --rom <rom> --output <words file>");
            List<ushort> words = LsmvMovie.ReadFrames(movie, File.ReadAllBytes(rom));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
            var bytes = new byte[2 * words.Count];
            for (int at = 0; at < words.Count; at++)
                BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(2 * at), words[at]);
            File.WriteAllBytes(output, bytes);
            Console.WriteLine($"{words.Count} frames; movie sha256 {Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(movie)))}");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }
}
