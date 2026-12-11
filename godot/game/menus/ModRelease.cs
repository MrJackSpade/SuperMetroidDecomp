using System.Security.Cryptography;
using System.Threading.Tasks;
using Engine.Content;
using Godot;

namespace Game.Menus;

/// <summary>
/// What of a GitHub release a mod is installed from (#4860): its one zip, and that the zip downloaded is the one GitHub
/// published, by the SHA-256 GitHub gives of it.
/// </summary>
public static class ModRelease
{
    /// <summary>How GitHub's digest of a file begins, before the SHA-256's hexadecimal.</summary>
    private const string Sha256 = "sha256:";

    /// <summary>
    /// Installs into <paramref name="mods"/> the mod the newest release of <paramref name="repository"/> carries, its one zip
    /// checked against the SHA-256 GitHub publishes of it; where that release is <paramref name="installed"/>, the one
    /// installed, installs nothing and gives null. The archive is installed apart from the frames.
    /// </summary>
    /// <exception cref="IOException">GitHub could not be asked, or did not answer.</exception>
    /// <exception cref="InvalidDataException">The release carries no one zip, GitHub publishes no SHA-256 of it, the download is not that, or the mod cannot be installed.</exception>
    public static async Task<InstalledMod?> InstallNewest(InstalledMods mods, string repository, string? installed, SceneTree frames)
    {
        ArgumentNullException.ThrowIfNull(mods);
        ArgumentException.ThrowIfNullOrWhiteSpace(repository);
        var release = new Rebirth.Values.GitHubReleaseData();
        release.Deserialize(System.Text.Encoding.UTF8.GetString(await GitHub.Get($"{GitHub.Api}/repos/{repository}/releases/latest", frames)));
        if (release.TagName == installed)
            return null;
        (Rebirth.Values.GitHubAssetData zip, string published) = ArchiveOf(release, repository);
        byte[] archive = await GitHub.Get(zip.BrowserDownloadUrl, frames);
        Check(archive, zip.Name, published);
        return await Task.Run(() => mods.Install(archive, release.TagName));
    }

    /// <summary>The release's one zip, and the SHA-256 GitHub publishes of it.</summary>
    /// <exception cref="InvalidDataException">The release carries no zip, or more than one, or GitHub publishes no SHA-256 of it.</exception>
    public static (Rebirth.Values.GitHubAssetData Zip, string Sha256) ArchiveOf(Rebirth.Values.GitHubReleaseData release, string repository)
    {
        ArgumentNullException.ThrowIfNull(release);
        Rebirth.Values.GitHubAssetData[] zips = [.. release.Assets.Where(asset => asset.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))];
        if (zips.Length != 1)
            throw new InvalidDataException($"The release {release.TagName} of {repository} carries {zips.Length} zips; a mod's release carries one.");
        Rebirth.Values.GitHubAssetData zip = zips[0];
        if (zip.Digest is not { } digest || !digest.StartsWith(Sha256, StringComparison.Ordinal))
            throw new InvalidDataException($"GitHub publishes no SHA-256 of {zip.Name}.");
        return (zip, digest[Sha256.Length..]);
    }

    /// <summary>Checks that <paramref name="downloaded"/>, the file <paramref name="name"/>, has the SHA-256 <paramref name="published"/>.</summary>
    /// <exception cref="InvalidDataException">It has another.</exception>
    public static void Check(byte[] downloaded, string name, string published)
    {
        ArgumentNullException.ThrowIfNull(downloaded);
        string got = Convert.ToHexStringLower(SHA256.HashData(downloaded));
        if (!string.Equals(got, published, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"{name} downloaded has the SHA-256 {got}, not the {published} GitHub publishes.");
    }
}
