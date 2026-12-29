using Engine.Content;
using Engine.Json;
using Engine.Shared;
using Engine.Values;

namespace MapEditor;

/// <summary>
/// What a definition says a thing is first seen by, where its class does not say what it shows as its room is entered
/// (<see cref="Game.Rooms.IShownAtRest"/>): the first step that shows anything of its first timeline, read as the game reads a
/// timeline, so that a step of several pieces, and one turned, is shown as the game shows it; or else its one picture. The game's
/// own editor of rooms goes by the first picture too (<c>Engine.Editor.FirstPicture</c>), which only Godot's editor has.
/// </summary>
internal static class FirstSeen
{
    /// <summary>The step a thing is first seen by; null where its definition shows nothing.</summary>
    /// <param name="content">The library the definition is read from.</param>
    /// <param name="definition">The definition's path.</param>
    /// <param name="restTimeline">The timeline's file a station is seen by at rest, where its definition shows nothing; empty for none.</param>
    public static TimelineStep? StepOf(ContentLibrary content, string definition, string restTimeline)
    {
        JsonObject said = Read(content, definition);
        TimelineData? timeline = (said["timelines"] as JsonObject)?.Members.Select(each => each.Value).OfType<JsonObject>().FirstOrDefault() is { } within
            ? Parsed(within) : said.Text("timeline") is { Length: > 0 } file && content.Has(file) ? content.Data<TimelineData>(file) : null;
        if (FirstShowing(timeline) is { } step)
            return step;
        if (said.Text("picture") is { Length: > 0 } picture)
            return new TimelineStep(picture, 1, []);
        return restTimeline.Length > 0 ? FirstShowing(content.Data<TimelineData>(restTimeline)) : null;
    }

    /// <summary>Where the corner of a thing's pictures lies from its place, as its definition gives it to its visuals; null where it gives none.</summary>
    /// <param name="content">The library the definition is read from.</param>
    /// <param name="definition">The definition's path.</param>
    public static Godot.Vector2I? OffsetOf(ContentLibrary content, string definition) =>
        Read(content, definition)["picture_offset"] is JsonObject offset
            ? new Godot.Vector2I((int)((JsonNumber)offset["x"]!).Value, (int)((JsonNumber)offset["y"]!).Value) : null;

    /// <summary>A definition's values.</summary>
    private static JsonObject Read(ContentLibrary content, string definition) => (JsonObject)JsonValue.Parse(content.Read(definition, static text => text));

    /// <summary>The first step of a timeline that shows a picture, or pieces; null for none.</summary>
    private static TimelineStep? FirstShowing(TimelineData? timeline) =>
        timeline is null ? null : FrameTimeline.From(timeline).Steps.FirstOrDefault(step => step.Picture.Length > 0);

    /// <summary>A timeline a definition writes within itself.</summary>
    private static TimelineData Parsed(JsonObject written)
    {
        var timeline = new TimelineData();
        timeline.Deserialize(written.ToString());
        return timeline;
    }
}
