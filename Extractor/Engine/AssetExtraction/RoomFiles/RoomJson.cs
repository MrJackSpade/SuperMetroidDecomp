using System.Globalization;
using System.Text;
using Engine.Json;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// An object of a room's file while the room is made: its members in order, each a value a room's file holds, which may be
/// changed, put in another place among the others, or taken away, as the room's last pass folds what the game lays into what
/// lays it (<see cref="RoomFileWriter"/>). It is written as the engine writes a room's file.
/// </summary>
internal sealed class RoomFields
{
    private readonly List<KeyValuePair<string, object>> _members = [];

    /// <summary>A new object with no members.</summary>
    public RoomFields()
    {
    }

    /// <summary>A new object with the members given, in order.</summary>
    /// <param name="members">The members; a null value is left out.</param>
    public RoomFields(IEnumerable<(string Key, object? Value)> members)
    {
        foreach ((string key, object? value) in members)
        {
            if (value is not null)
                this[key] = value;
        }
    }

    /// <summary>The members' names in order.</summary>
    public IEnumerable<string> Keys => _members.Select(member => member.Key);

    /// <summary>The members in order.</summary>
    public IReadOnlyList<KeyValuePair<string, object>> Members => _members;

    /// <summary>How many members it has.</summary>
    public int Count => _members.Count;

    /// <summary>A member by its name; null for one it has not. Set, it keeps its place, or is added last.</summary>
    /// <param name="key">The member's name.</param>
    public object? this[string key]
    {
        get => IndexOf(key) is int at and >= 0 ? _members[at].Value : null;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            int at = IndexOf(key);
            if (at >= 0)
                _members[at] = new(key, value);
            else
                _members.Add(new(key, value));
        }
    }

    /// <summary>Whether it has a member of the name.</summary>
    /// <param name="key">The name.</param>
    public bool Has(string key) => IndexOf(key) >= 0;

    /// <summary>Sets <paramref name="key"/> to <paramref name="value"/>, and gives these fields back.</summary>
    public RoomFields Then(string key, object value)
    {
        this[key] = value;
        return this;
    }

    /// <summary>
    /// Sets <paramref name="key"/> to <paramref name="value"/> unless it is nought, which a reader takes a number it is not given
    /// to be, and gives these fields back: a file says no more than it means, and the map editor, which writes back only what
    /// is not a setting's default, gives back the file it opened.
    /// </summary>
    public RoomFields ThenUnlessNought(string key, int value) => value == 0 ? this : Then(key, value);

    /// <summary>Where a member of the name stands among the members; -1 for none.</summary>
    /// <param name="key">The name.</param>
    public int IndexOf(string key) => _members.FindIndex(member => member.Key == key);

    /// <summary>Takes a member away; nothing where it has none of the name.</summary>
    /// <param name="key">The name.</param>
    /// <returns>Whether it had one.</returns>
    public bool Remove(string key)
    {
        int at = IndexOf(key);
        if (at < 0)
            return false;
        _members.RemoveAt(at);
        return true;
    }

    /// <summary>Puts a member at a place among the others, taking away one of the same name it had.</summary>
    /// <param name="at">The place, counted among the members as they stand without the one of that name.</param>
    /// <param name="key">The name.</param>
    /// <param name="value">The value.</param>
    public void Insert(int at, string key, object value)
    {
        Remove(key);
        _members.Insert(at, new(key, value));
    }

    /// <summary>A new object with the same members, those that are objects or lists made anew too.</summary>
    public RoomFields Copy()
    {
        var copy = new RoomFields();
        foreach ((string key, object value) in _members)
            copy._members.Add(new(key, CopyOf(value)));
        return copy;
    }

    /// <summary>A value made anew where it is an object or a list.</summary>
    /// <param name="value">The value.</param>
    public static object CopyOf(object value) => value switch
    {
        RoomFields fields => fields.Copy(),
        IReadOnlyList<object> items => items.Select(CopyOf).ToList(),
        _ => value,
    };

    /// <summary>The object as a room's file writes it.</summary>
    public JsonObject ToJson()
    {
        var json = new JsonObject();
        foreach ((string key, object value) in _members)
            json.Add(key, RoomJson.ToJson(value));
        return json;
    }

    /// <summary>The object's text, by which two that are alike are told alike.</summary>
    public override string ToString() => ToJson().ToString();
}

