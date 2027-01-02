using Engine.Content;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// Checks of what the game reads of a repository's mods (#4860): the project's list of them, the branch it is read on, the
/// game's versions as NuGet writes them, and that a file Git LFS keeps elsewhere is refused.
/// </summary>
public sealed class ModRepositoryChecks
{
    /// <summary>
    /// The project's list of its mods names nothing a mod is not described by: a name the game does not know is passed over,
    /// and a mod has no versions.
    /// </summary>
    [Check]
    public void TheProjectsListOfModsHasOnlyWhatAModIsDescribedBy()
    {
        string file = Engine.Tests.RepositoryFolder.Of(ModRepository.Folder, ModRepository.Manifest);
        var manifest = (Engine.Json.JsonObject)Engine.Json.JsonValue.Parse(File.ReadAllText(file));
        Expect.Equal("mods", string.Join(" ", manifest.Members.Select(member => member.Key)));
        string[] mod = ["name", "author", "description", "revision", "settings", "options", "tags", "previews", "files"], option = ["id", "name", "description", "on"];
        foreach ((string id, Engine.Json.JsonValue described) in ((Engine.Json.JsonObject)manifest["mods"]!).Members)
        {
            var given = (Engine.Json.JsonObject)described;
            Expect.Equal("", string.Join(" ", given.Members.Select(member => member.Key).Except(mod)), id);
            foreach (Engine.Json.JsonValue part in (given["options"] as Engine.Json.JsonArray)?.Items ?? [])
                Expect.Equal("", string.Join(" ", ((Engine.Json.JsonObject)part).Members.Select(member => member.Key).Except(option)), id);
        }
    }

    /// <summary>The game's versions are ordered as NuGet orders them, a missing number 0 and a pre-release before its release.</summary>
    [Check]
    public void VersionsAreOrderedAsNuGetOrdersThem()
    {
        string[] ordered = ["0.9", "1.0.0-alpha", "1.0.0-alpha.2", "1.0.0-alpha.10", "1.0.0-beta", "1.0.0", "1.0.1", "1.2", "1.10.0", "2.0.0.1"];
        for (int at = 1; at < ordered.Length; at++)
            Expect.True(NuGetVersion.Parse(ordered[at]).IsAfter(NuGetVersion.Parse(ordered[at - 1])), $"{ordered[at]} comes after {ordered[at - 1]}");
        Expect.True(NuGetVersion.Parse("1.5").Equals(NuGetVersion.Parse("1.5.0")), "1.5 is 1.5.0");
        Expect.True(NuGetVersion.Parse("1.5.0-TEST.1").Equals(NuGetVersion.Parse("1.5.0-test.1")), "a label's letters are taken whatever their case");
        Expect.True(NuGetVersion.Parse("1.5.0+build.7").Equals(NuGetVersion.Parse("1.5.0")), "the build's part changes nothing");
        foreach (string wrong in (string[])["", "v1", "1.", "1.2.3.4.5", "1.0-", "1..2"])
            Expect.Throws<FormatException>(() => NuGetVersion.Parse(wrong));
    }

    /// <summary>The project's mods are read on the branch the game was released from: a release's own branch, main for an unstable build or a developer's.</summary>
    [Check]
    public void TheProjectsModsAreReadOnTheBranchTheGameWasReleasedFrom()
    {
        Expect.Equal("release/v2.0.0", ModRepository.ProjectBranch(NuGetVersion.Parse("2.0.0")), "2.0.0");
        Expect.Equal("release/v2.0.0", ModRepository.ProjectBranch(NuGetVersion.Parse("2.0.8")), "2.0.8");
        Expect.Equal("release/v1.3.0", ModRepository.ProjectBranch(NuGetVersion.Parse("1.3.12")), "1.3.12");
        Expect.Equal("main", ModRepository.ProjectBranch(NuGetVersion.Parse("2.1.0-unstable.9")), "2.1.0-unstable.9");
        Expect.Equal("main", ModRepository.ProjectBranch(null), "a developer's build");
    }

    /// <summary>
    /// A mod installed by a game before 2.1.0, whose manifest gives no revision, is offered the repository's as an update,
    /// which MOD ERROR offers where that mod stops play (#5389); so is one a later game installed, at a later revision than
    /// the repository offers this game (#5977); one at the repository's revision is not.
    /// </summary>
    [Check]
    public void AModInstalledAtAnotherRevisionIsOfferedTheRepositorys()
    {
        using var play = new GameModsChecks.ModPlay();
        var offered = new RepositoryMod("tree", "commit", new Engine.Values.ModManifestData { Id = "older", Name = "Older", Revision = 3 });
        play.Install("older", static _ => { });
        Expect.True(offered.Updates(play.Mods.Find("older")), "one with no revision is updated");
        play.Install("older", static _ => { }, "\"revision\": 3");
        Expect.False(offered.Updates(play.Mods.Find("older")), "one at the same revision is not");
        play.Install("older", static _ => { }, "\"revision\": 4");
        Expect.True(offered.Updates(play.Mods.Find("older")), "one a later game installed is taken back to this game's");
    }

