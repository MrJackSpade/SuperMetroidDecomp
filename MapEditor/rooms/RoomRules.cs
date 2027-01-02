using Engine.Json;

namespace MapEditor;

/// <summary>
/// A room's rules, its events (its file's <c>rules</c>, the game's <c>MomentRule</c>): each follows a moment, by whom it names if it names
/// one, if its condition holds, and does what it gives, in order: records facts, lays a patch of the room's tiles, brings in an enemy, tells
/// a thing of the room a word, plays a sound, shows a message, and runs a file of the mod's code, whose function <c>on_</c> and the
/// moment's name is given the room and what the moment is by.
/// </summary>
internal static class RoomRules
{
    /// <summary>What a room's file calls its rules.</summary>
    public const string Rules = "rules";

    /// <summary>The names of a room's rules, in order.</summary>
    /// <param name="room">The room's file.</param>
    public static IReadOnlyList<string> Of(JsonObject room) => [.. (room[Rules] as JsonObject)?.Members.Select(rule => rule.Key) ?? []];

    /// <summary>One of a room's rules; null where it has none of the name.</summary>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The rule's name.</param>
    public static JsonObject? RuleOf(JsonObject room, string name) => (room[Rules] as JsonObject)?[name] as JsonObject;

    /// <summary>The mod with a rule added to a room, following a moment and doing nothing yet.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="moment">The moment it follows, by its name.</param>
    /// <param name="added">Its name.</param>
    public static ModState Added(ModProject project, ModState state, string room, string moment, out string added)
    {
        JsonObject rules = project.Room(room)[Rules] as JsonObject ?? new JsonObject();
        string name = JsonEdit.Free("on_" + moment, taken => rules[taken] is not null);
        added = name;
        return state.EditRoom(project, room, json => json.Within(Rules, all => all.With(name, new JsonObject().Add("on", new JsonText(moment)))));
    }

    /// <summary>The mod with one of a room's rules deleted, and its code with it.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The rule's name.</param>
    public static ModState Deleted(ModProject project, ModState state, string room, string name)
    {
        if (RuleOf(project.Room(room), name)?.Text("runs") is { Length: > 0 } code)
            state = state.WithText(code, null);
        return state.EditRoom(project, room, json =>
        {
            JsonObject left = json.Within(Rules, all => all.Without(name));
            return ((JsonObject)left[Rules]!).Members.Count == 0 ? left.Without(Rules) : left;
        });
    }

    /// <summary>The mod with one of a rule's settings given; none, to leave it unsaid.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The rule's name.</param>
    /// <param name="setting">The setting's name in the room's file.</param>
    /// <param name="value">Its value; null, or empty words, to leave it unsaid.</param>
    public static ModState With(ModProject project, ModState state, string room, string name, string setting, JsonValue? value) =>
        state.EditRoom(project, room, json => json.Within(Rules, all => all.Within(name, rule =>
            value is null or JsonText { Value.Length: 0 } or JsonArray { Items.Count: 0 } ? rule.Without(setting) : rule.With(setting, value))));

    /// <summary>
    /// The mod with a rule given code of its own to run: a file whose one function follows the rule's moment, given the room and what the
    /// moment is by.
    /// </summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The rule's name.</param>
    /// <param name="file">The code's file.</param>
    public static ModState WithCode(ModProject project, ModState state, string room, string name, out string file)
    {
        string moment = RuleOf(project.Room(room), name)?.Text("on") ?? "";
        string made = JsonEdit.Free($"code/{Path.GetFileNameWithoutExtension(room)}_{name}", taken => state.TextOf(project, taken + ".luau") is not null) + ".luau";
        file = made;
        return With(project, state.WithText(made, $$"""
            --!strict
            -- Run as the rule's moment comes and its condition holds: given the room, and what the moment is by.
            local Rule = {}

            function Rule.on_{{moment}}(_room, _by)
            end

            return Rule

            """.ReplaceLineEndings("\n")), room, name, "runs", new JsonText(made));
    }

    /// <summary>The mod with a rule running no code of its own, its file gone.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="name">The rule's name.</param>
    public static ModState WithoutCode(ModProject project, ModState state, string room, string name) =>
        RuleOf(project.Room(room), name)?.Text("runs") is { Length: > 0 } code ? With(project, state.WithText(code, null), room, name, "runs", null) : state;
}
