// Makes the Android build template a Godot project of the repository exports from (its .rebirth-engine/android_source.zip,
// which its Android presets name): Godot's own, with the game's Android engine in it in place of Godot's (#4796, #4818),
// the classes of the Java library built with it in place of Godot's (#5245), so the engine and the Java it calls are of
// one branch, and the game's activity started once (singleTask). An Android export is never built on Godot's own engine:
// the game, its diagnostic and its checks run on the engine players get. See Docs/releases.md.
//
// The engine is the release of our fork that release.txt beside this file names, its files checked against engine.sha256
// there, and the profile it was built with checked to be the repository's own (rebirth.gdbuild), so the engine leaves out
// only what the game does not use. A template half made is not left for an export to build from.
//
//   dotnet run --file Tools/AndroidEngine/BuildTemplate.cs -- <Godot's android_source.zip> <the template to write>
using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

return BuildTemplate.Start(args);

/// <summary>Puts the game's Android engine, and how its activity starts, into Godot's Android build template.</summary>
internal static class BuildTemplate
{
    /// <summary>The fork.</summary>
    private const string Fork = "MrJackSpade/godot";

    /// <summary>
    /// The fork's release of the engine the branch builds on, as release.txt beside this file names it: the one name the
    /// release's tools read too, beside the sums it is checked against (#5341).
    /// </summary>
    private static readonly string Release = File.ReadAllText(Path.Combine(Folder(), "release.txt")).Trim();

    /// <summary>The profile the engine was built with, beside its libraries in the release.</summary>
    private const string Profile = "rebirth.gdbuild";

    /// <summary>The library package of the template the release's files go into.</summary>
    private const string Package = "libs/release/godot-lib.template_release.aar";

    /// <summary>
    /// The release's files the package takes, by the entries they replace: the engine's libraries for arm64, and the classes
    /// of the Java library built from the engine's branch, which the engine calls (#5245).
    /// </summary>
    private static readonly Dictionary<string, string> InPackage = new(StringComparer.Ordinal)
    {
        ["jni/arm64-v8a/libgodot_android.so"] = "libgodot_android.so",
        ["jni/arm64-v8a/libc++_shared.so"] = "libc++_shared.so",
        ["classes.jar"] = "classes.jar",
    };

    /// <summary>
    /// The template's manifest, and how it starts the game's activity: Godot's singleInstancePerTask gives a launcher that
    /// starts it with FLAG_ACTIVITY_MULTIPLE_TASK (the AYN Thor's does) a second copy, whose engine tears the running
    /// game's down; singleTask runs one at a time, and the launcher brings it back.
    /// </summary>
    private const string Manifest = "src/main/AndroidManifest.xml";

    /// <summary>The manifest's words that say how the activity starts: Godot's, and those put in their place.</summary>
    private const string GodotLaunch = "android:launchMode=\"singleInstancePerTask\"", GameLaunch = "android:launchMode=\"singleTask\"";

    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>Makes the template; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">Godot's <c>android_source.zip</c>, and the template to write.</param>
    /// <returns>The program's exit code: 0 when it is made, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            if (args.Length != 2)
                throw new ArgumentException("Give Godot's android_source.zip and the template to write.");
            Build(args[0], args[1]);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Fetches the engine, puts it in the template and writes that, or on a failure removes what stood at its path.</summary>
    /// <param name="source">The path of Godot's own template.</param>
    /// <param name="output">The path of the one written, whose folder is made where there is none.</param>
    private static void Build(string source, string output)
    {
        string engine = Path.Combine(Path.GetTempPath(), $"rebirth-android-engine-{Environment.ProcessId}");
        Directory.CreateDirectory(engine);
        try
        {
            Dictionary<string, byte[]> ours = Fetch(engine);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
            try
            {
                var swap = new Swap(ours);
                byte[] template = Rewrite(File.ReadAllBytes(source), swap.Replace);
                swap.Check();
                File.WriteAllBytes(output, template);
                Console.WriteLine($"Android build template written to {output}: {string.Join(", ", InPackage.Values)} from {Release}, the game's activity singleTask.");
            }
            catch
            {
                // A half-made template is not left for an export to build from; the failure goes on as it was.
                File.Delete(output);
                throw;
            }
        }
        finally
        {
            Directory.Delete(engine, recursive: true);
        }
    }

    /// <summary>Downloads the engine's release into <paramref name="folder"/> and gives the files the package takes, every file checked.</summary>
    /// <param name="folder">A folder of this run's own, there already.</param>
    /// <returns>Each file's bytes, by its name in the release.</returns>
    /// <exception cref="InvalidDataException">A file is not the one its sum was kept of, or the engine was built with another profile.</exception>
    private static Dictionary<string, byte[]> Fetch(string folder)
    {
        string[] names = [.. InPackage.Values, Profile];
        var download = new ProcessStartInfo("gh") { UseShellExecute = false, RedirectStandardError = true };
        foreach (string argument in (string[])["release", "download", Release, "--repo", Fork, "--dir", folder, "--clobber"])
            download.ArgumentList.Add(argument);
        foreach (string name in names)
        {
            download.ArgumentList.Add("--pattern");
            download.ArgumentList.Add(name);
        }

        using Process process = Process.Start(download) ?? throw new InvalidOperationException("gh could not be started.");
        string errors = process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"gh could not download {Release} from {Fork} ({process.ExitCode}): {errors}");