    /// <summary>
    /// A mod a later game installed, whose repository and revision it keeps in the list of mods and not in the mod's manifest,
    /// is known by them here, and they are still there once this game has written the list (#5977). It is off and cannot be
    /// switched on until it is installed again, and is then on again, as the player had it.
    /// </summary>
    [Check]
    public void AModALaterGameInstalledKeepsWhereItIsFrom()
    {
        string folder = Path.Combine(Path.GetTempPath(), "later-mods-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(folder, "later"));
        try
        {
            File.WriteAllText(Path.Combine(folder, "later", "mod.json"), """{ "id": "later", "name": "Later" }""");
            File.WriteAllText(Path.Combine(folder, "installed.json"), """{ "mods": [{ "id": "later", "on": true, "source": "somebody/mods", "revision": 36 }], "sources": [] }""");
            new InstalledMods(folder, static _ => false).Move("later", 0);
            var mods = new InstalledMods(folder, static _ => false);
            InstalledMod later = mods.Find("later");
            Expect.Equal(("somebody/mods", 36, false, true), (later.Source, later.Revision, later.On, later.NeedsReinstall));
            Expect.Throws<InvalidOperationException>(() => mods.Switch("later", true));
            var offered = new RepositoryMod("tree", "commit", new Engine.Values.ModManifestData { Id = "later", Name = "Later", Source = "somebody/mods", Revision = 21 });
            Expect.True(offered.Updates(later), "this game's own is offered in its place");
            InstalledMod again = mods.Install(staging => File.WriteAllText(Path.Combine(staging, "mod.json"), """{ "id": "later", "name": "Later", "source": "somebody/mods", "revision": 21 }"""));
            Expect.Equal((true, false), (again.On, again.NeedsReinstall));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A mod installed from a repository must be installed again in an earlier version of the game than installed it, and in no other; one from no repository never (#5977).</summary>
    [Check]
    public void AModIsInstalledAgainOnlyInAnEarlierGame()
    {
        string folder = Path.Combine(Path.GetTempPath(), "downgraded-mods-" + Guid.NewGuid().ToString("N"));
        try
        {
            InstalledMods As(string? version) => new(folder, static _ => false, version is null ? null : NuGetVersion.Parse(version));
            InstalledMods by = As("2.3.0-unstable.15");
            by.Install(staging => File.WriteAllText(Path.Combine(staging, "mod.json"), """{ "id": "from", "name": "From", "source": "somebody/mods", "revision": 5 }"""));
            by.Install(staging => File.WriteAllText(Path.Combine(staging, "mod.json"), """{ "id": "own", "name": "Own" }"""));
            foreach ((string? version, bool again) in new (string?, bool)[] { ("2.2.16", true), ("2.3.0-unstable.14", true), ("2.3.0-unstable.15", false), ("2.3.0", false), (null, false) })
            {
                InstalledMods mods = As(version);
                mods.Move("own", 0);
                Expect.Equal((again, !again, true), (mods.Find("from").NeedsReinstall, mods.Find("from").On, mods.Find("own").On), version ?? "a developer's build");
            }
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>
    /// A mod whose repository's list gives its files has those, with nothing asked of GitHub (#5820); one whose list gives
    /// none, as a repository made for an earlier game, has none listed, and is asked of GitHub's API.
    /// </summary>
    [Check]
    public void AModsFilesAreThoseItsRepositorysListGives()
    {
        var listed = new Engine.Values.ModRepositoryData();
        listed.Deserialize("""{ "mods": { "with": { "name": "With", "files": { "needs.json": 12, "looks/a b.json": 5000000000 } }, "without": { "name": "Without" } } }""");
        Expect.True(listed.Mods["without"].Files is null, "a list that gives no files is read as giving none");
        var offered = new RepositoryMod("tree", "commit", ModRepository.Described("with", listed.Mods["with"], "somebody/mods")) { Files = listed.Mods["with"].Files };
        var github = new Engine.Core.GitHub("somebody/mods", "checks", (Godot.SceneTree)Godot.Engine.GetMainLoop());
        System.Threading.Tasks.Task<IReadOnlyDictionary<string, long>> files = ModRepository.ReleaseFiles(offered, github);
        Expect.True(files.IsCompletedSuccessfully, "the files are known at once");
        Expect.Equal("looks/a b.json 5000000000, needs.json 12", string.Join(", ", files.Result.OrderBy(file => file.Key, StringComparer.Ordinal).Select(file => $"{file.Key} {file.Value}")));
    }

    /// <summary>A file downloaded is never taken as Git LFS's pointer to one.</summary>
    [Check]
    public void APointerOfGitLfsIsRefused()
    {
        ModRepository.RefusePointer("hello\n"u8.ToArray(), "Mods/a/Release/hello.txt");
        Expect.Throws<InvalidDataException>(() => ModRepository.RefusePointer("version https://git-lfs.github.com/spec/v1\noid sha256:00\nsize 1\n"u8.ToArray(), "Mods/a/Release/music.pcm"));
    }
}
