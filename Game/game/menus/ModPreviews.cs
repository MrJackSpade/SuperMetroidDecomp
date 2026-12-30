using System.Threading.Tasks;
using Engine.Content;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// The scenes the mods installed are shown by (<see cref="ModPreviewData"/>), each read once for the mod as it is installed
/// and its options as they are set, so that one shown goes on being shown until either changes. A page reads one beside
/// itself, on another thread, and takes it as the reading ends (<see cref="Shown"/>, <see cref="Take"/>), so that no update
/// waits on the disk as the cursor comes to a mod.
/// </summary>
internal sealed class ModPreviews
{
    /// <summary>The file of a mod's folder that says what scene shows it (<see cref="ModPreviewData"/>). It changes nothing of play.</summary>
    [Engine.Mods.ModFile(typeof(ModPreviewData))]
    public const string File = SuperMetroid.PreviewFile;

    private readonly Dictionary<string, (ModManifestData Manifest, string Options, LiveScene? Scene)> _read = new(StringComparer.Ordinal);

    /// <summary>The scene <paramref name="mod"/> is shown by; null for one that gives none. One that cannot be read says what is wrong (<see cref="LiveScene.Failure"/>).</summary>
    public LiveScene? Of(InstalledMod mod)
    {
        ArgumentNullException.ThrowIfNull(mod);
        string options = string.Join(' ', mod.Options.Where(option => option.On).Select(option => option.Id));
        if (_read.TryGetValue(mod.Id, out (ModManifestData Manifest, string Options, LiveScene? Scene) read) && ReferenceEquals(read.Manifest, mod.Manifest) && read.Options == options)
            return read.Scene;
        LiveScene? scene = Read(mod);
        _read[mod.Id] = (mod.Manifest, options, scene);
        return scene;
    }

    /// <summary>The scenes being read beside the page, by their mods' ids, each for the mod as it was installed and its options as they were set.</summary>
    private readonly Dictionary<string, (ModManifestData Manifest, string Options, Task<LiveScene?> Reading)> _reading = new(StringComparer.Ordinal);

    /// <summary>
    /// The scene <paramref name="mod"/> is shown by, once it is read, which this begins on another thread; null until
    /// <see cref="Take"/> has taken it, and for one that gives none.
    /// </summary>
    public LiveScene? Shown(InstalledMod mod)
    {
        ArgumentNullException.ThrowIfNull(mod);
        string options = string.Join(' ', mod.Options.Where(option => option.On).Select(option => option.Id));
        if (_read.TryGetValue(mod.Id, out (ModManifestData Manifest, string Options, LiveScene? Scene) read) && ReferenceEquals(read.Manifest, mod.Manifest) && read.Options == options)
            return read.Scene;
        if (!_reading.TryGetValue(mod.Id, out (ModManifestData Manifest, string Options, Task<LiveScene?> Reading) reading) || !ReferenceEquals(reading.Manifest, mod.Manifest) || reading.Options != options)
            _reading[mod.Id] = (mod.Manifest, options, Task.Run(() => Read(mod)));
        return null;
    }

    /// <summary>Takes the scenes whose reading has ended by now. One whose reading failed fails here, as it did read at once.</summary>
    /// <returns>Whether any has.</returns>
    public bool Take()
    {
        if (_reading.Count == 0)
            return false;
        bool any = false;
        foreach ((string id, (ModManifestData manifest, string options, Task<LiveScene?> reading)) in _reading.Where(each => each.Value.Reading.IsCompleted).ToList())
        {
            _reading.Remove(id);
            _read[id] = (manifest, options, reading.GetAwaiter().GetResult());
            any = true;
        }

        return any;
    }

    private static LiveScene? Read(InstalledMod mod)
    {
        string file = Path.Combine(mod.Folder, File);
        if (mod.Unread is not null || !System.IO.File.Exists(file))
            return null;
        string name = $"{mod.Id}/{File}";
        var preview = new ModPreviewData();
        try
        {
            preview.Deserialize(System.IO.File.ReadAllText(file));
        }
        catch (Engine.Json.JsonReadException wrong)
        {
            return new LiveScene(name) { Mod = mod.Id, Failure = new ModFailure(mod.Id, mod.Manifest.Name, File, wrong.Line, wrong.Message) };
        }

        return new LiveScene(name, preview.Scene) { Mod = mod.Id, ShowsHud = preview.ShowsHud == true };
    }
}
