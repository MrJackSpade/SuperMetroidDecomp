using Engine.Content;
using Game.Menus;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The project's own mods, its repository's <c>Mods</c> folder (#4860), installed for a check: each at its newest
/// version, its files and its manifest as the game installs it from the repository, so that what the check plays is what
/// the players install.
/// </summary>
public static class ProjectMods
{
    /// <summary>Installs the project's mods <paramref name="ids"/> into <paramref name="folder"/>, the first laid over the rest.</summary>
    /// <exception cref="InvalidDataException">The project's version manifest holds no mod of one of the ids.</exception>
    public static InstalledMods InstallInto(string folder, IReadOnlyList<string> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
        string top = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", ModRepository.Folder));
        var manifest = new Rebirth.Values.ModRepositoryData();
        manifest.Deserialize(File.ReadAllText(Path.Combine(top, ModRepository.Manifest)));
        foreach (string id in ids)
        {
            Rebirth.Values.RepositoryModData mod = manifest.Mods.TryGetValue(id, out Rebirth.Values.RepositoryModData? found) ? found
                : throw new InvalidDataException($"The project's {ModRepository.Manifest} holds no mod \"{id}\".");
            (string version, string range) = mod.Versions.MaxBy(each => NuGetVersion.Parse(each.Key));
            var described = new Rebirth.Values.ModManifestData
            {
                Id = id,
                Name = mod.Name,
                Version = version,
                Author = mod.Author,
                Description = mod.Description,
                GameVersions = range,
                Source = GitHub.Project,
            };
            string files = Path.Combine(top, id, version);
            mods.Install(staging =>
            {
                foreach (string file in Directory.EnumerateFiles(files, "*", SearchOption.AllDirectories))
                    File.Copy(file, InstalledMods.PlaceIn(staging, Path.GetRelativePath(files, file).Replace('\\', '/')));
                File.WriteAllText(InstalledMods.PlaceIn(staging, InstalledMods.ManifestFile), described.Serialize());
            });
        }

        return mods;
    }
}
