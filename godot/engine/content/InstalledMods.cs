using System.IO.Compression;
using System.Text.RegularExpressions;

namespace Engine.Content;

/// <summary>
/// The mods installed in the game's own data (#4860): each a folder of files laid out as the assets tree is, with its
/// manifest (<c>mod.json</c>) at its top, unpacked from an archive or downloaded, and the list of them, in the player's
/// order with each switched on or off, in <c>installed.json</c> beside them, with the places the player added to find
/// mods in. They are installed, switched, ordered and taken
/// away only through the game, and nothing else writes where they lie, so the assets made again with an update leave
/// them as they are. The switched-on mods are laid over the assets (<see cref="ContentLibrary.LayOver"/>), the first over
/// the rest.
/// </summary>
/// <remarks>
/// A mod changes play unless every file it holds is one the game names as only look or sound
/// (<see cref="Core.GameDefinition.IsLookOrSound"/>): while play is held to the game's own, those mods are not laid.
/// </remarks>
public sealed partial class InstalledMods
{
    /// <summary>The manifest's name, at the top of a mod's archive and of its folder.</summary>
    public const string ManifestFile = "mod.json";

    /// <summary>The folder of the player's files the mods are installed in.</summary>
    public const string Folder = "mods";

    /// <summary>
    /// No mods, and none can be installed: what a session plays with that is no player's game, a recording's or a
    /// check's, so that it reads the game's own assets alone.
    /// </summary>
    public static InstalledMods None { get; } = new();

    /// <summary>The list of the mods installed, beside their folders.</summary>
    private const string ListFile = "installed.json";

    /// <summary>The folder a mod is unpacked into before it takes its place, beside their folders.</summary>
    private const string Staging = ".installing";

    /// <summary>The folder they are installed in, an absolute path.</summary>
    private readonly string _folder;

    /// <summary>Whether a file, by its path in a mod, is only look or sound.</summary>
    private readonly Func<string, bool> _isLookOrSound;

    private readonly List<InstalledMod> _mods = [];
    private readonly List<string> _sources = [];

    /// <summary>No mods, kept nowhere (<see cref="None"/>).</summary>
    private InstalledMods()
    {
        _folder = "";
        _isLookOrSound = static _ => false;
    }