/// <summary>A number of a room's file as it is written: a whole one without a point, and others as the fewest digits that read back as it.</summary>
/// <param name="Written">Its text.</param>
internal readonly record struct RoomNumber(string Written)
{
    /// <summary>A whole number.</summary>
    /// <param name="value">The number.</param>
    public static RoomNumber Of(long value) => new(value.ToString(CultureInfo.InvariantCulture));

    /// <summary>A number as the engine writes a real one: whole ones without a point.</summary>
    /// <param name="value">The number.</param>
    public static RoomNumber Of(double value) => new(value.ToString("R", CultureInfo.InvariantCulture));

    /// <summary>Its value.</summary>
    public double Value => double.Parse(Written, NumberStyles.Float, CultureInfo.InvariantCulture);

    /// <summary>Its value as a whole number.</summary>
    /// <exception cref="InvalidDataException">It is not whole.</exception>
    public int Whole => Value == Math.Floor(Value) ? (int)Value : throw new InvalidDataException($"The number {Written} is not whole.");

    /// <inheritdoc/>
    public override string ToString() => Written;
}

/// <summary>The values a room's file holds, and the conditions it writes.</summary>
internal static class RoomJson
{
    /// <summary>
    /// A value as a room's file writes it: text, a number (<see cref="RoomNumber"/>, or an <see cref="int"/> or a <see cref="double"/>),
    /// true or false, a list, or an object (<see cref="RoomFields"/>).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <exception cref="InvalidDataException">It is of a kind no room's file holds.</exception>
    public static JsonValue ToJson(object value) => value switch
    {
        string text => new JsonText(text),
        bool truth => new JsonBoolean(truth),
        int whole => JsonValue.Parse(RoomNumber.Of(whole).Written),
        long whole => JsonValue.Parse(RoomNumber.Of(whole).Written),
        double real => JsonValue.Parse(RoomNumber.Of(real).Written),
        RoomNumber number => JsonValue.Parse(number.Written),
        RoomFields fields => fields.ToJson(),
        IEnumerable<object> items => new JsonArray([.. items.Select(ToJson)]),
        _ => throw new InvalidDataException($"A room's file holds no {value.GetType().Name}."),
    };

    /// <summary>A value read from a room's file, as <see cref="ToJson"/> writes it.</summary>
    /// <param name="value">The value read.</param>
    public static object FromJson(JsonValue value) => value switch
    {
        JsonText text => text.Value,
        JsonBoolean truth => truth.Value,
        JsonNumber number => new RoomNumber(number.ToString()),
        JsonArray items => items.Items.Select(FromJson).ToList(),
        JsonObject fields => new RoomFields(fields.Members.Select(member => (member.Key, (object?)FromJson(member.Value)))),
        _ => throw new InvalidDataException($"A room's file holds no {value.GetType().Name}."),
    };

    /// <summary>Whether two values are alike, as their text says.</summary>
    /// <param name="one">One.</param>
    /// <param name="other">The other.</param>
    public static bool Alike(object? one, object? other) =>
        one is null ? other is null : other is not null && ToJson(one).ToString() == ToJson(other).ToString();

    /// <summary>A place, a size or a rectangle: whole numbers in a list.</summary>
    /// <param name="numbers">The numbers.</param>
    public static List<object> Numbers(params int[] numbers) => [.. numbers.Select(number => (object)number)];

    /// <summary>A list of text.</summary>
    /// <param name="items">The items.</param>
    public static List<object> Texts(IEnumerable<string> items) => [.. items.Select(item => (object)item)];

