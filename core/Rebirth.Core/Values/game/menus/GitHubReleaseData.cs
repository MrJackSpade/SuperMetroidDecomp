namespace Rebirth.Values;

/// <summary>A release as GitHub lists it: its tag, its page and its files, of all it gives.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubReleaseData
{
    /// <summary>Its tag.</summary>
    public string TagName { get; set; } = "";

    /// <summary>Its page.</summary>
    public string HtmlUrl { get; set; } = "";

    /// <summary>The files published with it, a mod's archive among them (#4860).</summary>
    public List<GitHubAssetData> Assets { get; set; } = [];
}

/// <summary>A file published with a release, as GitHub lists it: its name, where it is downloaded from, and its digest.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubAssetData
{
    /// <summary>Its file's name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Where it is downloaded from.</summary>
    public string BrowserDownloadUrl { get; set; } = "";

    /// <summary>The digest GitHub publishes for it, <c>sha256:</c> and the hexadecimal SHA-256; none where GitHub gives none.</summary>
    public string? Digest { get; set; }
}