        Dictionary<string, string> sums = File.ReadAllLines(Path.Combine(Folder(), "engine.sha256"))
            .Select(line => line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries))
            .ToDictionary(parts => parts[1].Trim().TrimStart('*'), parts => parts[0], StringComparer.Ordinal);
        foreach (string name in names)
        {
            string digest = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(folder, name))));
            if (!sums.TryGetValue(name, out string? kept) || kept != digest)
                throw new InvalidDataException($"{Release}'s {name} has the SHA-256 {digest}, not the {kept ?? "none"} that engine.sha256 keeps.");
        }

        if (!File.ReadAllBytes(Path.Combine(folder, Profile)).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(Folder(), Profile))))
            throw new InvalidDataException($"{Release} was built with another profile than Tools/AndroidEngine/{Profile}.");
        return InPackage.Values.ToDictionary(name => name, name => File.ReadAllBytes(Path.Combine(folder, name)), StringComparer.Ordinal);
    }

    /// <summary>What the template's entries become: the release's files in its library package, and its manifest's activity started once.</summary>
    /// <param name="ours">The release's files, by their names in it.</param>
    private sealed class Swap(Dictionary<string, byte[]> ours)
    {
        /// <summary>The entries of the library package replaced so far.</summary>
        private readonly List<string> _swapped = [];

        /// <summary>Whether the manifest has been come to.</summary>
        private bool _manifest;

        /// <summary>What an entry of the template becomes: itself, but for the library package and the manifest.</summary>
        /// <param name="name">The entry's path in the template.</param>
        /// <param name="data">What it holds.</param>
        /// <exception cref="InvalidDataException">The manifest does not say once how the activity starts.</exception>
        public byte[] Replace(string name, byte[] data)
        {
            if (name == Package)
            {
                return Rewrite(data, (inner, bytes) =>
                {
                    if (!InPackage.TryGetValue(inner, out string? file))
                        return bytes;
                    _swapped.Add(inner);
                    return ours[file];
                });
            }

            if (name != Manifest)
                return data;
            _manifest = true;
            string text = Encoding.UTF8.GetString(data);
            int launches = text.Split(GodotLaunch).Length - 1;
            if (launches != 1)
                throw new InvalidDataException($"The template's {Manifest} should set {GodotLaunch} once; it sets it {launches} times.");
            return Encoding.UTF8.GetBytes(text.Replace(GodotLaunch, GameLaunch, StringComparison.Ordinal));
        }

        /// <summary>Every file of the release went in once, and the manifest was there.</summary>
        public void Check()
        {
            if (!_swapped.Order(StringComparer.Ordinal).SequenceEqual(InPackage.Keys.Order(StringComparer.Ordinal)))
                throw new InvalidDataException($"The template's {Package} should hold each of {string.Join(", ", InPackage.Keys)} once; it held {string.Join(", ", _swapped)}.");
            if (!_manifest)
                throw new InvalidDataException($"The template has no {Manifest}.");
        }
    }

    /// <summary>The same archive, entry for entry with the same names, dates and storage, but for what <paramref name="replace"/> gives each.</summary>
    /// <param name="archive">A zip's bytes, or an Android library's, which is one.</param>
    /// <param name="replace">Gives what each entry is to hold, from its path and what it holds.</param>
    private static byte[] Rewrite(byte[] archive, Func<string, byte[], byte[]> replace)
    {
        using var input = new ZipArchive(new MemoryStream(archive), ZipArchiveMode.Read);
        var rebuilt = new MemoryStream();
        using (var output = new ZipArchive(rebuilt, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (ZipArchiveEntry entry in input.Entries)
            {
                byte[] data;
                using (Stream read = entry.Open())
                using (var copy = new MemoryStream())
                {
                    read.CopyTo(copy);
                    data = copy.ToArray();
                }

                bool stored = entry.CompressedLength == entry.Length;
                ZipArchiveEntry written = output.CreateEntry(entry.FullName, stored ? CompressionLevel.NoCompression : CompressionLevel.Optimal);
                written.LastWriteTime = entry.LastWriteTime;
                using Stream write = written.Open();
                write.Write(replace(entry.FullName, data));
            }
        }

        return rebuilt.ToArray();
    }

    /// <summary>This tool's folder, beside the engine's sums and profile.</summary>
    /// <param name="file">Left out: the compiler gives the path of the file that calls, which is this one.</param>
    private static string Folder([CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException($"{file} is in no folder.");
}
