using Engine.Content;
using Engine.Json;
using Godot;

namespace MapEditor;

/// <summary>
/// What a definition says a thing is first seen by: the first step of its first timeline, or its one picture. The game's own editor of rooms
/// goes by the same (<c>Engine.Editor.FirstPicture</c>), which only Godot's editor has.
/// </summary>
/// <param name="Picture">The picture's name; empty where the definition gives none.</param>
/// <param name="At">Where its corner lies from the thing's place, beyond what the thing's scene says.</param>
/// <param name="Turn">How it is turned about the thing's place, as one drawing of a door's cap is each way a door faces.</param>
internal readonly record struct FirstSeen(string Picture, Vector2I At, PictureTurn Turn)
{
    /// <summary>What the definition at a path says.</summary>
    public static FirstSeen Of(ContentLibrary content, string definition)
    {
        JsonObject said = Read(content, definition);
        JsonObject? timeline = (said["timelines"] as JsonObject)?.Members.Select(each => each.Value).OfType<JsonObject>().FirstOrDefault();
        if (timeline is null && said.Text("timeline") is { Length: > 0 } file && content.Has(file))
            timeline = Read(content, file);
        FirstSeen first = OfTimeline(timeline);
        return new FirstSeen(first.Picture.Length > 0 ? first.Picture : said.Text("picture"), OffsetOf(said, "picture_offset") + first.At, first.Turn);
    }

    /// <summary>What the timeline a file holds is first seen by.</summary>
    public static FirstSeen OfTimelineFile(ContentLibrary content, string file) => OfTimeline(Read(content, file));

    /// <summary>What a timeline is first seen by: its first step's picture, where the timeline and the step together put it.</summary>
    private static FirstSeen OfTimeline(JsonObject? timeline)
    {
        if (timeline is null || (timeline["steps"] as JsonArray)?.Items.OfType<JsonObject>().FirstOrDefault(step => step.Text("picture").Length > 0) is not { } step)
            return new FirstSeen("", Vector2I.Zero, PictureTurn.None);
        return new FirstSeen(step.Text("picture"), OffsetOf(timeline, "offset") + OffsetOf(step, "offset"), (PictureTurn)Whole(timeline, "turn"));
    }

    /// <summary>A distance an object gives; none where it gives none.</summary>
    private static Vector2I OffsetOf(JsonObject of, string name) => of[name] is JsonObject offset ? new Vector2I(Whole(offset, "x"), Whole(offset, "y")) : Vector2I.Zero;

    /// <summary>A data file's values.</summary>
    private static JsonObject Read(ContentLibrary content, string path) => (JsonObject)JsonValue.Parse(content.Read(path, static text => text));

    /// <summary>A number of an object, whole; 0 where it gives none.</summary>
    private static int Whole(JsonObject of, string name) => of[name] is JsonNumber number ? (int)number.Value : 0;
}
