using Engine.Content;

namespace Game.Tests;

/// <summary>A mod made of files written in the check itself, for what no mod of the project's has.</summary>
public static class MadeMod
{
    /// <summary>
    /// Installs a mod made of <paramref name="files"/>, switched on. Where none of them is <c>mod.json</c> it has one of its own,
    /// its id "made" and its name "Made"; as any mod does, it takes the place of one installed before under the same id.
    /// </summary>
    /// <param name="mods">The store the mod is added to.</param>
    /// <param name="files">Each of the mod's files: the path of the asset it is laid over or of its own code, and what it holds.</param>
    public static void Install(InstalledMods mods, params (string Path, string Text)[] files)
    {
        ArgumentNullException.ThrowIfNull(mods);
        mods.Install(folder =>
        {
            if (files.All(static file => file.Path != InstalledMods.ManifestFile))
                Write(folder, InstalledMods.ManifestFile, """{ "id": "made", "name": "Made", "api": 1 }""");
            foreach ((string path, string text) in files)
                Write(folder, path, text);
        });
    }

    /// <summary>Writes one of the mod's files, and the folders it is in.</summary>
    /// <param name="folder">The mod's folder.</param>
    /// <param name="path">The file's path in it.</param>
    /// <param name="text">What it holds.</param>
    private static void Write(string folder, string path, string text)
    {
        string place = InstalledMods.PlaceIn(folder, path);
        Directory.CreateDirectory(Path.GetDirectoryName(place)!);
        File.WriteAllText(place, text);
    }
}
