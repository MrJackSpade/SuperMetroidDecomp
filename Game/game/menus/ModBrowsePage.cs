using Engine.Content;

namespace Game.Menus;

/// <summary>
/// BROWSE, on the menu of mods (<see cref="ModsMode"/>): the tag and the words it is narrowed to, the choosing of the tag
/// after or before, and which of the mods offered it lists under them.
/// </summary>
internal sealed class ModBrowsePage
{
    /// <summary>What FIND narrows BROWSE to; empty for every mod.</summary>
    internal string Search { get; set; } = "";

    /// <summary>The tag BROWSE is narrowed to; null for none.</summary>
    internal string? Tag { get; private set; }

    /// <summary>Chooses the tag <paramref name="by"/> after the one chosen, or before it, ALL standing before the first.</summary>
    /// <param name="by">How many tags on, back where it is less than nought.</param>
    /// <param name="offered">The mods the repositories offer, as read; null while they are not.</param>
    internal void NextTag(int by, IReadOnlyList<RepositoryMod>? offered)
    {
        IReadOnlyList<string> tags = TagsOffered(offered);
        int at = Tag is null ? -1 : tags.ToList().FindIndex(tag => string.Equals(tag, Tag, StringComparison.OrdinalIgnoreCase));
        int next = (at + 1 + by + tags.Count + 1) % (tags.Count + 1) - 1;
        Tag = next < 0 ? null : tags[next];
    }

    /// <summary>The tags of the mods <paramref name="offered"/>, each once, in order.</summary>
    private static IReadOnlyList<string> TagsOffered(IReadOnlyList<RepositoryMod>? offered) => [.. (offered ?? []).SelectMany(mod => mod.Manifest.Tags ?? [])
        .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase)];

    /// <summary>
    /// The mods <paramref name="offered"/> that BROWSE lists under its TAG and FIND: all of them until a tag is chosen or
    /// something found; then those with the tag whose name, maker, id, description or a tag holds what was found. A to Z by
    /// name, as INSTALLED lists them.
    /// </summary>
    /// <param name="offered">The mods the repositories offer, as read; null while they are not.</param>
    internal IEnumerable<RepositoryMod> Found(IReadOnlyList<RepositoryMod>? offered) => (offered ?? []).Where(mod =>
        (Tag is null || (mod.Manifest.Tags ?? []).Contains(Tag, StringComparer.OrdinalIgnoreCase))
        && (Search.Length == 0 || new[] { mod.Manifest.Name, mod.Manifest.Author, mod.Id, mod.Manifest.Description }.Concat(mod.Manifest.Tags ?? [])
            .Any(words => words?.Contains(Search, StringComparison.OrdinalIgnoreCase) == true)))
        .OrderBy(mod => mod.Manifest.Name, StringComparer.OrdinalIgnoreCase).ThenBy(mod => mod.Id, StringComparer.Ordinal).ThenBy(mod => mod.Repository, StringComparer.OrdinalIgnoreCase);
}
