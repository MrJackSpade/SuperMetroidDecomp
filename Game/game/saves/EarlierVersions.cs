using System.Globalization;
using System.Text.RegularExpressions;
using Game.Settings;
using Rebirth.Json;

namespace Game.Saves;

/// <summary>
/// The player's files as earlier versions of the game wrote them, each read as this version has it
/// (<see cref="SuperMetroid.FromEarlierVersion"/>): so that a player keeps what they had.
/// </summary>
public static partial class EarlierVersions
{
    /// <summary>What a save made from v1.2.0 to before v2.0.0 kept its own settings under, over the options' for it alone (#4647).</summary>
    private const string OldSettings = "Settings";

    /// <summary>What such a save kept among them for a game on Hard, and for its world's escape time.</summary>
    private const string OldHardMode = "hard_mode", OldZebesTime = "zebes_escape_time";

    /// <summary>
    /// <paramref name="text"/> with every room in it called by its name now. Before v2.1.0 each room was a scene of the
    /// project's and was known by the scene's path: <c>res://game/rooms/crateria/parlor.tscn</c> is the file
    /// <c>rooms/crateria/parlor.room</c> now.
    /// </summary>
    public static string RoomsRenamed(string text) => SceneOfARoom().Replace(text, "rooms/$1.room");

    [GeneratedRegex(@"res://game/rooms/(\w+/\w+)\.tscn")]
    private static partial Regex SceneOfARoom();

    /// <summary>
    /// A saved game as this version reads it: its rooms by their names now (<see cref="RoomsRenamed"/>); what a save
    /// made from v1.2.0 to before v2.0.0 kept among its own settings that is no setting but a fact of the game, its
    /// difficulty and its world's escape time, among its facts, as a game begun since records them (#4647); and the
    /// escape of a world laid out anew among what the game adds to its layout (<see cref="LaidEscape"/>), where a save
    /// made before that kept it as a part of the layout itself.
    /// </summary>
    /// <exception cref="InvalidDataException">The save keeps an escape time that is not a whole number.</exception>
    public static string Save(string text) => WithEscapeAdded(WithOldSettingsAsFacts(RoomsRenamed(text)));

    /// <summary>The save <paramref name="text"/> with the escape its layout kept as a part of its own among what the game adds to it.</summary>
    private static string WithEscapeAdded(string text)
    {
        const string Layout = nameof(Engine.Core.SaveData.Layout), Escape = "Escape", Added = nameof(Engine.Core.SavedLayout.Added);
        if (!text.Contains($"\"{Escape}\"", StringComparison.Ordinal))
            return text;
        if (JsonValue.Parse(text) is not JsonObject save || save[Layout] is not JsonObject layout || layout[Escape] is not { } kept)
            return text;

        var laid = new JsonObject();
        foreach ((string name, JsonValue value) in layout.Members)
        {
            if (name != Escape)
                laid.Add(name, value);
        }

        if (kept is JsonObject escape)
            laid.Add(Added, new JsonObject().Add(LaidEscape.Part, new JsonText(escape.ToString())));
        var rewritten = new JsonObject();
        foreach ((string name, JsonValue value) in save.Members)
            rewritten.Add(name, name == Layout ? laid : value);
        return rewritten.ToString();
    }

    /// <summary>The save <paramref name="renamed"/> with what it kept among its own settings that is a fact of the game among its facts.</summary>
    private static string WithOldSettingsAsFacts(string renamed)
    {
        if (!renamed.Contains($"\"{OldSettings}\"", StringComparison.Ordinal))
            return renamed;
        if (JsonValue.Parse(renamed) is not JsonObject save || save[OldSettings] is not JsonObject settings)
            return renamed;

        List<string> recorded = [];
        if (settings[OldHardMode] is JsonText { Value: "true" })
            recorded.Add(HardModeRules.Fact);
        if (settings[OldZebesTime] is JsonText kept)
        {
            recorded.Add(Escape.ZebesTimeFact(int.TryParse(kept.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int hundredths)
                ? hundredths : throw new InvalidDataException($"The save keeps an escape time it cannot read: \"{kept.Value}\".")));
        }

        if (recorded.Count == 0)
            return renamed;

        const string Facts = nameof(Engine.Core.SaveData.Facts);
        IReadOnlyList<JsonValue> had = save[Facts] is JsonArray facts ? facts.Items : [];
        JsonValue[] now = [.. had, .. recorded.Where(fact => !had.Any(one => one is JsonText { Value: var value } && value == fact)).Select(fact => new JsonText(fact))];
        var rewritten = new JsonObject();
        foreach ((string name, JsonValue value) in save.Members)
        {
            if (name != Facts)
                rewritten.Add(name, value);
        }

        return rewritten.Add(Facts, new JsonArray(now)).ToString();
    }
}