    /// <summary>Whether mods can be installed here: not in <see cref="None"/>.</summary>
    public bool Installs => _folder.Length > 0;
    /// <summary>
    /// The mods installed in <paramref name="folder"/>, made if it is not there, each judged as changing play or not by
    /// <paramref name="isLookOrSound"/>.
    /// </summary>
    /// <exception cref="ContentException">The list or a mod's manifest cannot be read, or a mod listed has no folder.</exception>
    public InstalledMods(string folder, Func<string, bool> isLookOrSound)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentNullException.ThrowIfNull(isLookOrSound);
        _folder = Path.GetFullPath(folder);
        _isLookOrSound = isLookOrSound;
        Directory.CreateDirectory(_folder);
        string list = Path.Combine(_folder, ListFile);
        if (!File.Exists(list))
            return;
        var installed = new Rebirth.Values.InstalledModsData();
        Read(list, installed.Deserialize);
        foreach (Rebirth.Values.InstalledModData mod in installed.Mods)
            _mods.Add(Load(mod.Id, mod.On));
        _sources.AddRange(installed.Sources);
    }

    /// <summary>Each mod installed, in the player's order: the first is laid over the rest.</summary>
    public IReadOnlyList<InstalledMod> All => _mods;

    /// <summary>
    /// The folders to lay over the assets, first first: those of the mods switched on, in order, but for those that change
    /// play while <paramref name="playHeld"/>, as play is held to the game's own.
    /// </summary>
    public IReadOnlyList<string> Layers(bool playHeld) =>
        [.. _mods.Where(mod => mod.On && !(playHeld && mod.ChangesPlay)).Select(mod => mod.Folder)];

    /// <summary>
    /// Installs the mod <paramref name="fill"/> puts in the empty folder it is given, its manifest at the top: a mod's files
    /// downloaded, an archive unpacked, a sprite set made from a sheet. A mod of an id already installed takes its place,
    /// its place in the order and its being switched on or off kept; a new one goes last, switched on. Nothing is changed
    /// where the mod cannot be installed.
    /// </summary>
    /// <param name="fill">Puts the mod's files in the folder, each at <see cref="PlaceIn"/>, or unpacks it there (<see cref="Unpack"/>).</param>
    /// <returns>The mod installed.</returns>
    /// <exception cref="InvalidDataException">A file of it lies outside it, or its manifest is missing or wrong.</exception>
    public InstalledMod Install(Action<string> fill)
    {
        ArgumentNullException.ThrowIfNull(fill);
        string staging = Fresh(Staging);
        try
        {
            fill(staging);
            return Place(staging);
        }
        finally
        {
            if (Directory.Exists(staging))
                Directory.Delete(staging, recursive: true);
        }
    }

    /// <summary>
    /// Where the file <paramref name="path"/>, a path in a mod with '/' between its folders, lies in the mod's folder
    /// <paramref name="folder"/>, its folders made.
    /// </summary>
    /// <exception cref="InvalidDataException">The path leads outside the mod.</exception>
    public static string PlaceIn(string folder, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string top = Path.GetFullPath(folder);
        string file = Path.GetFullPath(Path.Combine(top, path));
        if (Path.IsPathRooted(path) || !file.StartsWith(top + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException($"The mod's {path} names a place outside the mod.");
        Directory.CreateDirectory(Path.GetDirectoryName(file) ?? top);
        return file;
    }

    /// <summary>The places the player added to find mods in, in the order they were added.</summary>
    public IReadOnlyList<string> Sources => _sources;

    /// <summary>Adds <paramref name="source"/> to the places mods are found in, last; one already there stays where it is.</summary>
    public void AddSource(string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        if (_sources.Contains(source, StringComparer.OrdinalIgnoreCase))
            return;
        _sources.Add(source);
        Save();
    }

    /// <summary>Takes <paramref name="source"/> away from the places mods are found in; the mods installed from it stay.</summary>
    /// <exception cref="KeyNotFoundException">It is not one of them.</exception>
    public void RemoveSource(string source)
    {
        if (_sources.RemoveAll(each => string.Equals(each, source, StringComparison.OrdinalIgnoreCase)) == 0)
            throw new KeyNotFoundException($"\"{source}\" is not a place mods are found in.");
        Save();
    }

    /// <summary>Takes the mod <paramref name="id"/> away, its folder with it.</summary>
    public void Uninstall(string id)
    {
        InstalledMod mod = Find(id);
        _mods.Remove(mod);
        Save();
        Directory.Delete(mod.Folder, recursive: true);
    }

    /// <summary>Switches the mod <paramref name="id"/> on or off.</summary>
    public void Switch(string id, bool on)
    {
        int at = _mods.IndexOf(Find(id));
        _mods[at] = _mods[at] with { On = on };
        Save();
    }

    /// <summary>Moves the mod <paramref name="id"/> <paramref name="by"/> places down the order, no further than its ends.</summary>
    public void Move(string id, int by)
    {
        InstalledMod mod = Find(id);
        int from = _mods.IndexOf(mod);
        int to = Math.Clamp(from + by, 0, _mods.Count - 1);
        _mods.RemoveAt(from);
        _mods.Insert(to, mod);
        Save();
    }

    /// <summary>The mod installed as <paramref name="id"/>.</summary>
    /// <exception cref="KeyNotFoundException">None is.</exception>
    public InstalledMod Find(string id) =>
        _mods.FirstOrDefault(mod => mod.Id == id) ?? throw new KeyNotFoundException($"No mod \"{id}\" is installed.");

    /// <summary>
    /// Unpacks the mod in <paramref name="archive"/>, a zip whose manifest lies at its top or at the top of its one folder,
    /// into <paramref name="folder"/>, its manifest's folder its top.
    /// </summary>
    /// <exception cref="InvalidDataException">The archive is no zip, has no manifest, or names a file outside itself.</exception>
    public static void Unpack(byte[] archive, string folder)
    {
        ArgumentNullException.ThrowIfNull(archive);
        using var zip = new ZipArchive(new MemoryStream(archive), ZipArchiveMode.Read);
        string[] manifests = [.. zip.Entries.Select(entry => entry.FullName.Replace('\\', '/'))
            .Where(name => name == ManifestFile || (name.EndsWith("/" + ManifestFile, StringComparison.Ordinal) && name.Count(c => c == '/') == 1))];
        if (manifests.Length != 1)
            throw new InvalidDataException(manifests.Length == 0
                ? $"The archive has no {ManifestFile} at its top or at the top of its one folder."
                : $"The archive has {manifests.Length} manifests: {string.Join(", ", manifests)}.");
        string top = manifests[0][..^ManifestFile.Length];
        foreach (ZipArchiveEntry entry in zip.Entries)
        {
            string name = entry.FullName.Replace('\\', '/');
            if (name.EndsWith('/'))
                continue;
            if (!name.StartsWith(top, StringComparison.Ordinal))
                throw new InvalidDataException($"The archive's {name} lies outside the folder of its manifest.");
            entry.ExtractToFile(PlaceIn(folder, name[top.Length..]));
        }
    }

    /// <summary>
    /// Puts the mod unpacked in <paramref name="staging"/> in its place, in place of one installed under its id, and
    /// lists it.
    /// </summary>
    /// <exception cref="InvalidDataException">Its manifest is wrong.</exception>
    private InstalledMod Place(string staging)
    {
        Rebirth.Values.ModManifestData manifest = ReadManifest(Path.Combine(staging, ManifestFile));
        string folder = Path.Combine(_folder, manifest.Id);
        int at = _mods.FindIndex(mod => mod.Id == manifest.Id);
        bool on = at < 0 || _mods[at].On;
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.Move(staging, folder);
        InstalledMod placed = Load(manifest.Id, on);
        if (at < 0)
            _mods.Add(placed);
        else
            _mods[at] = placed;
        Save();
        return placed;
    }

    /// <summary>The mod in its folder, as the list has it.</summary>
    /// <exception cref="ContentException">It has no folder, or its manifest cannot be read.</exception>
    private InstalledMod Load(string id, bool on)
    {
        string folder = Path.Combine(_folder, id);
        if (!Directory.Exists(folder))
            throw new ContentException(Path.Combine(_folder, ListFile), $"lists the mod \"{id}\", which has no folder.");
        Rebirth.Values.ModManifestData manifest;
        try
        {
            manifest = ReadManifest(Path.Combine(folder, ManifestFile));
        }
        catch (InvalidDataException wrong)
        {
            throw new ContentException(Path.Combine(folder, ManifestFile), wrong.Message, wrong);
        }

        if (manifest.Id != id)
            throw new ContentException(Path.Combine(folder, ManifestFile), $"names the mod \"{manifest.Id}\", in the folder of \"{id}\".");
        bool changesPlay = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'))
            .Any(path => path != ManifestFile && !_isLookOrSound(path));
        return new InstalledMod(id, manifest, on, folder, changesPlay);
    }

    /// <summary>The manifest at <paramref name="file"/>, checked.</summary>
    /// <exception cref="InvalidDataException">It is missing, not a manifest, or gives a wrong id, or no name or version.</exception>
    private static Rebirth.Values.ModManifestData ReadManifest(string file) =>
        File.Exists(file) ? ManifestOf(File.ReadAllText(file)) : throw new InvalidDataException($"The mod has no {ManifestFile}.");

    /// <summary>The manifest <paramref name="text"/> gives, checked.</summary>
    /// <exception cref="InvalidDataException">It is not a manifest, or gives a wrong id or source, or no name or version.</exception>
    public static Rebirth.Values.ModManifestData ManifestOf(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var manifest = new Rebirth.Values.ModManifestData();
        try
        {
            manifest.Deserialize(text);
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new InvalidDataException($"Its {ManifestFile} cannot be read: {wrong.Message}", wrong);
        }

        if (!ModId().IsMatch(manifest.Id))
            throw new InvalidDataException($"Its id \"{manifest.Id}\" is not lower-case letters, figures, '-' and '_', beginning with a letter or figure.");
        if (manifest.Name.Length == 0 || manifest.Version.Length == 0)
            throw new InvalidDataException($"Its {ManifestFile} gives no name or no version.");
        if (manifest.Source is { } source && !Source().IsMatch(source))
            throw new InvalidDataException($"Its source \"{source}\" is not a GitHub repository, owner/repository.");
        return manifest;
    }

    /// <summary>Writes the list of the mods, in order.</summary>
    private void Save()
    {
        var installed = new Rebirth.Values.InstalledModsData
        {
            Mods = [.. _mods.Select(mod => new Rebirth.Values.InstalledModData { Id = mod.Id, On = mod.On })],
            Sources = [.. _sources],
        };
        File.WriteAllText(Path.Combine(_folder, ListFile), installed.Serialize());
    }

    /// <summary>An empty folder named <paramref name="name"/> beside the mods, what was there before taken away.</summary>
    private string Fresh(string name)
    {
        if (!Installs)
            throw new InvalidOperationException("No mods are kept where none can be installed.");
        string folder = Path.Combine(_folder, name);
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        return folder;
    }

    /// <summary>Reads the data file at <paramref name="file"/> through <paramref name="deserialize"/>, naming it in a failure.</summary>
    private static void Read(string file, Action<string> deserialize)
    {
        try
        {
            deserialize(File.ReadAllText(file));
        }
        catch (Rebirth.Json.JsonReadException wrong)
        {
            throw new ContentException(file, wrong.Message, wrong);
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9_-]*$")]
    private static partial Regex ModId();

    [GeneratedRegex(@"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")]
    private static partial Regex Source();
}

/// <summary>A mod installed (<see cref="InstalledMods"/>).</summary>
/// <param name="Id">Its id, which names its folder.</param>
/// <param name="Manifest">Its manifest.</param>
/// <param name="On">Whether it is switched on.</param>
/// <param name="Folder">Its folder, an absolute path.</param>
/// <param name="ChangesPlay">Whether it holds a file that is not only look or sound, and so is not laid while play is held to the game's own.</param>
public sealed record InstalledMod(string Id, Rebirth.Values.ModManifestData Manifest, bool On, string Folder, bool ChangesPlay);
