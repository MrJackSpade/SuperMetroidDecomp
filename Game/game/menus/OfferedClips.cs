using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// The scenes the mods a repository offers are shown by before the player has them, each brought as the mod's clip
/// (<see cref="ModClip"/>) and never as the mod: its files are laid beside the player's own mods, and are among those of no game
/// but the one the scene is played in. They last as long as the program runs.
/// </summary>
internal sealed class OfferedClips : ISessionService
{
    private readonly Dictionary<(string Repository, string Id, string Commit), LiveScene?> _read = [];
    private readonly HashSet<(string Repository, string Id, string Commit)> _held = [];
    private readonly ModPreviews _previews = new();
    private string? _folder;
    private (RepositoryMod Mod, Task<IReadOnlyList<(string Path, byte[] Bytes)>> Task)? _bringing;

    /// <summary>The scene <paramref name="offered"/> is shown by, once its clip is brought; null until then, and for one with none.</summary>
    public LiveScene? Of(RepositoryMod offered) => _read.GetValueOrDefault(KeyOf(offered));

    /// <summary>Takes note of which of <paramref name="offered"/> have a clip, before any is brought. Where GitHub does not tell, none is shown.</summary>
    public async Task Find(IReadOnlyList<RepositoryMod> offered, GitHub github)
    {
        try
        {
            _held.UnionWith((await ModRepository.WithClips(offered, github)).Select(KeyOf));
        }
        catch (GitHubException unanswered)
        {
            GD.PushWarning($"Which mods offered have a clip could not be read: {unanswered.Message}");
        }
    }

    /// <summary>Whether <paramref name="offered"/> has a clip that is still to be brought.</summary>
    public bool Comes(RepositoryMod offered) => _held.Contains(KeyOf(offered)) && !_read.ContainsKey(KeyOf(offered));

    /// <summary>Begins to bring the clip of <paramref name="offered"/>, where it has one to be brought (<see cref="Comes"/>) and no other is being brought.</summary>
    public void Bring(RepositoryMod offered, GitHub github)
    {
        if (_bringing is null && Comes(offered))
            _bringing = (offered, ModRepository.Clip(offered, github));
    }

    /// <summary>Takes the clip that has been brought by now. A mod whose clip GitHub did not give is shown by its pictures.</summary>
    /// <returns>Whether one has.</returns>
    public bool Take(GameDefinition definition)
    {
        if (_bringing is not { Task.IsCompleted: true } brought)
            return false;
        _bringing = null;
        try
        {
            Keep(brought.Mod, brought.Task.GetAwaiter().GetResult(), definition);
        }
        catch (GitHubException unanswered)
        {
            GD.PushWarning($"The clip of the mod \"{brought.Mod.Id}\" could not be brought: {unanswered.Message}");
            _read[KeyOf(brought.Mod)] = null;
        }
        catch (InvalidDataException wrong)
        {
            _read[KeyOf(brought.Mod)] = Failed(brought.Mod, new ModFailure(brought.Mod.Id, brought.Mod.Manifest.Name, null, 0, wrong.Message));
        }

        return true;
    }

    /// <summary>Lays the <paramref name="files"/> of the clip of <paramref name="offered"/> beside the player's mods, and keeps the scene in it, or what is wrong with it.</summary>
    /// <exception cref="InvalidDataException">A file lies outside the clip, or what the mod needs cannot be read.</exception>
    internal LiveScene Keep(RepositoryMod offered, IReadOnlyList<(string Path, byte[] Bytes)> files, GameDefinition definition)
    {
        // Each lies apart, as two repositories may offer mods of one id.
        var mods = new InstalledMods(Path.Combine(_folder ??= Emptied(), $"{_read.Count}"), definition.IsLookOrSound);

        // Filling it writes what the mod needs into its manifest, and the one offered stays as its repository gives it.
        var described = new Engine.Values.ModManifestData();
        described.Deserialize(offered.Manifest.Serialize());
        InstalledMod mod = mods.Install(folder =>
        {
            ModRepository.Fill(folder, described, files);

            // An option none of whose files are in the clip is there all the same, for the mod's code to ask after.
            foreach (Engine.Values.ModOptionData option in described.Options ?? [])
                Directory.CreateDirectory(Path.Combine(folder, InstalledMods.OptionsFolder, option.Id));
        });
        LiveScene scene = mod.Unread is { } unread ? Failed(offered, unread)
            : _previews.Of(mod) is { } read ? read with { Among = mods }
            : Failed(offered, new ModFailure(mod.Id, mod.Manifest.Name, ModPreviews.File, 0, null, ("mod_clip_none", [])));
        _read[KeyOf(offered)] = scene;
        return scene;
    }

    private static LiveScene Failed(RepositoryMod offered, ModFailure failure) => new($"{offered.Id}/{ModPreviews.File}") { Mod = offered.Id, Failure = failure };

    /// <summary>
    /// The folder they are kept in, this program's alone, as two may run at once: named by its process, and empty. Those of
    /// programs that run no more are taken away.
    /// </summary>
    private static string Emptied()
    {
        string all = Path.Combine(OS.GetTempDir(), "rebirth-mod-clips"), own = $"{System.Environment.ProcessId}";
        Directory.CreateDirectory(all);
        HashSet<string> running = [.. System.Diagnostics.Process.GetProcesses().Select(static process => $"{process.Id}").Where(id => id != own)];
        foreach (string left in Directory.EnumerateDirectories(all).Where(folder => !running.Contains(Path.GetFileName(folder))))
            Directory.Delete(left, recursive: true);
        return Path.Combine(all, own);
    }

    private static (string, string, string) KeyOf(RepositoryMod mod) => (mod.Repository, mod.Id, mod.Commit);
}
