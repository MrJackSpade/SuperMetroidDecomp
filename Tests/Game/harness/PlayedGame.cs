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

    /// <summary>The layer a play that takes no light is on; null for one that is lit.</summary>
    private readonly Godot.CanvasLayer? _canvas;

    /// <summary>The play's own folder of saved games, options and mods, deleted with it.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "played-" + Guid.NewGuid().ToString("N"));

    /// <summary>The game's definition the play was begun with, let go as it ends.</summary>
    private readonly SuperMetroid _definition;

    /// <summary>Starts the game; a mod left out as unfit fails the check.</summary>
    /// <param name="definition">The game's definition, which makes the first mode; the play lets it go.</param>
    /// <param name="content">The assets it is played from, before any mod is laid over them.</param>
    /// <param name="installs">Installs the mods in the folder it is given, and gives the store of them.</param>
    /// <param name="configured">Sets the player's configuration before the game starts; null to leave it as it is at first.</param>
    /// <param name="unlit">Whether its rooms take no light, as a room laid over a screen takes none (<see cref="Terrain"/>): where light stops in a room is long to work out, and no play of its rules shows it.</param>
    private protected PlayedGame(SuperMetroid definition, ContentLibrary content, Func<string, InstalledMods> installs, Action<IConfiguration>? configured = null, bool unlit = false)
    {
        _definition = definition;
        try
        {
            Directory.CreateDirectory(_folder);
            Options options = Options.Load(Path.Combine(_folder, "options.json"), definition.StandardBindings);
            if (configured is not null)
                configured(definition.ConfigurationOf(options));
            InstalledMods mods = installs(Path.Combine(_folder, InstalledMods.Folder));
            _loop.Start(definition, new NothingPressed(), content, mods, new SaveFile(Path.Combine(_folder, "saves"), definition.SaveSlots), options);
            if (unlit)
            {
                _canvas = new Godot.CanvasLayer { Name = "Unlit" };
                TestRunner.Stage.AddChild(_canvas);
            }

            (_canvas ?? TestRunner.Stage).AddChild(_loop);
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

    /// <summary>Takes the game out of the stage, frees it and deletes the play's folder.</summary>
    public void Dispose()
    {
        KeptScripts.Keep(_loop);
        _loop.GetParent()?.RemoveChild(_loop);
        _loop.Free();
        _canvas?.Free();
        try
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, recursive: true);
        }
        finally
        {
            _definition.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
