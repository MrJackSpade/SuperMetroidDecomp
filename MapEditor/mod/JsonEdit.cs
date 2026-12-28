using Engine.Json;

namespace MapEditor;

/// <summary>
/// Changes to a JSON object, each a new object with every other member as it was and where it was: the mod's state is never
/// changed in place, so that what is undone is what was there before.
/// </summary>
internal static class JsonEdit
{
    /// <summary>The object with <paramref name="name"/> given <paramref name="value"/>: in its place where it is there already, or else last.</summary>
    public static JsonObject With(this JsonObject of, string name, JsonValue value)
    {
        var made = new JsonObject();
        bool given = false;
        foreach ((string key, JsonValue each) in of.Members)
        {
            made.Add(key, key == name ? value : each);
            given |= key == name;
        }

        return given ? made : made.Add(name, value);
    }

    /// <summary>The object without <paramref name="name"/>.</summary>
    public static JsonObject Without(this JsonObject of, string name)
    {
        var made = new JsonObject();
        foreach ((string key, JsonValue each) in of.Members)
        {
            if (key != name)
                made.Add(key, each);
        }

        return made;
    }

    /// <summary>The object with the one named <paramref name="name"/> within it made what <paramref name="change"/> makes of it; an empty one where there is none.</summary>
    public static JsonObject Within(this JsonObject of, string name, Func<JsonObject, JsonObject> change) =>
        of.With(name, change(of[name] as JsonObject ?? new JsonObject()));

    /// <summary>The object without the members a mod takes away, which it gives as null.</summary>
    public static JsonObject WithoutNulls(this JsonObject of)
    {
        var made = new JsonObject();
        foreach ((string key, JsonValue each) in of.Members)
        {
            if (each is not JsonNull)
                made.Add(key, each);
        }

        return made;
    }

    /// <summary>The words <paramref name="name"/> gives; empty where it gives none.</summary>
    public static string Text(this JsonObject of, string name) => (of[name] as JsonText)?.Value ?? "";

    /// <summary>The numbers of the list <paramref name="name"/> gives, whole; null where it gives none.</summary>
    public static int[]? Numbers(this JsonObject of, string name) =>
        of[name] is JsonArray list ? [.. list.Items.OfType<JsonNumber>().Select(number => (int)Math.Round(number.Value))] : null;

    /// <summary>A list of whole numbers.</summary>
    public static JsonArray List(params int[] numbers) => new([.. numbers.Select(number => new JsonNumber(number))]);

    /// <summary><paramref name="wanted"/>, or the first of it with a number after that <paramref name="taken"/> has not.</summary>
    public static string Free(string wanted, Func<string, bool> taken)
    {
        string name = wanted;
        for (int number = 2; taken(name); number++)
            name = wanted + number;
        return name;
    }
}
