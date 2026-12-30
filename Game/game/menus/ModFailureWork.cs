using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// What the screen of a mod's failure does, whichever look it is shown in (<see cref="ModFailureMode"/>,
/// <see cref="ModernModFailureMode"/>): it asks the repository the mod came from for an update of it, beside the page
/// (<see cref="ModRepository.UpdateOf"/>), offers one found, installs it when asked, and leaves the game that was stopped.
/// </summary>
/// <param name="session">The game that was stopped.</param>
/// <param name="failure">What went wrong, in which mod.</param>
/// <param name="tree">The scene tree GitHub is asked through.</param>
internal sealed class ModFailureWork(GameSession session, ModFailure failure, SceneTree tree)
{
    /// <summary>The choices, each by the name of its words.</summary>
    public const string Title = "mod_failure_title", Mods = "mods_heading", Update = "mods_update";

    /// <summary>What an update of the work came to.</summary>
    public enum Turn
    {
        /// <summary>Nothing new.</summary>
        Nothing,

        /// <summary>An update of the mod is being installed, which the screen waits for.</summary>
        Waits,

        /// <summary>An update of the mod was found, and is now the first of the choices.</summary>
        UpdateOffered,

        /// <summary>The repository could not be asked.</summary>
        AskingFailed,

        /// <summary>The update could not be installed.</summary>
        UpdateFailed,

        /// <summary>The update is installed.</summary>
        Updated,
    }

    /// <summary>The asking for an update of the mod, run beside the page; null once it has ended, or where there is nowhere to ask.</summary>
    private Task<RepositoryMod?>? _asking;

    /// <summary>The update offered; null while none is.</summary>
    private RepositoryMod? _update;

    /// <summary>The installing of the update; null while none is under way.</summary>
    private Task<InstalledMod>? _installing;

    /// <summary>The choices offered, top to bottom.</summary>
    public string[] Choices { get; private set; } = [Title, Mods];

    /// <summary>How far the update's download has come, from nought to one.</summary>
    public double Done { get; private set; }

    /// <summary>Asks the repository the mod came from for an update of it, where it is installed from one.</summary>
    public void Ask()
    {
        if (session.Mods.Has(failure.Mod) && session.Mods.Find(failure.Mod) is { Manifest.Source: not null } mod)
            _asking = ModRepository.UpdateOf(mod, NuGetVersion.Running(), GitHub.Of(session.Definition, tree));
    }

    /// <summary>Takes what the asking and the installing have come to since the update before. A failure of either is written to the log in full.</summary>
    public Turn Step()
    {
        if (_installing is { } installing)
        {
            if (!installing.IsCompleted)
                return Turn.Waits;
            _installing = null;
            if (installing.Exception is not { } failed)
                return Turn.Updated;
            GD.PushError($"The mod \"{failure.Mod}\" could not be updated: {failed.InnerException ?? failed}");
            return Turn.UpdateFailed;
        }

        if (_asking is not { IsCompleted: true } asking)
            return Turn.Nothing;
        _asking = null;
        if (asking.Exception is { } unasked)
        {
            GD.PushError($"No update of the mod \"{failure.Mod}\" could be asked for: {unasked.InnerException ?? unasked}");
            return Turn.AskingFailed;
        }

        _update = asking.Result;
        if (_update is null)
            return Turn.Nothing;
        Choices = [Update, Title, Mods];
        return Turn.UpdateOffered;
    }

    /// <summary>Begins installing the update offered, over the mod that failed, with the sound of a choice.</summary>
    public void BeginUpdate()
    {
        RepositoryMod update = _update ?? throw new InvalidOperationException("UPDATE is shown with no update offered.");
        SoundChoice();
        Done = 0;
        _installing = ModRepository.Install(session.Mods, update, GitHub.Of(session.Definition, tree), new Progress<double>(done => Done = done));
    }

    /// <summary>Leaves the game that was stopped for good, with the sound of a choice, and gives what follows.</summary>
    /// <param name="choice"><see cref="Title"/> for the title from its beginning; any other for the page of mods, at the one that failed.</param>
    public GameMode Leave(string choice)
    {
        SoundChoice();

        // The game it stopped is left for good: either page is come to with no game.
        session.BeginAgain();
        Settings.ShownSettings.Apply(session);
        return choice == Title ? new TitleMode(TitleMode.Beginning.Afresh) : ModsMode.For(session, failure.Mod);
    }

    /// <summary>Opens the updated mod's page, the mods laid again with it.</summary>
    public GameMode LeaveUpdated()
    {
        GameMode next = Leave(Mods);
        session.LayModsAgain();
        return next;
    }

    /// <summary>The menus' sound of a choice.</summary>
    private void SoundChoice() => session.Sounds.Request(session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).SelectSound, channel: "menu");
}
