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
    /// <param name="facing">
    /// The way the thing faces as it starts, as the game names a way ("left", "right"); empty for one that faces no way. Where its
    /// first timeline is one of a pair named by the ways, as an enemy's "idle_left" and "idle_right" (<c>Facing.Sided</c>), the
    /// one of the way it faces is its first.
    /// </param>
    public static TimelineStep? StepOf(ContentLibrary content, string definition, string restTimeline, string facing)
    {
        if (FirstShowing(TimelineOf(content, definition, facing)) is { } step)
            return step;
        if (Read(content, definition).Text("picture") is { Length: > 0 } picture)
            return new TimelineStep(picture, 1, []);
        return restTimeline.Length > 0 ? FirstShowing(content.Data<TimelineData>(restTimeline)) : null;
    }

    /// <summary>The timeline a thing is first seen by, as <see cref="StepOf"/> finds it: its first, of the way it faces; null for none.</summary>
    /// <inheritdoc cref="StepOf"/>
    public static FrameTimeline? TimelineOf(ContentLibrary content, string definition, string facing)
    {
        JsonObject said = Read(content, definition);
        KeyValuePair<string, JsonValue>[] timelines = [.. (said["timelines"] as JsonObject)?.Members.Where(each => each.Value is JsonObject) ?? []];
        JsonObject? first = timelines.Length == 0 ? null : (JsonObject)timelines[0].Value;
        if (first is not null && facing.Length > 0 && SidedBase(timelines[0].Key) is { } sided
            && timelines.FirstOrDefault(each => each.Key == $"{sided}_{facing}").Value is JsonObject faced)
            first = faced;
        TimelineData? timeline = first is not null
            ? Parsed(first) : said.Text("timeline") is { Length: > 0 } file && content.Has(file) ? content.Data<TimelineData>(file) : null;
        return timeline is null ? null : FrameTimeline.From(timeline);
    }

    /// <summary>
    /// Which step of a timeline is shown an update after it starts, as a visual plays it: going round from the step it loops to, or
    /// staying on its last where it loops to none; a step that shows nothing leaves the one before it shown. Null where the timeline
    /// shows no more than one picture, which nothing moves.
    /// </summary>
    /// <param name="timeline">The timeline.</param>
    /// <param name="update">How many updates since it started.</param>
    public static int? StepAt(FrameTimeline timeline, int update)
    {
        if (timeline.Steps.Where(step => step.Picture.Length > 0).Select(step => step.Picture).Distinct().Count() < 2 || timeline.Updates <= 0)
            return null;
        int loopsFrom = timeline.Steps.Take(timeline.LoopsTo ?? 0).Sum(step => step.Updates);
        if (update >= timeline.Updates)
        {
            if (timeline.LoopsTo is null)
                update = timeline.Updates - 1;
            else if (timeline.Updates > loopsFrom)
                update = loopsFrom + ((update - loopsFrom) % (timeline.Updates - loopsFrom));
        }

        int shown = -1;
        for (int at = 0, start = 0; at < timeline.Steps.Count && start <= update; start += timeline.Steps[at].Updates, at++)
        {
            if (timeline.Steps[at].Picture.Length > 0)
                shown = at;
        }

        return shown < 0 ? null : shown;
    }

    /// <summary>Where the corner of a thing's pictures lies from its place, as its definition gives it to its visuals; null where it gives none.</summary>
    /// <param name="content">The library the definition is read from.</param>
    /// <param name="definition">The definition's path.</param>
    public static Godot.Vector2I? OffsetOf(ContentLibrary content, string definition) =>
        Read(content, definition)["picture_offset"] is JsonObject offset
            ? new Godot.Vector2I((int)((JsonNumber)offset["x"]!).Value, (int)((JsonNumber)offset["y"]!).Value) : null;

    /// <summary>What a timeline named for a way is named before the way ("idle" of "idle_left"); null for one named for none.</summary>
    private static string? SidedBase(string timeline) =>
        new[] { "_left", "_right" }.FirstOrDefault(way => timeline.EndsWith(way, StringComparison.Ordinal)) is { } way ? timeline[..^way.Length] : null;

    /// <summary>A definition's values.</summary>
    private static JsonObject Read(ContentLibrary content, string definition) => (JsonObject)JsonValue.Parse(content.Read(definition, static text => text));

    /// <summary>The first step of a timeline that shows a picture, or pieces; null for none.</summary>
    private static TimelineStep? FirstShowing(TimelineData? timeline) => timeline is null ? null : FirstShowing(FrameTimeline.From(timeline));

    /// <inheritdoc cref="FirstShowing(TimelineData)"/>
    private static TimelineStep? FirstShowing(FrameTimeline? timeline) => timeline?.Steps.FirstOrDefault(step => step.Picture.Length > 0);

    /// <summary>A timeline a definition writes within itself.</summary>
    private static TimelineData Parsed(JsonObject written)
    {
        var timeline = new TimelineData();
        timeline.Deserialize(written.ToString());
        return timeline;
    }
}
