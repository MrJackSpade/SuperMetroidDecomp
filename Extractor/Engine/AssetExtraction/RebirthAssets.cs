using System.Globalization;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Makes the assets of Super Metroid Rebirth, the Godot game, from the player's own ROM: the one door by which the
/// program beside the Windows game and the Android game itself have them made.
/// </summary>
/// <remarks>
/// Everything behind the door runs in the invariant culture (<see cref="InvariantCulture"/>), whatever the
/// player's own is: what the extractor writes is the same on every machine.
/// </remarks>
public static partial class RebirthAssets
{
    /// <summary>
    /// Makes the assets from the ROM at <paramref name="rom"/> into the folder <paramref name="assets"/>, telling
    /// <paramref name="progress"/> how far it has come each time that changes. The ROM is read and never changed.
    /// </summary>
    /// <remarks>
    /// What the folder held is removed first, and the assets are written straight into it: a making that fails or is cut
    /// short leaves a part of them there, and whoever asked for them keeps note of whether they were finished. They are
    /// never written elsewhere and moved into place: Windows refuses to move a folder while any program, a virus scanner
    /// say, has a file in it open.
    /// </remarks>
    /// <param name="rom">The ROM file.</param>
    /// <param name="assets">The folder the game reads its assets from.</param>
    /// <param name="progress">Told how far the making has come, one report at a time, from whichever thread did the work.</param>
    /// <param name="refuseCopies">
    /// Whether the making fails on a picture drawn twice, with an error naming both (#1635, #4749): true where the
    /// extractor is worked on, false in the games, which make their assets on the player's machine and are spared the cost.
    /// </param>
    public static void Make(string rom, string assets, IProgress<RebirthAssetsProgress> progress, bool refuseCopies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rom);
        ArgumentException.ThrowIfNullOrWhiteSpace(assets);
        ArgumentNullException.ThrowIfNull(progress);
        assets = Path.TrimEndingDirectorySeparator(Path.GetFullPath(assets));
        if (Directory.Exists(assets))
            Directory.Delete(assets, recursive: true);
        var tally = new Tally(progress);
        using (new InvariantCulture())
            EngineAssetWriter.Write(rom, assets, tally, tally.Step, tally.Wrote, refuseCopies);
    }

    /// <summary>
    /// The words the game's setup shows while it has the assets made, in every language the assets are made in (#4834):
    /// each language's words by name, by the language's name, in the order of their names, each language's locale with
    /// them. The setup shows them before there are any assets to read words from.
    /// </summary>
    /// <exception cref="InvalidDataException">A translation the extractor carries lacks one of the setup's words, or has one the English has not.</exception>
    public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> SetupWords()
    {
        using var culture = new InvariantCulture();
        var languages = new SortedDictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        foreach ((string language, SortedDictionary<string, string> words) in EngineAssetWriter.SetupWordsByLanguage())
            languages.Add(language, words);
        return languages;
    }

    /// <summary>The name, among the setup's words (<see cref="SetupWords"/>), of the words that say why <paramref name="refusal"/> refused the file.</summary>
    /// <param name="refusal">The error the ROM was turned away with, which says what was wrong with it.</param>
    public static string RefusalWords(Cartridge.UnsupportedCartridgeException refusal)
    {
        using var culture = new InvariantCulture();
        return EngineAssetWriter.RefusalWords(refusal);
    }

    /// <summary>
    /// What tells the assets one extractor makes from another's (#4566): the identity of this code and of the shared
    /// library it decodes the cartridge with, with the encoder and generators they run, and of the old game's code they
    /// read their definitions from, as their tokens are, and of the data the shared library carries in itself, byte for
    /// byte. Assets made under another are to be made again. It is the same for the same code however it is built: an
    /// assembly's own identity changes with every build of it.
    /// </summary>
    public static string Version { get; } =
        $"{CodeIdentity.Value} {AssetExtraction.CodeIdentity.Value} {Core.CodeIdentity.Value} {CarriedData()}";

    /// <summary>
    /// The SHA-256, in hexadecimal, of the names and bytes of every resource the shared library and this one carry in
    /// themselves: the shared library's data and this one's translations (#4834).
    /// </summary>
    private static string CarriedData()
    {
        var hash = new Sha256Hash();
        foreach (System.Reflection.Assembly carrier in (System.Reflection.Assembly[])[typeof(DecodedCartridge).Assembly, typeof(RebirthAssets).Assembly])
        {
            foreach (string name in carrier.GetManifestResourceNames().Order(StringComparer.Ordinal))
            {
                hash.Append(System.Text.Encoding.UTF8.GetBytes(name + "\0"));
                using Stream resource = carrier.GetManifestResourceStream(name) ?? throw new InvalidOperationException($"The extractor's resource {name} could not be opened.");
                using var bytes = new MemoryStream();
                resource.CopyTo(bytes);
                hash.Append(bytes.ToArray());
            }
        }

        return Convert.ToHexStringLower(hash.Finish());
    }

    /// <summary>
    /// The invariant culture as the current one while it is held, the caller's put back after, as it is held behind every
    /// door that runs the extractor's code. What the extractor writes is read by the game in the invariant culture, so a
    /// player's own culture may change none of it: in Norwegian, a negative number is written with a minus sign the game
    /// cannot read (#5215). The culture flows to every thread and task the work starts, and the extractor's own statics
    /// are first reached behind a door, so they are made in it too.
    /// </summary>
    private readonly ref struct InvariantCulture : IDisposable
    {
        /// <summary>The culture that was current before, put back when this is let go.</summary>
        private readonly CultureInfo _caller;

        /// <summary>Makes the invariant culture the current one.</summary>
        public InvariantCulture()
        {
            _caller = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        }

        /// <summary>Puts the caller's culture back.</summary>
        public void Dispose() => CultureInfo.CurrentCulture = _caller;
    }

    /// <summary>
    /// Keeps how far a making has come and tells its watcher each time that changes, one report at a time however
    /// many threads are at work. It is the listener the writing names its parts to.
    /// </summary>
    /// <param name="progress">The watcher, told from whichever thread made the change.</param>
    private sealed partial class Tally(IProgress<RebirthAssetsProgress> progress) : IProgress<string>
    {
        /// <summary>Taken around each change and its report.</summary>
        private readonly Lock _gate = new();
        /// <summary>The name of the part begun last; empty until the first is.</summary>
        private string _doing = "";
        /// <summary>How many parts and steps have begun.</summary>
        private int _part;
        /// <summary>The most files said to have been written so far.</summary>
        private int _files;

        /// <summary>Takes the part of the writing now starting.</summary>
        /// <param name="value">The part's name.</param>
        public void Report(string value)
        {
            lock (_gate)
            {
                _doing = value;
                _part++;
                Tell();
            }
        }

        /// <summary>Takes a step of the writing that begins no part (<see cref="EngineAudio.Steps"/>).</summary>
        internal void Step()
        {
            lock (_gate)
            {
                _part++;
                // A step taken before the first part is begun is told with that part: there are no words for it yet.
                if (_doing.Length > 0)
                    Tell();
            }
        }

        /// <summary>Takes how many files have been written.</summary>
        /// <param name="files">The count as it stood when it was given, which may come after a later one.</param>
        internal void Wrote(int files)
        {
            lock (_gate)
            {
                // A picture's file written again tells the count as it was when it was given, which others may be past.
                _files = Math.Max(_files, files);
                Tell();
            }
        }

        /// <summary>Tells the watcher how far the making has come; called with the gate held.</summary>
        private void Tell() => progress.Report(new RebirthAssetsProgress { Doing = _doing, Part = _part, Parts = EngineAssetWriter.PartCount, Files = _files });
    }
}
