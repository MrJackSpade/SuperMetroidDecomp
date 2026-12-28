using Engine.Json;

namespace MapEditor;

/// <summary>
/// What a new thing is told as it is put in a room: what the game's own rooms tell most of its kind, those drawn with the room's graphics
/// before any other, so that it looks and behaves as one of them does. A name each of them has of its own, as what is taken is remembered
/// by, is made for it.
/// </summary>
internal sealed class UsualSettings
{
    /// <summary>What is of one thing's own place, or of the room about it, and never another's.</summary>
    private static readonly HashSet<string> Own = new(StringComparer.Ordinal)
    {
        "kind", "definition", "at", "parts", "present_when", "doorway_of", "leads_to_room", "leads_to_exit", "way_out", "layout_file", "drips_file",
    };

    /// <summary>The mod whose game's rooms are asked.</summary>
    private readonly ModProject _project;

    /// <summary>Every thing of the game's rooms, by what it is, with the graphics of its room.</summary>
    private readonly ILookup<string, (string Graphics, JsonObject Thing)> _things;

    /// <summary>Reads the things of the game's rooms.</summary>
    public UsualSettings(ModProject project)
    {
        _project = project;
        _things = project.Game.Rooms.Select(room => project.Beneath(room)!).SelectMany(room => ModProject.LayoutsOf(room) is [var layout, ..]
                ? AllOf(room.ThingsOf()).Select(thing => (Graphics: GraphicsOf(layout), Thing: thing)) : [])
            .ToLookup(each => RoomEdits.WhatIs(each.Thing), StringComparer.Ordinal);
    }

    /// <summary>The things of an object of them, and those that stand on each.</summary>
    private static IEnumerable<JsonObject> AllOf(JsonObject things) => things.Members.Select(each => each.Value).OfType<JsonObject>()
        .SelectMany(thing => thing["parts"] is JsonObject parts ? AllOf(parts).Prepend(thing) : [thing]);

    /// <summary>The set of graphics a layout's file is named for.</summary>
    private static string GraphicsOf(string layout) => Path.GetFileNameWithoutExtension(layout) is var name && name.LastIndexOf("_in_", StringComparison.Ordinal) is var at and >= 0 ? name[(at + 4)..] : "";

    /// <summary>A new thing of what is asked for, with the settings usual of it.</summary>
    /// <param name="what">The file that defines it, or its kind.</param>
    /// <param name="room">The file of the room it is put in.</param>
    /// <param name="graphics">The set of graphics that room is drawn with.</param>
    public JsonObject New(string what, string room, string graphics)
    {
        JsonObject made = new JsonObject().Add(what.EndsWith(".json", StringComparison.Ordinal) ? "definition" : "kind", new JsonText(what));
        // The game's rooms have none of what the mod makes: it is told what the one it is made from is.
        string known = what;
        while (!_things.Contains(known) && MadeThings.FromOf(_project, known) is { Length: > 0 } from)
            known = from;
        JsonObject[] all = [.. _things[known].Select(each => each.Thing)], near = [.. _things[known].Where(each => each.Graphics == graphics).Select(each => each.Thing)];
        IReadOnlyDictionary<string, SettingForm> forms = _project.FormsOf(what);
        foreach (string setting in all.SelectMany(thing => thing.Members.Select(member => member.Key)).Distinct().Where(name => !Own.Contains(name)))
        {
            JsonValue[] everywhere = [.. all.Select(thing => thing[setting]).OfType<JsonValue>()];
            // What names another thing of its room names none in this one.
            // One with code of its own may be of another class than what it is made from, with none of that one's settings.
            if (known != what && !forms.ContainsKey(setting))
                continue;
            if (everywhere.Length * 2 <= all.Length || forms.GetValueOrDefault(setting) is SettingForm.Thing or SettingForm.Condition or SettingForm.Json)
                continue;
            if (everywhere.All(value => value is JsonText) && everywhere.Length == all.Length && setting is "remembered_as" or "resumes_at")
            {
                made = made.With(setting, new JsonText(RoomEdits.FreeMemory(_project, room, Path.GetFileNameWithoutExtension(what))));
                continue;
            }

            JsonValue[] here = [.. near.Select(thing => thing[setting]).OfType<JsonValue>()];
            made = made.With(setting, (here.Length > 0 ? here : everywhere).GroupBy(value => value.ToString()).MaxBy(each => each.Count())!.First());
        }

        return made;
    }
}
