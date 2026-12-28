using Engine.Content;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// The scenes the mods installed are shown by (<see cref="ModPreviewData"/>), each read once for the mod as it is installed
/// and its options as they are set, so that one shown goes on being shown until either changes.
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
