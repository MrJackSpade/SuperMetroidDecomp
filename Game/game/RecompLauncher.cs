namespace Game;

/// <summary>
/// What RecompLauncher gives the game it starts: a data folder of the game's own, named in <c>RECOMPLAUNCHER_DATA</c>,
/// which it moves, backs up and uninstalls with the game (#4669). Its setup step is <see cref="AssetsPreparation"/>.
/// </summary>
internal static class RecompLauncher
{
    /// <summary>The variable RecompLauncher names the game's data folder in.</summary>
    private const string FolderVariable = "RECOMPLAUNCHER_DATA";

    /// <summary>The folder RecompLauncher named as it started the game; null when it was started any other way.</summary>
    public static string? DataFolder { get; } = Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } named ? named : null;
}
