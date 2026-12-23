namespace MovieTrace;

/// <summary>Where the movie-trace tools read and write: the repository's Tests folder and the Godot game.</summary>
internal static class Paths
{
    /// <summary>The repository's root, found from where the tools' source was when they were built.</summary>
    public static readonly string Repository = Path.GetFullPath(Path.Combine(Legacy.Folder(), "..", "..", ".."));
    /// <summary>The folder of the checks, their fixtures and these tools.</summary>
    public static readonly string Tests = Path.Combine(Repository, "Tests");
    /// <summary>The folder of the game's own code and files within the Godot project.</summary>
    public static readonly string Game = Path.Combine(Repository, "Game", "game");
    /// <summary>What was kept of the old code's tables of the cartridge's numbers and addresses.</summary>
    public static readonly string Tables = Path.Combine(Legacy.Folder(), "cartridge-tables.json");
}
