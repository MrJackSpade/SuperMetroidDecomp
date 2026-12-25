using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.World;

namespace Game.Tests;

/// <summary>
/// A game a check plays, update by update, in the check runner's stage and in a folder of its own, which it takes away again.
/// What a check does with a game, whatever it began in and whatever mods are laid over it, is here: play it
/// (<c>PlayedGame.Control.cs</c>), change what is in it (<c>PlayedGame.World.cs</c>) and read what it shows
/// (<c>PlayedGame.Shown.cs</c>). <see cref="GlitchPlay"/> begins one straight in a room, held to the cartridge;
/// <see cref="ModPlaying"/> begins one in any mode, as a player with mods does.
/// </summary>
public abstract partial class PlayedGame : IDisposable
{
    /// <summary>The game's loop, in the check runner's stage but not stepped by itself.</summary>
    private readonly GameLoop _loop = new() { Name = "PlayedGame" };

    /// <summary>The play's own folder of saved games, options and mods, deleted with it.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "played-" + Guid.NewGuid().ToString("N"));

    /// <summary>The game's definition the play was begun with, let go as it ends.</summary>
    private readonly SuperMetroid _definition;

    /// <summary>The assets the play made for itself, taken away as it ends; null where it made none.</summary>
    private readonly GlitchAssets? _ownAssets;

    /// <summary>Starts the game; a mod left out as unfit fails the check.</summary>
    /// <param name="definition">The game's definition, which makes the first mode; the play lets it go.</param>
    /// <param name="content">The assets it is played from, before any mod is laid over them.</param>
    /// <param name="installs">Installs the mods in the folder it is given, and gives the store of them.</param>
    /// <param name="configured">Sets the player's configuration before the game starts; null to leave it as it is at first.</param>
    /// <param name="ownAssets">Assets made for this play, which it takes away; null for none.</param>
    private protected PlayedGame(SuperMetroid definition, ContentLibrary content, Func<string, InstalledMods> installs, Action<IConfiguration>? configured = null, GlitchAssets? ownAssets = null)
    {
        _definition = definition;
        _ownAssets = ownAssets;
        try
        {
            Directory.CreateDirectory(_folder);
            Options options = Options.Load(Path.Combine(_folder, "options.json"), definition.StandardBindings);
            if (configured is not null)
                configured(definition.ConfigurationOf(options));
            InstalledMods mods = installs(Path.Combine(_folder, InstalledMods.Folder));
            _loop.Start(definition, new NothingPressed(), content, mods, new SaveFile(Path.Combine(_folder, "saves"), definition.SaveSlots), options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
            Expect.Equal("", string.Join("\n", mods.AllSetAside), "no mod is left out");
        }
        catch
        {
            // Whoever began it is given no play to take away.
            Dispose();
            throw;
        }
    }

    /// <summary>The game being played.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>The room being played; the check fails where another mode is in control (<see cref="UntilInPlay"/>).</summary>
    public Room Room => (Session.Mode as PlayingMode ?? throw new CheckFailedException($"The game is not in play; {Session.Mode.GetType().Name} is in control.")).Room;

    /// <summary>Samus.</summary>
    public Samus Samus => (Samus)Session.Player;

    /// <summary>Takes the game out of the stage, frees it and deletes the play's folder and its own assets.</summary>
    public void Dispose()
    {
        _loop.GetParent()?.RemoveChild(_loop);
        _loop.Free();
        try
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, recursive: true);
        }
        finally
        {
            _ownAssets?.Dispose();
            _definition.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
