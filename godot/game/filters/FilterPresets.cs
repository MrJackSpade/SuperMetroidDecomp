using Godot;

namespace Game.Filters;

/// <summary>
/// The player's RetroArch shader presets (#4288): every <c>.glslp</c> and <c>.slangp</c> file in the filters folder
/// of the game's user data, or in a folder within it, each known by its place there, its folders parted by "/".
/// </summary>
public static class FilterPresets
{
    /// <summary>The folder the presets are put in.</summary>
    public const string Folder = "user://filters";

    /// <summary>The full path of the folder, made if it is not there, so that the player finds it to put presets in.</summary>
    public static string FolderPath()
    {
        string folder = ProjectSettings.GlobalizePath(Folder);
        Directory.CreateDirectory(folder);
        return folder;
    }

    /// <summary>The file of the preset at <paramref name="place"/>.</summary>
    public static string PathOf(string place)
    {
        ArgumentNullException.ThrowIfNull(place);
        return Path.Combine(FolderPath(), place.Replace('/', Path.DirectorySeparatorChar));
    }

    /// <summary>Every preset's place, in order of its folder and then its name.</summary>
    public static IReadOnlyList<string> All() => Within(FolderPath());

    /// <summary>The places of every preset under <paramref name="folder"/>, by their place below it.</summary>
    public static IReadOnlyList<string> Within(string folder)
    {
        ArgumentNullException.ThrowIfNull(folder);
        return [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Where(file => file.EndsWith(".glslp", StringComparison.OrdinalIgnoreCase) || file.EndsWith(".slangp", StringComparison.OrdinalIgnoreCase))
            .Select(file => Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'))
            .OrderBy(FolderOf, StringComparer.OrdinalIgnoreCase)
            .ThenBy(place => place, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>The folder a place is in, "" for the filters folder itself.</summary>
    public static string FolderOf(string place)
    {
        ArgumentNullException.ThrowIfNull(place);
        int slash = place.LastIndexOf('/');
        return slash < 0 ? "" : place[..slash];
    }

    /// <summary>A preset's name: its file's, without the folder or the kind.</summary>
    public static string NameOf(string place)
    {
        ArgumentNullException.ThrowIfNull(place);
        return Path.GetFileNameWithoutExtension(place[(place.LastIndexOf('/') + 1)..]);
    }
}
