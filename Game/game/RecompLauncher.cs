namespace Game;

/// <summary>
/// What RecompLauncher gives the game it starts: a data folder of the game's own, named in <c>RECOMPLAUNCHER_DATA</c>,
/// which it moves, backs up and uninstalls with the game (#4669), and the word that it started the game
/// (<c>RECOMPLAUNCHER=1</c>): it installs each release itself and asks that its games never offer their own updates. Its
/// setup step is <see cref="AssetsPreparation"/>.
/// </summary>
internal static class RecompLauncher
{
    /// <summary>The variable RecompLauncher names the game's data folder in.</summary>
    private const string FolderVariable = "RECOMPLAUNCHER_DATA";

    /// <summary>The variable RecompLauncher sets to 1 for every game it starts.</summary>
    private const string StartedVariable = "RECOMPLAUNCHER";

    /// <summary>Whether RecompLauncher started the game.</summary>
    public static bool StartedTheGame { get; } = Environment.GetEnvironmentVariable(StartedVariable) == "1";

    /// <summary>The folder RecompLauncher named as it started the game; null when it was started any other way.</summary>
    public static string? DataFolder { get; } = Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } named ? named : null;

    /// <summary>
    /// Where RecompLauncher listens for the achievements the game earns (<see cref="Achievements.LauncherChannel"/>, #5971), as it
    /// names it in <c>RL_SESSION</c>: in the environment, or on Android in the intent that opened the game; null when it was
    /// started any other way. Asked on the game's own thread.
    /// </summary>
    public static string? Session
    {
        get
        {
            if (!_sessionRead)
                (_session, _sessionRead) = (SessionNamed(), true);
            return _session;
        }
    }

    /// <summary>Where RecompLauncher listens, once asked.</summary>
    private static string? _session;

    /// <summary>Whether <see cref="_session"/> has been read.</summary>
    private static bool _sessionRead;

    /// <summary>The variable, and on Android the intent's extra, RecompLauncher names its achievements' channel in.</summary>
    private const string SessionVariable = "RL_SESSION";

    /// <summary>The channel RecompLauncher names, read as asked for.</summary>
    private static string? SessionNamed()
    {
#if GODOT_ANDROID
        Godot.GodotObject activity = Godot.Engine.GetSingleton("AndroidRuntime").Call("getActivity").AsGodotObject();
        Godot.GodotObject intent = activity.Call("getIntent").AsGodotObject();
        return intent.Call("hasExtra", SessionVariable).AsBool() ? intent.Call("getStringExtra", SessionVariable).AsString() : null;
#else
        return Environment.GetEnvironmentVariable(SessionVariable) is { Length: > 0 } named ? named : null;
#endif
    }
}
