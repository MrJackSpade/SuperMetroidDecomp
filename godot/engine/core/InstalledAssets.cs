using Engine.Content;
using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// The assets installed in a folder, as a game's <see cref="AssetsMaker"/> makes them: whether they have to be made, the
/// file they are made from, kept beside the folder, and the making itself, which notes the maker's version once it is
/// done. Both ways an exported game's assets are made go through it: the setup screen (<see cref="AssetsSetup"/>) and
/// the step a launcher runs without a window (<see cref="AssetsPreparation"/>).
/// </summary>
/// <remarks>
/// Beside the folder it keeps two files, named as the folder is: one with <c>.source</c> after, the file the assets are
/// made from, and one with <c>.made</c> after, the version of the maker the assets there were made by.
/// </remarks>
public sealed class InstalledAssets
{
    /// <summary>
    /// The assets in <paramref name="folder"/>, made by <paramref name="maker"/>, with the player's own tracks moved out of
    /// them into <paramref name="playersFolder"/> before they are made again.
    /// </summary>
    public InstalledAssets(AssetsMaker maker, string folder, string playersFolder)
    {
        ArgumentNullException.ThrowIfNull(maker);
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(playersFolder);
        (Maker, Folder, PlayersFolder) = (maker, folder, playersFolder);
    }

    /// <summary>The folder of what the player adds (<see cref="PlayerFiles.Added"/>), which their tracks are read from.</summary>
    public string PlayersFolder { get; }

    /// <summary>How the assets are made.</summary>
    public AssetsMaker Maker { get; }

    /// <summary>The folder the game reads its assets from.</summary>
    public string Folder { get; }

    /// <summary>The file that says which version of the maker made the assets: the folder's name, <c>.made</c> after.</summary>
    public string MadeFile => Folder + ".made";

    /// <summary>The kept file the assets are made from: the folder's name, <c>.source</c> after.</summary>
    public string SourceFile => Folder + ".source";

    /// <summary>
    /// Whether the assets have to be made before the game can begin: there are none, or those there were made by
    /// another version of the maker.
    /// </summary>
    public bool IsNeeded => !Directory.Exists(Folder) || !File.Exists(MadeFile) || File.ReadAllText(MadeFile) != Maker.Version;

    /// <summary>Whether a file to make the assets from is kept.</summary>
    public bool HasSource => File.Exists(SourceFile);

    /// <summary>Whether the kept file holds <paramref name="source"/>.</summary>
    public bool Keeps(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return HasSource && File.ReadAllBytes(SourceFile).AsSpan().SequenceEqual(source);
    }

    /// <summary>Keeps <paramref name="source"/> as the file the assets are made from, in place of any kept before.</summary>
    public void Keep(byte[] source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length == 0)
            throw new ArgumentException("A file to make the assets from has something in it.", nameof(source));
        File.WriteAllBytes(SourceFile, source);
    }

    /// <summary>
    /// Makes the assets from the kept file, telling <paramref name="steps"/> how far it has come in <paramref name="words"/>, and notes the maker's
    /// version once they are all there. What notes them made goes first, so that from here until the making ends they
    /// are no version's. A kept file the maker cannot make them from is not kept to be tried again.
    /// </summary>
    /// <exception cref="WrongSourceException">The kept file is not one the assets can be made from.</exception>
    public void Make(GameText words, IProgress<MakingProgress> steps)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(steps);
        if (!HasSource)
            throw new InvalidOperationException($"No file is kept to make the assets from: {SourceFile}");
        MovePlayersTracksOut();
        File.Delete(MadeFile);
        try
        {
            Maker.Make(SourceFile, Folder, words, steps);
        }
        catch (WrongSourceException)
        {
            File.Delete(SourceFile);
            throw;
        }

        File.WriteAllText(MadeFile, Maker.Version);
    }

    /// <summary>
    /// Moves the player's own tracks out of the assets, which are about to be made afresh, to the same places within
    /// <see cref="PlayersFolder"/>, where the game reads them (#4861): players put them beside the music in the assets
    /// before the game read them from there, and the making would delete them. Only theirs have those endings
    /// (<see cref="ContentLibrary.PlayersTrackEndings"/>); the maker writes none. One already at its place with the same
    /// bytes is the same track, and the assets' copy goes; one with other bytes stops the making, as which of the two
    /// the player means cannot be told.
    /// </summary>
    /// <exception cref="IOException">A track's place in the player's folder holds another file.</exception>
    private void MovePlayersTracksOut()
    {
        if (!Directory.Exists(Folder))
            return;
        string[] tracks = [.. Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories)
            .Where(file => ContentLibrary.PlayersTrackEndings.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))];
        foreach (string track in tracks)
        {
            string to = Path.Combine(PlayersFolder, Path.GetRelativePath(Folder, track));
            if (File.Exists(to))
            {
                if (!File.ReadAllBytes(to).AsSpan().SequenceEqual(File.ReadAllBytes(track)))
                    throw new IOException($"The player's track {track} cannot be moved out of the assets before they are made again: {to} is there already, and is another file.");
                File.Delete(track);
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(to) ?? throw new InvalidOperationException($"{to} has no folder."));
            File.Move(track, to);
        }
    }
}
