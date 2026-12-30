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
/// Reading from GitHub the mods the repositories offer, and what BROWSE lists of them under its tag and search.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>The version of the game running, which says which branch of the project's own repository its mods are read from; null for a developer's build.</summary>
    private NuGetVersion? _running;

    /// <summary>The mods the repositories offer, once read; null until they are, and again when the repositories change.</summary>
    private protected IReadOnlyList<RepositoryMod>? _offered;

    /// <summary>
    /// The reading of the mods the repositories offer, begun as the page opens and again as the repositories change, run
    /// beside the page: INSTALLED marks the mods with an update as it ends, and BROWSE waits on it. Null
    /// while none is under way.
    /// </summary>
    private protected Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)>? _reading;

    /// <summary>The repositories the last reading found nothing at, as the player named them; REPOSITORIES says NOT FOUND of each.</summary>
    private IReadOnlySet<string> _notFound = new HashSet<string>();

    /// <summary>Why the last reading failed, said on BROWSE; null where it did not.</summary>
    private string? _readFailed;

    /// <summary>BROWSE: the tag and the words it is narrowed to, and which of the mods offered it lists under them.</summary>
    private protected readonly ModBrowsePage _browse = new();

    /// <summary>Chooses for BROWSE the tag <paramref name="by"/> after the one chosen, or before it (<see cref="ModBrowsePage.NextTag"/>), and shows the page again.</summary>
    private void NextTag(int by)
    {
        _browse.NextTag(by, _offered);
        Open(Page.Browse, null, _row);
    }

    /// <summary>Whether the mods the repositories offer could not be read, and are not being read again.</summary>
    private protected bool FailedToRead => _offered is null && _reading is null;

    /// <summary>Begins reading the mods the repositories offer, beside the page, in place of those read before.</summary>
    private protected void Read()
    {
        (_offered, _readFailed) = (null, null);
        _reading = Offered();
    }

    /// <summary>
    /// Reads the mods every repository offers: the project's, then the player's, in the order they were added; and each
    /// repository GitHub has nothing at, as one moved or gone, which the others are read without.
    /// </summary>
    private async Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)> Offered()
    {
        var offered = new List<RepositoryMod>();
        var notFound = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string repository in Repositories())
        {
            try
            {
                IReadOnlyList<RepositoryMod> mods = (await ModRepository.List(repository, _running, OnGitHub)).Mods;
                await FindClips(mods);
                offered.AddRange(mods);
            }
            catch (GitHubNotFoundException gone)
            {
                GD.PushWarning($"Nothing is at the repository {repository}: {gone.Message}");
                notFound.Add(repository);
            }
        }

        return (offered, notFound);
    }

    /// <summary>
    /// Takes the mods offered the reading that ended read, and shows them where the page lists mods; a failure is written
    /// to the log in full, and said on BROWSE.
    /// </summary>
    private void ReadingEnded(Task<(IReadOnlyList<RepositoryMod> Offered, IReadOnlySet<string> NotFound)> reading)
    {
        _reading = null;
        if (reading.Exception is { } failed)
        {
            Exception why = failed.InnerException ?? failed;
            GD.PushError($"The mods the repositories offer could not be read: {why}");
            _readFailed = Said(ModRules.FailureWords(why));
        }
        else
        {
            (_offered, _notFound) = reading.Result;
        }

        if (_page is not Page.Preview && _work is null && _typing is null)
            ShowRows(_row);
    }

    /// <summary>Reads <paramref name="repository"/>, and adds it, as GitHub writes its name, to the places mods are found in.</summary>
    private async Task<Action> AddRepository(string repository, CancellationToken stop)
    {
        (string found, _) = await ModRepository.List(repository, _running, OnGitHub, stop);
        return () =>
        {
            if (!Repositories().Contains(found, StringComparer.OrdinalIgnoreCase))
                Mods.AddSource(found);
            Read();
            Changed(Done(Said("mods_added", ("repository", found.Capitals(InCapitals)))));
        };
    }

    /// <summary>The repositories mods are found in: the project's, always, then the player's.</summary>
    private protected IEnumerable<string> Repositories() => [Session.Definition.Repository, .. Mods.Sources];

    /// <summary>GitHub, as the game asks it.</summary>
    private protected GitHub OnGitHub => GitHub.Of(Session.Definition, GetTree());

    /// <summary>The repository <paramref name="typed"/> names: <c>owner/repository</c>, or GitHub's address of one.</summary>
    /// <param name="typed">What the player entered, in any case; whether there is such a repository is not looked at.</param>
    private static string RepositoryOf(string typed)
    {
        string repository = typed.Trim();
        foreach (string start in (string[])["https://github.com/", "http://github.com/", "github.com/"])
        {
            if (repository.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                repository = repository[start.Length..];
        }

        return repository.TrimEnd('/');
    }

    /// <summary>The mod offered whose details are shown.</summary>
    private protected RepositoryMod OfferedShown() => OfferedOf(KeyShown());

    /// <summary>The mod offered that <paramref name="key"/> names.</summary>
    /// <param name="key">As <see cref="KeyOf"/> gives it; one no mod read has is an error.</param>
    private protected RepositoryMod OfferedOf(string key) =>
        (_offered ?? throw new InvalidOperationException("No mods offered have been read.")).FirstOrDefault(mod => KeyOf(mod) == key)
        ?? throw new KeyNotFoundException($"No mod offered is {key}.");

    /// <summary>What names a mod offered: its repository and its id, as one repository's mod is not another's.</summary>
    /// <param name="mod">A mod as a repository's list offers it.</param>
    private protected static string KeyOf(RepositoryMod mod) => $"{mod.Repository}|{mod.Id}";

    /// <summary>
    /// Whether <paramref name="offered"/> is an update of <paramref name="installed"/>, the mod of its id: never where that
    /// one came from another repository, or from none.
    /// </summary>
    /// <param name="offered">The mod as a repository offers it.</param>
    /// <param name="installed">The one of its id the player has.</param>
    private protected static bool IsUpdate(RepositoryMod offered, InstalledMod installed) =>
        string.Equals(installed.Manifest.Source, offered.Repository, StringComparison.OrdinalIgnoreCase) && offered.Updates(installed);

    /// <summary>Whether a repository is the project's own, which is always there and cannot be removed.</summary>
    /// <param name="repository">Its owner and name, in any case; null is none.</param>
    private bool IsProject(string? repository) => string.Equals(repository, Session.Definition.Repository, StringComparison.OrdinalIgnoreCase);
}
