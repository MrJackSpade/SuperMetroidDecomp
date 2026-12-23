using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Game.Tests.Glitches;
using Rebirth.Scripting;

namespace Game.Tests;

/// <summary>A game played with mods installed for a check, from a first mode, its loop in the check runner's stage and not stepped by itself.</summary>
internal sealed class ModPlaying : IDisposable
{
    /// <summary>The game's loop, which holds the session.</summary>
    private readonly GameLoop _loop = new() { Name = "ExampleLoop" };

    /// <summary>A throwaway folder for the play's mods, options and saved games.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "example-mod-" + Guid.NewGuid().ToString("N"));

    /// <summary>The game's definition, begun in the check's first mode.</summary>
    private readonly ModdedGame _game;

    /// <summary>Plays with the project's example mod, its options <paramref name="on"/> switched on and the rest off.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="on">The ids of the options switched on.</param>
    public ModPlaying(Func<GameMode> first, params string[] on)
        : this(first, ProjectMods.InstallInto, new ProjectMod("example", on))
    {
    }

    /// <summary>Plays with the project's mod <paramref name="mod"/> installed, its options as it names them, laid over <paramref name="under"/>, the first of them over the rest.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="mod">The mod played, whose files win over the others'.</param>
    /// <param name="under">Other mods of the project's, each with its options.</param>
    public ModPlaying(Func<GameMode> first, ProjectMod mod, params ProjectMod[] under)
        : this(first, ProjectMods.InstallInto, [mod, .. under])
    {
    }

    /// <summary>Plays with the project's mod <paramref name="mod"/> installed, and what <paramref name="installs"/> installs beside it.</summary>
    public ModPlaying(Func<GameMode> first, ProjectMod mod, Action<InstalledMods> installs)
        : this(first, (folder, mods) =>
        {
            InstalledMods installed = ProjectMods.InstallInto(folder, mods);
            installs(installed);
            return installed;
        }, mod)
    {
    }

    /// <summary>Plays with whatever mods <paramref name="installs"/> makes, such as one written for the check.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="installs">Installs the mods in the play's own store, given empty.</param>
    public ModPlaying(Func<GameMode> first, Action<InstalledMods> installs)
        : this(first, (folder, _) =>
        {
            var mods = new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
            installs(mods);
            return mods;
        })
    {
    }

    /// <summary>Installs the mods and starts the game with the player's options as they are at first; a mod left out as unfit fails the check.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="installs">Installs the mods in the folder it is given, and gives the store of them.</param>
    /// <param name="mods">The project's mods handed to <paramref name="installs"/>, the first over the rest; none where it makes its own.</param>
    private ModPlaying(Func<GameMode> first, Func<string, IReadOnlyList<ProjectMod>, InstalledMods> installs, params ProjectMod[] mods)
    {
        _game = ModdedGame.Of(first);
        Options options = Options.Load(Path.Combine(_folder, "options.json"), _game.StandardBindings);
        InstalledMods installed = installs(Path.Combine(_folder, InstalledMods.Folder), mods);
        _loop.Start(_game, new NothingPressed(), ContentLibrary.ForProject(), installed, new SaveFile(Path.Combine(_folder, "saves"), _game.SaveSlots), options);
        TestRunner.Stage.AddChild(_loop);
        _loop.SetPhysicsProcess(false);
        Expect.Equal("", string.Join("\n", installed.AllSetAside), "no mod is left out");
    }

    /// <summary>The session being played.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>Plays with nothing held.</summary>
    /// <param name="updates">How many updates are played.</param>
    public void Run(int updates)
    {
        for (int update = 0; update < updates; update++)
            Session.Step(GameInput.None);
    }

    /// <summary>Plays one update with an action newly pressed, and one with nothing held.</summary>
    /// <param name="action">What is pressed.</param>
    public void Press(GameAction action)
    {
        Session.Step(new GameInput([action], [action]));
        Run(1);
    }

    /// <summary>Plays with nothing held until <paramref name="holds"/>, which it does within the updates a check can wait.</summary>
    /// <param name="holds">What is waited for, asked before each update; within 2000, or the check fails, as it does where a mod's failure stops play.</param>
    public void Until(Func<GameSession, bool> holds)
    {
        for (int update = 0; update < 2000; update++)
        {
            if (holds(Session))
                return;
            Run(1);
            Expect.True(Session.Mode is not ModFailureMode, "play stops at a failure of the mod");
        }

        throw new CheckFailedException($"It was not so in 2000 updates; {Session.Mode.GetType().Name} is in control.");
    }

    /// <summary>Puts Samus in <paramref name="room"/>, come in by <paramref name="entry"/>.</summary>
    /// <param name="room">The room's scene. The game plays on first until it is in play.</param>
    /// <param name="entry">The name of the room's entry she stands at, facing right.</param>
    /// <returns>The room now played.</returns>
    public Room Enter(string room, string entry)
    {
        Until(static session => session.Mode is PlayingMode);
        var playing = (PlayingMode)Session.Mode;
        playing.ChangeRoom(room, new RoomEntry(entry, PixelVelocity.Zero, Facing.Right));
        return playing.Room;
    }

    /// <summary>A game begun anew at the Landing Site, as a check of looks begins one.</summary>
    public static GameMode NewGame() => GameLoad.OfNewGameIn("rooms/crateria/landing_site.room", "AtGunship", [], static _ => { });

    /// <summary>Installs in <paramref name="mods"/> a mod of one look of every room, whose code is <paramref name="code"/>.</summary>
    /// <param name="mods">The store the mod is added to.</param>
    /// <param name="code">The look's Luau, which has no pens to draw with.</param>
    public static void InstallLook(InstalledMods mods, string code) => InstallLook(mods, code, """{ "of": "rooms", "pens": {}, "code": "looks/probe/look.luau" }""");

    /// <summary>Installs in <paramref name="mods"/> a mod of one look, whose data is <paramref name="data"/> and code <paramref name="code"/>, at <c>looks/probe/look.luau</c>.</summary>
    /// <param name="mods">The store the mod is added to.</param>
    /// <param name="code">The look's Luau.</param>
    /// <param name="data">The look's <c>look.json</c>, which names its code.</param>
    public static void InstallLook(InstalledMods mods, string code, string data) => mods.Install(folder =>
    {
        string look = Path.Combine(folder, "looks", "probe");
        Directory.CreateDirectory(look);
        File.WriteAllText(Path.Combine(look, "look.json"), data);
        File.WriteAllText(Path.Combine(look, "look.luau"), code);
        File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), InstalledMods.MadeManifest("look", "Look probe").Serialize());
    });

    /// <summary>Takes the game out of the stage, frees it and deletes the play's folder.</summary>
    public void Dispose()
    {
        TestRunner.Stage.RemoveChild(_loop);
        _loop.Free();
        _game.Dispose();
        Directory.Delete(_folder, recursive: true);
    }
}
