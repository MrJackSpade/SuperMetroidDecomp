using System.Security.Cryptography;
using Engine.Tests;
using Game.Menus;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>Checks of what of a GitHub release a mod is installed from (#4860): its one zip, checked by the SHA-256 GitHub publishes.</summary>
public sealed class ModReleaseChecks
{
    [Check]
    public void AReleasesOneZipIsTheModWithTheSha256GitHubPublishes()
    {
        GitHubReleaseData release = Release(("notes.txt", "sha256:00"), ("moon-physics.zip", "sha256:ABCD"));
        (GitHubAssetData zip, string sha256) = ModRelease.ArchiveOf(release, "someone/moon");
        Expect.Equal("moon-physics.zip", zip.Name);
        Expect.Equal("ABCD", sha256);
    }

    [Check]
    public void AReleaseWithNoZipOrMoreThanOneOrNoDigestInstallsNothing()
    {
        Expect.Throws<InvalidDataException>(() => ModRelease.ArchiveOf(Release(("notes.txt", "sha256:00")), "someone/moon"));
        Expect.Throws<InvalidDataException>(() => ModRelease.ArchiveOf(Release(("a.zip", "sha256:00"), ("b.zip", "sha256:00")), "someone/moon"));
        Expect.Throws<InvalidDataException>(() => ModRelease.ArchiveOf(Release(("a.zip", null)), "someone/moon"));
    }

    [Check]
    public void ADownloadIsTakenOnlyWithTheSha256GitHubPublishes()
    {
        byte[] archive = [1, 2, 3];
        string published = Convert.ToHexStringLower(SHA256.HashData(archive));
        ModRelease.Check(archive, "a.zip", published);
        ModRelease.Check(archive, "a.zip", published.ToUpperInvariant());
        Expect.Throws<InvalidDataException>(() => ModRelease.Check([1, 2, 4], "a.zip", published));
    }

    private static GitHubReleaseData Release(params (string Name, string? Digest)[] assets) => new()
    {
        TagName = "v1",
        Assets = [.. assets.Select(asset => new GitHubAssetData { Name = asset.Name, BrowserDownloadUrl = "https://example.invalid/" + asset.Name, Digest = asset.Digest })],
    };
}
