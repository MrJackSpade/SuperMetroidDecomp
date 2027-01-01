using Engine.Content;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>
/// The project's own mods, its repository's <c>Mods</c> folder (#4860), and the example mod kept with the checks'
/// fixtures, offered to no player (#5199), installed for a check: each its files and its manifest as the game installs it
/// from the repository, so that what the check plays is what the players install, with the
/// options the check names switched on and the rest off (#4859).
/// </summary>
public static class ProjectMods
{
    /// <summary>The folders, from the repository's top, that hold mods and their list: the project's, and the example mod's.</summary>
    private static readonly string[] Repositories = [ModRepository.Folder, Path.Combine("Tests", "TestFixtures", "example-mod")];

    /// <summary>The project's mod <paramref name="id"/> with its options as a player who has just installed it has them.</summary>
    /// <param name="id">The mod's id.</param>
    public static ProjectMod AsItComes(string id)
    {
        var listed = new Engine.Values.ModRepositoryData();
        listed.Deserialize(File.ReadAllText(Path.Combine(Engine.Tests.RepositoryFolder.Of(ModRepository.Folder), ModRepository.Manifest)));
        return new ProjectMod(id, [.. (listed.Mods[id].Options ?? []).Where(static option => option.On).Select(static option => option.Id)]);
    }

    /// <summary>Installs the project's mods <paramref name="wanted"/> into <paramref name="folder"/>, the first laid over the rest.</summary>
    /// <param name="folder">The folder the mods are kept in, as a player's are.</param>
    /// <param name="wanted">Each mod with the options switched on of it.</param>
    /// <returns>The mods installed, to play with.</returns>
    /// <exception cref="InvalidDataException">Not one of the lists holds a mod of one of the ids, or more than one does.</exception>
    /// <exception cref="KeyNotFoundException">A mod has no option named.</exception>
    public static InstalledMods InstallInto(string folder, IReadOnlyList<ProjectMod> wanted)
    {
        ArgumentNullException.ThrowIfNull(wanted);
        var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
        (string Top, Engine.Values.ModRepositoryData Manifest)[] repositories = [.. Repositories.Select(repository =>
        {
            string top = Engine.Tests.RepositoryFolder.Of(repository);
            var manifest = new Engine.Values.ModRepositoryData();
            manifest.Deserialize(File.ReadAllText(Path.Combine(top, ModRepository.Manifest)));
            return (top, manifest);
        })];
        foreach ((string id, IReadOnlyList<string> on) in wanted)
        {
            (string top, Engine.Values.ModRepositoryData manifest)[] holding = [.. repositories.Where(repository => repository.Manifest.Mods.ContainsKey(id))];
            if (holding.Length != 1)
                throw new InvalidDataException($"{holding.Length} of the checks' mod repositories hold a mod \"{id}\", not one.");
            (string top, Engine.Values.ModRepositoryData manifest) = holding[0];
            Engine.Values.RepositoryModData mod = manifest.Mods[id];
            Engine.Values.ModManifestData described = ModRepository.Described(id, mod);
            string files = Path.Combine(top, id, ModRepository.Released);
            mods.Install(staging => ModRepository.Fill(staging, id, Directory.EnumerateFiles(files, "*", SearchOption.AllDirectories)
                .Select(file => (Path.GetRelativePath(files, file).Replace('\\', '/'), File.ReadAllBytes(file)))), (ProjectDefinition.Loaded.Repository, mod.Revision));
            if (on.FirstOrDefault(option => (described.Options ?? []).All(each => each.Id != option)) is { } unknown)
                throw new KeyNotFoundException($"The project's mod \"{id}\" has no option \"{unknown}\".");
            foreach (Engine.Values.ModOptionData option in described.Options ?? [])
                mods.SwitchOption(id, option.Id, on.Contains(option.Id));
        }

        return mods;
    }
}

/// <summary>A mod of the project's own a check plays with, and the options of it switched on, the rest switched off.</summary>
/// <param name="Id">The mod's id.</param>
/// <param name="On">The options switched on.</param>
public sealed record ProjectMod(string Id, params IReadOnlyList<string> On);
