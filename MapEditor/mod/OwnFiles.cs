using Engine.Json;

namespace MapEditor;

/// <summary>
/// The mod's own text files beside its rooms and maps, each as it is in the mod: a data file says there only what the mod adds to the
/// game's. What is changed of one is kept whole in the mod's state (<see cref="ModState.Texts"/>), so that it is undone as all else is.
/// </summary>
internal static class OwnFiles
{
    /// <summary>What the mod has at a path; null where it has no file there.</summary>
    public static string? TextOf(this ModState state, ModProject project, string path) =>
        state.Texts.TryGetValue(path, out string? changed) ? changed : state.Gone.Contains(path) ? null : project.OpenedText(path);

    /// <summary>What the mod's data file at a path says; nothing where it has none.</summary>
    public static JsonObject Own(this ModState state, ModProject project, string path) =>
        state.TextOf(project, path) is { } text ? (JsonObject)JsonValue.Parse(text) : new JsonObject();

    /// <summary>The state with a file of the mod's holding a text; null for no such file.</summary>
    public static ModState WithText(this ModState state, string path, string? text) => text is null
        ? state with { Texts = state.Texts.Remove(path), Gone = state.Gone.Add(path) }
        : state with { Texts = state.Texts.SetItem(path, text), Gone = state.Gone.Remove(path) };

    /// <summary>The state with one of the mod's data files saying something else; one that says nothing is no file.</summary>
    public static ModState EditOwn(this ModState state, ModProject project, string path, Func<JsonObject, JsonObject> change) =>
        change(state.Own(project, path)) is { Members.Count: > 0 } said ? state.WithText(path, said + "\n") : state.WithText(path, null);

    /// <summary>The state with words of the game's under a name, the same in every language; null for none.</summary>
    public static ModState WithWords(this ModState state, ModProject project, string name, string? words)
    {
        foreach (string language in project.Game.DataNamesIn("languages"))
            state = state.EditOwn(project, $"languages/{language}.json", said => words is null ? said.Without(name) : said.With(name, new JsonText(words)));
        return state;
    }

    /// <summary>The mod's own files of a folder now, by their paths, in order.</summary>
    public static IReadOnlyList<string> OwnIn(this ModState state, ModProject project, string folder) =>
        [.. project.OpenedIn(folder).Where(path => !state.Gone.Contains(path)).Union(state.Texts.Keys.Where(path => Path.GetDirectoryName(path)?.Replace('\\', '/') == folder)).Order(StringComparer.Ordinal)];

    /// <summary>A value within an object, by the names that lead to it; null where there is none.</summary>
    public static JsonValue? At(this JsonObject of, params ReadOnlySpan<string> names)
    {
        JsonValue? at = of;
        foreach (string name in names)
            at = (at as JsonObject)?[name];
        return at;
    }

    /// <summary>The object with a value within it, by the names that lead to it; null takes it away, and every object that is then empty.</summary>
    public static JsonObject WithAt(this JsonObject of, ReadOnlySpan<string> names, JsonValue? value)
    {
        if (names.Length == 1)
            return value is null ? of.Without(names[0]) : of.With(names[0], value);
        JsonObject within = (of[names[0]] as JsonObject ?? new JsonObject()).WithAt(names[1..], value);
        return within.Members.Count > 0 ? of.With(names[0], within) : of.Without(names[0]);
    }
}
