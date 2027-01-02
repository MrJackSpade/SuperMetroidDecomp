using Engine.Core;
using Game.Cinematics;

namespace Game;

/// <summary>
/// What the game shows around play, its title, its pause screen, a new game's beginning, death and a mod that fails;
/// and how it makes its assets as it starts.
/// </summary>
public partial class SuperMetroid
{
#if GODOT_ANDROID
    /// <summary>On a handheld the game makes its own assets, from the ROM the player chooses.</summary>
    internal partial AssetsMaker AssetsMaker => new RomAssets();
#else
    /// <summary>On a computer the program shipped beside the game makes its assets, from the ROM the player chooses.</summary>
    internal partial AssetsMaker AssetsMaker => new ExtractorProgramAssets();
#endif

    /// <summary>The game starts on its title screen.</summary>
    public override GameMode CreateFirstMode() => new Menus.TitleMode();

    /// <inheritdoc/>
    public override GameMode CreateModFailureMode(GameSession session, Engine.Content.ModFailure failure) => Menus.ModFailureMode.Of(session, failure);

    /// <summary>Pausing brings up the map and equipment screens.</summary>
    /// <param name="playing">The play being paused, kept on screen beneath the pause.</param>
    /// <param name="askedBy">Who asked for the pause: the player, or something in the room.</param>
    /// <remarks>The player's pause asked for by the HUD's energy opens on the equipment page (#4627).</remarks>
    public override GameMode CreatePauseMode(PlayingMode playing, PauseAsker askedBy) =>
        new PauseScreen(playing, askedBy, onEquipment: askedBy == PauseAsker.Player && playing.UpdateInput.WasPressed(Game.Data.Actions.PauseOnEquipment));

    /// <summary>
    /// A new game begins with its page, NEW GAME, and then the opening; under TAS SYNC with the opening alone, on
    /// Normal, as on the cartridge (#3038).
    /// </summary>
    /// <param name="session">The session the game begins in, asked whether play is held to the cartridge's.</param>
    public override GameMode CreateModeForNewGame(GameSession session) =>
        Settings.CartridgePlay.Holds(session) ? new Intro([]) : new Menus.NewGameMode();

    /// <summary>Samus's death is played by its own mode, and the game over screen comes after it.</summary>
    /// <param name="playing">The play she died in, which the mode is laid over.</param>
    public override GameMode CreateDeathMode(PlayingMode playing) => new DeathMode(playing);

    /// <summary>Which of the title's demos is due, whether a newer release is out, what was held on the pause screen from one pause to the next, the library the menus' scenes are played from, what one menu leaves for the next, the clips of the mods offered, and the achievements RecompLauncher keeps (#5971).</summary>
    private partial void AddServicesAroundPlay(SessionServices services)
    {
        services.Add(CreateDemoSchedule());
        services.Add(new ReleaseCheck(this, installedByAnother: !OffersReleases));
        services.Add(new PauseHeldButtons());
        services.Add(new Menus.SceneLibrary());
        services.Add(new Menus.MenusCarried());
        services.Add(new Menus.OfferedClips());
        services.Add(new Achievements.AchievementTracker(casualBecause: null));
    }

    /// <summary>Whether the game asks for newer releases, to offer them itself: not where the launcher that started it installs them.</summary>
    protected virtual bool OffersReleases => !RecompLauncher.StartedTheGame;

    /// <summary>Makes the schedule of the title's demos for a session: the title's own, a set each time it is left alone.</summary>
    protected virtual DemoSchedule CreateDemoSchedule() => new();
}
