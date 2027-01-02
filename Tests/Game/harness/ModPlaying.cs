using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Engine.Scripting;

namespace Game.Tests;

/// <summary>
/// A game played as a player with mods plays it, from a first mode: whatever mods are installed are laid over it, and the
/// player's options are as they are at first. What a check does with it is any play's (<see cref="PlayedGame"/>).
/// </summary>
public sealed class ModPlaying : PlayedGame
{
    /// <summary>Plays with the project's mods <paramref name="mods"/> installed, and no others.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="mods">Each mod with the options switched on of it, the first laid over the rest; none for the game alone.</param>
    public ModPlaying(Func<GameMode> first, params ProjectMod[] mods)
        : this(first, ProjectMods.InstallInto, mods)
    {
    }

    /// <summary>Plays with the project's mod <paramref name="mod"/> installed, and what <paramref name="installs"/> installs beside it.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="mod">The mod, with the options switched on of it.</param>
    /// <param name="installs">Installs more in the same store, each laid over what is there, such as one written for the check (<see cref="MadeMod"/>).</param>
    public ModPlaying(Func<GameMode> first, ProjectMod mod, Action<InstalledMods> installs)
        : this(first, (folder, mods) =>
        {
            InstalledMods installed = ProjectMods.InstallInto(folder, mods);
            installs(installed);
            return installed;
        }, [mod])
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
        }, [])
    {
    }

    /// <summary>Plays with the store of mods <paramref name="store"/> opens, such as one another version of the game left.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="store">Opens the store in the folder it is given, which is empty.</param>
    public static ModPlaying WithStore(Func<GameMode> first, Func<string, InstalledMods> store) => new(first, (folder, _) => store(folder), []);

    /// <summary>Installs the mods and starts the game.</summary>
    /// <param name="first">Makes the mode the game begins in.</param>
    /// <param name="installs">Installs the mods in the folder it is given, and gives the store of them.</param>
    /// <param name="mods">The project's mods handed to <paramref name="installs"/>, the first over the rest; none where it makes its own.</param>
    private ModPlaying(Func<GameMode> first, Func<string, IReadOnlyList<ProjectMod>, InstalledMods> installs, ProjectMod[] mods)
        : base(ModdedGame.Of(first), ContentLibrary.ForProject(), folder => installs(folder, mods))
    {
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
    public static void InstallLook(InstalledMods mods, string code, string data) => MadeMod.Install(mods,
        (InstalledMods.ManifestFile, InstalledMods.MadeManifest("look", "Look probe").Serialize()), ("looks/probe/look.json", data), ("looks/probe/look.luau", code));
}
