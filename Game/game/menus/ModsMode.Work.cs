using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Engine.Filters;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;
using Game.WaysToPlay;

namespace Game.Menus;

/// <content>
/// The work begun beside the page, an install or a download: beginning and stopping it, how far it has come, and the notice of how it ended.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>What the bottom left says of the work last begun: that it goes on, failed, or is done; none where nothing is said.</summary>
    private CornerButtons.Notice? _notice;

    /// <summary>The work under way (an install, a download), whose end gives what the page does with what came of it; null while none is.</summary>
    private protected Task<Action>? _work;

    /// <summary>What stops the work under way, where going back may: what it waits on from GitHub; null where it cannot be left, as files are written.</summary>
    private CancellationTokenSource? _stop;

    /// <summary>
    /// How far a download and install has come, beneath what is said while it runs (#4926), as the assets' setup shows
    /// its making (<see cref="StatusScreen"/>); hidden while no such work is under way.
    /// </summary>
    private protected readonly ProgressBar _measure = new()
    {
        Name = "Measure",
        MinValue = 0,
        MaxValue = 1,
        Step = 0,
        ShowPercentage = false,
        Visible = false,
    };

    /// <summary>Lays the mods again over the assets, as they now are, and shows the page again, the bottom left saying <paramref name="notice"/>.</summary>
    private void Changed(CornerButtons.Notice? notice)
    {
        ShownSettings.Apply(Session);
        _pictures.Clear();
        _readingPictures.Clear();
        _notice = notice;
        ShowRows(_row);
    }

    /// <summary>Says <paramref name="notice"/> at the bottom left.</summary>
    private void Tell(CornerButtons.Notice notice)
    {
        _notice = notice;
        ShowCorner();
    }

    /// <summary>A notice of work that goes on or is done, in grey.</summary>
    private CornerButtons.Notice Done(string words) => new(words, MutedColour);

    /// <summary>A notice of work that failed, lit, saying in a few words why (<see cref="ModRules.FailureWords"/>).</summary>
    private CornerButtons.Notice Failed(Exception why) => new(Said(ModRules.FailureWords(why)), LitColour);

    /// <summary>Lays the mods again with <paramref name="mod"/>, just installed or updated, read from its files, and shows the page again, saying so.</summary>
    /// <param name="mod">The mod as it is installed now, named in what is said.</param>
    private void Took(InstalledMod mod)
    {
        Session.LayModsAgain();
        Changed(Done(Installed(mod)));
    }

    /// <summary>Work that ends by doing <paramref name="then"/> with what <paramref name="work"/> gives.</summary>
    /// <typeparam name="T">What the work gives.</typeparam>
    /// <param name="work">Work already begun, run beside the page; its failure is the whole's.</param>
    /// <param name="then">Called on the page's own update once the work has ended (<see cref="Finish"/>), and not by the work.</param>
    private static async Task<Action> Then<T>(Task<T> work, Action<T> then)
    {
        T done = await work;
        return () => then(done);
    }

    /// <summary>Opens a chooser for a mod's archive, a music pack, a shader or a sprite sheet to install (<see cref="FileChooser"/>).</summary>
    private void ChooseFile() =>
        FileChooser.Show(this, Said("mods_choose"), "", DisplayServer.FileDialogMode.OpenFile,
            ModFileImport.Filters, FileChosen);

    /// <summary>
    /// Installs the file the player chose, apart from play: an archive with a manifest as it is, where it is made for the
    /// running game; one without, as the music pack or the shader pack it holds; one track of a music pack, with the rest of
    /// its folder; a single shader with its preset; a sprite sheet as the sprite set it makes.
    /// </summary>
    /// <param name="chose">False where the player cancelled, and nothing is done.</param>
    /// <param name="files">What was chosen, each a path or an address of the system's, of which the first is taken.</param>
    private void FileChosen(bool chose, string[] files)
    {
        if (!chose || files.Length == 0)
            return;

        string address = files[0], file;
        Stream chosen;
        try
        {
            file = ChosenFile.NameOf(address);
            chosen = ChosenFile.Open(address);
        }
        catch (IOException unreadable)
        {
            GD.PushError($"The file {address} could not be read: {unreadable}");
            Tell(new(Said("mods_file_unreadable"), LitColour));
            return;
        }

        Begin(Then(Task.Run(() =>
        {
            using (chosen)
                return Mods.Install(folder => ModFileImport.MakeOf(chosen, address, file, Path.GetFileNameWithoutExtension(file), folder));
        }), Took));
    }

    /// <summary>What is said of a mod installed.</summary>
    private string Installed(InstalledMod mod) => Said("mods_installed", ("name", NameOf(mod.Manifest)));

    /// <summary>Begins <paramref name="work"/>, saying so until it ends; going back stops it by <paramref name="stop"/>, where it is given, and waits for it where not.</summary>
    private void Begin(Task<Action> work, CancellationTokenSource? stop = null)
    {
        (_work, _stop) = (work, stop);
        Tell(Done(Said("mods_working")));
    }

    /// <summary>Begins the work <paramref name="stoppable"/> makes of what stops it, which waits on GitHub alone: going back stops it, and leaves nothing of it.</summary>
    private void BeginStoppable(Func<CancellationToken, Task<Action>> stoppable)
    {
        var stop = new CancellationTokenSource();
        Begin(stoppable(stop.Token), stop);
    }

    /// <summary>
    /// Downloads <paramref name="mod"/>, with the bar beneath what is said that shows how far it has come (#4926), going back
    /// stopping it; then installs it, which going back waits for, as its files are written.
    /// </summary>
    private void Install(RepositoryMod mod)
    {
        _measure.Value = 0;
        _measure.Visible = true;
        var progress = new Progress<double>(done => Measure(_measure, done));
        BeginStoppable(stop => Then(ModRepository.Download(mod, OnGitHub, progress, stop),
            files => Begin(Then(Task.Run(() => ModRepository.Install(Mods, mod, files)), Took))));
    }

    /// <summary>Stops <paramref name="work"/> by <paramref name="stop"/>, letting go of what it ends with, and goes back; from a tab, where back is out of the menu, stays on it.</summary>
    private ModsMode Stop(Task<Action> work, CancellationTokenSource stop)
    {
        stop.Cancel();
        _ = work.ContinueWith(ended =>
        {
            _ = ended.Exception;
            stop.Dispose();
        }, TaskScheduler.Default);
        (_work, _stop) = (null, null);
        _measure.Visible = false;
        if (!StaysWhenStopped)
            return GoBack();
        Sound(menu => menu.SelectSound);
        Open(_page, _key, _row);
        return this;
    }

    /// <summary>
    /// Shows on <paramref name="bar"/> that the work has come <paramref name="done"/> of the way; progress told after the
    /// page has closed, as the work goes on without it, has no bar to show on and is let go.
    /// </summary>
    internal static void Measure(ProgressBar bar, double done)
    {
        if (IsInstanceValid(bar))
            bar.Value = done;
    }

    /// <summary>Does with what came of the work that ended what it asks; a failure is said and written to the log in full.</summary>
    /// <param name="work">The work, over; what it gave is done here, on the page's own update.</param>
    private void Finish(Task<Action> work)
    {
        _stop?.Dispose();
        (_work, _stop) = (null, null);
        _measure.Visible = false;
        if (work.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mods could not be worked on: {why}");
            Changed(Failed(why));
            return;
        }

        work.Result();

        // The corner's buttons come back as the work ends, but where it begins more.
        if (_work is null)
            ShowCorner();
    }
}
