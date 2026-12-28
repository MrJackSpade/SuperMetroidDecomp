using Engine.Json;

namespace MapEditor;

/// <summary>Making an area the game has not: its map, with nothing on it yet, and its name. Its map's pictures are those of an area of the game's.</summary>
internal static class NewArea
{
    /// <summary>The file that gives each area its name on the HUD.</summary>
    private const string Styles = "hud/styles.json";

    /// <summary>The words an area is called by in the game.</summary>
    private static string WordsOf(string area) => $"pause_area_{area}";

    /// <summary>The state with an area made.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="name">What it is called.</param>
    /// <param name="like">The area whose map's pictures it is drawn with.</param>
    /// <param name="area">Its name in the game's files.</param>
    /// <exception cref="InvalidDataException">Its name has no letter or figure, or is another area's.</exception>
    public static ModState Make(ModProject project, ModState state, string name, string like, out string area)
    {
        area = Words.FileNameOf(name);
        if (area.Length == 0)
            throw new InvalidDataException(Words.Of("area_needs_name"));
        if (project.Areas.Contains(area))
            throw new InvalidDataException(Words.Of("area_exists", Words.Named(area)));
        string id = area, path = AreaMap.FileOf(area);
        JsonObject map = project.Area(AreaMap.FileOf(like)).With("name", new JsonText(id)).With("revealed_by", new JsonText($"map revealed: {id}"))
            .With("cells", new JsonArray([])).With("markers", new JsonArray([])).With("labels", new JsonArray([]));
        state = state with { Areas = state.Areas.SetItem(path, map), Gone = state.Gone.Except([path, AreaMap.HudFileOf(path)]) };
        state = state.EditOwn(project, Styles, said => said.WithAt(["names", "areas", id], new JsonText(WordsOf(id))));
        return state.WithWords(project, WordsOf(id), name.Trim().ToUpperInvariant());
    }

    /// <summary>The state without one of the mod's own areas, which has no room.</summary>
    public static ModState Deleted(ModProject project, ModState state, string area)
    {
        string path = AreaMap.FileOf(area);
        state = state with { Areas = state.Areas.Remove(path), Gone = state.Gone.Union([path, AreaMap.HudFileOf(path)]) };
        state = state.EditOwn(project, Styles, said => said.WithAt(["names", "areas", area], null));
        return state.WithWords(project, WordsOf(area), null);
    }

    /// <summary>The state with an area of another mod's, whole but for the cells of its map.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="from">The mod that has the area.</param>
    /// <param name="area">The area.</param>
    public static ModState Copied(ModProject project, ModState state, ModProject from, string area)
    {
        state = Make(project, state, area, project.Areas[0], out _);
        string path = AreaMap.FileOf(area);
        state = state with { Areas = state.Areas.SetItem(path, from.Area(path).With("cells", new JsonArray([]))) };
        foreach (string language in project.Game.DataNamesIn("languages").Select(language => $"languages/{language}.json"))
        {
            if (from.State.Own(from, language)[WordsOf(area)] is { } words)
                state = state.EditOwn(project, language, said => said.With(WordsOf(area), words));
        }

        return state;
    }
}