    /// <summary>A question about a name, as { "fact_recorded": "planet_awake" }.</summary>
    /// <param name="kind">The question, as the file names it.</param>
    /// <param name="about">What it is about.</param>
    public static RoomFields Asks(string kind, string about) => new() { [kind] = about };

    /// <summary>The conditions joined, as { "all": [...] }.</summary>
    /// <param name="kind">all, any or none.</param>
    /// <param name="parts">The conditions.</param>
    public static RoomFields Joined(string kind, IEnumerable<RoomFields> parts) => new() { [kind] = parts.Cast<object>().ToList() };

    /// <summary>Whether a fact is recorded.</summary>
    /// <param name="name">The fact.</param>
    public static RoomFields Fact(string name) => Asks("fact_recorded", name);

    /// <summary>Whether the player has collected an item of equipment.</summary>
    /// <param name="equipment">The equipment.</param>
    public static RoomFields Owns(string equipment) => Asks("player_collected", equipment);

    /// <summary>Whether the player carries some of an amount.</summary>
    /// <param name="amount">The amount.</param>
    public static RoomFields Carries(string amount) => Asks("player_carries", amount);

    /// <summary>Whether a thing placed in the room is gone.</summary>
    /// <param name="placed">The thing, by its name.</param>
    public static RoomFields Gone(string placed) => Asks("placed_thing_gone", placed);

    /// <summary>Whether so many of the room's enemies have been killed.</summary>
    /// <param name="count">How many.</param>
    public static RoomFields Killed(int count) => Asks("enemies_killed", count.ToString(CultureInfo.InvariantCulture));

    /// <summary>Whether the room was entered at an entry point.</summary>
    /// <param name="entry">The entry point.</param>
    public static RoomFields EnteredAt(string entry) => Asks("entered_at", entry);

    /// <summary>Whether the player is above a height of the room.</summary>
    /// <param name="height">The height, in pixels.</param>
    public static RoomFields PlayerAbove(int height) => Asks("player_is_above", height.ToString(CultureInfo.InvariantCulture));

    /// <summary>Whether a thing placed in the room has been hurt.</summary>
    /// <param name="placed">The thing, by its name.</param>
    public static RoomFields Hurt(string placed) => Asks("enemy_hurt", placed);

    /// <summary>Whether the room's item has been taken.</summary>
    public static RoomFields ItemTaken() => new() { ["item_taken"] = true };

    /// <summary>All of the conditions.</summary>
    /// <param name="parts">The conditions.</param>
    public static RoomFields All(IEnumerable<RoomFields> parts) => Joined("all", parts);

    /// <summary>Any of the conditions.</summary>
    /// <param name="parts">The conditions.</param>
    public static RoomFields Any(IEnumerable<RoomFields> parts) => Joined("any", parts);

    /// <summary>None of the conditions.</summary>
    /// <param name="parts">The conditions.</param>
    public static RoomFields None(IEnumerable<RoomFields> parts) => Joined("none", parts);

    /// <summary>A condition that always holds.</summary>
    public static RoomFields Always() => All([]);

    /// <summary>A condition that never holds.</summary>
    public static RoomFields Never() => Any([]);

    /// <summary>CamelCase as lower-case words joined by underscores, as the rooms' files name things.</summary>
    /// <param name="name">The name.</param>
    public static string Snake(string name)
    {
        var text = new StringBuilder(name.Length + 8);
        for (int at = 0; at < name.Length; at++)
        {
            char c = name[at];
            bool cut = at > 0 && char.IsUpper(c)
                && (char.IsLower(name[at - 1]) || char.IsDigit(name[at - 1]) || (char.IsUpper(name[at - 1]) && at + 1 < name.Length && char.IsLower(name[at + 1])));
            if (cut)
                text.Append('_');
            text.Append(char.ToLowerInvariant(c));
        }

        return text.ToString();
    }

    /// <summary>Lower-case words joined by underscores as CamelCase, as what is placed is named.</summary>
    /// <param name="name">The name.</param>
    public static string Camel(string name) =>
        string.Concat(name.Split('_').Select(word => word.Length == 0 ? word : char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
}
