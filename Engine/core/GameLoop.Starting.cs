using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Godot;

namespace Engine.Core;

/// <summary>
/// The steps of the loop's start that every start of a game goes through before play, each used by the starts that need
/// it: the player's own (<c>GameLoop.PlayerStart.cs</c>) and those a build gives in its place.
/// </summary>
public partial class GameLoop
{
    /// <summary>The game's assets as they are installed with it, and what makes them.</summary>
    /// <exception cref="InvalidOperationException">The game makes no assets.</exception>
    private static InstalledAssets AssetsOf(GameDefinition definition) => new(
        definition.AssetsMaker ?? throw new InvalidOperationException("The game is exported with its assets and makes none."),
        ContentLibrary.InstalledFolder);

    /// <summary>
    /// What the making of <paramref name="assets"/> says as it goes, in the language of the player's settings as kept from
    /// an earlier time (#4834).
    /// </summary>
    private static GameText AssetsWords(GameDefinition definition, InstalledAssets assets) =>
        assets.Maker.Words(definition.ConfigurationOf(OptionsBeforePlay(definition)));

    /// <summary>
    /// Has the game's assets made where an exported game has none installed, or another version's, and goes on with
    /// <paramref name="then"/> once they are: answers whether it does, and where it does not the start goes on at once.
    /// Assets read from a folder the command line names are read as they are: nothing is made into it. A game run from
    /// the editor reads the assets it is run among, and a game that makes none (<see cref="GameDefinition.AssetsMaker"/>)
    /// is exported with them.
    /// </summary>
    private bool MakesAssets(GameDefinition definition, Action then)
    {
#if TOOLS
        return false;
#else
        if (definition.AssetsMaker is null)
            return false;
        InstalledAssets assets = AssetsOf(definition);
        if (ContentLibrary.IsFolderAsked || !assets.IsNeeded)
            return false;
        AddChild(AssetsSetup.Of(assets, AssetsWords(definition, assets), then));
        return true;
#endif
    }

    /// <summary>
    /// Has the game's shaders drawn once before play where what this computer has compiled of them is not what is used
    /// now, so that none is compiled in play, and goes on with <paramref name="then"/> once they are: answers whether it
    /// does, and where it does not the start goes on at once. It is done once the renderer is settled, before anything of
    /// the game runs, and outside its updates, so that a recording plays the same whether or not they are drawn. A start
    /// that ended drawing them says so first where <paramref name="asksAfterCrash"/>, and draws them again as the player
    /// goes on (#4970).
    /// </summary>
    private bool DrawsShaders(GameDefinition definition, Options before, ContentLibrary content, bool asksAfterCrash, Action then)
    {
        if (Renderer.Draws)
            ShaderSetup.KeepMaterials();
        if (!ShaderSetup.IsNeeded)
            return false;
        GameText words = WordsBeforePlay(definition, before, content);
        void Draw() => AddChild(ShaderSetup.Of(words, then, Fail));
        if (!asksAfterCrash || ShaderCrash.OfDevice.Left() is null)
            Draw();
        else
            AddChild(ShaderCrashScreen.Of(words, ShaderCrash.OfDevice, Draw));
        return true;
    }

    /// <summary>
    /// Asks the player where to keep the saves, the mods and the options where it is due (#5091), on Android: once, and
    /// again as they ask to be or where the folder chosen cannot be reached. Answers whether it asks; where it does,
    /// <paramref name="then"/> is run once the player has answered, which asks again until nothing is due.
    /// </summary>
    private bool AsksFolder(GameDefinition definition, Action then)
    {
        if (PlayerFiles.Choice is not { } choice || !ChosenFolderScreen.IsDue(choice))
            return false;
        GameText words = WordsBeforePlay(definition, OptionsBeforePlay(definition), ContentLibrary.ForProject());
        AddChild(ChosenFolderScreen.Of(words, choice, then));
        return true;
    }

    /// <summary>The saved games kept with the game.</summary>
    private static SaveFile SavesOf(GameDefinition definition) => definition.SavesIn(PlayerFiles.PathOfPlay(PlayerFiles.SavesFolder));

    /// <summary>The mods installed with the game.</summary>
    private static InstalledMods InstalledModsOf(GameDefinition definition) =>
        new(PlayerFiles.PathOfPlay(InstalledMods.Folder), definition.IsLookOrSound);

    /// <summary>The player's options as the folder of their files keeps them.</summary>
    private static Options OptionsOf(GameDefinition definition) =>
        Options.Load(PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile), definition.StandardBindings);

    /// <summary>The player's devices, read as <paramref name="options"/> have them.</summary>
    private DeviceInputSource Devices(Options options)
    {
        var devices = new DeviceInputSource();
        AddChild(devices);
        devices.Watch(options);
        return devices;
    }
}
