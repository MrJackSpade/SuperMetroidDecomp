using System.Runtime.InteropServices;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Engine;

namespace SuperMetroid.RebirthAssets;

/// <summary>
/// Makes the assets of Super Metroid Rebirth, the Godot game, from the player's own ROM. The game ships with none: on
/// a computer it ships with this program beside it, and when it finds no assets of this program's version it asks the
/// player for their ROM and runs this to make them. The Android game makes its own on the device, by the same door
/// (<see cref="AssetExtraction.Engine.RebirthAssets"/>).
/// </summary>
/// <remarks>
/// <para>
/// Usage: <c>SuperMetroidRebirthAssets --version</c> prints the version of the extractor, which tells the assets it
/// makes from another build's. <c>SuperMetroidRebirthAssets &lt;rom&gt; &lt;assets folder&gt;</c> makes the assets
/// into the folder, printing each report of its progress as one line of JSON (the fields of
/// <see cref="RebirthAssetsProgress"/>). The ROM is read and never changed.
/// </para>
/// <para>
/// The game that runs it holds its input open: when that closes, because the game went away, the making is given up
/// and the program ends. What a making leaves half-done is removed by the next.
/// </para>
/// <para>
/// It exits with 0 when the assets are made; with <see cref="NotTheRom"/>, its error a line for the player alone, when
/// the file is not the supported ROM (#4672); with 1 and the whole failure on any other.
/// </para>
/// </remarks>
internal static partial class Program
{
    /// <summary>Keeps Windows from putting up a dialog over an unhandled failure: the failure is printed and returned.</summary>
    [LibraryImport("kernel32.dll")]
    private static partial uint SetErrorMode(uint errorMode);

    /// <summary>The exit code that says the file given is not the supported ROM.</summary>
    private const int NotTheRom = 4;

    /// <summary>Makes the assets behind the no-dialog process boundary and returns a failing exit code on error.</summary>
    private static int Main(string[] args)
    {
        if (OperatingSystem.IsWindows())
            _ = SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args is ["--version"])
            {
                Console.WriteLine(AssetExtraction.Engine.RebirthAssets.Version);
                return 0;
            }

            if (args.Length != 2)
            {
                Console.Error.WriteLine("Usage: SuperMetroidRebirthAssets --version | SuperMetroidRebirthAssets <rom> <assets folder>");
                return 2;
            }

            new Thread(EndWhenTheGameGoes) { IsBackground = true, Name = "Game watch" }.Start();
            AssetExtraction.Engine.RebirthAssets.Make(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), new Reports(), refuseCopies: false);
            return 0;
        }
        catch (Exception exception)
        {
            for (Exception? cause = exception; cause is not null; cause = cause.InnerException)
            {
                if (cause is AssetExtraction.Cartridge.UnsupportedCartridgeException notTheRom)
                {
                    Console.Error.WriteLine(notTheRom.Message);
                    return NotTheRom;
                }
            }

            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    /// <summary>Waits for the game to close this program's input, and then ends the program.</summary>
    private static void EndWhenTheGameGoes()
    {
        try
        {
            _ = Console.In.ReadToEnd();
            Console.Error.WriteLine("The game that asked for the assets went away; the making is given up.");
            Environment.Exit(3);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            Environment.Exit(1);
        }
    }

    /// <summary>Prints each report of the making as a line of JSON. The reports come one at a time.</summary>
    private sealed class Reports : IProgress<RebirthAssetsProgress>
    {
        /// <inheritdoc />
        public void Report(RebirthAssetsProgress value) => Console.WriteLine(JsonSerializer.Serialize(value, ProgressJson.Default.RebirthAssetsProgress));
    }
}

/// <summary>The JSON of a report of the making, generated when this is built: the extractor is also compiled ahead of time (#4778).</summary>
[System.Text.Json.Serialization.JsonSerializable(typeof(RebirthAssetsProgress))]
internal sealed partial class ProgressJson : System.Text.Json.Serialization.JsonSerializerContext;
